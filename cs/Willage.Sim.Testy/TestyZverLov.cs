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

public static partial class TestyZver
{
    static void LovVlka()
    {
        T.Sekce("vlk: lov smrt (pravd 1)");
        var (s1, l1, k1, h1) = ScenaLovVlk(1, 0.6, 88);
        NastavLov(s1, l1, k1);
        float hPred = h1;
        s1.Tik();
        T.Je(!s1.Entity.Existuje(k1), "kořist zrušena");
        s1.Tik();
        T.Je(s1.Udalosti.ProTentoTik.OfType<UdalostLov>().Any(u => u.Vysledek == VysledekLovu.Smrt), "UdalostLov Smrt (doručeno tik +1)");
        s1.Tik();
        float hPo = s1.Entity.Vezmi<PotrebyKomponenta>(l1).Hlad;
        T.Je(hPo < hPred - 50, $"hlad −60 (bylo {hPred} → {hPo}, naměřeno)");
        var vMrizce = new List<EntitaId>();
        s1.Mrizka.Vyhledej(0.6, 0, 2, vMrizce);
        T.Je(!vMrizce.Contains(k1), "mřížka bez mrtvé kořisti");

        T.Sekce("vlk: lov únik (pravd 0)");
        var (s0, l0, k0, _) = ScenaLovVlk(0, 0.6, 77);
        NastavLov(s0, l0, k0);
        s0.Tik();
        T.Je(s0.Entity.Existuje(k0), "kořist žije");
        T.Je(s0.Entity.Vezmi<CinnostKomponenta>(l0).NelzeLovitDoS > s0.Hodiny.HerniSekundy, "pauza lovce");

        T.Sekce("vlk: sytý neloví zajíce");
        var s2 = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: Katalog);
        s2.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 1 }));
        s2.Pridej(new CinnostiSystem(seed: 9));
        s2.Pridej(new ProstorSystem());
        var syt = s2.ZalozZver("vlk_obecny", "dravec", new ZadaniNpc("", 0, 0, new PotrebyKomponenta { Hlad = 8 }));
        s2.ZalozZver("zajic_polni", "zver", new ZadaniNpc("", 3, 0, new PotrebyKomponenta()));
        for (int i = 0; i < 5; i++) s2.Tik();
        T.Je(s2.Entity.Vezmi<ZamerKomponenta>(syt).Cinnost != "lovit", "sytý vlk neloví");

        T.Sekce("vlk: kořist zrušena dřív");
        var (s3, l3, k3, _) = ScenaLovVlk(1, 0.6, 66);
        NastavLov(s3, l3, k3);
        s3.Entity.Zrus(k3);
        s3.Tik();
        T.Je(s3.Entity.Vezmi<ZamerKomponenta>(l3).Hotovo || s3.Entity.Vezmi<ZamerKomponenta>(l3).Cinnost != "lovit",
            "bez výjimky při zrušené kořisti");
    }

    static ProfilDruhu ProfilVlkLov(double pravd)
    {
        var p = pravd.ToString(System.Globalization.CultureInfo.InvariantCulture);
        return KatalogProfilu.ZeJson($$"""
            {
              "druh": "test_vlk_lov",
              "polovicniVzdalenostM": 15,
              "polomerHledaniM": 40,
              "rychlostChuzeMS": 1.4,
              "rychlostBehuMS": 9,
              "rychlostPlizeniMS": 0.6,
              "zajmy": [{"cinnost":"lovit","potreba":"hlad","cil":"zajic_polni","hodnota":2,"kratka":false}],
              "cinnosti": [{"cinnost":"prochazet","zaklad":0.3,"vaha":0,"kratka":false}],
              "provedeni": [
                {"cinnost":"lovit","potreba":"hlad","jednorazova":60,"dosahM":1.2,"polomerM":22,"pravdepodobnostUlovu":{{p}},
                 "pauzaPoNeuspechuS":36,"stresKoristiPoUniku":20,"davkaBodu":8},
                {"cinnost":"prochazet","polomerM":30},
                {"cinnost":"utikat","bezpecnaVzdalenostM":40}
              ]
            }
            """).Vezmi("test_vlk_lov");
    }

    static (SvetSimulace s, EntitaId vlk, EntitaId korist, float hlad0) ScenaLovVlk(double pravd, double vzdal, ulong seed)
    {
        var p = ProfilVlkLov(pravd);
        var kat = Katalog.Plus(p);
        var s = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: kat);
        s.Pridej(new PotrebySystem(new RustPotreb()));
        s.Pridej(new CinnostiSystem(seed: seed));
        s.Pridej(new ProstorSystem());
        var korist = s.ZalozZver("zajic_polni", "zver", new ZadaniNpc("", vzdal, 0, new PotrebyKomponenta()));
        var vlk = s.ZalozZver("test_vlk_lov", "dravec", new ZadaniNpc("", 0, 0, new PotrebyKomponenta { Hlad = 85 }));
        float h = s.Entity.Vezmi<PotrebyKomponenta>(vlk).Hlad;
        s.Tik();
        return (s, vlk, korist, h);
    }

    static void NastavLov(SvetSimulace s, EntitaId lovec, EntitaId korist)
    {
        ref var z = ref s.Entity.Vezmi<ZamerKomponenta>(lovec);
        z.Cinnost = "lovit";
        z.Cil = korist;
        z.Hotovo = false;
        z.Naleha = false;
        z.ZacatekHerniS = s.Hodiny.HerniSekundy;
        s.Entity.Vezmi<CinnostKomponenta>(lovec).RozpoznanaCinnost = "";
    }
}