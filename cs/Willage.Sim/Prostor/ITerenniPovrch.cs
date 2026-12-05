namespace Willage.Sim.Prostor;

/// <summary>
/// Úzké čtení terénu ve simulaci (x, z v metrech vodorovně; výška v metrech).
/// Implementace v <see cref="JednoduchyTeren"/>, <see cref="FunkcniTeren"/> nebo adaptér v <c>Willage.Sim.Gen</c>.
/// </summary>
public interface ITerenniPovrch
{
    /// <summary>Povrch v bodě (x, z).</summary>
    BodPovrchu Bod(double x, double z);

    /// <summary>Výška povrchu v metrech.</summary>
    double VyskaV(double x, double z) => Bod(x, z).VyskaM;

    /// <summary>Průchodnost: zatím jen „není moře“; sklon přijde později.</summary>
    bool JePruchodne(double x, double z) => !Bod(x, z).JeMore;
}
