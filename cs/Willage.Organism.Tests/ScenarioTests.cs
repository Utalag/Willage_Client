using System.Diagnostics;
using Willage.Organism.Activities;
using Willage.Organism.Decision;
using Willage.Organism.Identity;
using Willage.Organism.Needs;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

/// <summary>
/// Scénáře žebříku M06 (SCN.01 až SCN.06) jako automatické testy s asercemi
/// nad logem a determinismem hashem celého logu ze dvou běhů. Kandidáty sestavuje
/// M06 z konfigurace, potřeb a světa (řez 2), žádný testovací šev. Hodnoty
/// nastavení jsou pracovní, pokud nejsou rozhodnuté.
/// </summary>
public static partial class ScenarioTests
{
    static bool _assert = true;

    static void Is(bool condition, string what)
    {
        if (_assert || !condition) T.Is(condition, what);
    }

    /// <summary>Stub vnímání pro scénáře: fáze a vnímané entity se nastavují přímo.</summary>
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
        public double Suspicion => Phase == AwarenessPhase.Detected ? 90 : Phase == AwarenessPhase.Suspicious ? 50 : 0;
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

    /// <summary>Konfigurace jen s Eat a Idle: scénáře vrstev bez konkurence dalších činností.</summary>
    static DecisionConfiguration EatOnly => new(new[]
    {
        ActivityCatalog.DefinitionFor(ActivityIds.Eat),
        ActivityCatalog.DefinitionFor(ActivityIds.Idle),
    });

    /// <summary>Konfigurace jen s Idle: SCN.01 kostra a kadence.</summary>
    static DecisionConfiguration IdleOnly => new(new[]
    {
        ActivityCatalog.DefinitionFor(ActivityIds.Idle),
    });

    /// <summary>Svět se zdrojem potravy (výchozí 10 m) od jedince; Eat má při hladu 80 kladné skóre (výchozí vyrovnané váhy ceny).</summary>
    static WorldQueryStub FoodWorld(double distance = 10)
    {
        var world = new WorldQueryStub();
        world.AddResource(ResourceKind.Food, "pastvina", distance, 0);
        // Hrozby scénářů L1 jsou ve světě blíž než bezpečná vzdálenost 30 m: L1 vynutí
        // Escape jen pro takovou hrozbu (rozhodnutí Jana 13. 12. 2026, B1 varianta A).
        world.AddEntity("vlk-1", 0, 10, WorldEntityKind.Threat);
        world.AddEntity("clovek-1", 0, 10, WorldEntityKind.Threat);
        return world;
    }

    static (OrganismFacade Facade, DecisionModule Decision, PotrebyModule Needs) BuildWolf(
        BufferedDecisionLogSink sink, double fatiguePoints = 0, StubPerception? perception = null,
        double hunger = 0, double thirst = 0, WorldQueryStub? world = null,
        DecisionConfiguration? configuration = null, DecisionParameters? parameters = null)
    {
        var attrs = ReferenceCreatures.WolfAttributesModule();
        var needs = new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0,
            hunger: hunger, thirst: thirst, fatiguePoints: fatiguePoints);
        var movement = world is null ? null : ReferenceCreatures.WolfMovementModule();
        movement?.SetPosition(0, 0);
        var decision = new DecisionModule(needs, perception, movement, entityId: "vlk-1",
            parameters: parameters, logSink: sink, configuration: configuration, worldQuery: world);
        var modules = new List<IOrganismModule>
        {
            ReferenceCreatures.Wolf1(), attrs, needs, decision, new ActivitiesModule(decision),
        };
        if (perception is not null)
        {
            modules.Insert(1, ReferenceCreatures.WolfAnatomyModule());
            modules.Add(perception);
        }
        return (OrganismFacade.Compose(modules), decision, needs);
    }

    static (OrganismFacade Facade, DecisionModule Decision, PotrebyModule Needs) BuildDeer(
        BufferedDecisionLogSink sink, StubPerception perception, double fatiguePoints = 0,
        double hunger = 0, WorldQueryStub? world = null, DecisionConfiguration? configuration = null)
    {
        var attrs = ReferenceCreatures.HindAttributes();
        var needs = new PotrebyModule(ReferenceCreatures.DeerNeeds, attrs, 0,
            hunger: hunger, fatiguePoints: fatiguePoints);
        var movement = world is null ? null : ReferenceCreatures.HindMovement();
        movement?.SetPosition(0, 0);
        var decision = new DecisionModule(needs, perception, movement, entityId: "jelen-1",
            logSink: sink, configuration: configuration, worldQuery: world);
        var facade = OrganismFacade.Compose(new IOrganismModule[]
        {
            ReferenceCreatures.Hind(), ReferenceCreatures.HindAnatomy(), attrs, needs,
            perception, decision, new ActivitiesModule(decision),
        });
        return (facade, decision, needs);
    }

    static List<DecisionLogEntry> Decisions(BufferedDecisionLogSink sink) => sink.Decisions.ToArray().ToList();

    static List<DecisionEventLogEntry> Events(BufferedDecisionLogSink sink) => sink.Events.ToArray().ToList();

    static List<WorkflowTransitionLogEntry> Transitions(BufferedDecisionLogSink sink) => sink.Transitions.ToArray().ToList();

    static bool HasEvent(BufferedDecisionLogSink sink, string eventId)
        => Events(sink).Any(r => r.EventId == eventId);

    /// <summary>Kapacita bufferu logu scénářů: stovky záznamů, desítky kB paměti.</summary>
    const int ScenarioLogCapacity = 1024;

    static void Determinism(string name, Func<BufferedDecisionLogSink> scenario)
    {
        _assert = true;
        var first = scenario();
        _assert = false;
        var second = scenario();
        _assert = true;
        T.Is(first.Count == second.Count && first.ComputeHash() == second.ComputeHash(),
            $"{name}: hash celého logu totožný ve dvou bězích ({first.Count} záznamů)");
    }

    public static void Run()
    {
        T.Section("SCN.01 kostra a kadence (řez 1)");
        Determinism("SCN.01", Scn01);
        T.Section("SCN.02 vrstva L2 vynucený Rest (řez 1)");
        Determinism("SCN.02", Scn02);
        T.Section("SCN.03 vrstva L1 Escape a přednost vrstev (řez 1)");
        Determinism("SCN.03", Scn03);
        T.Section("SCN.04 okamžitý přepočet a determinismus (řez 1)");
        Determinism("SCN.04", Scn04);
        T.Section("SCN.05 kandidáti a utilita (řez 2)");
        Determinism("SCN.05", Scn05);
        T.Section("SCN.06 nepřípustnost a závazek (řez 2)");
        Determinism("SCN.06", Scn06);
        StateAndCompose();
        RealPerceptionComposition();
        EventPathsAndLogMemory();
        EscapeCancelsDeferredIntent();
        AllocationsAndPerformance();
    }

    static BufferedDecisionLogSink Scn01()
    {
        var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
        var (_, decision, _) = BuildWolf(sink, configuration: IdleOnly);
        for (long tick = 0; tick < 100; tick++) decision.Update(tick);
        var decisions = Decisions(sink);
        Is(decisions.Count == 10, $"SCN.01 rozhodnutí v kadenci 1 s: {decisions.Count} místo 10");
        Is(decisions.All(r => r.Layer == DecisionLayer.Layer3Utility
                && r.Reason == RecalculationReason.Cadence
                && r.SelectedActivityId == ActivityIds.Idle),
            "SCN.01 každé rozhodnutí L3, důvod kadence, záměr Idle");
        Is(decisions.Select(r => r.Tick).SequenceEqual(new long[] { 0, 10, 20, 30, 40, 50, 60, 70, 80, 90 }),
            "SCN.01 tiky rozhodnutí po 10 ticích");
        Is(!HasEvent(sink, DecisionEvents.IntentInterrupted), "SCN.01 žádná událost přerušení");
        Is(decision.ExportState().LastDecisionTick == 90, "SCN.01 last_decision_tick odpovídá poslednímu rozhodnutí");
        var trace = decision.GetDecisionTrace(99);
        Is(trace is { Tick: 90, Layer: DecisionLayer.Layer3Utility, SelectedActivityId: ActivityIds.Idle }
            && trace.Value.CandidateCount == 1
            && trace.Value.GetCandidate(0).Origin == CandidateOrigin.Fallback
            && trace.Value.GetCandidate(0).Selected,
            "SCN.01 GetDecisionTrace vrací poslední záznam shodný s logem");
        Is(decision.GetCurrentIntent(99)?.ActivityId == ActivityIds.Idle, "SCN.01 aktuální záměr Idle");
        return sink;
    }

    static BufferedDecisionLogSink Scn02()
    {
        var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
        // Vlk: vytrvalost 18, únava 54 = Exhausted (těsně pod FullyExhausted).
        var (_, decision, needs) = BuildWolf(sink, fatiguePoints: 54, hunger: 80,
            world: FoodWorld(), configuration: EatOnly);
        decision.Update(0);
        Is(decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Eat, "SCN.02 před prahem záměr Eat");
        Is(Decisions(sink)[^1].Layer == DecisionLayer.Layer3Utility,
            "SCN.02 před prahem vrstva L3");
        needs.AddFatigue(1, 18);
        Is(needs.FatigueStage == FatigueStage.FullyExhausted, "SCN.02 stupeň FullyExhausted, ne Collapsed");
        for (long tick = 1; tick <= 10; tick++) decision.Update(tick);
        Is(decision.GetCurrentIntent(10)?.ActivityId == ActivityIds.Rest, "SCN.02 na prahu záměr Rest");
        Is(Decisions(sink)[^1].Layer == DecisionLayer.Layer2ForcedRest,
            "SCN.02 na prahu vrstva L2");
        Is(HasEvent(sink, DecisionEvents.ForcedRestTriggered), "SCN.02 událost ForcedRestTriggered");
        Is(Events(sink).Any(r => r.EventId == DecisionEvents.IntentInterrupted
                && r.InterruptReason == InterruptReason.Layer2ForcedRest),
            "SCN.02 přerušení Eat vrstvou L2");
        Is(decision.ExportState().DeferredAction == ActivityIds.Eat, "SCN.02 odložený záměr Eat uložený");
        needs.Sleep(11, 24);
        Is(needs.FatigueStage < FatigueStage.FullyExhausted, "SCN.02 únava klesla pod práh");
        for (long tick = 11; tick <= 20; tick++) decision.Update(tick);
        Is(Decisions(sink)[^1].Layer == DecisionLayer.Layer3Utility,
            "SCN.02 po poklesu únavy nové rozhodnutí v L3");
        Is(decision.GetCurrentIntent(20)?.ActivityId == ActivityIds.Eat, "SCN.02 obnova záměru Eat");
        Is(decision.ExportState().DeferredAction == "", "SCN.02 odložený záměr po obnově prázdný");
        return sink;
    }

    static BufferedDecisionLogSink Scn03()
    {
        var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
        var perception = new StubPerception();
        // Jelen: vytrvalost 13, únava 39 = Exhausted; záměr Eat.
        var (_, decision, needs) = BuildDeer(sink, perception, fatiguePoints: 39, hunger: 80,
            world: FoodWorld(), configuration: EatOnly);
        decision.Update(0);
        Is(decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Eat, "SCN.03 výchozí záměr Eat");
        perception.Phase = AwarenessPhase.Suspicious;
        perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Threat) };
        decision.SelectIntent(2);
        Is(Decisions(sink)[^1].Layer == DecisionLayer.Layer3Utility,
            "SCN.03 bez Detected (jen podezření) L1 nenastane");
        perception.Phase = AwarenessPhase.Detected;
        perception.Perceived = new[] { new PerceivedEntity("jelen-2", 0.9, RelationKind.Safety) };
        decision.SelectIntent(3);
        Is(Decisions(sink)[^1].Layer == DecisionLayer.Layer3Utility,
            "SCN.03 hrozba na whitelistu L1 nespustí");
        needs.AddFatigue(4, 13);
        Is(needs.FatigueStage == FatigueStage.FullyExhausted, "SCN.03 zároveň únava FullyExhausted");
        perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Threat) };
        decision.NotifyEvent(5, DecisionEventKind.Detected);
        Is(decision.GetCurrentIntent(5)?.ActivityId == ActivityIds.Escape, "SCN.03 L1 přebije L2 i L3, záměr Escape");
        var last = Decisions(sink)[^1];
        Is(last.Layer == DecisionLayer.Layer1Escape && last.Reason == RecalculationReason.Detected,
            "SCN.03 trace ukazuje vrstvu L1 a důvod Detected");
        Is(Events(sink).Any(r => r.EventId == DecisionEvents.IntentInterrupted
                && r.InterruptReason == InterruptReason.Layer1Escape),
            "SCN.03 událost IntentInterrupted s důvodem L1");
        Is(decision.ExportState().DeferredAction == "",
            "SCN.03 útěk odložený záměr neukládá (OPEN.14 varianta B)");
        perception.Phase = AwarenessPhase.Calm;
        perception.Perceived = Array.Empty<PerceivedEntity>();
        for (long tick = 6; tick <= 10; tick++) decision.Update(tick);
        Is(decision.GetCurrentIntent(10)?.ActivityId == ActivityIds.Rest,
            "SCN.03 po zmizení hrozby L2 vynucený Rest");
        Is(decision.ExportState().DeferredAction == "",
            "SCN.03 po útěku a Restu žádný odložený záměr");
        needs.Sleep(11, 24);
        for (long tick = 11; tick <= 20; tick++) decision.Update(tick);
        Is(decision.GetCurrentIntent(20)?.ActivityId == ActivityIds.Eat,
            "SCN.03 po Restu nové rozhodnutí v M06 zvolí Eat ze sestavených kandidátů");
        var afterRest = decision.GetDecisionTrace(20);
        var anyDeferred = false;
        for (var i = 0; afterRest is not null && i < afterRest.Value.CandidateCount; i++)
            anyDeferred |= afterRest.Value.GetCandidate(i).Origin == CandidateOrigin.Deferred;
        Is(afterRest is not null && !anyDeferred, "SCN.03 trace po útěku neobsahuje kandidáta s původem Deferred");
        return sink;
    }

    static BufferedDecisionLogSink Scn04()
    {
        var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
        var perception = new StubPerception();
        var (_, decision, _) = BuildDeer(sink, perception, hunger: 80,
            world: FoodWorld(), configuration: EatOnly);
        for (long tick = 0; tick <= 12; tick++) decision.Update(tick);
        perception.Phase = AwarenessPhase.Detected;
        perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Threat) };
        decision.NotifyEvent(13, DecisionEventKind.Detected);
        var decisions = Decisions(sink);
        Is(decisions[^1].Tick == 13 && decisions[^1].Reason == RecalculationReason.Detected,
            "SCN.04 přepočet v témže tiku jako událost, důvod událost, ne kadence");
        Is(decisions[^1].Layer == DecisionLayer.Layer1Escape, "SCN.04 vrstva L1 po Detected");
        // Společné pořadové číslo napříč třemi proudy: sloučené pořadí podle (tik, entita,
        // pořadové číslo) dává souvislou řadu 0..n-1 a tiky v ní neklesají.
        var merged = sink.GetMergedOrder();
        var ordered = merged.Length == sink.Count;
        long lastTick = -1;
        for (var i = 0; i < merged.Length && ordered; i++)
        {
            var (tick, sequence) = merged[i].Kind switch
            {
                DecisionLogKind.Decision => (sink.Decisions[merged[i].Index].Tick, sink.Decisions[merged[i].Index].Sequence),
                DecisionLogKind.WorkflowTransition => (sink.Transitions[merged[i].Index].Tick, sink.Transitions[merged[i].Index].Sequence),
                _ => (sink.Events[merged[i].Index].Tick, sink.Events[merged[i].Index].Sequence),
            };
            if (sequence != i || tick < lastTick) ordered = false;
            lastTick = tick;
        }
        Is(ordered, "SCN.04 pořadí záznamů tik, entita, pořadové číslo");
        return sink;
    }

    static void StateAndCompose()
    {
        T.Section("M06 řez 1: BehaviorState, klíče a sestavení přes fasádu");
        var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
        var (facade, decision, _) = BuildWolf(sink, fatiguePoints: 54, hunger: 80,
            world: FoodWorld(), configuration: EatOnly);
        T.Is(facade.Find<IDecision>() is not null && facade.Find<IActivities>() is not null,
            "moduly rozhodovani a cinnosti jdou sestavit přes OrganismFacade");
        T.Is(decision.OwnedValues.Count == 14
            && !decision.OwnedValues.Contains("action_outcome")
            && decision.OwnedValues.Contains("hunt_pause_until_tick"),
            "OwnedValues rozhodovani klíče řezu 1 a hunt_pause_until_tick (rozhodnutí Jana 12. 12. 2026), žádné mrtvé klíče provádění");
        T.Is(facade.Get<IActivities>().OwnedValues.Count == 5
            && facade.Get<IActivities>().OwnedValues.Contains("action_outcome")
            && facade.Get<IActivities>().OwnedValues.Contains("action_arrived")
            && facade.Get<IActivities>().OwnedValues.Contains("action_elapsed_ticks")
            && facade.Get<IActivities>().OwnedValues.Contains("chase_started_tick")
            && facade.Get<IActivities>().OwnedValues.Contains("stalk_started_tick"),
            "OwnedValues cinnosti presne pet klicu provadeni vcetne chase_started_tick a stalk_started_tick rezu 4");
        decision.Update(0);
        var state = decision.ExportState();
        var sink2 = new BufferedDecisionLogSink(64);
        var (_, decision2, _) = BuildWolf(sink2);
        decision2.ImportState(state);
        var restored = decision2.ExportState();
        T.Is(restored.CurrentAction == state.CurrentAction
            && restored.CurrentTarget.Equals(state.CurrentTarget)
            && restored.ScoreAtSelection == state.ScoreAtSelection
            && restored.ActionStartedTick == state.ActionStartedTick
            && restored.LastDecisionTick == state.LastDecisionTick
            && restored.CurrentWorkflow == state.CurrentWorkflow
            && restored.WorkflowStep == state.WorkflowStep
            && restored.DecisionTrace.Tick == state.DecisionTrace.Tick
            && restored.DecisionTrace.CandidateCount == state.DecisionTrace.CandidateCount,
            "BehaviorState jde uložit a obnovit včetně decision_trace");
        var mismatch = T.Throws(() =>
        {
            var attrs = ReferenceCreatures.WolfAttributesModule();
            var needsInSet = new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0);
            var otherNeeds = new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0);
            OrganismFacade.Compose(new IOrganismModule[]
            {
                ReferenceCreatures.Wolf1(), attrs, needsInSet, new DecisionModule(otherNeeds),
            });
        }, ComposeError.ModuleMismatch, "rozhodovani s jiným objektem potreby než sada");
        T.Is(mismatch is not null, "nesoulad vazby rozhodovani na potreby hlášen");
        var tickBackwards = false;
        try { decision.SelectIntent(-1); }
        catch (ArgumentOutOfRangeException) { tickBackwards = true; }
        T.Is(tickBackwards, "tik běžící zpět je chyba");
        var targetType = false;
        try { decision.UpdateTarget(1, IntentTarget.Entity("vlk-2")); }
        catch (ArgumentException) { targetType = true; }
        T.Is(targetType, "UpdateTarget nesmí změnit typ cíle");
    }

    static DecisionModule[] BuildEntities(int count, IDecisionLogSink sink)
    {
        var attrs = ReferenceCreatures.WolfAttributesModule();
        var world = FoodWorld();
        var movement = ReferenceCreatures.WolfMovementModule();
        movement.SetPosition(0, 0);
        var configuration = EatOnly;
        var entities = new DecisionModule[count];
        for (var i = 0; i < count; i++)
        {
            var needs = new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0, hunger: 80);
            entities[i] = new DecisionModule(needs, null, movement, entityId: "vlk-" + i,
                parameters: new DecisionParameters { Phase = i % 10 }, logSink: sink,
                configuration: configuration, worldQuery: world);
        }
        return entities;
    }

    /// <summary>
    /// Sink pro měření: kapacity podle skutečného objemu běhu (desítky tisíc záznamů,
    /// jednotky MB), aby test na Windows nepadal na paměť. Přetečení se jen počítá.
    /// </summary>
    static BufferedDecisionLogSink MeasurementSink(int decisions, int transitions, int events, int candidates)
        => new(decisions, transitions, events, candidates);

    static void AllocationsAndPerformance()
    {
        UtilityUnitTests();
        T.Section("M06 řez 2: nulové alokace a čas tiku při 1 000 entitách se sestavováním");
        foreach (var buffered in new[] { false, true })
        {
            // 100 entit x 1 200 tiků v kadenci 1 s = 12 000 rozhodnutí a 12 100 událostí.
            var bufferedSink = buffered ? MeasurementSink(16_384, 1_024, 16_384, 16_384) : null;
            var sink = bufferedSink ?? (IDecisionLogSink)NullDecisionLogSink.Instance;
            var entities = BuildEntities(100, sink);
            for (long tick = 0; tick < 200; tick++)
                foreach (var e in entities) e.Update(tick);
            var before = GC.GetAllocatedBytesForCurrentThread();
            for (long tick = 200; tick < 1200; tick++)
                foreach (var e in entities) e.Update(tick);
            var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            T.Is(allocated == 0,
                $"ustálený tik nealokuje ({(buffered ? "zapnutý bufferovaný" : "vypnutý")} sink): {allocated} B");
            if (bufferedSink is not null)
            {
                T.Is(bufferedSink.DroppedCount == 0 && bufferedSink.DroppedCandidates == 0,
                    $"buffer alokačního testu nepřetekl, všechny zápisy proběhly ({bufferedSink.Count} záznamů)");
                Console.WriteLine($"  buffer alokačního testu: {bufferedSink.AllocatedBytes / 1024.0 / 1024.0:F2} MiB");
            }
        }
        foreach (var buffered in new[] { false, true })
        {
            // 1 000 entit x 300 tiků = 30 000 rozhodnutí, 31 000 událostí, 1 000 přechodů.
            var bufferedSink = buffered ? MeasurementSink(32_768, 2_048, 36_864, 32_768) : null;
            var sink = bufferedSink ?? (IDecisionLogSink)NullDecisionLogSink.Instance;
            var entities = BuildEntities(1000, sink);
            for (long tick = 0; tick < 100; tick++)
                foreach (var e in entities) e.Update(tick);
            var watch = Stopwatch.StartNew();
            const int ticks = 200;
            for (long tick = 100; tick < 100 + ticks; tick++)
                foreach (var e in entities) e.Update(tick);
            watch.Stop();
            var msPerTick = watch.Elapsed.TotalMilliseconds / ticks;
            Console.WriteLine($"  M06 tik 1 000 entit, logování {(buffered ? "zapnuté" : "vypnuté")}: {msPerTick:F3} ms/tik");
            T.Is(msPerTick < 2.5, $"čas tiku pod 2,5 ms při 1 000 entitách ({msPerTick:F3} ms)");
            if (bufferedSink is not null)
            {
                T.Is(bufferedSink.DroppedCount == 0 && bufferedSink.DroppedCandidates == 0,
                    $"buffer výkonového testu nepřetekl ({bufferedSink.Count} záznamů)");
                Console.WriteLine($"  buffer výkonového testu: {bufferedSink.AllocatedBytes / 1024.0 / 1024.0:F2} MiB");
            }
        }
    }
}
