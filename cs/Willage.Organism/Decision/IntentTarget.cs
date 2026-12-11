namespace Willage.Organism.Decision;

/// <summary>
/// Cíl záměru (KEY.rozhodovani.current_target): typ, id a poloha x;z v metrech
/// (u entity poslední známá poloha). Typ cíle se přes UpdateTarget nesmí změnit.
/// </summary>
public readonly record struct IntentTarget
{
    /// <summary>Typ cíle.</summary>
    public TargetKind Kind { get; }
    /// <summary>Id entity nebo skupiny; prázdné u bodu a bez cíle.</summary>
    public string Id { get; }
    /// <summary>Poloha X (m).</summary>
    public double X { get; }
    /// <summary>Poloha Z (m).</summary>
    public double Z { get; }

    IntentTarget(TargetKind kind, string id, double x, double z)
    {
        Kind = kind;
        Id = id;
        X = x;
        Z = z;
    }

    /// <summary>Žádný cíl (Idle).</summary>
    public static IntentTarget None => new(TargetKind.None, "", 0, 0);

    /// <summary>Cíl je entita s poslední známou polohou.</summary>
    /// <param name="id">Id entity.</param>
    /// <param name="x">Poloha X (m).</param>
    /// <param name="z">Poloha Z (m).</param>
    public static IntentTarget Entity(string id, double x = 0, double z = 0)
        => new(TargetKind.Entity, id ?? throw new ArgumentNullException(nameof(id)), x, z);

    /// <summary>Cíl je bod v prostoru.</summary>
    /// <param name="x">Poloha X (m).</param>
    /// <param name="z">Poloha Z (m).</param>
    public static IntentTarget Point(double x, double z) => new(TargetKind.Point, "", x, z);

    /// <summary>Cíl je skupina s referenční polohou.</summary>
    /// <param name="id">Id skupiny.</param>
    /// <param name="x">Poloha X (m).</param>
    /// <param name="z">Poloha Z (m).</param>
    public static IntentTarget Group(string id, double x = 0, double z = 0)
        => new(TargetKind.Group, id ?? throw new ArgumentNullException(nameof(id)), x, z);
}

/// <summary>Id činností katalogu X5 pro rozsah v1; id jsou data ze specifikace, nepřekládají se.</summary>
public static class ActivityIds
{
    /// <summary>Lov kořisti (ACT.Hunt).</summary>
    public const string Hunt = "ACT.Hunt";
    /// <summary>Jíst (ACT.Eat).</summary>
    public const string Eat = "ACT.Eat";
    /// <summary>Pít (ACT.Drink).</summary>
    public const string Drink = "ACT.Drink";
    /// <summary>Útěk (ACT.Escape), vrstva L1.</summary>
    public const string Escape = "ACT.Escape";
    /// <summary>Odpočinek (ACT.Rest), vrstva L2 při vyčerpání.</summary>
    public const string Rest = "ACT.Rest";
    /// <summary>Hledání kořisti (ACT.Search), podčinnost WF.Hunt.</summary>
    public const string Search = "ACT.Search";
    /// <summary>Stíhání (ACT.Pursue), podčinnost WF.Hunt.</summary>
    public const string Pursue = "ACT.Pursue";
    /// <summary>Krmení po úlovku (ACT.Feed).</summary>
    public const string Feed = "ACT.Feed";
    /// <summary>Boj (ACT.Fight), ve v1 částečně.</summary>
    public const string Fight = "ACT.Fight";
    /// <summary>Nicnedělání (ACT.Idle), fallback bez přípustného kandidáta.</summary>
    public const string Idle = "ACT.Idle";
}

/// <summary>Id událostí, které M06 vyrábí nebo přijímá (M06.S4, X6); id jsou data ze specifikace.</summary>
public static class DecisionEvents
{
    /// <summary>Záměr byl zvolen (INT.05).</summary>
    public const string IntentSelected = "M06.EV.IntentSelected";
    /// <summary>Záměr byl přerušen (INT.06).</summary>
    public const string IntentInterrupted = "M06.EV.IntentInterrupted";
    /// <summary>Záměr doběhl (INT.07); výrobce je cinnosti.</summary>
    public const string IntentCompleted = "M06.EV.IntentCompleted";
    /// <summary>Vynucený Rest vrstvy L2 (INT.11).</summary>
    public const string ForcedRestTriggered = "M06.EV.ForcedRestTriggered";
    /// <summary>Rozhodnutí bylo zaznamenáno (INT.12).</summary>
    public const string DecisionRecorded = "M06.EV.DecisionRecorded";
    /// <summary>Cíl záměru se ztratil (INT.10).</summary>
    public const string TargetLost = "M06.EV.TargetLost";
    /// <summary>Začal boj (INT.33); M06 událost jen přijímá, vlastní přerušení je řez 6.</summary>
    public const string CombatStarted = "M11.EV.CombatStarted";
}

/// <summary>
/// Mapování činnosti katalogu na workflow a jeho počáteční krok podle X8.
/// Katalog činností a sestavování kandidátů patří řezu 2; řez 1 zná jen rozsah v1.
/// </summary>
public static class ActivityCatalog
{
    /// <summary>Je činnost v katalogu rozsahu v1 řezu 1?</summary>
    /// <param name="activityId">Id činnosti, např. ACT.Eat.</param>
    public static bool IsKnown(string activityId) => WorkflowFor(activityId).Length > 0;

    /// <summary>Workflow činnosti podle X5; prázdné pro neznámou činnost.</summary>
    /// <param name="activityId">Id činnosti, např. ACT.Eat.</param>
    public static string WorkflowFor(string activityId) => activityId switch
    {
        ActivityIds.Hunt or ActivityIds.Search or ActivityIds.Pursue => "WF.Hunt",
        ActivityIds.Eat => "WF.Eat",
        ActivityIds.Drink => "WF.Drink",
        ActivityIds.Escape => "WF.Escape",
        ActivityIds.Rest => "WF.Rest",
        ActivityIds.Feed => "WF.Feed",
        ActivityIds.Fight => "WF.Fight",
        ActivityIds.Idle => "WF.Idle",
        _ => "",
    };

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
