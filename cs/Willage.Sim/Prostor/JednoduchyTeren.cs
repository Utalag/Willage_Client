namespace Willage.Sim.Prostor;

/// <summary>Rovina: konstantní výška, materiál a volitelně moře všude.</summary>
public sealed class JednoduchyTeren : ITerenniPovrch
{
    readonly double _vyskaM;
    readonly byte _material;
    readonly bool _jeMore;

    public bool ObsahujeMore => _jeMore;

    public JednoduchyTeren(double vyskaM = 0, byte material = 1, bool jeMore = false)
    {
        _vyskaM = vyskaM;
        _material = material;
        _jeMore = jeMore;
    }

    public BodPovrchu Bod(double x, double z)
    {
        OverSouradnice(x, z);
        return new BodPovrchu(_vyskaM, _material, _jeMore);
    }

    static void OverSouradnice(double x, double z)
    {
        if (!double.IsFinite(x)) throw new ArgumentOutOfRangeException(nameof(x), x, "souřadnice musí být konečné číslo");
        if (!double.IsFinite(z)) throw new ArgumentOutOfRangeException(nameof(z), z, "souřadnice musí být konečné číslo");
    }
}
