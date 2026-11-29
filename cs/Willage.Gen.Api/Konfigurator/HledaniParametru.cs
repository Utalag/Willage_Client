using System.Globalization;
using System.Text;

namespace Willage.Gen.Api.Konfigurator;

/// <summary>
/// Gen-UI 3: hledání parametrů v konfigurátoru modulu (bez Godotu, testované v Willage.Gen.Testy). Dotaz = slova oddělená mezerami,
/// parametr vyhovuje, když obsahuje všechna slova (bez ohledu na velikost písmen a diakritiku) v názvu, id, skupině, jednotce nebo poznámce.
/// </summary>
public static class HledaniParametru
{
    /// <summary>Malá písmena bez diakritiky (NFD, bez kombinujících znaků).</summary>
    public static string Normalizuj(string s)
    {
        var d = s.Normalize(NormalizationForm.FormD); var sb = new StringBuilder(d.Length);
        foreach (char c in d) if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(char.ToLowerInvariant(c));
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    public static IReadOnlyList<string> Slova(string? dotaz) =>
        string.IsNullOrWhiteSpace(dotaz) ? Array.Empty<string>() : Normalizuj(dotaz).Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    /// <summary>Text, ve kterém se hledá (normalizovaný): id, popisek, skupina, jednotka, poznámka.</summary>
    public static string Seno(PopisEditoru e) =>
        Normalizuj($"{e.Parametr.Id} {e.Popisek} {e.Parametr.Skupina} {e.Parametr.Jednotka} {e.Parametr.Poznamka}");

    /// <summary>Vyhovuje parametr dotazu? Prázdný dotaz vyhovuje všem.</summary>
    public static bool Shoduje(PopisEditoru e, string? dotaz)
    {
        var slova = Slova(dotaz); if (slova.Count == 0) return true;
        string seno = Seno(e);
        return slova.All(seno.Contains);
    }

    /// <summary>Id vyhovujících parametrů konfigurátoru; null = prázdný dotaz (vše viditelné).</summary>
    public static IReadOnlySet<string>? Najdi(PopisKonfiguratoru k, string? dotaz)
    {
        if (Slova(dotaz).Count == 0) return null;
        return k.Skupiny.SelectMany(s => s.Editory).Where(e => Shoduje(e, dotaz)).Select(e => e.Parametr.Id).ToHashSet();
    }
}
