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
        if (!double.IsFinite(x) || !double.IsFinite(z))
            throw new ArgumentOutOfRangeException();
        return _funkce(x, z);
    }
}