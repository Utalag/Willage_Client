using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Profily;
using Willage.Sim.Rozhodovani;

namespace Willage.Sim.Testy;

public static partial class TestyNpc
{
    static void RozvrhFunkce()
    {
        T.Sekce("rozvrh: HodinaDne");
        T.Blizko(Rozvrh.HodinaDne(0), 0, 1e-9, "0");
        T.Blizko(Rozvrh.HodinaDne(3600), 1, 1e-9, "3600→1");
        T.Blizko(Rozvrh.HodinaDne(86_400), 0, 1e-9, "86400→0");
        T.Blizko(Rozvrh.HodinaDne(90_000), 1, 1e-9, "90000→1");

        T.Sekce("rozvrh: JeVUseku");
        var noc = new PravidloRozvrhu("spat", 22, 6, 0.6, DruhPotreby.Unava, 20);
        T.Je(Rozvrh.JeVUseku(noc, 23) && Rozvrh.JeVUseku(noc, 3) && !Rozvrh.JeVUseku(noc, 12), "přes půlnoc");
        var den = new PravidloRozvrhu("zastupna_prace", 8, 17, 0.5, null, 0);
        T.Je(Rozvrh.JeVUseku(den, 8) && !Rozvrh.JeVUseku(den, 17) && Rozvrh.JeVUseku(den, 16.5), "od včetně, do vyjma");

        T.Sekce("rozvrh: Bonus a AktivniCinnost");
        var profil = Clovek;
        var pot = new PotrebyKomponenta { Unava = 50, Hlad = 40 };
        T.Blizko(Rozvrh.Bonus(profil, "zastupna_prace", 10, pot), 0.38, 1e-9, "bonus práce v 10:00");
        T.Blizko(Rozvrh.Bonus(profil, "zastupna_prace", 3, pot), 0, 1e-9, "mimo úsek");
        T.Blizko(Rozvrh.Bonus(profil, "spat", 3, pot), 0.6, 1e-9, "spánek v noci");
        T.Blizko(Rozvrh.Bonus(profil, "spat", 3, new PotrebyKomponenta { Unava = 5 }), 0, 1e-9, "pod minPotreba");
        T.Je(Rozvrh.AktivniCinnost(profil, 10, pot) == "zastupna_prace", "aktivní činnost ve dne");
        T.Je(Rozvrh.AktivniCinnost(profil, 12.25, pot) == "jist", "oběd");
    }

    static void KandidatiRozvrh()
    {
        T.Sekce("rozvrh: kandidáti");
        var profil = Clovek;
        var pot = new PotrebyKomponenta { Unava = 50 };
        var okoli = new List<Soused>();
        var k1 = new List<KandidatZameru>();
        SestaveniKandidatu.Sestav(profil, pot, okoli, k1, 10);
        var k2 = new List<KandidatZameru>();
        SestaveniKandidatu.Sestav(profil, pot, okoli, k2, 3);
        double praceDen = k1.First(k => k.Cinnost == "zastupna_prace").Skore;
        double praceNoc = k2.First(k => k.Cinnost == "zastupna_prace").Skore;
        double spatNoc = k2.First(k => k.Cinnost == "spat").Skore;
        T.Je(praceDen > praceNoc + 0.25, "bonus jen v úseku");
        T.Je(spatNoc > praceNoc, "noc přidá spánek");

        var bezPrace = new List<KandidatZameru>();
        var mini = KatalogProfilu.ZeJson("""
            {"druh":"m","polovicniVzdalenostM":1,"cinnosti":[{"cinnost":"spat","potreba":"unava","zaklad":0,"vaha":1,"kratka":false}],
             "rozvrh":[{"cinnost":"zastupna_prace","odHodina":8,"doHodina":17,"bonus":2}],
             "provedeni":[{"cinnost":"spat","potreba":"unava","obnovaZaHodinu":1,"davkaBodu":1,"hotovoKdyzPod":1},{"cinnost":"utikat","bezpecnaVzdalenostM":5}]}
            """).Vezmi("m");
        SestaveniKandidatu.Sestav(mini, pot, okoli, bezPrace, 10);
        T.Je(!bezPrace.Any(k => k.Cinnost == "zastupna_prace"), "úsek nevytvoří kandidáta");

        var zop = new List<KandidatZameru>();
        SestaveniKandidatu.Sestav(profil, pot, okoli, zop, 10);
        var zop2 = new List<KandidatZameru>();
        SestaveniKandidatu.Sestav(profil, pot, okoli, zop2, 10);
        T.Je(zop.Count == zop2.Count && zop.Zip(zop2).All(p => Math.Abs(p.First.Skore - p.Second.Skore) < 1e-12), "determinismus skóre");
    }
}