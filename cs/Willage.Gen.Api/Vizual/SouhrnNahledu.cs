using Willage.Gen.Api.Dto;
using Willage.Gen.Api.Konfigurator;

namespace Willage.Gen.Api.Vizual;

/// <summary>Řádek souhrnu: ikona kategorie (název v sadě ikon UI), popisek a hodnota jako text.</summary>
public sealed record RadekSouhrnu(string Ikona, string Popisek, string Hodnota);

/// <summary>
/// Gen-UI 9: souhrn modulu pro panel „Souhrn“ – jen čísla, která náhled opravdu spočítal (NahledMapyDto.Cisla, rozměry, čas); klíč, který v náhledu
/// není, se do souhrnu nedostane. Texty česky, jednotky u hodnot. Bez Godotu, testovatelné.
/// </summary>
public static class SouhrnNahledu
{
    enum F { Cele, M, M1, Podil, C1, Mm, Stupne }
    static readonly (string klic, string ikona, string popisek, F f)[] _klice =
    {
        ("sopek", "ohen", "Počet sopek", F.Cele), ("kontinentu", "hory", "Počet kontinentů", F.Cele), ("ostrovu", "vlny", "Počet ostrovů", F.Cele), ("panvi", "mrizka", "Počet pánví", F.Cele),
        ("podil_more", "vlny", "Podíl moře v náhledu", F.Podil), ("podil_more_cil", "vlny", "Cílový podíl moře (maska)", F.Podil), ("podil_sopek", "ohen", "Podíl sopek v náhledu", F.Podil),
        ("podil_mince", "krumpac", "Podíl mincí v náhledu", F.Podil),
        ("eroze_prumer_m", "krumpac", "Průměrná eroze", F.M1), ("eroze_max_m", "krumpac", "Největší eroze", F.M1), ("koryt_uzlu", "uzly", "Uzly koryt", F.Cele), ("jezer_uzlu", "kapka", "Uzly jezer", F.Cele),
        ("t_min", "vlocka", "Teplota min", F.Stupne), ("t_max", "ohen", "Teplota max", F.Stupne), ("t_prumer", "vlocka", "Teplota průměr", F.Stupne), ("p_prumer_mm", "kapka", "Srážky průměr", F.Mm), ("w_prumer", "kapka", "Vlhkost (odtok w) průměr", F.C1),
        ("oaz", "strom", "Počet oáz", F.Cele), ("vodniku", "kapka", "Počet vodníků", F.Cele), ("pramenu", "kapka", "Počet pramenů", F.Cele),
        ("podil_bez_hladiny", "vlny", "Podíl bez hladiny", F.Podil), ("podil_vyveru", "kapka", "Podíl vývěrů", F.Podil),
    };

    public static IReadOnlyList<RadekSouhrnu> Radky(NahledMapyDto n)
    {
        var r = new List<RadekSouhrnu>
        {
            new("mrizka", "Velikost náhledu", $"{FormatyUi.Cislo(n.Nx * n.KrokM)} × {FormatyUi.Cislo(n.Ny * n.KrokM)} m"),
            new("mrizka", "Krok mapy", $"{FormatyUi.Cislo(n.KrokM, n.KrokM % 1 == 0 ? 0 : 2)} m"),
        };
        if (n.Cisla.TryGetValue("min", out var mn) && n.Cisla.TryGetValue("max", out var mx) && double.IsFinite(mn) && double.IsFinite(mx))
            r.Add(new("hory", "Rozsah hodnot vrstvy", $"{FormatyUi.Cislo(mn, 1)} … {FormatyUi.Cislo(mx, 1)}"));
        foreach (var (k, ik, pop, f) in _klice)
            if (n.Cisla.TryGetValue(k, out var v) && double.IsFinite(v))
                r.Add(new(ik, pop, f switch { F.Cele => FormatyUi.Cislo(v), F.M => FormatyUi.Cislo(v, 0) + " m", F.M1 => FormatyUi.Cislo(v, 2) + " m", F.Podil => FormatyUi.Procento(v), F.Mm => FormatyUi.Cislo(v, 0) + " mm", F.Stupne => FormatyUi.Cislo(v, 1) + " °C", _ => FormatyUi.Cislo(v, 2) }));
        r.Add(new("obnovit", "Čas výpočtu náhledu", $"{FormatyUi.Cislo(n.Ms)} ms"));
        return r;
    }
}
