namespace Willage.Organism.Psychology;

/// <summary>
/// Katalog faktorů nálady (data, ne enum; docs M10: <c>MoodFactorCatalog</c>, „nové faktory = data, ne změna jádra“).
/// Startovní sada vychází z výčtu faktorů u osmi kategorií v docs M10; katalog je otevřený.
/// </summary>
public static class MoodFactorCatalog
{
    /// <summary>Hlad.</summary>
    public const string Hunger = "hunger";
    /// <summary>Žízeň.</summary>
    public const string Thirst = "thirst";
    /// <summary>Únava.</summary>
    public const string Fatigue = "fatigue";
    /// <summary>Bolest.</summary>
    public const string Pain = "pain";
    /// <summary>Zdraví.</summary>
    public const string Health = "health";
    /// <summary>Vytížení.</summary>
    public const string Workload = "workload";
    /// <summary>Úspěch.</summary>
    public const string Success = "success";
    /// <summary>Neúspěch.</summary>
    public const string Failure = "failure";
    /// <summary>Přátelství.</summary>
    public const string Friendship = "friendship";
    /// <summary>Rodina.</summary>
    public const string Family = "family";
    /// <summary>Samota.</summary>
    public const string Loneliness = "loneliness";
    /// <summary>Konflikt.</summary>
    public const string Conflict = "conflict";
    /// <summary>Přijetí.</summary>
    public const string Acceptance = "acceptance";
    /// <summary>Postavení.</summary>
    public const string Status = "status";
    /// <summary>Uznání.</summary>
    public const string Recognition = "recognition";
    /// <summary>Respekt.</summary>
    public const string Respect = "respect";
    /// <summary>Diskriminace.</summary>
    public const string Discrimination = "discrimination";
    /// <summary>Počasí.</summary>
    public const string Weather = "weather";
    /// <summary>Teplota.</summary>
    public const string Temperature = "temperature";
    /// <summary>Světlo.</summary>
    public const string Light = "light";
    /// <summary>Hluk.</summary>
    public const string Noise = "noise";
    /// <summary>Prostředí.</summary>
    public const string Environment = "environment";
    /// <summary>Jídlo.</summary>
    public const string Food = "food";
    /// <summary>Bydlení.</summary>
    public const string Housing = "housing";
    /// <summary>Majetek.</summary>
    public const string Property = "property";
    /// <summary>Bezpečí.</summary>
    public const string Safety = "safety";
    /// <summary>Úspěchy.</summary>
    public const string Achievement = "achievement";
    /// <summary>Cíle.</summary>
    public const string Goals = "goals";
    /// <summary>Svoboda.</summary>
    public const string Freedom = "freedom";
    /// <summary>Rozvoj.</summary>
    public const string Growth = "growth";
    /// <summary>Hormony.</summary>
    public const string Hormones = "hormones";
    /// <summary>Věk.</summary>
    public const string Age = "age";
    /// <summary>Reprodukce.</summary>
    public const string Reproduction = "reproduction";
    /// <summary>Zdravotní stav.</summary>
    public const string HealthState = "health_state";

    /// <summary>Startovní sada faktorů nálady a jejich kategorie.</summary>
    public static IReadOnlyDictionary<string, MoodFactorCategory> All { get; } = new Dictionary<string, MoodFactorCategory>(StringComparer.Ordinal)
    {
        [Hunger] = MoodFactorCategory.Physiological,
        [Thirst] = MoodFactorCategory.Physiological,
        [Fatigue] = MoodFactorCategory.Physiological,
        [Pain] = MoodFactorCategory.Physiological,
        [Health] = MoodFactorCategory.Physiological,
        [Workload] = MoodFactorCategory.Occupational,
        [Success] = MoodFactorCategory.Occupational,
        [Failure] = MoodFactorCategory.Occupational,
        [Friendship] = MoodFactorCategory.Social,
        [Family] = MoodFactorCategory.Social,
        [Loneliness] = MoodFactorCategory.Social,
        [Conflict] = MoodFactorCategory.Social,
        [Acceptance] = MoodFactorCategory.Social,
        [Status] = MoodFactorCategory.Status,
        [Recognition] = MoodFactorCategory.Status,
        [Respect] = MoodFactorCategory.Status,
        [Discrimination] = MoodFactorCategory.Status,
        [Weather] = MoodFactorCategory.Environmental,
        [Temperature] = MoodFactorCategory.Environmental,
        [Light] = MoodFactorCategory.Environmental,
        [Noise] = MoodFactorCategory.Environmental,
        [Environment] = MoodFactorCategory.Environmental,
        [Food] = MoodFactorCategory.Material,
        [Housing] = MoodFactorCategory.Material,
        [Property] = MoodFactorCategory.Material,
        [Safety] = MoodFactorCategory.Material,
        [Achievement] = MoodFactorCategory.Personal,
        [Goals] = MoodFactorCategory.Personal,
        [Freedom] = MoodFactorCategory.Personal,
        [Growth] = MoodFactorCategory.Personal,
        [Hormones] = MoodFactorCategory.Biological,
        [Age] = MoodFactorCategory.Biological,
        [Reproduction] = MoodFactorCategory.Biological,
        [HealthState] = MoodFactorCategory.Biological,
    };

    /// <summary>Je id faktoru platné (malá písmena a–z, číslice a „_“, začíná písmenem)? Katalog je otevřený.</summary>
    /// <param name="id">Id faktoru.</param>
    public static bool IsValidId(string? id) => ModuleGraph.IsValidId(id);

    /// <summary>Kategorie, do které faktor spadá; false, pokud katalog faktor nezná.</summary>
    /// <param name="id">Id faktoru.</param>
    /// <param name="category">Nalezená kategorie.</param>
    public static bool TryGetCategory(string? id, out MoodFactorCategory category)
    {
        if (id is not null && All.TryGetValue(id, out category)) return true;
        category = default;
        return false;
    }
}
