using System.Diagnostics;
using Willage.Organism.Decision;
using Willage.Organism.Movement;
using Willage.Organism.Needs;

namespace Willage.Organism.Tests;

/// <summary>Testy fáze 5K: křivky odezvy pro sílu potřeby v M06.</summary>
public static class ResponseCurveTests
{
    public static void Run()
    {
        EvaluateValues();
        EdgesAndMonotonicity();
        Validation();
        EvaluateAllocations();
        CurveChangesRanking();
        LinearCatalogRegression();
    }

    static void EvaluateValues()
    {
        T.Section("M06 rez 5K: hodnoty křivek odezvy");
        AssertCurve(ResponseCurve.Linear, 0, 0, 0.1, 0.1, 0.25, 0.25, 0.5, 0.5, 0.75, 0.75, 0.9, 0.9, 1, 1);
        var power2 = ResponseCurve.PowerCurve(2);
        AssertCurve(power2, 0, 0, 0.1, 0.01, 0.25, 0.0625, 0.5, 0.25, 0.75, 0.5625, 0.9, 0.81, 1, 1);
        var powerHalf = ResponseCurve.PowerCurve(0.5);
        AssertCurve(powerHalf, 0, 0, 0.1, 0.316227766, 0.25, 0.5, 0.5, 0.707106781, 0.75, 0.866025404, 0.9, 0.948683298, 1, 1);
        var logistic = ResponseCurve.LogisticCurve(0.5, 10);
        AssertCurve(logistic, 0, 0, 0.1, 0.01102634, 0.25, 0.0703125, 0.5, 0.5, 0.75, 0.9296875, 0.9, 0.98897366, 1, 1);
        var logisticM3 = ResponseCurve.LogisticCurve(0.3, 12);
        AssertCurve(logisticM3, 0, 0, 0.1, 0.0576847, 0.25, 0.336893, 0.5, 0.915379, 0.75, 0.996434, 0.9, 0.999685, 1, 1);
    }

    static void AssertCurve(ResponseCurve curve, params double[] pairs)
    {
        for (var i = 0; i < pairs.Length; i += 2)
        {
            var x = pairs[i];
            var expected = pairs[i + 1];
            var actual = curve.Evaluate(x);
            T.Is(Math.Abs(actual - expected) < 5e-3,
                $"křivka {curve.Kind} při x={x}: očekáváno {expected}, je {actual}");
        }
    }

    static void EdgesAndMonotonicity()
    {
        T.Section("M06 rez 5K: okraje a monotonie křivek");
        var curves = new[]
        {
            ResponseCurve.Linear,
            ResponseCurve.PowerCurve(2),
            ResponseCurve.PowerCurve(0.5),
            ResponseCurve.LogisticCurve(0.5, 10),
        };
        foreach (var curve in curves)
        {
            T.Is(curve.Evaluate(-1) == 0 && curve.Evaluate(2) == 1,
                "vstup mimo rozsah se ořízne na 0 a 1");
            T.Is(curve.Evaluate(0) == 0 && curve.Evaluate(1) == 1,
                "okraje 0 a 1");
            var prev = -1.0;
            for (var t = 0; t <= 100; t++)
            {
                var x = t / 100.0;
                var y = curve.Evaluate(x);
                T.Is(y >= prev - 1e-12, "monotonie neklesající");
                prev = y;
            }
        }
    }

    static void Validation()
    {
        T.Section("M06 rez 5K: validace parametrů křivky");
        ExpectThrows<ArgumentOutOfRangeException>(() => ResponseCurve.PowerCurve(0));
        ExpectThrows<ArgumentOutOfRangeException>(() => ResponseCurve.PowerCurve(double.NaN));
        ExpectThrows<ArgumentOutOfRangeException>(() => ResponseCurve.LogisticCurve(1.5, 10));
        ExpectThrows<ArgumentOutOfRangeException>(() => ResponseCurve.LogisticCurve(0.5, 0));
        var bad = new ResponseCurve { Kind = ResponseCurveKind.Power, Exponent = -1 };
        ExpectThrows<ArgumentOutOfRangeException>(() => bad.Validate());
    }

    static void ExpectThrows<TException>(Action action) where TException : Exception
    {
        try
        {
            action();
            T.Is(false, $"očekávána výjimka {typeof(TException).Name}");
        }
        catch (TException)
        {
            T.Is(true, "výjimka přišla");
        }
    }

    static void EvaluateAllocations()
    {
        T.Section("M06 rez 5K: 0 B při Evaluate");
        const int iterations = 100_000;
        var curve = ResponseCurve.LogisticCurve(0.5, 10);
        GC.Collect();
        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < iterations; i++)
            _ = curve.Evaluate(i / (double)iterations);
        var bytes = GC.GetAllocatedBytesForCurrentThread() - before;
        T.Is(bytes == 0, $"Evaluate logistiky {iterations}× alokuje {bytes} B");
    }

    static void CurveChangesRanking()
    {
        T.Section("M06 rez 5K: nelineární křivka mění pořadí kandidátů");
        var needs = new PotrebyModule(DecisionAssemblyTests.CustomNeeds(),
            ReferenceCreatures.WolfAttributesModule(), 0, hunger: 20, thirst: 38);
        var movement = new MovementModule(ReferenceCreatures.WolfMovement, ReferenceCreatures.Wolf1(),
            ReferenceCreatures.WolfAnatomyModule(), needs, ReferenceCreatures.WolfAttributesModule());
        var world = new WorldQueryStub();
        world.AddResource(ResourceKind.Food, "pastvina", 10, 0);
        world.AddResource(ResourceKind.Water, "potok", 0, 10);
        Span<IntentOption> buffer = new IntentOption[DecisionTrace.MaxCandidates];
        var linearEat = new ActivityDefinition(ActivityIds.Eat, NeedId.Hunger, TriggerKind.Need, "NEED.Hunger",
            "WF.Eat", TargetKind.Point, ResourceKind.Food);
        var powerEat = new ActivityDefinition(ActivityIds.Eat, NeedId.Hunger, TriggerKind.Need, "NEED.Hunger",
            "WF.Eat", TargetKind.Point, ResourceKind.Food, needCurve: ResponseCurve.PowerCurve(2));
        var linearConfig = new DecisionConfiguration(new[]
        {
            powerEat,
            ActivityCatalog.DefinitionFor(ActivityIds.Drink),
            ActivityCatalog.DefinitionFor(ActivityIds.Idle),
        });
        var decision = new DecisionModule(needs, null, movement, entityId: "vlk-1",
            configuration: linearConfig, worldQuery: world);
        var count = decision.AssembleCandidates(0, buffer, out _);
        var eatStrength = Find(buffer, count, ActivityIds.Eat)!.Value.Candidate.NeedStrength;
        var drinkStrength = Find(buffer, count, ActivityIds.Drink)!.Value.Candidate.NeedStrength;
        T.Is(drinkStrength > eatStrength,
            "mocninná Eat při hladu 20 a žíži 38 má slabší sílu potřeby než Drink; lineární Eat by byla silnější");

        var symmetricConfig = new DecisionConfiguration(new[]
        {
            linearEat,
            ActivityCatalog.DefinitionFor(ActivityIds.Drink),
            ActivityCatalog.DefinitionFor(ActivityIds.Idle),
        });
        var linearDecision = new DecisionModule(needs, null, movement, entityId: "vlk-1",
            configuration: symmetricConfig, worldQuery: world);
        var linearCount = linearDecision.AssembleCandidates(0, buffer, out _);
        var linearEatStrength = Find(buffer, linearCount, ActivityIds.Eat)!.Value.Candidate.NeedStrength;
        var linearDrinkStrength = Find(buffer, linearCount, ActivityIds.Drink)!.Value.Candidate.NeedStrength;
        T.Is(linearEatStrength > linearDrinkStrength, "lineární Eat při stejných datech má silnější sílu potřeby než Drink");
    }

    static void LinearCatalogRegression()
    {
        T.Section("M06 rez 5K: výchozí lineární křivka katalogu");
        var eat = ActivityCatalog.DefinitionFor(ActivityIds.Eat);
        T.Is(eat.NeedCurve.Kind == ResponseCurveKind.Linear
            && eat.NeedCurve.Evaluate(0.5) == 0.5,
            "katalog má lineární křivku");
        var needs = new PotrebyModule(DecisionAssemblyTests.CustomNeeds(),
            ReferenceCreatures.WolfAttributesModule(), 0, hunger: 50);
        var movement = new MovementModule(ReferenceCreatures.WolfMovement, ReferenceCreatures.Wolf1(),
            ReferenceCreatures.WolfAnatomyModule(), needs, ReferenceCreatures.WolfAttributesModule());
        var world = new WorldQueryStub();
        world.AddResource(ResourceKind.Food, "pastvina", 10, 0);
        Span<IntentOption> buffer = new IntentOption[DecisionTrace.MaxCandidates];
        var decision = new DecisionModule(needs, null, movement, entityId: "vlk-1",
            configuration: DecisionConfiguration.Default, worldQuery: world);
        var count = decision.AssembleCandidates(0, buffer, out _);
        var eatOpt = Find(buffer, count, ActivityIds.Eat);
        T.Is(eatOpt is { Admissible: true }
            && Math.Abs(eatOpt.Value.Candidate.NeedStrength - 0.5 * 2) < 1e-9,
            "síla po křivce u výchozího katalogu odpovídá dřívějšímu lineárnímu výpočtu");
    }

    static IntentOption? Find(ReadOnlySpan<IntentOption> buffer, int count, string activityId)
    {
        for (var i = 0; i < count; i++)
            if (buffer[i].Candidate.ActivityId == activityId) return buffer[i];
        return null;
    }
}