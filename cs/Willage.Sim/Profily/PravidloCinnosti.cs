using Willage.Sim.Entity.Komponenty;

namespace Willage.Sim.Profily;

/// <summary>Činnost bez cíle v profilu: skóre = <see cref="Zaklad"/> + <see cref="Vaha"/> × síla potřeby.</summary>
public sealed record PravidloCinnosti(string Cinnost, DruhPotreby? Potreba, double Zaklad, double Vaha, bool Kratka);