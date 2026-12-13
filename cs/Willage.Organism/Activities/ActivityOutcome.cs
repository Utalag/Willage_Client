using Willage.Organism.Needs;

namespace Willage.Organism.Activities;

/// <summary>
/// Výsledek provádění záměru, hodnota klíče <c>action_outcome</c> z M06.S2.
/// <see cref="Caught"/> patří lovu řezu 4; v řezu 3 se nikdy nenastavuje,
/// enum se ale nedefinuje ořezaně.
/// </summary>
public enum ActivityOutcome
{
    /// <summary>Žádné provádění neběží ani neskončilo.</summary>
    None,
    /// <summary>Provádění běží.</summary>
    InProgress,
    /// <summary>Workflow doběhlo do koncového kroku.</summary>
    Completed,
    /// <summary>
    /// Záměr se změnil uvnitř kroku provádění: posun workflow
    /// (<see cref="Willage.Organism.Decision.IDecision.TryAdvanceWorkflow"/>) vrátil false.
    /// Přerušení vrstvou L1/L2 nebo událostí mezi kroky se takto nehlásí: rozhodování
    /// záměr přepíše před krokem (pořadí tiku, plán řezu 3 sekce 5.1) a krok rovnou
    /// převezme nový záměr s novým pořadovým číslem. Přerušení zaznamenává log
    /// rozhodování (IntentInterrupted a přechod ven).
    /// </summary>
    Interrupted,
    /// <summary>Provádění selhalo (neznámá nebo neprováděná činnost, ztráta cíle).</summary>
    Failed,
    /// <summary>Kořist ulovena (řez 4).</summary>
    Caught,
}

/// <summary>
/// Výsledek jednoho kroku <see cref="IActivities.StepActivity"/>. Postup
/// <see cref="Progress"/> je jen návratová hodnota, není součástí logu ani hashe
/// determinismu; vždy 0 až 1, nikdy NaN (plán řezu 3 sekce 4.1).
/// </summary>
/// <param name="Outcome">Výsledek kroku.</param>
/// <param name="ActivityId">Činnost krokovaného záměru; null bez záměru.</param>
/// <param name="WorkflowId">Workflow krokovaného záměru; null bez záměru.</param>
/// <param name="WorkflowStep">Krok workflow po kroku provádění; null bez záměru.</param>
/// <param name="ElapsedTicks">Uplynulé tiky provádění záměru (klíč action_elapsed_ticks).</param>
/// <param name="Progress">Postup 0 až 1 podle vzorců plánu řezu 3 sekce 4.1.</param>
public readonly record struct ActivityStepResult(
    ActivityOutcome Outcome,
    string? ActivityId,
    string? WorkflowId,
    string? WorkflowStep,
    long ElapsedTicks,
    double Progress);

/// <summary>
/// Postup běžící činnosti (M06.OP.GetProgress). <see cref="Fraction"/> je jen
/// návratová hodnota mimo log a hash; vždy 0 až 1, nikdy NaN.
/// </summary>
/// <param name="ActivityId">Činnost běžícího záměru.</param>
/// <param name="WorkflowId">Workflow běžícího záměru.</param>
/// <param name="WorkflowStep">Aktuální krok workflow.</param>
/// <param name="ElapsedTicks">Uplynulé tiky provádění záměru.</param>
/// <param name="PlannedTicks">Plánovaná délka záměru v ticích; 0 bez plánovaného konce.</param>
/// <param name="Arrived">Dorazil jedinec k cíli (klíč action_arrived)?</param>
/// <param name="Fraction">Postup 0 až 1 podle vzorců plánu řezu 3 sekce 4.1.</param>
public readonly record struct ActivityProgress(
    string ActivityId,
    string WorkflowId,
    string WorkflowStep,
    long ElapsedTicks,
    long PlannedTicks,
    bool Arrived,
    double Fraction);

/// <summary>
/// Uložený stav provádění modulu <c>cinnosti</c>: klíče z M06.S2
/// (<c>action_outcome</c>, <c>action_arrived</c>, <c>action_elapsed_ticks</c>,
/// <c>chase_started_tick</c>) a klíč <c>stalk_started_tick</c> řezu 4, plus
/// vnitřní účetnictví idempotence kroku. <see cref="LastStepTick"/> a
/// <see cref="SteppedIntentSequence"/> nejsou klíče specifikace a do
/// OwnedValues se nedeklarují, do uloženého stavu ale patří, jinak obnovení
/// uprostřed tiku zdvojí účinek (plán řezu 3 sekce 4.3). Výchozí hodnota
/// tiků lovu je minus 1 (hon ani plížení neběží); modul stav nikdy neskládá
/// přes default, počáteční stav a reset se skládají konstruktorem.
/// </summary>
/// <param name="Outcome">Klíč action_outcome.</param>
/// <param name="Arrived">Klíč action_arrived.</param>
/// <param name="ElapsedTicks">Klíč action_elapsed_ticks.</param>
/// <param name="LastStepTick">Poslední krokovaný tik; vnitřní účetnictví.</param>
/// <param name="SteppedIntentSequence">Pořadové číslo naposledy krokovaného záměru; 0 žádné.</param>
/// <param name="StartFatigueStage">
/// Stupeň únavy na začátku provádění krokovaného záměru; Rest se dokončí až zlepšením
/// proti němu (oprava B1 auditu 3A). Vnitřní účetnictví, ne klíč specifikace.
/// </param>
/// <param name="ChaseStartedTick">Klíč chase_started_tick: tik začátku výpadu nebo stíhání, minus 1 když hon neběží.</param>
/// <param name="StalkStartedTick">Klíč stalk_started_tick: tik prvního vstupu do pásma Sneak během plížení,
/// minus 1 před ním a mimo plížení; návrat kořisti do pásma Walk ho nenuluje (audit 4A, bod A).</param>
public readonly record struct ActivitiesState(
    ActivityOutcome Outcome,
    bool Arrived,
    long ElapsedTicks,
    long LastStepTick,
    long SteppedIntentSequence,
    FatigueStage StartFatigueStage = FatigueStage.Rested,
    long ChaseStartedTick = -1,
    long StalkStartedTick = -1);
