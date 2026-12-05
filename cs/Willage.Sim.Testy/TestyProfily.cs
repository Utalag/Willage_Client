using System.Text.Json;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Profily;

namespace Willage.Sim.Testy;

/// <summary>Testy načítání profilů druhů z JSON (PROP sim-rozhodovani).</summary>
public static class TestyProfily
{
    public static void Spust()
    {
        NacteniObjekt();
        NacteniPole();
        VsechnaPole();
        PotrebyVelikost();
        Vychozi();
        Kontroly();
        ZeSlozky();
    }

    static string Slozka() => Path.Combine(AppContext.BaseDirectory, "Data", "profily_test");

    static void NacteniObjekt()
    {
        T.Sekce("profily: jeden objekt");
        var k = KatalogProfilu.ZeJson("""
            {"druh":"test_x","polomerHledaniM":20,"polovicniVzdalenostM":5,"hystereze":0.1,"prahSpechu":1,"prahPrilezitosti":0.2,"prahZahozeni":0.05,"kratkaVecMaxS":4}
            """);
        T.Je(k.Pocet == 1 && k.Vezmi("test_x").PolomerHledaniM == 20, "načtení");
    }

    static void NacteniPole()
    {
        T.Sekce("profily: pole");
        var k = KatalogProfilu.ZeJson("""
            [{"druh":"a","polovicniVzdalenostM":1},{"druh":"b","polovicniVzdalenostM":2}]
            """);
        T.Je(k.Pocet == 2 && k.Vezmi("a").PolovicniVzdalenostM == 1 && k.Vezmi("b").PolovicniVzdalenostM == 2, "dva profily");
    }

    static void VsechnaPole()
    {
        T.Sekce("profily: přenos polí");
        var json = """
            {
              "druh": "test_plny",
              "polomerHledaniM": 25,
              "polovicniVzdalenostM": 12,
              "hystereze": 0.03,
              "prahSpechu": 0.7,
              "prahPrilezitosti": 0.25,
              "prahZahozeni": 0.11,
              "kratkaVecMaxS": 5,
              "reakceOhrozeni": "schovat",
              "vahaOhrozeni": 4.5,
              "whitelist": ["w1"],
              "blacklist": ["b1"],
              "cinnosti": [{"cinnost": "prace", "potreba": "unava", "zaklad": 0.1, "vaha": 0.9, "kratka": true}],
              "zajmy": [{"cinnost": "lov", "potreba": "hlad", "cil": "c", "hodnota": 2.2, "kratka": false}]
            }
            """;
        var p = KatalogProfilu.ZeJson(json).Vezmi("test_plny");
        T.Je(p.PolomerHledaniM == 25 && p.Hystereze == 0.03 && p.ReakceOhrozeni == "schovat"
            && p.Whitelist.Count == 1 && p.Blacklist[0] == "b1"
            && p.Cinnosti[0].Cinnost == "prace" && p.Cinnosti[0].Potreba == DruhPotreby.Unava
            && p.Zajmy[0].Hodnota == 2.2, "všechna pole");
    }

    static void PotrebyVelikost()
    {
        T.Sekce("profily: potřeby bez ohledu na velikost písmen");
        var p = KatalogProfilu.ZeJson("""
            {"druh":"t","polovicniVzdalenostM":1,"cinnosti":[{"cinnost":"a","potreba":"ZIZEN","zaklad":0,"vaha":1,"kratka":false}]}
            """).Vezmi("t");
        T.Je(p.Cinnosti[0].Potreba == DruhPotreby.Zizen, "ZIZEN");
    }

    static void Vychozi()
    {
        T.Sekce("profily: výchozí hodnoty");
        var p = KatalogProfilu.ZeJson("""
            {"druh":"t2","polovicniVzdalenostM":3}
            """).Vezmi("t2");
        T.Je(p.ReakceOhrozeni == "utikat" && p.Cinnosti.Count == 0 && p.PolomerHledaniM == 0, "výchozí");
    }

    static void Kontroly()
    {
        T.Sekce("profily: kontrola vstupu");
        void Chyba(string json, string druhFrag)
        {
            try
            {
                KatalogProfilu.ZeJson(json);
                T.Je(false, $"měla být InvalidDataException: {druhFrag}");
            }
            catch (InvalidDataException ex) { T.Je(ex.Message.Contains(druhFrag, StringComparison.Ordinal), ex.Message); }
        }

        Chyba("""{"druh":"","polovicniVzdalenostM":1}""", "druh");
        Chyba("""[{"druh":"x","polovicniVzdalenostM":1},{"druh":"x","polovicniVzdalenostM":1}]""", "x");
        Chyba("""{"druh":"neg","polovicniVzdalenostM":1,"polomerHledaniM":-1}""", "neg");
        Chyba("""{"druh":"nul","polovicniVzdalenostM":0}""", "nul");
        Chyba("""{"druh":"pot","polovicniVzdalenostM":1,"cinnosti":[{"cinnost":"a","potreba":"smad","zaklad":0,"vaha":0,"kratka":false}]}""", "pot");
        Chyba("""{"druh":"prek","polovicniVzdalenostM":1,"preklep":1}""", "prek");
        Chyba("""{"druh":"prazdne","polovicniVzdalenostM":1,"cinnosti":[{"cinnost":"","zaklad":0,"vaha":0,"kratka":false}]}""", "prazdne");
        Chyba("""{"druh":"cil","polovicniVzdalenostM":1,"zajmy":[{"cinnost":"a","potreba":"hlad","cil":"","hodnota":1,"kratka":false}]}""", "cil");
        T.Vyhodi<InvalidDataException>(() => KatalogProfilu.ZeJson("}{"), "vadný JSON → InvalidDataException");
        T.Vyhodi<InvalidDataException>(() => KatalogProfilu.ZeJson("5"), "kořen není objekt ani pole");
        Chyba("""{"druh":"typ1","polovicniVzdalenostM":1,"reakceOhrozeni":5}""", "typ1");
        Chyba("""{"druh":"typ2","polovicniVzdalenostM":1,"blacklist":"vlk"}""", "typ2");
        Chyba("""{"druh":"typ3","polovicniVzdalenostM":1,"whitelist":["a",3]}""", "typ3");
        Chyba("""{"druh":"typ4","polovicniVzdalenostM":1,"cinnosti":[{"cinnost":"a","kratka":"ano"}]}""", "typ4");
        Chyba("""{"druh":"typ5","polovicniVzdalenostM":"1"}""", "typ5");
    }

    static void ZeSlozky()
    {
        T.Sekce("profily: ZeSlozky");
        var k = KatalogProfilu.ZeSlozky(Slozka());
        T.Je(k.Pocet >= 4 && k.Najdi("test_bydlozere") is not null && k.Najdi("test_dravec") is not null, "soubory ve složce");
        var k2 = KatalogProfilu.ZeSlozky(Slozka());
        var druhy = new List<string>();
        foreach (var soubor in Directory.GetFiles(Slozka(), "*.json").OrderBy(f => f, StringComparer.Ordinal))
        {
            var d = KatalogProfilu.ZeJson(File.ReadAllText(soubor));
            foreach (var key in new[] { "test_bydlozere", "test_zdroj_vody", "test_rostlina", "test_dravec" })
                if (d.Najdi(key) is not null) druhy.Add(Path.GetFileName(soubor));
        }
        T.Je(druhy.Count >= 4, "seřazení podle názvu souboru");
    }
}