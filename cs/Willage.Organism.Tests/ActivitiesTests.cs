using System.Diagnostics;
using Willage.Organism.Activities;
using Willage.Organism.Attributes;
using Willage.Organism.Decision;
using Willage.Organism.Identity;
using Willage.Organism.Movement;
using Willage.Organism.Needs;
using Willage.Organism.Nutrition;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

/// <summary>
/// Testy provádění řezu 3A M06: kostra kroku, WF.Idle, WF.Rest, držení
/// vynuceného Restu a Escape, pořadové číslo záměru, konfigurace, stav,
/// postup, alokace a výkon. WF.Escape, WF.Eat a WF.Drink provádí až větev 3B.
/// Hodnoty nastavení jsou pracovní, pokud nejsou rozhodnuté.
/// </summary>
public static partial class ActivitiesTests
{
    sealed class OpenTerrain : ITerrainSurface
    {
        public bool IsPassable(double x, double z) => true;
    }

    static readonly OpenTerrain Terrain = new();

    sealed class StubPerception : IPerception
    {
        public AwarenessPhase Phase = AwarenessPhase.Calm;
        public PerceivedEntity[] Perceived = Array.Empty<PerceivedEntity>();
        public string Id => ModuleIds.Perception;
        public IReadOnlyCollection<string> RequiredDependencies => new[] { ModuleIds.Identity, ModuleIds.Anatomy };
        public IReadOnlyCollection<string> OptionalDependencies => Array.Empty<string>();
        public IReadOnlyCollection<string> OwnedValues => Array.Empty<string>();
        public ModuleCadence Cadence => ModuleCadence.EverySeconds(1);
        public SpeciesPerception Species => ReferenceCreatures.DeerPerception;
        public IIdentity Identity => ReferenceCreatures.Hind();
        public string SpeciesId => "jelen_evropsky";
        public double Suspicion => Phase == AwarenessPhase.Detected ? 90 : 0;
        public AwarenessPhase AwarenessPhase => Phase;
        public bool IsActiveSensing => false;
        public long LastUpdateTick => 0;
        public SuspicionSource? SuspicionSource => null;
        public PerceptionInputs GetEffectiveInputs() => throw new NotSupportedException();
        public PerceptionOutputs GetEffectiveOutputs(PerceptionActivity activity) => throw new NotSupportedException();
        public RelationKind GetRelation(PerceptionTargetInfo target) => RelationKind.Unlisted;
        public IReadOnlyList<PerceivedEntity> GetPerceived() => Perceived;
        public IReadOnlyList<InterestEntry> InterestList => Array.Empty<InterestEntry>();
        public void Update(long tick) { }
        public void AddSuspicion(long tick, string sourceId, SenseKind sense, double stimulusStrength, PerceptionTargetInfo? targetForRelation = null) { }
        public void SetOngoingStimulus(long tick, string sourceId, SenseKind sense, double stimulusStrength, PerceptionTargetInfo? targetForRelation = null) { }
        public void SetActiveSensing(long tick, bool active) { }
        public void AddToWhitelist(long tick, string targetId) { }
        public void AddToBlacklist(long tick, string targetId) { }
        public void RemoveFromLists(long tick, string targetId) { }
        public void SetInterest(long tick, InterestEntry entry) { }
        public void ReplacePerceived(IReadOnlyList<PerceivedEntity> perceived) => Perceived = perceived.ToArray();
    }

    /// <summary>Potřeby testovacího jelena: pomalý růst hladu a žízně, aby dlouhý Rest neblokovala kritická žízeň.</summary>
    static SpeciesNeeds TestNeeds()
    {
        var thresholds = new[] { 10.0, 30.0, 50.0, 70.0, 90.0, 100.0 };
        return new SpeciesNeeds(
            new[]
            {
                new NeedProfileEntry(NeedId.Hunger, 1, 1, true),
                new NeedProfileEntry(NeedId.Thirst, 1, 1, true),
                new NeedProfileEntry(NeedId.Fatigue, 1, 1, true),
                new NeedProfileEntry(NeedId.Safety, 1, 1, true),
            },
            new ReferenceNeedRates(48, 24), hungerTimeMultiplier: 2, thirstTimeMultiplier: 10,
            FatigueRates.DefaultD3(), nightWakeRate: 0.5, nightWakeFatigueMult: 0,
            fullSleepBaseHours: 8, restEffectFactor: 0.5, sprintSecondsPerPoint: 2,
            sprintRecoverySeconds: 120, thresholds, thresholds);
    }

    sealed class Rig
    {
        public required DecisionModule Decision;
        public required ActivitiesModule Activities;
        public required PotrebyModule Needs;
        public required MovementModule Movement;
        public required BufferedDecisionLogSink Sink;
        public required WorldQueryStub World;
        public StubPerception? Perception;
    }

    static DecisionConfiguration DecisionConfig(params string[] activityIds)
        => new(activityIds.Select(ActivityCatalog.DefinitionFor).ToArray());

    static Rig Build(
        string[] decisionActivities,
        string[] executedActivities,
        double fatiguePoints = 0,
        double hunger = 0,
        double thirst = 0,
        bool withPerception = false,
        bool withWorld = true,
        bool withMovement = true,
        bool withSink = true,
        FatigueStage restCompleteStage = FatigueStage.Tired,
        DecisionConfiguration? decisionConfiguration = null,
        DecisionParameters? decisionParameters = null,
        int sinkCapacity = 8192,
        ActivitiesConfiguration? activitiesConfiguration = null,
        double positionX = 0,
        double fleeSafeDistanceM = 30,
        WorldQueryStub? sharedWorld = null,
        SpeciesNutrition? deerNutrition = null)
    {
        var attrs = ReferenceCreatures.HindAttributes();
        var needs = new PotrebyModule(TestNeeds(), attrs, 0, hunger: hunger, thirst: thirst, fatiguePoints: fatiguePoints);
        var identity = ReferenceCreatures.Hind();
        var movement = new MovementModule(ReferenceCreatures.DeerMovement, identity,
            ReferenceCreatures.HindAnatomy(), needs, attrs, positionX: positionX);
        var perception = withPerception ? new StubPerception() : null;
        var world = sharedWorld ?? new WorldQueryStub();
        var sink = new BufferedDecisionLogSink(sinkCapacity);
        var nutrition = deerNutrition ?? ReferenceCreatures.DeerNutrition;
        IVyziva? vyziva = null;
        for (var i = 0; i < executedActivities.Length; i++)
        {
            if (executedActivities[i] is ActivityIds.Feed or ActivityIds.Hunt)
            {
                vyziva = new VyzivaModule(nutrition, needs);
                break;
            }
        }
        var needsFeed = false;
        for (var i = 0; i < decisionActivities.Length; i++)
            if (decisionActivities[i] == ActivityIds.Feed) needsFeed = true;
        if (needsFeed && vyziva is null)
            vyziva = new VyzivaModule(nutrition, needs);
        var usesDigestion = vyziva is not null;
        var decision = new DecisionModule(needs, perception, withMovement ? movement : null,
            entityId: "jelen-1", parameters: decisionParameters, logSink: withSink ? sink : null,
            configuration: decisionConfiguration ?? new DecisionConfiguration(
                decisionActivities.Select(ActivityCatalog.DefinitionFor).ToArray(),
                fleeSafeDistanceM: fleeSafeDistanceM),
            worldQuery: withWorld ? world : null, vyziva: vyziva);
        var activities = new ActivitiesModule(decision, withWorld ? world : null,
            activitiesConfiguration ?? new ActivitiesConfiguration(executedActivities,
                fleeSafeDistanceM: fleeSafeDistanceM,
                eatEffectPointsPerGameHour: usesDigestion ? 0 : 20,
                drinkEffectPointsPerGameHour: 30,
                feedEffectPointsPerGameHour: usesDigestion ? 0 : needsFeed ? 30 : 0,
                restCompleteStage: restCompleteStage),
            vyziva: vyziva);
        return new Rig
        {
            Decision = decision, Activities = activities, Needs = needs, Movement = movement,
            Sink = sink, World = world, Perception = perception,
        };
    }

    static List<string> TransitionIds(Rig rig)
        => rig.Sink.Transitions.ToArray().Select(t => t.TransitionId).ToList();

    static List<DecisionEventLogEntry> Events(Rig rig) => rig.Sink.Events.ToArray().ToList();

    static bool Throws<TException>(Action action) where TException : Exception
    {
        try { action(); return false; }
        catch (TException) { return true; }
    }

    public static void Run()
    {
        DisabledAndNoIntent();
        ConfigurationValidation();
        IdleWorkflow();
        RestWorkflow();
        ForcedRestWithDeferred();
        Holding();
        TryAdvanceAndSequence();
        StateExportImport();
        ProgressFormulas();
        FailurePathsAndMapping();
        Determinism();
        Audit3A();
        Slice3B();
        Audit3B();
        Slice4A();
        Slice4B();
        Slice5AAudit();
        Slice5BAudit();
        Slice5C();
        Slice5CAudit();
        AllocationsAndPerformance();
    }

    static void DisabledAndNoIntent()
    {
        T.Section("M06 rez 3A: vypnute provadeni a krok bez zameru");
        var rig = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest },
            fatiguePoints: 30);
        var disabled = new ActivitiesModule(rig.Decision);
        rig.Decision.SelectIntent(0);
        var result = disabled.StepActivity(0, Terrain);
        T.Is(result.Outcome == ActivityOutcome.None && disabled.GetProgress(0) is null
            && rig.Sink.Transitions.Length == 1,
            "bez konfigurace je provadeni vypnute: None, zadny zapis prechodu navic");
        T.Is(disabled.OwnedValues.Count == 5, "klice provadeni se deklaruji vzdy");

        var rig2 = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest });
        var noIntent = rig2.Activities.StepActivity(0, Terrain);
        T.Is(noIntent.Outcome == ActivityOutcome.None && rig2.Activities.GetProgress(0) is null
            && rig2.Sink.Count == 0,
            "krok bez zameru je None bez zapisu do logu");
        T.Is(Throws<ArgumentOutOfRangeException>(() => rig2.Activities.StepActivity(-1, Terrain)),
            "tik zpet vyhodi vyjimku");
    }

    static void ConfigurationValidation()
    {
        T.Section("M06 rez 3A: validace konfigurace provadeni a uplnosti pri sestaveni");
        T.Is(Throws<ArgumentException>(() => new ActivitiesConfiguration(new[] { "ACT.Neexistuje" })),
            "neznama cinnost v konfiguraci se odmitne");
        T.Is(Throws<ArgumentException>(() => new ActivitiesConfiguration(
                new[] { ActivityIds.Rest, ActivityIds.Rest })),
            "duplicitni cinnost v konfiguraci se odmitne");
        T.Is(Throws<ArgumentOutOfRangeException>(() => new ActivitiesConfiguration(
                new[] { ActivityIds.Rest }, arrivalToleranceM: 11)),
            "tolerance dorazeni mimo 0 az 10 se odmitne");
        T.Is(!Throws<ArgumentOutOfRangeException>(() => new ActivitiesConfiguration(new[] { ActivityIds.Eat })),
            "konfigurace Eat muze mit legacy rychlost 0 (5B, rychlost z IVyziva)");
        var worldEat = new WorldQueryStub();
        var needsEat = new PotrebyModule(TestNeeds(), ReferenceCreatures.HindAttributes(), 0, hunger: 50);
        var movementEat = new MovementModule(ReferenceCreatures.DeerMovement, ReferenceCreatures.Hind(),
            ReferenceCreatures.HindAnatomy(), needsEat, ReferenceCreatures.HindAttributes());
        var decisionEat = new DecisionModule(needsEat, null, movementEat, worldQuery: worldEat);
        T.Is(Throws<ArgumentException>(() => new ActivitiesModule(decisionEat, worldEat,
                new ActivitiesConfiguration(new[] { ActivityIds.Eat }), vyziva: null)),
            "provadene Eat bez IVyziva a bez legacy rychlosti se odmitne pri sestaveni");
        T.Is(Throws<ArgumentOutOfRangeException>(() => new ActivitiesConfiguration(
                new[] { ActivityIds.Rest }, restCompleteStage: FatigueStage.FullyExhausted)),
            "RestCompleteStage horsi nez Exhausted se odmitne");

        // Vnimani v rozhodovani muze vynutit Escape: bez provadeneho Escape se sestaveni odmitne.
        T.Is(Throws<ArgumentException>(() => Build(
                new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest },
                withPerception: true)),
            "vnimani bez provadeneho Escape se odmitne pri sestaveni");
        // Escape bez WorldQuery.
        T.Is(Throws<ArgumentException>(() => Build(
                new[] { ActivityIds.Rest, ActivityIds.Idle },
                new[] { ActivityIds.Escape, ActivityIds.Rest }, withWorld: false)),
            "Escape bez IWorldQuery se odmitne pri sestaveni");
        // Cinnost konfigurace rozhodovani mimo ExecutedActivities (smycka Hunt/Failed).
        T.Is(Throws<ArgumentException>(() => Build(
                new[] { ActivityIds.Hunt, ActivityIds.Rest, ActivityIds.Idle },
                new[] { ActivityIds.Rest })),
            "cinnost rozhodovani mimo ExecutedActivities se odmitne pri sestaveni");
        var ok = Build(new[] { ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Escape, ActivityIds.Rest }, withPerception: true);
        T.Is(ok.Activities.Decision == ok.Decision, "uplna konfigurace s Escape a vnimanim projde");
    }

    static void IdleWorkflow()
    {
        T.Section("M06 rez 3A: WF.Idle");
        var rig = Build(new[] { ActivityIds.Idle }, Array.Empty<string>());
        rig.Decision.SelectIntent(0);
        var first = rig.Activities.StepActivity(0, Terrain);
        T.Is(first.Outcome == ActivityOutcome.InProgress && first.WorkflowStep == "ST.Idle.Waiting"
            && TransitionIds(rig).Contains("TR.Idle.01"),
            "Idle prejde Start -> Waiting s TR.Idle.01");
        var repeat = rig.Activities.StepActivity(0, Terrain);
        T.Is(repeat == first && TransitionIds(rig).Count(id => id == "TR.Idle.01") == 1,
            "opakovany krok v temze tiku vrati stejny vysledek bez dalsiho zapisu");
        var later = rig.Activities.StepActivity(100, Terrain);
        T.Is(later.Outcome == ActivityOutcome.InProgress && later.ElapsedTicks == 100
            && later.Progress == 0 && !rig.Movement.HasMoveTarget,
            "Idle ceka, samo se nedokoncuje, pohyb stoji, postup 0");
        var progress = rig.Activities.GetProgress(100);
        T.Is(progress is { Arrived: true, Fraction: 0 }, "GetProgress Idle: dorazeno, podil 0");
    }

    static void RestWorkflow()
    {
        T.Section("M06 rez 3A: WF.Rest presun, ucinek a dokonceni na Tired");
        // Bezny Rest: unava 30 bodu (Exhausted, vytrvalost 13), cil na aktualni poloze.
        var rig = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest },
            fatiguePoints: 30);
        rig.Decision.SelectIntent(0);
        var first = rig.Activities.StepActivity(0, Terrain);
        T.Is(first.WorkflowStep == "ST.Rest.Resting"
            && TransitionIds(rig).Contains("TR.Rest.01")
            && TransitionIds(rig).Contains("TR.Rest.02")
            && TransitionIds(rig).Contains("TR.Rest.03"),
            "Rest na miste projde retez Start -> FindPlace -> LieDown -> Resting v jednom kroku");
        // Presna zmena bodu unavy za 3600 tiku (6 hernich hodin) podle vzorce M03.
        var bonus = rig.Needs.Attributes.GetBonus(AttributeId.Toughness);
        var fullSleepHours = bonus >= 0
            ? rig.Needs.Species.FullSleepBaseHours - Math.Ceiling(bonus / 2.0)
            : rig.Needs.Species.FullSleepBaseHours + Math.Ceiling(-bonus / 2.0);
        var expectedReduction = Math.Min(1, 6 * rig.Needs.Species.RestEffectFactor / fullSleepHours)
            * rig.Needs.Attributes.GetEndurance();
        var before = rig.Needs.FatiguePoints;
        var done = rig.Activities.StepActivity(3600, Terrain);
        T.Is(Math.Abs(before - rig.Needs.FatiguePoints - expectedReduction) < 1e-9,
            $"Rest snizi unavu presne podle vzorce M03 ({before - rig.Needs.FatiguePoints:F6} bodu za 6 hernich hodin)");
        T.Is(done.Outcome == ActivityOutcome.Completed && done.WorkflowStep == "ST.Rest.WakeUp"
            && TransitionIds(rig).Contains("TR.Rest.04")
            && Events(rig).Any(e => e.EventId == DecisionEvents.IntentCompleted
                && e.Producer == ModuleIds.Activities),
            "Rest se dokonci na Tired pres WakeUp a IntentCompleted od cinnosti");
        T.Is(rig.Needs.FatigueStage <= FatigueStage.Tired, "po Restu je stupen unavy Tired nebo lepsi");

        // Presun k bodu odpocinku: cil 5 m daleko pres UpdateTarget.
        var travel = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest },
            fatiguePoints: 30);
        travel.Decision.SelectIntent(0);
        travel.Decision.UpdateTarget(0, IntentTarget.Point(5, 0));
        var travelling = travel.Activities.StepActivity(0, Terrain);
        T.Is(travelling.WorkflowStep == "ST.Rest.FindPlace" && travel.Movement.HasMoveTarget,
            "Rest s cilem 5 m se presouva ve FindPlace");
        var arrived = travel.Activities.StepActivity(100, Terrain);
        T.Is(arrived.WorkflowStep == "ST.Rest.Resting" && travel.Movement.PositionX > 3.9
            && !travel.Movement.HasMoveTarget,
            $"po dohnani mezery tiku jelen dorazi k bodu odpocinku (x={travel.Movement.PositionX:F2})");

        // Planovane tiky ukonci Rest driv nez prah unavy.
        var plannedDefinition = new ActivityDefinition(ActivityIds.Rest, NeedId.Fatigue, TriggerKind.Need,
            "NEED.Fatigue", "WF.Rest", TargetKind.Point, costTime: 0.4, plannedTicks: 600);
        var planned = Build(Array.Empty<string>(), new[] { ActivityIds.Rest }, fatiguePoints: 30,
            decisionConfiguration: new DecisionConfiguration(new[]
            {
                plannedDefinition, ActivityCatalog.DefinitionFor(ActivityIds.Idle),
            }));
        planned.Decision.SelectIntent(0);
        planned.Activities.StepActivity(0, Terrain);
        var plannedDone = planned.Activities.StepActivity(600, Terrain);
        T.Is(plannedDone.Outcome == ActivityOutcome.Completed
            && planned.Needs.FatigueStage > FatigueStage.Tired,
            "uplynule PlannedTicks dokonci Rest i pred prahem unavy");

        // Kolaps behem Rest neni selhani.
        var collapsed = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest },
            fatiguePoints: 60);
        collapsed.Decision.SelectIntent(0);
        var collapsedStep = collapsed.Activities.StepActivity(0, Terrain);
        T.Is(collapsedStep.Outcome == ActivityOutcome.InProgress
            && collapsedStep.WorkflowStep == "ST.Rest.Resting",
            "kolaps behem Rest pokracuje v odpocinku, neni selhani");
    }

    static void ForcedRestWithDeferred()
    {
        T.Section("M06 rez 3A: vynuceny Rest L2 s odlozenym zamerem");
        var rig = Build(new[] { ActivityIds.Eat, ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Eat, ActivityIds.Rest }, hunger: 80);
        rig.World.AddResource(ResourceKind.Food, "pastvina", 1, 0);
        rig.Decision.SelectIntent(0);
        T.Is(rig.Decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Eat, "hladovy jelen zvoli Eat");
        rig.Needs.AddFatigue(0, 45);
        rig.Decision.SelectIntent(10);
        T.Is(rig.Decision.GetCurrentIntent(10)?.ActivityId == ActivityIds.Rest
            && rig.Decision.ExportState().DeferredAction == ActivityIds.Eat,
            "L2 vynuti Rest a Eat se odlozi");
        var tick = 10L;
        rig.Activities.StepActivity(tick, Terrain);
        ActivityStepResult result;
        var guard = 0;
        do
        {
            tick += 6000;
            result = rig.Activities.StepActivity(tick, Terrain);
        } while (result.Outcome == ActivityOutcome.InProgress && ++guard < 20);
        T.Is(result.Outcome == ActivityOutcome.Completed, "vynuceny Rest se dokonci na Tired");
        var completedEvents = Events(rig).Where(e => e.EventId == DecisionEvents.IntentCompleted).ToList();
        T.Is(completedEvents.Count == 1 && completedEvents[0].ActivityId == ActivityIds.Rest,
            "zadny falesny IntentCompleted pro odlozene Eat, ktere nebezelo");
        T.Is(rig.Decision.GetCurrentIntent(tick)?.ActivityId == ActivityIds.Eat,
            "po Restu se odlozene Eat hodnoti jako kandidat a znovu zvoli");
        var trace = rig.Decision.GetDecisionTrace(tick);
        T.Is(trace is not null && trace.Value.Layer == DecisionLayer.Layer3Utility,
            "nove rozhodnuti po dokonceni je L3 s duvodem v trace");
    }

    static void Holding()
    {
        T.Section("M06 rez 3A: drzeni vynuceneho Restu a Escape proti L3");
        var rig = Build(new[] { ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Rest }, fatiguePoints: 45);
        rig.Decision.SelectIntent(0);
        rig.Activities.StepActivity(0, Terrain);
        // Jedna mezera 12000 tiku: unava klesne pod FullyExhausted, ale ne na Tired.
        rig.Activities.StepActivity(12000, Terrain);
        T.Is(rig.Needs.FatigueStage == FatigueStage.Exhausted, "po casti Restu je unava Exhausted");
        var decisionsBefore = rig.Sink.Decisions.Length;
        var updated = rig.Decision.Update(12010);
        T.Is(!updated && rig.Sink.Decisions.Length == decisionsBefore
            && rig.Decision.GetCurrentIntent(12010)?.ActivityId == ActivityIds.Rest,
            "vynuceny Rest drzi pres konec FullyExhausted, kadence neprepočitava");

        // L1 vynuceny Rest prerusi.
        var escapeRig = Build(new[] { ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Escape, ActivityIds.Rest }, fatiguePoints: 45, withPerception: true);
        escapeRig.Decision.SelectIntent(0);
        escapeRig.Activities.StepActivity(0, Terrain);
        escapeRig.World.AddEntity("vlk-1", 10, 0, WorldEntityKind.Threat);
        escapeRig.Perception!.Phase = AwarenessPhase.Detected;
        escapeRig.Perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Unlisted) };
        escapeRig.Decision.NotifyEvent(10, DecisionEventKind.Detected);
        T.Is(escapeRig.Decision.GetCurrentIntent(10)?.ActivityId == ActivityIds.Escape,
            "L1 prerusi drzeny vynuceny Rest");

        // Bezny Rest L3 drzeny neni: kadence prepočitava.
        var normal = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest },
            fatiguePoints: 30);
        normal.Decision.SelectIntent(0);
        normal.Activities.StepActivity(0, Terrain);
        var normalDecisions = normal.Sink.Decisions.Length;
        T.Is(normal.Decision.Update(10) && normal.Sink.Decisions.Length > normalDecisions,
            "bezny Rest L3 drzeny neni, kadence rozhoduje znovu");

        // Escape drzi pres konec Detected az po posunu kroku workflow provadenim.
        var flee = Build(new[] { ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Escape, ActivityIds.Rest }, withPerception: true);
        flee.World.AddEntity("vlk-1", 10, 0, WorldEntityKind.Threat);
        flee.Perception!.Phase = AwarenessPhase.Detected;
        flee.Perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Unlisted) };
        flee.Decision.SelectIntent(0);
        var escapeIntent = flee.Decision.GetCurrentIntent(0)!.Value;
        T.Is(flee.Decision.TryAdvanceWorkflow(0, escapeIntent.Sequence,
                "ST.Escape.Start", "ST.Escape.EvaluateThreat", "TR.Escape.01"),
            "posun kroku Escape podle tabulky X8 projde");
        flee.Perception.Phase = AwarenessPhase.Calm;
        flee.Perception.Perceived = Array.Empty<PerceivedEntity>();
        var fleeDecisions = flee.Sink.Decisions.Length;
        T.Is(!flee.Decision.Update(10) && flee.Sink.Decisions.Length == fleeDecisions
            && flee.Decision.GetCurrentIntent(10)?.ActivityId == ActivityIds.Escape,
            "Escape drzi pres konec Detected, kadence neprepočitava");

        // Bez provadeni (krok workflow Start) se chovani rezu 1 nemeni.
        var noExecution = Build(new[] { ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Escape, ActivityIds.Rest }, withPerception: true);
        noExecution.World.AddEntity("vlk-1", 10, 0, WorldEntityKind.Threat);
        noExecution.Perception!.Phase = AwarenessPhase.Detected;
        noExecution.Perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Unlisted) };
        noExecution.Decision.SelectIntent(0);
        noExecution.Perception.Phase = AwarenessPhase.Calm;
        noExecution.Perception.Perceived = Array.Empty<PerceivedEntity>();
        T.Is(noExecution.Decision.Update(10)
            && noExecution.Decision.GetCurrentIntent(10)?.ActivityId != ActivityIds.Escape,
            "bez posunu kroku workflow Escape nedrzi a L3 rozhodne znovu");
    }

    static void TryAdvanceAndSequence()
    {
        T.Section("M06 rez 3A: TryAdvanceWorkflow a poradove cislo zameru");
        var rig = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest },
            fatiguePoints: 30);
        rig.Decision.SelectIntent(0);
        var intent = rig.Decision.GetCurrentIntent(0)!.Value;
        T.Is(intent.Sequence == 1, "prvni zamer ma poradove cislo 1");
        var transitionsBefore = rig.Sink.Transitions.Length;
        T.Is(!rig.Decision.TryAdvanceWorkflow(0, intent.Sequence + 1,
                "ST.Rest.Start", "ST.Rest.FindPlace", "TR.Rest.01")
            && rig.Sink.Transitions.Length == transitionsBefore,
            "zastarale poradove cislo vrati false bez zapisu");
        T.Is(!rig.Decision.TryAdvanceWorkflow(0, intent.Sequence,
                "ST.Rest.Resting", "ST.Rest.WakeUp", "TR.Rest.04"),
            "zastaraly krok vrati false bez zapisu");
        T.Is(Throws<ArgumentException>(() => rig.Decision.TryAdvanceWorkflow(0, intent.Sequence,
                "ST.Rest.Start", "ST.Rest.Resting", "TR.Rest.03")),
            "prechod mimo tabulku X8 vyhodi ArgumentException");
        T.Is(rig.Decision.TryAdvanceWorkflow(0, intent.Sequence,
                "ST.Rest.Start", "ST.Rest.FindPlace", "TR.Rest.01")
            && rig.Decision.GetCurrentIntent(0)?.WorkflowStep == "ST.Rest.FindPlace",
            "platny prechod X8 posune krok a zapise se do logu");
        // Opětovne zvoleni teze cinnosti v temze tiku ma nove cislo.
        rig.Decision.CancelIntent(0);
        rig.Decision.SelectIntent(0);
        var reselected = rig.Decision.GetCurrentIntent(0)!.Value;
        T.Is(reselected.Sequence > intent.Sequence,
            "opetovne zvoleni v temze tiku ma nove monotoni poradove cislo");
        var state = rig.Decision.ExportState();
        var restored = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest });
        restored.Decision.ImportState(state);
        T.Is(restored.Decision.GetCurrentIntent(0)?.Sequence == reselected.Sequence
            && restored.Decision.ExportState().IntentSequence == state.IntentSequence,
            "poradove cislo zameru prezije ExportState a ImportState");
    }

    static void StateExportImport()
    {
        T.Section("M06 rez 3A: ulozeni a obnoveni stavu provadeni");
        var rig = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest },
            fatiguePoints: 45);
        rig.Decision.SelectIntent(0);
        rig.Activities.StepActivity(0, Terrain);
        rig.Activities.StepActivity(600, Terrain);
        var state = rig.Activities.ExportState();
        T.Is(state.Outcome == ActivityOutcome.InProgress && state.Arrived && state.ElapsedTicks == 600,
            "stav provadeni nese outcome, arrived a elapsed");
        var fatigueBefore = rig.Needs.FatiguePoints;
        rig.Activities.ImportState(state);
        var repeat = rig.Activities.StepActivity(600, Terrain);
        T.Is(repeat.Outcome == ActivityOutcome.InProgress
            && Math.Abs(rig.Needs.FatiguePoints - fatigueBefore) < 1e-12,
            "obnoveni uprostred tiku nezdvoji ucinek Restu");
        T.Is(Throws<ArgumentOutOfRangeException>(() => rig.Activities.ImportState(
                state with { ElapsedTicks = -1 })),
            "zaporne elapsed se pri obnoveni odmitne");
        T.Is(Throws<ArgumentOutOfRangeException>(() => rig.Activities.ImportState(
                state with { SteppedIntentSequence = state.SteppedIntentSequence + 100 })),
            "poradove cislo z budoucnosti se pri obnoveni odmitne");
    }

    static void ProgressFormulas()
    {
        T.Section("M06 rez 3A: vzorce postupu mimo log");
        var rig = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest },
            fatiguePoints: 39);
        rig.Decision.SelectIntent(0);
        rig.Activities.StepActivity(0, Terrain);
        var progress = rig.Activities.GetProgress(0);
        // r = 39/13 = 3, h = 2 (Tired): (4-3)/(4-2) = 0,5.
        T.Is(progress is not null && Math.Abs(progress.Value.Fraction - 0.5) < 1e-12,
            "postup Restu po dorazeni je (4-r)/(4-h)");
        var plannedDefinition = new ActivityDefinition(ActivityIds.Rest, NeedId.Fatigue, TriggerKind.Need,
            "NEED.Fatigue", "WF.Rest", TargetKind.Point, costTime: 0.4, plannedTicks: 1000);
        var planned = Build(Array.Empty<string>(), new[] { ActivityIds.Rest }, fatiguePoints: 30,
            decisionConfiguration: new DecisionConfiguration(new[]
            {
                plannedDefinition, ActivityCatalog.DefinitionFor(ActivityIds.Idle),
            }));
        planned.Decision.SelectIntent(0);
        planned.Activities.StepActivity(250, Terrain);
        var plannedProgress = planned.Activities.GetProgress(250);
        T.Is(plannedProgress is not null && Math.Abs(plannedProgress.Value.Fraction - 0.25) < 1e-12
            && !double.IsNaN(plannedProgress.Value.Fraction),
            "postup s PlannedTicks je elapsed/planned, nikdy NaN");
    }

    static void FailurePathsAndMapping()
    {
        T.Section("M06 rez 3A: selhani kroku a mapovani ActivityKind");
        T.Is(ActivitiesModule.KindForMode(MovementMode.Sneak) == Needs.ActivityKind.Walk
            && ActivitiesModule.KindForMode(MovementMode.Walk) == Needs.ActivityKind.Walk
            && ActivitiesModule.KindForMode(MovementMode.Crawl) == Needs.ActivityKind.Walk
            && ActivitiesModule.KindForMode(MovementMode.Trot) == Needs.ActivityKind.Trot
            && ActivitiesModule.KindForMode(MovementMode.Run) == Needs.ActivityKind.Run
            && ActivitiesModule.KindForMode(MovementMode.Sprint) == Needs.ActivityKind.Sprint,
            "mapovani rezimu pohybu na ActivityKind (Run a Sprint se rozlisuji, vetev m03-sprint-fatigue)");

        // Cinnost mimo ExecutedActivities: zamer obnoveny ze stavu, provadeni jen Idle.
        var rig = Build(new[] { ActivityIds.Idle }, Array.Empty<string>(), fatiguePoints: 30);
        var state = BehaviorState.Empty with
        {
            CurrentAction = ActivityIds.Rest,
            CurrentTarget = IntentTarget.Point(0, 0),
            CurrentWorkflow = "WF.Rest",
            WorkflowStep = "ST.Rest.Start",
            IntentSequence = 1,
        };
        rig.Decision.ImportState(state);
        var failed = rig.Activities.StepActivity(0, Terrain);
        T.Is(failed.Outcome == ActivityOutcome.Failed
            && Events(rig).Any(e => e.EventId == DecisionEvents.IntentSelected),
            "cinnost mimo ExecutedActivities skonci Failed a prepoctem pres NotifyEvent");

        // Neznama cinnost mimo katalog.
        var unknown = Build(new[] { ActivityIds.Idle }, Array.Empty<string>());
        unknown.Decision.ImportState(BehaviorState.Empty with
        {
            CurrentAction = "ACT.Neexistuje",
            CurrentWorkflow = "WF.Neexistuje",
            WorkflowStep = "ST.Neexistuje.Start",
            IntentSequence = 1,
        });
        T.Is(unknown.Activities.StepActivity(0, Terrain).Outcome == ActivityOutcome.Failed,
            "neznama cinnost skonci Failed");

        // WF.Escape provadi vetev 3B: hrozba zmizi ze sveta po zvoleni Escape, utek se
        // dokonci jako bezpecny (L1 ji uz nevynuti, B1 varianta A).
        var flee = Build(new[] { ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Escape, ActivityIds.Rest }, withPerception: true);
        flee.World.AddEntity("vlk-1", 10, 0, WorldEntityKind.Threat);
        flee.Perception!.Phase = AwarenessPhase.Detected;
        flee.Perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Unlisted) };
        flee.Decision.SelectIntent(0);
        flee.World.RemoveEntity("vlk-1");
        var escapeProgress = flee.Activities.GetProgress(0);
        T.Is(escapeProgress is not null && escapeProgress.Value.Fraction == 1,
            "postup Escape bez hrozby ve svete je 1 podle vzorce planu 4.1");
        var fleeResult = flee.Activities.StepActivity(0, Terrain);
        T.Is(fleeResult.Outcome == ActivityOutcome.Completed
            && fleeResult.WorkflowStep == "ST.Escape.SafeReached",
            "hrozba mimo svet dokonci Escape jako SafeReached (vetev 3B, nahrada Failed z 3A)");
    }

    static void Determinism()
    {
        T.Section("M06 rez 3A: determinismus logu vynuceneho Restu");
        static string RunScenario()
        {
            var rig = Build(new[] { ActivityIds.Eat, ActivityIds.Rest, ActivityIds.Idle },
                new[] { ActivityIds.Eat, ActivityIds.Rest }, hunger: 80, fatiguePoints: 45);
            rig.World.AddResource(ResourceKind.Food, "pastvina", 1, 0);
            rig.Decision.SelectIntent(0);
            var tick = 0L;
            rig.Activities.StepActivity(tick, Terrain);
            ActivityStepResult result;
            var guard = 0;
            do
            {
                tick += 6000;
                result = rig.Activities.StepActivity(tick, Terrain);
            } while (result.Outcome == ActivityOutcome.InProgress && ++guard < 20);
            var transitions = rig.Sink.Transitions.ToArray()
                .Select(t => $"{t.Tick}:{t.Sequence}:{t.TransitionId}:{t.FromStep}->{t.ToStep}");
            var events = rig.Sink.Events.ToArray()
                .Select(e => $"{e.Tick}:{e.Sequence}:{e.EventId}:{e.ActivityId}");
            var decisions = rig.Sink.Decisions.ToArray()
                .Select(d => $"{d.Tick}:{d.Sequence}:{d.Layer}:{d.SelectedActivityId}");
            return string.Join("|", transitions.Concat(events).Concat(decisions));
        }
        T.Is(RunScenario() == RunScenario(), "dva behy tehoz vstupu daji stejny log ve vsech trech proudech");
    }

    static void AllocationsAndPerformance()
    {
        T.Section("M06 rez 3A: alokace a vykon kroku provadeni");
        // Pohyb s cilem v ustalenem stavu nealokuje (refaktor masky).
        var moveRig = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest });
        moveRig.Movement.MoveToward(new MoveTarget(1_000_000, 0));
        var movement = moveRig.Movement;
        Action<long> moveStep = tick => movement.Step(tick, Terrain);
        var allocated = SteadyAllocatedBytes(moveStep, 1, 1000, 10000);
        T.Is(allocated == 0, $"krok pohybu s cilem v ustalenem stavu nealokuje ({allocated} B)");

        foreach (var withSink in new[] { false, true })
        {
            var rig = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest },
                fatiguePoints: 60, withSink: withSink);
            rig.Decision.SelectIntent(0);
            var activities = rig.Activities;
            Action<long> restStep = tick => activities.StepActivity(tick, Terrain);
            // Okno 10 000 kroků jako dřív: Rest dokončí kolem tiku 25 100 (jednorázový přechod
            // WakeUp, 264 B), to už není ustálený stav; opakovaný pokus po šumu by ho přešel.
            allocated = SteadyAllocatedBytes(restStep, 0, 1000, 10000);
            T.Is(allocated == 0,
                $"krok Restu v ustalenem stavu nealokuje, sink {(withSink ? "zapnuty" : "vypnuty")} ({allocated} B)");
        }

        foreach (var withSink in new[] { false, true })
        {
            var rig = Build(new[] { ActivityIds.Idle }, Array.Empty<string>(), withSink: withSink);
            rig.Decision.SelectIntent(0);
            var decision = rig.Decision;
            var activities = rig.Activities;
            Action<long> idleStep = tick =>
            {
                decision.Update(tick);
                activities.StepActivity(tick, Terrain);
            };
            allocated = SteadyAllocatedBytes(idleStep, 0, 1000, 10000);
            T.Is(allocated == 0,
                $"rozhodnuti v kadenci a krok Idle nealokuji, sink {(withSink ? "zapnuty" : "vypnuty")} ({allocated} B)");
        }

        // Prvni pruchod je zahrati (JIT, GC po vytvoreni 1 000 jedincu) a nemeri se,
        // aby prvni merena varianta nebyla zkreslena.
        foreach (var (withSink, measure) in new[] { (false, false), (true, false), (false, true), (true, true) })
        {
            var rigs = new Rig[1000];
            for (var i = 0; i < rigs.Length; i++)
            {
                rigs[i] = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest },
                    fatiguePoints: 30, withSink: withSink, sinkCapacity: 256);
                rigs[i].Decision.SelectIntent(0);
                rigs[i].Activities.StepActivity(0, Terrain);
            }
            for (long tick = 1; tick <= 100; tick++)
                for (var i = 0; i < rigs.Length; i++)
                {
                    rigs[i].Decision.Update(tick);
                    rigs[i].Activities.StepActivity(tick, Terrain);
                }
            const int ticks = 200;
            var watch = Stopwatch.StartNew();
            for (long tick = 101; tick <= 100 + ticks; tick++)
                for (var i = 0; i < rigs.Length; i++)
                {
                    rigs[i].Decision.Update(tick);
                    rigs[i].Activities.StepActivity(tick, Terrain);
                }
            watch.Stop();
            if (!measure) continue;
            var msPerTick = watch.Elapsed.TotalMilliseconds / ticks;
            Console.WriteLine($"  M06 tik 1 000 entit s rozhodnutim a krokem Restu, sink {(withSink ? "zapnuty" : "vypnuty")}: {msPerTick:F3} ms");
            T.Is(msPerTick < 2.5,
                $"tik 1 000 entit pod 2,5 ms, sink {(withSink ? "zapnuty" : "vypnuty")} ({msPerTick:F3} ms)");
        }
    }
}
