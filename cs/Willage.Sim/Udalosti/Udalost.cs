using Willage.Sim.Entity;
using Willage.Sim.Jadro;

namespace Willage.Sim.Udalosti;

/// <summary>Základ události: kdy (tik vydání), kdo ji způsobil a koho se týká (obojí volitelné).</summary>
public abstract record Udalost(Tick Kdy, EntitaId? Zdroj, EntitaId? Cil);
