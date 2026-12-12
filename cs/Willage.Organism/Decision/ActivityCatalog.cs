using Willage.Organism.Needs;

namespace Willage.Organism.Decision;

/// <summary>
/// Katalog činností rozsahu v1 jako data podle X5: definice s potřebou,
/// spouštěčem a jeho zdrojem (OPEN.66), workflow, typem cíle, druhem prostředku
/// a složkami ceny normalizovanými 0 až 1. Hodnoty složek ceny jsou pracovní.
/// Konkrétní organismus si z katalogu vybírá přes <see cref="DecisionConfiguration"/>;
/// mapování činnosti na workflow a počáteční krok podle X8 zůstává.
/// </summary>
public static class ActivityCatalog
{
    static readonly ActivityDefinition[] DefinitionsArray =
    {
        new(ActivityIds.Hunt, NeedId.Hunger, TriggerKind.Need, "NEED.Hunger", "WF.Hunt",
            TargetKind.Entity, targetEntityKind: WorldEntityKind.Prey, costTime: 0.5, costFatigue: 0.5),
        new(ActivityIds.Eat, NeedId.Hunger, TriggerKind.Need, "NEED.Hunger", "WF.Eat",
            TargetKind.Point, ResourceKind.Food, costTime: 0.2, costFatigue: 0.1, costMaterial: 0.3),
        new(ActivityIds.Drink, NeedId.Thirst, TriggerKind.Need, "NEED.Thirst", "WF.Drink",
            TargetKind.Point, ResourceKind.Water, costTime: 0.1, costFatigue: 0.05, costMaterial: 0.1),
        new(ActivityIds.Escape, NeedId.Safety, TriggerKind.Need, "NEED.Safety", "WF.Escape",
            TargetKind.Entity, costTime: 0.3, costFatigue: 0.5),
        // ACT.Rest má cost_fatigue = 0 (rozhodnutí Jana 12. 12. 2026): únavu řeší potřeba Fatigue.
        new(ActivityIds.Rest, NeedId.Fatigue, TriggerKind.Need, "NEED.Fatigue", "WF.Rest",
            TargetKind.Point, costTime: 0.4, costFatigue: 0),
        new(ActivityIds.Search, null, TriggerKind.Parent, "WF.Hunt", "WF.Hunt",
            TargetKind.Point, costTime: 0.4, costFatigue: 0.3),
        new(ActivityIds.Pursue, null, TriggerKind.Parent, "WF.Hunt", "WF.Hunt",
            TargetKind.Entity, targetEntityKind: WorldEntityKind.Prey, costTime: 0.3, costFatigue: 0.6),
        new(ActivityIds.Feed, NeedId.Hunger, TriggerKind.Need, "NEED.Hunger", "WF.Feed",
            TargetKind.Point, costTime: 0.3, costFatigue: 0.1, costMaterial: 0.3),
        new(ActivityIds.Fight, null, TriggerKind.Event, "M11.EV.CombatStarted", "WF.Fight",
            TargetKind.Entity, costTime: 0.3, costFatigue: 0.5),
        new(ActivityIds.Idle, null, TriggerKind.Fallback, "zadny pripustny kandidat", "WF.Idle",
            TargetKind.None),
    };

    /// <summary>Definice činností katalogu rozsahu v1.</summary>
    public static IReadOnlyList<ActivityDefinition> Definitions => DefinitionsArray;

    /// <summary>Definice činnosti katalogu; false pro neznámou činnost. Bez alokací.</summary>
    /// <param name="activityId">Id činnosti, např. ACT.Eat.</param>
    /// <param name="definition">Definice činnosti z katalogu.</param>
    public static bool TryGetDefinition(string activityId, out ActivityDefinition definition)
    {
        for (var i = 0; i < DefinitionsArray.Length; i++)
        {
            if (DefinitionsArray[i].ActivityId == activityId)
            {
                definition = DefinitionsArray[i];
                return true;
            }
        }
        definition = default;
        return false;
    }

    /// <summary>Definice činnosti katalogu; neznámá činnost je chyba volajícího.</summary>
    /// <param name="activityId">Id činnosti, např. ACT.Eat.</param>
    public static ActivityDefinition DefinitionFor(string activityId)
        => TryGetDefinition(activityId, out var definition)
            ? definition
            : throw new ArgumentException($"Neznámá činnost katalogu „{activityId}“.", nameof(activityId));

    /// <summary>Je činnost v katalogu rozsahu v1?</summary>
    /// <param name="activityId">Id činnosti, např. ACT.Eat.</param>
    public static bool IsKnown(string activityId) => TryGetDefinition(activityId, out _);

    /// <summary>Workflow činnosti podle X5; prázdné pro neznámou činnost.</summary>
    /// <param name="activityId">Id činnosti, např. ACT.Eat.</param>
    public static string WorkflowFor(string activityId)
        => TryGetDefinition(activityId, out var definition) ? definition.WorkflowId : "";

    static readonly WorkflowTransition[] TransitionsArray =
    {
        new("WF.Escape", "ST.Escape.Start", "ST.Escape.EvaluateThreat", "TR.Escape.01"),
        new("WF.Escape", "ST.Escape.EvaluateThreat", "ST.Escape.ChooseSafePoint", "TR.Escape.02"),
        new("WF.Escape", "ST.Escape.ChooseSafePoint", "ST.Escape.Running", "TR.Escape.03"),
        new("WF.Escape", "ST.Escape.Running", "ST.Escape.SafeReached", "TR.Escape.04"),
        new("WF.Rest", "ST.Rest.Start", "ST.Rest.FindPlace", "TR.Rest.01"),
        new("WF.Rest", "ST.Rest.FindPlace", "ST.Rest.LieDown", "TR.Rest.02"),
        new("WF.Rest", "ST.Rest.LieDown", "ST.Rest.Resting", "TR.Rest.03"),
        new("WF.Rest", "ST.Rest.Resting", "ST.Rest.WakeUp", "TR.Rest.04"),
        new("WF.Eat", "ST.Eat.Start", "ST.Eat.FindSource", "TR.Eat.01"),
        new("WF.Eat", "ST.Eat.FindSource", "ST.Eat.ChooseFood", "TR.Eat.02"),
        new("WF.Eat", "ST.Eat.ChooseFood", "ST.Eat.Eating", "TR.Eat.03"),
        new("WF.Eat", "ST.Eat.Eating", "ST.Eat.Done", "TR.Eat.04"),
        new("WF.Drink", "ST.Drink.Start", "ST.Drink.FindSource", "TR.Drink.01"),
        new("WF.Drink", "ST.Drink.FindSource", "ST.Drink.CheckSafety", "TR.Drink.02"),
        new("WF.Drink", "ST.Drink.CheckSafety", "ST.Drink.Drinking", "TR.Drink.03"),
        new("WF.Drink", "ST.Drink.Drinking", "ST.Drink.Done", "TR.Drink.04"),
        new("WF.Idle", "ST.Idle.Start", "ST.Idle.Waiting", "TR.Idle.01"),
    };

    static readonly System.Collections.ObjectModel.ReadOnlyCollection<WorkflowTransition> TransitionsView =
        Array.AsReadOnly(TransitionsArray);

    /// <summary>
    /// Tabulka přechodů workflow strany jelena podle X8 jako data (WF.Escape, WF.Rest,
    /// WF.Eat, WF.Drink, WF.Idle). Zdvojuje X8 vědomě; shodu hlídá kontrola shody
    /// diagramů a testy řezu 3. Pohled jen pro čtení, čtení nealokuje.
    /// </summary>
    public static IReadOnlyList<WorkflowTransition> WorkflowTransitions => TransitionsView;

    /// <summary>Je čtveřice řádkem tabulky přechodů X8? Bez alokací, indexovaný průchod polem.</summary>
    /// <param name="workflowId">Id workflow, např. WF.Rest.</param>
    /// <param name="fromStep">Krok, ze kterého se přechází.</param>
    /// <param name="toStep">Krok, do kterého se přechází.</param>
    /// <param name="transitionId">Id přechodu z X8, např. TR.Rest.01.</param>
    public static bool IsWorkflowTransition(string workflowId, string fromStep, string toStep, string transitionId)
    {
        for (var i = 0; i < TransitionsArray.Length; i++)
        {
            var t = TransitionsArray[i];
            if (t.WorkflowId == workflowId && t.FromStep == fromStep && t.ToStep == toStep
                && t.TransitionId == transitionId)
                return true;
        }
        return false;
    }

    /// <summary>Počáteční krok workflow podle X8; prázdné pro neznámé workflow.</summary>
    /// <param name="workflowId">Id workflow, např. WF.Escape.</param>
    public static string StartStepFor(string workflowId) => workflowId switch
    {
        "WF.Hunt" => "ST.Hunt.hlad",
        "WF.Eat" => "ST.Eat.Start",
        "WF.Drink" => "ST.Drink.Start",
        "WF.Escape" => "ST.Escape.Start",
        "WF.Rest" => "ST.Rest.Start",
        "WF.Feed" => "ST.Feed.Start",
        "WF.Fight" => "ST.Fight.Start",
        "WF.Idle" => "ST.Idle.Start",
        _ => "",
    };
}

/// <summary>
/// Řádek tabulky přechodů workflow podle X8: workflow, krok z, krok do a id přechodu.
/// Id jsou data ze specifikace, nepřekládají se.
/// </summary>
/// <param name="WorkflowId">Id workflow, např. WF.Rest.</param>
/// <param name="FromStep">Krok, ze kterého se přechází.</param>
/// <param name="ToStep">Krok, do kterého se přechází.</param>
/// <param name="TransitionId">Id přechodu z X8, např. TR.Rest.01.</param>
public readonly record struct WorkflowTransition(string WorkflowId, string FromStep, string ToStep, string TransitionId);
