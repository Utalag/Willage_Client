using Willage.Sim.Cinnosti;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Udalosti;

namespace Willage.Sim.Testy;

public static partial class TestyCinnosti
{
    static void IntegraceDen()
    {
        T.Sekce("integrace: herní den");
        List<string> UdalostiBeh(ulong seed)
        {
            var s = ScenaCinnosti(seed: seed, plneRozhodovani: true);
            PridatNpc(s, "test_zdroj_vody", 12, 0);
            var byd = PridatNpc(s, "test_bydlozere", 0, 0, new PotrebyKomponenta { Zizen = 55, Hlad = 20, Unava = 10 });
            s.Tik();
            var log = new List<string>();
            for (int i = 0; i < 14_400; i++)
            {
                s.Tik();
                foreach (var u in s.Udalosti.ProTentoTik)
                {
                    if (u is UdalostCinnostDokoncena c) log.Add($"C:{c.Cinnost}:{c.Vysledek}");
                    if (u is UdalostZamerZmenen z) log.Add($"Z:{z.Nova}");
                }
                ref var pot = ref s.Entity.Vezmi<PotrebyKomponenta>(byd);
                if (pot.Zizen > 100.01f || pot.Hlad > 100.01f || pot.Zizen < -0.01f) T.Je(false, "potřeba mimo 0–100");
            }
            return log;
        }
        var a = UdalostiBeh(7);
        var b = UdalostiBeh(7);
        T.Je(a.Count > 5 && a.SequenceEqual(b), "stejný seed = stejná posloupnost událostí");
        T.Je(a.Any(l => l.Contains("pit", StringComparison.Ordinal)), "šel pít");
    }

    static void HracASkip()
    {
        T.Sekce("hráč a přeskočení");
        var s = ScenaCinnosti();
        var hrac = PridatNpc(s, "test_bydlozere", 0, 0, hrac: true);
        NastavZamer(s, hrac, "pit", PridatNpc(s, "test_zdroj_vody", 5, 0));
        double x0 = s.Entity.Vezmi<PolohaKomponenta>(hrac).X;
        s.Tik();
        T.Je(s.Entity.Vezmi<PolohaKomponenta>(hrac).X == x0, "hráč se nepohne");

        var bez = s.Entity.Zaloz();
        s.Entity.Pridej(bez, IdentitaKomponenta.Vytvor("test_bydlozere"));
        s.Entity.Pridej(bez, new PolohaKomponenta(1, 1));
        s.Entity.Pridej(bez, new ZamerKomponenta { Cinnost = "pit", Hotovo = false });
        s.Tik();
        T.Je(s.Entity.Existuje(bez), "bez CinnostKomponenta bez výjimky");
    }
}
