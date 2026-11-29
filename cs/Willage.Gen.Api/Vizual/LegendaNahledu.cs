using Willage.Gen.Api.Dto;

namespace Willage.Gen.Api.Vizual;

/// <summary>Položka legendy náhledu: barva (stejná jako v BarvyNahledu), text a podíl plochy náhledu (null = podíl se nepočítá).</summary>
public sealed record PolozkaLegendy(byte R, byte G, byte B, string Text, double? Podil);

/// <summary>
/// Gen-UI 9: legenda vrstvy náhledu z REÁLNÝCH hodnot mapy (podíly plochy se počítají z <c>NahledMapyDto.Hodnoty</c>, barvy bere z BarvyNahledu,
/// takže legenda nikdy nelže o paletě). Vrstvy bez diskrétních tříd (výška, teplota …) mají jen krátký popis škály. Bez Godotu, testovatelné.
/// </summary>
public static class LegendaNahledu
{
    static readonly string[] _typyReliefu = { "typ 0", "typ 1", "pahorkatina", "hornatina", "sopečná oblast" };
    static readonly string[] _biomy = { "moře", "led", "tundra", "tajga", "mírný les", "step", "poušť", "savana", "mírný deštný les", "tropický deštný les", "oáza" };

    public static IReadOnlyList<PolozkaLegendy> Polozky(NahledMapyDto n, IReadOnlyList<MaterialDto> materialy)
    {
        var h = n.Hodnoty; int celkem = h.Length; if (celkem == 0) return Array.Empty<PolozkaLegendy>();
        double P(Func<float, bool> f) { int c = 0; foreach (var x in h) if (f(x)) c++; return c / (double)celkem; }
        PolozkaLegendy L((byte r, byte g, byte b) c, string t, double? p) => new(c.r, c.g, c.b, t, p);
        switch (n.Vrstva)
        {
            case VrstvaNahleduDto.Biom:
                return Tridy(h, _typyReliefu, BarvyNahledu.PaletaBiomuSveta, "Typ reliéfu");
            case VrstvaNahleduDto.BiomKlimatu or VrstvaNahleduDto.BiomBezOaz:
                return Tridy(h, _biomy, BarvyNahledu.PaletaBiomuKlimatu, "");
            case VrstvaNahleduDto.More:
                return new[] { L((40, 80, 170), "moře", P(v => v > 0.5f)), L((180, 170, 120), "pevnina", P(v => v <= 0.5f)) };
            case VrstvaNahleduDto.Pevnina:
                return new[] { L((60, 140, 60), "pevnina", P(v => v >= 0.5f)), L((30, 60, 150), "moře (pod hladinou)", P(v => v < 0.5f)) };
            case VrstvaNahleduDto.VyskaPlanety:
                return new[] { L((50, 90, 160), "moře / pod hladinou (< 60 m)", P(v => v < 60f)), L((30, 70, 30), "pevnina (≥ 60 m)", P(v => v >= 60f)) };
            case VrstvaNahleduDto.MaterialPovrchu or VrstvaNahleduDto.Horniny:
                {
                    var pal = BarvyNahledu.PaletaMaterialu(materialy);
                    var pocty = new Dictionary<int, int>();
                    foreach (var x in h) if (x >= 0) { int id = Math.Clamp((int)x, 0, 255); pocty[id] = pocty.GetValueOrDefault(id) + 1; }
                    return pocty.OrderByDescending(k => k.Value).Take(10).Select(k =>
                    {
                        var m = materialy.FirstOrDefault(q => q.Id == k.Key);
                        return new PolozkaLegendy(pal[k.Key].r, pal[k.Key].g, pal[k.Key].b, m is null ? $"materiál {k.Key}" : $"{m.Nazev} ({m.Skupina})", k.Value / (double)celkem);
                    }).ToList();
                }
            case VrstvaNahleduDto.Hladina or VrstvaNahleduDto.JenHladina:
                return new[] { L((110, 110, 110), "bez hladiny", P(float.IsNaN)), L((15, 25, 75), "hladina nad povrchem", P(v => v < -0.25f)), L((60, 240, 240), "vývěr (−0,25…0 m)", P(v => v >= -0.25f && v <= 0)), L((40, 140, 255), "hladina pod povrchem", P(v => v > 0)) };
            case VrstvaNahleduDto.Toky or VrstvaNahleduDto.Koryta or VrstvaNahleduDto.Jezera:
            default:
                return Array.Empty<PolozkaLegendy>();
        }
    }

    static IReadOnlyList<PolozkaLegendy> Tridy(float[] h, string[] nazvy, (byte r, byte g, byte b)[] paleta, string predpona)
    {
        var pocty = new int[nazvy.Length]; int celkem = 0;
        foreach (var x in h) { if (!float.IsFinite(x)) continue; pocty[Math.Clamp((int)x, 0, nazvy.Length - 1)]++; celkem++; }
        var r = new List<PolozkaLegendy>();
        for (int i = 0; i < nazvy.Length; i++) if (pocty[i] > 0) r.Add(new(paleta[i].r, paleta[i].g, paleta[i].b, predpona == "" ? nazvy[i] : $"{predpona}: {nazvy[i]}", pocty[i] / (double)Math.Max(1, celkem)));
        return r;
    }
}
