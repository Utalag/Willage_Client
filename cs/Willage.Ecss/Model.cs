namespace Willage.Ecss;

/// <summary>Stav důkazu surové hodnoty nebo kalibrační kotvy.</summary>
public enum EvidenceStatus
{
    /// <summary>Přímo naměřená nebo doložená hodnota.</summary>
    Measured,
    /// <summary>Odhad založený na dostupných údajích nebo pracovní konvenci.</summary>
    Estimated,
    /// <summary>Záměrně vytvořená hodnota smyšlené entity.</summary>
    Fictional,
}

/// <summary>Směr dílčí metriky při normalizaci.</summary>
public enum MetricDirection
{
    /// <summary>Vyšší surová hodnota znamená vyšší skóre.</summary>
    HigherIsBetter,
    /// <summary>Nižší surová hodnota znamená vyšší skóre.</summary>
    LowerIsBetter,
    /// <summary>Optimální interval. V 1A odložené, validace odmítne.</summary>
    OptimalInterval,
    /// <summary>Kategorická metrika. V 1A odložené, validace odmítne.</summary>
    Categorical,
}

/// <summary>Způsob agregace dílčích skóre do souhrnné vlastnosti.</summary>
public enum AggregationMethod
{
    /// <summary>Vážený aritmetický průměr, výchozí metoda podle E1-05.</summary>
    WeightedAverage,
    /// <summary>Vážený geometrický průměr. Nulové dílčí skóre dává souhrn 0.</summary>
    GeometricMean,
    /// <summary>Minimum známých dílčích skóre.</summary>
    Minimum,
}

/// <summary>Kalibrační kotva normalizace s vlastní proveniencí.</summary>
public sealed record NormalizationAnchor(
    double RawValue,
    double Score,
    EvidenceStatus EvidenceStatus,
    string Source,
    string? Method = null);

/// <summary>Definice dílčí metriky jako data modelu.</summary>
public sealed record MetricDefinition(
    string Id,
    string PropertyId,
    string Unit,
    MetricDirection Direction,
    double MinRawValue,
    double MaxRawValue,
    IReadOnlyList<NormalizationAnchor> Anchors);

/// <summary>Váha dílčí metriky v souhrnné vlastnosti.</summary>
public sealed record MetricWeight(string MetricId, double Weight);

/// <summary>Definice souhrnné vlastnosti jako data modelu.</summary>
public sealed record PropertyDefinition(
    string Id,
    IReadOnlyList<MetricWeight> Metrics,
    AggregationMethod Aggregation = AggregationMethod.WeightedAverage,
    string? MovementEnvironment = null);

/// <summary>Pásmo kategorie skóre vlastnosti.</summary>
public sealed record ScoreCategory(string Id, double MinScore, double MaxScore);

/// <summary>Verzovaný model ECSS: metriky, vlastnosti, kotvy a kategorie.</summary>
public sealed record EcssModel(
    string Version,
    double MinimumCoverage,
    IReadOnlyList<PropertyDefinition> Properties,
    IReadOnlyList<MetricDefinition> Metrics,
    IReadOnlyList<ScoreCategory> Categories);

/// <summary>Surová hodnota entity v přirozené jednotce s proveniencí.</summary>
public sealed record RawObservation(
    string MetricId,
    double Value,
    string Unit,
    EvidenceStatus EvidenceStatus,
    string Source,
    string? Method = null,
    string? Population = null,
    string? Sex = null,
    string? Age = null,
    string? Condition = null,
    string? Uncertainty = null,
    string? ModelVersion = null);

/// <summary>Entita katalogu ECSS na úrovni druhového nebo referenčního profilu.</summary>
public sealed record EcssEntity(
    string Id,
    string Name,
    string EntityType,
    IReadOnlyList<string> Tags,
    IReadOnlyList<string> MovementEnvironments,
    bool IsHumanoid,
    bool IsReferenceSpecialist,
    bool AllowAnomaly,
    IReadOnlyList<RawObservation> Observations);

/// <summary>Verzovaný katalog entit ECSS.</summary>
public sealed record EcssCatalog(string Version, IReadOnlyList<EcssEntity> Entities);

/// <summary>Skóre dílčí metriky. Chybějící hodnota je null, nikdy NaN.</summary>
public sealed record MetricScore(string MetricId, double? Score, bool WasClipped);

/// <summary>Skóre souhrnné vlastnosti včetně pokrytí, kategorie a pořadí.</summary>
public sealed record PropertyScore(
    string PropertyId,
    bool IsApplicable,
    double? Score,
    double Coverage,
    bool IsProvisional,
    string? CategoryId,
    int? Rank);

/// <summary>Vyhodnocení jedné entity vůči verzi modelu.</summary>
public sealed record EntityEvaluation(
    string EntityId,
    string ModelVersion,
    IReadOnlyList<MetricScore> MetricScores,
    IReadOnlyList<PropertyScore> PropertyScores);

/// <summary>Závažnost validačního nálezu.</summary>
public enum ValidationSeverity
{
    /// <summary>Chyba zastaví další zpracování.</summary>
    Error,
    /// <summary>Varování zpracování povolí a patří do přehledu.</summary>
    Warning,
    /// <summary>Informace popisuje stav profilu.</summary>
    Info,
}

/// <summary>Jeden validační nález s kódem a čitelnou zprávou.</summary>
public sealed record ValidationIssue(
    ValidationSeverity Severity,
    string Code,
    string Message,
    string? EntityId = null,
    string? MetricId = null,
    string? PropertyId = null);
