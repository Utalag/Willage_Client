using System.Runtime.CompilerServices;

namespace Willage.Organism.Decision;

/// <summary>Záznam jednoho kandidáta v záznamu rozhodnutí; pole podle TRACEFIELD z X7.</summary>
public readonly record struct TraceCandidate
{
    /// <summary>Id činnosti kandidáta.</summary>
    public string ActivityId { get; init; }
    /// <summary>Cíl kandidáta.</summary>
    public IntentTarget Target { get; init; }
    /// <summary>Původ kandidáta.</summary>
    public CandidateOrigin Origin { get; init; }
    /// <summary>Spouštěč kandidáta.</summary>
    public TriggerKind Trigger { get; init; }
    /// <summary>Zdroj spouštěče.</summary>
    public string TriggerSource { get; init; }
    /// <summary>Výsledek přípustnosti.</summary>
    public bool Admissible { get; init; }
    /// <summary>Důvod vyřazení; prázdný význam má <see cref="RejectionReason.None"/>.</summary>
    public RejectionReason Rejection { get; init; }
    /// <summary>Síla potřeby 0 až 1: naléhavost krát důležitost z profilu druhu, oříznutá na 0 až 1.</summary>
    public double NeedStrength { get; init; }
    /// <summary>Hodnota cíle.</summary>
    public double TargetValue { get; init; }
    /// <summary>Faktor vzdálenosti 1/(1+d/d½).</summary>
    public double DistanceFactor { get; init; }
    /// <summary>Cena v čase (složka ceny čas;únava;materiál).</summary>
    public double CostTime { get; init; }
    /// <summary>Cena v únavě.</summary>
    public double CostFatigue { get; init; }
    /// <summary>Cena v materiálu.</summary>
    public double CostMaterial { get; init; }
    /// <summary>Převodní váha ceny v čase z konfigurace (OPEN.15).</summary>
    public double CostWeightTime { get; init; }
    /// <summary>Převodní váha ceny v únavě z konfigurace (OPEN.15).</summary>
    public double CostWeightFatigue { get; init; }
    /// <summary>Převodní váha ceny v materiálu z konfigurace (OPEN.15).</summary>
    public double CostWeightMaterial { get; init; }
    /// <summary>Váha z M07 podle činnosti a cíle.</summary>
    public double Weight { get; init; }
    /// <summary>Násobiče: instinkt, bdělost, emoce.</summary>
    public double Multiplier { get; init; }
    /// <summary>Výsledné skóre.</summary>
    public double Score { get; init; }
    /// <summary>Zda kandidát zvítězil.</summary>
    public bool Selected { get; init; }
}

/// <summary>
/// Fixní buffer kandidátů záznamu rozhodnutí (kapacita 16, rozhodnutí Jana
/// 12. 12. 2026). Žádná alokace v tiku; kandidáti nad kapacitu se počítají
/// jako zahození, ne růst bufferu. Poslední slot je vyhrazený pro fallback Idle.
/// </summary>
[InlineArray(DecisionTrace.MaxCandidates)]
public struct TraceCandidateBuffer
{
    TraceCandidate _element0;
}

/// <summary>
/// Záznam jednoho rozhodnutí (KEY.rozhodovani.decision_trace, X7): tik, vrstva,
/// důvod přepočtu a kandidáti se složkami skóre. Poslední rozhodnutí drží modul;
/// retence historie je OPEN.61.
/// </summary>
public readonly record struct DecisionTrace
{
    /// <summary>
    /// Kapacita fixního bufferu kandidátů v záznamu (rozhodnutí Jana 12. 12. 2026):
    /// 16 celkem, nejvýše 15 běžných kandidátů plus vyhrazený slot pro fallback Idle.
    /// </summary>
    public const int MaxCandidates = 16;

    /// <summary>Tik rozhodnutí; -1 znamená žádné rozhodnutí.</summary>
    public long Tick { get; init; }
    /// <summary>Vrstva rozhodnutí.</summary>
    public DecisionLayer Layer { get; init; }
    /// <summary>Důvod přepočtu (kadence, nebo událost).</summary>
    public RecalculationReason Reason { get; init; }
    /// <summary>Id entity, které rozhodnutí patří.</summary>
    public string EntityId { get; init; }
    /// <summary>Id zvolené činnosti; prázdné, když se záměr nezměnil.</summary>
    public string SelectedActivityId { get; init; }
    /// <summary>Počet kandidátů v bufferu.</summary>
    public int CandidateCount { get; init; }
    /// <summary>Počet kandidátů zahozených nad kapacitu bufferu.</summary>
    public int DroppedCandidates { get; init; }
    /// <summary>Fixní buffer kandidátů; platných je prvních <see cref="CandidateCount"/>.</summary>
    public TraceCandidateBuffer Candidates { get; init; }

    /// <summary>Žádné rozhodnutí.</summary>
    public static DecisionTrace None => new() { Tick = -1, EntityId = "", SelectedActivityId = "" };

    /// <summary>Je v záznamu rozhodnutí?</summary>
    public bool HasDecision => Tick >= 0;

    /// <summary>Kandidát na indexu v bufferu.</summary>
    /// <param name="index">Index 0 až <see cref="CandidateCount"/>−1.</param>
    public TraceCandidate GetCandidate(int index)
    {
        if ((uint)index >= (uint)CandidateCount)
            throw new ArgumentOutOfRangeException(nameof(index), index, "Index kandidáta mimo záznam rozhodnutí.");
        return Candidates[index];
    }
}

/// <summary>
/// BehaviorState: stav běžícího záměru a workflow tvořený klíči z M06.S2, které
/// používají řezy 1 a 2. Slouží k uložení a obnovení stavu modulu; klíče provádění
/// činností patří řezu 3 a 4 a tady nejsou.
/// </summary>
public readonly record struct BehaviorState
{
    /// <summary>KEY.rozhodovani.current_action: id činnosti, prázdné když žádný záměr.</summary>
    public string CurrentAction { get; init; }
    /// <summary>KEY.rozhodovani.current_target: cíl záměru.</summary>
    public IntentTarget CurrentTarget { get; init; }
    /// <summary>KEY.rozhodovani.score_at_selection: skóre uložené při zvolení.</summary>
    public double ScoreAtSelection { get; init; }
    /// <summary>KEY.rozhodovani.action_started_tick: tik zvolení záměru.</summary>
    public long ActionStartedTick { get; init; }
    /// <summary>KEY.rozhodovani.planned_ticks: plánovaná délka, 0 je bez plánovaného konce.</summary>
    public int PlannedTicks { get; init; }
    /// <summary>KEY.rozhodovani.action_interruptible: lze záměr přerušit?</summary>
    public bool ActionInterruptible { get; init; }
    /// <summary>KEY.rozhodovani.deferred_action: id činnosti odloženého záměru, prázdné když žádný.</summary>
    public string DeferredAction { get; init; }
    /// <summary>KEY.rozhodovani.deferred_target: cíl odloženého záměru.</summary>
    public IntentTarget DeferredTarget { get; init; }
    /// <summary>KEY.rozhodovani.deferred_score: skóre odloženého záměru.</summary>
    public double DeferredScore { get; init; }
    /// <summary>KEY.rozhodovani.last_decision_tick: tik posledního rozhodnutí.</summary>
    public long LastDecisionTick { get; init; }
    /// <summary>KEY.rozhodovani.decision_trace: poslední rozhodnutí a jeho důvody.</summary>
    public DecisionTrace DecisionTrace { get; init; }
    /// <summary>KEY.rozhodovani.workflow_step: id aktuálního kroku workflow.</summary>
    public string WorkflowStep { get; init; }
    /// <summary>KEY.rozhodovani.current_workflow: id běžícího workflow, prázdné když žádné.</summary>
    public string CurrentWorkflow { get; init; }
    /// <summary>
    /// Klíč hunt_pause_until_tick: tik, do kterého platí pauza po honu (výlučně);
    /// -1 znamená, že pauza neplatí. Ve specifikaci klíč vlastní cinnosti, drží ho
    /// modul rozhodovani podle rozhodnutí Jana 12. 12. 2026 (odchylka, plán řezu 2 sekce 9).
    /// </summary>
    public long HuntPauseUntilTick { get; init; }
    /// <summary>
    /// Poslední vydané pořadové číslo záměru (viz <see cref="IntentState.Sequence"/>).
    /// Vnitřní účetnictví řezu 3A, ne klíč specifikace; do OwnedValues se nedeklaruje.
    /// </summary>
    public long IntentSequence { get; init; }
    /// <summary>
    /// Vrstva, která zvolila běžící záměr; odlišuje vynucený Rest vrstvy L2 od běžného
    /// Restu L3 pro pravidlo držení (řez 3A). Vnitřní účetnictví, ne klíč specifikace.
    /// </summary>
    public DecisionLayer CurrentSelectionLayer { get; init; }

    /// <summary>Prázdný stav bez záměru a bez rozhodnutí.</summary>
    public static BehaviorState Empty => new()
    {
        CurrentAction = "",
        DeferredAction = "",
        WorkflowStep = "",
        CurrentWorkflow = "",
        DecisionTrace = DecisionTrace.None,
        LastDecisionTick = -1,
        HuntPauseUntilTick = -1,
    };
}

/// <summary>
/// Parametry modulu rozhodovani (M06.S5) jako data, ne konstanty v kódu modulu.
/// Pracovní hodnoty nejsou rozhodnutí Jana a kalibrují se po prvním scénáři.
/// </summary>
public sealed record DecisionParameters
{
    /// <summary>PAR.M06.decision_cadence_s: kadence rozhodování v sekundách; číslo pracovní, kadence rozhodnuta OPEN.17.</summary>
    public int DecisionCadenceSeconds { get; init; } = 1;
    /// <summary>Posun fáze kadence v ticích, aby se rozhodnutí rozkládala mezi entity.</summary>
    public int Phase { get; init; }
    /// <summary>PAR.M06.threat_urgency_floor: pracovní spodní síla potřeby Bezpečí při Detected.</summary>
    public double ThreatUrgencyFloor { get; init; } = 0.5;
    /// <summary>PAR.M06.no_need_strength: pracovní síla činnosti bez potřeby (OPEN.11).</summary>
    public double NoNeedStrength { get; init; } = 1.0;
    /// <summary>PAR.M06.no_movement_distance_factor: pracovní faktor vzdálenosti bez pohybu.</summary>
    public double NoMovementDistanceFactor { get; init; } = 1.0;
    /// <summary>PAR.M06.commitment_ticks: pracovní minimální doba závazku; uplatní se v řezu 2.</summary>
    public int CommitmentTicks { get; init; }
}
