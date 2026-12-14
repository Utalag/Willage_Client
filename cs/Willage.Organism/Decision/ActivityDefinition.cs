using Willage.Organism.Needs;

namespace Willage.Organism.Decision;

/// <summary>
/// Definice činnosti katalogu jako data konfigurace organismu (X5, řez 2):
/// potřeba, spouštěč a jeho zdroj (OPEN.66), workflow, typ cíle, druh prostředku
/// a druhu cíle a složky ceny normalizované v rozsahu 0 až 1 (rozhodnutí Jana
/// 12. 12. 2026). Organismus je obecný model; které činnosti konkrétní organismus
/// má a s jakými parametry, říká jeho <see cref="DecisionConfiguration"/>, ne kód modulu.
/// Důsledky, prostředky v plném tvaru a úrovně 3 a 4 definice nese jen potud,
/// pokud je řez 2 čte.
/// </summary>
public readonly record struct ActivityDefinition
{
    /// <summary>Id činnosti katalogu, např. ACT.Hunt.</summary>
    public string ActivityId { get; }
    /// <summary>Potřeba činnosti; null u činnosti bez potřeby.</summary>
    public NeedId? Need { get; }
    /// <summary>Spouštěč činnosti (TERM.Trigger, OPEN.66); právě jedna hodnota.</summary>
    public TriggerKind Trigger { get; }
    /// <summary>Zdroj spouštěče, např. NEED.Hunger nebo id události.</summary>
    public string TriggerSource { get; }
    /// <summary>Id workflow činnosti podle X5.</summary>
    public string WorkflowId { get; }
    /// <summary>Typ cíle činnosti (RULE.M06.TargetTypes).</summary>
    public TargetKind TargetKind { get; }
    /// <summary>Druh prostředku, který činnost potřebuje ze světa; null bez prostředku.</summary>
    public ResourceKind? Resource { get; }
    /// <summary>Druh cílové entity, který činnost vyžaduje; None je bez požadavku.</summary>
    public WorldEntityKind TargetEntityKind { get; }
    /// <summary>Složka ceny v čase, normalizovaná 0 až 1.</summary>
    public double CostTime { get; }
    /// <summary>Složka ceny v únavě, normalizovaná 0 až 1; ACT.Rest má 0, únavu řeší potřeba Fatigue.</summary>
    public double CostFatigue { get; }
    /// <summary>Složka ceny v materiálu, normalizovaná 0 až 1.</summary>
    public double CostMaterial { get; }
    /// <summary>Hodnota cíle jako data konfigurace; pracovní hodnota 1.</summary>
    public double TargetValue { get; }
    /// <summary>Plánovaná délka záměru v ticích; 0 je bez plánovaného konce.</summary>
    public int PlannedTicks { get; }
    /// <summary>Lze záměr přerušit?</summary>
    public bool Interruptible { get; }
    /// <summary>Křivka odezvy pro sílu potřeby; výchozí lineární identita.</summary>
    public ResponseCurve NeedCurve { get; }
    /// <summary>
    /// Faktor ceny pokračování běžícího záměru (0 až 1); výchozí 1. Feed a Eat mají 0 (R5-15 C).
    /// <c>default(ActivityDefinition)</c> (prázdné id, konstruktor neproběhl) se čte jako 1 (plán 5.6).
    /// </summary>
    public double ContinuationCostFactor => ActivityId is null ? 1 : _continuationCostFactor;
    /// <summary>Vyžaduje volné místo v žaludku (Hunt, Eat, Feed; R5-25 A).</summary>
    public bool RequiresStomachSpace { get; }

    readonly double _continuationCostFactor;

    /// <summary>Vytvoří definici činnosti; složky ceny mimo rozsah 0 až 1 odmítne výjimkou.</summary>
    /// <param name="activityId">Id činnosti katalogu.</param>
    /// <param name="need">Potřeba činnosti; null u činnosti bez potřeby.</param>
    /// <param name="trigger">Spouštěč činnosti.</param>
    /// <param name="triggerSource">Zdroj spouštěče.</param>
    /// <param name="workflowId">Id workflow činnosti.</param>
    /// <param name="targetKind">Typ cíle činnosti.</param>
    /// <param name="resource">Druh prostředku ze světa; null bez prostředku.</param>
    /// <param name="targetEntityKind">Druh cílové entity; None bez požadavku.</param>
    /// <param name="costTime">Složka ceny v čase, 0 až 1.</param>
    /// <param name="costFatigue">Složka ceny v únavě, 0 až 1.</param>
    /// <param name="costMaterial">Složka ceny v materiálu, 0 až 1.</param>
    /// <param name="targetValue">Hodnota cíle.</param>
    /// <param name="plannedTicks">Plánovaná délka v ticích; 0 bez plánovaného konce.</param>
    /// <param name="interruptible">Lze záměr přerušit?</param>
    /// <param name="needCurve">Křivka odezvy síly potřeby; výchozí lineární.</param>
    /// <param name="continuationCostFactor">Faktor ceny při pokračování běžícího záměru, 0 až 1.</param>
    public ActivityDefinition(string activityId, NeedId? need, TriggerKind trigger, string triggerSource,
        string workflowId, TargetKind targetKind, ResourceKind? resource = null,
        WorldEntityKind targetEntityKind = WorldEntityKind.None,
        double costTime = 0, double costFatigue = 0, double costMaterial = 0,
        double targetValue = 1, int plannedTicks = 0, bool interruptible = true,
        ResponseCurve needCurve = default, double continuationCostFactor = 1, bool requiresStomachSpace = false)
    {
        if (string.IsNullOrEmpty(activityId))
            throw new ArgumentException("Id činnosti nesmí být prázdné.", nameof(activityId));
        ArgumentNullException.ThrowIfNull(triggerSource);
        if (string.IsNullOrEmpty(workflowId))
            throw new ArgumentException("Id workflow nesmí být prázdné.", nameof(workflowId));
        ActivityId = activityId;
        Need = need;
        Trigger = trigger;
        TriggerSource = triggerSource;
        WorkflowId = workflowId;
        TargetKind = targetKind;
        Resource = resource;
        TargetEntityKind = targetEntityKind;
        CostTime = ValidateCost(costTime, nameof(costTime));
        CostFatigue = ValidateCost(costFatigue, nameof(costFatigue));
        CostMaterial = ValidateCost(costMaterial, nameof(costMaterial));
        if (!double.IsFinite(targetValue) || targetValue < 0)
            throw new ArgumentOutOfRangeException(nameof(targetValue), targetValue, "Hodnota cíle musí být konečné číslo ≥ 0.");
        TargetValue = targetValue;
        if (plannedTicks < 0)
            throw new ArgumentOutOfRangeException(nameof(plannedTicks), plannedTicks, "Plánovaná délka nesmí být záporná.");
        PlannedTicks = plannedTicks;
        Interruptible = interruptible;
        needCurve.Validate();
        NeedCurve = needCurve;
        if (!double.IsFinite(continuationCostFactor) || continuationCostFactor < 0 || continuationCostFactor > 1)
            throw new ArgumentOutOfRangeException(nameof(continuationCostFactor), continuationCostFactor,
                "Faktor ceny pokračování musí být konečné číslo v rozsahu 0 až 1.");
        _continuationCostFactor = continuationCostFactor;
        RequiresStomachSpace = requiresStomachSpace;
    }

    static double ValidateCost(double value, string name)
    {
        if (!double.IsFinite(value) || value < 0 || value > 1)
            throw new ArgumentOutOfRangeException(name, value, "Složka ceny je normalizovaná v rozsahu 0 až 1.");
        return value;
    }
}

/// <summary>
/// Konfigurace rozhodování konkrétního organismu jako data: výběr činností
/// z katalogu a parametry podle druhu (PAR.M06.half_distance_m a váhy složek
/// ceny; cena je jejich vážený průměr v rozsahu 0 až 1). Předává se konstruktoru modulu rozhodování stejně jako parametry;
/// slot v OrganismDefinition je otevřený bod a řez 2 ho nepředjímá.
/// Hodnoty parametrů jsou pracovní, pokud nejsou rozhodnuté.
/// </summary>
public sealed class DecisionConfiguration
{
    readonly ActivityDefinition[] _activities;
    readonly System.Collections.ObjectModel.ReadOnlyCollection<ActivityDefinition> _activitiesView;

    /// <summary>
    /// Činnosti, které organismus má, v deterministickém pořadí sestavování. Pohled
    /// jen pro čtení vytvořený jednou v konstruktoru: nejde přetypovat na pole
    /// a měnit, čtení nealokuje.
    /// </summary>
    public IReadOnlyList<ActivityDefinition> Activities => _activitiesView;

    /// <summary>Činnosti jako span pro bezalokační průchod při sestavování.</summary>
    internal ReadOnlySpan<ActivityDefinition> ActivitySpan => _activities;
    /// <summary>PAR.M06.half_distance_m: vzdálenost polovičního faktoru vzdálenosti (m), rozsah 1 až 500, hodnota pracovní.</summary>
    public double HalfDistanceM { get; }
    /// <summary>Váha času ve váženém průměru ceny; výchozí 1,0 (vyrovnané váhy), nový parametr ceny (OPEN.15).</summary>
    public double CostWeightTime { get; }
    /// <summary>Váha únavy ve váženém průměru ceny; výchozí 1,0 (vyrovnané váhy), nový parametr ceny (OPEN.15).</summary>
    public double CostWeightFatigue { get; }
    /// <summary>Váha materiálu ve váženém průměru ceny; výchozí 1,0 (vyrovnané váhy), nový parametr ceny (OPEN.15).</summary>
    public double CostWeightMaterial { get; }
    /// <summary>
    /// Bezpečná vzdálenost útěku (m), podle druhu rozhodnutá Janem 10. 12. 2026 (laň a jelen 30,
    /// zajíc 20, vlk 30, člověk 35, skřet 30); výchozí 30. L1 vynutí Escape jen pro hrozbu blíž
    /// než tato vzdálenost (rozhodnutí Jana 13. 12. 2026). Provádění útěku musí mít shodnou
    /// hodnotu v ActivitiesConfiguration; neshodu odmítne sestavení modulu činností.
    /// </summary>
    public double FleeSafeDistanceM { get; }
    /// <summary>
    /// Vzdálenost spuštění útěku (m): když organismus neutíká, L1 vynutí Escape jen pro
    /// hrozbu blíž než tato vzdálenost; běžící útěk drží L1 až do <see cref="FleeSafeDistanceM"/>
    /// (prostorová hystereze, rozhodnutí Jana 13. 12. 2026, varianta B proti kmitání).
    /// Výchozí 25, pracovní hodnota; rozsah 0 (bez) až <see cref="FleeSafeDistanceM"/> včetně.
    /// </summary>
    public double FleeTriggerDistanceM { get; }
    /// <summary>
    /// Bere se vnímaná entita mimo whitelist a blacklist jako hrozba pro L1
    /// a pro vyřazení cíle v nebezpečné zóně? Výchozí true zachovává chování
    /// řezů 1 až 3B (plachá kořist). U predátora false: hrozbou je jen entita
    /// se vztahem Threat, detekovaná kořist lovce nespustí útěk ani nevyřadí
    /// Hunt (rozhodnutí Jana 13. 12. 2026, varianta 1a, řez 4). Skutečné hrozby
    /// predátora pak musí být v blacklistu jeho vnímání.
    /// </summary>
    public bool TreatUnlistedAsThreat { get; }
    /// <summary>
    /// PAR.M06.hunt_give_up_fatigue_stage: stupeň únavy, od kterého je Hunt
    /// v L3 nepřípustný a běžící hon se vzdává. Jediné místo hranice pro L3
    /// i vzdání; specifikace dovoluje jen Tired (rozhodnuto), výchozí Tired.
    /// </summary>
    public FatigueStage HuntGiveUpFatigueStage { get; }
    /// <summary>PAR.M06.stomach_resume_fraction: podíl volného žaludku pro nový záměr (R5-38 A).</summary>
    public double StomachResumeFraction { get; }
    /// <summary>PAR.M06.min_meal_hours: odvozený práh obnovy (R5-49 A).</summary>
    public double MinMealHours { get; }

    /// <summary>Vytvoří konfiguraci; duplicitní činnost a hodnoty mimo rozsah odmítne výjimkou.</summary>
    /// <param name="activities">Činnosti organismu v pořadí sestavování kandidátů.</param>
    /// <param name="halfDistanceM">PAR.M06.half_distance_m v metrech, rozsah 1 až 500.</param>
    /// <param name="costWeightTime">Váha času ve váženém průměru ceny, ≥ 0.</param>
    /// <param name="costWeightFatigue">Váha únavy ve váženém průměru ceny, ≥ 0.</param>
    /// <param name="costWeightMaterial">Váha materiálu ve váženém průměru ceny, ≥ 0.</param>
    /// <param name="fleeSafeDistanceM">Bezpečná vzdálenost útěku v metrech, konečné číslo &gt; 0.</param>
    /// <param name="fleeTriggerDistanceM">Vzdálenost spuštění útěku v metrech, konečné číslo &gt; 0
    /// a nejvýš <paramref name="fleeSafeDistanceM"/>.</param>
    /// <param name="treatUnlistedAsThreat">Je entita mimo seznamy hrozbou? U predátora false.</param>
    /// <param name="huntGiveUpFatigueStage">Stupeň únavy vzdání honu; specifikace dovoluje jen Tired.</param>
    public DecisionConfiguration(IReadOnlyList<ActivityDefinition> activities,
        double halfDistanceM = 25, double costWeightTime = 1, double costWeightFatigue = 1,
        double costWeightMaterial = 1, double fleeSafeDistanceM = 30, double fleeTriggerDistanceM = 25,
        bool treatUnlistedAsThreat = true,
        FatigueStage huntGiveUpFatigueStage = FatigueStage.Tired,
        double stomachResumeFraction = 0.25, double minMealHours = 0.25)
    {
        ArgumentNullException.ThrowIfNull(activities);
        _activities = new ActivityDefinition[activities.Count];
        for (var i = 0; i < activities.Count; i++)
        {
            var definition = activities[i];
            for (var j = 0; j < i; j++)
                if (_activities[j].ActivityId == definition.ActivityId)
                    throw new ArgumentException($"Duplicitní činnost „{definition.ActivityId}“ v konfiguraci.", nameof(activities));
            _activities[i] = definition;
        }
        _activitiesView = Array.AsReadOnly(_activities);
        if (!double.IsFinite(halfDistanceM) || halfDistanceM < 1 || halfDistanceM > 500)
            throw new ArgumentOutOfRangeException(nameof(halfDistanceM), halfDistanceM, "PAR.M06.half_distance_m má rozsah 1 až 500 m.");
        HalfDistanceM = halfDistanceM;
        CostWeightTime = ValidateWeight(costWeightTime, nameof(costWeightTime));
        CostWeightFatigue = ValidateWeight(costWeightFatigue, nameof(costWeightFatigue));
        CostWeightMaterial = ValidateWeight(costWeightMaterial, nameof(costWeightMaterial));
        if (!double.IsFinite(fleeSafeDistanceM) || fleeSafeDistanceM <= 0)
            throw new ArgumentOutOfRangeException(nameof(fleeSafeDistanceM), fleeSafeDistanceM,
                "Bezpečná vzdálenost útěku musí být konečné číslo > 0.");
        FleeSafeDistanceM = fleeSafeDistanceM;
        if (!double.IsFinite(fleeTriggerDistanceM) || fleeTriggerDistanceM <= 0
            || fleeTriggerDistanceM > fleeSafeDistanceM)
            throw new ArgumentOutOfRangeException(nameof(fleeTriggerDistanceM), fleeTriggerDistanceM,
                $"Vzdálenost spuštění útěku musí být konečné číslo > 0 a nejvýš bezpečná vzdálenost {fleeSafeDistanceM} m.");
        FleeTriggerDistanceM = fleeTriggerDistanceM;
        TreatUnlistedAsThreat = treatUnlistedAsThreat;
        if (huntGiveUpFatigueStage != FatigueStage.Tired)
            throw new ArgumentOutOfRangeException(nameof(huntGiveUpFatigueStage), huntGiveUpFatigueStage,
                "PAR.M06.hunt_give_up_fatigue_stage má rozsah Tired až Tired.");
        HuntGiveUpFatigueStage = huntGiveUpFatigueStage;
        if (!double.IsFinite(stomachResumeFraction) || stomachResumeFraction < 0 || stomachResumeFraction > 1)
            throw new ArgumentOutOfRangeException(nameof(stomachResumeFraction), stomachResumeFraction,
                "PAR.M06.stomach_resume_fraction má rozsah 0 až 1.");
        StomachResumeFraction = stomachResumeFraction;
        if (!double.IsFinite(minMealHours) || minMealHours < 0)
            throw new ArgumentOutOfRangeException(nameof(minMealHours), minMealHours,
                "PAR.M06.min_meal_hours musí být konečné číslo ≥ 0.");
        MinMealHours = minMealHours;
    }

    /// <summary>
    /// Cena jako vážený průměr složek: (váha času × čas + váha únavy × únava +
    /// váha materiálu × materiál) děleno součtem vah. Při nulovém součtu vah je
    /// cena 0. Při složkách 0 až 1 leží výsledek v 0 až 1; pro jistotu proti
    /// zaokrouhlení se ořízne na 0 až 1. Bez alokací.
    /// </summary>
    /// <param name="costTime">Složka ceny v čase, 0 až 1.</param>
    /// <param name="costFatigue">Složka ceny v únavě, 0 až 1.</param>
    /// <param name="costMaterial">Složka ceny v materiálu, 0 až 1.</param>
    /// <returns>Cena v rozsahu 0 až 1.</returns>
    internal double WeightedCost(double costTime, double costFatigue, double costMaterial)
    {
        var weightSum = CostWeightTime + CostWeightFatigue + CostWeightMaterial;
        if (!(weightSum > 0)) return 0;
        var cost = (CostWeightTime * costTime + CostWeightFatigue * costFatigue
            + CostWeightMaterial * costMaterial) / weightSum;
        return Math.Clamp(cost, 0, 1);
    }

    static double ValidateWeight(double value, string name)
    {
        if (!double.IsFinite(value) || value < 0)
            throw new ArgumentOutOfRangeException(name, value, "Váha ceny musí být konečné číslo ≥ 0.");
        return value;
    }

    /// <summary>Definice činnosti v konfiguraci organismu; false, když ji organismus nemá. Bez alokací.</summary>
    /// <param name="activityId">Id činnosti, např. ACT.Eat.</param>
    /// <param name="definition">Definice činnosti z konfigurace.</param>
    public bool TryGetActivity(string activityId, out ActivityDefinition definition)
    {
        for (var i = 0; i < _activities.Length; i++)
        {
            if (_activities[i].ActivityId == activityId)
            {
                definition = _activities[i];
                return true;
            }
        }
        definition = default;
        return false;
    }

    static readonly DecisionConfiguration DefaultInstance = new(new[]
    {
        ActivityCatalog.DefinitionFor(ActivityIds.Hunt),
        ActivityCatalog.DefinitionFor(ActivityIds.Eat),
        ActivityCatalog.DefinitionFor(ActivityIds.Drink),
        ActivityCatalog.DefinitionFor(ActivityIds.Rest),
        ActivityCatalog.DefinitionFor(ActivityIds.Idle),
    });

    /// <summary>
    /// Výchozí konfigurace rozsahu v1: Hunt, Eat, Drink, Rest a fallback Idle.
    /// Escape vzniká jen vynuceně vrstvou L1, Feed a Fight se sestavují až v řezu 5 a 6.
    /// </summary>
    public static DecisionConfiguration Default => DefaultInstance;
}
