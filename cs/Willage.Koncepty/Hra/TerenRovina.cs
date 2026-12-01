namespace Willage.Koncepty.Hra;

/// <summary>Jedna vrstva, rovná plocha konstantní výšky. Výchozí rozměr jsou dva bloky 128 m (256 × 256 m).</summary>
public sealed class TerenRovina : ITeren
{
    public const float BlokM = 128f;
    public const float VychoziStranaM = BlokM * 2f;

    public float SirkaM { get; }
    public float DelkaM { get; }
    public float X0 { get; }
    public float Z0 { get; }

    /// <summary>Konstantní výška povrchu (Y v metrech).</summary>
    public float VyskaM { get; }

    public TerenRovina(float sirkaM = VychoziStranaM, float delkaM = VychoziStranaM, float vyskaM = 0f, float x0 = 0f, float z0 = 0f)
    {
        if (sirkaM <= 0 || delkaM <= 0) throw new ArgumentOutOfRangeException(nameof(sirkaM), "rozměry plochy musí být kladné");
        SirkaM = sirkaM;
        DelkaM = delkaM;
        VyskaM = vyskaM;
        X0 = x0;
        Z0 = z0;
    }

    public float StredX => X0 + SirkaM * 0.5f;
    public float StredZ => Z0 + DelkaM * 0.5f;

    public float VyskaV(float x, float z) => VyskaM;

    public bool JeNaPlose(float x, float z) =>
        x >= X0 && x <= X0 + SirkaM && z >= Z0 && z <= Z0 + DelkaM;
}
