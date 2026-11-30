using System.Globalization;
using Willage.Gen.Data;
using Willage.Gen.Materialy;
using Willage.Gen.Schema;

namespace Willage.Gen.Api.Ilustrace;

/// <summary>Gen-UI 10: obecné funkční schéma bloku (graf, řez, mapa, sloupce). Čistá data bez Godotu; kreslí je Godot (SchemaPanelKresba), počítají je třídy v tomto jmenném prostoru nad skutečným kódem generátoru.</summary>
public enum DruhPanelu { Xy, Sloupce }

public sealed record SchemaSerie(string Nazev, double[] X, double[] Y, uint Barva, bool Caskovana = false, float Tloustka = 2f, bool Legenda = true);
public sealed record SchemaCara(bool Svisla, double Hodnota, string Popis, uint Barva, bool Caskovana = true);
public sealed record SchemaPas(string Nazev, double[] X, double[] YDolni, double[] YHorni, uint Barva);
public sealed record SchemaBod(string Nazev, double X, double Y, uint Barva, float Polomer = 4f);
/// <summary>Vodorovný sloupec: popisek, hodnota, volitelně druhá hodnota (stav „před“ jako obrys).</summary>
public sealed record SchemaSloupec(string Popis, double Hodnota, uint Barva, double? Druha = null, string Text = "");
/// <summary>Rastr tříd (řádek 0 = nahoře = Y1), pokrývá celý rozsah X0–X1 × Y0–Y1; <c>Popisky</c> = legenda tříd (index = třída, prázdné = bez položky).</summary>
public sealed record SchemaRastr(int Sirka, int Vyska, byte[] Tridy, uint[] Paleta, string[] Popisky);

public sealed record SchemaPanel(string Nadpis, string OsaX = "", string OsaY = "", double X0 = 0, double X1 = 1, double Y0 = 0, double Y1 = 1)
{
    public DruhPanelu Druh { get; init; } = DruhPanelu.Xy;
    public IReadOnlyList<SchemaSerie> Serie { get; init; } = Array.Empty<SchemaSerie>();
    public IReadOnlyList<SchemaCara> Cary { get; init; } = Array.Empty<SchemaCara>();
    public IReadOnlyList<SchemaPas> Pasy { get; init; } = Array.Empty<SchemaPas>();
    public IReadOnlyList<SchemaBod> Body { get; init; } = Array.Empty<SchemaBod>();
    public IReadOnlyList<SchemaSloupec> Sloupce { get; init; } = Array.Empty<SchemaSloupec>();
    public SchemaRastr? Rastr { get; init; }
    /// <summary>Výška grafu v pixelech (bez legendy a os); 0 = výchozí.</summary>
    public int Vyska { get; init; }
    /// <summary>Stejné měřítko obou os (mapy v metrech).</summary>
    public bool StejneMeritko { get; init; }
    public double MaxSloupce { get; init; }
    public string Pozn { get; init; } = "";
}

/// <summary>Výsledek bloku: panely, souhrn (včetně „zadáno X, platí Y“) a upozornění (hodnoty, které kód zboří nebo ignoruje).</summary>
public sealed record SchemaVysledek(IReadOnlyList<SchemaPanel> Panely, IReadOnlyList<string> Souhrn, IReadOnlyList<string> Upozorneni)
{
    public static SchemaVysledek Prazdny(string text) => new(Array.Empty<SchemaPanel>(), new[] { text }, Array.Empty<string>());
}

/// <summary>Data, která schémata potřebují mimo parametry: katalog materiálů (propustnost), tabulka průsaku a názvy a barvy hornin z materialy_v1.csv.</summary>
public sealed class KontextSchemat
{
    public KatalogMaterialu Katalog { get; }
    public string PrusakJson { get; }
    readonly Dictionary<int, (string nazev, uint barva)> _hor;
    /// <summary>Dnešní účinné hodnoty z dat (základ, na který se kladou hodnoty z editorů); null u testů bez dat.</summary>
    public SadaParametru? Zaklad { get; private set; }
    /// <summary>Cesty k datům (katalogy, tabulky); schémata, která staví skutečnou geologii světa (M3), je potřebují. null u testů bez dat.</summary>
    public DataSveta? Data { get; private set; }
    /// <summary>Zná katalog (materialy_v1.csv) hornin s tímto id?</summary>
    public bool Zna(int id) => _hor.ContainsKey(id);
    public KontextSchemat(KatalogMaterialu k, string prusakJson, Dictionary<int, (string, uint)> hor) { Katalog = k; PrusakJson = prusakJson; _hor = hor; }

    /// <summary>Sada = základ z dat + hodnoty z editorů (id → JSON text). Hodnotu, kterou kód neumí převést, přeskočí a vrátí v <paramref name="chyby"/>.</summary>
    public SadaParametru Sada(IEnumerable<KeyValuePair<string, string>> idJson, List<string>? chyby = null)
    {
        var s = (Zaklad ?? SadaParametru.ZKodu()).Kopie();
        foreach (var (id, json) in idJson)
        {
            try { s.Nastav(id, System.Text.Json.Nodes.JsonNode.Parse(json)); }
            catch (Exception e) when (e is System.Text.Json.JsonException or ArgumentException or FormatException or InvalidCastException or InvalidOperationException) { chyby?.Add($"{id}: {e.Message}"); }
        }
        return s;
    }

    public string Nazev(int id) => _hor.TryGetValue(id, out var h) ? h.nazev : "hornina " + id;
    public uint Barva(int id) => _hor.TryGetValue(id, out var h) ? h.barva : 0x888888u;

    public static KontextSchemat ZDat(DataSveta d)
    {
        var hor = new Dictionary<int, (string, uint)>();
        var radky = File.ReadAllLines(d.MaterialyV1);
        for (int i = 1; i < radky.Length; i++)
        {
            var c = Rozdel(radky[i]);
            if (c.Count < 14 || !int.TryParse(c[0], out int id)) continue;
            string hex = c[13].Trim().TrimStart('#');
            uint b = hex.Length == 6 && uint.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var v) ? v : 0x888888u;
            hor[id] = (c[1], b);
        }
        return new KontextSchemat(KatalogMaterialu.ZeSouboru(d.KatalogMaterialu), File.ReadAllText(d.PrusakV1), hor) { Zaklad = SadaParametru.ZDat(d), Data = d };
    }

    /// <summary>Řádek CSV s uvozovkami (názvy materiálů obsahují čárky).</summary>
    public static List<string> Rozdel(string r)
    {
        var o = new List<string>(); var sb = new System.Text.StringBuilder(); bool uv = false;
        foreach (char ch in r)
        {
            if (ch == '"') uv = !uv;
            else if (ch == ',' && !uv) { o.Add(sb.ToString()); sb.Clear(); }
            else sb.Append(ch);
        }
        o.Add(sb.ToString());
        return o;
    }
}

/// <summary>Pomocné funkce schémat: čísla v češtině, barvy, vzorkování.</summary>
public static class SchemaPomocnik
{
    static readonly CultureInfo Cs = CultureInfo.GetCultureInfo("cs-CZ");
    public static string F(double x, string f = "0.##") => x.ToString(f, Cs);
    public static double[] Osa(double a, double b, int n) { var r = new double[n]; for (int i = 0; i < n; i++) r[i] = a + (b - a) * i / (n - 1); return r; }
    /// <summary>„zadáno X, platí Y“ (nic, když se hodnoty shodují).</summary>
    public static string Zadano(string nazev, double zadano, double plati, string jednotka, string duvod, double tol = 1e-6, string fmt = "0.##")
    {
        string z = F(zadano, fmt), p = F(plati, fmt);
        return (Math.Abs(zadano - plati) <= tol * Math.Max(1, Math.Abs(zadano)) ? $"{nazev}: {p} {jednotka}" : $"{nazev}: zadáno {z} {jednotka}, platí {p} {jednotka} ({duvod})").Replace(" ,", ",").Replace("  ", " ").TrimEnd();
    }
    public static T Param<T>(Willage.Gen.Schema.SadaParametru s, string zdroj) where T : class => (T)s.Objekt(zdroj);
}

/// <summary>Rejstřík schémat podle klíče (sloupec bloku ve scéně: BlokSchema.Schema).</summary>
public static class SchemaRejstrik
{
    public static readonly IReadOnlyDictionary<string, Func<SadaParametru, KontextSchemat, SchemaVysledek>> Schemata = new Dictionary<string, Func<SadaParametru, KontextSchemat, SchemaVysledek>>
    {
        ["masiv"] = (s, k) => SchemataM1.Masiv(s),
        ["biomy"] = (s, k) => SchemataM1.Biomy(s),
        ["horniny"] = SchemataM1.Horniny,
        ["klima"] = SchemataM1.Klima,
        ["hladina"] = SchemataM6.Hladina,
        ["obecne"] = SchemataM6.Obecne,
        ["profil"] = SchemataM6.Profil,
        ["prameny"] = SchemataM6.Prameny,
        ["dobiti"] = SchemataM6.Dobiti,
        ["prusak"] = SchemataM6.Prusak,
        ["pobrezi"] = SchemataM6.Pobrezi,
        ["koeficient"] = SchemataM6.Koeficient,
        ["kontinenty"] = SchemataM2.Kontinenty,
        ["more"] = SchemataM2.More,
        ["sev"] = SchemataM2.Sev,
        ["ostrovy"] = SchemataM2.Ostrovy,
        ["panve"] = SchemataM2.Panve,
        ["vrstvy"] = SchemataM3.Vrstvy,
        ["utvary"] = SchemataM3.Utvary,
        ["nitro"] = SchemataM3.Nitro,
        ["eroze-planeta"] = SchemataM4.Planeta,
        ["eroze-odtok"] = SchemataM4.Odtok,
        ["eroze-stream"] = SchemataM4.StreamPowerSchema,
        ["eroze-toky"] = SchemataM4.Toky,
        ["eroze-koryto"] = SchemataM4.Koryto,
    };

    public static SchemaVysledek Spocti(string klic, KontextSchemat k, IEnumerable<KeyValuePair<string, string>> idJson)
    {
        var chyby = new List<string>(); var s = k.Sada(idJson, chyby);
        try
        {
            var v = Schemata[klic](s, k);
            return chyby.Count == 0 ? v : v with { Upozorneni = v.Upozorneni.Concat(chyby.Select(c => "Hodnota přeskočena: " + c)).ToList() };
        }
        catch (Exception e) when (e is ArgumentException or InvalidOperationException or NotSupportedException or IndexOutOfRangeException or DivideByZeroException or OverflowException or System.Text.Json.JsonException or KeyNotFoundException or FormatException)
        {
            return SchemaVysledek.Prazdny("Schéma se pro tyto hodnoty nepodařilo spočítat: " + e.Message);
        }
    }
}
