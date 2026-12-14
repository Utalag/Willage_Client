using Willage.Organism.Activities;
using Willage.Organism.Decision;
using Willage.Organism.Needs;
using Willage.Organism.Nutrition;
using Willage.Organism.Movement;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

/// <summary>
/// Závěrečný audit řezu 5 M06 (5C): převzetí mrtvoly s přesným účtem, vypršení mrtvoly,
/// přesná rezerva SCN.12, návrat k mrtvole po trávení, blikání s faktorem 1, pastva s energií.
/// </summary>
public static partial class ActivitiesTests
{
    static void Slice5CAudit()
    {
        CarcassTakeoverOrderAndAccount();
        CarcassExpiresBeforeArrival();
        ReserveAfterFeastMatchesPlan();
        ReturnToCarcassAfterDigestion();
        DeerContinuationFactorOneBlinks();
        PastureWithEnergyFillsStomachKg();
    }

    static readonly DecisionConfiguration FeedOnlyWolf = new(new[]
    {
        ActivityCatalog.DefinitionFor(ActivityIds.Feed),
        ActivityCatalog.DefinitionFor(ActivityIds.Drink),
        ActivityCatalog.DefinitionFor(ActivityIds.Rest),
        ActivityCatalog.DefinitionFor(ActivityIds.Idle),
    }, halfDistanceM: 100);

    static double CarcassLeft(WorldQueryStub world)
        => world.TryGetCarcass("mrtvola-1", out var c) ? c.RemainingMassKg : double.NaN;

    static (CompletionReason? Reason, double HungerB, double Remaining, double EatenA, double EatenB, double AccountB)
        RunTakeover(double initialMass)
    {
        var world = new WorldQueryStub();
        world.AddCarcass("mrtvola-1", 0, 0, initialMass, 502);
        var wolfA = BuildWolf(hunger: 70, sharedWorld: world);
        wolfA.Decision.SelectIntent(0);
        long tick = 0;
        while (initialMass - CarcassLeft(world) < 0.35 && tick < 3000)
        {
            wolfA.Decision.Update(tick);
            wolfA.Activities.StepActivity(tick, Terrain);
            tick++;
        }
        var eatenA = initialMass - CarcassLeft(world);
        var wolfB = BuildWolf(hunger: 85, sharedWorld: world, decisionConfigurationOverride: FeedOnlyWolf);
        var v = wolfB.Activities.Vyziva!;
        var start = tick;
        var s0 = v.StomachKJ(start);
        var b0 = v.EnergyStoreKJ(start);
        var massStart = CarcassLeft(world);
        wolfB.Decision.SelectIntent(tick);
        CompletionReason? reason = null;
        var last = tick;
        for (var guard = 0; guard < 50000; guard++)
        {
            wolfB.Decision.Update(tick);
            var result = wolfB.Activities.StepActivity(tick, Terrain);
            last = tick;
            tick++;
            if (result.ActivityId == ActivityIds.Feed && result.Outcome != ActivityOutcome.InProgress)
            {
                foreach (var e in HuntEvents(wolfB))
                    if (e.EventId == DecisionEvents.IntentCompleted && e.ActivityId == ActivityIds.Feed)
                        reason = e.CompletionReason;
                break;
            }
        }
        var remaining = CarcassLeft(world);
        var eatenB = massStart - remaining;
        var hours = (last - start) / (double)ModuleCadence.TicksPerGameHour;
        var account = v.StomachKJ(last) + v.EnergyStoreKJ(last) - s0 - b0
            + v.Species.EnergyPerGameHour * hours - eatenB * 10 * 502;
        return (reason, v.Hunger(last), remaining, eatenA, eatenB, account);
    }

    static void CarcassTakeoverOrderAndAccount()
    {
        T.Section("M06 rez 5C audit: prevzeti mrtvoly, poradi Sated pred CarcassDepleted a presny ucet");
        var small = RunTakeover(9.5);
        T.Is(small.Reason == CompletionReason.CarcassDepleted && small.Remaining == 0 && small.HungerB > 1
            && Math.Abs(small.EatenA + small.EatenB - 9.5) < 1e-9 && Math.Abs(small.AccountB) < 1e-6,
            $"mrtvola 9,5 kg: vlk B {small.Reason} pri hladu {small.HungerB:F2}, A {small.EatenA:F4} + B {small.EatenB:F4} kg, ucet B {small.AccountB:E2} kJ");
        var large = RunTakeover(60);
        T.Is(large.Reason == CompletionReason.Sated && large.HungerB == 0 && large.Remaining > 40
            && Math.Abs(large.EatenA + large.EatenB + large.Remaining - 60) < 1e-9 && Math.Abs(large.AccountB) < 1e-6,
            $"mrtvola 60 kg: vlk B {large.Reason} pri hladu {large.HungerB:F4}, zbylo {large.Remaining:F3} kg, ucet B {large.AccountB:E2} kJ");
    }

    static void CarcassExpiresBeforeArrival()
    {
        T.Section("SCN.11 varianta: mrtvola vyprsi drive, nez vlk B dorazi (TargetLost)");
        var world = new WorldQueryStub { CarcassLifetimeTicks = 10 };
        world.AddCarcass("mrtvola-1", 0, 0, 30, 502);
        var wolf = BuildWolf(hunger: 85, sharedWorld: world, positionX: 120, decisionConfigurationOverride: FeedOnlyWolf);
        var v = wolf.Activities.Vyziva!;
        var s0 = v.StomachKJ(0);
        wolf.Decision.SelectIntent(0);
        T.Is(wolf.Decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Feed, "vlk B zvolil Feed na vzdalenou mrtvolu");
        ActivityStepResult result = default;
        long tick = 0;
        for (; tick < 400; tick++)
        {
            world.SetTick(tick);
            result = wolf.Activities.StepActivity(tick, Terrain);
            if (result.Outcome != ActivityOutcome.InProgress) break;
        }
        var events = HuntEvents(wolf);
        T.Is(result.ActivityId == ActivityIds.Feed && result.Outcome == ActivityOutcome.Failed
            && events.Any(e => e.EventId == DecisionEvents.TargetLost)
            && !events.Any(e => e.EventId == DecisionEvents.IntentCompleted && e.ActivityId == ActivityIds.Feed)
            && !world.TryGetCarcass("mrtvola-1", out _) && v.StomachKJ(tick) <= s0 && wolf.Movement.PositionX > 5,
            $"Feed konci Failed s TargetLost v tiku {tick} pred dorazenim (x {wolf.Movement.PositionX:F1} m), nic nesnedl");
    }

    static void ReserveAfterFeastMatchesPlan()
    {
        T.Section("SCN.12 presne: vyhladovely vlk po plnem zaludku, hlad 24 za 6 h, 83 a rezerva 34 % za 24 h (plan 21.2)");
        var attrs = ReferenceCreatures.WolfAttributesModule();
        var needs = new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0, hunger: 0);
        var sp = ReferenceCreatures.WolfNutrition;
        var v = new VyzivaModule(sp, needs, stomachKJ: sp.StomachCapacityKJ, stomachKg: 0,
            energyStoreKJ: 0, digestionUpdatedTick: 0);
        var c = sp.StomachCapacityKJ;
        var t = (double)sp.StomachEmptyingHours!;
        var e = sp.EnergyPerGameHour;
        var bref = v.EnergyStoreReferenceKJ;
        double Model(double h)
        {
            var s = Math.Max(0, c * (1 - h / t));
            var b = Math.Max(0, c - s - e * h);
            return (1 - s / c) * (50 + 50 * Math.Max(0, 1 - b / bref));
        }
        long Tk(double h) => (long)Math.Round(h * ModuleCadence.TicksPerGameHour);
        var h0 = v.Hunger(0);
        var h6 = v.Hunger(Tk(6));
        needs.Update(Tk(6));
        var h13 = v.Hunger(Tk(13.2));
        var h24 = v.Hunger(Tk(24));
        var f24 = v.EnergyStoreFraction(Tk(24));
        var f36 = v.EnergyStoreFraction(Tk(36));
        var h48 = v.Hunger(Tk(48));
        T.Is(h0 == 0 && Math.Abs(h6 - Model(6)) < 1e-9 && Math.Abs(h6 - 24) < 0.1,
            $"hlad za 6 h {h6:F3} (model {Model(6):F3}, plan 24)");
        T.Is(Math.Abs(needs.Hunger - h6) < 1e-9, $"potreby hlasi tentyz hlad ({needs.Hunger:F3})");
        T.Is(Math.Abs(h13 - Model(13.2)) < 1e-9 && Math.Abs(h13 - 50) < 0.5, $"hlad za 13,2 h {h13:F3} (plan 50)");
        T.Is(Math.Abs(h24 - 83) < 0.1 && Math.Abs(f24 - 0.34) < 0.001,
            $"za 24 h hlad {h24:F3} (plan 83) a rezerva {f24 * 100:F2} % (plan 34 %)");
        T.Is(f36 < f24 && Math.Abs(h48 - 93) < 0.1 && Math.Abs(h48 - Model(48)) < 1e-9,
            $"rezerva po vyprazdneni klesa ({f36 * 100:F2} %), hlad za 48 h {h48:F3} (plan 93)");
    }

    static void ReturnToCarcassAfterDigestion()
    {
        T.Section("SCN.12: plny zaludek blokuje Feed, po uvolneni StomachResumeFraction se vlk vrati k mrtvole");
        var attrs = ReferenceCreatures.WolfAttributesModule();
        var needs = new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0, hunger: 0);
        var sp = ReferenceCreatures.WolfNutrition;
        var v = new VyzivaModule(sp, needs, stomachKJ: sp.StomachCapacityKJ, stomachKg: 0,
            energyStoreKJ: 0, digestionUpdatedTick: 0);
        var movement = new MovementModule(ReferenceCreatures.WolfMovement,
            ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAnatomyModule(), needs, attrs);
        var perception = new StubPerception();
        var world = new WorldQueryStub { CarcassLifetimeTicks = 0 };
        world.AddCarcass("mrtvola-1", 0, 0, 100, 502);
        var sink = new BufferedDecisionLogSink(16384);
        var decision = new DecisionModule(needs, perception, movement, entityId: "vlk-1", logSink: sink,
            configuration: ReferenceCreatures.WolfDecision, worldQuery: world, vyziva: v);
        var rig = new HuntRig
        {
            Decision = decision, Needs = needs, Movement = movement, Perception = perception, World = world, Sink = sink,
            Activities = new ActivitiesModule(decision, world, new ActivitiesConfiguration(
                new[] { ActivityIds.Feed, ActivityIds.Hunt, ActivityIds.Escape, ActivityIds.Drink, ActivityIds.Rest },
                drinkEffectPointsPerGameHour: 30, feedEffectPointsPerGameHour: 0), vyziva: v),
        };
        var resumeTick = (long)Math.Ceiling(decision.StomachResumeThreshold(ActivityIds.Feed)
            * (double)sp.StomachEmptyingHours! * ModuleCadence.TicksPerGameHour);
        RejectionReason? earlyRejection = null;
        long firstFeed = -1;
        for (long tick = 0; tick < 24 * ModuleCadence.TicksPerGameHour; tick++)
        {
            if (tick == 0) decision.SelectIntent(0); else decision.Update(tick);
            if (tick == resumeTick - 600)
            {
                decision.SelectIntent(tick);
                earlyRejection = TraceFor(rig, tick, ActivityIds.Feed)?.Rejection;
            }
            if (decision.GetCurrentIntent(tick)?.ActivityId == ActivityIds.Feed) { firstFeed = tick; break; }
            rig.Activities.StepActivity(tick, Terrain);
        }
        Console.WriteLine($"  audit 5C: navrat k mrtvole v tiku {firstFeed}, prah volneho mista od tiku {resumeTick}, hlad {needs.Hunger:F2}");
        T.Is(earlyRejection == RejectionReason.StomachFull, $"hodinu pred prahem je Feed StomachFull ({earlyRejection})");
        T.Is(firstFeed >= resumeTick && firstFeed <= resumeTick + 600,
            $"vlk se vrati k mrtvole po uvolneni prahu (tik {firstFeed}, prah {resumeTick})");
    }

    static int DeerEatStarts(double factor)
    {
        var defs = new[]
        {
            new ActivityDefinition(ActivityIds.Eat, NeedId.Hunger, TriggerKind.Need, "NEED.Hunger", "WF.Eat",
                TargetKind.Point, ResourceKind.Food, costTime: 0.2, costFatigue: 0.1, costMaterial: 0.3,
                continuationCostFactor: factor, requiresStomachSpace: true),
            ActivityCatalog.DefinitionFor(ActivityIds.Feed),
            ActivityCatalog.DefinitionFor(ActivityIds.Idle),
        };
        var rig = Build(new[] { ActivityIds.Eat, ActivityIds.Feed, ActivityIds.Idle },
            new[] { ActivityIds.Eat, ActivityIds.Feed }, hunger: 30,
            decisionConfiguration: new DecisionConfiguration(defs, fleeSafeDistanceM: 30));
        rig.World.AddResource(ResourceKind.Food, "pastvina", 0, 0);
        rig.Decision.SelectIntent(0);
        var starts = 0;
        var prev = "";
        for (long tick = 0; tick < 6 * ModuleCadence.TicksPerGameHour && rig.Needs.Hunger > 0; tick++)
        {
            rig.Decision.Update(tick);
            var id = rig.Decision.GetCurrentIntent(tick)?.ActivityId ?? "";
            if (id == ActivityIds.Eat && prev != ActivityIds.Eat) starts++;
            prev = id;
            rig.Activities.StepActivity(tick, Terrain);
        }
        Console.WriteLine($"  audit 5C: lan faktor {factor}: {starts} startu Eat, hlad {rig.Needs.Hunger:F2}");
        return starts;
    }

    static void DeerContinuationFactorOneBlinks()
    {
        T.Section("SCN.12: lan na pastve s faktorem pokracovani 1 blika Eat/Idle, s 0 (R5-37 A) ne");
        var zero = DeerEatStarts(0);
        var one = DeerEatStarts(1);
        T.Is(zero == 1, $"faktor 0: jeden start Eat ({zero})");
        T.Is(one > 2, $"faktor 1: Eat se opakovane prerusi a znovu startuje ({one})");
    }

    static (long Ticks, CompletionReason? Reason, double Hunger, double KgPerKJ, double Kg) DeerEatRun(double energyPer100g)
    {
        var rig = Build(new[] { ActivityIds.Eat, ActivityIds.Feed, ActivityIds.Idle },
            new[] { ActivityIds.Eat, ActivityIds.Feed }, hunger: 100);
        var v = (VyzivaModule)rig.Activities.Vyziva!;
        rig.World.AddResource(ResourceKind.Food, "pastvina", 1, 0, energyKJPer100g: energyPer100g);
        rig.Decision.SelectIntent(0);
        long tick = 0;
        ActivityStepResult result;
        var guard = 0;
        do
        {
            result = rig.Activities.StepActivity(tick, Terrain);
            tick++;
        } while (result.Outcome == ActivityOutcome.InProgress && ++guard < 20000);
        var last = tick - 1;
        CompletionReason? reason = null;
        foreach (var e in Events(rig))
            if (e.EventId == DecisionEvents.IntentCompleted && e.ActivityId == ActivityIds.Eat) reason = e.CompletionReason;
        var kg = StomachMassKg(v);
        return (last, reason, rig.Needs.Hunger, kg / v.StomachKJ(last), kg);
    }

    static void PastureWithEnergyFillsStomachKg()
    {
        T.Section("M06 rez 5C audit: pastva s energii ve svete plni stomach_kg pres IVyziva.Eat, bez energie jen kJ (DEV.166)");
        var none = DeerEatRun(0);
        var withEnergy = DeerEatRun(250);
        T.Is(none.Kg == 0 && none.Reason == CompletionReason.None && none.Hunger == 0,
            $"bez energie: stomach_kg 0, konec None v tiku {none.Ticks}");
        T.Is(withEnergy.Ticks == none.Ticks && withEnergy.Reason == CompletionReason.None && withEnergy.Hunger == 0
            && withEnergy.Kg > 0 && Math.Abs(withEnergy.KgPerKJ * 2500 - 1) < 1e-9,
            $"s energii 250 kJ/100 g: tentyz konec (tik {withEnergy.Ticks}), stomach_kg {withEnergy.Kg:F3} odpovida kJ / 2 500");
    }
}
