using Willage.Gen.Api;
using Willage.Gen.Api.Konfigurator;
using Willage.Gen.Data;

namespace Willage.Gen.Testy;

/// <summary>Gen-UI (okno Generátor světa): logika bez Godotu – hledání parametrů, text nápovědy z metadat. Godot část: GeneratorSvetaTest.</summary>
public static class TestyGenUi
{
    public static void Spust()
    {
        var data = DataSveta.Najdi(AppContext.BaseDirectory);
        var kes = Path.Combine(Path.GetTempPath(), "willage-test-kes-6d");
        var g = new GeneratorSveta(data, kes);

        T.Sekce("Gen-UI 3: hledání parametrů (diakritika, víc slov, skupina, jednotka)");
        T.Je(HledaniParametru.Normalizuj("Šířka Řeky Ž") == "sirka reky z", "normalizace: malá písmena bez diakritiky");
        T.Je(HledaniParametru.Slova("  Sklon  eroze ").SequenceEqual(new[] { "sklon", "eroze" }) && HledaniParametru.Slova(" ").Count == 0, "slova dotazu");
        var vse = new Dictionary<string, PopisKonfiguratoru>();
        foreach (var m in g.Moduly.Seznam().Where(m => !m.Zastupny)) vse[m.Id] = Konfigurator.Sestav(m.Id, g.Moduly.Parametry(m.Id), false);
        int celkem = vse.Values.Sum(k => k.PocetEditoru);
        T.Je(celkem == 202 && vse.Values.All(k => HledaniParametru.Najdi(k, "") is null && HledaniParametru.Najdi(k, "   ") is null), "prázdný dotaz = žádný filtr (202 parametrů)");

        var m0 = vse["M0"]; var seed = HledaniParametru.Najdi(m0, "seed");
        T.Je(seed is not null && seed.Contains("ParametrySveta.Seed"), "„seed“ najde ParametrySveta.Seed v M0");
        T.Je(HledaniParametru.Najdi(m0, "SEED")!.SetEquals(seed!), "velikost písmen nevadí");
        var m4 = vse["M4"];
        var kk = HledaniParametru.Najdi(m4, "koryto")!;
        T.Je(kk.Count >= 3 && kk.All(id => id.Contains("Koryto", StringComparison.OrdinalIgnoreCase) || HledaniParametru.Seno(m4.Skupiny.SelectMany(s => s.Editory).First(e => e.Parametr.Id == id)).Contains("koryto")), $"„koryto“ v M4: {kk.Count} parametrů (název nebo skupina Koryto)");
        var dva = HledaniParametru.Najdi(m4, "koryto sirk")!;
        T.Je(dva.Count >= 1 && dva.Count < kk.Count && dva.All(kk.Contains), $"dvě slova = průnik ({dva.Count} z {kk.Count})");
        var diak = HledaniParametru.Najdi(m4, "odtok srazky");   // skupina „Odtok a srážky“ bez diakritiky
        T.Je(diak is not null && diak.Count >= 3, $"hledání bez diakritiky najde skupinu „Odtok a srážky“ ({diak?.Count})");
        T.Je(HledaniParametru.Najdi(m4, "xyzneexistuje")!.Count == 0, "neexistující slovo = 0 výsledků");
        var jedn = vse.Values.SelectMany(k => k.Skupiny.SelectMany(s => s.Editory)).Where(e => e.Parametr.Jednotka == "m").Select(e => e.Parametr.Id).ToHashSet();
        var hl = vse.Values.Select(k => HledaniParametru.Najdi(k, "[m]")).Where(x => x is not null).SelectMany(x => x!).ToHashSet();
        T.Je(jedn.Count > 0 && jedn.IsSubsetOf(hl), $"hledání podle jednotky „[m]“ najde všech {jedn.Count} parametrů v metrech");
    }
}
