using Willage.Organism.Movement;
using Willage.Organism.Needs;
using Willage.Organism.Perception;

namespace Willage.Organism.Decision;

/// <summary>
/// Veřejné rozhraní modulu <c>rozhodovani</c> (M06): kostra rozhodování ve třech
/// vrstvách, kadence s okamžitým přepočtem, záznam rozhodnutí a log. Kandidáty
/// sestavuje M06 z katalogu, potřeb, spouštěčů a vnímání (OPEN.64) a hodnotí
/// utilitou s odečtenou cenou (OPEN.15).
/// </summary>
public interface IDecision : IOrganismModule
{
    /// <summary>Potřeby téhož jedince (povinná závislost potreby).</summary>
    IPotreby Needs { get; }
    /// <summary>Vnímání téhož jedince; null bez modulu vnimani, pak vrstva L1 nikdy nenastane.</summary>
    IPerception? Perception { get; }
    /// <summary>Pohyb téhož jedince; null bez modulu pohyb, pak je faktor vzdálenosti pracovní hodnota 1.</summary>
    IMovement? Movement { get; }
    /// <summary>Id entity pro záznamy logu.</summary>
    string EntityId { get; }
    /// <summary>Parametry modulu jako data.</summary>
    DecisionParameters Parameters { get; }
    /// <summary>Sink logu rozhodování.</summary>
    IDecisionLogSink LogSink { get; }

    /// <summary>
    /// Tik kostry: v kadenci rozhodování provede rozhodnutí a vrátí true, jinak false.
    /// Okamžitý přepočet při události jde přes <see cref="NotifyEvent"/>.
    /// </summary>
    /// <param name="tick">Aktuální tik; nesmí běžet zpět.</param>
    bool Update(long tick);

    /// <summary>
    /// M06.OP.SelectIntent: vybere záměr podle vrstev L1, L2 a L3, zaznamená rozhodnutí
    /// do trace i logu a vrátí běžící záměr. Žádný kandidát znamená fallback Idle.
    /// </summary>
    /// <param name="tick">Aktuální tik; nesmí běžet zpět.</param>
    /// <param name="reason">Důvod přepočtu pro záznam rozhodnutí.</param>
    IntentState? SelectIntent(long tick, RecalculationReason reason = RecalculationReason.Cadence);

    /// <summary>
    /// M06.OP.EvaluateCandidates: sestaví kandidáty vrstvy L3 z katalogu, potřeb,
    /// spouštěčů a vnímání, zkontroluje přípustnost, spočítá skóre a označí vítěze
    /// podle prahu proti Idle, závazku a hystereze do předaného bufferu; nemění
    /// stav rozhodnutí. Bez alokací; kandidáti nad kapacitu bufferu se nezapíšou
    /// a počítají se jako zahození v záznamu rozhodnutí přes SelectIntent.
    /// </summary>
    /// <param name="tick">Aktuální tik (pauza po honu a závazek).</param>
    /// <param name="destination">Buffer voleb; kapacita 16 dává 15 běžných kandidátů plus Idle.</param>
    /// <returns>Počet zapsaných voleb včetně případného Idle.</returns>
    int EvaluateCandidates(long tick, Span<IntentOption> destination);

    /// <summary>M06.OP.CheckLayers: platná vrstva a vynucený záměr; nemění stav.</summary>
    /// <param name="tick">Aktuální tik.</param>
    LayerCheck CheckLayers(long tick);

    /// <summary>M06.OP.GetCurrentIntent: aktuální záměr, nebo null bez záměru.</summary>
    /// <param name="tick">Aktuální tik.</param>
    IntentState? GetCurrentIntent(long tick);

    /// <summary>M06.OP.GetDecisionTrace: poslední záznam rozhodnutí, nebo null bez rozhodnutí.</summary>
    /// <param name="tick">Aktuální tik.</param>
    DecisionTrace? GetDecisionTrace(long tick);

    /// <summary>
    /// M06.OP.CompleteIntent: aktuální záměr doběhl; obnoví odložený záměr, když existuje,
    /// jinak žádný záměr. Nové rozhodnutí po dokončení dělá volající přes kadenci nebo událost.
    /// </summary>
    /// <param name="tick">Aktuální tik; nesmí běžet zpět.</param>
    IntentState? CompleteIntent(long tick);

    /// <summary>M06.OP.CancelIntent: zruší aktuální záměr; odložený záměr se nevrací.</summary>
    /// <param name="tick">Aktuální tik; nesmí běžet zpět.</param>
    void CancelIntent(long tick);

    /// <summary>M06.OP.UpdateTarget: aktualizuje cíl záměru; typ cíle se nesmí změnit. U cíle Bod bez id zdroje se id zdroje běžícího záměru zachová.</summary>
    /// <param name="tick">Aktuální tik; nesmí běžet zpět.</param>
    /// <param name="target">Nový cíl stejného typu.</param>
    void UpdateTarget(long tick, IntentTarget target);

    /// <summary>
    /// Událost pro okamžitý přepočet v témže tiku (OPEN.17): Detected, začátek boje,
    /// ztráta cíle, dokončení nebo selhání workflow. Držený lov (po prvním posunu
    /// kroku WF.Hunt) události Detected, CombatStarted a TargetLost cizího cíle
    /// nepřepočítají, nezasáhne-li vrstva L1 ani L2 (rozhodnutí Jana 13. 12. 2026).
    /// </summary>
    /// <param name="tick">Aktuální tik; nesmí běžet zpět.</param>
    /// <param name="kind">Druh události.</param>
    /// <param name="targetId">Id ztraceného cíle u ztráty cíle: id entity, u bodového cíle se zdrojem
    /// jeho <see cref="IntentTarget.ResourceId"/>; null ukončí běžící záměr bez porovnání. Jinak null.</param>
    /// <param name="completionReason">Důvod ukončení zapsaný do IntentCompleted; smí být jiný než
    /// None u <see cref="DecisionEventKind.WorkflowCompleted"/> a důvod neúspěchu lovu
    /// i u <see cref="DecisionEventKind.WorkflowFailed"/>, jinak ArgumentException.</param>
    void NotifyEvent(long tick, DecisionEventKind kind, string? targetId = null,
        CompletionReason completionReason = CompletionReason.None);

    /// <summary>
    /// Nastaví pauzu po honu do daného tiku (klíč hunt_pause_until_tick drží modul
    /// rozhodovani, rozhodnutí Jana 12. 12. 2026). Pauza platí, dokud je aktuální tik
    /// menší; v řezu 4 ji po vzdání honu volá modul cinnosti. Délka pauzy je
    /// PAR.M06.hunt_pause_s, nastavení pauzy vzdáním honu patří řezu 4.
    /// </summary>
    /// <param name="tick">Tik, do kterého pauza platí (výlučně).</param>
    void SetHuntPauseUntil(long tick);

    /// <summary>
    /// Posune krok běžícího workflow podle tabulky přechodů X8 a zapíše přechod do logu
    /// se společným pořadovým číslem záznamů. Krok workflow vlastní rozhodovani,
    /// posouvá ho provádění modulu cinnosti (řez 3A). Vrací false bez zápisu, když
    /// běžící záměr neodpovídá očekávání (jiné pořadové číslo záměru nebo jiný krok,
    /// např. po přerušení L1/L2 v témže tiku). Přechod, který v tabulce X8 není,
    /// je programová chyba: <see cref="ArgumentException"/>, nic se nezapíše.
    /// </summary>
    /// <param name="tick">Aktuální tik; nesmí běžet zpět.</param>
    /// <param name="expectedIntentSequence">Pořadové číslo záměru, který provádění krokuje.</param>
    /// <param name="expectedStep">Očekávaný aktuální krok workflow.</param>
    /// <param name="nextStep">Další krok workflow podle X8.</param>
    /// <param name="transitionId">Id přechodu z X8, např. TR.Rest.01.</param>
    /// <returns>True, když přechod proběhl a zapsal se do logu.</returns>
    bool TryAdvanceWorkflow(long tick, long expectedIntentSequence, string expectedStep,
        string nextStep, string transitionId);

    /// <summary>Uloží BehaviorState (klíče z M06.S2) k pozdějšímu obnovení.</summary>
    BehaviorState ExportState();

    /// <summary>
    /// Obnoví BehaviorState uložený přes <see cref="ExportState"/>. Záporné pořadové číslo
    /// záměru nebo neznámou vrstvu zvolení odmítne výjimkou, ne tiše opraví.
    /// </summary>
    /// <param name="state">Uložený stav.</param>
    void ImportState(in BehaviorState state);
}
