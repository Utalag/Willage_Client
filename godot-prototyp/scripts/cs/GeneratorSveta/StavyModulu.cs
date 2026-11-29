using WillagePrototyp.Ui;
using Godot;

namespace WillagePrototyp.OknoGeneratoru;

/// <summary>G-5: texty a barvy stavu modulu (StavModuluDto jako text ze signálů jádra) – sdílí SeznamModulu a RetezPrepoctu.</summary>
public static class StavyModulu
{
    public static string Text(string stav) => stav switch
    {
        "Spocitano" => "spočteno",
        "ZPameti" => "z paměti",
        "Ceka" => "čeká",
        "Zastupny" => "nehotový",
        "Bezi" => "počítá…",
        _ => stav,
    };

    public static Color Barva(string stav) => stav switch
    {
        "Spocitano" => new Color(0.55f, 0.95f, 0.55f),
        "ZPameti" => new Color(0.6f, 0.8f, 1f),
        "Ceka" => new Color(1f, 0.85f, 0.4f),
        "Zastupny" => new Color(0.6f, 0.6f, 0.65f),
        "Bezi" => new Color(1f, 1f, 1f),
        _ => new Color(0.8f, 0.8f, 0.8f),
    };

    /// <summary>Gen-UI 8: barva tečky stavu v seznamu modulů (zelená spočteno, modrá z paměti, žlutá čeká, červená zástupný, bílá počítá).</summary>
    public static Color BarvaTecky(string stav) => stav switch
    {
        "Spocitano" => new Color(0.35f, 0.9f, 0.4f),
        "ZPameti" => new Color(0.35f, 0.7f, 1f),
        "Ceka" => new Color(1f, 0.82f, 0.3f),
        "Zastupny" => new Color(0.95f, 0.38f, 0.35f),
        "Bezi" => new Color(1f, 1f, 1f),
        _ => new Color(0.6f, 0.6f, 0.6f),
    };
}
