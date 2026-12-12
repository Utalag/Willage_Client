using Willage.Organism.Decision;
using Willage.Organism.Needs;

namespace Willage.Organism.Tests;

/// <summary>
/// Jednotkové testy větve 2A řezu 2 M06: katalog činností jako data konfigurace,
/// kontrakt WorldQuery, rozšíření IPotreby, pauza po honu, kapacita 16 a rezerva
/// Idle, sestavování kandidátů a přípustnost. Testovací šev řezu 1 v 2A zůstává
/// a scénáře SCN.01 až SCN.04 se nemění.
/// </summary>
public static class DecisionAssemblyTests
{
    public static void Run()
    {
        NeedsProfileAccess();
        WorldQueryContract();
    }

    /// <summary>Profil potřeb s různou důležitostí, neaktivním Safety a bez sociálního kontaktu.</summary>
    internal static SpeciesNeeds CustomNeeds() => new(
        new[]
        {
            new NeedProfileEntry(NeedId.Hunger, 2, 1, true),
            new NeedProfileEntry(NeedId.Thirst, 0.5, 1, true),
            new NeedProfileEntry(NeedId.Fatigue, 1, 1, true),
            new NeedProfileEntry(NeedId.Safety, 3, 1, false),
        },
        ReferenceCreatures.ReferenceRates, 1, 1, FatigueRates.DefaultD3(),
        nightWakeRate: 0.5, nightWakeFatigueMult: 0, fullSleepBaseHours: 8,
        restEffectFactor: 0.5, sprintSecondsPerPoint: 2, sprintRecoverySeconds: 120,
        new[] { 10.0, 30.0, 50.0, 70.0, 90.0, 100.0 },
        new[] { 10.0, 30.0, 50.0, 70.0, 90.0, 100.0 });

    static void NeedsProfileAccess()
    {
        T.Section("M06 rez 2A: IPotreby.HasNeed a GetImportance");
        var needs = new PotrebyModule(CustomNeeds(), ReferenceCreatures.WolfAttributesModule(), 0);
        T.Is(needs.HasNeed(NeedId.Hunger) && needs.HasNeed(NeedId.Thirst) && needs.HasNeed(NeedId.Fatigue),
            "HasNeed aktivní potřeby profilu");
        T.Is(!needs.HasNeed(NeedId.Safety), "HasNeed neaktivní potřeby v profilu je false");
        T.Is(!needs.HasNeed(NeedId.SocialContact), "HasNeed potřeby mimo profil je false");
        T.Is(needs.GetImportance(NeedId.Hunger) == 2 && needs.GetImportance(NeedId.Thirst) == 0.5
            && needs.GetImportance(NeedId.Fatigue) == 1,
            "GetImportance vrací důležitost z profilu");
        T.Is(needs.GetImportance(NeedId.Safety) == 0 && needs.GetImportance(NeedId.SocialContact) == 0,
            "GetImportance neaktivní a chybějící potřeby je 0");
        T.Is(needs.GetUrgency(NeedId.Hunger) == 0 && needs.HasNeed(NeedId.Hunger),
            "nulová naléhavost aktivní potřeby se liší od chybějící potřeby");
        var before = GC.GetAllocatedBytesForCurrentThread();
        var sum = 0.0;
        for (var i = 0; i < 10_000; i++)
        {
            if (needs.HasNeed(NeedId.Hunger)) sum += needs.GetImportance(NeedId.Hunger);
            sum += needs.GetImportance(NeedId.SocialContact);
        }
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        T.Is(allocated == 0 && sum == 20_000, $"HasNeed a GetImportance nealokují ({allocated} B)");
    }

    static void WorldQueryContract()
    {
        T.Section("M06 rez 2A: kontrakt IWorldQuery a sdileny stub");
        var world = new WorldQueryStub();
        world.AddEntity("jelen-1", 30, 40, WorldEntityKind.Prey);
        world.AddResource(ResourceKind.Food, "pastvina-daleko", 100, 0);
        world.AddResource(ResourceKind.Food, "pastvina-blizko", 10, 0);
        world.AddResource(ResourceKind.Water, "potok", 0, 5, available: false);
        T.Is(world.TryGetEntity("jelen-1", out var entity)
            && entity.X == 30 && entity.Z == 40 && entity.Kind == WorldEntityKind.Prey,
            "TryGetEntity vrací polohu a druh entity");
        T.Is(!world.TryGetEntity("neexistuje", out _), "TryGetEntity neznámé entity vrací false");
        T.Is(world.TryGetNearestResource(ResourceKind.Food, 0, 0, out var food)
            && food.ResourceId == "pastvina-blizko" && food.Available,
            "TryGetNearestResource vrací nejbližší zdroj potravy");
        T.Is(world.TryGetNearestResource(ResourceKind.Water, 0, 0, out var water) && !water.Available,
            "nedostupný zdroj vody se vrátí s Available=false");
        var empty = new WorldQueryStub();
        T.Is(!empty.TryGetNearestResource(ResourceKind.Food, 0, 0, out _),
            "bez zdroje TryGetNearestResource vrací false");
        var before = GC.GetAllocatedBytesForCurrentThread();
        var hits = 0;
        for (var i = 0; i < 10_000; i++)
        {
            if (world.TryGetEntity("jelen-1", out _)) hits++;
            if (world.TryGetNearestResource(ResourceKind.Food, 0, 0, out _)) hits++;
        }
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        T.Is(allocated == 0 && hits == 20_000, $"dotazy stubu WorldQuery nealokují ({allocated} B)");
    }
}
