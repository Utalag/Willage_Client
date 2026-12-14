using Willage.Organism.Activities;
using Willage.Organism.Decision;
using Willage.Organism.Needs;
using Willage.Organism.Nutrition;

namespace Willage.Organism.Tests;

/// <summary>
/// Testy fáze 5B doplněné nezávislým auditem: násobicí hlad, deficit od dolní
/// meze bez stropu, vypnuté kritické pásmo, odvozený práh R5-49, Q3 A,
/// brzda žaludku u běžícího jídla, srovnání s prototypem plánu a alokace.
/// </summary>
public static partial class ActivitiesTests
{
    static void Slice5BAudit()
    {
        HungerFormulaAndReserve();
        CriticalBandOffWithVyziva();
        DerivedResumeThreshold();
        IntakeRateValidationAndQ3();
        RunningEatNotStoppedByResumeThreshold();
        PrototypeWolfFeedFromHunger100();
        PrototypeDeerEatFromHunger100();
        FeedStepAllocations();
    }

    static (PotrebyModule Needs, VyzivaModule Vyziva) WolfDigestion(double stomachKJ, double storeKJ,
        SpeciesNutrition? nutrition = null)
    {
        var needs = new PotrebyModule(ReferenceCreatures.WolfNeeds, ReferenceCreatures.WolfAttributesModule(), 0);
        var v = new VyzivaModule(nutrition ?? ReferenceCreatures.WolfNutrition, needs,
            stomachKJ: stomachKJ, stomachKg: 0, energyStoreKJ: storeKJ, digestionUpdatedTick: 0);
        return (needs, v);
    }

    static void HungerFormulaAndReserve()
    {
        T.Section("M06 rez 5B audit: nasobici hlad, deficit od dolni meze optima, bez stropu rezervy (R5-32, R5-52)");
        var w = ReferenceCreatures.WolfNutrition;
        var c = w.StomachCapacityKJ;
        var bref = w.DailyEnergyNeedKJ * 5;
        var cases = new (double S, double B, double H)[]
        {
            (0, 0, 100), (0, bref, 50), (c, 0, 0), (c / 2, bref / 2, 0.5 * 75),
            (c / 4, 2 * bref, 0.75 * 50), (0, 10 * bref, 50),
        };
        foreach (var (s, b, h) in cases)
        {
            var (needs, v) = WolfDigestion(s, b);
            T.Is(Math.Abs(v.Hunger(0) - h) < 1e-9 && Math.Abs(needs.Hunger - h) < 1e-9,
                $"H(S={s:F0}, B={b:F0}) = {h} (je {v.Hunger(0):F6})");
        }

        var ranged = new SpeciesNutrition(DietType.Carnivore, 16300, 2400, 44_010, energyStoreDays: 5,
            energyStoreMinDays: 3, energyStoreMaxDays: 7, stomachEmptyingHours: 24, intakeRateKJPerHour: 26_406);
        var (_, vr) = WolfDigestion(0, 16300 * 3, ranged);
        T.Is(vr.EnergyStoreReferenceKJ == 16300 * 3 && vr.EnergyStoreStartKJ == 16300 * 5
            && Math.Abs(vr.Hunger(0) - 50) < 1e-9,
            "Bref = E * dolni mez, start = E * EnergyStoreDays zvlast (R5-52 a A, b A)");

        var (_, full) = WolfDigestion(c, bref);
        var r = w.StomachCapacityKJ / w.StomachEmptyingHours!.Value;
        var e = w.DailyEnergyNeedKJ / 24;
        var tick = ModuleCadence.TicksPerGameHour * 10;
        T.Is(Math.Abs(full.EnergyStoreKJ(tick) - (bref + (r - e) * 10)) < 1e-6 && full.EnergyStoreKJ(tick) > bref,
            "pri plnem zaludku rezerva roste o (r - e) i nad start a dolni mez, bez stropu (R5-52 d A)");
        T.Is(Math.Abs(full.StomachKJ(tick) - (c - r * 10)) < 1e-6, "zaludek se vyprazdnuje rychlosti C/T");
    }

    static void CriticalBandOffWithVyziva()
    {
        T.Section("M06 rez 5B audit: kriticke pasmo hladu vypnute pro druh s vyziva (R5-39)");
        var (starving, _) = WolfDigestion(0, 0);
        var bref = ReferenceCreatures.WolfNutrition.DailyEnergyNeedKJ * 5;
        var (sated, _) = WolfDigestion(ReferenceCreatures.WolfNutrition.StomachCapacityKJ, bref);
        T.Is(starving.Hunger > 90 && sated.Hunger < 1, "hladovejici vlk je v kritickem pasmu, syty ne");
        var h = ModuleCadence.TicksPerGameHour;
        for (var i = 1; i <= 16; i++)
        {
            var kind = i <= 8 ? ActivityKind.Rest : ActivityKind.Walk;
            starving.ReportActivity(i * h, kind, 0.5);
            sated.ReportActivity(i * h, kind, 0.5);
        }
        T.Is(Math.Abs(starving.FatiguePoints - sated.FatiguePoints) < 1e-9,
            $"unava hladovejiciho a syteho druhu s vyziva je stejna ({starving.FatiguePoints:F4} a {sated.FatiguePoints:F4})");
        T.Is(starving.OwnedValues.Contains(PotrebyModule.HungerCriticalHoursKey),
            "klic hunger_critical_hours zustava deklarovany");
    }

    static double ThresholdFor(SpeciesNutrition nutrition, string activityId)
    {
        var needs = new PotrebyModule(ReferenceCreatures.WolfNeeds, ReferenceCreatures.WolfAttributesModule(), 0);
        var v = new VyzivaModule(nutrition, needs);
        var decision = new DecisionModule(needs, vyziva: v);
        return decision.StomachResumeThreshold(activityId);
    }

    static void DerivedResumeThreshold()
    {
        T.Section("M06 rez 5B audit: odvozeny prah obnovy R5-49 A z dat druhu, jen Eat a Feed (S-04)");
        T.Is(Math.Abs(ThresholdFor(ReferenceCreatures.HareNutrition, ActivityIds.Eat) - 0.4132) < 0.001,
            $"zajic Eat 0,41 (je {ThresholdFor(ReferenceCreatures.HareNutrition, ActivityIds.Eat):F4})");
        T.Is(ThresholdFor(ReferenceCreatures.WolfNutrition, ActivityIds.Feed) == 0.25
            && ThresholdFor(ReferenceCreatures.DeerNutrition, ActivityIds.Eat) == 0.25
            && ThresholdFor(ReferenceCreatures.HumanNutrition, ActivityIds.Eat) == 0.25,
            "vlk, lan a clovek 0,25");
        T.Is(ThresholdFor(ReferenceCreatures.HareNutrition, ActivityIds.Hunt) == 0.25,
            "Hunt ma prah StomachResumeFraction i u zajice (S-04)");
        var greedy = new SpeciesNutrition(DietType.Herbivore, 3200, 1000, 284.8, energyStoreDays: 3,
            stomachEmptyingHours: 1.335, intakeRateKJPerHour: 100_000);
        T.Is(ThresholdFor(greedy, ActivityIds.Eat) == 1, "odvozeny prah je oriznuty na 1");
    }

    static void IntakeRateValidationAndQ3()
    {
        T.Section("M06 rez 5B audit: rychlost zrani > C/T a Q3 A (druh s vyziva ji jen s IVyziva)");
        var needs = new PotrebyModule(ReferenceCreatures.WolfNeeds, ReferenceCreatures.WolfAttributesModule(), 0);
        var atFlow = new SpeciesNutrition(DietType.Carnivore, 16300, 2400, 44_010, energyStoreDays: 5,
            stomachEmptyingHours: 24, intakeRateKJPerHour: 44_010.0 / 24);
        var below = new SpeciesNutrition(DietType.Carnivore, 16300, 2400, 44_010, energyStoreDays: 5,
            stomachEmptyingHours: 24, intakeRateKJPerHour: 1000);
        var noRate = new SpeciesNutrition(DietType.Carnivore, 16300, 2400, 44_010, energyStoreDays: 5,
            stomachEmptyingHours: 24);
        T.Is(Throws<InvalidOperationException>(() => new VyzivaModule(atFlow, needs))
            && Throws<InvalidOperationException>(() => new VyzivaModule(below, needs))
            && Throws<InvalidOperationException>(() => new VyzivaModule(noRate, needs)),
            "rychlost rovna C/T, mensi nebo chybejici se pri sestaveni odmitne");

        var deerNeeds = new PotrebyModule(TestNeeds(), ReferenceCreatures.HindAttributes(), 0, hunger: 60);
        _ = new VyzivaModule(ReferenceCreatures.DeerNutrition, deerNeeds);
        var movement = new Movement.MovementModule(ReferenceCreatures.DeerMovement, ReferenceCreatures.Hind(),
            ReferenceCreatures.HindAnatomy(), deerNeeds, ReferenceCreatures.HindAttributes());
        var world = new WorldQueryStub();
        var decision = new DecisionModule(deerNeeds, null, movement, worldQuery: world,
            configuration: DecisionConfig(ActivityIds.Eat, ActivityIds.Idle));
        T.Is(Throws<ArgumentException>(() => new ActivitiesModule(decision, world,
                new ActivitiesConfiguration(new[] { ActivityIds.Eat }, eatEffectPointsPerGameHour: 20))),
            "druh s vyziva a legacy rychlosti bez IVyziva se odmitne (Q3 A)");
    }

    static void RunningEatNotStoppedByResumeThreshold()
    {
        T.Section("M06 rez 5B audit: bezici Eat neprerusi prah obnovy, jen plny zaludek (6.3, N-04)");
        var rig = Build(new[] { ActivityIds.Eat, ActivityIds.Feed, ActivityIds.Idle },
            new[] { ActivityIds.Eat, ActivityIds.Feed }, hunger: 60);
        var v = rig.Activities.Vyziva!;
        rig.World.AddResource(ResourceKind.Food, "pastvina", 3, 0);
        rig.Decision.SelectIntent(0);
        var tick = 0L;
        var guard = 0;
        while (v.StomachFreePoints(tick) > 6 && ++guard < 20000)
        {
            rig.Activities.StepActivity(tick, Terrain);
            tick++;
        }
        rig.Decision.SelectIntent(tick);
        TraceCandidate? eat = null;
        var trace = rig.Decision.GetDecisionTrace(tick);
        if (trace is { } tr)
            for (var i = 0; i < tr.CandidateCount; i++)
                if (tr.Candidates[i].ActivityId == ActivityIds.Eat) eat = tr.Candidates[i];
        T.Is(v.StomachFreePoints(tick) is > 0 and < 12.5
            && rig.Decision.GetCurrentIntent(tick)?.ActivityId == ActivityIds.Eat
            && eat is { Admissible: true },
            $"pri volnem miste {v.StomachFreePoints(tick):F2} bodu bezici Eat zustava pripustny a vybrany");
    }

    static void PrototypeWolfFeedFromHunger100()
    {
        T.Section("M06 rez 5B audit: vlk Feed z hladu 100 proti prototypu planu (1 082 tiku, 9,42 kg, Sated)");
        var rig = BuildWolf(hunger: 100);
        rig.World.AddCarcass("mrtvola-1", 1, 0, 100, 502);
        rig.Decision.SelectIntent(0);
        var tick = 0L;
        ActivityStepResult result;
        var feedingStart = -1L;
        var guard = 0;
        do
        {
            result = rig.Activities.StepActivity(tick, Terrain);
            if (feedingStart < 0 && result.WorkflowStep == "ST.Feed.Feeding") feedingStart = tick;
            tick++;
        } while (result.Outcome == ActivityOutcome.InProgress && ++guard < 20000);
        var eaten = 100 - CarcassMass(rig.World, 1, 0);
        var ticks = tick - 1;
        T.Is(result.Outcome == ActivityOutcome.Completed
            && HuntEvents(rig).Any(e => e.CompletionReason == CompletionReason.Sated)
            && Math.Abs(ticks - 1082) <= 15 && Math.Abs(eaten - 9.42) < 0.05,
            $"konec Sated v tiku {ticks} (krmeni od {feedingStart}), snedeno {eaten:F3} kg");
    }

    static void PrototypeDeerEatFromHunger100()
    {
        T.Section("M06 rez 5B audit: lan Eat z hladu 100 s realnymi daty (b 0,94, T 21 h) proti planu (1 710 tiku)");
        var rig = Build(new[] { ActivityIds.Eat, ActivityIds.Feed, ActivityIds.Idle },
            new[] { ActivityIds.Eat, ActivityIds.Feed }, hunger: 100);
        var v = rig.Activities.Vyziva!;
        T.Is(Math.Abs(v.Species.StomachCapacityKJ / v.Species.DailyEnergyNeedKJ - 0.94) < 1e-9
            && v.Species.StomachEmptyingHours == 21, "lan ma b 0,94 a T 21 h");
        rig.World.AddResource(ResourceKind.Food, "pastvina", 1, 0);
        rig.Decision.SelectIntent(0);
        var tick = 0L;
        ActivityStepResult result;
        var guard = 0;
        do
        {
            result = rig.Activities.StepActivity(tick, Terrain);
            tick++;
        } while (result.Outcome == ActivityOutcome.InProgress && ++guard < 20000);
        var ticks = tick - 1;
        var completed = Events(rig).Where(e => e.EventId == DecisionEvents.IntentCompleted
            && e.ActivityId == ActivityIds.Eat).ToList();
        T.Is(result.Outcome == ActivityOutcome.Completed && TransitionIds(rig).Contains("TR.Eat.04")
            && completed.Count == 1 && completed[0].CompletionReason == CompletionReason.None
            && rig.Needs.Hunger == 0 && Math.Abs(ticks - 1710) <= 15,
            $"Eat konci hladem 0 (duvod None) v tiku {ticks}");
    }

    static long FeedRunAllocations(long steps)
    {
        var rig = BuildWolf(hunger: 100, withSink: false);
        rig.World.AddCarcass("mrtvola-1", 1, 0, 100, 502);
        rig.Decision.SelectIntent(0);
        // Přechody workflow (start, příchod k mrtvole) alokují jednorázově jako
        // u Eat před řezem 5; měří se ustálené kroky krmení s trávením.
        rig.Activities.StepActivity(0, Terrain);
        rig.Activities.StepActivity(1, Terrain);
        var before = GC.GetAllocatedBytesForCurrentThread();
        for (long t = 2; t < steps; t++) rig.Activities.StepActivity(t, Terrain);
        return GC.GetAllocatedBytesForCurrentThread() - before;
    }

    static void FeedStepAllocations()
    {
        T.Section("M06 rez 5B audit: ustaleny krok Feed s travenim bez alokaci");
        FeedRunAllocations(1000);
        var bytes = FeedRunAllocations(1000);
        T.Is(bytes == 0, $"kroky krmeni 2 az 999 s travenim alokuji {bytes} B");
    }
}
