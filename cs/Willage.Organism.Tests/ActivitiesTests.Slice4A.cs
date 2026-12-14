using Willage.Organism.Activities;
using Willage.Organism.Decision;
using Willage.Organism.Movement;
using Willage.Organism.Needs;
using Willage.Organism.Nutrition;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

/// <summary>
/// Testy řezu 4A M06: jádro provádění lovu WF.Hunt osamělého lovce, rozhodovací
/// konfigurace lovu, tiché smyčky, vzdání a pauza, úlovek a dočasná pauza po něm,
/// držení lovu, stav a alokace kroku stíhání. Scénáře dvou organismů SCN.08/09
/// a graf lovce patří řezu 4B. Hodnoty nastavení jsou pracovní, pokud nejsou
/// rozhodnuté (pauza 3 000 tiků, strop plížení 1 200 tiků, pásma 50 m).
/// </summary>
public static partial class ActivitiesTests
{
    sealed class HuntRig
    {
        public required DecisionModule Decision;
        public required ActivitiesModule Activities;
        public required PotrebyModule Needs;
        public required MovementModule Movement;
        public required BufferedDecisionLogSink Sink;
        public required WorldQueryStub World;
        public required StubPerception Perception;
    }

    /// <summary>
    /// Lovec z referenčních dat vlka (rychlosti, potřeby, výdrž 18) se stubem
    /// vnímání a světa. Rozhodování: Hunt, Drink, Rest, Idle; provádění navíc
    /// Escape, protože vnímání může vynutit útěk.
    /// </summary>
    static HuntRig BuildWolf(
        double hunger = 100,
        double thirst = 0,
        double fatiguePoints = 0,
        bool treatUnlistedAsThreat = false,
        ActivitiesConfiguration? activitiesConfiguration = null,
        DecisionConfiguration? decisionConfiguration = null,
        bool withSink = true,
        int sinkCapacity = 8192,
        SpeciesNeeds? needsSpecies = null,
        WorldQueryStub? sharedWorld = null,
        double positionX = 0,
        DecisionConfiguration? decisionConfigurationOverride = null)
    {
        var attrs = ReferenceCreatures.WolfAttributesModule();
        var needs = new PotrebyModule(needsSpecies ?? ReferenceCreatures.WolfNeeds, attrs, 0,
            hunger: hunger, thirst: thirst, fatiguePoints: fatiguePoints);
        var movement = new MovementModule(ReferenceCreatures.WolfMovement,
            ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAnatomyModule(), needs, attrs, positionX: positionX);
        var perception = new StubPerception();
        var world = sharedWorld ?? new WorldQueryStub();
        var sink = new BufferedDecisionLogSink(sinkCapacity);
        var vyziva = new VyzivaModule(ReferenceCreatures.WolfNutrition, needs);
        var decision = new DecisionModule(needs, perception, movement,
            entityId: "vlk-1", logSink: withSink ? sink : null,
            configuration: decisionConfigurationOverride ?? decisionConfiguration ?? new DecisionConfiguration(
                new[]
                {
                    ActivityCatalog.DefinitionFor(ActivityIds.Feed),
                    ActivityCatalog.DefinitionFor(ActivityIds.Hunt),
                    ActivityCatalog.DefinitionFor(ActivityIds.Drink),
                    ActivityCatalog.DefinitionFor(ActivityIds.Rest),
                    ActivityCatalog.DefinitionFor(ActivityIds.Idle),
                },
                halfDistanceM: 100, fleeSafeDistanceM: 30,
                treatUnlistedAsThreat: treatUnlistedAsThreat),
            worldQuery: world, vyziva: vyziva);
        var activities = new ActivitiesModule(decision, world,
            activitiesConfiguration ?? new ActivitiesConfiguration(
                new[] { ActivityIds.Feed, ActivityIds.Hunt, ActivityIds.Escape, ActivityIds.Drink, ActivityIds.Rest },
                drinkEffectPointsPerGameHour: 30),
            vyziva: vyziva);
        return new HuntRig
        {
            Decision = decision, Activities = activities, Needs = needs, Movement = movement,
            Sink = sink, World = world, Perception = perception,
        };
    }

    static List<string> HuntTransitionIds(HuntRig rig)
        => rig.Sink.Transitions.ToArray().Select(t => t.TransitionId).ToList();

    static List<DecisionEventLogEntry> HuntEvents(HuntRig rig) => rig.Sink.Events.ToArray().ToList();

    static TraceCandidate? TraceFor(HuntRig rig, long tick, string activityId)
    {
        var trace = rig.Decision.GetDecisionTrace(tick);
        if (trace is null) return null;
        for (var i = 0; i < trace.Value.CandidateCount; i++)
            if (trace.Value.Candidates[i].ActivityId == activityId)
                return trace.Value.Candidates[i];
        return null;
    }

    /// <summary>Vnímaná kořist ve světě i ve vnímání lovce.</summary>
    static void PerceivePrey(HuntRig rig, double x, double z = 0, double speedMS = 0,
        RelationKind relation = RelationKind.Unlisted, string id = "jelen-1")
    {
        rig.World.AddEntity(id, x, z, WorldEntityKind.Prey, speedMS);
        rig.Perception.Perceived = new[] { new PerceivedEntity(id, 0.9, relation) };
    }

    static void Slice4A()
    {
        HuntDecisionConfiguration();
        HuntConfiguration();
        HuntHoldingAndReasons();
        HuntStateKeys();
        HuntSearch();
        HuntStalk();
        HuntLunge();
        HuntChase();
        HuntPauseTrace();
        HuntCatchTemporaryPause();
        HuntStateMidChase();
        HuntEdgeCases();
        HuntPureEvaluation();
        HuntDeterminism();
        HuntAllocations();
        HuntRealPerception();
        Audit4A();
    }

    static void HuntStateKeys()
    {
        T.Section("M06 rez 4A: klice chase_started_tick a stalk_started_tick ve stavu");
        var rig = HeldHuntRig();
        T.Is(rig.Activities.OwnedValues.Count == 5
            && rig.Activities.OwnedValues.Contains(ActivitiesModule.ChaseStartedTickKey)
            && rig.Activities.OwnedValues.Contains(ActivitiesModule.StalkStartedTickKey),
            "cinnosti deklaruji prave pet klicu vcetne chase_started_tick a stalk_started_tick");
        var fresh = rig.Activities.ExportState();
        T.Is(fresh.ChaseStartedTick == -1 && fresh.StalkStartedTick == -1
            && new ActivitiesState(ActivityOutcome.None, false, 0, 0, 0).ChaseStartedTick == -1,
            "tiky lovu maji vychozi hodnotu minus 1, ne platny tik 0");

        // Platny import uprostred stihani a zpetny export.
        var midChase = fresh with
        {
            Outcome = ActivityOutcome.InProgress, ElapsedTicks = 5, LastStepTick = 5,
            SteppedIntentSequence = 1, ChaseStartedTick = 2,
        };
        rig.Activities.ImportState(midChase);
        T.Is(rig.Activities.ExportState() == midChase,
            "import stavu uprostred stihani vcetne chase_started_tick projde a export ho vrati");

        T.Is(Throws<ArgumentOutOfRangeException>(() =>
                rig.Activities.ImportState(midChase with { ChaseStartedTick = -2 }))
            && Throws<ArgumentOutOfRangeException>(() =>
                rig.Activities.ImportState(midChase with { ChaseStartedTick = 6 }))
            && Throws<ArgumentOutOfRangeException>(() =>
                rig.Activities.ImportState(midChase with { StalkStartedTick = 2 })),
            "tik lovu pod minus 1, vetsi nez LastStepTick a stalk mimo plizeni se odmitnou");

        // Chase nastaveny mimo kroky vypad a stihani se odmitne.
        var searching = BuildWolf();
        PerceivePrey(searching, 20);
        searching.Decision.SelectIntent(0);
        var searchingState = searching.Activities.ExportState() with
        {
            Outcome = ActivityOutcome.InProgress, LastStepTick = 5,
            SteppedIntentSequence = 1, ChaseStartedTick = 2,
        };
        T.Is(Throws<ArgumentOutOfRangeException>(() =>
                searching.Activities.ImportState(searchingState)),
            "chase_started_tick mimo vypad a stihani se odmitne");
    }

    /// <summary>
    /// Lovec s běžícím lovem posunutým do stíhání. Krok workflow se nastaví
    /// obnovením stavu rozhodování, protože provádění WF.Hunt testuje až
    /// další část řezu 4A; držení lovu je vlastnost rozhodování.
    /// </summary>
    static HuntRig HeldHuntRig()
    {
        var rig = BuildWolf();
        PerceivePrey(rig, 20);
        rig.Decision.SelectIntent(0);
        var state = rig.Decision.ExportState() with { WorkflowStep = "ST.Hunt.stihani" };
        rig.Decision.ImportState(state);
        return rig;
    }

    static void HuntHoldingAndReasons()
    {
        T.Section("M06 rez 4A: drzeni lovu proti kadenci a udalostem, duvody ukonceni");

        // Kadence drzeny lov neprepocita, i kdyz by L3 zvolila jinak (zizen).
        var cadence = HeldHuntRig();
        var sequence = cadence.Decision.GetCurrentIntent(0)!.Value.Sequence;
        var decisionsBefore = cadence.Sink.Decisions.Length;
        T.Is(!cadence.Decision.Update(10)
            && cadence.Decision.GetCurrentIntent(10)?.Sequence == sequence
            && cadence.Sink.Decisions.Length == decisionsBefore,
            "kadence drzeny lov neprepocita a nezapise rozhodnuti");

        // Detected detekovane koristi (neni hrozba) drzeny lov neshodi.
        var detected = HeldHuntRig();
        detected.Perception.Phase = AwarenessPhase.Detected;
        decisionsBefore = detected.Sink.Decisions.Length;
        detected.Decision.NotifyEvent(5, DecisionEventKind.Detected);
        T.Is(detected.Decision.GetCurrentIntent(5)?.ActivityId == ActivityIds.Hunt
            && detected.Decision.GetCurrentIntent(5)?.WorkflowStep == "ST.Hunt.stihani"
            && detected.Sink.Decisions.Length == decisionsBefore,
            "NotifyEvent Detected drzeny lov neprepocita, nezasahne-li L1 ani L2");

        // CombatStarted a TargetLost ciziho cile take ne; zaznamy udalosti zustavaji.
        var events = HeldHuntRig();
        decisionsBefore = events.Sink.Decisions.Length;
        events.Decision.NotifyEvent(5, DecisionEventKind.CombatStarted);
        events.Decision.NotifyEvent(6, DecisionEventKind.TargetLost, "jiny-cil");
        T.Is(events.Decision.GetCurrentIntent(6)?.ActivityId == ActivityIds.Hunt
            && events.Sink.Decisions.Length == decisionsBefore
            && HuntEvents(events).Any(e => e.EventId == DecisionEvents.CombatStarted)
            && HuntEvents(events).Any(e => e.EventId == DecisionEvents.TargetLost),
            "CombatStarted a TargetLost ciziho cile drzeny lov neprepocitaji, udalosti se zapisou");

        // L1 drzeny lov prerusi: skutecna hrozba blizko pri Detected.
        var interrupted = HeldHuntRig();
        interrupted.World.AddEntity("clovek-1", 5, 0, WorldEntityKind.Threat);
        interrupted.Perception.Perceived = new[]
        {
            new PerceivedEntity("jelen-1", 0.9, RelationKind.Unlisted),
            new PerceivedEntity("clovek-1", 0.9, RelationKind.Threat),
        };
        interrupted.Perception.Phase = AwarenessPhase.Detected;
        interrupted.Decision.NotifyEvent(5, DecisionEventKind.Detected);
        T.Is(interrupted.Decision.GetCurrentIntent(5)?.ActivityId == ActivityIds.Escape
            && interrupted.Decision.ExportState().DeferredAction.Length == 0,
            "L1 drzeny lov prerusi do Escape a lov se neulozi jako odlozeny (OPEN.14 B)");

        // L2 drzeny lov prerusi a lov se odlozi.
        var exhausted = HeldHuntRig();
        exhausted.Needs.AddFatigue(1, 60);
        T.Is(exhausted.Needs.FatigueStage >= FatigueStage.FullyExhausted,
            "nastaveni testu: unava na prahu L2");
        exhausted.Decision.Update(10);
        T.Is(exhausted.Decision.GetCurrentIntent(10)?.ActivityId == ActivityIds.Rest
            && exhausted.Decision.ExportState().DeferredAction == ActivityIds.Hunt,
            "L2 vynuceny Rest drzeny lov prerusi a lov se odlozi");

        // Duvod neuspechu lovu u WorkflowFailed zapise IntentCompleted s duvodem.
        var failed = HeldHuntRig();
        failed.Decision.NotifyEvent(5, DecisionEventKind.WorkflowFailed,
            completionReason: CompletionReason.HuntGivenUpFatigue);
        T.Is(HuntEvents(failed).Any(e => e.EventId == DecisionEvents.IntentCompleted
                && e.ActivityId == ActivityIds.Hunt
                && e.CompletionReason == CompletionReason.HuntGivenUpFatigue
                && e.Producer == ModuleIds.Activities),
            "WorkflowFailed s duvodem vzdani zapise IntentCompleted s timto duvodem");

        // Bez duvodu se IntentCompleted nezapise (hashe existujicich testu).
        var plain = HeldHuntRig();
        plain.Decision.NotifyEvent(5, DecisionEventKind.WorkflowFailed);
        T.Is(!HuntEvents(plain).Any(e => e.EventId == DecisionEvents.IntentCompleted),
            "WorkflowFailed bez duvodu IntentCompleted nezapise jako driv");

        // Jine duvody u WorkflowFailed dal konci vyjimkou.
        var invalid = HeldHuntRig();
        T.Is(Throws<ArgumentException>(() => invalid.Decision.NotifyEvent(5,
                DecisionEventKind.WorkflowFailed, completionReason: CompletionReason.Caught))
            && Throws<ArgumentException>(() => invalid.Decision.NotifyEvent(5,
                DecisionEventKind.Detected, completionReason: CompletionReason.SearchTimeout)),
            "duvod Caught u WorkflowFailed a duvod lovu u Detected se odmitnou");
    }

    static void HuntConfiguration()
    {
        T.Section("M06 rez 4A: konfigurace lovu a uplnost slozeni pro Hunt");
        var defaults = new ActivitiesConfiguration(new[] { ActivityIds.Hunt });
        T.Is(defaults.HuntPauseTicks == 3000 && defaults.HuntMaxChaseTicks == 1800
            && defaults.SearchLimitTicks == 300 && defaults.StalkMaxTicks == 1200
            && defaults.StalkSneakDistanceM == 50 && defaults.LungeRangeM == 10
            && defaults.CatchRangeM == 2 && defaults.PreyFleeSpeedThresholdMS == 2.0
            && defaults.HuntApproachMode == MovementMode.Walk
            && defaults.HuntStalkMode == MovementMode.Sneak
            && defaults.HuntChaseMode == MovementMode.Sprint,
            "vychozi parametry lovu podle planu rezu 4 (pauza 3000, strop plizeni 1200, pasma 50 m)");

        var hunt = new[] { ActivityIds.Hunt };
        T.Is(Throws<ArgumentOutOfRangeException>(() =>
                new ActivitiesConfiguration(hunt, huntPauseTicks: 0)),
            "pauza lovu 0 se odmitne");
        T.Is(Throws<ArgumentOutOfRangeException>(() =>
                new ActivitiesConfiguration(hunt, huntMaxChaseTicks: 1199))
            && Throws<ArgumentOutOfRangeException>(() =>
                new ActivitiesConfiguration(hunt, huntMaxChaseTicks: 3001)),
            "strop stihani mimo 1200 az 3000 tiku se odmitne");
        T.Is(Throws<ArgumentOutOfRangeException>(() =>
                new ActivitiesConfiguration(hunt, searchLimitTicks: 0))
            && Throws<ArgumentOutOfRangeException>(() =>
                new ActivitiesConfiguration(hunt, stalkMaxTicks: 0)),
            "limit hledani a strop plizeni 0 se odmitnou");
        T.Is(Throws<ArgumentOutOfRangeException>(() =>
                new ActivitiesConfiguration(hunt, catchRangeM: 11, lungeRangeM: 10))
            && Throws<ArgumentOutOfRangeException>(() =>
                new ActivitiesConfiguration(hunt, lungeRangeM: 11))
            && Throws<ArgumentOutOfRangeException>(() =>
                new ActivitiesConfiguration(hunt, catchRangeM: 0)),
            "dosahy mimo 0 < ulovek <= vypad <= 10 se odmitnou");
        T.Is(Throws<ArgumentOutOfRangeException>(() =>
                new ActivitiesConfiguration(hunt, stalkSneakDistanceM: 5)),
            "hranice pasem pod dosahem vypadku se odmitne");
        T.Is(Throws<ArgumentOutOfRangeException>(() =>
                new ActivitiesConfiguration(hunt, preyFleeSpeedThresholdMS: -1))
            && Throws<ArgumentOutOfRangeException>(() =>
                new ActivitiesConfiguration(hunt, huntChaseMode: (MovementMode)99)),
            "zaporny prah uteku koristi a neznamy rezim lovu se odmitnou");
        // Parametry lovu se validuji vzdy, i kdyz se Hunt neprovadi.
        T.Is(Throws<ArgumentOutOfRangeException>(() =>
                new ActivitiesConfiguration(new[] { ActivityIds.Rest }, huntPauseTicks: -1)),
            "neplatny parametr lovu se odmitne i bez provadeneho Hunt");

        // Slozeni: Hunt vyzaduje svet, pohyb a vnimani, chyba pri konstrukci.
        T.Is(Throws<ArgumentException>(() => Build(
                HuntDecisionActivities(), HuntExecutedActivities(),
                withPerception: true, withWorld: false)),
            "Hunt bez IWorldQuery se odmitne pri sestaveni");
        T.Is(Throws<ArgumentException>(() => Build(
                HuntDecisionActivities(), HuntExecutedActivities(),
                withPerception: true, withMovement: false)),
            "Hunt bez modulu pohyb se odmitne pri sestaveni");
        T.Is(Throws<ArgumentException>(() => Build(
                HuntDecisionActivities(), new[] { ActivityIds.Hunt, ActivityIds.Feed, ActivityIds.Rest })),
            "Hunt bez modulu vnimani se odmitne pri sestaveni");
    }

    static void HuntDecisionConfiguration()
    {
        T.Section("M06 rez 4A: rozhodovaci konfigurace lovu (TreatUnlistedAsThreat, Fatigued)");

        // Predator (false): detekovana korist mimo seznamy nespusti L1 a
        // TargetInDanger nevyraadi Hunt, i kdyz je cil na poloze koristi.
        var wolf = BuildWolf();
        PerceivePrey(wolf, 5);
        wolf.Perception.Phase = AwarenessPhase.Detected;
        T.Is(wolf.Decision.CheckLayers(0).Layer == DecisionLayer.Layer3Utility,
            "vlk s TreatUnlistedAsThreat=false pred detekovanou koristi neutika (zadne L1)");
        wolf.Decision.SelectIntent(0);
        var wolfHunt = TraceFor(wolf, 0, ActivityIds.Hunt);
        T.Is(wolf.Decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Hunt
            && wolfHunt is { Admissible: true },
            "vlk pri Detected zvoli Hunt, TargetInDanger mu ho nevyraadi");

        // Placha korist (true, vychozi): stejne nastaveni spusti L1 jako v rezech 1 az 3B.
        var deerLike = BuildWolf(treatUnlistedAsThreat: true);
        PerceivePrey(deerLike, 5);
        deerLike.Perception.Phase = AwarenessPhase.Detected;
        T.Is(deerLike.Decision.CheckLayers(0).Layer == DecisionLayer.Layer1Escape,
            "s TreatUnlistedAsThreat=true detekovana entita mimo seznamy dal spousti L1");
        deerLike.Decision.SelectIntent(0);
        T.Is(deerLike.Decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Escape,
            "s TreatUnlistedAsThreat=true se pri Detected voli Escape jako driv");

        // Skutecna hrozba (blacklist, Threat) je hrozbou i u predatora.
        var threatened = BuildWolf();
        PerceivePrey(threatened, 20);
        threatened.World.AddEntity("clovek-1", 5, 0, WorldEntityKind.Threat);
        threatened.Perception.Perceived = new[]
        {
            new PerceivedEntity("jelen-1", 0.9, RelationKind.Unlisted),
            new PerceivedEntity("clovek-1", 0.9, RelationKind.Threat),
        };
        threatened.Perception.Phase = AwarenessPhase.Detected;
        T.Is(threatened.Decision.CheckLayers(0).Layer == DecisionLayer.Layer1Escape,
            "hrozba se vztahem Threat spusti L1 i u predatora");
        threatened.Decision.SelectIntent(0);
        var threatenedHunt = TraceFor(threatened, 0, ActivityIds.Hunt);
        T.Is(threatenedHunt is { Admissible: false, Rejection: RejectionReason.TargetInDanger },
            "cil lovu v nebezpecne zone skutecne hrozby vyraadi TargetInDanger i u predatora");

        // Unaveny lovec: Tired a vys Hunt nepripustny s duvodem Fatigued.
        var tired = BuildWolf(fatiguePoints: 19);
        PerceivePrey(tired, 20);
        T.Is(tired.Needs.FatigueStage == FatigueStage.Tired,
            "nastaveni testu: 19 bodu unavy pri vydrzi 18 je stupen Tired (pomer nad 1)");
        tired.Decision.SelectIntent(0);
        var tiredHunt = TraceFor(tired, 0, ActivityIds.Hunt);
        T.Is(tiredHunt is { Admissible: false, Rejection: RejectionReason.Fatigued }
            && tired.Decision.GetCurrentIntent(0)?.ActivityId != ActivityIds.Hunt,
            "Hunt ve stupni Tired je nepripustny s duvodem Fatigued");
        var rested = BuildWolf(fatiguePoints: 18);
        PerceivePrey(rested, 20);
        rested.Decision.SelectIntent(0);
        var restedHunt = TraceFor(rested, 0, ActivityIds.Hunt);
        T.Is(rested.Needs.FatigueStage == FatigueStage.Rested
            && restedHunt is { Admissible: true },
            "Hunt ve stupni Rested je pripustny");

        // Hranice vzdani honu je podle specifikace jen Tired.
        T.Is(Throws<ArgumentOutOfRangeException>(() => new DecisionConfiguration(
                new[] { ActivityCatalog.DefinitionFor(ActivityIds.Idle) },
                huntGiveUpFatigueStage: FatigueStage.Exhausted)),
            "HuntGiveUpFatigueStage jiny nez Tired se odmitne");
        T.Is(!ReferenceCreatures.WolfDecision.TreatUnlistedAsThreat
            && ReferenceCreatures.WolfDecision.HuntGiveUpFatigueStage == FatigueStage.Tired,
            "referencni vlk ma TreatUnlistedAsThreat=false a hranici vzdani Tired");
    }

    static string[] HuntDecisionActivities() =>
        new[] { ActivityIds.Feed, ActivityIds.Hunt, ActivityIds.Rest, ActivityIds.Idle };

    static string[] HuntExecutedActivities() =>
        new[] { ActivityIds.Feed, ActivityIds.Hunt, ActivityIds.Escape, ActivityIds.Rest };

    static ActivitiesConfiguration HuntActivities(
        long stalkMaxTicks = 1200, long huntMaxChaseTicks = 1800, long searchLimitTicks = 300)
        => new(new[] { ActivityIds.Feed, ActivityIds.Hunt, ActivityIds.Escape, ActivityIds.Drink, ActivityIds.Rest },
            drinkEffectPointsPerGameHour: 30, feedEffectPointsPerGameHour: 30, stalkMaxTicks: stalkMaxTicks,
            huntMaxChaseTicks: huntMaxChaseTicks, searchLimitTicks: searchLimitTicks);

    /// <summary>Potřeby lovce s nastavitelnou zásobou a sazbou sprintu pro testy stíhání.</summary>
    static SpeciesNeeds HuntNeeds(double sprintSecondsPerPoint, double sprintFatigueRate,
        double sprintRecoverySeconds)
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
            new ReferenceNeedRates(48, 24), hungerTimeMultiplier: 2, thirstTimeMultiplier: 1,
            new FatigueRates(0, 1, 2, run: 30, trot: 18, mentalWork: 0, sprint: sprintFatigueRate),
            nightWakeRate: 0.5, nightWakeFatigueMult: 0,
            fullSleepBaseHours: 8, restEffectFactor: 0.5,
            sprintSecondsPerPoint: sprintSecondsPerPoint,
            sprintRecoverySeconds: sprintRecoverySeconds, thresholds, thresholds);
    }

    static void HuntSearch()
    {
        T.Section("M06 rez 4A: WF.Hunt hledani na miste a limit hledani");
        // Korist vnimana: hlad -> hledani -> vnimana -> utika -> plizeni.
        var seen = BuildWolf();
        PerceivePrey(seen, 30);
        seen.Decision.SelectIntent(0);
        var first = seen.Activities.StepActivity(0, Terrain);
        T.Is(first.WorkflowStep == "ST.Hunt.plizeni"
            && HuntTransitionIds(seen).Contains("TR.Hunt.01")
            && HuntTransitionIds(seen).Contains("TR.Hunt.05")
            && HuntTransitionIds(seen).Contains("TR.Hunt.06")
            && HuntTransitionIds(seen).Contains("TR.Hunt.20"),
            "vnimana neutikajici korist vede pres hledani a utika do plizeni");

        // Korist po vyberu zmizi z vnimani: lovec stoji na miste, nechodi
        // k poloze nevidene koristi ze sveta a ticha smycka nic nezapise.
        var rig = BuildWolf();
        PerceivePrey(rig, 30);
        rig.Decision.SelectIntent(0);
        rig.Perception.Perceived = Array.Empty<PerceivedEntity>();
        var searching = rig.Activities.StepActivity(0, Terrain);
        var transitionsAfterEntry = HuntTransitionIds(rig).Count;
        rig.Activities.StepActivity(100, Terrain);
        rig.Activities.StepActivity(299, Terrain);
        T.Is(searching.WorkflowStep == "ST.Hunt.hledani"
            && rig.Movement.PositionX == 0 && !rig.Movement.HasMoveTarget
            && HuntTransitionIds(rig).Count == transitionsAfterEntry,
            "hledani bez vnimani stoji na miste a ticha smycka nezapise zadny prechod");
        var ended = rig.Activities.StepActivity(300, Terrain);
        T.Is(ended.Outcome == ActivityOutcome.Failed && ended.WorkflowStep == "ST.Hunt.m06"
            && HuntTransitionIds(rig).Contains("TR.Hunt.74")
            && HuntEvents(rig).Any(e => e.EventId == DecisionEvents.IntentCompleted
                && e.CompletionReason == CompletionReason.SearchTimeout)
            && rig.Decision.ExportState().HuntPauseUntilTick == -1,
            "limit hledani 300 tiku konci SearchTimeout bez pauzy lovu");

        // Korist se behem hledani objevi: lov pokracuje plizenim.
        var appears = BuildWolf();
        PerceivePrey(appears, 30);
        appears.Decision.SelectIntent(0);
        appears.Perception.Perceived = Array.Empty<PerceivedEntity>();
        appears.Activities.StepActivity(0, Terrain);
        appears.Perception.Perceived = new[] { new PerceivedEntity("jelen-1", 0.9, RelationKind.Unlisted) };
        var continued = appears.Activities.StepActivity(10, Terrain);
        T.Is(continued.WorkflowStep == "ST.Hunt.plizeni",
            "korist objevena behem hledani vede do plizeni");
    }

    static void HuntStalk()
    {
        T.Section("M06 rez 4A: WF.Hunt plizeni ve dvou pasmech, strop a vzdani");
        // Pasma: nad 50 m Walk, na 50 m a pod Sneak, prepnuti na hranici.
        var bands = BuildWolf();
        PerceivePrey(bands, 60);
        bands.Decision.SelectIntent(0);
        bands.Activities.StepActivity(0, Terrain);
        var walkMode = bands.Movement.MovementMode;
        bands.World.MoveEntity("jelen-1", bands.Movement.PositionX + 50, 0);
        bands.Activities.StepActivity(1, Terrain);
        var sneakMode = bands.Movement.MovementMode;
        bands.World.MoveEntity("jelen-1", bands.Movement.PositionX + 51, 0);
        bands.Activities.StepActivity(2, Terrain);
        T.Is(walkMode == MovementMode.Walk && sneakMode == MovementMode.Sneak
            && bands.Movement.MovementMode == MovementMode.Walk,
            "priblizeni nad 50 m rezim Walk, na 50 m Sneak, nad hranici zase Walk");

        // Ticha smycka plizeni nezapise zadny prechod.
        var silent = BuildWolf();
        PerceivePrey(silent, 30);
        silent.Decision.SelectIntent(0);
        silent.Activities.StepActivity(0, Terrain);
        var silentCount = HuntTransitionIds(silent).Count;
        for (long tick = 1; tick <= 50; tick++) silent.Activities.StepActivity(tick, Terrain);
        T.Is(HuntTransitionIds(silent).Count == silentCount
            && silent.Decision.GetCurrentIntent(50)?.WorkflowStep == "ST.Hunt.plizeni",
            "ustalene plizeni nezapise za tik zadny prechod (ticha smycka)");

        // Korist zacne utikat: plizeni -> blizko -> vsimla -> stihani.
        var fleeing = BuildWolf();
        PerceivePrey(fleeing, 30);
        fleeing.Decision.SelectIntent(0);
        fleeing.Activities.StepActivity(0, Terrain);
        fleeing.World.SetEntitySpeed("jelen-1", 9.3);
        var chase = fleeing.Activities.StepActivity(1, Terrain);
        T.Is(chase.WorkflowStep == "ST.Hunt.stihani"
            && HuntTransitionIds(fleeing).Contains("TR.Hunt.34")
            && HuntTransitionIds(fleeing).Contains("TR.Hunt.36")
            && HuntTransitionIds(fleeing).Contains("TR.Hunt.37"),
            "utikajici korist pri plizeni vede do stihani");

        // Ztrata koristi z vnimani pri plizeni: vzdani a pauza 3 000 tiku.
        var lost = BuildWolf();
        PerceivePrey(lost, 30);
        lost.Decision.SelectIntent(0);
        lost.Activities.StepActivity(0, Terrain);
        lost.Perception.Perceived = Array.Empty<PerceivedEntity>();
        var givenUp = lost.Activities.StepActivity(1, Terrain);
        T.Is(givenUp.Outcome == ActivityOutcome.Failed
            && HuntTransitionIds(lost).Contains("TR.Hunt.39")
            && HuntTransitionIds(lost).Contains("TR.Hunt.65")
            && HuntTransitionIds(lost).Contains("TR.Hunt.66")
            && HuntEvents(lost).Any(e => e.CompletionReason == CompletionReason.HuntGivenUpPerceptionLost)
            && lost.Decision.ExportState().HuntPauseUntilTick == 3001,
            "ztrata koristi pri plizeni: vzdani s duvodem a pauza do tiku 3001");

        // Korist vnimana, ale mimo svet: stejne vzdani (R4-09).
        var outOfWorld = BuildWolf();
        PerceivePrey(outOfWorld, 30);
        outOfWorld.Decision.SelectIntent(0);
        outOfWorld.Activities.StepActivity(0, Terrain);
        outOfWorld.World.RemoveEntity("jelen-1");
        var outResult = outOfWorld.Activities.StepActivity(1, Terrain);
        T.Is(outResult.Outcome == ActivityOutcome.Failed
            && HuntEvents(outOfWorld).Any(e => e.CompletionReason == CompletionReason.HuntGivenUpPerceptionLost),
            "korist mimo svet pri plizeni je ztrata vnimani s pauzou");

        // Strop plizeni se meri az v pasmu Sneak: v pasmu Walk se nevzda.
        var stalkCap = BuildWolf(activitiesConfiguration: HuntActivities(stalkMaxTicks: 10));
        PerceivePrey(stalkCap, 60);
        stalkCap.Decision.SelectIntent(0);
        ActivityStepResult stalkResult = default;
        for (long tick = 0; tick <= 20; tick++)
            stalkResult = stalkCap.Activities.StepActivity(tick, Terrain);
        var walkHeld = stalkResult.Outcome == ActivityOutcome.InProgress;
        stalkCap.World.MoveEntity("jelen-1", stalkCap.Movement.PositionX + 40, 0);
        for (long tick = 21; tick <= 31; tick++)
            stalkResult = stalkCap.Activities.StepActivity(tick, Terrain);
        T.Is(walkHeld && stalkResult.Outcome == ActivityOutcome.Failed
            && HuntEvents(stalkCap).Any(e => e.CompletionReason == CompletionReason.HuntGivenUpStalkTimeout)
            && stalkCap.Decision.ExportState().HuntPauseUntilTick == 31 + 3000,
            "strop plizeni 10 tiku se meri az v pasmu Sneak, pak vzdani s pauzou");

        // Pokles do Tired behem plizeni: vzdani uz v plizeni (O4-06).
        var tired = BuildWolf();
        PerceivePrey(tired, 30);
        tired.Decision.SelectIntent(0);
        tired.Activities.StepActivity(0, Terrain);
        tired.Needs.AddFatigue(1, 19);
        var tiredResult = tired.Activities.StepActivity(1, Terrain);
        T.Is(tiredResult.Outcome == ActivityOutcome.Failed
            && HuntEvents(tired).Any(e => e.CompletionReason == CompletionReason.HuntGivenUpFatigue),
            "pokles do Tired behem plizeni vzda lov s duvodem HuntGivenUpFatigue");

        // Priblizeni ke stojici koristi ze 150 m neskonci vzdanim kvuli stropu.
        var approach = BuildWolf();
        PerceivePrey(approach, 150);
        approach.Decision.SelectIntent(0);
        ActivityStepResult approachResult = default;
        var approachTick = 0L;
        var guard = 0;
        do
        {
            approachResult = approach.Activities.StepActivity(approachTick, Terrain);
            approach.Needs.Update(approachTick);
            approachTick++;
        } while (approachResult.WorkflowStep != "ST.Hunt.vypad" && ++guard < 3000);
        T.Is(approachResult.WorkflowStep == "ST.Hunt.vypad"
            && approachResult.Outcome == ActivityOutcome.InProgress,
            $"priblizeni ze 150 m dojde do vypadku bez vzdani ({approachTick} tiku)");
    }

    static HuntRig LungeRig()
    {
        var rig = BuildWolf();
        PerceivePrey(rig, 9);
        rig.Decision.SelectIntent(0);
        rig.Activities.StepActivity(0, Terrain);
        rig.Activities.StepActivity(1, Terrain);
        return rig;
    }

    static void HuntLunge()
    {
        T.Section("M06 rez 4A: WF.Hunt vypad, ulovek, TR.Hunt.79 a TR.Hunt.80");
        var rig = LungeRig();
        T.Is(rig.Decision.GetCurrentIntent(1)?.WorkflowStep == "ST.Hunt.vypad"
            && HuntTransitionIds(rig).Contains("TR.Hunt.34")
            && HuntTransitionIds(rig).Contains("TR.Hunt.35")
            && rig.Activities.ExportState().ChaseStartedTick == 1,
            "plizeni v dosahu vypadku prejde do vypad a chase_started_tick je tik vstupu");

        // Vypad sprintem az k ulovku v dosahu CatchRangeM.
        ActivityStepResult result = default;
        var tick = 1L;
        var guard = 0;
        do
        {
            tick++;
            result = rig.Activities.StepActivity(tick, Terrain);
        } while (result.Outcome == ActivityOutcome.InProgress && ++guard < 100);
        T.Is(result.Outcome == ActivityOutcome.Caught && result.WorkflowStep == "ST.Hunt.ulovek"
            && HuntTransitionIds(rig).Contains("TR.Hunt.41")
            && HuntTransitionIds(rig).Contains("TR.Hunt.42")
            && HuntTransitionIds(rig).Contains("TR.Hunt.45")
            && HuntTransitionIds(rig).Contains("TR.Hunt.52"),
            "vypad dosahne ulovku pres boj a uloveni bez hodu");

        // Korist utika a vzdalenost roste nad dosah vypadku: TR.Hunt.79 do stihani,
        // chase_started_tick se neprepisuje.
        var fleeing = LungeRig();
        fleeing.World.MoveEntity("jelen-1", fleeing.Movement.PositionX + 15, 0, speedMS: 9.3);
        var chase = fleeing.Activities.StepActivity(2, Terrain);
        T.Is(chase.WorkflowStep == "ST.Hunt.stihani"
            && HuntTransitionIds(fleeing).Contains("TR.Hunt.79")
            && fleeing.Activities.ExportState().ChaseStartedTick == 1,
            "utek koristi z vypadku vede TR.Hunt.79 do stihani bez prepsani chase_started_tick");

        // Vzdani z vypadku TR.Hunt.80 v poradi vnimani, unava, cas.
        var lost = LungeRig();
        lost.Perception.Perceived = Array.Empty<PerceivedEntity>();
        var lostResult = lost.Activities.StepActivity(2, Terrain);
        T.Is(lostResult.Outcome == ActivityOutcome.Failed
            && HuntTransitionIds(lost).Contains("TR.Hunt.80")
            && HuntEvents(lost).Any(e => e.CompletionReason == CompletionReason.HuntGivenUpPerceptionLost),
            "ztrata vnimani ve vypadku vzda hon TR.Hunt.80");
        var tired = LungeRig();
        tired.Needs.AddFatigue(2, 19);
        var tiredResult = tired.Activities.StepActivity(2, Terrain);
        T.Is(tiredResult.Outcome == ActivityOutcome.Failed
            && HuntTransitionIds(tired).Contains("TR.Hunt.80")
            && HuntEvents(tired).Any(e => e.CompletionReason == CompletionReason.HuntGivenUpFatigue),
            "unava Tired ve vypadku vzda hon TR.Hunt.80");
        var timeout = BuildWolf(activitiesConfiguration: HuntActivities(huntMaxChaseTicks: 1200));
        PerceivePrey(timeout, 9);
        timeout.Decision.SelectIntent(0);
        timeout.Activities.StepActivity(0, Terrain);
        timeout.Activities.StepActivity(1, Terrain);
        var timeoutResult = timeout.Activities.StepActivity(1201, Terrain);
        T.Is(timeoutResult.Outcome == ActivityOutcome.Failed
            && HuntEvents(timeout).Any(e => e.CompletionReason == CompletionReason.HuntGivenUpTimeout),
            "casovy strop honu ve vypadku vzda hon s duvodem HuntGivenUpTimeout");

        // Ulovek ma prednost pred vzdanim v temze tiku.
        var priority = LungeRig();
        priority.World.MoveEntity("jelen-1", priority.Movement.PositionX + 1.5, 0);
        priority.Needs.AddFatigue(2, 19);
        priority.Perception.Perceived = Array.Empty<PerceivedEntity>();
        var priorityResult = priority.Activities.StepActivity(2, Terrain);
        T.Is(priorityResult.Outcome == ActivityOutcome.Caught,
            "korist v dosahu ulovku se chyta i pri unave a ztrate vnimani v temze tiku");
    }

    static void HuntChase()
    {
        T.Section("M06 rez 4A: WF.Hunt stihani, ulovek dosazenim a tri vzdani");
        // Utikajici korist rovnou do stihani, ulovek dosazenim.
        var rig = BuildWolf();
        PerceivePrey(rig, 30, speedMS: 5);
        rig.Decision.SelectIntent(0);
        var first = rig.Activities.StepActivity(0, Terrain);
        ActivityStepResult result = first;
        var tick = 0L;
        var guard = 0;
        while (result.Outcome == ActivityOutcome.InProgress && ++guard < 200)
        {
            tick++;
            result = rig.Activities.StepActivity(tick, Terrain);
        }
        T.Is(first.WorkflowStep == "ST.Hunt.stihani" && HuntTransitionIds(rig).Contains("TR.Hunt.19")
            && result.Outcome == ActivityOutcome.Caught
            && HuntTransitionIds(rig).Contains("TR.Hunt.56")
            && HuntTransitionIds(rig).Contains("TR.Hunt.57")
            && HuntTransitionIds(rig).Contains("TR.Hunt.43"),
            "stihani utikajici koristi konci ulovkem dosazenim");

        // Ticha smycka stihani nezapise zadny prechod.
        var silent = BuildWolf();
        PerceivePrey(silent, 100, speedMS: 5);
        silent.Decision.SelectIntent(0);
        silent.Activities.StepActivity(0, Terrain);
        var silentCount = HuntTransitionIds(silent).Count;
        for (long t = 1; t <= 20; t++)
        {
            silent.World.MoveEntity("jelen-1", silent.Movement.PositionX + 50, 0, speedMS: 5);
            silent.Activities.StepActivity(t, Terrain);
        }
        T.Is(HuntTransitionIds(silent).Count == silentCount,
            "ustalene stihani nezapise za tik zadny prechod (ticha smycka)");

        // Vzdani ztratu vnimani, unavou a casovym stropem, kazde zvlast.
        var lost = BuildWolf();
        PerceivePrey(lost, 30, speedMS: 5);
        lost.Decision.SelectIntent(0);
        lost.Activities.StepActivity(0, Terrain);
        lost.Perception.Perceived = Array.Empty<PerceivedEntity>();
        var lostResult = lost.Activities.StepActivity(1, Terrain);
        T.Is(lostResult.Outcome == ActivityOutcome.Failed
            && HuntTransitionIds(lost).Contains("TR.Hunt.59")
            && HuntEvents(lost).Any(e => e.CompletionReason == CompletionReason.HuntGivenUpPerceptionLost),
            "stihani vzda ztratu vnimani pres vz_vnimani");
        var tired = BuildWolf();
        PerceivePrey(tired, 30, speedMS: 5);
        tired.Decision.SelectIntent(0);
        tired.Activities.StepActivity(0, Terrain);
        tired.Needs.AddFatigue(1, 19);
        var tiredResult = tired.Activities.StepActivity(1, Terrain);
        T.Is(tiredResult.Outcome == ActivityOutcome.Failed
            && HuntTransitionIds(tired).Contains("TR.Hunt.61")
            && HuntEvents(tired).Any(e => e.CompletionReason == CompletionReason.HuntGivenUpFatigue),
            "stihani vzda unavou Tired pres unava");
        var timeout = BuildWolf(activitiesConfiguration: HuntActivities(huntMaxChaseTicks: 1200));
        PerceivePrey(timeout, 30, speedMS: 5);
        timeout.Decision.SelectIntent(0);
        timeout.Activities.StepActivity(0, Terrain);
        timeout.World.MoveEntity("jelen-1", timeout.Movement.PositionX + 50, 0, speedMS: 5);
        var timeoutResult = timeout.Activities.StepActivity(1200, Terrain);
        T.Is(timeoutResult.Outcome == ActivityOutcome.Failed
            && HuntTransitionIds(timeout).Contains("TR.Hunt.63")
            && HuntEvents(timeout).Any(e => e.CompletionReason == CompletionReason.HuntGivenUpTimeout),
            "stihani vzda casovym stropem pres vz_cas");

        // Prazdny sprint zvlast: mala zasoba sprintu, unava zustava Rested.
        var emptySprint = BuildWolf(needsSpecies: HuntNeeds(0.01, 60, 100000));
        PerceivePrey(emptySprint, 30, speedMS: 5);
        emptySprint.Decision.SelectIntent(0);
        ActivityStepResult sprintResult = default;
        guard = 0;
        for (long t = 0; t < 100 && sprintResult.Outcome != ActivityOutcome.Failed; t++)
        {
            emptySprint.World.MoveEntity("jelen-1", emptySprint.Movement.PositionX + 30, 0, speedMS: 5);
            sprintResult = emptySprint.Activities.StepActivity(t, Terrain);
            emptySprint.Needs.Update(t);
            guard++;
        }
        T.Is(sprintResult.Outcome == ActivityOutcome.Failed
            && emptySprint.Needs.SprintStamina <= 0
            && emptySprint.Needs.FatigueStage == FatigueStage.Rested
            && HuntEvents(emptySprint).Any(e => e.CompletionReason == CompletionReason.HuntGivenUpFatigue),
            "stihani vzda prazdnym sprintem i ve stupni Rested");

        // Dosazeni v temze tiku jako unava je ulovek, ne vzdani.
        var priority = BuildWolf();
        PerceivePrey(priority, 30, speedMS: 5);
        priority.Decision.SelectIntent(0);
        priority.Activities.StepActivity(0, Terrain);
        priority.World.MoveEntity("jelen-1", priority.Movement.PositionX + 1.5, 0, speedMS: 5);
        priority.Needs.AddFatigue(1, 19);
        var priorityResult = priority.Activities.StepActivity(1, Terrain);
        T.Is(priorityResult.Outcome == ActivityOutcome.Caught,
            "dosazeni koristi v temze tiku jako unava Tired je ulovek");
    }

    static void HuntPauseTrace()
    {
        T.Section("M06 rez 4A: pauza lovu v trace a jeji uplynuti");
        var rig = BuildWolf(activitiesConfiguration: HuntActivities(stalkMaxTicks: 5));
        PerceivePrey(rig, 40);
        rig.Decision.SelectIntent(0);
        ActivityStepResult result = default;
        for (long tick = 0; tick <= 5; tick++)
            result = rig.Activities.StepActivity(tick, Terrain);
        var paused = TraceFor(rig, 5, ActivityIds.Hunt);
        T.Is(result.Outcome == ActivityOutcome.Failed
            && paused is { Admissible: false, Rejection: RejectionReason.HuntPaused },
            "po vzdani je Hunt v trace nepripustny s duvodem HuntPaused");
        rig.Decision.SelectIntent(3004);
        var stillPaused = TraceFor(rig, 3004, ActivityIds.Hunt);
        rig.Decision.SelectIntent(3005);
        var admissible = TraceFor(rig, 3005, ActivityIds.Hunt);
        T.Is(stillPaused is { Rejection: RejectionReason.HuntPaused }
            && admissible is { Admissible: true }
            && rig.Decision.GetCurrentIntent(3005)?.ActivityId == ActivityIds.Hunt,
            "po uplynuti pauzy 3 000 tiku je Hunt znovu pripustny");

        // Preruseni L1 ani L2 pauzu nenasazuje.
        var l1 = BuildWolf();
        PerceivePrey(l1, 30, speedMS: 5);
        l1.Decision.SelectIntent(0);
        l1.Activities.StepActivity(0, Terrain);
        l1.World.AddEntity("clovek-1", 5, 0, WorldEntityKind.Threat);
        l1.Perception.Perceived = new[]
        {
            new PerceivedEntity("jelen-1", 0.9, RelationKind.Unlisted),
            new PerceivedEntity("clovek-1", 0.9, RelationKind.Threat),
        };
        l1.Perception.Phase = AwarenessPhase.Detected;
        l1.Decision.NotifyEvent(1, DecisionEventKind.Detected);
        T.Is(l1.Decision.GetCurrentIntent(1)?.ActivityId == ActivityIds.Escape
            && l1.Decision.ExportState().HuntPauseUntilTick == -1
            && l1.Decision.ExportState().DeferredAction.Length == 0,
            "preruseni lovu vrstvou L1 pauzu nenasadi a lov neodlozi");
        var l2 = BuildWolf();
        PerceivePrey(l2, 30, speedMS: 5);
        l2.Decision.SelectIntent(0);
        l2.Activities.StepActivity(0, Terrain);
        l2.Needs.AddFatigue(1, 60);
        l2.Decision.Update(10);
        T.Is(l2.Decision.GetCurrentIntent(10)?.ActivityId == ActivityIds.Rest
            && l2.Decision.ExportState().DeferredAction == ActivityIds.Hunt
            && l2.Decision.ExportState().HuntPauseUntilTick == -1,
            "preruseni lovu vrstvou L2 pauzu nenasadi a lov odlozi");
    }

    /// <summary>
    /// DOCASNY test pauzy po ulovku (plan rezu 4 sekce 4.6): po zavedeni
    /// krmeni v rezu 5 ma tento test selhat a donutit pauzu vedome odstranit.
    /// </summary>
    static void HuntCatchTemporaryPause()
    {
        T.Section("M06 rez 5A: ulovek, mrtvola a Feed misto docasne pauzy po ulovku");
        var rig = BuildWolf(hunger: 80);
        PerceivePrey(rig, 9);
        rig.Decision.SelectIntent(0);
        ActivityStepResult result = default;
        var tick = 0L;
        var guard = 0;
        do
        {
            result = rig.Activities.StepActivity(tick, Terrain);
            tick++;
        } while (result.Outcome == ActivityOutcome.InProgress && ++guard < 100);
        rig.Perception.Perceived = Array.Empty<PerceivedEntity>();
        rig.Decision.SelectIntent(tick);
        var hunt = TraceFor(rig, tick, ActivityIds.Hunt);
        var feed = TraceFor(rig, tick, ActivityIds.Feed);
        T.Is(result.Outcome == ActivityOutcome.Caught
            && HuntEvents(rig).Any(e => e.EventId == DecisionEvents.IntentCompleted
                && e.CompletionReason == CompletionReason.Caught)
            && rig.Needs.Hunger >= 80 && rig.Needs.Hunger < 80.1,
            "ulovek ma outcome Caught a hlad ulovkem neklesne");
        T.Is(hunt is null or { Admissible: true, Rejection: not RejectionReason.HuntPaused },
            "po ulovku Hunt neni HuntPaused (trace: " + hunt?.Rejection + ")");
        T.Is(rig.World.TryGetNearestResource(ResourceKind.Carcass, rig.Movement.PositionX,
                rig.Movement.PositionZ, out var carcass) && carcass.Available && carcass.RemainingMassKg > 0,
            "po ulovku existuje mrtvola");
        T.Is(feed is { Admissible: true, Selected: true }
            && rig.Decision.GetCurrentIntent(tick)?.ActivityId == ActivityIds.Feed,
            "po ulovku zviti Feed");
    }

    static void HuntStateMidChase()
    {
        T.Section("M06 rez 4A: ulozeni a obnoveni stavu rozhodovani a cinnosti uprostred stihani");
        var rig = BuildWolf();
        PerceivePrey(rig, 30, speedMS: 5);
        rig.Decision.SelectIntent(0);
        for (long tick = 0; tick <= 5; tick++) rig.Activities.StepActivity(tick, Terrain);
        var decisionState = rig.Decision.ExportState();
        var activitiesState = rig.Activities.ExportState();
        T.Is(decisionState.WorkflowStep == "ST.Hunt.stihani" && activitiesState.ChaseStartedTick == 0,
            "stav uprostred stihani nese krok stihani a chase_started_tick");

        var restored = BuildWolf();
        PerceivePrey(restored, 30, speedMS: 5);
        restored.Decision.ImportState(decisionState);
        restored.Activities.ImportState(activitiesState);
        restored.Movement.SetPosition(rig.Movement.PositionX, rig.Movement.PositionZ);
        var xBefore = restored.Movement.PositionX;
        var repeat = restored.Activities.StepActivity(5, Terrain);
        T.Is(repeat.Outcome == ActivityOutcome.InProgress && restored.Movement.PositionX == xBefore,
            "obnoveni uprostred stihani nezdvoji krok pohybu v temze tiku");
        var continued = restored.Activities.StepActivity(6, Terrain);
        T.Is(continued.WorkflowStep == "ST.Hunt.stihani" && restored.Movement.PositionX > xBefore,
            "po obnoveni stihani pokracuje");
    }

    static void HuntEdgeCases()
    {
        T.Section("M06 rez 4A: hranicni stavy lovu");
        // Vzdalenost 0: plizeni, vypad a ulovek bez NaN.
        var zero = BuildWolf();
        PerceivePrey(zero, 0);
        zero.Decision.SelectIntent(0);
        ActivityStepResult zeroResult = default;
        for (long tick = 0; tick <= 2; tick++)
            zeroResult = zero.Activities.StepActivity(tick, Terrain);
        T.Is(zeroResult.Outcome == ActivityOutcome.Caught
            && double.IsFinite(zero.Movement.PositionX),
            "korist na poloze lovce se chyta bez NaN");

        // Cil zameru neni entita: krok selze bez pauzy.
        var pointHunt = new ActivityDefinition(ActivityIds.Hunt, NeedId.Hunger, TriggerKind.Need,
            "NEED.Hunger", "WF.Hunt", TargetKind.Point, costTime: 0.5, costFatigue: 0.5);
        var wrong = BuildWolf(decisionConfiguration: new DecisionConfiguration(
            new[]
            {
                ActivityCatalog.DefinitionFor(ActivityIds.Feed),
                pointHunt,
                ActivityCatalog.DefinitionFor(ActivityIds.Rest),
                ActivityCatalog.DefinitionFor(ActivityIds.Idle),
            }, treatUnlistedAsThreat: false));
        wrong.Decision.SelectIntent(0);
        var wrongResult = wrong.Activities.StepActivity(0, Terrain);
        T.Is(wrong.Decision.GetCurrentIntent(0)?.ActivityId != ActivityIds.Hunt
            || (wrongResult.Outcome == ActivityOutcome.Failed
                && wrong.Decision.ExportState().HuntPauseUntilTick == -1),
            "cil lovu, ktery neni entita, selze bez pauzy lovu");

        // Opakovany krok v temze tiku vrati stejny vysledek bez dalsiho zapisu.
        var repeat = BuildWolf();
        PerceivePrey(repeat, 30);
        repeat.Decision.SelectIntent(0);
        var firstStep = repeat.Activities.StepActivity(0, Terrain);
        var transitionCount = HuntTransitionIds(repeat).Count;
        var secondStep = repeat.Activities.StepActivity(0, Terrain);
        T.Is(secondStep == firstStep && HuntTransitionIds(repeat).Count == transitionCount,
            "opakovany krok lovu v temze tiku je idempotentni");

        // Kolaps behem lovu: bez pokroku a bez ulovku, L2 zasahne v rozhodovani.
        var collapsed = BuildWolf();
        PerceivePrey(collapsed, 1.5);
        collapsed.Decision.SelectIntent(0);
        collapsed.Activities.StepActivity(0, Terrain);
        collapsed.Needs.AddFatigue(1, 80);
        var collapsedResult = collapsed.Activities.StepActivity(1, Terrain);
        T.Is(collapsedResult.Outcome == ActivityOutcome.InProgress
            && collapsed.Needs.FatigueStage == FatigueStage.Collapsed,
            "kolaps behem lovu kořist nechyta ani v dosahu");
        collapsed.Decision.Update(10);
        T.Is(collapsed.Decision.GetCurrentIntent(10)?.ActivityId == ActivityIds.Rest,
            "kolaps lov prerusi vynucenym Restem");
    }

    static void HuntPureEvaluation()
    {
        T.Section("M06 rez 4A: ciste vyhodnoceni tichych smycek a poradi vzdani");
        var configuration = HuntActivities();
        ActivitiesModule.HuntInputs Input(string step, bool perceived = true, bool inWorld = true,
            double distance = 30, double speed = 0, FatigueStage stage = FatigueStage.Rested,
            double stamina = 10, long tick = 100, long chaseStarted = 0, long stalkStarted = 0)
            => new(step, perceived, inWorld, distance, speed, stage, stamina, tick, 0,
                chaseStarted, stalkStarted);

        var stalkLoop = ActivitiesModule.EvaluateHunt(Input("ST.Hunt.plizeni"), configuration, FatigueStage.Tired);
        var searchLoop = ActivitiesModule.EvaluateHunt(
            Input("ST.Hunt.hledani", perceived: false, tick: 100), configuration, FatigueStage.Tired);
        var chaseLoop = ActivitiesModule.EvaluateHunt(
            Input("ST.Hunt.stihani", speed: 5), configuration, FatigueStage.Tired);
        T.Is(stalkLoop.Outcome == ActivitiesModule.HuntOutcome.Stay && stalkLoop.LoopTransitionId == "TR.Hunt.40"
            && searchLoop.Outcome == ActivitiesModule.HuntOutcome.Stay && searchLoop.LoopTransitionId == "TR.Hunt.73"
            && chaseLoop.Outcome == ActivitiesModule.HuntOutcome.Stay && chaseLoop.LoopTransitionId == "TR.Hunt.64",
            "tiche smycky nesou zpetne hrany TR.Hunt.40, TR.Hunt.73 a TR.Hunt.64");
        T.Is(ActivityCatalog.WorkflowTransitions.Count(t => t.WorkflowId == "WF.Hunt") == 33
            && ActivityCatalog.IsWorkflowTransition("WF.Hunt", "ST.Hunt.vypad", "ST.Hunt.stihani", "TR.Hunt.79")
            && ActivityCatalog.IsWorkflowTransition("WF.Hunt", "ST.Hunt.vypad", "ST.Hunt.vzdani", "TR.Hunt.80"),
            "tabulka prechodu ma 33 radku WF.Hunt vcetne TR.Hunt.79 a TR.Hunt.80");

        // Poradi vzdani ve stihani: vnimani pred unavou, unava pred casem.
        var perceptionFirst = ActivitiesModule.EvaluateHunt(
            Input("ST.Hunt.stihani", perceived: false, stage: FatigueStage.Tired, tick: 5000),
            configuration, FatigueStage.Tired);
        var fatigueSecond = ActivitiesModule.EvaluateHunt(
            Input("ST.Hunt.stihani", stage: FatigueStage.Tired, tick: 5000),
            configuration, FatigueStage.Tired);
        T.Is(perceptionFirst.Reason == CompletionReason.HuntGivenUpPerceptionLost
            && fatigueSecond.Reason == CompletionReason.HuntGivenUpFatigue,
            "poradi vzdani je vnimani, unava, cas");
    }

    static (HuntRig Rig, ActivityOutcome Outcome) RunHuntDeterminism()
    {
        var rig = BuildWolf();
        PerceivePrey(rig, 40);
        rig.Decision.SelectIntent(0);
        ActivityStepResult result = default;
        var tick = 0L;
        var guard = 0;
        do
        {
            if (tick == 100) rig.World.SetEntitySpeed("jelen-1", 5);
            if (tick > 100)
            {
                var preyX = 40 + (tick - 100) * 0.5;
                rig.World.MoveEntity("jelen-1", preyX, 0, speedMS: 5);
            }
            rig.Decision.Update(tick);
            result = rig.Activities.StepActivity(tick, Terrain);
            rig.Needs.Update(tick);
            tick++;
        } while (result.Outcome == ActivityOutcome.InProgress && ++guard < 2000);
        return (rig, result.Outcome);
    }

    static void HuntDeterminism()
    {
        T.Section("M06 rez 4A: determinismus lovu hashem logu");
        var (rig1, outcome1) = RunHuntDeterminism();
        var (rig2, outcome2) = RunHuntDeterminism();
        T.Is(outcome1 == ActivityOutcome.Caught && outcome2 == ActivityOutcome.Caught
            && rig1.Sink.Count == rig2.Sink.Count
            && rig1.Sink.ComputeHash() == rig2.Sink.ComputeHash(),
            "dva behy tehoz lovu daji stejny hash celeho logu");
    }

    static void HuntAllocations()
    {
        T.Section("M06 rez 4A: alokace ustaleneho kroku stihani");
        foreach (var withSink in new[] { false, true })
        {
            var sinkLabel = withSink ? "zapnuty" : "vypnuty";
            var rig = BuildWolf(withSink: withSink, needsSpecies: HuntNeeds(100, 0, 100000));
            PerceivePrey(rig, 50, speedMS: 5);
            rig.Decision.SelectIntent(0);
            var sequence = rig.Decision.GetCurrentIntent(0)!.Value.Sequence;
            var activities = rig.Activities;
            var world = rig.World;
            var movement = rig.Movement;
            Action<long> chaseStep = tick =>
            {
                world.MoveEntity("jelen-1", movement.PositionX + 50, 0, speedMS: 5);
                activities.StepActivity(tick, Terrain);
            };
            // Okno 1 000 kroků jako dřív; hon má strop 1 800 tiků (2 x 100 zahřátí + 1 000 měřených).
            // Opakovaný pokus po šumu by strop přešel a test by selhal, ne prošel falešně.
            var allocated = SteadyAllocatedBytes(chaseStep, 0, 100, 1000);
            var intent = rig.Decision.GetCurrentIntent(1200);
            T.Is(intent?.Sequence == sequence && intent?.WorkflowStep == "ST.Hunt.stihani",
                $"mereny krok je trvale stihani v tiche smycce, sink {sinkLabel}");
            T.Is(allocated == 0,
                $"krok stihani vcetne WorldQuery a vnimani nealokuje, sink {sinkLabel} ({allocated} B)");
        }
    }

    static void HuntRealPerception()
    {
        T.Section("M06 rez 4A: integracni test se skutecnym PerceptionModule lovce");
        foreach (var treatUnlisted in new[] { false, true })
        {
            var attrs = ReferenceCreatures.WolfAttributesModule();
            var needs = new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0, hunger: 80);
            var movement = new MovementModule(ReferenceCreatures.WolfMovement,
                ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAnatomyModule(), needs, attrs);
            var perception = ReferenceCreatures.WolfPerceptionModule();
            var deerTarget = new PerceptionTargetInfo("jelen-1", "jelen_evropsky",
                ReferenceCreatures.Deer.OrganismTags);
            var relation = perception.GetRelation(deerTarget);
            perception.ReplacePerceived(new[] { new PerceivedEntity("jelen-1", 0.9, relation) });
            perception.SetOngoingStimulus(0, "jelen-1", SenseKind.Vision, 1.0, deerTarget);
            for (long tick = 1; tick <= 2000 && perception.AwarenessPhase != AwarenessPhase.Detected; tick++)
                perception.Update(tick);
            var world = new WorldQueryStub();
            world.AddEntity("jelen-1", 20, 0, WorldEntityKind.Prey, speedMS: 5);
            var sink = new BufferedDecisionLogSink(8192);
            var vyziva = new VyzivaModule(ReferenceCreatures.WolfNutrition, needs);
            var decision = new DecisionModule(needs, perception, movement, entityId: "vlk-1",
                logSink: sink,
                configuration: new DecisionConfiguration(
                    new[]
                    {
                        ActivityCatalog.DefinitionFor(ActivityIds.Feed),
                        ActivityCatalog.DefinitionFor(ActivityIds.Hunt),
                        ActivityCatalog.DefinitionFor(ActivityIds.Drink),
                        ActivityCatalog.DefinitionFor(ActivityIds.Rest),
                        ActivityCatalog.DefinitionFor(ActivityIds.Idle),
                    }, fleeSafeDistanceM: 30, treatUnlistedAsThreat: treatUnlisted),
                worldQuery: world);
            var activities = new ActivitiesModule(decision, world, HuntActivities(), vyziva: vyziva);
            if (!treatUnlisted)
            {
                T.Is(relation == RelationKind.Unlisted
                    && perception.AwarenessPhase == AwarenessPhase.Detected
                    && decision.CheckLayers(2000).Layer == DecisionLayer.Layer3Utility,
                    "skutecne vnimani vlka: jelen je Unlisted, Detected, ale zadne L1");
                decision.SelectIntent(2000);
                var step = activities.StepActivity(2000, Terrain);
                var chaseStarted = activities.ExportState().ChaseStartedTick;
                var decisionsBefore = sink.Decisions.Length;
                decision.NotifyEvent(2001, DecisionEventKind.Detected);
                T.Is(decision.GetCurrentIntent(2001)?.ActivityId == ActivityIds.Hunt
                    && step.WorkflowStep == "ST.Hunt.stihani"
                    && activities.ExportState().ChaseStartedTick == chaseStarted
                    && sink.Decisions.Length == decisionsBefore,
                    "NotifyEvent Detected ze skutecneho vnimani drzeny lov neshodi");
            }
            else
            {
                T.Is(decision.CheckLayers(2000).Layer == DecisionLayer.Layer1Escape,
                    "kontrolni vetev s TreatUnlistedAsThreat=true: Detected spusti L1");
                decision.SelectIntent(2000);
                var trace = decision.GetDecisionTrace(2000);
                TraceCandidate? hunt = null;
                if (trace is not null)
                    for (var i = 0; i < trace.Value.CandidateCount; i++)
                        if (trace.Value.Candidates[i].ActivityId == ActivityIds.Hunt)
                            hunt = trace.Value.Candidates[i];
                T.Is(decision.GetCurrentIntent(2000)?.ActivityId == ActivityIds.Escape
                    && hunt is { Rejection: RejectionReason.TargetInDanger },
                    "kontrolni vetev: Escape a Hunt vyrazeny TargetInDanger jako driv");
            }
        }
    }
}
