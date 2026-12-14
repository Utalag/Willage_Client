using System.Diagnostics;
using System.Reflection;
using Willage.Organism.Activities;
using Willage.Organism.Decision;
using Willage.Organism.Needs;
using Willage.Organism.Nutrition;
using Willage.Organism.Movement;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

/// <summary>
/// Fáze 5C řezu 5 M06: B-09 pastva, SCN.10 až SCN.12, výkon krmení, Q4 bez změny chování.
/// </summary>
public static partial class ActivitiesTests
{
    static void Slice5C()
    {
        B09PastureStomachKg();
        Scenario10();
        Scenario11();
        Scenario12();
        FeedTickPerformance1000();
    }

    static double StomachMassKg(VyzivaModule vyziva)
    {
        var field = typeof(VyzivaModule).GetField("_stomachKg", BindingFlags.Instance | BindingFlags.NonPublic);
        return field is null ? double.NaN : (double)field.GetValue(vyziva)!;
    }

    static void B09PastureStomachKg()
    {
        T.Section("M06 rez 5C: B-09 pastva plni zaludek jen v kJ, stomach_kg ne (vlk Feed, lan Eat)");
        var deer = Build(new[] { ActivityIds.Eat, ActivityIds.Feed, ActivityIds.Idle },
            new[] { ActivityIds.Eat, ActivityIds.Feed }, hunger: 60);
        var deerV = (VyzivaModule)deer.Activities.Vyziva!;
        deer.World.AddResource(ResourceKind.Food, "pastvina", 0, 0);
        deer.Decision.SelectIntent(0);
        var tick = 0L;
        while (deerV.StomachFreePoints(tick) > 5 && deer.Needs.Hunger > 1 && tick < 5000)
        {
            deer.Activities.StepActivity(tick, Terrain);
            tick++;
        }
        T.Is(deerV.StomachKJ(tick) > 0 && StomachMassKg(deerV) < 1e-9,
            $"lan na pastve ma kJ v zaludku ({deerV.StomachKJ(tick):F0}) a stomach_kg 0 (je {StomachMassKg(deerV):E3})");

        var wolf = BuildWolf(hunger: 50);
        wolf.World.AddCarcass("mrtvola-1", 0, 0, 5, 502);
        wolf.Movement.MoveToward(new MoveTarget(0, 0));
        wolf.Decision.SelectIntent(0);
        tick = 0;
        var wolfV = (VyzivaModule)wolf.Activities.Vyziva!;
        while (StomachMassKg(wolfV) < 0.1 && tick < 8000)
        {
            wolf.Decision.Update(tick);
            wolf.Activities.StepActivity(tick, Terrain);
            tick++;
        }
        T.Is(StomachMassKg(wolfV) > 0.05 && wolfV.StomachKJ(tick) > 0,
            $"vlk z mrtvoly ma stomach_kg ({StomachMassKg(wolfV):F3}) i energii v zaludku");
    }

    static ulong Scenario10Once()
    {
        var scene = HuntScene.Create(deerX: 120, wolfHunger: 80);
        var hungerAtCatch = -1.0;
        scene.RunUntil(s =>
        {
            if (!s.DeerAlive && hungerAtCatch < 0)
                hungerAtCatch = s.WolfNeeds.Hunger;
            return !s.DeerAlive;
        }, 6000);
        T.Is(!scene.DeerAlive, "SCN.10 ulovek");
        scene.World.TryGetNearestResource(ResourceKind.Carcass, scene.WolfMovement.PositionX, 0,
            out var carcassAtCatch);
        T.Is(hungerAtCatch >= 79.5,
            $"SCN.10 hlad v tiku ulovku neklesl krmenim (je {hungerAtCatch:F2})");
        var massAtCatch = carcassAtCatch.RemainingMassKg;
        var catchTick = scene.Tick;
        scene.RunUntil(s => s.WolfNeeds.Hunger <= 0.01
            && s.WolfSink.Events.ToArray().Any(e => e.CompletionReason == CompletionReason.Sated), 4000);
        T.Is(scene.WolfNeeds.Hunger <= 0.01, "SCN.10 hlad z 80 na 0 krmenim");
        scene.World.TryGetNearestResource(ResourceKind.Carcass, scene.WolfMovement.PositionX, 0,
            out var carcassAfter);
        var eaten = massAtCatch - carcassAfter.RemainingMassKg;
        T.Is(eaten > 0.5, $"SCN.10 hmota mrtvoly klesla o {eaten:F3} kg");
        var feedTransitions = WolfTransitions(scene);
        foreach (var id in new[] { "TR.Feed.01", "TR.Feed.02", "TR.Feed.03" })
            T.Is(feedTransitions.Contains(id), "SCN.10 prechod " + id);
        T.Is(scene.WolfSink.Events.ToArray().Any(e =>
                e.EventId == DecisionEvents.IntentCompleted && e.ActivityId == ActivityIds.Feed
                && e.CompletionReason == CompletionReason.Sated),
            "SCN.10 konec Feed Sated");
        scene.World.AddEntity("jelen-2", scene.WolfMovement.PositionX + 200, 0, WorldEntityKind.Prey);
        scene.SyncWolfPerception(scene.Tick);
        scene.WolfDecision.Update(scene.Tick + 1);
        var hunt = WolfHuntTrace(scene, scene.Tick + 1);
        T.Is(hunt is null or { Score: <= 0 } or { Admissible: false },
            "SCN.10 po nasyceni druhy jelen: Hunt skore <= 0 nebo nepripustny, je " + hunt?.Score);
        T.Is(catchTick < scene.Tick, "SCN.10 krmeni probehlo po ulovku");
        return scene.WolfSink.ComputeHash();
    }

    static void Scenario10()
    {
        T.Section("SCN.10 vlk a jelen: ulovek, mrtvola, krmeni do Sated (5C)");
        var first = Scenario10Once();
        var second = Scenario10Once();
        T.Is(first == second, "SCN.10 hash logu stejny ve dvou behich");
    }

    static void Scenario11()
    {
        T.Section("SCN.11 prevzeti mrtvoly: ute z cloveka, druhy vlk dojí (5C)");
        const double initialMass = 9.5;
        var world = new WorldQueryStub();
        world.AddCarcass("mrtvola-1", 0, 0, initialMass, 502);
        var wolfA = BuildWolf(hunger: 70, sharedWorld: world, positionX: 0);
        wolfA.World.AddEntity("clovek-1", 8, 0, WorldEntityKind.Threat);
        wolfA.Decision.SelectIntent(0);
        long tick = 0;
        while (initialMass - CarcassMass(world, 0, 0) < 0.35 && tick < 3000)
        {
            wolfA.Decision.Update(tick);
            wolfA.Activities.StepActivity(tick, Terrain);
            tick++;
        }
        var eatenByA = initialMass - CarcassMass(world, 0, 0);
        wolfA.Perception.Perceived = new[]
        {
            new PerceivedEntity("clovek-1", 0.9, RelationKind.Threat),
        };
        wolfA.Perception.Phase = AwarenessPhase.Detected;
        wolfA.Decision.NotifyEvent(tick, DecisionEventKind.Detected, "clovek-1");
        wolfA.Decision.Update(tick);
        wolfA.Activities.StepActivity(tick, Terrain);
        T.Is(wolfA.Decision.GetCurrentIntent(tick)?.ActivityId == ActivityIds.Escape
            || wolfA.Sink.Events.ToArray().Any(e => e.ActivityId == ActivityIds.Escape),
            "SCN.11 vlk A utika pred clovekem");
        while (wolfA.Decision.GetCurrentIntent(tick)?.ActivityId == ActivityIds.Escape && tick < 12000)
        {
            tick++;
            wolfA.Decision.Update(tick);
            wolfA.Activities.StepActivity(tick, Terrain);
        }

        var feedOnly = new DecisionConfiguration(new[]
        {
            ActivityCatalog.DefinitionFor(ActivityIds.Feed),
            ActivityCatalog.DefinitionFor(ActivityIds.Drink),
            ActivityCatalog.DefinitionFor(ActivityIds.Rest),
            ActivityCatalog.DefinitionFor(ActivityIds.Idle),
        }, halfDistanceM: 100);
        var wolfB = BuildWolf(hunger: 85, sharedWorld: world, positionX: 0,
            decisionConfigurationOverride: feedOnly);
        wolfB.Decision.SelectIntent(tick);
        CompletionReason? endReason = null;
        var guard = 0;
        while (++guard < 50000)
        {
            wolfB.Decision.Update(tick);
            var result = wolfB.Activities.StepActivity(tick, Terrain);
            tick++;
            if (result.Outcome == ActivityOutcome.Completed
                && result.ActivityId == ActivityIds.Feed)
            {
                foreach (var e in HuntEvents(wolfB))
                    if (e.EventId == DecisionEvents.IntentCompleted && e.ActivityId == ActivityIds.Feed)
                        endReason = e.CompletionReason;
                break;
            }
        }
        var totalEaten = initialMass - CarcassMass(world, 0, 0);
        T.Is(endReason == CompletionReason.CarcassDepleted
            && Math.Abs(totalEaten - initialMass) < 0.25,
            $"SCN.11 vlk B konci {endReason}, snedeno {totalEaten:F3} kg z {initialMass}");

        wolfA.Decision.Update(tick);
        wolfA.Decision.SelectIntent(tick);
        var feedTrace = TraceFor(wolfA, tick, ActivityIds.Feed);
        T.Is(feedTrace is { Rejection: RejectionReason.MissingMeans },
            "SCN.11 vlk A po ute ma Feed MissingMeans na vycerpane mrtvole");
        T.Is(eatenByA > 0.2 && Math.Abs(totalEaten - initialMass) < 0.2,
            $"SCN.11 soucet hmoty {totalEaten:F3} kg (A snedl {eatenByA:F3} kg)");
    }

    static void Scenario12()
    {
        T.Section("SCN.12 zaludek a zasobnik: doplnujici pripady (5C)");
        Scenario12FromHunger50();
        Scenario12WolfHunger24AfterFeast();
        Scenario12FullStomachBlocksHunt();
        Scenario12DeerContinuationNoBlink();
    }

    static void Scenario12FromHunger50()
    {
        var wolf = BuildWolf(hunger: 50);
        wolf.World.AddCarcass("mrtvola-1", 0, 0, 80, 502);
        wolf.Decision.SelectIntent(0);
        long tick = 0;
        ActivityStepResult result;
        var guard = 0;
        do
        {
            wolf.Decision.Update(tick);
            result = wolf.Activities.StepActivity(tick, Terrain);
            tick++;
        } while (result.Outcome == ActivityOutcome.InProgress && ++guard < 20000);
        T.Is(result.Outcome == ActivityOutcome.Completed && wolf.Needs.Hunger <= 0.01,
            "SCN.12 vlk Feed z hladu 50 konci hladem 0");

        var deer = Build(new[] { ActivityIds.Eat, ActivityIds.Feed, ActivityIds.Idle },
            new[] { ActivityIds.Eat, ActivityIds.Feed }, hunger: 50);
        deer.World.AddResource(ResourceKind.Food, "pastvina", 0, 0);
        deer.Decision.SelectIntent(0);
        tick = 0;
        guard = 0;
        do
        {
            deer.Decision.Update(tick);
            result = deer.Activities.StepActivity(tick, Terrain);
            tick++;
        } while (result.Outcome == ActivityOutcome.InProgress && ++guard < 20000);
        T.Is(result.Outcome == ActivityOutcome.Completed && deer.Needs.Hunger <= 0.01,
            "SCN.12 lan Eat z hladu 50 konci hladem 0");
    }

    static void Scenario12WolfHunger24AfterFeast()
    {
        var wolf = BuildWolf(hunger: 100);
        wolf.World.AddCarcass("mrtvola-1", 0, 0, 100, 502);
        wolf.Decision.SelectIntent(0);
        long tick = 0;
        while (wolf.Needs.Hunger > 0.01 && tick < 15000)
        {
            wolf.Decision.Update(tick);
            wolf.Activities.StepActivity(tick, Terrain);
            tick++;
        }
        var v = wolf.Activities.Vyziva!;
        var startTick = tick;
        var sixHours = ModuleCadence.TicksPerGameHour * 6;
        for (var t = startTick + 1; t <= startTick + sixHours; t++)
        {
            _ = v.Hunger(t);
            wolf.Needs.Update(t);
        }
        var endTick = startTick + sixHours;
        var hunger = v.Hunger(endTick);
        T.Is(hunger is > 20 and < 28,
            $"SCN.12 vlk po hostine dosahl za 6 h hladu {hunger:F2} (plan ~24)");
    }

    static void Scenario12FullStomachBlocksHunt()
    {
        var attrs = ReferenceCreatures.WolfAttributesModule();
        var needs = new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0, hunger: 50);
        var species = ReferenceCreatures.WolfNutrition;
        var v = new VyzivaModule(species, needs, stomachKJ: species.StomachCapacityKJ - 200,
            stomachKg: 2, energyStoreKJ: species.DailyEnergyNeedKJ * 3, digestionUpdatedTick: 0);
        var movement = new MovementModule(ReferenceCreatures.WolfMovement,
            ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAnatomyModule(), needs, attrs);
        var perception = new StubPerception();
        var world = new WorldQueryStub();
        var sink = new BufferedDecisionLogSink(4096);
        var decision = new DecisionModule(needs, perception, movement,
            entityId: "vlk-1", logSink: sink, configuration: ReferenceCreatures.WolfDecision,
            worldQuery: world, vyziva: v);
        var rig = new HuntRig
        {
            Decision = decision, Needs = needs, Movement = movement, Perception = perception,
            World = world, Sink = sink,
            Activities = new ActivitiesModule(decision, world,
                new ActivitiesConfiguration(
                    new[] { ActivityIds.Feed, ActivityIds.Hunt, ActivityIds.Escape, ActivityIds.Drink,
                        ActivityIds.Rest },
                    drinkEffectPointsPerGameHour: 30, feedEffectPointsPerGameHour: 0), vyziva: v),
        };
        PerceivePrey(rig, 50);
        rig.Decision.SelectIntent(0);
        var hunt = TraceFor(rig, 0, ActivityIds.Hunt);
        T.Is(hunt is { Rejection: RejectionReason.StomachFull },
            "SCN.12 tezky zaludek blokuje Hunt pri hladu 50: " + hunt?.Rejection);
    }

    static void Scenario12DeerContinuationNoBlink()
    {
        var rig = Build(new[] { ActivityIds.Eat, ActivityIds.Feed, ActivityIds.Idle },
            new[] { ActivityIds.Eat, ActivityIds.Feed }, hunger: 30);
        // Audit 5C: bez pastvy by Eat nikdy nezačal a test by procházel naprázdno.
        rig.World.AddResource(ResourceKind.Food, "pastvina", 0, 0);
        rig.Decision.SelectIntent(0);
        var tick = 0L;
        var starts = 0;
        var prev = ActivityIds.Eat;
        while (rig.Needs.Hunger > 5 && tick < 15000)
        {
            rig.Decision.Update(tick);
            rig.Activities.StepActivity(tick, Terrain);
            var id = rig.Decision.GetCurrentIntent(tick)?.ActivityId ?? "";
            if (id == ActivityIds.Eat && prev != ActivityIds.Eat) starts++;
            prev = id;
            tick++;
        }
        T.Is(starts == 0 && rig.Needs.Hunger <= 5 && rig.Decision.GetCurrentIntent(tick)?.ActivityId == ActivityIds.Eat,
            $"SCN.12 lan s faktor pokracovani 0 (R5-37 A) neblika Eat/Idle ({starts} novych startu)");
    }

    static void FeedTickPerformance1000()
    {
        T.Section("M06 rez 5C: tik 1000 entit s krokem Feed");
        foreach (var (withSink, measure) in new[] { (false, false), (true, false), (false, true), (true, true) })
        {
            var rigs = new HuntRig[1000];
            for (var i = 0; i < rigs.Length; i++)
            {
                rigs[i] = BuildWolf(withSink: withSink, sinkCapacity: 256);
                rigs[i].World.AddCarcass($"m-{i}", 0, 0, 60, 502);
                rigs[i].Movement.MoveToward(new MoveTarget(0, 0));
                rigs[i].Decision.SelectIntent(0);
                rigs[i].Activities.StepActivity(0, Terrain);
            }
            void TickAll(long t)
            {
                for (var i = 0; i < rigs.Length; i++)
                {
                    rigs[i].Decision.Update(t);
                    rigs[i].Activities.StepActivity(t, Terrain);
                }
            }
            for (long t = 1; t <= 100; t++) TickAll(t);
            const int ticks = 200;
            var watch = Stopwatch.StartNew();
            for (long t = 101; t <= 100 + ticks; t++) TickAll(t);
            watch.Stop();
            if (!measure) continue;
            var msPerTick = watch.Elapsed.TotalMilliseconds / ticks;
            Console.WriteLine(
                $"  M06 tik 1 000 entit s rozhodnutim a krokem Feed, sink {(withSink ? "zapnuty" : "vypnuty")}: {msPerTick:F3} ms");
            var allocated = SteadyAllocatedBytes(TickAll, 301, 20, 30);
            T.Is(allocated == 0,
                $"tik 1 000 Feed nealokuje, sink {(withSink ? "zapnuty" : "vypnuty")} ({allocated} B)");
            T.Is(msPerTick < 2.5,
                $"tik 1 000 entit s Feed pod 2,5 ms, sink {(withSink ? "zapnuty" : "vypnuty")} ({msPerTick:F3} ms)");
        }
    }
}