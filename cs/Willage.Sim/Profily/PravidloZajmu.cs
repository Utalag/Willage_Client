using Willage.Sim.Entity.Komponenty;

namespace Willage.Sim.Profily;

/// <summary>Pravidlo seznamu zájmu: skóre = síla potřeby × <see cref="Hodnota"/> × faktor vzdálenosti.</summary>
public sealed record PravidloZajmu(string Cinnost, DruhPotreby Potreba, string Cil, double Hodnota, bool Kratka);