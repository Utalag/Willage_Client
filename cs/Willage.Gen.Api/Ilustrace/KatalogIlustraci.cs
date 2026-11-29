namespace Willage.Gen.Api.Ilustrace;

/// <summary>
/// Gen-UI 9: jeden řádek tabulky ilustrací = jedna skupina parametrů: statický obrázek (vždy) a volitelně živý referenční pohled.
/// <paramref name="Stav"/> „placeholder-atlas“ = dočasný ořez z atlasu od Jana (finální obrázky se udělají po modulech), „hotovo“ = finální.
/// <paramref name="Recept"/> = živý pohled (klíč v <see cref="KatalogVyrezu.Recepty"/>), prázdný = jen obrázek; <paramref name="Pohled"/> = mapa / rez / izo;
/// <paramref name="Rezerva"/> = hotový recept, který zatím není zapnutý.
/// Gen-UI 10: <paramref name="Scena"/> = vlastní scéna bloku (res://nastroje/ui/bloky/*.tscn, odvozená od SkupinaParametru), prázdné = obecná scéna skupiny.
/// </summary>
public sealed record ZaznamIlustrace(string Modul, string Skupina, string Obrazek, string Zdroj, string Stav, string Recept, string Pohled, string Popisek, string Rezerva, string Scena = "")
{
    public bool JeZive => Recept != "";
}

/// <summary>Gen-UI 9: tabulka skupina → obrázek / živý pohled (soubor <c>nastroje/ilustrace/ilustrace-skupin.csv</c>, oddělovač „;“, bez uvozovek). Okno ji jen čte.</summary>
public static class KatalogIlustraci
{
    public const string Cesta = "res://nastroje/ilustrace/ilustrace-skupin.csv";
    public static readonly string[] Sloupce = { "modul", "skupina", "obrazek", "zdroj_obrazku", "stav_obrazku", "zive_recept", "pohled", "popisek_zive", "rezerva_recept", "scena" };

    public static IReadOnlyList<ZaznamIlustrace> Parsuj(string text)
    {
        var r = new List<ZaznamIlustrace>();
        var radky = text.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        if (radky.Length == 0 || radky[0].Trim().TrimStart('\uFEFF') != string.Join(';', Sloupce)) throw new FormatException("ilustrace-skupin.csv: neočekávaná hlavička");
        foreach (var l in radky.Skip(1))
        {
            var p = l.Split(';');
            if (p.Length != Sloupce.Length) throw new FormatException("ilustrace-skupin.csv: řádek nemá 10 sloupců: " + l);
            r.Add(new ZaznamIlustrace(p[0], p[1], p[2], p[3], p[4], p[5], p[6], p[7], p[8], p[9]));
        }
        return r;
    }

    public static ZaznamIlustrace? Najdi(IReadOnlyList<ZaznamIlustrace> tabulka, string modul, string skupina) => tabulka.FirstOrDefault(z => z.Modul == modul && z.Skupina == skupina);
}
