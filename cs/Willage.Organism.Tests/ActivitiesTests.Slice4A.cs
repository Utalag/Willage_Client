using Willage.Organism.Activities;
using Willage.Organism.Decision;
using Willage.Organism.Movement;
using Willage.Organism.Needs;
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
        double hunger = 80,
        double thirst = 0,
        double fatiguePoints = 0,
        bool treatUnlistedAsThreat = false,
        ActivitiesConfiguration? activitiesConfiguration = null,
        DecisionConfiguration? decisionConfiguration = null,
        bool withSink = true,
        int sinkCapacity = 8192)
    {
        var attrs = ReferenceCreatures.WolfAttributesModule();
        var needs = new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0,
            hunger: hunger, thirst: thirst, fatiguePoints: fatiguePoints);
        var movement = new MovementModule(ReferenceCreatures.WolfMovement,
            ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAnatomyModule(), needs, attrs);
        var perception = new StubPerception();
        var world = new WorldQueryStub();
        var sink = new BufferedDecisionLogSink(sinkCapacity);
        var decision = new DecisionModule(needs, perception, movement,
            entityId: "vlk-1", logSink: withSink ? sink : null,
            configuration: decisionConfiguration ?? new DecisionConfiguration(
                new[]
                {
                    ActivityCatalog.DefinitionFor(ActivityIds.Hunt),
                    ActivityCatalog.DefinitionFor(ActivityIds.Drink),
                    ActivityCatalog.DefinitionFor(ActivityIds.Rest),
                    ActivityCatalog.DefinitionFor(ActivityIds.Idle),
                },
                fleeSafeDistanceM: 30, treatUnlistedAsThreat: treatUnlistedAsThreat),
            worldQuery: world);
        var activities = new ActivitiesModule(decision, world,
            activitiesConfiguration ?? new ActivitiesConfiguration(
                new[] { ActivityIds.Hunt, ActivityIds.Escape, ActivityIds.Drink, ActivityIds.Rest },
                drinkEffectPointsPerGameHour: 30));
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
                new[] { ActivityIds.Hunt, ActivityIds.Rest, ActivityIds.Idle },
                new[] { ActivityIds.Hunt, ActivityIds.Escape, ActivityIds.Rest },
                withPerception: true, withWorld: false)),
            "Hunt bez IWorldQuery se odmitne pri sestaveni");
        T.Is(Throws<ArgumentException>(() => Build(
                new[] { ActivityIds.Hunt, ActivityIds.Rest, ActivityIds.Idle },
                new[] { ActivityIds.Hunt, ActivityIds.Escape, ActivityIds.Rest },
                withPerception: true, withMovement: false)),
            "Hunt bez modulu pohyb se odmitne pri sestaveni");
        T.Is(Throws<ArgumentException>(() => Build(
                new[] { ActivityIds.Hunt, ActivityIds.Rest, ActivityIds.Idle },
                new[] { ActivityIds.Hunt, ActivityIds.Rest })),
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
}
