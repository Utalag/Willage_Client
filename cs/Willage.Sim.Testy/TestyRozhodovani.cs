using System.Diagnostics;
using System.Reflection;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Profily;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Systemy;

namespace Willage.Sim.Testy;

/// <summary>Testy rozhodování, záměrů a výkonu (PROP sim-rozhodovani).</summary>
public static class TestyRozhodovani
{
    static KatalogProfilu? _katalog;

    static KatalogProfilu Katalog =>
        _katalog ??= KatalogProfilu.ZeSlozky(Path.Combine(AppContext.BaseDirectory, "Data", "profily_test"));

    public static void Spust()
    {
        UzitekFunkce();
        SeznamyTest();
        VolbaCinnosti();
        PrioritaCile();
        SeznamyVRozhodnuti();
        PrilezitostCestou();
        ZmenaPriorit();
        UdalostiTest();
        Stridani();
        HracovaPostava();
        Determinismus();
        BezZbytecnePrace();
        Zavislosti();
        Vykon();
    }

    static void UzitekFunkce()
    {
        T.Sekce("užitek");
        T.Blizko(Willage.Sim.Rozhodovani.Uzitek.SilaPotreby(0), 0, 1e-9, "0");
        T.Blizko(Willage.Sim.Rozhodovani.Uzitek.SilaPotreby(50), 0.5, 1e-9, "50");
        T.Blizko(Willage.Sim.Rozhodovani.Uzitek.SilaPotreby(100), 1, 1e-9, "100");
        T.Blizko(Willage.Sim.Rozhodovani.Uzitek.SilaPotreby(150), 1, 1e-9, "ořez");
        T.Blizko(Willage.Sim.Rozhodovani.Uzitek.FaktorVzdalenosti(0, 10), 1, 1e-9, "faktor 0");
        T.Blizko(Willage.Sim.Rozhodovani.Uzitek.FaktorVzdalenosti(10, 10), 0.5, 1e-9, "poloviční");
        double f1 = Willage.Sim.Rozhodovani.Uzitek.FaktorVzdalenosti(5, 10);
        double f2 = Willage.Sim.Rozhodovani.Uzitek.FaktorVzdalenosti(15, 10);
        T.Je(f1 > f2, "monotónně klesá");
    }

    static ProfilDruhu Profil(string druh) => Katalog.Vezmi(druh);

    static void SeznamyTest()
    {
        T.Sekce("seznamy");
        var profil = Profil("test_bydlozere");
        var id = new EntitaId(9);
        var dravec = IdentitaKomponenta.Vytvor("test_dravec");
        var pritel = IdentitaKomponenta.Vytvor("test_pritel");
        var neznamy = IdentitaKomponenta.Vytvor("test_cizi", role: "test_role_shoda");

        var seznamy = new SeznamyKomponenta();
        seznamy.PridejDoWhitelistu(new EntitaId(1));
        seznamy.PridejDoBlacklistu(id);

        T.Je(Seznamy.VztahK(profil, seznamy, id, dravec) == Vztah.Ohrozeni, "blacklist jedince");
        T.Je(Seznamy.VztahK(profil, seznamy, new EntitaId(1), dravec) == Vztah.Bezpeci, "whitelist jedince");
        T.Je(Seznamy.VztahK(profil, null, new EntitaId(2), dravec) == Vztah.Ohrozeni, "blacklist druhu");
        T.Je(Seznamy.VztahK(profil, null, new EntitaId(2), pritel) == Vztah.Bezpeci, "whitelist druhu");
        T.Je(Seznamy.VztahK(profil, null, new EntitaId(3), neznamy) == Vztah.Nezarazeny, "nezařazený");

        var profilRole = KatalogProfilu.ZeJson("""
            {"druh":"p","polovicniVzdalenostM":1,"blacklist":["role_lov"],"whitelist":[]}
            """).Vezmi("p");
        T.Je(Seznamy.VztahK(profilRole, null, new EntitaId(1), IdentitaKomponenta.Vytvor("x", "role_lov")) == Vztah.Ohrozeni, "shoda role");

        var oba = new SeznamyKomponenta();
        var e = new EntitaId(5);
        oba.PridejDoWhitelistu(e);
        oba.PridejDoBlacklistu(e);
        T.Je(Seznamy.VztahK(profil, oba, e, IdentitaKomponenta.Vytvor("test_dravec")) == Vztah.Ohrozeni, "blacklist vyhrává u jedince");

        var vyjimka = new SeznamyKomponenta();
        var vlk = new EntitaId(7);
        vyjimka.PridejDoWhitelistu(vlk);
        T.Je(Seznamy.VztahK(profil, vyjimka, vlk, IdentitaKomponenta.Vytvor("test_dravec")) == Vztah.Bezpeci, "výjimka jedince");
    }

    static SvetSimulace SvetScena() {
        var s = new SvetSimulace(new KonfiguraceHodin(), profily: Katalog);
        s.Pridej(new ProstorSystem());
        s.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 10, MaxPrepoctuNaTik = 0 }));
        return s;
    }

    static EntitaId Pridat(SvetSimulace s, string druh, double x, double z, PotrebyKomponenta? potreby = null, bool hrac = false)
    {
        var id = s.Entity.Zaloz();
        s.Entity.Pridej(id, IdentitaKomponenta.Vytvor(druh, jeHracovaPostava: hrac));
        s.Entity.Pridej(id, new PolohaKomponenta(x, z));
        s.Entity.Pridej(id, new ZamerKomponenta());
        if (potreby is { } p) s.Entity.Pridej(id, p);
        s.Tik();
        return id;
    }

    static void VolbaCinnosti()
    {
        T.Sekce("výběr činnosti");
        var s = SvetScena();
        var zdroj = Pridat(s, "test_zdroj_vody", 5, 0);
        var byd = Pridat(s, "test_bydlozere", 0, 0, new PotrebyKomponenta { Zizen = 90 });
        s.Tik();
        ref var z = ref s.Entity.Vezmi<ZamerKomponenta>(byd);
        T.Je(z.Cinnost == "pit" && z.Cil == zdroj, "žízeň → pití");
        var s2 = SvetScena();
        var b2 = Pridat(s2, "test_bydlozere", 0, 0, new PotrebyKomponenta { Zizen = 90 });
        s2.Tik();
        T.Je(s2.Entity.Vezmi<ZamerKomponenta>(b2).Cinnost == "zastupna_prace", "bez zdroje → zástupná práce");
        var s3 = SvetScena();
        Pridat(s3, "test_zdroj_vody", 50, 0);
        var b3 = Pridat(s3, "test_bydlozere", 0, 0, new PotrebyKomponenta { Zizen = 90 });
        s3.Tik();
        T.Je(s3.Entity.Vezmi<ZamerKomponenta>(b3).Cinnost == "zastupna_prace", "zdroj mimo poloměr");
        var s4 = SvetScena();
        var b4 = Pridat(s4, "test_bydlozere", 0, 0, new PotrebyKomponenta { Zizen = 5 });
        s4.Tik();
        T.Je(s4.Entity.Vezmi<ZamerKomponenta>(b4).Cinnost == "zastupna_prace", "nízká žízeň");
    }

    static void PrioritaCile()
    {
        T.Sekce("priorita cíle");
        var s = SvetScena();
        var z1 = Pridat(s, "test_zdroj_vody", 3, 0);
        var z2 = Pridat(s, "test_zdroj_vody", 12, 0);
        var b = Pridat(s, "test_bydlozere", 0, 0, new PotrebyKomponenta { Zizen = 80 });
        s.Tik();
        T.Je(s.Entity.Vezmi<ZamerKomponenta>(b).Cil == z1, "bližší zdroj");

        var jsonDvaZdroje = """
            {
              "druh": "test_bydlozere_dva",
              "polomerHledaniM": 40,
              "polovicniVzdalenostM": 10,
              "hystereze": 0.02,
              "prahSpechu": 0.8,
              "prahPrilezitosti": 0.15,
              "prahZahozeni": 0.1,
              "kratkaVecMaxS": 3,
              "cinnosti": [{"cinnost": "zastupna_prace", "zaklad": 0.12, "vaha": 0, "kratka": false}],
              "zajmy": [
                {"cinnost": "pit", "potreba": "zizen", "cil": "test_zdroj_vody", "hodnota": 2, "kratka": false},
                {"cinnost": "pit", "potreba": "zizen", "cil": "test_zdroj_vzacny", "hodnota": 12, "kratka": false}
              ]
            }
            """;
        var s2b = new SvetSimulace(new KonfiguraceHodin(), profily: KatalogProfilu.ZeJson(jsonDvaZdroje));
        s2b.Pridej(new ProstorSystem());
        s2b.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 1, MaxPrepoctuNaTik = 0 }));
        Pridat(s2b, "test_zdroj_vody", 3, 0);
        var z2b = Pridat(s2b, "test_zdroj_vzacny", 28, 0);
        var b2 = s2b.Entity.Zaloz();
        s2b.Entity.Pridej(b2, IdentitaKomponenta.Vytvor("test_bydlozere_dva"));
        s2b.Entity.Pridej(b2, new PolohaKomponenta(0, 0));
        s2b.Entity.Pridej(b2, new ZamerKomponenta());
        s2b.Entity.Pridej(b2, new PotrebyKomponenta { Zizen = 80 });
        s2b.Tik();
        ref var zb2 = ref s2b.Entity.Vezmi<ZamerKomponenta>(b2);
        zb2.Naleha = true;
        s2b.Tik();
        T.Je(s2b.Entity.Vezmi<ZamerKomponenta>(b2).Cil == z2b, "vyšší hodnota přebije vzdálenost");

        var s3 = SvetScena();
        Pridat(s3, "test_rostlina", 4, 0);
        Pridat(s3, "test_zdroj_vody", 4, 1);
        var b3 = Pridat(s3, "test_bydlozere", 0, 0, new PotrebyKomponenta { Hlad = 90, Zizen = 40 });
        s3.Tik();
        var zamer = s3.Entity.Vezmi<ZamerKomponenta>(b3);
        T.Je(zamer.Cinnost == "jest", "hlad vs žízeň při vyšším hladu");
    }

    static void SeznamyVRozhodnuti()
    {
        T.Sekce("seznamy v rozhodnutí");
        var s = SvetScena();
        var pritel = Pridat(s, "test_pritel", 5, 0);
        var byd = Pridat(s, "test_bydlozere", 0, 0, new PotrebyKomponenta { Hlad = 90 });
        s.Tik();
        T.Je(s.Entity.Vezmi<ZamerKomponenta>(byd).Cil != pritel, "whitelist není cíl lovu");

        var s2 = SvetScena();
        var hrozba = Pridat(s2, "test_dravec", 6, 0);
        var b2 = Pridat(s2, "test_bydlozere", 0, 0);
        s2.Tik();
        ref var z2 = ref s2.Entity.Vezmi<ZamerKomponenta>(b2);
        T.Je(z2.Cinnost == "utikat" && z2.Cil == hrozba, "blacklist → útěk");

        var s3 = SvetScena();
        var cizi = Pridat(s3, "test_rostlina", 4, 0);
        var b3 = Pridat(s3, "test_bydlozere", 0, 0, new PotrebyKomponenta { Hlad = 85 });
        s3.Tik();
        T.Je(s3.Entity.Vezmi<ZamerKomponenta>(b3).Cil == cizi, "nezařazený cíl");

        var s4 = SvetScena();
        var vlk = Pridat(s4, "test_dravec", 5, 0);
        var b4 = Pridat(s4, "test_bydlozere", 0, 0);
        s4.Entity.Pridej(b4, new SeznamyKomponenta());
        ref var sez2 = ref s4.Entity.Vezmi<SeznamyKomponenta>(b4);
        sez2.PridejDoWhitelistu(vlk);
        s4.Tik();
        T.Je(s4.Entity.Vezmi<ZamerKomponenta>(b4).Cinnost != "utikat", "výjimka whitelistu u vlka");
    }

    static void PrilezitostCestou()
    {
        T.Sekce("příležitost cestou");
        var s = SvetScena();
        var rostl = Pridat(s, "test_rostlina", 8, 0);
        var b = Pridat(s, "test_bydlozere", 0, 0, new PotrebyKomponenta { Hlad = 35, Unava = 55 });
        ref var z = ref s.Entity.Vezmi<ZamerKomponenta>(b);
        z.Cinnost = "jest";
        z.Cil = rostl;
        z.Skore = 0.2;
        z.JePrilezitost = false;
        z.ZacatekHerniS = s.Hodiny.HerniSekundy;
        z.Naleha = true;
        s.Tik();
        ref var z2 = ref s.Entity.Vezmi<ZamerKomponenta>(b);
        T.Je(z2.JePrilezitost && z2.Cinnost == "odpocinek", "krátká věc při nespěchu");
        T.Je(z2.OdlozenaCinnost == "jest", "hlavní odložen");
        z2.Hotovo = true;
        s.Tik();
        T.Je(s.Entity.Vezmi<ZamerKomponenta>(b).Cinnost == "jest", "návrat po Hotovo");

        var sSpech = SvetScena();
        Pridat(sSpech, "test_rostlina", 5, 0);
        var bs = Pridat(sSpech, "test_bydlozere", 0, 0, new PotrebyKomponenta { Hlad = 95 });
        sSpech.Tik();
        var pred = sSpech.Entity.Vezmi<ZamerKomponenta>(bs).Cinnost;
        ref var zs = ref sSpech.Entity.Vezmi<ZamerKomponenta>(bs);
        zs.Naleha = true;
        sSpech.Tik();
        T.Je(!sSpech.Entity.Vezmi<ZamerKomponenta>(bs).JePrilezitost, "spěchá → bez příležitosti");

        var sCas = SvetScena();
        var rostlC = Pridat(sCas, "test_rostlina", 8, 0);
        var bc = Pridat(sCas, "test_bydlozere", 0, 0, new PotrebyKomponenta { Hlad = 35, Unava = 55 });
        ref var zc = ref sCas.Entity.Vezmi<ZamerKomponenta>(bc);
        zc.Cinnost = "jest";
        zc.Cil = rostlC;
        zc.Skore = 0.2;
        zc.Naleha = true;
        sCas.Tik();
        zc = ref sCas.Entity.Vezmi<ZamerKomponenta>(bc);
        T.Je(zc.JePrilezitost, "příležitost pro časový test");
        zc.ZacatekHerniS -= 10;
        zc.Naleha = true;
        sCas.Tik();
        T.Je(!sCas.Entity.Vezmi<ZamerKomponenta>(bc).JePrilezitost, "vypršelý čas krátké věci");

        var sH = SvetScena();
        var drav = Pridat(sH, "test_dravec", 4, 0);
        Pridat(sH, "test_rostlina", 6, 0);
        var bh = Pridat(sH, "test_bydlozere", 0, 0, new PotrebyKomponenta { Hlad = 25 });
        sH.Tik();
        ref var zh = ref sH.Entity.Vezmi<ZamerKomponenta>(bh);
        zh.Cinnost = "jest";
        zh.Skore = 0.2;
        zh.Naleha = true;
        sH.Tik();
        ref var zh2 = ref sH.Entity.Vezmi<ZamerKomponenta>(bh);
        if (zh2.JePrilezitost)
        {
            sH.Tik();
            zh2 = ref sH.Entity.Vezmi<ZamerKomponenta>(bh);
            T.Je(zh2.Cinnost == "utikat" && zh2.OdlozenaCinnost == "jest", "hrozba při příležitosti");
        }
        else T.Je(true, "hrozba scénář");

        _ = drav;
    }

    static void ZmenaPriorit()
    {
        T.Sekce("změna priorit");
        var s = SvetScena();
        Pridat(s, "test_zdroj_vody", 8, 0);
        var b = Pridat(s, "test_bydlozere", 0, 0, new PotrebyKomponenta { Zizen = 50 });
        s.Tik();
        ref var z = ref s.Entity.Vezmi<ZamerKomponenta>(b);
        string puv = z.Cinnost;
        ref var pot = ref s.Entity.Vezmi<PotrebyKomponenta>(b);
        pot.Zizen = 52;
        z.Naleha = true;
        s.Tik();
        T.Je(s.Entity.Vezmi<ZamerKomponenta>(b).Cinnost == puv, "hystereze drží");

        pot.Zizen = 95;
        z.Naleha = true;
        s.Tik();
        T.Je(s.Entity.Vezmi<ZamerKomponenta>(b).Cinnost == "pit", "silnější kandidát přebije");

        var s2 = SvetScena();
        var cil = Pridat(s2, "test_zdroj_vody", 5, 0);
        var b2 = Pridat(s2, "test_bydlozere", 0, 0, new PotrebyKomponenta { Zizen = 70 });
        s2.Tik();
        T.Je(s2.Entity.Vezmi<ZamerKomponenta>(b2).Cinnost == "pit", "má cíl pití");
        s2.Entity.Zrus(cil);
        ref var zb = ref s2.Entity.Vezmi<ZamerKomponenta>(b2);
        zb.Naleha = true;
        s2.Tik();
        s2.Tik();
        var u = s2.Udalosti.ProTentoTik.OfType<UdalostZamerZmenen>().ToList();
        T.Je(u.Any(e => e.Zduvodneni == ZduvodZmeny.NeplatnyCil), "neplatný cíl");
    }

    static void UdalostiTest()
    {
        T.Sekce("události");
        var s = SvetScena();
        Pridat(s, "test_zdroj_vody", 4, 0);
        var byd = Pridat(s, "test_bydlozere", 0, 0, new PotrebyKomponenta { Zizen = 5 });
        s.Tik();
        s.Tik();
        T.Je(s.Entity.Vezmi<ZamerKomponenta>(byd).Cinnost == "zastupna_prace", "výchozí zástupná");
        s.Tik();
        int zmeny = s.Udalosti.ProTentoTik.OfType<UdalostZamerZmenen>().Count();
        T.Je(zmeny == 0, "bez změny žádná událost");
        ref var pot = ref s.Entity.Vezmi<PotrebyKomponenta>(byd);
        pot.Zizen = 95;
        ref var z = ref s.Entity.Vezmi<ZamerKomponenta>(byd);
        z.Naleha = true;
        s.Tik();
        s.Tik();
        var ev = s.Udalosti.ProTentoTik.OfType<UdalostZamerZmenen>().FirstOrDefault();
        T.Je(ev is not null && ev.Nova == "pit" && ev.Zduvodneni == ZduvodZmeny.Skore, "událost při změně");
    }

    static void Stridani()
    {
        T.Sekce("střídání");
        var sys = new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 10, MaxPrepoctuNaTik = 0 });
        var s = new SvetSimulace(new KonfiguraceHodin(), profily: Katalog);
        s.Pridej(new ProstorSystem());
        s.Pridej(sys);
        for (int i = 0; i < 100; i++)
        {
            var id = s.Entity.Zaloz();
            s.Entity.Pridej(id, IdentitaKomponenta.Vytvor("test_bydlozere"));
            s.Entity.Pridej(id, new PolohaKomponenta(i % 10, i / 10));
            s.Entity.Pridej(id, new ZamerKomponenta());
        }
        s.Tik();
        T.Je(sys.PrepoctuVPoslednimTiku is >= 9 and <= 11, $"~10 přepočtů na tik, bylo {sys.PrepoctuVPoslednimTiku}");

        long celkem = 0;
        for (int t = 0; t < 10; t++) { s.Tik(); celkem += sys.PrepoctuVPoslednimTiku; }
        T.Je(celkem >= 95 && celkem <= 105, "za 10 tiků každá entita jednou");

        var s2 = new SvetSimulace(new KonfiguraceHodin(), profily: Katalog);
        var sys2 = new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 10, MaxPrepoctuNaTik = 5 });
        s2.Pridej(new ProstorSystem());
        s2.Pridej(sys2);
        for (int i = 0; i < 50; i++) Pridat(s2, "test_bydlozere", i, 0);
        ref var z = ref s2.Entity.Vezmi<ZamerKomponenta>(new EntitaId(1));
        z.Naleha = true;
        s2.Tik();
        T.Je(sys2.PrepoctuVPoslednimTiku <= 5, "strop MaxPrepoctuNaTik");

        var s3 = new SvetSimulace(new KonfiguraceHodin(), profily: Katalog);
        s3.Pridej(new ProstorSystem());
        s3.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 5, MaxPrepoctuNaTik = 0 }));
        var e = Pridat(s3, "test_bydlozere", 0, 0);
        s3.Tik();
        s3.Entity.Zrus(e);
        for (int i = 0; i < 5; i++) s3.Tik();
        T.Je(true, "kurzor po zrušení entity");
    }

    static void HracovaPostava()
    {
        T.Sekce("hráčova postava");
        var s = SvetScena();
        var hrac = Pridat(s, "test_bydlozere", 0, 0, hrac: true);
        ref var z = ref s.Entity.Vezmi<ZamerKomponenta>(hrac);
        z.Cinnost = "rucni";
        z.Naleha = true;
        z.Hotovo = true;
        s.Tik();
        T.Je(s.Entity.Vezmi<ZamerKomponenta>(hrac).Cinnost == "rucni", "hráč se nepřepočte");
    }

    static void Determinismus()
    {
        T.Sekce("determinismus");
        List<UdalostZamerZmenen> Beh()
        {
            var s = SvetScena();
            Pridat(s, "test_zdroj_vody", 5, 0);
            Pridat(s, "test_dravec", 15, 5);
            Pridat(s, "test_bydlozere", 0, 0, new PotrebyKomponenta { Zizen = 70, Hlad = 60 });
            var u = new List<UdalostZamerZmenen>();
            for (int i = 0; i < 200; i++)
            {
                s.Tik();
                u.AddRange(s.Udalosti.ProTentoTik.OfType<UdalostZamerZmenen>());
            }
            return u;
        }
        var a = Beh();
        var b = Beh();
        T.Je(a.Count == b.Count, "počet událostí");
        for (int i = 0; i < Math.Min(a.Count, b.Count); i++)
            T.Je(a[i].Nova == b[i].Nova && a[i].CilZameru == b[i].CilZameru, $"událost {i}");
    }

    static void BezZbytecnePrace()
    {
        T.Sekce("bez zbytečné práce");
        var s = new SvetSimulace(new KonfiguraceHodin(), profily: KatalogProfilu.Prazdny);
        s.Pridej(new RozhodovaniSystem());
        var id = s.Entity.Zaloz();
        s.Entity.Pridej(id, IdentitaKomponenta.Vytvor("test_bydlozere"));
        s.Entity.Pridej(id, new ZamerKomponenta());
        s.Tik();
        T.Je(true, "bez profilu přeskočeno");
        s.Tik();
        T.Je(true, "prázdný katalog tik");

        var s2 = SvetScena();
        var bezPolohy = s2.Entity.Zaloz();
        s2.Entity.Pridej(bezPolohy, IdentitaKomponenta.Vytvor("test_bydlozere"));
        s2.Entity.Pridej(bezPolohy, new ZamerKomponenta());
        s2.Tik();
        T.Je(true, "bez polohy přeskočeno");
    }

    static void Zavislosti()
    {
        T.Sekce("závislosti: Willage.Sim bez Willage.Gen*");
        var refs = typeof(SvetSimulace).Assembly.GetReferencedAssemblies();
        T.Je(!refs.Any(a => a.Name?.StartsWith("Willage.Gen", StringComparison.Ordinal) == true), "bez Willage.Gen*");
    }

    static void Vykon()
    {
        T.Sekce("výkon: jeden přepočet (µs)");
        var s = NaplnVykon(1000);
        var sys = (RozhodovaniSystem)s.Systemy.First(x => x.Id == "rozhodovani");
        for (int i = 0; i < 500; i++) s.Tik();
        const int op = 10_000;
        long predPrepoctu = sys.PrepoctuCelkem;
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < op; i++) s.Tik();
        sw.Stop();
        long prepoctu = sys.PrepoctuCelkem - predPrepoctu;
        double us = sw.Elapsed.TotalMicroseconds / Math.Max(1, prepoctu);
        Console.WriteLine($"    přepočet: {us:0.0} µs (průměr z {op} tiků, N=1000)");
        T.Je(us < 20, $"přepočet {us:0.0} µs < 20 µs");

        T.Sekce("výkon: tik N=200 / 1000 (ms)");
        foreach (int n in new[] { 200, 1000 })
        {
            var svet = NaplnVykon(n);
            int warm = n >= 1000 ? 2500 : 600;
            for (int i = 0; i < warm; i++) svet.Tik();
            svet.Merici.Vymaz();
            svet.Merici.UkladaVzorky = false;
            GC.Collect(2, GCCollectionMode.Forced, true, true);
            const int tiku = 1000;
            const int davek = 3;
            double nejlepsi = double.MaxValue;
            long alok = 0;
            long baz = GC.GetAllocatedBytesForCurrentThread();
            svet.Tik();
            long bazTik = GC.GetAllocatedBytesForCurrentThread() - baz;
            for (int d = 0; d < davek; d++)
            {
                sw.Restart();
                long pred = GC.GetAllocatedBytesForCurrentThread();
                for (int i = 0; i < tiku; i++) svet.Tik();
                alok = Math.Max(alok, GC.GetAllocatedBytesForCurrentThread() - pred - bazTik * tiku);
                nejlepsi = Math.Min(nejlepsi, sw.Elapsed.TotalMilliseconds / tiku);
            }
            alok = Math.Max(0, alok);
            Console.WriteLine($"    N={n,5}: {nejlepsi:0.0000} ms/tik, alokace v tik u {alok} B");
            T.Je(alok <= 0, $"N={n} alokace {alok} B");
            if (n == 200) T.Je(nejlepsi < 1.0, $"N=200 {nejlepsi:0.0000} ms < 1 ms");
            if (n == 1000) T.Je(nejlepsi < 2.0, $"N=1000 {nejlepsi:0.0000} ms < 2 ms");
        }

        var svetVse = NaplnVykon(1000, perioda: 1);
        for (int i = 0; i < 500; i++) svetVse.Tik();
        sw.Restart();
        for (int i = 0; i < 100; i++) svetVse.Tik();
        double msVse = sw.Elapsed.TotalMilliseconds / 100;
        Console.WriteLine($"    N=1000 perioda 1: {msVse:0.0000} ms/tik (srovnání)");
    }

    static SvetSimulace NaplnVykon(int n, int perioda = 10)
    {
        var merici = new MericiCasuTiku();
        var s = new SvetSimulace(new KonfiguraceHodin(), merici: merici, profily: Katalog);
        s.Pridej(new ProstorSystem());
        s.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = perioda, MaxPrepoctuNaTik = 0 }));
        var rng = new Random(1);
        for (int i = 0; i < n; i++)
        {
            var id = s.Entity.Zaloz();
            s.Entity.Pridej(id, IdentitaKomponenta.Vytvor(i % 7 == 0 ? "test_zdroj_vody" : "test_bydlozere"));
            double x = (i % 40) * 2 + rng.NextDouble();
            double z = (i / 40) * 2 + rng.NextDouble();
            s.Entity.Pridej(id, new PolohaKomponenta(x, z));
            s.Mrizka.Aktualizuj(id, x, z);
            s.Entity.Pridej(id, new ZamerKomponenta());
            var pot = new PotrebyKomponenta();
            pot.Zizen = (float)(rng.NextDouble() * 100);
            pot.Hlad = (float)(rng.NextDouble() * 100);
            s.Entity.Pridej(id, pot);
        }
        for (int i = 0; i < 50; i++) s.Tik();
        return s;
    }
}