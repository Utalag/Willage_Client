using System.Diagnostics;
using Willage.Organism.Activities;
using Willage.Organism.Decision;
using Willage.Organism.Movement;
using Willage.Organism.Needs;
using Willage.Organism.Nutrition;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

/// <summary>
/// Testy řezu 4B M06: integrace lovu dvou organismů (SCN.08 úlovek, SCN.09
/// vzdání a pauza), integrační test se skutečným vnímáním lovce, strop
/// celého přiblížení (A4-02), alokace a výkon tiku s krokem lovu.
/// Konfigurace vlka používá HalfDistanceM 100 m (rozhodnutí Jana A4-01),
/// jinak by skóre Hunt bylo na dálku záporné a vlk by lov nezvolil.
/// Hodnoty nastavení jsou pracovní, pokud nejsou rozhodnuté.
/// </summary>
public static partial class ActivitiesTests
{
    static void Slice4B()
    {
        HuntApproachCeiling();
        HuntApproachCeilingDefaultFreesL3();
        HuntApproachCeilingSurvivesExportImport();
        Scenario08();
        Scenario09();
        HuntRealPerceptionTwoOrganisms();
        HuntTickPerformance1000();
    }

    /// <summary>
    /// A4-02: kořist odcházející v pásmu Walk rychlostí chůze lovce (1,4 m/s,
    /// pod prahem útěku 2,0 m/s) drží vzdálenost a bez stropu by hon běžel
    /// bez limitu. Pojistný strop celého přiblížení hon vzdá důvodem
    /// HuntGivenUpStalkTimeout a nasadí pauzu lovu.
    /// </summary>
    static void HuntApproachCeiling()
    {
        T.Section("M06 rez 4B: strop celeho priblizeni v pasmu Walk (A4-02)");
        T.Is(ReferenceCreatures.WolfDecision.HalfDistanceM == 100,
            "WolfDecision ma HalfDistanceM 100 m podle rozhodnuti A4-01");
        T.Is(Throws<ArgumentOutOfRangeException>(() => new ActivitiesConfiguration(
                new[] { ActivityIds.Hunt }, huntApproachMaxTicks: 0)),
            "strop priblizeni mimo rozsah se odmitne");
        // Audit 4B: zaporny strop a strop kratsi nez strop plizeni se odmitnou,
        // jinak by strop plizeni (mereny od pozdejsiho vstupu do pasma Sneak) nikdy nezasahl.
        T.Is(Throws<ArgumentOutOfRangeException>(() => new ActivitiesConfiguration(
                new[] { ActivityIds.Hunt }, huntApproachMaxTicks: -1)),
            "zaporny strop priblizeni se odmitne");
        T.Is(Throws<ArgumentOutOfRangeException>(() => new ActivitiesConfiguration(
                new[] { ActivityIds.Hunt }, stalkMaxTicks: 1200, huntApproachMaxTicks: 1199)),
            "strop priblizeni kratsi nez strop plizeni se odmitne");
        T.Is(new ActivitiesConfiguration(new[] { ActivityIds.Hunt }, stalkMaxTicks: 1200,
                huntApproachMaxTicks: 1200).HuntApproachMaxTicks == 1200,
            "strop priblizeni rovny stropu plizeni se prijme");
        T.Is(new ActivitiesConfiguration(new[] { ActivityIds.Hunt }).HuntApproachMaxTicks == 3600,
            "vychozi strop priblizeni je pracovni hodnota 3 600 tiku");

        var rig = BuildWolf(activitiesConfiguration: new ActivitiesConfiguration(
            new[] { ActivityIds.Feed, ActivityIds.Hunt, ActivityIds.Escape, ActivityIds.Drink, ActivityIds.Rest },
            drinkEffectPointsPerGameHour: 30, feedEffectPointsPerGameHour: 30,
            stalkMaxTicks: 50, huntApproachMaxTicks: 100));
        PerceivePrey(rig, 80, speedMS: 1.4);
        rig.Decision.SelectIntent(0);
        T.Is(rig.Decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Hunt,
            "vlk s HalfDistanceM 100 m lov na 80 m pri hladu 100 zvolí");
        ActivityStepResult result = default;
        for (long tick = 1; tick <= 200; tick++)
        {
            // Korist odchazi rychlosti chuze lovce: vzdalenost zustava v pasmu Walk.
            rig.World.MoveEntity("jelen-1", rig.Movement.PositionX + 80, 0, speedMS: 1.4);
            result = rig.Activities.StepActivity(tick, Terrain);
            if (result.Outcome != ActivityOutcome.InProgress) break;
        }
        T.Is(result.Outcome == ActivityOutcome.Failed
            && HuntEvents(rig).Any(e => e.EventId == DecisionEvents.IntentCompleted
                && e.ActivityId == ActivityIds.Hunt
                && e.CompletionReason == CompletionReason.HuntGivenUpStalkTimeout),
            "odchazejici korist v pasmu Walk hon po stropu priblizeni vzda s pauzou");
        var trace = TraceFor(rig, 150, ActivityIds.Hunt);
        rig.Decision.SelectIntent(150);
        trace = TraceFor(rig, 150, ActivityIds.Hunt);
        T.Is(trace is { Rejection: RejectionReason.HuntPaused },
            "po vzdani stropem priblizeni je Hunt v trace nepripustny s duvodem HuntPaused");
    }

    /// <summary>
    /// Audit 4B (A4-02): výchozí strop 3 600 tiků s kořistí odcházející přesně
    /// prahovou rychlostí 2,0 m/s (ještě neutíká). Do stropu drží vlk týž záměr
    /// Hunt i proti kadenci, přestože je na dosah voda a žízeň roste; přesně
    /// v tiku stropu hon vzdá důvodem HuntGivenUpStalkTimeout, nasadí pauzu
    /// a uvolněné L3 zvolí Drink.
    /// </summary>
    static void HuntApproachCeilingDefaultFreesL3()
    {
        T.Section("M06 rez 4B audit: vychozi strop priblizeni uvolni L3 vcetne zizne (A4-02)");
        var rig = BuildWolf(thirst: 60);
        PerceivePrey(rig, 80, speedMS: 2.0);
        rig.Decision.SelectIntent(0);
        var start = rig.Decision.GetCurrentIntent(0);
        T.Is(start?.ActivityId == ActivityIds.Hunt, "vlk zvoli Hunt na odchazejici korist");
        var sequence = start!.Value.Sequence;
        rig.World.AddResource(ResourceKind.Water, "voda-1", -20, 0);
        var heldUntilCeiling = true;
        long endTick = -1;
        ActivityStepResult result = default;
        for (long tick = 1; tick <= 4000; tick++)
        {
            rig.World.MoveEntity("jelen-1", rig.Movement.PositionX + 80, 0, speedMS: 2.0);
            rig.Decision.Update(tick);
            result = rig.Activities.StepActivity(tick, Terrain);
            rig.Needs.Update(tick);
            if (result.Outcome != ActivityOutcome.InProgress) { endTick = tick; break; }
            var intent = rig.Decision.GetCurrentIntent(tick);
            if (intent?.Sequence != sequence || intent?.ActivityId != ActivityIds.Hunt
                || intent?.WorkflowStep != "ST.Hunt.plizeni")
                heldUntilCeiling = false;
        }
        T.Is(heldUntilCeiling, "do stropu drzi vlk tyz zamer Hunt v kroku plizeni i proti kadenci");
        T.Is(endTick == 3600 && result.Outcome == ActivityOutcome.Failed,
            "hon skonci presne v tiku stropu 3 600, skoncil v tiku " + endTick);
        T.Is(HuntEvents(rig).Any(e => e.EventId == DecisionEvents.IntentCompleted
                && e.ActivityId == ActivityIds.Hunt
                && e.CompletionReason == CompletionReason.HuntGivenUpStalkTimeout),
            "vzdani stropem priblizeni nese duvod HuntGivenUpStalkTimeout");
        rig.Decision.SelectIntent(endTick + 1);
        T.Is(TraceFor(rig, endTick + 1, ActivityIds.Hunt) is { Rejection: RejectionReason.HuntPaused },
            "po vzdani je Hunt v trace HuntPaused");
        T.Is(rig.Decision.GetCurrentIntent(endTick + 1)?.ActivityId == ActivityIds.Drink,
            "uvolnene L3 zvoli Drink, je " + rig.Decision.GetCurrentIntent(endTick + 1)?.ActivityId);
        rig.Decision.SelectIntent(endTick + 3000);
        T.Is(TraceFor(rig, endTick + 3000, ActivityIds.Hunt) is { Admissible: true },
            "po pauze 3 000 tiku je Hunt znovu pripustny");
    }

    /// <summary>
    /// Audit 4B (A4-02): strop přiblížení se měří od action_started_tick, který
    /// je v exportu rozhodování; uložení a obnovení uprostřed přiblížení strop
    /// neposune ani nevynuluje.
    /// </summary>
    static void HuntApproachCeilingSurvivesExportImport()
    {
        T.Section("M06 rez 4B audit: strop priblizeni prezije ulozeni a obnoveni stavu");
        var config = new ActivitiesConfiguration(
            new[] { ActivityIds.Feed, ActivityIds.Hunt, ActivityIds.Escape, ActivityIds.Drink, ActivityIds.Rest },
            drinkEffectPointsPerGameHour: 30, feedEffectPointsPerGameHour: 30,
            stalkMaxTicks: 50, huntApproachMaxTicks: 300);
        var source = BuildWolf(activitiesConfiguration: config);
        PerceivePrey(source, 80, speedMS: 1.4);
        source.Decision.SelectIntent(0);
        for (long tick = 1; tick <= 200; tick++)
        {
            source.World.MoveEntity("jelen-1", source.Movement.PositionX + 80, 0, speedMS: 1.4);
            source.Activities.StepActivity(tick, Terrain);
        }
        var behavior = source.Decision.ExportState();
        var activities = source.Activities.ExportState();
        var target = BuildWolf(activitiesConfiguration: config);
        PerceivePrey(target, 80, speedMS: 1.4);
        target.Decision.ImportState(behavior);
        target.Activities.ImportState(activities);
        var restored = target.Decision.ExportState();
        T.Is(restored == behavior && behavior.ActionStartedTick == 0
            && restored.WorkflowStep == "ST.Hunt.plizeni"
            && target.Activities.ExportState() == activities,
            "export po importu uprostred priblizeni drzi action_started_tick 0 a krok plizeni");
        long endTick = -1;
        for (long tick = 201; tick <= 400; tick++)
        {
            target.World.MoveEntity("jelen-1", target.Movement.PositionX + 80, 0, speedMS: 1.4);
            if (target.Activities.StepActivity(tick, Terrain).Outcome != ActivityOutcome.InProgress)
            {
                endTick = tick;
                break;
            }
        }
        T.Is(endTick == 300, "obnoveny hon vzda strop priblizeni v puvodnim tiku 300, vzdal v " + endTick);
    }

    /// <summary>
    /// Rig dvou organismů pro řez 4B: vlk se skutečným modulem vnímání
    /// a jelen se skriptovaným vnímáním nad sdíleným světem. Pozice a
    /// rychlosti obou se každý tik synchronizují do světa; pořadí tiku je
    /// rozhodnutí, krok činností, potřeby, jelen před vlkem (plán sekce 9.2).
    /// </summary>
    sealed class HuntScene
    {
        public required Rig Deer;
        public required DecisionModule WolfDecision;
        public required ActivitiesModule WolfActivities;
        public required PotrebyModule WolfNeeds;
        public required MovementModule WolfMovement;
        public required PerceptionModule WolfPerception;
        public required BufferedDecisionLogSink WolfSink;
        public required WorldQueryStub World;
        public long Tick;
        public bool DeerAlive = true;
        public bool DeerRemoved;
        public bool WolfDetectedNotified;
        public long FleeDelayTicks;
        long _crossTick = -1;
        bool _deerDetected;
        double _prevDeerX;
        double _prevWolfX;

        public double Distance => Math.Abs(Deer.Movement.PositionX - WolfMovement.PositionX);

        public static HuntScene Create(double deerX, double wolfHunger = 80, long fleeDelayTicks = 0)
        {
            var world = new WorldQueryStub();
            world.AddResource(ResourceKind.Food, "pastvina-1", deerX, 0);
            world.AddEntity("jelen-1", deerX, 0, WorldEntityKind.Prey);
            world.AddEntity("vlk-1", 0, 0, WorldEntityKind.Threat);
            var deer = Build(
                new[] { ActivityIds.Eat, ActivityIds.Drink, ActivityIds.Rest, ActivityIds.Idle },
                new[] { ActivityIds.Escape, ActivityIds.Eat, ActivityIds.Drink, ActivityIds.Rest },
                hunger: 70, thirst: 10, fatiguePoints: 20, withPerception: true,
                decisionParameters: new DecisionParameters { CommitmentTicks = 1000 },
                activitiesConfiguration: new ActivitiesConfiguration(
                    new[] { ActivityIds.Escape, ActivityIds.Eat, ActivityIds.Drink, ActivityIds.Rest },
                    eatEffectPointsPerGameHour: 20, drinkEffectPointsPerGameHour: 300),
                positionX: deerX, sharedWorld: world, sinkCapacity: 16384);
            var attrs = ReferenceCreatures.WolfAttributesModule();
            var wolfNeeds = new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0,
                hunger: wolfHunger);
            var wolfMovement = new MovementModule(ReferenceCreatures.WolfMovement,
                ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAnatomyModule(),
                wolfNeeds, attrs);
            var wolfPerception = ReferenceCreatures.WolfPerceptionModule();
            var wolfSink = new BufferedDecisionLogSink(16384);
            var wolfVyziva = new VyzivaModule(ReferenceCreatures.WolfNutrition, wolfNeeds);
            var wolfDecision = new DecisionModule(wolfNeeds, wolfPerception, wolfMovement,
                entityId: "vlk-1", logSink: wolfSink,
                configuration: ReferenceCreatures.WolfDecision, worldQuery: world, vyziva: wolfVyziva);
            var wolfActivities = new ActivitiesModule(wolfDecision, world,
                new ActivitiesConfiguration(
                    new[] { ActivityIds.Feed, ActivityIds.Hunt, ActivityIds.Escape, ActivityIds.Drink, ActivityIds.Rest },
                    drinkEffectPointsPerGameHour: 30, feedEffectPointsPerGameHour: 0),
                vyziva: wolfVyziva);
            var scene = new HuntScene
            {
                Deer = deer,
                WolfDecision = wolfDecision,
                WolfActivities = wolfActivities,
                WolfNeeds = wolfNeeds,
                WolfMovement = wolfMovement,
                WolfPerception = wolfPerception,
                WolfSink = wolfSink,
                World = world,
                FleeDelayTicks = fleeDelayTicks,
                _prevDeerX = deerX,
            };
            scene.SyncWolfPerception(0);
            deer.Decision.SelectIntent(0);
            wolfDecision.SelectIntent(0);
            return scene;
        }

        public void SyncWolfPerception(long tick)
        {
            var deerTarget = new PerceptionTargetInfo(
                "jelen-1", "jelen_evropsky", ReferenceCreatures.Deer.OrganismTags);
            if (DeerAlive && !DeerRemoved && Distance <= 150)
            {
                var relation = WolfPerception.GetRelation(deerTarget);
                WolfPerception.ReplacePerceived(new[]
                {
                    new PerceivedEntity("jelen-1", 0.9, relation),
                });
                WolfPerception.SetOngoingStimulus(
                    tick, "jelen-1", SenseKind.Vision, 0.9, deerTarget);
            }
            else
            {
                WolfPerception.ReplacePerceived(Array.Empty<PerceivedEntity>());
                WolfPerception.SetOngoingStimulus(tick, "jelen-1", SenseKind.Vision, 0);
            }
            if (WolfPerception.AwarenessPhase == AwarenessPhase.Detected
                && !WolfDetectedNotified)
            {
                WolfDetectedNotified = true;
                WolfDecision.NotifyEvent(tick, DecisionEventKind.Detected, "jelen-1");
            }
        }

        public void Step()
        {
            Tick++;
            if (DeerAlive && !DeerRemoved)
            {
                if (!_deerDetected && Distance <= 25)
                {
                    if (_crossTick < 0) _crossTick = Tick;
                    if (Tick - _crossTick >= FleeDelayTicks)
                    {
                        _deerDetected = true;
                        Deer.Perception!.Phase = AwarenessPhase.Detected;
                        Deer.Perception.Perceived = new[]
                        {
                            new PerceivedEntity("vlk-1", 0.9, RelationKind.Threat),
                        };
                        Deer.Decision.NotifyEvent(Tick, DecisionEventKind.Detected);
                    }
                }
                Deer.Decision.Update(Tick);
                Deer.Activities.StepActivity(Tick, Terrain);
                Deer.Needs.Update(Tick);
                var deerSpeed = Math.Abs(Deer.Movement.PositionX - _prevDeerX) * 10;
                _prevDeerX = Deer.Movement.PositionX;
                World.MoveEntity("jelen-1", Deer.Movement.PositionX, 0, deerSpeed);
            }
            SyncWolfPerception(Tick);
            WolfDecision.Update(Tick);
            WolfActivities.StepActivity(Tick, Terrain);
            WolfNeeds.Update(Tick);
            var wolfSpeed = Math.Abs(WolfMovement.PositionX - _prevWolfX) * 10;
            _prevWolfX = WolfMovement.PositionX;
            World.MoveEntity("vlk-1", WolfMovement.PositionX, 0, wolfSpeed);
            if (DeerAlive && WolfSink.Events.ToArray().Any(e =>
                    e.EventId == DecisionEvents.IntentCompleted
                    && e.CompletionReason == CompletionReason.Caught))
                DeerAlive = false;
        }

        public void RunUntil(Func<HuntScene, bool> done, long maxTicks)
        {
            while (!done(this) && Tick < maxTicks) Step();
        }
    }

    static List<string> WolfTransitions(HuntScene scene)
        => scene.WolfSink.Transitions.ToArray().Select(t => t.TransitionId).ToList();

    static TraceCandidate? WolfHuntTrace(HuntScene scene, long tick)
    {
        scene.WolfDecision.SelectIntent(tick);
        var trace = scene.WolfDecision.GetDecisionTrace(tick);
        if (trace is null) return null;
        for (var i = 0; i < trace.Value.CandidateCount; i++)
            if (trace.Value.Candidates[i].ActivityId == ActivityIds.Hunt)
                return trace.Value.Candidates[i];
        return null;
    }

    static (ulong Wolf, ulong Deer) Scenario08Once()
    {
        var scene = HuntScene.Create(deerX: 120);
        T.Is(scene.Deer.Decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Eat,
            "SCN.08 jelen se pase");
        T.Is(scene.WolfDecision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Hunt,
            "SCN.08 vlk zvolí Hunt ze 120 m při HalfDistanceM 100 m");
        var hungerAtStart = scene.WolfNeeds.Hunger;
        scene.RunUntil(s => !s.DeerAlive, 6000);
        T.Is(!scene.DeerAlive, "SCN.08 vlk jelena uloví");
        var transitions = WolfTransitions(scene);
        var expected = new[]
        {
            "TR.Hunt.01", "TR.Hunt.05", "TR.Hunt.06", "TR.Hunt.20",
            "TR.Hunt.34", "TR.Hunt.36",
        };
        T.Is(transitions.Where(t => t.StartsWith("TR.Hunt."))
                .Take(expected.Length).SequenceEqual(expected),
            "SCN.08 pořadí přechodů přiblížení: " + string.Join(",", transitions));
        T.Is(transitions.Contains("TR.Hunt.37") || transitions.Contains("TR.Hunt.79"),
            "SCN.08 přechod do stíhání");
        foreach (var id in new[]
                 { "TR.Hunt.56", "TR.Hunt.57", "TR.Hunt.43", "TR.Hunt.42",
                   "TR.Hunt.45", "TR.Hunt.52" })
            T.Is(transitions.Contains(id), "SCN.08 přechod " + id);
        T.Is(scene.WolfSink.Events.ToArray().Any(e =>
                e.EventId == DecisionEvents.IntentCompleted
                && e.CompletionReason == CompletionReason.Caught),
            "SCN.08 IntentCompleted s důvodem Caught");
        T.Is(scene.WolfNeeds.Hunger >= hungerAtStart,
            "SCN.08 hlad vlka úlovkem neklesl");
        T.Is(Events(scene.Deer).Any(e =>
                e.EventId == DecisionEvents.IntentInterrupted
                && e.ActivityId == ActivityIds.Eat),
            "SCN.08 jelenovi přerušen Eat");
        T.Is(Events(scene.Deer).Any(e =>
                e.EventId == DecisionEvents.IntentSelected
                && e.ActivityId == ActivityIds.Escape),
            "SCN.08 jelen zvolí Escape");
        T.Is(!scene.WolfSink.Events.ToArray().Any(e =>
                e.EventId == DecisionEvents.IntentSelected
                && e.ActivityId == ActivityIds.Escape),
            "SCN.08 vlk nikdy neutíká");
        scene.WolfDecision.SelectIntent(scene.Tick);
        var huntAfter = WolfHuntTrace(scene, scene.Tick);
        var trace = scene.WolfDecision.GetDecisionTrace(scene.Tick)!.Value;
        TraceCandidate? feedAfter = null;
        for (var i = 0; i < trace.CandidateCount; i++)
            if (trace.Candidates[i].ActivityId == ActivityIds.Feed)
                feedAfter = trace.Candidates[i];
        T.Is(huntAfter is null or { Rejection: not RejectionReason.HuntPaused },
            "SCN.08 po ulovku Hunt neni HuntPaused, je " + huntAfter?.Rejection);
        T.Is(feedAfter is { Selected: true }
            && scene.WolfDecision.GetCurrentIntent(scene.Tick)?.ActivityId == ActivityIds.Feed,
            "SCN.08 po ulovku zviti Feed");
        return (scene.WolfSink.ComputeHash(), scene.Deer.Sink.ComputeHash());
    }

    static void Scenario08()
    {
        T.Section("SCN.08 vlk a jelen: ulovek (rez 4B)");
        var first = Scenario08Once();
        var second = Scenario08Once();
        T.Is(first == second, "SCN.08 hash obou logů stejný ve dvou bězích");
    }

    static (ulong Wolf, ulong Deer) Scenario09Once()
    {
        var scene = HuntScene.Create(deerX: 60);
        T.Is(scene.WolfDecision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Hunt,
            "SCN.09 vlk zvolí Hunt");
        scene.RunUntil(s => s.WolfDecision.GetCurrentIntent(s.Tick)?.WorkflowStep
            == "ST.Hunt.plizeni", 3000);
        T.Is(scene.WolfDecision.GetCurrentIntent(scene.Tick)?.WorkflowStep == "ST.Hunt.plizeni",
            "SCN.09 vlk se plíží");
        // Kořist zmizí z vnímání i ze světa.
        scene.DeerRemoved = true;
        scene.World.RemoveEntity("jelen-1");
        scene.Step();
        var transitions = WolfTransitions(scene);
        foreach (var id in new[]
                 { "TR.Hunt.01", "TR.Hunt.05", "TR.Hunt.06", "TR.Hunt.20",
                   "TR.Hunt.34", "TR.Hunt.36", "TR.Hunt.38", "TR.Hunt.39",
                   "TR.Hunt.65", "TR.Hunt.66" })
            T.Is(transitions.Contains(id), "SCN.09 přechod " + id);
        T.Is(scene.WolfSink.Events.ToArray().Any(e =>
                e.EventId == DecisionEvents.IntentCompleted
                && e.CompletionReason == CompletionReason.HuntGivenUpPerceptionLost),
            "SCN.09 vzdání pro ztrátu vnímání");
        // Kořist se vrátí do vnímání i světa, pauza lov dál blokuje.
        scene.DeerRemoved = false;
        scene.World.AddEntity("jelen-1", scene.WolfMovement.PositionX + 60, 0,
            WorldEntityKind.Prey);
        scene.SyncWolfPerception(scene.Tick);
        var paused = WolfHuntTrace(scene, scene.Tick + 1);
        T.Is(paused is { Rejection: RejectionReason.HuntPaused },
            "SCN.09 po vzdání je Hunt HuntPaused, je " + paused?.Rejection);
        var after = WolfHuntTrace(scene, scene.Tick + 3001);
        T.Is(after is { Admissible: true },
            "SCN.09 po pauze 3000 tiků je Hunt opět přípustný");
        return (scene.WolfSink.ComputeHash(), scene.Deer.Sink.ComputeHash());
    }

    static void Scenario09()
    {
        T.Section("SCN.09 vlk a jelen: vzdani a pauza (rez 4B)");
        var first = Scenario09Once();
        var second = Scenario09Once();
        T.Is(first == second, "SCN.09 hash obou logů stejný ve dvou bězích");
    }

    static void HuntRealPerceptionTwoOrganisms()
    {
        T.Section("M06 rez 4B: integrace dvou organismu se skutecnym vnimanim lovce");
        foreach (var delay in new long[] { 0, 30 })
        {
            var scene = HuntScene.Create(deerX: 60, fleeDelayTicks: delay);
            var sawChase = false;
            var huntSequence = scene.WolfDecision.GetCurrentIntent(0)!.Value.Sequence;
            var huntHeld = true;
            while (scene.DeerAlive && scene.Tick < 6000)
            {
                scene.Step();
                var current = scene.WolfDecision.GetCurrentIntent(scene.Tick);
                if (scene.DeerAlive && (current?.ActivityId != ActivityIds.Hunt
                        || current?.Sequence != huntSequence))
                    huntHeld = false;
                if (scene.WolfDecision.GetCurrentIntent(scene.Tick)?.WorkflowStep
                    == "ST.Hunt.stihani")
                    sawChase = true;
            }
            T.Is(scene.WolfPerception.AwarenessPhase == AwarenessPhase.Detected,
                "integrace: skutečné vnímání vlka dosáhne Detected, zpoždění " + delay);
            T.Is(scene.WolfDetectedNotified,
                "integrace: NotifyEvent(Detected) odeslán, zpoždění " + delay);
            T.Is(sawChase, "integrace: lov projde plížením do stíhání, zpoždění " + delay);
            T.Is(huntHeld && scene.WolfSink.Events.ToArray().Count(e =>
                    e.EventId == DecisionEvents.IntentSelected
                    && e.ActivityId == ActivityIds.Hunt) == 1,
                "integrace: NotifyEvent(Detected) držený lov neshodí ani znovu nezvolí, zpoždění " + delay);
            T.Is(!scene.DeerAlive, "integrace: úlovek, zpoždění " + delay);
            T.Is(!scene.WolfSink.Events.ToArray().Any(e =>
                    e.EventId == DecisionEvents.IntentSelected
                    && e.ActivityId == ActivityIds.Escape),
                "integrace: vlk bez L1 útěku, zpoždění " + delay);
            var targetInDanger = false;
            foreach (var entry in scene.WolfSink.Decisions.ToArray())
                foreach (var candidate in scene.WolfSink.GetCandidates(entry))
                    if (candidate.ActivityId == ActivityIds.Hunt
                        && candidate.Rejection == RejectionReason.TargetInDanger)
                        targetInDanger = true;
            T.Is(!targetInDanger,
                "integrace: Hunt není odmítnut TargetInDanger, zpoždění " + delay);
        }
    }

    /// <summary>
    /// Tik 1 000 lovců v ustáleném stíhání (tichá smyčka WF.Hunt) včetně
    /// rozhodnutí v kadenci, kroku činností a dotazu do světa, sink zapnutý
    /// i vypnutý. Rozpočet 2,5 ms na tik podle řezu 1. První průchody jsou
    /// zahřátí a neměří se, stejně jako u tiku s Restem v řezu 3A.
    /// </summary>
    static void HuntTickPerformance1000()
    {
        T.Section("M06 rez 4B: tik 1000 entit s krokem lovu");
        foreach (var (withSink, measure) in new[] { (false, false), (true, false), (false, true), (true, true) })
        {
            var rigs = new HuntRig[1000];
            for (var i = 0; i < rigs.Length; i++)
            {
                rigs[i] = BuildWolf(withSink: withSink, sinkCapacity: 256,
                    needsSpecies: HuntNeeds(100, 0, 100000));
                PerceivePrey(rigs[i], 50, speedMS: 5);
                rigs[i].Decision.SelectIntent(0);
                rigs[i].Activities.StepActivity(0, Terrain);
            }
            void TickAll(long tick)
            {
                for (var i = 0; i < rigs.Length; i++)
                {
                    rigs[i].World.MoveEntity("jelen-1",
                        rigs[i].Movement.PositionX + 50, 0, speedMS: 5);
                    rigs[i].Decision.Update(tick);
                    rigs[i].Activities.StepActivity(tick, Terrain);
                }
            }
            for (long tick = 1; tick <= 100; tick++) TickAll(tick);
            var sequences = new long[rigs.Length];
            for (var i = 0; i < rigs.Length; i++)
                sequences[i] = rigs[i].Decision.GetCurrentIntent(100)!.Value.Sequence;
            const int ticks = 200;
            var watch = Stopwatch.StartNew();
            for (long tick = 101; tick <= 100 + ticks; tick++) TickAll(tick);
            watch.Stop();
            if (!measure) continue;
            var msPerTick = watch.Elapsed.TotalMilliseconds / ticks;
            Console.WriteLine($"  M06 tik 1 000 entit s rozhodnutim a krokem lovu, sink {(withSink ? "zapnuty" : "vypnuty")}: {msPerTick:F3} ms");
            // Audit 4B: všech 1 000 lovců (ne jen první a poslední) je po měření
            // v témže záměru Hunt, v kroku stihani a skutečně se pohnuli.
            var allChasing = true;
            for (var i = 0; i < rigs.Length; i++)
            {
                var intent = rigs[i].Decision.GetCurrentIntent(100 + ticks);
                if (intent?.Sequence != sequences[i] || intent?.ActivityId != ActivityIds.Hunt
                    || intent?.WorkflowStep != "ST.Hunt.stihani" || rigs[i].Movement.PositionX <= 0)
                    allChasing = false;
            }
            T.Is(allChasing,
                $"mereny tik je u vsech 1 000 lovcu trvale stihani tehoz zameru, sink {(withSink ? "zapnuty" : "vypnuty")}");
            var tickBase = 101L + ticks;
            var allocated = SteadyAllocatedBytes(TickAll, tickBase, 20, 50);
            T.Is(allocated == 0,
                $"tik 1 000 lovcu ve stihani nealokuje, sink {(withSink ? "zapnuty" : "vypnuty")} ({allocated} B)");
            T.Is(msPerTick < 2.5,
                $"tik 1 000 entit s lovem pod 2,5 ms, sink {(withSink ? "zapnuty" : "vypnuty")} ({msPerTick:F3} ms)");
        }
    }
}
