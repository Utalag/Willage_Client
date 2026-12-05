using Willage.Sim.Entity;
using Willage.Sim.Jadro;
using Willage.Sim.Udalosti;

namespace Willage.Sim.Cinnosti;

/// <summary>Činnost skončila (úspěch, blokace nebo neplatný cíl).</summary>
public sealed record UdalostCinnostDokoncena(
    Tick Kdy, EntitaId Entita, string Cinnost, EntitaId CilCinnosti, VysledekCinnosti Vysledek)
    : Udalost(Kdy, Entita, CilCinnosti.JePlatne ? CilCinnosti : null);