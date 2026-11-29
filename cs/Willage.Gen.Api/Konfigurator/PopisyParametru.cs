namespace Willage.Gen.Api.Konfigurator;

/// <summary>Gen-UI 10: jeden řádek tabulky popisů (<c>nastroje/popisy/popisy.csv</c>): popis skupiny (typ „skupina“), parametru („parametr“) nebo jedné volby výčtu („volba“).</summary>
public sealed record RadekPopisu(string Typ, string Modul, string Skupina, string Klic, string Hodnota, string Nazev, string Popis, string Stav, string Zdroj);

/// <summary>Popis jedné možnosti výčtu (např. typ planety).</summary>
public sealed record VolbaPopis(string Hodnota, string Nazev, string Popis);

/// <summary>
/// Gen-UI 10: co editor parametru ukáže navíc: srozumitelný název, jednovětný popis, stav popisu (schvaleno / navrh / k-overeni)
/// a u výčtu popisy možností. <see cref="InterniNazev"/> = interní název malými písmeny (část id za poslední tečkou).
/// </summary>
public sealed record InfoParametru(string Id, string Nazev, string Popis, string Stav, IReadOnlyList<VolbaPopis> Volby)
{
    public string InterniNazev => Id[(Id.LastIndexOf('.') + 1)..].ToLowerInvariant();
    /// <summary>Text pod popisem: interní název a (u neschváleného popisu) stav, aby bylo vidět, co Jan ještě neschválil.</summary>
    public string Podpis => InterniNazev + (Nepouziva ? " · kód nepoužívá" : "") + Stav switch { "k-overeni" => " · k ověření", "navrh" => " · návrh popisu", _ => "" };
    /// <summary>Popis začíná „Nepoužívá se“: kód parametr nikde nečte, takže ho editor zešedí (jestli se skryje, rozhodne Jan).</summary>
    public bool Nepouziva => Popis.StartsWith("Nepoužívá se", StringComparison.Ordinal);
}

/// <summary>
/// Gen-UI 10: tabulka popisů v datech, ne v kódu. Soubor <c>godot-prototyp/nastroje/popisy/popisy.csv</c>, oddělovač „;“, bez uvozovek, popisy nesmí obsahovat „;“.
/// Sloupce: typ;modul;skupina;klic;hodnota;nazev;popis;stav;zdroj. Klíč = plné id parametru (jako v gen-ui-parametry.csv), u skupiny prázdný.
/// Stav: <c>schvaleno</c> (potvrdil Jan), <c>navrh</c> (návrh z kódu a komentářů, čeká na schválení), <c>k-overeni</c> (význam v kódu nedoložen).
/// </summary>
public sealed class TabulkaPopisu
{
    public const string Cesta = "res://nastroje/popisy/popisy.csv";
    public static readonly string[] Sloupce = { "typ", "modul", "skupina", "klic", "hodnota", "nazev", "popis", "stav", "zdroj" };
    public static readonly string[] Stavy = { "schvaleno", "navrh", "k-overeni" };

    public IReadOnlyList<RadekPopisu> Radky { get; }
    readonly Dictionary<(string, string), RadekPopisu> _skupiny = new();
    readonly Dictionary<string, RadekPopisu> _parametry = new();
    readonly Dictionary<string, List<VolbaPopis>> _volby = new();

    TabulkaPopisu(List<RadekPopisu> r)
    {
        Radky = r;
        foreach (var x in r)
            switch (x.Typ)
            {
                case "skupina": _skupiny[(x.Modul, x.Skupina)] = x; break;
                case "parametr": _parametry[x.Klic] = x; break;
                case "volba": if (!_volby.TryGetValue(x.Klic, out var l)) _volby[x.Klic] = l = new(); l.Add(new VolbaPopis(x.Hodnota, x.Nazev, x.Popis)); break;
            }
    }

    public static TabulkaPopisu Prazdna { get; } = new(new List<RadekPopisu>());

    public static TabulkaPopisu Parsuj(string text)
    {
        var radky = text.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        if (radky.Length == 0 || radky[0].Trim().TrimStart('\uFEFF') != string.Join(';', Sloupce)) throw new FormatException("popisy.csv: neočekávaná hlavička");
        var r = new List<RadekPopisu>();
        foreach (var l in radky.Skip(1))
        {
            var p = l.Split(';');
            if (p.Length != Sloupce.Length) throw new FormatException($"popisy.csv: řádek nemá {Sloupce.Length} sloupců: {l}");
            if (p[0] is not ("skupina" or "parametr" or "volba")) throw new FormatException("popisy.csv: neznámý typ řádku: " + l);
            if (!Stavy.Contains(p[7])) throw new FormatException("popisy.csv: neznámý stav: " + l);
            r.Add(new RadekPopisu(p[0], p[1], p[2], p[3], p[4], p[5], p[6], p[7], p[8]));
        }
        return new TabulkaPopisu(r);
    }

    public RadekPopisu? Skupina(string modul, string skupina) => _skupiny.GetValueOrDefault((modul, skupina));

    /// <summary>Info pro editor parametru podle plného id; null, když parametr v tabulce není (editor pak ukáže starý popisek ze schématu).</summary>
    public InfoParametru? Parametr(string id) =>
        _parametry.TryGetValue(id, out var x) ? new InfoParametru(id, x.Nazev, x.Popis, x.Stav, _volby.TryGetValue(id, out var v) ? v : new List<VolbaPopis>()) : null;

    /// <summary>Počet řádků daného typu (a případně stavu a modulu); modul „M1–M6“ zadej jako seznam.</summary>
    public int Pocet(string typ, string? stav = null, Func<string, bool>? modul = null) =>
        Radky.Count(x => x.Typ == typ && (stav is null || x.Stav == stav) && (modul is null || modul(x.Modul)));
}
