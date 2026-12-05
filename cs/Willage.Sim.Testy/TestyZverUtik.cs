using Willage.Sim.Cinnosti;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Systemy;

namespace Willage.Sim.Testy;

public static partial class TestyZver
{
    static void UtikPredeatori()
    {
        T.Sekce("laň: útěk před vlkem v poloměru (zástupné vnímání)");
        var s = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: Katalog);
        s.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 1 }));
        s.Pridej(new CinnostiSystem(seed: 41));
        s.Pridej(new ProstorSystem());
        var lan = s.ZalozZver("jelen_evropsky", "lan", new ZadaniNpc("", 0, 0, new PotrebyKomponenta()));
        var vlk = TestyNpc.PridatJednoduche(s, "vlk_obecny", "dravec", 8, 0);
        s.Tik();
        ref var z = ref s.Entity.Vezmi<ZamerKomponenta>(lan);
        T.Je(z.Cinnost == "utikat" && z.Cil == vlk, $"záměr utíkat (bylo {z.Cinnost})");

        T.Sekce("laň: vlk mimo poloměr vnímání 40 m (45 m)");
        var s2 = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: Katalog);
        s2.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 1 }));
        s2.Pridej(new CinnostiSystem(seed: 41));
        s2.Pridej(new ProstorSystem());
        var lan2 = s2.ZalozZver("jelen_evropsky", "lan", new ZadaniNpc("", 0, 0, new PotrebyKomponenta { Hlad = 50 }));
        PridatZdroj(s2, "zdroj_jidla", 5, 0);
        TestyNpc.PridatJednoduche(s2, "vlk_obecny", "dravec", 45, 0);
        for (int i = 0; i < 5; i++) s2.Tik();
        var cin = s2.Entity.Vezmi<ZamerKomponenta>(lan2).Cinnost;
        T.Je(cin != "utikat", $"bez útěku daleko (bylo {cin})");
    }

    static void UtikASNavratem()
    {
        T.Sekce("laň: útěk od stojícího vlka až na bezpečnou vzdálenost 30 m (vnímání sahá do 40 m)");
        var s = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: Katalog);
        s.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 10 }));
        s.Pridej(new CinnostiSystem(seed: 5));
        s.Pridej(new ProstorSystem());
        var lan = s.ZalozZver("jelen_evropsky", "lan", new ZadaniNpc("", 0, 0, new PotrebyKomponenta()));
        var vlk = TestyNpc.PridatJednoduche(s, "vlk_obecny", "dravec", -8, 0);   // bez profilu = stojí
        s.PredehrejTerenKolemEntit(60);
        double Vzd() { var a = s.Entity.Vezmi<PolohaKomponenta>(lan); return KrokPoTerenu.Vzdalenost(a.X, a.Z, -8, 0); }
        double d0 = Vzd();
        for (int i = 0; i < 100; i++) s.Tik();
        double d1 = Vzd();
        T.Je(d1 > d0 + 20, $"vzdálenost roste ({d0:0.0} → {d1:0.0} m po 10 s)");
        for (int i = 0; i < 100; i++) s.Tik();
        // naměřeno: laň se zastaví těsně za bezpečnou vzdáleností 30 m (krok 0,7 m); dál než vnímání (30 m) vlk neexistuje
        T.Blizko(Vzd(), 30, 1.0, "laň se zastaví na bezpečné vzdálenosti");
        var pp = s.Entity.Vezmi<PolohaKomponenta>(lan);
        double x0 = pp.X, z0 = pp.Z;
        for (int i = 0; i < 100; i++) s.Tik();
        pp = s.Entity.Vezmi<PolohaKomponenta>(lan);
        // vlk je pořád ve vnímání (40 m) a laň je za bezpečnou hranicí: stojí a nevrací se (bez toho by kmitala na hranici vnímání)
        T.Je(Math.Abs(pp.X - x0) < 0.01 && Math.Abs(pp.Z - z0) < 0.01 && s.Entity.Vezmi<ZamerKomponenta>(lan).Cinnost == "utikat",
            $"laň stojí na hranici {Vzd():0.0} m a zůstává ve stavu utíkat");

        T.Sekce("laň: po zmizení vlka se vrátí k pastvě");
        var s2 = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: Katalog);
        s2.Pridej(new PotrebySystem(new RustPotreb()));
        s2.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 10 }));
        s2.Pridej(new CinnostiSystem(seed: 5));
        s2.Pridej(new ProstorSystem());
        PridatZdroj(s2, "zdroj_jidla", 5, 0);
        var lan2 = s2.ZalozZver("jelen_evropsky", "lan", new ZadaniNpc("", 0, 0, new PotrebyKomponenta { Hlad = 60 }));
        var vlk2 = TestyNpc.PridatJednoduche(s2, "vlk_obecny", "dravec", 12, 0);
        s2.PredehrejTerenKolemEntit(60);
        for (int i = 0; i < 20; i++) s2.Tik();
        T.Je(s2.Entity.Vezmi<ZamerKomponenta>(lan2).Cinnost == "utikat", "s vlkem 12 m u pastviny laň neje, prchá");
        s2.Entity.Zrus(vlk2);
        bool pase = false;
        for (int i = 0; i < 400 && !pase; i++)
        {
            s2.Tik();
            pase = s2.Entity.Vezmi<ZamerKomponenta>(lan2).Cinnost == "jist";
        }
        T.Je(pase, "po zmizení vlka laň začne pást");
        for (int i = 0; i < 600; i++) s2.Tik();
        float hlad = s2.Entity.Vezmi<PotrebyKomponenta>(lan2).Hlad;
        T.Je(hlad < 20, $"popásla se (hlad 60 → {hlad:0})");
    }
}
