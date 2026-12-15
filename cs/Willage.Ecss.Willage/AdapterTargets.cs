namespace Willage.Ecss.Willage;

/// <summary>
/// Druh cíle adaptéru vůči Organismu (řez 2, F2.1). Existující cíl
/// odpovídá poli třídy Species* v Organismu, budoucí cíl pole zatím
/// nemá a mezivýsledek se převádí na jiné pole.
/// </summary>
public enum AdapterTargetKind
{
    /// <summary>Cíl je existující pole Species* v Organismu.</summary>
    Existing,

    /// <summary>Cíl zatím v Organismu pole nemá (let a plavání, R2-05).</summary>
    Future,

    /// <summary>Mezivýsledek, který se převádí na násobič (klus a sprint).</summary>
    Intermediate,
}

/// <summary>
/// Jeden číselný cíl adaptéru: klíč ve tvaru SpeciesX.Pole, druh cíle,
/// vlastnost ECSS pro varování přes kategorii a zdrojová metrika
/// katalogu. Zdrojová metrika null znamená odvozenou hodnotu nebo cíl
/// jen pro odchylku nad základem zadaným v odchylce.
/// </summary>
public sealed record AdapterTarget(
    string Key,
    AdapterTargetKind Kind,
    string? PropertyId,
    string? SourceMetricId);

/// <summary>
/// Registr cílů adaptéru ECSS do Organismu (F2.1). Každý klíč presetu
/// i cíle odchylky je tady, aby test přes reflexi ověřil, že
/// existující cíle odpovídají polím Species* a neexistující jsou
/// výslovně budoucí nebo mezivýsledky. Herní ladění bez biologického
/// zdroje (nebezpečnost, vzácnost, potravní hladina, prahy vnímání,
/// konfigurace M06) v registru není podle R2-03. Bezpečná vzdálenost
/// útěku je průchozí hodnota M06 a adaptér ji nikdy negeneruje.
/// </summary>
public static class AdapterTargets
{
    /// <summary>Všechny číselné cíle adaptéru v pevném pořadí.</summary>
    public static IReadOnlyList<AdapterTarget> All { get; } = new[]
    {
        // M01 identita: životnost je biologická veličina, zbytek identity
        // je herní konfigurace Organismu.
        new AdapterTarget("SpeciesIdentity.LifespanDays", AdapterTargetKind.Existing, null, "lifespan_days"),
        // M02 anatomie: rozměry a rozsahy hmotnosti.
        new AdapterTarget("SpeciesAnatomy.HeightM", AdapterTargetKind.Existing, null, "height_m"),
        new AdapterTarget("SpeciesAnatomy.LengthM", AdapterTargetKind.Existing, null, "length_m"),
        new AdapterTarget("SpeciesAnatomy.HeightMMin", AdapterTargetKind.Existing, null, "height_min_m"),
        new AdapterTarget("SpeciesAnatomy.HeightMMax", AdapterTargetKind.Existing, null, "height_max_m"),
        new AdapterTarget("SpeciesAnatomy.MassKgMin", AdapterTargetKind.Existing, null, "mass_min_kg"),
        new AdapterTarget("SpeciesAnatomy.MassKgMax", AdapterTargetKind.Existing, null, "mass_max_kg"),
        // M03 potřeby: délka spánku, sazby potřeb v katalogu nejsou.
        new AdapterTarget("SpeciesNeeds.FullSleepBaseHours", AdapterTargetKind.Existing, null, "sleep_hours"),
        // M03 výživa.
        new AdapterTarget("SpeciesNutrition.DailyEnergyNeedKJ", AdapterTargetKind.Existing, null, "daily_energy_kj"),
        new AdapterTarget("SpeciesNutrition.DailyWaterNeedMl", AdapterTargetKind.Existing, null, "daily_water_ml"),
        new AdapterTarget("SpeciesNutrition.StomachCapacityKJ", AdapterTargetKind.Existing, null, "stomach_capacity_kj"),
        new AdapterTarget("SpeciesNutrition.EnergyStoreDays", AdapterTargetKind.Existing, null, "energy_store_days"),
        new AdapterTarget("SpeciesNutrition.StomachEmptyingHours", AdapterTargetKind.Existing, null, "stomach_emptying_hours"),
        new AdapterTarget("SpeciesNutrition.IntakeRateKJPerHour", AdapterTargetKind.Existing, null, "intake_rate_kj_per_hour"),
        // M04 vnímání: vstupy smyslů ze surových metrik, prahy a výstupy
        // jsou herní ladění. Pasivní všímavost zdroj v katalogu nemá,
        // cíl existuje jen pro odchylku nad základem z odchylky.
        new AdapterTarget("SpeciesPerception.VisionAngleDeg", AdapterTargetKind.Existing, "vision", "visual_field_deg"),
        new AdapterTarget("SpeciesPerception.VisionRangeM", AdapterTargetKind.Existing, "vision", "vision_range_m"),
        new AdapterTarget("SpeciesPerception.HearingInputRadiusM", AdapterTargetKind.Existing, "hearing", "hearing_range_m"),
        new AdapterTarget("SpeciesPerception.SmellInputRadiusM", AdapterTargetKind.Existing, "smell", "smell_range_m"),
        new AdapterTarget("SpeciesPerception.PassiveAwarenessPercent", AdapterTargetKind.Existing, null, null),
        // M05 pohyb po zemi: rychlosti chůze a běhu přímo, klus a sprint
        // jako mezivýsledky pro násobiče.
        new AdapterTarget("SpeciesMovement.WalkSpeedMS", AdapterTargetKind.Existing, "ground_movement", "walk_speed_ms"),
        new AdapterTarget("SpeciesMovement.TrotSpeedMS", AdapterTargetKind.Intermediate, "ground_movement", "trot_speed_ms"),
        new AdapterTarget("SpeciesMovement.RunSpeedMS", AdapterTargetKind.Existing, "ground_movement", "run_speed_ms"),
        new AdapterTarget("SpeciesMovement.SprintSpeedMS", AdapterTargetKind.Intermediate, "ground_movement", "sprint_speed_ms"),
        new AdapterTarget("SpeciesMovement.TrotSpeedMult", AdapterTargetKind.Existing, "ground_movement", null),
        new AdapterTarget("SpeciesMovement.SprintSpeedMult", AdapterTargetKind.Existing, "ground_movement", null),
        // Let a plavání až po E1-17 a vlastním řezu M05 (R2-05).
        new AdapterTarget("SpeciesMovement.FlightCruiseSpeedMS", AdapterTargetKind.Future, "flight", "flight_cruise_speed_ms"),
        new AdapterTarget("SpeciesMovement.FlightMaxSpeedMS", AdapterTargetKind.Future, "flight", "flight_max_speed_ms"),
        new AdapterTarget("SpeciesMovement.SwimCruiseSpeedMS", AdapterTargetKind.Future, "swimming", "swim_cruise_speed_ms"),
        new AdapterTarget("SpeciesMovement.SwimMaxSpeedMS", AdapterTargetKind.Future, "swimming", "swim_max_speed_ms"),
    };

    /// <summary>
    /// Číselné cíle, na které smí mířit odchylka: všechny parametry
    /// presetu i budoucí prostředí (F2.4). Meze a doménu výsledku
    /// hlídá adaptér podle E1-20.
    /// </summary>
    public static IReadOnlySet<string> DeviationKeys { get; } =
        All.Select(t => t.Key).ToHashSet(StringComparer.Ordinal);

    /// <summary>
    /// Metriky modelu vědomě bez cíle v Organismu a důvod. Test
    /// úplnosti hlídá, že každá metrika je buď zdroj cíle, nebo tady.
    /// </summary>
    public static IReadOnlyDictionary<string, string> ExcludedMetrics { get; } =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["mass_kg"] = "typická hmotnost nemá pole v SpeciesAnatomy, jen rozsah",
            ["length_min_m"] = "rozsah délky nemá pole v SpeciesAnatomy, jen výška a hmotnost",
            ["length_max_m"] = "rozsah délky nemá pole v SpeciesAnatomy, jen výška a hmotnost",
            ["flee_safe_distance_m"] = "průchozí rozhodnutá hodnota M06, adaptér ji nikdy negeneruje",
        };

    /// <summary>Klíč rychlosti chůze v presetu.</summary>
    public const string WalkSpeedMS = "SpeciesMovement.WalkSpeedMS";
    /// <summary>Klíč rychlosti klusu, mezivýsledek pro násobič.</summary>
    public const string TrotSpeedMS = "SpeciesMovement.TrotSpeedMS";
    /// <summary>Klíč rychlosti běhu v presetu.</summary>
    public const string RunSpeedMS = "SpeciesMovement.RunSpeedMS";
    /// <summary>Klíč rychlosti sprintu, mezivýsledek pro násobič.</summary>
    public const string SprintSpeedMS = "SpeciesMovement.SprintSpeedMS";
    /// <summary>Klíč odvozeného násobiče klusu.</summary>
    public const string TrotSpeedMult = "SpeciesMovement.TrotSpeedMult";
    /// <summary>Klíč odvozeného násobiče sprintu.</summary>
    public const string SprintSpeedMult = "SpeciesMovement.SprintSpeedMult";
    /// <summary>Klíč dosahu čichu v presetu.</summary>
    public const string SmellInputRadiusM = "SpeciesPerception.SmellInputRadiusM";

    /// <summary>Kategorické cíle odchylek, existující pole Species*.</summary>
    public static IReadOnlySet<string> Categorical { get; } =
        new HashSet<string>(StringComparer.Ordinal) { "SpeciesMovement.MovementGroup" };
}
