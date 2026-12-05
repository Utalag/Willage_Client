namespace Willage.Sim.Udalosti;

/// <summary>
/// Sběrnice událostí s odloženým doručením: událost vydaná v tiku N je vidět v <see cref="ProTentoTik"/> až v tiku N + 1.
/// Výsledek tak nezávisí na pořadí systémů v tiku. <see cref="Posun"/> volá <c>SvetSimulace.Tik()</c> jako první krok.
/// Není vláknově bezpečná.
/// </summary>
public sealed class SberniceUdalosti
{
    List<Udalost> _cekajici = new();
    List<Udalost> _predane = new();

    /// <summary>Události vydané v předchozím tiku, v pořadí vydání. Platné do příštího <see cref="Posun"/>.</summary>
    public IReadOnlyList<Udalost> ProTentoTik => _predane;

    /// <summary>Vydané a dosud nepředané události.</summary>
    public int Cekajici => _cekajici.Count;

    public void Vydej(Udalost udalost)
    {
        ArgumentNullException.ThrowIfNull(udalost);
        _cekajici.Add(udalost);
    }

    /// <summary>Čekající události se stanou <see cref="ProTentoTik"/>; dosavadní předané se zahodí.</summary>
    public void Posun()
    {
        (_predane, _cekajici) = (_cekajici, _predane);
        _cekajici.Clear();
    }

    /// <summary>Události daného typu z <see cref="ProTentoTik"/> (líné; nepoužívat po příštím <see cref="Posun"/>).</summary>
    public IEnumerable<T> Vyber<T>() where T : Udalost => _predane.OfType<T>();
}
