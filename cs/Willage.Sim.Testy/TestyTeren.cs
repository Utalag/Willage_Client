using System.Diagnostics;
using System.Reflection;
using Willage.Sim.Jadro;
using Willage.Sim.Prostor;
using Willage.Sim.Systemy;

namespace Willage.Sim.Testy;

/// <summary>Testy terénu, světa a výkonu dotazů (PROP sim-teren).</summary>
public static class TestyTeren
{
    public static void Spust()
    {
        BodPovrchu();
        JednoduchyTeren();
        FunkcniTeren();
        Svet();
        Zavislosti();
        Vykon();
    }

    static void BodPovrchu()
    {
        T.Sekce("BodPovrchu: hodnotová rovnost");
        var a = new BodPovrchu(12.5, 3, true);
        var b = new BodPovrchu(12.5, 3, true);
        T.Je(a == b && a.VyskaM == 12.5 && a.Material == 3 && a.JeMore, "shoda polí a rovnost");
        T.Je(default(BodPovrchu) == new BodPovrchu(0, 0, false), "default = výška 0, materiál 0, ne moře");
    }

    static void JednoduchyTeren()
    {
        T.Sekce("JednoduchyTeren: konstanta a výchozí členy rozhraní");
        ITerenniPovrch t = new JednoduchyTeren(42, 7);
        T.Je(t.Bod(0, 0) == new BodPovrchu(42, 7, false) && t.Bod(100, -50) == t.Bod(0, 0), "výška a materiál všude stejné");
        T.Blizko(t.VyskaV(1, 2), 42, 0, "VyskaV");
        T.Je(t.JePruchodne(0, 0), "JePruchodne bez moře");
        ITerenniPovrch more = new JednoduchyTeren(0, 1, jeMore: true);
        T.Je(!more.JePruchodne(0, 0) && more.Bod(0, 0).JeMore, "moře → neprůchodné");
        T.Vyhodi<ArgumentOutOfRangeException>(() => t.Bod(double.NaN, 0), "NaN x");
        T.Vyhodi<ArgumentOutOfRangeException>(() => t.Bod(0, double.PositiveInfinity), "∞ z");
        try { t.Bod(double.NaN, 0); } catch (ArgumentOutOfRangeException e) { T.Je(e.ParamName == "x", "výjimka pojmenuje parametr x"); }
    }

    static void FunkcniTeren()
    {
        T.Sekce("FunkcniTeren: svah a moře pod hladinou");
        ITerenniPovrch svah = new FunkcniTeren((x, z) => new BodPovrchu(x + z, 2, z < 0));
        T.Blizko(svah.VyskaV(3, 5), 8, 1e-9, "svah x+z");
        T.Je(svah.Bod(1, -1).JeMore && !svah.Bod(1, 1).JeMore, "moře pod hladinou (z < 0)");
        T.Vyhodi<ArgumentOutOfRangeException>(() => svah.Bod(double.NaN, 1), "NaN");
        T.Vyhodi<ArgumentNullException>(() => new FunkcniTeren(null!), "null funkce");
    }

    static void Svet()
    {
        T.Sekce("svět: výchozí a předaný terén, systém čte přes svet.Teren");
        var vychozi = new SvetSimulace();
        T.Je(vychozi.Teren is JednoduchyTeren, "SvetSimulace().Teren je JednoduchyTeren");
        var vlastni = new FunkcniTeren((_, _) => new BodPovrchu(99, 1, false));
        var svet = new SvetSimulace(new KonfiguraceHodin(), merici: null, teren: vlastni);
        T.Je(ReferenceEquals(svet.Teren, vlastni), "předaný terén se použije");
        var cteci = new TerenCteciSystem();
        svet.Pridej(cteci);
        svet.Tik();
        T.Blizko(cteci.PosledniVyska ?? 0, 99, 0, "systém čte terén přes svet.Teren");
    }

    static void Zavislosti()
    {
        T.Sekce("závislosti: Willage.Sim bez Willage.Gen*");
        var gen = typeof(SvetSimulace).Assembly.GetReferencedAssemblies();
        T.Je(!gen.Any(a => a.Name?.StartsWith("Willage.Gen", StringComparison.Ordinal) == true),
            "GetReferencedAssemblies: žádné Willage.Gen* (" + string.Join(", ", gen.Select(a => a.Name)) + ")");
    }

    static void Vykon()
    {
        T.Sekce("výkon: ns na dotaz (jednoduchý / funkční terén, Release)");
        var jedn = new JednoduchyTeren(5, 1);
        var funk = new FunkcniTeren((x, z) => new BodPovrchu(x * 0.01 + z, 1, false));
        Console.WriteLine($"    JednoduchyTeren: {NsNaDotaz(jedn):0} ns/dotaz");
        Console.WriteLine($"    FunkcniTeren:    {NsNaDotaz(funk):0} ns/dotaz");

        T.Sekce("výkon: tik s N entitami, jeden dotaz na terén na tik (ms na tik)");
        foreach (int n in new[] { 200, 1000 })
        {
            var svet = NaplnSvetTeren(n);
            for (int i = 0; i < 200; i++) svet.Tik();
            svet.Merici.Vymaz();
            int tiku = 3000;
            for (int i = 0; i < tiku; i++) svet.Tik();
            var s = svet.Merici.Souhrn();
            Console.WriteLine($"    N = {n,5}: {s}");
            T.Je(s.Pocet == tiku, $"N={n}: změřeno {tiku} tiků");
            if (n == 200) T.Je(s.PrumerMs < 1.0, $"N=200 s dotazem na terén: průměr {s.PrumerMs:0.0000} ms pod 1 ms");
        }
    }

    static double NsNaDotaz(ITerenniPovrch teren, int opakovani = 500_000)
    {
        double x = 0, z = 0;
        for (int i = 0; i < 10_000; i++) _ = teren.Bod(x, z);
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < opakovani; i++)
        {
            _ = teren.Bod(x, z);
            x += 0.013; z += 0.017;
        }
        return sw.Elapsed.TotalNanoseconds / opakovani;
    }

    static SvetSimulace NaplnSvetTeren(int n)
    {
        var svet = new SvetSimulace();
        svet.Pridej(new TerenDotazNaEntituSystem());
        for (int i = 0; i < n; i++) svet.Entity.Zaloz();
        return svet;
    }

    sealed class TerenCteciSystem : ISystem
    {
        public string Id => "test_cteni_terenu";
        public double? PosledniVyska { get; private set; }
        public void Tik(SvetSimulace svet, Tick tick) => PosledniVyska = svet.Teren.VyskaV(1, 2);
    }

    sealed class TerenDotazNaEntituSystem : ISystem
    {
        public string Id => "test_teren_na_entitu";
        public void Tik(SvetSimulace svet, Tick tick)
        {
            var zive = svet.Entity.Zive;
            for (int i = 0; i < zive.Length; i++)
            {
                var id = zive[i];
                _ = svet.Teren.Bod(id.Hodnota * 0.1, id.Hodnota * 0.07);
            }
        }
    }
}
