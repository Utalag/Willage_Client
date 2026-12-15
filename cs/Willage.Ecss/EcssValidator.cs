namespace Willage.Ecss;

/// <summary>Validace modelu a katalogu proti lapsům a rozsahům sekce 8 plánu.</summary>
public static class EcssValidator
{
    /// <summary>Ověří model i katalog a vrátí nálezy v deterministickém pořadí.</summary>
    public static IReadOnlyList<ValidationIssue> Validate(EcssCatalog catalog, EcssModel model)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(model);
        var issues = new List<ValidationIssue>();

        if (string.IsNullOrWhiteSpace(model.Version))
            issues.Add(Error("model_version", "Model nemá verzi."));
        if (!double.IsFinite(model.MinimumCoverage) || model.MinimumCoverage < 0 || model.MinimumCoverage > 1)
            issues.Add(Error("minimum_coverage", "Minimální pokrytí musí být v rozsahu 0 až 1."));

        foreach (var group in model.Metrics.GroupBy(m => m.Id, StringComparer.Ordinal).Where(g => g.Count() > 1))
            issues.Add(Error("duplicate_metric", $"Metrika {group.Key} je definovaná vícekrát.", metricId: group.Key));
        foreach (var group in model.Properties.GroupBy(p => p.Id, StringComparer.Ordinal).Where(g => g.Count() > 1))
            issues.Add(Error("duplicate_property", $"Vlastnost {group.Key} je definovaná vícekrát.", propertyId: group.Key));
        foreach (var group in catalog.Entities.GroupBy(e => e.Id, StringComparer.Ordinal).Where(g => g.Count() > 1))
            issues.Add(Error("duplicate_entity", $"Entita {group.Key} je v katalogu vícekrát.", entityId: group.Key));

        var metricsById = new Dictionary<string, MetricDefinition>(StringComparer.Ordinal);
        foreach (var metric in model.Metrics)
        {
            metricsById.TryAdd(metric.Id, metric);
            ValidateMetric(metric, issues);
        }

        var propertyIds = model.Properties.Select(p => p.Id).ToHashSet(StringComparer.Ordinal);
        foreach (var metric in model.Metrics)
        {
            if (!propertyIds.Contains(metric.PropertyId))
                issues.Add(Error("metric_property", $"Metrika {metric.Id} patří do neznámé vlastnosti {metric.PropertyId}.", metricId: metric.Id, propertyId: metric.PropertyId));
            else if (!model.Properties.First(p => p.Id == metric.PropertyId).Metrics.Any(m => m.MetricId == metric.Id))
                issues.Add(Error("metric_not_in_property", $"Metrika {metric.Id} není započtená ve vlastnosti {metric.PropertyId}.", metricId: metric.Id, propertyId: metric.PropertyId));
        }

        foreach (var property in model.Properties)
        {
            ValidateSpread(property.Spread, issues, propertyId: property.Id);
            if (property.Metrics.Count == 0)
                issues.Add(Error("property_empty", $"Vlastnost {property.Id} nemá dílčí metriky.", propertyId: property.Id));
            if (property.Metrics.Any(m => !double.IsFinite(m.Weight) || m.Weight < 0) ||
                property.Metrics.Sum(m => m.Weight) <= 0)
                issues.Add(Error("property_weights", $"Vlastnost {property.Id} má neplatné váhy.", propertyId: property.Id));
            foreach (var group in property.Metrics.GroupBy(m => m.MetricId, StringComparer.Ordinal).Where(g => g.Count() > 1))
                issues.Add(Error("duplicate_property_metric", $"Metrika {group.Key} je ve vlastnosti {property.Id} započtená vícekrát.", metricId: group.Key, propertyId: property.Id));
            foreach (var weight in property.Metrics)
            {
                if (!metricsById.TryGetValue(weight.MetricId, out var metric))
                    issues.Add(Error("property_metric", $"Vlastnost {property.Id} odkazuje na neznámou metriku {weight.MetricId}.", metricId: weight.MetricId, propertyId: property.Id));
                else if (!string.Equals(metric.PropertyId, property.Id, StringComparison.Ordinal))
                    issues.Add(Error("metric_overlap", $"Metrika {weight.MetricId} patří do vlastnosti {metric.PropertyId}, ne do {property.Id}. Dvojí započtení není povolené.", metricId: weight.MetricId, propertyId: property.Id));
            }
            if (string.Equals(property.Id, "intelligence", StringComparison.Ordinal))
            {
                foreach (var weight in property.Metrics)
                {
                    if (weight.MetricId.Contains("smell", StringComparison.Ordinal) ||
                        weight.MetricId.Contains("vision", StringComparison.Ordinal) ||
                        weight.MetricId.Contains("hearing", StringComparison.Ordinal) ||
                        weight.MetricId.Contains("range", StringComparison.Ordinal))
                        issues.Add(Error("intelligence_sense_overlap", $"Metrika {weight.MetricId} přebírá dosah nebo citlivost smyslu do Inteligence (E1-19).", metricId: weight.MetricId, propertyId: property.Id));
                }
            }
        }

        var categories = model.Categories.OrderBy(c => c.MinScore).ToArray();
        for (int i = 0; i < categories.Length; i++)
        {
            var category = categories[i];
            if (!double.IsFinite(category.MinScore) || !double.IsFinite(category.MaxScore) ||
                category.MinScore < 0 || category.MaxScore > 1000 || category.MinScore > category.MaxScore)
                issues.Add(Error("category_range", $"Kategorie {category.Id} má neplatné pásmo.", propertyId: category.Id));
            if (i > 0 && category.MinScore <= categories[i - 1].MaxScore)
                issues.Add(Error("category_overlap", $"Kategorie {category.Id} se překrývá s předchozí kategorií.", propertyId: category.Id));
        }

        foreach (var entity in catalog.Entities.OrderBy(e => e.Id, StringComparer.Ordinal))
            ValidateEntity(entity, model, metricsById, issues);

        if (!issues.Any(i => i.Severity == ValidationSeverity.Error))
        {
            var evaluations = EcssEvaluator.Evaluate(catalog, model);
            var entitiesById = catalog.Entities.ToDictionary(e => e.Id, StringComparer.Ordinal);
            foreach (var evaluation in evaluations)
            {
                var entity = entitiesById[evaluation.EntityId];
                foreach (var property in evaluation.PropertyScores)
                {
                    if (!property.IsApplicable) continue;
                    if (property.Score is null)
                    {
                        issues.Add(new ValidationIssue(ValidationSeverity.Warning, "property_unknown",
                            $"Entita {entity.Id} nemá známé skóre vlastnosti {property.PropertyId}.", entity.Id, PropertyId: property.PropertyId));
                        continue;
                    }
                    if (property.IsProvisional)
                        issues.Add(new ValidationIssue(ValidationSeverity.Warning, "coverage_provisional",
                            $"Skóre vlastnosti {property.PropertyId} entity {entity.Id} je provizorní, pokrytí {property.Coverage:0.00} je pod minimem {model.MinimumCoverage:0.00}.", entity.Id, PropertyId: property.PropertyId));
                    ValidateCeiling(entity, property, issues);
                    ValidateRange(entity, property, model, issues);
                }
            }
            // Překryv rozsahů sám není laps (E1-36), validace ho jen počítá.
            foreach (var group in EcssRanges.Overlaps(evaluations).GroupBy(o => o.PropertyId, StringComparer.Ordinal))
                issues.Add(new ValidationIssue(ValidationSeverity.Info, "range_overlap",
                    $"Rozsahy individuality vlastnosti {group.Key} se překrývají u {group.Count()} dvojic entit, pořadí určuje index.",
                    PropertyId: group.Key));
        }

        return issues
            .OrderBy(i => i.Severity)
            .ThenBy(i => i.Code, StringComparer.Ordinal)
            .ThenBy(i => i.EntityId, StringComparer.Ordinal)
            .ThenBy(i => i.PropertyId, StringComparer.Ordinal)
            .ThenBy(i => i.MetricId, StringComparer.Ordinal)
            .ToArray();
    }

    // Strop skóre vlastnosti podle P1 a rozhodnutí Q1: vyhodnocení skóre
    // nad stropem ořízne s příznakem. Biologický referenční specialista
    // dostane jen informaci, ostatní entity bez označení anomálie chybu.
    // Humanoid je vždy pod stropem 700, i referenční (pracovní výklad Q1).
    static void ValidateCeiling(EcssEntity entity, PropertyScore property, List<ValidationIssue> issues)
    {
        if (!property.WasCeilingClipped || entity.AllowAnomaly) return;
        double ceiling = EcssRanges.CeilingFor(entity);
        string original = property.UnclippedScore is { } raw ? raw.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) : "?";
        if (!entity.IsHumanoid && entity.IsReferenceSpecialist)
            issues.Add(new ValidationIssue(ValidationSeverity.Info, "property_ceiling_clipped",
                $"Skóre vlastnosti {property.PropertyId} biologického specialisty {entity.Id} je oříznuté na strop {ceiling:0} z {original} (P1).",
                entity.Id, PropertyId: property.PropertyId));
        else if (entity.IsHumanoid)
            issues.Add(Error("humanoid_ceiling", $"Humanoidní entita {entity.Id} překračuje strop 700 ve vlastnosti {property.PropertyId} bez označení anomálie, skóre {original} je oříznuté na strop.", entity.Id, propertyId: property.PropertyId));
        else
            issues.Add(Error("biological_ceiling", $"Biologická entita {entity.Id} mimo referenční specialisty překračuje strop 800 ve vlastnosti {property.PropertyId} bez označení anomálie, skóre {original} je oříznuté na strop.", entity.Id, propertyId: property.PropertyId));
    }

    // Pracovní práh příliš širokého rozsahu v bodech skóre (E1-36),
    // šířky z prototypu jsou 35 až 50, práh není rozhodnutí Jana.
    const double WideSpreadPoints = 100;

    static void ValidateSpread(
        ScoreSpread? spread, List<ValidationIssue> issues,
        string? entityId = null, string? metricId = null, string? propertyId = null)
    {
        if (spread is null) return;
        if (!double.IsFinite(spread.Points) || spread.Points < 0 || spread.Points > 1000)
            issues.Add(Error("spread_range", "Rozptyl individuality musí být v rozsahu 0 až 1000 bodů skóre.", entityId, metricId, propertyId));
        if (string.IsNullOrWhiteSpace(spread.Source))
            issues.Add(Error("spread_provenance", "Rozptyl individuality nemá provenienci.", entityId, metricId, propertyId));
    }

    static void ValidateRange(
        EcssEntity entity, PropertyScore property, EcssModel model, List<ValidationIssue> issues)
    {
        if (property.Range is not { } range || property.Score is not { } score) return;
        double ceiling = EcssRanges.CeilingFor(entity);
        // Skóre oříznuté stropem už hlásí ValidateCeiling, rozsah se proto
        // u téže vlastnosti nehlásí podruhé.
        if (!entity.AllowAnomaly && !property.WasCeilingClipped && score + range.SpreadPoints > ceiling)
            issues.Add(new ValidationIssue(ValidationSeverity.Warning, "range_ceiling_clipped",
                $"Rozsah vlastnosti {property.PropertyId} entity {entity.Id} přesahuje strop {ceiling:0} a horní mez je oříznutá na {range.MaxScore:0.#}.",
                entity.Id, PropertyId: property.PropertyId));
        if (range.SpreadPoints > WideSpreadPoints)
            issues.Add(new ValidationIssue(ValidationSeverity.Warning, "range_too_wide",
                $"Rozsah vlastnosti {property.PropertyId} entity {entity.Id} má rozptyl {range.SpreadPoints:0.#} bodů, průměr přestává druh popisovat (pracovní práh {WideSpreadPoints:0}).",
                entity.Id, PropertyId: property.PropertyId));
        var categories = model.Categories.OrderBy(c => c.MinScore).ToArray();
        int Band(double value) => Array.FindIndex(categories, c => value >= c.MinScore && value <= c.MaxScore);
        int indexBand = Band(score);
        int minBand = Band(range.MinScore);
        int maxBand = Band(range.MaxScore);
        if (indexBand >= 0 && minBand >= 0 && maxBand >= 0 &&
            (indexBand - minBand >= 2 || maxBand - indexBand >= 2))
            issues.Add(new ValidationIssue(ValidationSeverity.Warning, "range_category_span",
                $"Rozsah vlastnosti {property.PropertyId} entity {entity.Id} opouští kategorii druhu o celé pásmo.",
                entity.Id, PropertyId: property.PropertyId));
    }

    static void ValidateMetric(MetricDefinition metric, List<ValidationIssue> issues)
    {
        ValidateSpread(metric.Spread, issues, metricId: metric.Id, propertyId: metric.PropertyId);
        if (metric.Direction is MetricDirection.OptimalInterval or MetricDirection.Categorical)
            issues.Add(Error("metric_direction_deferred", $"Směr metriky {metric.Id} je v 1A odložený a validace ho odmítá.", metricId: metric.Id));
        if (!double.IsFinite(metric.MinRawValue) || !double.IsFinite(metric.MaxRawValue) || metric.MinRawValue > metric.MaxRawValue)
            issues.Add(Error("metric_range", $"Metrika {metric.Id} má neplatný povolený rozsah.", metricId: metric.Id));
        if (metric.Anchors.Count < 2)
        {
            issues.Add(Error("metric_anchors", $"Metrika {metric.Id} musí mít aspoň dvě kotvy.", metricId: metric.Id));
            return;
        }
        foreach (var anchor in metric.Anchors)
        {
            if (!double.IsFinite(anchor.RawValue) || !double.IsFinite(anchor.Score) || anchor.Score < 0 || anchor.Score > 1000)
                issues.Add(Error("anchor_range", $"Kotva metriky {metric.Id} má neplatnou hodnotu nebo skóre.", metricId: metric.Id));
            if (string.IsNullOrWhiteSpace(anchor.Source))
                issues.Add(Error("anchor_provenance", $"Kotva metriky {metric.Id} nemá provenienci.", metricId: metric.Id));
        }
        var ordered = metric.Direction == MetricDirection.LowerIsBetter
            ? metric.Anchors.OrderByDescending(a => a.RawValue).ToArray()
            : metric.Anchors.OrderBy(a => a.RawValue).ToArray();
        for (int i = 1; i < ordered.Length; i++)
        {
            bool rawMonotonic = metric.Direction == MetricDirection.LowerIsBetter
                ? ordered[i].RawValue < ordered[i - 1].RawValue
                : ordered[i].RawValue > ordered[i - 1].RawValue;
            if (!rawMonotonic || ordered[i].Score <= ordered[i - 1].Score)
                issues.Add(Error("anchor_monotonic", $"Kotvy metriky {metric.Id} nejsou monotónní podle směru metriky.", metricId: metric.Id));
        }
    }

    static void ValidateEntity(
        EcssEntity entity,
        EcssModel model,
        IReadOnlyDictionary<string, MetricDefinition> metricsById,
        List<ValidationIssue> issues)
    {
        foreach (var group in (entity.PropertySpreads ?? Array.Empty<PropertySpreadOverride>())
                     .GroupBy(o => o.PropertyId, StringComparer.Ordinal).Where(g => g.Count() > 1))
            issues.Add(Error("duplicate_property_spread", $"Entita {entity.Id} má přepis rozptylu vlastnosti {group.Key} vícekrát.", entity.Id, propertyId: group.Key));
        foreach (var spreadOverride in entity.PropertySpreads ?? Array.Empty<PropertySpreadOverride>())
        {
            if (!model.Properties.Any(p => string.Equals(p.Id, spreadOverride.PropertyId, StringComparison.Ordinal)))
                issues.Add(Error("property_spread_unknown", $"Entita {entity.Id} přepisuje rozptyl neznámé vlastnosti {spreadOverride.PropertyId}.", entity.Id, propertyId: spreadOverride.PropertyId));
            ValidateSpread(spreadOverride.Spread, issues, entity.Id, propertyId: spreadOverride.PropertyId);
        }

        foreach (var group in entity.Observations.GroupBy(o => o.MetricId, StringComparer.Ordinal).Where(g => g.Count() > 1))
            issues.Add(Error("duplicate_observation", $"Entita {entity.Id} má metriku {group.Key} vícekrát.", entity.Id, group.Key));

        foreach (var observation in entity.Observations)
        {
            if (!metricsById.TryGetValue(observation.MetricId, out var metric))
            {
                issues.Add(Error("unknown_metric", $"Entita {entity.Id} má neznámou metriku {observation.MetricId}.", entity.Id, observation.MetricId));
                continue;
            }
            if (!string.Equals(observation.Unit, metric.Unit, StringComparison.Ordinal))
                issues.Add(Error("unit_mismatch", $"Jednotka metriky {observation.MetricId} entity {entity.Id} neodpovídá definici modelu.", entity.Id, observation.MetricId));
            if (!double.IsFinite(observation.Value) || observation.Value < metric.MinRawValue || observation.Value > metric.MaxRawValue)
                issues.Add(Error("value_range", $"Hodnota metriky {observation.MetricId} entity {entity.Id} je mimo povolený rozsah.", entity.Id, observation.MetricId));
            if (string.IsNullOrWhiteSpace(observation.Source))
                issues.Add(Error("value_provenance", $"Hodnota metriky {observation.MetricId} entity {entity.Id} nemá provenienci.", entity.Id, observation.MetricId));
            if (observation.ModelVersion is not null && !string.Equals(observation.ModelVersion, model.Version, StringComparison.Ordinal))
                issues.Add(new ValidationIssue(ValidationSeverity.Warning, "value_model_version",
                    $"Hodnota metriky {observation.MetricId} entity {entity.Id} byla zapsaná vůči jiné verzi modelu.", entity.Id, observation.MetricId));
        }

        foreach (var property in model.Properties.Where(p => p.MovementEnvironment is not null))
        {
            bool applicable = entity.MovementEnvironments.Contains(property.MovementEnvironment!, StringComparer.Ordinal);
            var metricIds = property.Metrics.Select(m => m.MetricId).ToHashSet(StringComparer.Ordinal);
            bool hasValues = entity.Observations.Any(o => metricIds.Contains(o.MetricId));
            if (!applicable && hasValues)
                issues.Add(Error("movement_environment_values", $"Entita {entity.Id} má hodnoty prostředí {property.MovementEnvironment}, ale nemá ho mezi prostředími pohybu.", entity.Id, propertyId: property.Id));
            if (applicable && !hasValues)
                issues.Add(Error("movement_environment_missing", $"Entita {entity.Id} tvrdí prostředí {property.MovementEnvironment}, ale všechny jeho metriky chybí.", entity.Id, propertyId: property.Id));
        }

        ValidateSpeedOrder(entity, issues, "walk_speed_ms", "trot_speed_ms", "run_speed_ms", "sprint_speed_ms");
        ValidateSpeedOrder(entity, issues, "flight_cruise_speed_ms", "flight_max_speed_ms");
        ValidateSpeedOrder(entity, issues, "swim_cruise_speed_ms", "swim_max_speed_ms");
    }

    static void ValidateSpeedOrder(EcssEntity entity, List<ValidationIssue> issues, params string[] metricIds)
    {
        var values = entity.Observations
            .GroupBy(o => o.MetricId, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First().Value, StringComparer.Ordinal);
        double? previous = null;
        string? previousId = null;
        foreach (var metricId in metricIds)
        {
            if (!values.TryGetValue(metricId, out var value)) continue;
            if (value <= 0)
                issues.Add(Error("speed_positive", $"Rychlost {metricId} entity {entity.Id} musí být kladná.", entity.Id, metricId));
            if (previous.HasValue && value < previous.Value)
                issues.Add(Error("speed_order", $"Pořadí rychlostí entity {entity.Id} je porušené: {metricId} je menší než {previousId}.", entity.Id, metricId));
            previous = value;
            previousId = metricId;
        }
    }

    static ValidationIssue Error(string code, string message, string? entityId = null, string? metricId = null, string? propertyId = null) =>
        new(ValidationSeverity.Error, code, message, entityId, metricId, propertyId);
}
