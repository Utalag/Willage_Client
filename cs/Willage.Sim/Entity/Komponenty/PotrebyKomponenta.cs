namespace Willage.Sim.Entity.Komponenty;

/// <summary>
/// Modul <c>potreby</c>: stavy na stupnici 0–100, <b>vyšší = naléhavější</b> (0 = bez potřeby). Každé nastavení ořízne hodnotu na 0–100;
/// NaN → <see cref="ArgumentOutOfRangeException"/>, ±∞ se ořízne. Mutovatelný <c>struct</c>: měnit přes <c>ref var p = ref sklad.Vezmi(id)</c>, ne přes kopii.
/// </summary>
public struct PotrebyKomponenta : IKomponenta
{
    public const float Min = 0f;
    public const float Max = 100f;

    float _hlad, _zizen, _unava, _stres;

    public float Hlad { readonly get => _hlad; set => _hlad = Orez(value); }
    public float Zizen { readonly get => _zizen; set => _zizen = Orez(value); }
    public float Unava { readonly get => _unava; set => _unava = Orez(value); }
    public float Stres { readonly get => _stres; set => _stres = Orez(value); }

    public readonly float Hodnota(DruhPotreby druh) => druh switch
    {
        DruhPotreby.Hlad => _hlad,
        DruhPotreby.Zizen => _zizen,
        DruhPotreby.Unava => _unava,
        DruhPotreby.Stres => _stres,
        _ => throw new ArgumentOutOfRangeException(nameof(druh), druh, null),
    };

    public void Nastav(DruhPotreby druh, float hodnota)
    {
        switch (druh)
        {
            case DruhPotreby.Hlad: Hlad = hodnota; break;
            case DruhPotreby.Zizen: Zizen = hodnota; break;
            case DruhPotreby.Unava: Unava = hodnota; break;
            case DruhPotreby.Stres: Stres = hodnota; break;
            default: throw new ArgumentOutOfRangeException(nameof(druh), druh, null);
        }
    }

    /// <summary>Přičte <paramref name="zmena"/> (záporná snižuje) a ořízne na 0–100.</summary>
    public void Zmen(DruhPotreby druh, float zmena) => Nastav(druh, Hodnota(druh) + zmena);

    public static float Orez(float hodnota)
    {
        if (float.IsNaN(hodnota)) throw new ArgumentOutOfRangeException(nameof(hodnota), "hodnota potřeby nesmí být NaN");
        return Math.Clamp(hodnota, Min, Max);
    }
}
