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
