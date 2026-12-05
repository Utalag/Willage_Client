using Willage.Sim.Entity;

namespace Willage.Sim.Rozhodovani;

/// <summary>
/// Protějšek v okolí entity, vyhodnocený <b>jednou</b> za přepočet (vztah podle seznamů, vzdálenost, druh a role):
/// pravidla zájmu a hrozba pak jen čtou hotové hodnoty a neprocházejí seznamy znovu pro každé pravidlo.
/// </summary>
public readonly record struct Soused(EntitaId Id, Vztah Vztah, string Druh, string Role, double VzdalenostM);
