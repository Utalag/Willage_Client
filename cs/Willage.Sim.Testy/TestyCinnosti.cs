using Willage.Sim.Cinnosti;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Profily;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Udalosti;

namespace Willage.Sim.Testy;

/// <summary>Testy vykonání činností (PROP sim-cinnosti) — pohyb, pití, spánek, práce, procházka, útěk.</summary>
public static partial class TestyCinnosti
{
    public static void Spust()
    {
        ProfilProvedeni();
        KatalogCinnostiTest();
        PohybTeren();
        PitAJist();
        SpatAZastupna();
        Prochazka();
        UtikatTest();
        IntegraceDen();
        HracASkip();
        ZavislostiCinnosti();
        VykonCinnosti();
        Lov();
        Revize();
    }

    static void PohybTeren()
    {
        T.Sekce("pohyb po terénu");
        var teren = new CacheTerenu(new FunkcniTeren((x, z) =>
        {
            if (x > 30 && x < 40 && z > -5 && z < 5) return new BodPovrchu(0, 0, true);
            return new BodPovrchu(0, 0, false);
        }));
        teren.Predehrej(0, -10, 50, 10);
        var pred = teren.PocetDotazuNaZdroj;
        double x = 0, z = 0;
        double rk = 0.1;
        bool posun = KrokPoTerenu.KrokK(ref x, ref z, 10, 0, 2.0, rk, teren);
        T.Je(posun && Math.Abs(x - 0.2) < 1e-9 && z == 0, "krok = rychlost × RealnyKrok");
        KrokPoTerenu.KrokK(ref x, ref z, 0, 0, 2.0, rk, teren);
        T.Je(x == 0, "nepřekročí cíl");
        x = 35; z = 0;
        KrokPoTerenu.KrokK(ref x, ref z, 45, 0, 1.0, rk, teren, zkousetObchazeni: false);
        T.Je(x == 35, "moře — bez obcházení stojí");
        teren.VyskaV(1, 1);
        T.Je(teren.PocetDotazuNaZdroj == pred, "výška z cache bez dotazu na zdroj");

        x = 0; z = 0;
        var blok = new CacheTerenu(new FunkcniTeren((px, pz) => new BodPovrchu(0, 0, px > 0.05 && px < 3)));
        blok.Predehrej(-1, -1, 10, 1);
        bool hybe = KrokPoTerenu.KrokK(ref x, ref z, 5, 0, 1.0, 1.0, blok);
        T.Je(hybe && x > 0, "obchází ±45°/±90°");
    }

    static void PitAJist()
    {
        T.Sekce("pití a jíst");
        var s = ScenaCinnosti();
        var voda = PridatNpc(s, "test_zdroj_vody", 8, 0);
        var byd = PridatNpc(s, "test_bydlozere", 0, 0, new PotrebyKomponenta { Zizen = 80 });
        s.Tik();
        NastavZamer(s, byd, "pit", voda);
        float pred = s.Entity.Vezmi<PotrebyKomponenta>(byd).Zizen;
        double x0 = s.Entity.Vezmi<PolohaKomponenta>(byd).X;
        int udalosti = 0;
        for (int i = 0; i < 500; i++)
        {
            s.Tik();
            udalosti += s.Udalosti.ProTentoTik.OfType<UdalostPotrebaUspokojena>().Count();
            if (s.Entity.Vezmi<ZamerKomponenta>(byd).Hotovo) break;
        }
        s.Tik();
        float po = s.Entity.Vezmi<PotrebyKomponenta>(byd).Zizen;
        bool splneno = s.Udalosti.ProTentoTik.OfType<UdalostCinnostDokoncena>().Any(d => d.Vysledek == VysledekCinnosti.Splneno);
        T.Je(s.Entity.Vezmi<PolohaKomponenta>(byd).X > x0 + 1, "jde ke zdroji");
        T.Je(po < pred && po <= 15 && splneno && s.Entity.Vezmi<ZamerKomponenta>(byd).Hotovo, "žízeň klesá a Splneno");
        T.Je(pred - po >= 6 && udalosti >= 1 && udalosti <= (pred - po) / 4 + 2, "davkaBodu: obnova v dávkách");

        var s2 = ScenaCinnosti();
        var v2 = PridatNpc(s2, "test_zdroj_vody", 4, 0);
        var b2 = PridatNpc(s2, "test_bydlozere", 0, 0, new PotrebyKomponenta { Zizen = 70 });
        s2.Tik();
        NastavZamer(s2, b2, "pit", v2);
        s2.Entity.Zrus(v2);
        s2.Tik();
        T.Je(s2.Entity.Vezmi<ZamerKomponenta>(b2).Hotovo, "zrušený zdroj → Hotovo");
        s2.Tik();
        T.Je(s2.Udalosti.ProTentoTik.OfType<UdalostCinnostDokoncena>().Any(d => d.Vysledek == VysledekCinnosti.NeplatnyCil), "zrušený zdroj → NeplatnyCil");
    }

    static void SpatAZastupna()
    {
        T.Sekce("spát a zástupná práce");
        var s = ScenaCinnosti();
        var e = PridatNpc(s, "test_bydlozere", 0, 0, new PotrebyKomponenta { Unava = 85 });
        s.Tik();
        NastavZamer(s, e, "spat");
        for (int i = 0; i < 900; i++) { s.Tik(); if (s.Entity.Vezmi<ZamerKomponenta>(e).Hotovo) break; }
        s.Tik();
        float unava = s.Entity.Vezmi<PotrebyKomponenta>(e).Unava;
        T.Je(unava <= 15, $"spánek pod prahem (unava={unava:0.0})");

        var s2 = ScenaCinnosti();
        var p = PridatNpc(s2, "test_bydlozere", 0, 0);
        s2.Tik();
        NastavZamer(s2, p, "zastupna_prace");
        double start = s2.Hodiny.HerniSekundy;
        for (int i = 0; i < 500; i++) s2.Tik();
        T.Je(s2.Entity.Vezmi<ZamerKomponenta>(p).Hotovo, "práce po TrvaniS");
        T.Je(s2.Hodiny.HerniSekundy - start >= 54, "alespoň ~60 herních s");

        var s3 = ScenaCinnosti(KatalogProfilu.ZeJson("""
            {"druh":"test_nekonecna","polovicniVzdalenostM":1,"rychlostChuzeMS":1,"rychlostBehuMS":1,
             "cinnosti":[{"cinnost":"zastupna_prace","zaklad":1,"vaha":0,"kratka":false}],
             "provedeni":[{"cinnost":"zastupna_prace","trvaniS":0},{"cinnost":"utikat","bezpecnaVzdalenostM":5}]}
            """));
        var n = PridatNpc(s3, "test_nekonecna", 0, 0);
        s3.Tik();
        NastavZamer(s3, n, "zastupna_prace");
        for (int i = 0; i < 20; i++) s3.Tik();
        T.Je(!s3.Entity.Vezmi<ZamerKomponenta>(n).Hotovo, "trvaniS 0 nikdy samo");
    }

    static void Prochazka()
    {
        T.Sekce("procházet");
        var more = new CacheTerenu(new FunkcniTeren((x, z) => new BodPovrchu(0, 0, x * x + z * z > 25)));
        more.Predehrej(-15, -15, 15, 15);
        var s = ScenaCinnosti(teren: more, seed: 42);
        var e = PridatNpc(s, "test_bydlozere", 0, 0);
        s.Tik();
        NastavZamer(s, e, "prochazet");
        var xs = new List<(double X, double Z)>();
        for (int i = 0; i < 400; i++)
        {
            s.Tik();
            ref var pol = ref s.Entity.Vezmi<PolohaKomponenta>(e);
            xs.Add((pol.X, pol.Z));
            if (s.Entity.Vezmi<ZamerKomponenta>(e).Hotovo) break;
        }
        double maxR = xs.Max(v => Math.Sqrt(v.X * v.X + v.Z * v.Z));
        T.Je(maxR <= 14.5, "bod v polomerM");
        T.Je(!xs.Any(v => v.X * v.X + v.Z * v.Z > 25), "ne ve vodě zátoky");

        var s2 = ScenaCinnosti(teren: new FunkcniTeren((_, _) => new BodPovrchu(0, 0, true)), seed: 1);
        var b = PridatNpc(s2, "test_bydlozere", 0, 0);
        s2.Tik();
        NastavZamer(s2, b, "prochazet");
        s2.Tik();
        s2.Tik();
        T.Je(s2.Entity.Vezmi<ZamerKomponenta>(b).Hotovo, "blokace → Hotovo");
    }

    static void UtikatTest()
    {
        T.Sekce("utíkat");
        var s = ScenaCinnosti();
        var hrozba = PridatNpc(s, "test_dravec", 0, 0);
        var utek = PridatNpc(s, "test_bydlozere", 2, 0);
        s.Tik();
        NastavZamer(s, utek, "utikat", hrozba);
        double d0 = KrokPoTerenu.Vzdalenost(2, 0, 0, 0);
        s.Tik();
        double d1 = KrokPoTerenu.Vzdalenost(s.Entity.Vezmi<PolohaKomponenta>(utek).X, s.Entity.Vezmi<PolohaKomponenta>(utek).Z, 0, 0);
        T.Je(d1 > d0, "vzdaluje se");
        ref var pol = ref s.Entity.Vezmi<PolohaKomponenta>(utek);
        pol.X = 50; pol.Z = 0;
        for (int i = 0; i < 3; i++) s.Tik();
        T.Je(KrokPoTerenu.Vzdalenost(pol.X, pol.Z, 0, 0) >= 28, "v bezpečí stojí");

        s.Entity.Zrus(hrozba);
        s.Tik();
        T.Je(s.Entity.Vezmi<ZamerKomponenta>(utek).Hotovo, "zrušená hrozba → Hotovo");
        s.Tik();
        T.Je(s.Udalosti.ProTentoTik.OfType<UdalostCinnostDokoncena>().Any(d => d.Vysledek == VysledekCinnosti.NeplatnyCil), "zrušená hrozba → NeplatnyCil");
    }
}
