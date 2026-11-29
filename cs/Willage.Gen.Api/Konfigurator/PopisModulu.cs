using Willage.Gen.Api.Dto;

namespace Willage.Gen.Api.Konfigurator;

/// <summary>
/// Gen-UI 8: texty okna ke každému modulu podle návrhu od Jana (hlavička modulu, nadpisy karet náhledu a řezu) a české názvy vrstev náhledu
/// (záložky). Jen texty, žádný výpočet. Popisy modulů jsou prozatímní (schéma ani plán je nemají) – upraví Jan.
/// </summary>
public static class PopisModulu
{
    public sealed record Texty(string Popis, string NahledNadpis, string RezNadpis);

    static readonly Dictionary<string, Texty> _t = new()
    {
        ["M0"] = new("Základní nastavení planety, rozměry, seed a globální parametry generátoru.", "Náhled planety (M0)", "Řez terénem"),
        ["M1"] = new("Generování základních geografických a geologických prvků světa.", "Náhled startovní oblasti", "Řez terénem"),
        ["M2"] = new("Rozložení oceánů a pevnin, hladina moře a základní tvar kontinentů.", "Náhled: pevniny a moře", "Řez terénem (výška / hloubka)"),
        ["M3"] = new("Tvorba geologické stavby: horniny, vrstvy, deformace a magmatická tělesa.", "Náhled: geologická stavba", "Řez (geologický profil)"),
        ["M4"] = new("Modelování eroze, zvětrávání, transportu materiálu a sedimentace.", "Náhled eroze", "Řez terénem (vývoj)"),
        ["M5"] = new("Model klimatických podmínek, srážek a rozložení biomů na planetě.", "Náhled: klima a biomy", "Řez terénem – klima"),
        ["M6"] = new("Podzemní voda, prameny a průsak: hladina, dobíjení a pobřežní pás.", "Náhled: voda a průsak", "Řez terénem – voda"),
        ["M6d"] = new("Nasycená zóna 7d – zástupný modul, zatím jen propouští data.", "Náhled (M6d)", "Řez"),
        ["M7"] = new("Sestavení výstupu planety z výsledků modulů, otisky a souhrn.", "Náhled planety (M7)", "Řez"),
        ["M8"] = new("Povrchové jevy – zástupný modul, zatím jen propouští data.", "Náhled (M8)", "Řez"),
        ["M9"] = new("Vegetace – zástupný modul, zatím jen propouští data.", "Náhled (M9)", "Řez"),
    };

    public static Texty Pro(string modul) => _t.TryGetValue(modul, out var t) ? t : new("", $"Náhled ({modul})", "Řez");
    public static IEnumerable<string> Moduly => _t.Keys;

    /// <summary>Cesta ikony modulu (placeholder, skutečné obrázky se jen doplní do složky).</summary>
    public static string Ikona(string modul) => $"{IlustraceSkupin.Zaklad}ikony/{modul.ToLowerInvariant()}.png";

    /// <summary>Český název vrstvy náhledu pro záložku / rozbalovátko.</summary>
    public static string Vrstva(VrstvaNahleduDto v) => v switch
    {
        VrstvaNahleduDto.Vyska or VrstvaNahleduDto.VyskaPlanety => "Výška terénu",
        VrstvaNahleduDto.Biom => "Typ reliéfu", VrstvaNahleduDto.Horniny => "Horniny", VrstvaNahleduDto.Sopky => "Sopky", VrstvaNahleduDto.Masiv => "Masiv",
        VrstvaNahleduDto.Relief => "Reliéf (izolace)",
        VrstvaNahleduDto.Pevnina => "Pevnina", VrstvaNahleduDto.More => "Moře", VrstvaNahleduDto.Panve => "Pánve", VrstvaNahleduDto.Sev => "Šev",
        VrstvaNahleduDto.RozdilM2M1 => "Rozdíl M2 − M1 (izolace)",
        VrstvaNahleduDto.MaterialPovrchu => "Typy hornin", VrstvaNahleduDto.Mince => "Mince",
        VrstvaNahleduDto.PosunEroze => "Změna Δ (izolace)", VrstvaNahleduDto.Toky => "Erozní síť", VrstvaNahleduDto.Jezera => "Jezera", VrstvaNahleduDto.Koryta => "Koryta",
        VrstvaNahleduDto.Teplota => "Teplota", VrstvaNahleduDto.Srazky => "Srážky", VrstvaNahleduDto.OdtokW => "Vlhkost (odtok w)", VrstvaNahleduDto.BiomKlimatu => "Biomy",
        VrstvaNahleduDto.KorytaKlimatu => "Koryta", VrstvaNahleduDto.BiomBezOaz => "Jen klima (izolace)",
        VrstvaNahleduDto.Hladina => "Hloubka hladiny", VrstvaNahleduDto.HladinaAbs => "Hladina (m n. m.)", VrstvaNahleduDto.Dobiti => "Dobití 7c", VrstvaNahleduDto.Vyver => "Vývěry",
        VrstvaNahleduDto.PobrezniPas => "Pobřežní pás", VrstvaNahleduDto.JenHladina => "Jen hladina (izolace)", VrstvaNahleduDto.JenPrameny => "Jen prameny (izolace)",
        VrstvaNahleduDto.ZvodnelaZona7d => "Zvodnělá zóna 7d (zástupná)",
        _ => v.ToString(),
    };

    /// <summary>Stavový štítek modulu podle katalogu komponent: text a varianta motivu (zelená SPOČÍTÁNO, žlutá PROBÍHÁ / ČEKÁ, červená CHYBA, šedá NEAKTIVNÍ).</summary>
    public static (string Text, string Varianta) Stitek(string stav) => stav switch
    {
        "Spocitano" or "ZPameti" => ("SPOČÍTÁNO", "OdznakZeleny"),
        "Bezi" => ("PROBÍHÁ", "OdznakZluty"),
        "Ceka" => ("ČEKÁ NA PŘEPOČET", "OdznakZluty"),
        "Chyba" => ("CHYBA", "OdznakCerveny"),
        _ => ("NEAKTIVNÍ", "OdznakSedy"),
    };

    /// <summary>Název záložky: český název vrstvy bez dovětku „(izolace)“.</summary>
    public static string Zalozka(VrstvaNahleduDto v) => Vrstva(v).Replace(" (izolace)", "");

    /// <summary>Název vrstvy mapy celé planety (M0, M7) pro záložku.</summary>
    public static string VrstvaPlanety(VrstvaMapyDto v) => v switch
    {
        VrstvaMapyDto.Vyska => "Výška", VrstvaMapyDto.Eroze => "Eroze", VrstvaMapyDto.Teplota => "Teplota", VrstvaMapyDto.Srazky => "Srážky", VrstvaMapyDto.Biom => "Biomy", _ => v.ToString(),
    };

    /// <summary>Izolační vrstvy se v záložkách neukazují (řídí je tlačítko Izolovat), ostatní ano.</summary>
    public static bool JeIzolacni(VrstvaNahleduDto v) => v is VrstvaNahleduDto.Relief or VrstvaNahleduDto.RozdilM2M1 or VrstvaNahleduDto.PosunEroze or VrstvaNahleduDto.BiomBezOaz
        or VrstvaNahleduDto.JenHladina or VrstvaNahleduDto.JenPrameny;
}
