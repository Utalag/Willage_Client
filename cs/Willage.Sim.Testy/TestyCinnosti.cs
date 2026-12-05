using System.Diagnostics;
using Willage.Sim.Cinnosti;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Profily;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Systemy;
using Willage.Sim.Udalosti;

namespace Willage.Sim.Testy;

/// <summary>Testy vykonání činností (PROP sim-cinnosti) — profily, katalog, pohyb, pití, spánek, práce, procházka, útěk.</summary>
public static partial class TestyCinnosti
{
    static KatalogProfilu? _katalog;

    static KatalogProfilu Katalog =>
        _katalog ??= KatalogProfilu.ZeSlozky(Path.Combine(AppContext.BaseDirectory, "Data", "profily_test"));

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

    static void ProfilProvedeni()
    {
        T.Sekce("profily: provedeni");
        var p = KatalogProfilu.ZeJson("""
            {
              "druh": "test_plny_cin", "polovicniVzdalenostM": 5,
              "rychlostChuzeMS": 1, "rychlostBehuMS": 2, "rychlostPlizeniMS": 0.5,
              "provedeni": [
                {"cinnost":"pit","potreba":"zizen","obnovaZaHodinu":50,"dosahM":2,"hotovoKdyzPod":10,"davkaBodu":3},
                {"cinnost":"lovit","potreba":"hlad","dosahM":1,"polomerM":10,"pravdepodobnostUlovu":0.3}
              ],
              "cinnosti": [{"cinnost":"pit","zaklad":0,"vaha":0,"kratka":false}],
              "zajmy": [{"cinnost":"lovit","potreba":"hlad","cil":"x","hodnota":1,"kratka":false}]
            }
            """).Vezmi("test_plny_cin");
        T.Je(p.RychlostChuzeMS == 1 && p.Provedeni.Count == 2 && p.Provedeni[0].DavkaBodu == 3, "načtení polí");
        void Chyba(string json, string frag)
        {
            try { KatalogProfilu.ZeJson(json); T.Je(false, $"chyběla výjimka: {frag}"); }
            catch (InvalidDataException ex) { T.Je(ex.Message.Contains(frag, StringComparison.Ordinal), ex.Message); }
        }
        Chyba("""{"druh":"a","polovicniVzdalenostM":1,"provedeni":[{"cinnost":"pit","preklep":1}]}""", "preklep");
        Chyba("""{"druh":"b","polovicniVzdalenostM":1,"provedeni":[{"cinnost":"pit","pravdepodobnostUlovu":1.2}]}""", "b");
        Chyba("""{"druh":"c","polovicniVzdalenostM":1,"provedeni":[{"cinnost":"pit","davkaBodu":0}]}""", "davkaBodu");
        Chyba("""{"druh":"d","polovicniVzdalenostM":1,"provedeni":[{"cinnost":"pit","potreba":"smad"}]}""", "smad");
        Chyba("""{"druh":"e","polovicniVzdalenostM":1,"provedeni":[{"cinnost":"pit","obnovaZaHodinu":-1}]}""", "e");
    }

    static void KatalogCinnostiTest()
    {
        T.Sekce("katalog činností");
        var kat = KatalogCinnosti.Vychozi();
        T.Je(kat.Pocet == 7 && kat.Najdi("pit") is not null && kat.Najdi("lovit") is not null, "sedm id");
        var volny = new KatalogCinnosti();
        volny.Pridej(PitCinnost.Instance);
        T.Vyhodi<ArgumentException>(() => volny.Pridej(PitCinnost.Instance), "duplicitní Pridej");

        try { kat.Over(KatalogProfilu.ZeJson("""{"druh":"x","polovicniVzdalenostM":1,"zajmy":[{"cinnost":"neexistuje","potreba":"hlad","cil":"c","hodnota":1,"kratka":false}]}""")); T.Je(false, "neznámá činnost"); }
        catch (InvalidDataException ex) { T.Je(ex.Message.Contains("neexistuje", StringComparison.Ordinal), ex.Message); }

        try
        {
            kat.Over(KatalogProfilu.ZeJson("""
                {"druh":"y","polovicniVzdalenostM":1,"cinnosti":[{"cinnost":"pit","zaklad":0,"vaha":0,"kratka":false}],"zajmy":[{"cinnost":"jist","potreba":"hlad","cil":"c","hodnota":1,"kratka":false}]}
                """));
            T.Je(false, "chybí provedeni");
        }
        catch (InvalidDataException ex)
        {
            T.Je(ex.Message.Contains("pit", StringComparison.Ordinal) && ex.Message.Contains("jist", StringComparison.Ordinal), "všechny chyby najednou");
        }

        kat.Over(Katalog);
        var s = new SvetSimulace(new KonfiguraceHodin(), profily: Katalog);
        s.Pridej(new CinnostiSystem());
        T.Vyhodi<InvalidDataException>(() =>
        {
            var ch = new SvetSimulace(new KonfiguraceHodin(), profily: KatalogProfilu.ZeJson("""
                {"druh":"bad","polovicniVzdalenostM":1,"zajmy":[{"cinnost":"pit","potreba":"zizen","cil":"c","hodnota":1,"kratka":false}]}
                """));
            ch.Pridej(new CinnostiSystem());
        }, "Priprav při registraci");
    }

    static SvetSimulace ScenaCinnosti(KatalogProfilu? profily = null, ITerenniPovrch? teren = null, ulong seed = 1, bool plneRozhodovani = false)
    {
        var s = new SvetSimulace(new KonfiguraceHodin(), teren: teren ?? new JednoduchyTeren(), profily: profily ?? Katalog);
        s.Pridej(new PotrebySystem(new RustPotreb()));
        if (plneRozhodovani)
            s.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 10 }));
        s.Pridej(new CinnostiSystem(seed: seed));
        s.Pridej(new ProstorSystem());
        return s;
    }

    static EntitaId PridatNpc(SvetSimulace s, string druh, double x, double z, PotrebyKomponenta? pot = null, bool hrac = false)
    {
        var id = s.Entity.Zaloz();
        s.Entity.Pridej(id, IdentitaKomponenta.Vytvor(druh, jeHracovaPostava: hrac));
        s.Entity.Pridej(id, new PolohaKomponenta(x, z));
        s.Entity.Pridej(id, CinnostKomponenta.Pro(x, z));
        s.Entity.Pridej(id, new ZamerKomponenta());
        if (pot is { } p) s.Entity.Pridej(id, p);
        s.Mrizka.Aktualizuj(id, x, z);
        return id;
    }

    static void NastavZamer(SvetSimulace s, EntitaId id, string cinnost, EntitaId cil = default)
    {
        ref var z = ref s.Entity.Vezmi<ZamerKomponenta>(id);
        z.Cinnost = cinnost;
        z.Cil = cil;
        z.Hotovo = false;
        z.Naleha = false;
        z.ZacatekHerniS = s.Hodiny.HerniSekundy;
        s.Entity.Vezmi<CinnostKomponenta>(id).RozpoznanaCinnost = "";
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
        s2.Tik();
        T.Je(s2.Entity.Vezmi<ZamerKomponenta>(b2).Hotovo, "zrušený zdroj → Hotovo");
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
        var xs = new List<double>();
        for (int i = 0; i < 400; i++)
        {
            s.Tik();
            xs.Add(s.Entity.Vezmi<PolohaKomponenta>(e).X);
            if (s.Entity.Vezmi<ZamerKomponenta>(e).Hotovo) break;
        }
        double maxR = xs.Max(v => Math.Sqrt(v * v + s.Entity.Vezmi<PolohaKomponenta>(e).Z * s.Entity.Vezmi<PolohaKomponenta>(e).Z));
        T.Je(maxR <= 14.5, "bod v polomerM");
        T.Je(!xs.Any(v => v * v > 25), "ne ve vodě zátoky");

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
        s.Tik();
        T.Je(s.Entity.Vezmi<ZamerKomponenta>(utek).Hotovo, "zrušená hrozba → Hotovo");
    }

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
        T.Je(a.Count == b.Count && a.Count > 5, "determinismus a aktivita");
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

    static void ZavislostiCinnosti()
    {
        T.Sekce("závislosti činností");
        var refs = typeof(CinnostiSystem).Assembly.GetReferencedAssemblies();
        T.Je(!refs.Any(a => a.Name?.StartsWith("Willage.Gen", StringComparison.Ordinal) == true), "bez Willage.Gen*");
    }
}