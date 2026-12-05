using Willage.Sim.Cinnosti;
using Willage.Sim.Jadro;
using Willage.Sim.Profily;
using Willage.Sim.Systemy;

namespace Willage.Sim.Testy;

/// <summary>Načtení <c>provedeni</c>, katalog činností a kontrola, že jádro neodkazuje na Gen.</summary>
public static partial class TestyCinnosti
{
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
        Chyba("""{"druh":"b","polovicniVzdalenostM":1,"provedeni":[{"cinnost":"pit","pravdepodobnostUlovu":1.2}]}""", "pravdepodobnostUlovu");
        Chyba("""{"druh":"c","polovicniVzdalenostM":1,"provedeni":[{"cinnost":"pit","davkaBodu":0}]}""", "davkaBodu");
        Chyba("""{"druh":"d","polovicniVzdalenostM":1,"provedeni":[{"cinnost":"pit","potreba":"smad"}]}""", "smad");
        Chyba("""{"druh":"e","polovicniVzdalenostM":1,"provedeni":[{"cinnost":"pit","obnovaZaHodinu":-1}]}""", "e");
        Chyba("""{"druh":"f","polovicniVzdalenostM":1,"provedeni":[{"cinnost":"pit","obnovaZaHodinu":"hodne"}]}""", "obnovaZaHodinu");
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

    static void ZavislostiCinnosti()
    {
        T.Sekce("závislosti činností");
        var refs = typeof(CinnostiSystem).Assembly.GetReferencedAssemblies();
        T.Je(!refs.Any(a => a.Name?.StartsWith("Willage.Gen", StringComparison.Ordinal) == true), "bez Willage.Gen*");
    }
}
