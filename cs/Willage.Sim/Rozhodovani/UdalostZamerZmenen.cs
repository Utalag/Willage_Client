using Willage.Sim.Entity;
using Willage.Sim.Jadro;
using Willage.Sim.Udalosti;

namespace Willage.Sim.Rozhodovani;

/// <summary>Důvod změny záměru (pro událost a ladění).</summary>
public enum ZduvodZmeny { Skore, Prilezitost, NavratKOdlozenemu, Hotovo, NeplatnyCil }

/// <summary>Entita změnila činnost nebo cíl záměru. Cíl záměru je v <see cref="Udalost.Cil"/> základu.</summary>
public sealed record UdalostZamerZmenen(Tick Kdy, EntitaId Entita, string Stara, string Nova, EntitaId CilZameru, ZduvodZmeny Zduvodneni)
    : Udalost(Kdy, Entita, CilZameru.JePlatne ? CilZameru : null);