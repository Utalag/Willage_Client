using Willage.Sim.Cinnosti;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Profily;
using Willage.Sim.Rozhodovani;

namespace Willage.Sim.Testy;

public static partial class TestyNpc
{
    static void ProfilRozvrhNacteni()
    {
        T.Sekce("NPC profil: rozvrh načtení");
        var p = Clovek;
        T.Je(p.Rozvrh.Count == 5 && p.Rozvrh[0].Cinnost == "jist" && p.Rozvrh[^1].Cinnost == "zastupna_prace", "pole rozvrh");

        var jeden = KatalogProfilu.ZeJson("""
            {"druh":"r","polovicniVzdalenostM":1,"rozvrh":[{"cinnost":"spat","odHodina":22,"doHodina":6,"bonus":0.3,"potreba":"unava","minPotreba":15}]}
            """).Vezmi("r");
        T.Je(jeden.Rozvrh[0].Potreba == DruhPotreby.Unava && jeden.Rozvrh[0].Bonus == 0.3, "úsek s potrebou");

        var konec = KatalogProfilu.ZeJson("""
            {"druh":"k","polovicniVzdalenostM":1,"rozvrh":[{"cinnost":"a","odHodina":20,"doHodina":24,"bonus":1}]}
            """).Vezmi("k").Rozvrh[0];
        T.Je(konec.DoHodina == 24 && Rozvrh.JeVUseku(konec, 20) && Rozvrh.JeVUseku(konec, 23.99) && !Rozvrh.JeVUseku(konec, 0.5) && !Rozvrh.JeVUseku(konec, 19.9), "doHodina 24 = konec dne");

        void Chyba(string json, string frag)
        {
            try
            {
                KatalogProfilu.ZeJson(json);
                T.Je(false, $"očekávána InvalidDataException: {frag}");
            }
            catch (InvalidDataException ex) { T.Je(ex.Message.Contains(frag, StringComparison.Ordinal), ex.Message); }
        }

        Chyba("""{"druh":"x","polovicniVzdalenostM":1,"rozvrh":[{"cinnost":"a","odHodina":1,"doHodina":2,"bonus":1,"navic":1}]}""", "navic");
        Chyba("""{"druh":"x","polovicniVzdalenostM":1,"rozvrh":[{"cinnost":"a","odHodina":"osm","doHodina":9,"bonus":1}]}""", "odHodina");
        Chyba("""{"druh":"x","polovicniVzdalenostM":1,"rozvrh":[{"cinnost":"a","odHodina":25,"doHodina":9,"bonus":1}]}""", "odHodina");
        Chyba("""{"druh":"x","polovicniVzdalenostM":1,"rozvrh":[{"cinnost":"a","odHodina":1,"doHodina":24.5,"bonus":1}]}""", "doHodina");
        Chyba("""{"druh":"x","polovicniVzdalenostM":1,"rozvrh":[{"cinnost":"a","odHodina":24,"doHodina":2,"bonus":1}]}""", "odHodina");
        Chyba("""{"druh":"x","polovicniVzdalenostM":1,"rozvrh":[{"cinnost":"a","odHodina":5,"doHodina":5,"bonus":1}]}""", "odHodina");
        Chyba("""{"druh":"x","polovicniVzdalenostM":1,"rozvrh":[{"cinnost":"a","odHodina":1,"doHodina":2,"bonus":-0.1}]}""", "bonus");
        Chyba("""{"druh":"x","polovicniVzdalenostM":1,"rozvrh":[{"cinnost":"a","odHodina":1,"doHodina":2,"bonus":1,"minPotreba":101}]}""", "minPotreba");
        Chyba("""{"druh":"x","polovicniVzdalenostM":1,"rozvrh":[{"cinnost":"a","odHodina":1,"doHodina":2,"bonus":1,"minPotreba":10}]}""", "minPotreba");
    }

    static void KatalogNpcOver()
    {
        T.Sekce("NPC profil: KatalogCinnosti.Over");
        KatalogCinnosti.Vychozi().Over(Katalog);
        T.Je(Katalog.Najdi("clovek") is not null, "clovek projde Over");

        var spatne = KatalogProfilu.ZeJson("""
            {"druh":"bad","polovicniVzdalenostM":1,"cinnosti":[{"cinnost":"zastupna_prace","zaklad":0.1,"vaha":0,"kratka":false}],
             "rozvrh":[{"cinnost":"neexistuje","odHodina":1,"doHodina":2,"bonus":1}],
             "provedeni":[{"cinnost":"zastupna_prace","trvaniS":1},{"cinnost":"utikat","bezpecnaVzdalenostM":5}]}
            """);
        try
        {
            KatalogCinnosti.Vychozi().Over(spatne);
            T.Je(false, "měla vyhodit chybu katalogu");
        }
        catch (InvalidDataException ex) { T.Je(ex.Message.Contains("neexistuje", StringComparison.Ordinal), ex.Message); }

        var mimoProfil = KatalogProfilu.ZeJson("""
            {"druh":"bad2","polovicniVzdalenostM":1,"cinnosti":[{"cinnost":"zastupna_prace","zaklad":0.1,"vaha":0,"kratka":false}],
             "rozvrh":[{"cinnost":"pit","odHodina":1,"doHodina":2,"bonus":1}],
             "provedeni":[{"cinnost":"zastupna_prace","trvaniS":1},{"cinnost":"pit","potreba":"zizen","obnovaZaHodinu":1,"davkaBodu":1,"dosahM":1,"hotovoKdyzPod":1},{"cinnost":"utikat","bezpecnaVzdalenostM":5}]}
            """);
        try
        {
            KatalogCinnosti.Vychozi().Over(mimoProfil);
            T.Je(false, "pit mimo zajmy");
        }
        catch (InvalidDataException ex) { T.Je(ex.Message.Contains("zajmy", StringComparison.Ordinal), ex.Message); }
    }
}