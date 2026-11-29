using System.Globalization;
using Willage.Gen.Api.Dto;

namespace Willage.Gen.Api.Konfigurator;

/// <summary>
/// Gen-UI 4: text nápovědy „?“ u parametru a u modulu (bez Godotu, testované). Schéma zatím nemá věty o významu parametrů (slot Napoveda je prázdný),
/// takže se text skládá z metadat schématu: id, modul a skupina, typ a jednotka, rozsah, výchozí a aktuální hodnota, volby, důvod zamčení.
/// Až se do schématu doplní Napoveda, vypíše se jako úvodní věta a zbytek zůstane jako technický přehled.
/// </summary>
public static class NapovedaParametru
{
    public static string TypCesky(string typ) => typ switch
    {
        "Cele" => "celé číslo", "Desetinne" => "desetinné číslo", "Logicky" => "ano / ne", "Volba" => "volba z nabídky", "Text" => "text",
        "Pole" => "pole (JSON)", "Tabulka" => "tabulka (JSON)", _ => typ,
    };

    static string Hodn(string json) => json.Length > 70 ? json[..70] + "…" : json;
    static string Cislo(double d) => d.ToString("R", CultureInfo.InvariantCulture);

    /// <summary>Víceřádková nápověda parametru. <paramref name="potvrzena"/> = planeta je potvrzená (parametry jsou zamčené).</summary>
    public static string Text(ParametrDto p, bool potvrzena = false)
    {
        var r = new List<string>();
        if (!string.IsNullOrWhiteSpace(p.Napoveda)) { r.Add(p.Napoveda.Trim()); r.Add(""); }
        r.Add(p.Id);
        r.Add($"Modul {p.Modul}, skupina „{p.Skupina}“");
        bool jedn = !string.IsNullOrWhiteSpace(p.Jednotka) && p.Jednotka != "–";
        r.Add($"Typ: {TypCesky(p.Typ)}" + (jedn ? $", jednotka {p.Jednotka}" : ""));
        if (p.Typ is "Cele" or "Desetinne" && p.Min is double a && p.Max is double b && double.IsFinite(a) && double.IsFinite(b) && b > a)
            r.Add($"Rozsah: {Cislo(a)} až {Cislo(b)}" + (p.Krok is double k && k > 0 ? $", krok {Cislo(k)}" : ""));
        else if (p.Typ is "Cele" or "Desetinne" && (p.Min is double || p.Max is double))
            r.Add("Rozsah: " + (p.Min is double lo && double.IsFinite(lo) ? $"od {Cislo(lo)} " : "") + (p.Max is double hi && double.IsFinite(hi) ? $"do {Cislo(hi)}" : "").TrimEnd());
        if (p.Volby is { Count: > 0 }) r.Add("Volby: " + string.Join(", ", p.Volby));
        r.Add(p.Hodnota == p.Vychozi ? $"Hodnota: {Hodn(p.Hodnota)} (výchozí)" : $"Hodnota: {Hodn(p.Hodnota)}, výchozí {Hodn(p.Vychozi)} (změněno)");
        if (p.JenCteni) r.Add("Jen čtení" + (string.IsNullOrWhiteSpace(p.Poznamka) ? "" : ": " + p.Poznamka));
        else if (potvrzena) r.Add("Planeta je potvrzená – parametr je zamčený.");
        else r.Add($"Změna zneplatní modul {p.Modul} a všechny závislé." + (string.IsNullOrWhiteSpace(p.Poznamka) ? "" : " " + p.Poznamka));
        return string.Join("\n", r);
    }

    /// <summary>Krátký text o modulu: název, verze, závislosti, co se přepočte, kolik má parametrů.</summary>
    public static string Modul(ModulDto m, IReadOnlyList<string> prepocte, int parametru, int skupin)
    {
        var r = new List<string> { $"{m.Id} · {m.Nazev} (verze {m.Verze})", "Závisí na: " + (m.Zavislosti.Count == 0 ? "–" : string.Join(", ", m.Zavislosti)) };
        if (m.Zastupny) { r.Add("Zástupný modul – zatím není hotový, ve výpočtu jen propouští data."); if (!string.IsNullOrWhiteSpace(m.Popis)) r.Add(m.Popis!); }
        else
        {
            r.Add($"Parametry: {parametru} ve {skupin} skupinách");
            r.Add("Po změně parametru se přepočte: " + string.Join(", ", prepocte));
        }
        return string.Join("\n", r);
    }
}
