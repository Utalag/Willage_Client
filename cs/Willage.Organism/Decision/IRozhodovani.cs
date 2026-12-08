using Willage.Organism.Movement;
using Willage.Organism.Needs;
using Willage.Organism.Perception;
using Willage.Organism.Preferences;
using Willage.Organism.Schedule;

namespace Willage.Organism.Decision;

/// <summary>
/// Veřejné rozhraní modulu <c>rozhodovani</c> (M06): z potřeb a situace vybere záměr (jedna <c>Action</c> — kontrakt odsouhlasený Janem).
/// Vstupy jsou potřeby (povinné), vnímání a pohyb (volitelné); kandidáty na akci dodává svět.
/// </summary>
public interface IRozhodovani : IOrganismModule
{
    /// <summary>Definice rozhodování druhu.</summary>
    SpeciesDecision Species { get; }
    /// <summary>Potřeby téhož jedince (povinná závislost).</summary>
    IPotreby Needs { get; }
    /// <summary>Vnímání téhož jedince, pokud je v sadě; bez něj modul nevidí hrozby.</summary>
    IPerception? Perception { get; }
    /// <summary>Pohyb téhož jedince, pokud je v sadě; bez něj se vzdálenost k cíli nepočítá (faktor 1).</summary>
    IMovement? Movement { get; }
    /// <summary>Preference téhož jedince, pokud jsou v sadě; rozhodování je jen čte (R-2026-12-05-10).</summary>
    IPreference? Preferences { get; }
    /// <summary>Rozvrh téhož jedince, pokud je v sadě; mimo okno bdělosti se hodnota činnosti snižuje.</summary>
    IRozvrh? Schedule { get; }
    /// <summary>Aktuální záměr; null, pokud jedinec nic nedělá.</summary>
    ActionState? CurrentAction { get; }
    /// <summary>Odložený hlavní záměr, ke kterému se jedinec vrátí po krátké činnosti; null, pokud žádný není.</summary>
    ActionState? DeferredAction { get; }
    /// <summary>Poslední tik rozhodnutí.</summary>
    long LastDecisionTick { get; }
    /// <summary>Ohodnotí kandidáty z dotazu na svět (bez změny stavu).</summary>
    /// <param name="tick">Aktuální tik.</param>
    /// <param name="options">Kandidáti ze světa.</param>
    IReadOnlyList<ActionCandidate> Evaluate(long tick, IReadOnlyList<ActionOption> options);
    /// <summary>Vybere záměr s ohledem na závazek a hysterezi.</summary>
    /// <param name="tick">Aktuální tik.</param>
    /// <param name="options">Kandidáti ze světa.</param>
    void Decide(long tick, IReadOnlyList<ActionOption> options);
    /// <summary>Ukončí aktuální záměr; odložený hlavní záměr se případně vrátí.</summary>
    /// <param name="tick">Aktuální tik.</param>
    void CompleteCurrent(long tick);
    /// <summary>Zruší aktuální záměr bez návratu k odloženému.</summary>
    /// <param name="tick">Aktuální tik.</param>
    void CancelCurrent(long tick);
    /// <summary>Aktualizuje polohu cíle aktuálního záměru (pohyblivý cíl).</summary>
    /// <param name="tick">Aktuální tik.</param>
    /// <param name="target">Nová poloha cíle.</param>
    void UpdateTarget(long tick, ActivityTarget target);
}
