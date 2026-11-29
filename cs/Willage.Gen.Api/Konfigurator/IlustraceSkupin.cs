namespace Willage.Gen.Api.Konfigurator;

/// <summary>
/// Gen-UI 7 (cíl podle návrhu okna od Jana): ke každé skupině parametrů patří ilustrace a krátký popis. Obrázek se hledá podle cesty
/// <c>res://nastroje/ilustrace/&lt;modul&gt;/&lt;skupina&gt;.png</c> (modul malými písmeny, skupina bez diakritiky s pomlčkami); když soubor není, použije se
/// zástupný <c>res://nastroje/ilustrace/zastupna.png</c>. Skutečné obrázky se jen doplní do složky, kód se nemění.
/// </summary>
public static class IlustraceSkupin
{
    public const string Zaklad = "res://nastroje/ilustrace/";
    public const string Zastupna = Zaklad + "zastupna.png";

    public static string Slug(string nazev)
    {
        var r = new System.Text.StringBuilder();
        foreach (char c in HledaniParametru.Normalizuj(nazev)) r.Append(char.IsLetterOrDigit(c) ? c : '-');
        return string.Join('-', r.ToString().Split('-', StringSplitOptions.RemoveEmptyEntries));
    }

    /// <summary>Gen-UI 8: ikona hlavičky skupiny – vlastní soubor <c>nastroje/ilustrace/&lt;modul&gt;/&lt;skupina&gt;-ikona.png</c> (doplní Jan), jinak zástupná podle názvu skupiny.</summary>
    public static string Ikona(string modul, string skupina) => $"{Zaklad}{modul.ToLowerInvariant()}/{Slug(skupina)}-ikona.png";

    public static string IkonaZastupna(string skupina)
    {
        string s = Slug(skupina);
        string k = s.Contains("rozmer") ? "rozmery" : s.Contains("planet") ? "planeta" : s.Contains("start") ? "start" : s.Contains("rozliseni") ? "rozliseni" : "skupina";
        return $"{Zaklad}ikony/ui/{k}.png";
    }

    public static string Cesta(string modul, string skupina) => $"{Zaklad}{modul.ToLowerInvariant()}/{Slug(skupina)}.png";

    /// <summary>Popis skupiny z metadat (až bude ve schématu text skupiny, nahradí se): počet a názvy prvních parametrů.</summary>
    public static string Popis(SkupinaKonfiguratoru s)
    {
        var n = s.Editory.Select(e => e.Popisek.Split(' ')[0]).ToList();
        string vyp = string.Join(", ", n.Take(4)) + (n.Count > 4 ? $" a {n.Count - 4} dalších" : "");
        return $"{n.Count} {(n.Count == 1 ? "parametr" : n.Count < 5 ? "parametry" : "parametrů")}: {vyp}.";
    }
}
