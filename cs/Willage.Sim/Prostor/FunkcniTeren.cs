namespace Willage.Sim.Prostor;

/// <summary>Terén z funkce (x, z) → <see cref="BodPovrchu"/>; hlavně pro testy.</summary>
public sealed class FunkcniTeren : ITerenniPovrch
{
    readonly Func<double, double, BodPovrchu> _funkce;

    public FunkcniTeren(Func<double, double, BodPovrchu> funkce)
    {
        ArgumentNullException.ThrowIfNull(funkce);
        _funkce = funkce;
    }

    public BodPovrchu Bod(double x, double z)
    {
        if (!double.IsFinite(x)) throw new ArgumentOutOfRangeException(nameof(x), x, "souřadnice musí být konečné číslo");
        if (!double.IsFinite(z)) throw new ArgumentOutOfRangeException(nameof(z), z, "souřadnice musí být konečné číslo");
        return _funkce(x, z);
    }
}
