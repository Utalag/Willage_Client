using Willage.Sim.Entity;
using Willage.Sim.Jadro;
using Willage.Sim.Udalosti;

namespace Willage.Sim.Cinnosti;

/// <summary>Dostižení kořisti při lovu.</summary>
public sealed record UdalostLov(Tick Kdy, EntitaId Lovec, EntitaId Koris, VysledekLovu Vysledek)
    : Udalost(Kdy, Lovec, Koris);