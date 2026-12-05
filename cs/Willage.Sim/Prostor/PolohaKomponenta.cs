using Willage.Sim.Entity;

namespace Willage.Sim.Prostor;

/// <summary>
/// Modul <c>pohyb</c> (zatím jen poloha): vodorovné souřadnice v metrech a výška terénu pod entitou.
/// <see cref="VyskaM"/> nastavuje <see cref="Willage.Sim.Systemy.ProstorSystem"/> z terénu světa.
/// </summary>
public struct PolohaKomponenta : IKomponenta
{
    public double X;
    public double Z;
    public double VyskaM;

    /// <summary>Založí polohu; <see cref="VyskaM"/> je 0, doplní systém prostoru.</summary>
    public PolohaKomponenta(double x, double z)
    {
        X = x;
        Z = z;
        VyskaM = 0;
    }
}