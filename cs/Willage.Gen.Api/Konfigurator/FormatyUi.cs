using System.Globalization;

namespace Willage.Gen.Api.Konfigurator;

/// <summary>Gen-UI 8: formátování čísel pro okno (mezera jako oddělovač tisíců, desetinná čárka); bez Godotu, testovatelné.</summary>
public static class FormatyUi
{
    static readonly CultureInfo _cs = new("cs-CZ") { NumberFormat = { NumberGroupSeparator = " ", NumberDecimalSeparator = "," } };

    public static string Cislo(double v, int desetin = 0) => v.ToString("N" + desetin, _cs);
    public static string Procento(double podil, int desetin = 1) => (podil * 100).ToString("N" + desetin, _cs) + " %";
}
