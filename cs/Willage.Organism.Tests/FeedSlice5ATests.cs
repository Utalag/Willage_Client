using Willage.Organism.Activities;
using Willage.Organism.Decision;
using Willage.Organism.Needs;
using Willage.Organism.Nutrition;

namespace Willage.Organism.Tests;

/// <summary>Testy fáze 5A M06: mrtvola, stub světa, složení Feed a skóre pokračování.</summary>
public static class FeedSlice5ATests
{
    static bool Throws<T>(Action action) where T : Exception
    {
        try { action(); return false; }
        catch (T) { return true; }
    }

    public static void Run()
    {
        StubCarcassContract();
        CompositionFeed();
        ContinuationCostEatFeed();
    }

    static void StubCarcassContract()
    {
        T.Section("M06 rez 5A: stub mrtvoly a validace WorldResourceInfo");
        T.Is(Throws<ArgumentOutOfRangeException>(() =>
        {
            _ = new WorldResourceInfo("x", 0, 0, true) { RemainingMassKg = double.NaN };
        }), "NaN hmota mrtvoly se odmitne");
        var stub = new WorldQueryStub();
        stub.AddEntity("korist", 1, 2, WorldEntityKind.Prey);
        T.Is(stub.TryReportKill(0, "korist", out var carcass)
            && carcass.ResourceId == "carcass:korist:1" && carcass.RemainingMassKg == 60,
            "TryReportKill vytvori mrtvolu na miste koristi");
        T.Is(!stub.TryGetEntity("korist", out _)
            && !stub.TryReportKill(0, "korist", out _),
            "druhy TryReportKill vrati false");
        var taken = stub.ConsumeCarcass(0, "carcass:korist:1", 10);
        var again = stub.ConsumeCarcass(0, "carcass:korist:1", 1000);
        stub.TryGetNearestResource(ResourceKind.Carcass, 1, 2, out var left);
        T.Is(Math.Abs(taken - 10) < 1e-9 && Math.Abs(again - 50) < 1e-9 && left.RemainingMassKg == 0
            && !left.Available, "ConsumeCarcass neprekroci zbytek a vycerpa mrtvolu");
        stub.SetTick(ModuleCadence.TicksPerGameHour * 2);
        stub.AddCarcass("c2", 0, 0, 1, 100, createdTick: 0);
        stub.TryGetNearestResource(ResourceKind.Carcass, 0, 0, out var smell);
        T.Is(smell.SmellOutputRadiusM > 10 && smell.SmellOutputRadiusM <= 150,
            "pach mrtvoly roste s starm a je omezeny stropem");
    }

    static void CompositionFeed()
    {
        T.Section("M06 rez 5A: validace slozeni Feed a Hunt");
        var attrs = ReferenceCreatures.WolfAttributesModule();
        var needs = new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0);
        var vyziva = new VyzivaModule(ReferenceCreatures.WolfNutrition, needs);
        var movement = ReferenceCreatures.WolfMovementModule();
        var decision = new DecisionModule(needs, null, movement, entityId: "vlk-1",
            configuration: ReferenceCreatures.WolfDecision);
        var world = new WorldQueryStub();
        T.Is(Throws<ArgumentException>(() => new ActivitiesModule(decision, world,
                new ActivitiesConfiguration(new[] { ActivityIds.Feed, ActivityIds.Hunt },
                    feedEffectPointsPerGameHour: 30))),
            "Feed bez IVyziva se odmitne");
        var wrongNeeds = new VyzivaModule(ReferenceCreatures.WolfNutrition,
            new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0, hunger: 1));
        T.Is(Throws<ArgumentException>(() => new ActivitiesModule(decision, world,
                new ActivitiesConfiguration(new[] { ActivityIds.Feed }, feedEffectPointsPerGameHour: 30),
                vyziva: wrongNeeds)),
            "Feed s jinou instanci potreb se odmitne");
        T.Is(Throws<ArgumentException>(() => new ActivitiesModule(decision, null,
                new ActivitiesConfiguration(new[] { ActivityIds.Hunt }))),
            "Hunt bez sveta se odmitne");
        var perception = ReferenceCreatures.WolfPerceptionModule();
        var fullDecision = new DecisionModule(needs, perception, movement, entityId: "vlk-1",
            configuration: ReferenceCreatures.WolfDecision, worldQuery: world);
        _ = new ActivitiesModule(fullDecision, world,
            new ActivitiesConfiguration(
                new[] { ActivityIds.Feed, ActivityIds.Hunt, ActivityIds.Escape, ActivityIds.Drink, ActivityIds.Rest },
                feedEffectPointsPerGameHour: 30, drinkEffectPointsPerGameHour: 30),
            vyziva: vyziva);
    }

    static void ContinuationCostEatFeed()
    {
        T.Section("M06 rez 5A: ContinuationCostFactor a ostatni cinnosti");
        var feedDef = ActivityCatalog.DefinitionFor(ActivityIds.Feed);
        var huntDef = ActivityCatalog.DefinitionFor(ActivityIds.Hunt);
        T.Is(feedDef.ContinuationCostFactor == 0 && feedDef.Resource == ResourceKind.Carcass
            && ActivityCatalog.DefinitionFor(ActivityIds.Eat).ContinuationCostFactor == 0
            && huntDef.ContinuationCostFactor == 1,
            "katalog Feed/Eat 0, Hunt 1");
        T.Is(Throws<ArgumentOutOfRangeException>(() =>
            new ActivityDefinition(ActivityIds.Rest, NeedId.Fatigue, TriggerKind.Need,
                "NEED.Fatigue", "WF.Rest", TargetKind.Point, continuationCostFactor: 1.1)),
            "ContinuationCostFactor mimo 0 az 1 se odmitne");
        var herb = new SpeciesNutrition(DietType.Herbivore, 27000, 12000, 4500);
        var points = NutritionConversion.HungerPointsPerKg(502, herb.DailyEnergyNeedKJ,
            ReferenceCreatures.DeerNeeds.GetDailyGrowthAtAverageActivity(NeedId.Hunger));
        T.Is(double.IsFinite(points) && points > 0,
            "HungerPointsPerKg pro herbivora a 502 kJ je kladne");
    }
}