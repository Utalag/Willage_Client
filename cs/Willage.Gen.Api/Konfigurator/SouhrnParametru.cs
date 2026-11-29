using Willage.Gen.Api.Dto;
using Willage.Gen.Api.Vizual;

namespace Willage.Gen.Api.Konfigurator;

/// <summary>
/// Gen-UI 9: souhrn parametrů modulu (panel „Souhrn parametrů“) jen ze skutečných hodnot sady: počet parametrů a skupin, kolik se liší od výchozích;
/// M0 navíc rozměry světa (PlanetaXM × PlanetaYM, blok, sloupec, startovní blok). Parametr, který v sadě není, se do souhrnu nedostane. Bez Godotu.
/// </summary>
public static class SouhrnParametru
{
    public static IReadOnlyList<RadekSouhrnu> Radky(string modul, IReadOnlyList<ParametrDto> parametry)
    {
        var r = new List<RadekSouhrnu>();
        ParametrDto? P(string id) => parametry.FirstOrDefault(p => p.Id == id);
        string M(string id) => P(id) is { } p ? FormatyUi.Cislo(Konfigurator.Cislo(p.Hodnota), 0) + " m" : "";
        if (modul == "M0")
        {
            if (P("ParametrySveta.PlanetaXM") is { } x && P("ParametrySveta.PlanetaYM") is { } y)
                r.Add(new("rozmery", "Velikost světa (X × Y)", $"{FormatyUi.Cislo(Konfigurator.Cislo(x.Hodnota))} m × {FormatyUi.Cislo(Konfigurator.Cislo(y.Hodnota))} m"));
            if (P("ParametrySveta.BlokM") is not null) r.Add(new("mrizka", "Velikost bloku", M("ParametrySveta.BlokM")));
            if (P("ParametrySveta.SloupecM") is not null) r.Add(new("vrstvy", "Výška sloupce", M("ParametrySveta.SloupecM")));
            if (P("ParametrySveta.StartBlok") is { } sb && DvojiceParametru.JeDvojiceCisel(sb.Hodnota, out var bx, out var by))
                r.Add(new("vlajka", "Startovní blok [X, Y]", $"[{FormatyUi.Cislo(bx)}, {FormatyUi.Cislo(by)}]"));
        }
        int zmenenych = parametry.Count(p => p.Hodnota != p.Vychozi);
        r.Add(new("seznam", "Parametrů v modulu", parametry.Count.ToString()));
        r.Add(new("kolo", "Skupin parametrů", parametry.Select(p => p.Skupina).Distinct().Count().ToString()));
        r.Add(new("obnovit", "Změněno proti výchozím", zmenenych.ToString()));
        return r;
    }
}
