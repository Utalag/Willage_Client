using Willage.Organism.Decision;
using Willage.Organism.Movement;
using Willage.Organism.Needs;
using Willage.Organism.Perception;

namespace Willage.Organism.Activities;

/// <summary>
/// Veřejné rozhraní modulu <c>cinnosti</c> (M06): vykoná záměr z modulu <c>rozhodovani</c> — pohyb k cíli, účinky na potřeby,
/// útěk do bezpečné vzdálenosti a vyhodnocení honu.
/// </summary>
public interface ICinnosti : IOrganismModule
{
    /// <summary>Definice provádění činností druhu.</summary>
    SpeciesActivities Species { get; }
    /// <summary>Rozhodování téhož jedince (povinná závislost).</summary>
    IRozhodovani Decision { get; }
    /// <summary>Pohyb téhož jedince, pokud je v sadě; bez něj se činnost provádí bez přesunu.</summary>
    IMovement? Movement { get; }
    /// <summary>Potřeby téhož jedince, pokud jsou v sadě.</summary>
    IPotreby? Needs { get; }
    /// <summary>Vnímání téhož jedince, pokud je v sadě.</summary>
    IPerception? Perception { get; }
    /// <summary>Výsledek poslední akce.</summary>
    ActionOutcome Outcome { get; }
    /// <summary>Postup aktuální akce; null, pokud žádná neběží.</summary>
    ActionProgress? Progress { get; }
    /// <summary>Do kdy platí pauza po neúspěchu honu.</summary>
    long HuntPauseUntilTick { get; }
    /// <summary>Platí v daném tiku pauza po neúspěchu honu?</summary>
    /// <param name="tick">Aktuální tik.</param>
    bool IsHuntPaused(long tick);
    /// <summary>Provede jeden tik aktuální akce.</summary>
    /// <param name="tick">Aktuální tik.</param>
    /// <param name="terrain">Terén pro krok pohybu; null = bez kroku pohybu (pohyb řídí volající).</param>
    void Step(long tick, ITerrainSurface? terrain = null);
    /// <summary>Vyhodnotí honičku z fyziky M05 (rychlosti a zásobník sprintu), bez náhody.</summary>
    /// <param name="tick">Aktuální tik.</param>
    /// <param name="distanceM">Vzdálenost lovce od kořisti (m).</param>
    /// <param name="hunterSpeedMS">Efektivní rychlost lovce (m/s).</param>
    /// <param name="preySpeedMS">Efektivní rychlost kořisti (m/s).</param>
    /// <param name="hunterSprintSecondsLeft">Zbývající sekundy sprintu lovce.</param>
    ChaseVerdict EvaluateChase(long tick, double distanceM, double hunterSpeedMS, double preySpeedMS, double hunterSprintSecondsLeft);
    /// <summary>Svět hlásí dostižení kořisti.</summary>
    /// <param name="tick">Aktuální tik.</param>
    void ReportChaseCaught(long tick);
    /// <summary>Svět hlásí neúspěch honu; následuje pauza.</summary>
    /// <param name="tick">Aktuální tik.</param>
    void ReportChaseFailed(long tick);
}
