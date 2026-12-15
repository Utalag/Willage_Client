using System.Text.Json;
using System.Text.Json.Serialization;

namespace Willage.Ecss;

/// <summary>Načtení modelu a katalogu ECSS z JSON dat oblasti ecss.</summary>
public static class EcssJson
{
    static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) },
    };

    /// <summary>Načte verzovaný model z jednoho JSON souboru.</summary>
    public static EcssModel LoadModel(string path)
    {
        var dto = JsonSerializer.Deserialize<ModelDto>(File.ReadAllText(path), Options)
            ?? throw new InvalidDataException($"Model {path} je prázdný.");
        return new EcssModel(
            dto.Version,
            dto.MinimumCoverage,
            dto.Properties.Select(p => new PropertyDefinition(
                p.Id,
                p.Metrics.Select(m => new MetricWeight(m.MetricId, m.Weight)).ToArray(),
                p.Aggregation,
                p.MovementEnvironment,
                Spread(p.Spread))).ToArray(),
            dto.Metrics.Select(m => new MetricDefinition(
                m.Id,
                m.PropertyId,
                m.Unit,
                m.Direction,
                m.MinRawValue,
                m.MaxRawValue,
                m.Anchors.Select(a => new NormalizationAnchor(
                    a.RawValue, a.Score, a.EvidenceStatus, a.Source, a.Method)).ToArray(),
                Spread(m.Spread))).ToArray(),
            dto.Categories.Select(c => new ScoreCategory(c.Id, c.MinScore, c.MaxScore)).ToArray());
    }

    /// <summary>
    /// Načte katalog ze složky. Soubor katalog.json nese verzi katalogu,
    /// ostatní JSON soubory jsou jednotlivé entity.
    /// </summary>
    public static EcssCatalog LoadCatalog(string directory)
    {
        string versionPath = Path.Combine(directory, "katalog.json");
        string version = "1";
        if (File.Exists(versionPath))
        {
            var dto = JsonSerializer.Deserialize<CatalogDto>(File.ReadAllText(versionPath), Options)
                ?? throw new InvalidDataException($"Katalog {versionPath} je prázdný.");
            version = dto.Version;
        }

        var entities = Directory.EnumerateFiles(directory, "*.json")
            .Where(path => !string.Equals(Path.GetFileName(path), "katalog.json", StringComparison.Ordinal))
            .OrderBy(path => path, StringComparer.Ordinal)
            .Select(path =>
            {
                var dto = JsonSerializer.Deserialize<EntityDto>(File.ReadAllText(path), Options)
                    ?? throw new InvalidDataException($"Entita {path} je prázdná.");
                return new EcssEntity(
                    dto.Id,
                    dto.Name,
                    dto.EntityType,
                    dto.Tags,
                    dto.MovementEnvironments,
                    dto.IsHumanoid,
                    dto.IsReferenceSpecialist,
                    dto.AllowAnomaly,
                    dto.Observations.Select(o => new RawObservation(
                        o.MetricId, o.Value, o.Unit, o.EvidenceStatus, o.Source,
                        o.Method, o.Population, o.Sex, o.Age, o.Condition,
                        o.Uncertainty, o.ModelVersion)).ToArray(),
                    dto.PropertySpreads?.Select(o => new PropertySpreadOverride(
                        o.PropertyId,
                        Spread(o.Spread) ?? throw new InvalidDataException(
                            $"Přepis rozptylu vlastnosti {o.PropertyId} entity {dto.Id} nemá rozptyl."))).ToArray());
            })
            .OrderBy(e => e.Id, StringComparer.Ordinal)
            .ToArray();
        return new EcssCatalog(version, entities);
    }

    /// <summary>Serializuje vyhodnocení deterministicky pro kontrolu opakovaného přepočtu.</summary>
    public static string SerializeEvaluations(IReadOnlyList<EntityEvaluation> evaluations) =>
        JsonSerializer.Serialize(evaluations, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) },
        });

    static ScoreSpread? Spread(SpreadDto? dto) => dto is null
        ? null
        : new ScoreSpread(dto.Points, dto.EvidenceStatus, dto.Source);

    sealed record SpreadDto(double Points, EvidenceStatus EvidenceStatus, string Source);

    sealed record PropertySpreadDto(string PropertyId, SpreadDto Spread);

    sealed record ModelDto(
        string Version,
        double MinimumCoverage,
        List<PropertyDto> Properties,
        List<MetricDto> Metrics,
        List<CategoryDto> Categories);

    sealed record PropertyDto(
        string Id,
        List<MetricWeightDto> Metrics,
        AggregationMethod Aggregation = AggregationMethod.WeightedAverage,
        string? MovementEnvironment = null,
        SpreadDto? Spread = null);

    sealed record MetricWeightDto(string MetricId, double Weight);

    sealed record MetricDto(
        string Id,
        string PropertyId,
        string Unit,
        MetricDirection Direction,
        double MinRawValue,
        double MaxRawValue,
        List<AnchorDto> Anchors,
        SpreadDto? Spread = null);

    sealed record AnchorDto(
        double RawValue,
        double Score,
        EvidenceStatus EvidenceStatus,
        string Source,
        string? Method = null);

    sealed record CategoryDto(string Id, double MinScore, double MaxScore);

    sealed record CatalogDto(string Version);

    sealed record EntityDto(
        string Id,
        string Name,
        string EntityType,
        List<string> Tags,
        List<string> MovementEnvironments,
        bool IsHumanoid,
        bool IsReferenceSpecialist,
        bool AllowAnomaly,
        List<ObservationDto> Observations,
        List<PropertySpreadDto>? PropertySpreads = null);

    sealed record ObservationDto(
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
}
