using System.Text.RegularExpressions;
using System.Text.Json;

namespace Willage.Gen.Api.Konfigurator;

/// <summary>
/// Gen-UI 8: pomocníci pro řádky šablony parametrů (bez Godotu, testovatelné) – dvojice min/max (dva sousední čísla se stejným jménem
/// „…Min…“ a „…Max…“ v jedné skupině se v okně ukážou jako jeden řádek „Rozsah“) a pole se dvěma čísly [X, Y] (např. StartBlok).
/// </summary>
public static class DvojiceParametru
{
    static readonly Regex _min = new(@"^(?<a>.*)Min(?<b>M?)$", RegexOptions.Compiled);

    /// <summary>Dvojice indexů (min, max) editorů jedné skupiny: stejné id až na Min/Max, oba Cele/Desetinne.</summary>
    public static IReadOnlyList<(int min, int max)> Najdi(IReadOnlyList<PopisEditoru> editory)
    {
        var r = new List<(int, int)>();
        for (int i = 0; i < editory.Count; i++)
        {
            var e = editory[i]; if (e.Druh is not (DruhEditoru.Cele or DruhEditoru.Desetinne)) continue;
            var m = _min.Match(e.Parametr.Id); if (!m.Success) continue;
            string dvojce = m.Groups["a"].Value + "Max" + m.Groups["b"].Value;
            int j = -1; for (int k = 0; k < editory.Count; k++) if (editory[k].Parametr.Id == dvojce) { j = k; break; }
            if (j < 0 || editory[j].Druh is not (DruhEditoru.Cele or DruhEditoru.Desetinne)) continue;
            r.Add((i, j));
        }
        return r;
    }

    /// <summary>Popisek řádku Rozsah: popisek minima s „Min“ nahrazeným „Min/Max“.</summary>
    public static string PopisekRozsahu(PopisEditoru min) => _min.Replace(min.Popisek, "${a}Min/Max${b}");

    /// <summary>JSON pole s přesně dvěma čísly → [X, Y].</summary>
    public static bool JeDvojiceCisel(string json, out double x, out double y)
    {
        x = y = 0;
        try
        {
            using var d = JsonDocument.Parse(json);
            var r = d.RootElement;
            if (r.ValueKind != JsonValueKind.Array || r.GetArrayLength() != 2) return false;
            if (r[0].ValueKind != JsonValueKind.Number || r[1].ValueKind != JsonValueKind.Number) return false;
            x = r[0].GetDouble(); y = r[1].GetDouble(); return true;
        }
        catch (JsonException) { return false; }
    }

    public static string DvojiceNaJson(double x, double y) =>
        "[" + x.ToString("R", System.Globalization.CultureInfo.InvariantCulture) + "," + y.ToString("R", System.Globalization.CultureInfo.InvariantCulture) + "]";
}
