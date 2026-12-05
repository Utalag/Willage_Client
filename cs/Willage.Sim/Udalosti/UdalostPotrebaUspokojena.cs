using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;

namespace Willage.Sim.Udalosti;

/// <summary>Potřeba příjemce (zároveň <c>Cil</c> základu) se má snížit o <c>Mnozstvi</c> bodů stupnice 0–100 (jídlo, pití, spánek, uklidnění).</summary>
public sealed record UdalostPotrebaUspokojena(Tick Kdy, EntitaId Prijemce, DruhPotreby Druh, float Mnozstvi) : Udalost(Kdy, null, Prijemce);
