using System.Text.Json;
using System.Text.Json.Serialization;

namespace Willage.Ecss;

/// <summary>Načtení modelu a katalogu ECSS z JSON dat oblasti ecss.</summary>
public static class EcssJson
{
    static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) },
    };

    /// <summary>Načte verzovaný model z jednoho JSON souboru.</summary>
    public static EcssModel LoadModel(string path)
    {
        string text = File.ReadAllText(path);
        RejectUnknownModelFields(text, path);
        var dto = JsonSerializer.Deserialize<ModelDto>(text, Options)
            ?? throw new InvalidDataException($"Model {path} je prázdný.");
        if (string.Equals(dto.Version, "ecss-model-2a-2", StringComparison.Ordinal))
            throw new InvalidDataException(
                $"Model {path} má starou verzi ecss-model-2a-2 před migrací N1, stará verze se odmítá podle D3.");
        return new EcssModel(
            dto.Version,
            dto.MinimumCoverage,
            dto.Properties.Select(p => new PropertyDefinition(
                p.Id,
                p.Metrics.Select(m => new MetricWeight(m.MetricId, m.Weight)).ToArray(),
                p.Aggregation,
                p.MovementEnvironment,
                Spread(p.Spread),
                p.AppliesTo)).ToArray(),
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
            dto.Categories.Select(c => new ScoreCategory(c.Id, c.MinScore, c.MaxScore)).ToArray(),
            dto.Anatomy is null
                ? null
                : new AnatomyDefinition(
                    dto.Anatomy.ObjectGroups.Select(g => new AnatomyObjectGroupDefinition(
                        g.Key, g.AllowedEntities, g.Variants)).ToArray(),
                    dto.Anatomy.EntityTypes.Select(e => new AnatomyEntityDefinition(
                        e.Key, e.Variants)).ToArray(),
                    dto.Anatomy.Functions,
                    dto.Anatomy.GripTypes, dto.Anatomy.DefenseCodes),
            dto.RawMetrics?.Select(m => new RawMetricDefinition(
                m.Id, m.GroupId, m.Unit, m.MinRawValue, m.MaxRawValue)).ToArray());
    }

    /// <summary>
    /// Načte katalog ze složky. Soubor katalog.json nese verzi katalogu,
    /// ostatní JSON soubory jsou jednotlivé entity.
    /// </summary>
    public static EcssCatalog LoadCatalog(string directory)
    {
        string versionPath = Path.Combine(directory, "katalog.json");
        if (!File.Exists(versionPath))
            throw new InvalidDataException(
                $"Katalog {directory} nemá soubor katalog.json s verzí, verze se tiše nedosazuje.");
        string versionText = File.ReadAllText(versionPath);
        RejectUnknownFields(versionText, versionPath, CatalogFields, CatalogFields);
        var catalogDto = JsonSerializer.Deserialize<CatalogDto>(versionText, Options)
            ?? throw new InvalidDataException($"Katalog {versionPath} je prázdný.");
        string version = catalogDto.Version;
        if (string.Equals(version, "ecss-katalog-2a-2", StringComparison.Ordinal))
            throw new InvalidDataException(
                $"Katalog {versionPath} má starou verzi ecss-katalog-2a-2 před migrací N1, stará verze se odmítá podle D3.");

        var entities = Directory.EnumerateFiles(directory, "*.json")
            .Where(path => !string.Equals(Path.GetFileName(path), "katalog.json", StringComparison.Ordinal))
            .OrderBy(path => path, StringComparer.Ordinal)
            .Select(path =>
            {
                string text = File.ReadAllText(path);
                RejectUnknownEntityFields(text, path);
                var dto = JsonSerializer.Deserialize<EntityDto>(text, Options)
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
                            $"Přepis rozptylu vlastnosti {o.PropertyId} entity {dto.Id} nemá rozptyl."))).ToArray(),
                    dto.Anatomy is null
                        ? null
                        : new AnatomyProfile(
                            dto.Anatomy.GripType,
                            dto.Anatomy.GripCapablePartCount,
                            dto.Anatomy.Objects.Select(obj => new AnatomyObject(
                                obj.Group, obj.Variant, obj.Count, obj.Functions, obj.IsVital,
                                obj.DefenseCode,
                                obj.Entities.Select(entity => new AnatomyEntity(
                                    entity.Type, entity.CountPerObject, entity.Functions,
                                    entity.DefenseCode, entity.EvidenceStatus, entity.Source,
                                    entity.Variant, entity.Abilities, entity.Parameters)).ToArray(),
                                obj.EvidenceStatus, obj.Source,
                                obj.Side, obj.PairIndex, obj.Order, obj.OrientationDeg)).ToArray(),
                            dto.Anatomy.EvidenceStatus,
                            dto.Anatomy.Source,
                            dto.Anatomy.NoTrunk),
                    dto.RawValues?.Select(o => new RawObservation(
                        o.MetricId, o.Value, o.Unit, o.EvidenceStatus, o.Source,
                        o.Method, o.Population, o.Sex, o.Age, o.Condition,
                        o.Uncertainty, o.ModelVersion)).ToArray());
            })
            .OrderBy(e => e.Id, StringComparer.Ordinal)
            .ToArray();
        if (entities.Length == 0)
            throw new InvalidDataException(
                $"Katalog {directory} nemá žádnou entitu, prázdný katalog by přepsal výstupy prázdnem.");
        return new EcssCatalog(version, entities);
    }

    /// <summary>Serializuje vyhodnocení deterministicky pro kontrolu opakovaného přepočtu.</summary>
    public static string SerializeEvaluations(IReadOnlyList<EntityEvaluation> evaluations) =>
        JsonSerializer.Serialize(evaluations, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) },
        });

    // Neznámá položka v datech je chyba načtení, ne tiché ignorování,
    // a to i vnořená: překlep v applies_to by jinak tiše změnil
    // aplikovatelnost vlastnosti a překlep v položce hodnoty by
    // hodnotu tiše zahodil. Zejména volné části se do dat nepíšou,
    // odvozují se podle R2-17 a R2-27, takže pole free_parts
    // načtení odmítne jako neznámé.
    static readonly string[] ModelFields =
        { "version", "minimum_coverage", "properties", "metrics", "categories", "anatomy", "raw_metrics" };

    static readonly string[] PropertyFields =
        { "id", "metrics", "aggregation", "movement_environment", "spread", "applies_to" };

    static readonly string[] MetricWeightFields = { "metric_id", "weight" };

    static readonly string[] MetricFields =
    {
        "id", "property_id", "unit", "direction", "min_raw_value",
        "max_raw_value", "anchors", "spread",
    };

    static readonly string[] AnchorFields =
        { "raw_value", "score", "evidence_status", "source", "method" };

    static readonly string[] CategoryFields = { "id", "min_score", "max_score" };

    static readonly string[] AnatomyDefinitionFields =
        { "object_groups", "entity_types", "functions", "grip_types", "defense_codes" };

    static readonly string[] AnatomyObjectGroupFields =
        { "key", "allowed_entities", "variants" };

    static readonly string[] AnatomyEntityTypeFields = { "key", "variants" };

    static readonly string[] RawMetricFields =
        { "id", "group_id", "unit", "min_raw_value", "max_raw_value" };

    static readonly string[] SpreadFields = { "points", "evidence_status", "source" };

    static readonly string[] CatalogFields = { "version" };

    static readonly string[] EntityFields =
    {
        "id", "name", "entity_type", "tags", "movement_environments",
        "is_humanoid", "is_reference_specialist", "allow_anomaly",
        "observations", "property_spreads", "anatomy", "raw_values",
    };

    static readonly string[] ObservationFields =
    {
        "metric_id", "value", "unit", "evidence_status", "source",
        "method", "population", "sex", "age", "condition",
        "uncertainty", "model_version",
    };

    static readonly string[] PropertySpreadFields = { "property_id", "spread" };

    // Starý plochý tvar s polem parts je po migraci N1 neznámá
    // položka a načtení ho odmítne podle D6, bez duálního parseru.
    static readonly string[] AnatomyProfileFields =
        { "grip_type", "grip_capable_part_count", "objects", "evidence_status", "source", "no_trunk" };

    static readonly string[] AnatomyProfileRequired =
        { "grip_type", "grip_capable_part_count", "objects", "evidence_status", "source" };

    static readonly string[] AnatomyObjectFields =
    {
        "group", "variant", "count", "functions", "is_vital", "defense_code",
        "entities", "evidence_status", "source",
        "side", "pair_index", "order", "orientation_deg",
    };

    static readonly string[] AnatomyObjectRequired =
    {
        "group", "variant", "count", "functions", "is_vital", "defense_code",
        "entities", "evidence_status", "source",
    };

    static readonly string[] AnatomyEntityFields =
    {
        "type", "count_per_object", "functions", "defense_code",
        "evidence_status", "source", "variant", "abilities", "parameters",
    };

    static readonly string[] AnatomyEntityRequired =
        { "type", "count_per_object", "functions", "defense_code", "evidence_status", "source" };

    // Povinné položky: chybějící se nesmí tiše dosadit výchozí hodnotou
    // DTO, například evidence_status jako Measured nebo is_humanoid
    // jako false. Volitelné položky zůstávají volitelné podle schématu.
    static readonly string[] ModelRequired =
        { "version", "minimum_coverage", "properties", "metrics", "categories" };
    static readonly string[] PropertyRequired = { "id", "metrics", "aggregation" };
    static readonly string[] MetricRequired =
        { "id", "property_id", "unit", "direction", "min_raw_value", "max_raw_value", "anchors" };
    static readonly string[] AnchorRequired =
        { "raw_value", "score", "evidence_status", "source" };
    static readonly string[] EntityRequired =
    {
        "id", "name", "entity_type", "tags", "movement_environments",
        "is_humanoid", "is_reference_specialist", "allow_anomaly", "observations",
    };
    static readonly string[] ObservationRequired =
        { "metric_id", "value", "unit", "evidence_status", "source" };

    static readonly string[] EvidenceStatusValues = { "measured", "estimated", "fictional" };
    static readonly string[] MetricDirectionValues =
        { "higher_is_better", "lower_is_better", "optimal_interval", "categorical" };
    static readonly string[] AggregationValues =
        { "weighted_average", "geometric_mean", "minimum" };

    static void RejectUnknownFields(string text, string path, string[] allowed, string[]? required = null)
    {
        using var document = JsonDocument.Parse(text);
        RejectDuplicateKeys(document.RootElement, path);
        RejectUnknownFields(document.RootElement, path, allowed, required);
    }

    // Duplicitní klíč v JSON nesmí tiše vyhrát poslední hodnotou.
    static void RejectDuplicateKeys(JsonElement element, string path)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in element.EnumerateObject())
            {
                if (!seen.Add(property.Name))
                    throw new InvalidDataException(
                        $"Duplicitní položka {property.Name} v {path}.");
                RejectDuplicateKeys(property.Value, path);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
            foreach (var item in element.EnumerateArray())
                RejectDuplicateKeys(item, path);
    }

    // Enum se zapisuje jen definovaným řetězcem, číselná hodnota ani
    // nedefinovaný řetězec neprojde.
    static void RejectInvalidEnum(JsonElement element, string path, string field, string[] allowed)
    {
        if (element.ValueKind != JsonValueKind.Object ||
            !element.TryGetProperty(field, out var value))
            return;
        if (value.ValueKind != JsonValueKind.String ||
            !allowed.Contains(value.GetString(), StringComparer.Ordinal))
            throw new InvalidDataException(
                $"Položka {field} v {path} musí být jedna z hodnot {string.Join(", ", allowed)}.");
    }

    static void RejectUnknownModelFields(string text, string path)
    {
        using var document = JsonDocument.Parse(text);
        var root = document.RootElement;
        RejectDuplicateKeys(root, path);
        RejectUnknownFields(root, path, ModelFields, ModelRequired);
        foreach (var property in ArrayItems(root, "properties"))
        {
            RejectUnknownFields(property, path, PropertyFields, PropertyRequired);
            RejectInvalidEnum(property, path, "aggregation", AggregationValues);
            foreach (var weight in ArrayItems(property, "metrics"))
                RejectUnknownFields(weight, path, MetricWeightFields, MetricWeightFields);
            RejectUnknownSpreadFields(property, path);
        }
        foreach (var metric in ArrayItems(root, "metrics"))
        {
            RejectUnknownFields(metric, path, MetricFields, MetricRequired);
            RejectInvalidEnum(metric, path, "direction", MetricDirectionValues);
            foreach (var anchor in ArrayItems(metric, "anchors"))
            {
                RejectUnknownFields(anchor, path, AnchorFields, AnchorRequired);
                RejectInvalidEnum(anchor, path, "evidence_status", EvidenceStatusValues);
            }
            RejectUnknownSpreadFields(metric, path);
        }
        foreach (var category in ArrayItems(root, "categories"))
            RejectUnknownFields(category, path, CategoryFields, CategoryFields);
        if (root.TryGetProperty("anatomy", out var anatomy) &&
            anatomy.ValueKind == JsonValueKind.Object)
        {
            RejectUnknownFields(anatomy, path, AnatomyDefinitionFields, AnatomyDefinitionFields);
            foreach (var group in ArrayItems(anatomy, "object_groups"))
                RejectUnknownFields(group, path, AnatomyObjectGroupFields, AnatomyObjectGroupFields);
            foreach (var entityType in ArrayItems(anatomy, "entity_types"))
                RejectUnknownFields(entityType, path, AnatomyEntityTypeFields, AnatomyEntityTypeFields);
        }
        foreach (var rawMetric in ArrayItems(root, "raw_metrics"))
            RejectUnknownFields(rawMetric, path, RawMetricFields, RawMetricFields);
    }

    static void RejectUnknownEntityFields(string text, string path)
    {
        using var document = JsonDocument.Parse(text);
        var root = document.RootElement;
        RejectDuplicateKeys(root, path);
        RejectUnknownFields(root, path, EntityFields, EntityRequired);
        foreach (var observation in ArrayItems(root, "observations").Concat(ArrayItems(root, "raw_values")))
        {
            RejectUnknownFields(observation, path, ObservationFields, ObservationRequired);
            RejectInvalidEnum(observation, path, "evidence_status", EvidenceStatusValues);
        }
        foreach (var spreadOverride in ArrayItems(root, "property_spreads"))
        {
            RejectUnknownFields(spreadOverride, path, PropertySpreadFields, PropertySpreadFields);
            RejectUnknownSpreadFields(spreadOverride, path);
        }
        if (!root.TryGetProperty("anatomy", out var anatomy) ||
            anatomy.ValueKind != JsonValueKind.Object)
            return;
        RejectUnknownFields(anatomy, path, AnatomyProfileFields, AnatomyProfileRequired);
        RejectInvalidEnum(anatomy, path, "evidence_status", EvidenceStatusValues);
        foreach (var obj in ArrayItems(anatomy, "objects"))
        {
            RejectUnknownFields(obj, path, AnatomyObjectFields, AnatomyObjectRequired);
            RejectInvalidEnum(obj, path, "evidence_status", EvidenceStatusValues);
            foreach (var entity in ArrayItems(obj, "entities"))
            {
                RejectUnknownFields(entity, path, AnatomyEntityFields, AnatomyEntityRequired);
                RejectInvalidEnum(entity, path, "evidence_status", EvidenceStatusValues);
            }
        }
    }

    static IEnumerable<JsonElement> ArrayItems(JsonElement element, string name)
    {
        if (element.ValueKind == JsonValueKind.Object &&
            element.TryGetProperty(name, out var array) &&
            array.ValueKind == JsonValueKind.Array)
            foreach (var item in array.EnumerateArray())
                yield return item;
    }

    static void RejectUnknownSpreadFields(JsonElement element, string path)
    {
        if (element.ValueKind == JsonValueKind.Object &&
            element.TryGetProperty("spread", out var spread) &&
            spread.ValueKind == JsonValueKind.Object)
        {
            RejectUnknownFields(spread, path, SpreadFields, SpreadFields);
            RejectInvalidEnum(spread, path, "evidence_status", EvidenceStatusValues);
        }
    }

    static void RejectUnknownFields(
        JsonElement element, string path, string[] allowed, string[]? required = null)
    {
        if (element.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException($"Očekáván objekt JSON v {path}.");
        foreach (var property in element.EnumerateObject())
            if (!allowed.Contains(property.Name, StringComparer.Ordinal))
                throw new InvalidDataException(
                    $"Neznámá položka {property.Name} v {path}. Volné části se do dat nepíšou, odvozují se podle R2-17.");
        foreach (string field in required ?? Array.Empty<string>())
            if (!element.TryGetProperty(field, out var value) ||
                value.ValueKind == JsonValueKind.Null)
                throw new InvalidDataException(
                    $"Chybí povinná položka {field} v {path}, výchozí hodnota se tiše nedosazuje.");
    }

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
        List<CategoryDto> Categories,
        AnatomyDefinitionDto? Anatomy = null,
        List<RawMetricDto>? RawMetrics = null);

    sealed record RawMetricDto(
        string Id,
        string GroupId,
        string Unit,
        double MinRawValue,
        double MaxRawValue);

    sealed record AnatomyDefinitionDto(
        List<AnatomyObjectGroupDto> ObjectGroups,
        List<AnatomyEntityTypeDto> EntityTypes,
        List<string> Functions,
        List<string> GripTypes,
        List<string> DefenseCodes);

    sealed record AnatomyObjectGroupDto(
        string Key,
        List<string> AllowedEntities,
        List<string> Variants);

    sealed record AnatomyEntityTypeDto(
        string Key,
        List<string> Variants);

    sealed record PropertyDto(
        string Id,
        List<MetricWeightDto> Metrics,
        AggregationMethod Aggregation = AggregationMethod.WeightedAverage,
        string? MovementEnvironment = null,
        SpreadDto? Spread = null,
        string? AppliesTo = null);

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
        List<PropertySpreadDto>? PropertySpreads = null,
        AnatomyProfileDto? Anatomy = null,
        List<ObservationDto>? RawValues = null);

    sealed record AnatomyProfileDto(
        string GripType,
        int GripCapablePartCount,
        List<AnatomyObjectDto> Objects,
        EvidenceStatus EvidenceStatus,
        string Source,
        bool NoTrunk = false);

    sealed record AnatomyObjectDto(
        string Group,
        string Variant,
        int Count,
        List<string> Functions,
        bool IsVital,
        string DefenseCode,
        List<AnatomyEntityDto> Entities,
        EvidenceStatus EvidenceStatus,
        string Source,
        string? Side = null,
        int? PairIndex = null,
        int? Order = null,
        double? OrientationDeg = null);

    sealed record AnatomyEntityDto(
        string Type,
        int CountPerObject,
        List<string> Functions,
        string DefenseCode,
        EvidenceStatus EvidenceStatus,
        string Source,
        string? Variant = null,
        List<string>? Abilities = null,
        Dictionary<string, double>? Parameters = null);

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
