using System.Globalization;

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

        var rawMetricsById = new Dictionary<string, RawMetricDefinition>(StringComparer.Ordinal);
        foreach (var rawMetric in model.RawMetrics ?? Array.Empty<RawMetricDefinition>())
        {
            if (!rawMetricsById.TryAdd(rawMetric.Id, rawMetric))
                issues.Add(Error("duplicate_raw_metric", $"Neskorovaná metrika {rawMetric.Id} je definovaná vícekrát.", metricId: rawMetric.Id));
            if (metricsById.ContainsKey(rawMetric.Id))
                issues.Add(Error("raw_metric_overlap", $"Neskorovaná metrika {rawMetric.Id} se překrývá se skórovanou metrikou.", metricId: rawMetric.Id));
            if (string.IsNullOrWhiteSpace(rawMetric.GroupId) || string.IsNullOrWhiteSpace(rawMetric.Unit) ||
                !double.IsFinite(rawMetric.MinRawValue) || !double.IsFinite(rawMetric.MaxRawValue) ||
                rawMetric.MinRawValue > rawMetric.MaxRawValue)
                issues.Add(Error("raw_metric_range", $"Neskorovaná metrika {rawMetric.Id} nemá skupinu, jednotku nebo platný povolený rozsah.", metricId: rawMetric.Id));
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
            if (!Enum.IsDefined(property.Aggregation))
                issues.Add(Error("property_aggregation", $"Vlastnost {property.Id} má nedefinovanou agregační metodu.", propertyId: property.Id));
            ValidateSpread(property.Spread, issues, propertyId: property.Id);
            if (property.AppliesTo is not null && property.AppliesTo != "humanoid")
                issues.Add(Error("property_applicability", $"Vlastnost {property.Id} má neznámou aplikovatelnost {property.AppliesTo}.", propertyId: property.Id));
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

        ValidateAnatomyDefinition(model, issues);

        foreach (var entity in catalog.Entities.OrderBy(e => e.Id, StringComparer.Ordinal))
            ValidateEntity(entity, model, metricsById, rawMetricsById, issues);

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
                            FormattableString.Invariant($"Skóre vlastnosti {property.PropertyId} entity {entity.Id} je provizorní, pokrytí {property.Coverage:0.00} je pod minimem {model.MinimumCoverage:0.00}."), entity.Id, PropertyId: property.PropertyId));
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
                FormattableString.Invariant($"Skóre vlastnosti {property.PropertyId} biologického specialisty {entity.Id} je oříznuté na strop {ceiling:0} z {original} (P1)."),
                entity.Id, PropertyId: property.PropertyId));
        else if (entity.IsHumanoid)
            issues.Add(Error("humanoid_ceiling", $"Humanoidní entita {entity.Id} překračuje strop 700 ve vlastnosti {property.PropertyId} bez označení anomálie, skóre {original} je oříznuté na strop.", entity.Id, propertyId: property.PropertyId));
        else
            issues.Add(Error("biological_ceiling", $"Biologická entita {entity.Id} mimo referenční specialisty překračuje strop 800 ve vlastnosti {property.PropertyId} bez označení anomálie, skóre {original} je oříznuté na strop.", entity.Id, propertyId: property.PropertyId));
    }

    /// <summary>
    /// Pracovní práh příliš širokého rozsahu v bodech skóre (E1-36),
    /// šířky z prototypu jsou 35 až 50, práh není rozhodnutí Jana.
    /// Hodnotu hlídá test konstant podle R2-09.
    /// </summary>
    public const double WideSpreadPoints = 100;

    /// <summary>
    /// Pracovní práh lapsu anatomie proti rozměrům: sprint v délkách
    /// těla za sekundu, délka těla je větší z typické výšky a délky.
    /// Není to rozhodnutí Jana, jen pracovní provedení F1.A2, hodnotu
    /// hlídá test konstant podle R2-09.
    /// </summary>
    public const double MaxSprintBodyLengthsPerSecond = 30;

    /// <summary>
    /// Pracovní práh lapsu anatomie proti hmotnosti: entita s křídly
    /// těžší než práh se hlásí jako laps, let je odložený podle R2-05
    /// a práh jen povrchuje nepoměr křídel a hmotnosti. Není to
    /// rozhodnutí Jana, hodnotu hlídá test konstant podle R2-09.
    /// </summary>
    public const double WingedMassWarningKg = 30;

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
                FormattableString.Invariant($"Rozsah vlastnosti {property.PropertyId} entity {entity.Id} přesahuje strop {ceiling:0} a horní mez je oříznutá na {range.MaxScore:0.#}."),
                entity.Id, PropertyId: property.PropertyId));
        if (range.SpreadPoints > WideSpreadPoints)
            issues.Add(new ValidationIssue(ValidationSeverity.Warning, "range_too_wide",
                FormattableString.Invariant($"Rozsah vlastnosti {property.PropertyId} entity {entity.Id} má rozptyl {range.SpreadPoints:0.#} bodů, průměr přestává druh popisovat (pracovní práh {WideSpreadPoints:0})."),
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
        if (!Enum.IsDefined(metric.Direction))
            issues.Add(Error("metric_direction", $"Metrika {metric.Id} má nedefinovaný směr.", metricId: metric.Id));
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
            if (string.IsNullOrWhiteSpace(anchor.Source) || !Enum.IsDefined(anchor.EvidenceStatus))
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
        IReadOnlyDictionary<string, RawMetricDefinition> rawMetricsById,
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
            if (metric.Direction == MetricDirection.LowerIsBetter &&
                double.IsFinite(observation.Value) && observation.Value <= 0)
                issues.Add(Error("value_positive", $"Hodnota metriky {observation.MetricId} entity {entity.Id} musí být kladná, nula u metriky nižší-je-lepší by dala špičkové skóre a neznámá hodnota se nezapisuje jako nula.", entity.Id, observation.MetricId));
            if (string.IsNullOrWhiteSpace(observation.Source) || !Enum.IsDefined(observation.EvidenceStatus))
                issues.Add(Error("value_provenance", $"Hodnota metriky {observation.MetricId} entity {entity.Id} nemá provenienci.", entity.Id, observation.MetricId));
            if (observation.ModelVersion is not null && !string.Equals(observation.ModelVersion, model.Version, StringComparison.Ordinal))
                issues.Add(new ValidationIssue(ValidationSeverity.Warning, "value_model_version",
                    $"Hodnota metriky {observation.MetricId} entity {entity.Id} byla zapsaná vůči jiné verzi modelu.", entity.Id, observation.MetricId));
        }

        foreach (var property in model.Properties.Where(p => p.AppliesTo == "humanoid" && !entity.IsHumanoid))
        {
            var metricIds = property.Metrics.Select(m => m.MetricId).ToHashSet(StringComparer.Ordinal);
            if (entity.Observations.Any(o => metricIds.Contains(o.MetricId)))
                issues.Add(Error("property_not_applicable_values", $"Entita {entity.Id} není humanoid, ale má hodnoty vlastnosti {property.Id} jen pro humanoidy.", entity.Id, propertyId: property.Id));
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

        foreach (var group in (entity.RawValues ?? Array.Empty<RawObservation>())
                     .GroupBy(o => o.MetricId, StringComparer.Ordinal).Where(g => g.Count() > 1))
            issues.Add(Error("duplicate_raw_value", $"Entita {entity.Id} má neskorovanou metriku {group.Key} vícekrát.", entity.Id, group.Key));
        foreach (var observation in entity.RawValues ?? Array.Empty<RawObservation>())
        {
            if (!rawMetricsById.TryGetValue(observation.MetricId, out var rawMetric))
            {
                issues.Add(Error("unknown_raw_metric", $"Entita {entity.Id} má neznámou neskorovanou metriku {observation.MetricId}.", entity.Id, observation.MetricId));
                continue;
            }
            if (!string.Equals(observation.Unit, rawMetric.Unit, StringComparison.Ordinal))
                issues.Add(Error("raw_unit_mismatch", $"Jednotka neskorované metriky {observation.MetricId} entity {entity.Id} neodpovídá definici modelu.", entity.Id, observation.MetricId));
            if (!double.IsFinite(observation.Value) || observation.Value < rawMetric.MinRawValue || observation.Value > rawMetric.MaxRawValue)
                issues.Add(Error("raw_value_range", $"Hodnota neskorované metriky {observation.MetricId} entity {entity.Id} je mimo povolený rozsah.", entity.Id, observation.MetricId));
            if (double.IsFinite(observation.Value) && observation.Value <= 0)
                issues.Add(Error("raw_value_positive", $"Hodnota neskorované metriky {observation.MetricId} entity {entity.Id} musí být kladná, neznámá hodnota se nezapisuje jako nula.", entity.Id, observation.MetricId));
            if (string.IsNullOrWhiteSpace(observation.Source) || !Enum.IsDefined(observation.EvidenceStatus))
                issues.Add(Error("raw_value_provenance", $"Hodnota neskorované metriky {observation.MetricId} entity {entity.Id} nemá provenienci.", entity.Id, observation.MetricId));
            if (observation.ModelVersion is not null && !string.Equals(observation.ModelVersion, model.Version, StringComparison.Ordinal))
                issues.Add(new ValidationIssue(ValidationSeverity.Warning, "raw_value_model_version",
                    $"Hodnota neskorované metriky {observation.MetricId} entity {entity.Id} byla zapsaná vůči jiné verzi modelu.", entity.Id, observation.MetricId));
        }

        ValidateAnatomy(entity, model, issues);
        ValidateLapses(entity, issues);

        ValidateSpeedOrder(entity, issues, "walk_speed_ms", "trot_speed_ms", "run_speed_ms", "sprint_speed_ms");
        ValidateSpeedOrder(entity, issues, "flight_cruise_speed_ms", "flight_max_speed_ms");
        ValidateSpeedOrder(entity, issues, "swim_cruise_speed_ms", "swim_max_speed_ms");
    }

    // Lapsy F1.5 jsou podle R2-11 varování, ne chyby: katalog je
    // pracovní kalibrace a laps má být vidět, ne blokovat generování.
    // Pořadí rychlostí zůstává chybou beze změny.
    static void ValidateLapses(EcssEntity entity, List<ValidationIssue> issues)
    {
        var raw = (entity.RawValues ?? Array.Empty<RawObservation>())
            .GroupBy(o => o.MetricId, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First().Value, StringComparer.Ordinal);
        double? Raw(string id) => raw.TryGetValue(id, out var value) ? value : null;
        static string Num(double? value) => value?.ToString("0.###", CultureInfo.InvariantCulture) ?? "neznamo";
        void Warn(string code, string message, string metricId) =>
            issues.Add(new ValidationIssue(ValidationSeverity.Warning, code, message, entity.Id, metricId));

        if (Raw("stomach_capacity_kj") is { } stomach && Raw("daily_energy_kj") is { } daily && stomach < daily)
            Warn("lapse_stomach_below_daily_energy",
                $"Entita {entity.Id} má kapacitu žaludku {Num(stomach)} kJ pod denní energií {Num(daily)} kJ, laps výživy.",
                "stomach_capacity_kj");
        if (Raw("intake_rate_kj_per_hour") is { } intake && Raw("stomach_capacity_kj") is { } capacity &&
            Raw("stomach_emptying_hours") is { } emptying && emptying > 0 && intake <= capacity / emptying)
            Warn("lapse_intake_below_digestion",
                $"Entita {entity.Id} má rychlost příjmu {Num(intake)} kJ/h nejvýš na úrovni toku trávení {Num(capacity / emptying)} kJ/h, laps výživy.",
                "intake_rate_kj_per_hour");
        if (Raw("stomach_capacity_kj") is { } stomachCapacity && Raw("stomach_emptying_hours") is { } emptyingHours &&
            Raw("daily_energy_kj") is { } dailyEnergy && emptyingHours > 0 &&
            stomachCapacity / emptyingHours * 24 < dailyEnergy)
            Warn("lapse_digestion_below_daily_energy",
                $"Entita {entity.Id} má průtok trávení {Num(stomachCapacity / emptyingHours * 24)} kJ za den pod denní energií {Num(dailyEnergy)} kJ, laps výživy.",
                "stomach_capacity_kj");
        var vision = entity.Observations.FirstOrDefault(o => o.MetricId == "vision_range_m")?.Value;
        if (Raw("flee_safe_distance_m") is { } flee && vision is { } visionRange && flee < visionRange)
            Warn("lapse_flee_below_vision",
                $"Entita {entity.Id} má bezpečnou vzdálenost útěku {Num(flee)} m pod dosahem zraku {Num(visionRange)} m, laps bezpečné vzdálenosti.",
                "flee_safe_distance_m");
        foreach (var (typical, min, max) in new[]
                 {
                     ("mass_kg", "mass_min_kg", "mass_max_kg"),
                     ("height_m", "height_min_m", "height_max_m"),
                     ("length_m", "length_min_m", "length_max_m"),
                 })
        {
            if (Raw(min) is { } low && Raw(max) is { } high && low > high)
                issues.Add(Error("raw_range_order",
                    $"Entita {entity.Id} má rozsah {min} až {max} obrácený, minimum je nad maximem.", entity.Id, min));
            if (Raw(typical) is { } value &&
                ((Raw(min) is { } lo && value < lo) || (Raw(max) is { } hi && value > hi)))
                Warn("lapse_typical_outside_range",
                    $"Entita {entity.Id} má typickou hodnotu {typical} {Num(value)} mimo rozsah {Num(Raw(min))} až {Num(Raw(max))}, laps rozměrů.",
                    typical);
        }
    }

    // Slovník anatomie je data modelu (F1.A1): klíče bez diakritiky
    // podle R2-23 a bez duplicit, jinak profil nejde věcně ověřit.
    static void ValidateAnatomyDefinition(EcssModel model, List<ValidationIssue> issues)
    {
        if (model.Anatomy is not { } definition) return;
        foreach (var (name, keys) in new[]
                 {
                     ("typy částí", definition.PartTypes),
                     ("funkce", definition.Functions),
                     ("typy úchopu", definition.GripTypes),
                     ("kódy obrany", definition.DefenseCodes),
                 })
        {
            if (keys.Count == 0)
                issues.Add(Error("anatomy_definition_empty", $"Slovník anatomie nemá žádné {name}."));
            foreach (var key in keys)
                if (!EcssAnatomy.IsValidKey(key))
                    issues.Add(Error("anatomy_key", $"Klíč anatomie {key} ({name}) nemá tvar podle R2-23."));
            foreach (var group in keys.GroupBy(k => k, StringComparer.Ordinal).Where(g => g.Count() > 1))
                issues.Add(Error("anatomy_definition_duplicate",
                    $"Klíč anatomie {group.Key} ({name}) je ve slovníku vícekrát."));
        }
    }

    // Validace profilu anatomie podle F1.A2: neznámé kódy, počty
    // a konzistence úchopu jsou chyby, lapsy a chybějící vitální část
    // varování podle R2-11 a R2-16b. Pravidlo nejvýš podle R2-27:
    // deklarovaný počet částí schopných úchopu větší než součet částí
    // s funkcí úchopu je chyba, menší nebo rovný je platný bez varování.
    static void ValidateAnatomy(EcssEntity entity, EcssModel model, List<ValidationIssue> issues)
    {
        if (entity.Anatomy is not { } profile)
        {
            if (model.Anatomy is not null)
                issues.Add(Error("anatomy_missing",
                    $"Entita {entity.Id} nemá anatomický profil, ačkoli model slovník anatomie má (F1.A3).", entity.Id));
            return;
        }
        if (model.Anatomy is not { } definition)
        {
            issues.Add(Error("anatomy_model_missing",
                $"Entita {entity.Id} má anatomický profil, ale model nemá slovník anatomie.", entity.Id));
            return;
        }

        if (!definition.GripTypes.Contains(profile.GripType, StringComparer.Ordinal))
            issues.Add(Error("anatomy_grip_type",
                $"Entita {entity.Id} má neznámý typ úchopu {profile.GripType}.", entity.Id));
        if (profile.GripCapablePartCount < 0)
            issues.Add(Error("anatomy_grip_count",
                $"Počet částí schopných úchopu entity {entity.Id} není celé nezáporné číslo.", entity.Id));
        if (string.IsNullOrWhiteSpace(profile.Source))
            issues.Add(Error("anatomy_provenance",
                $"Anatomický profil entity {entity.Id} nemá provenienci.", entity.Id));
        if (string.Equals(profile.GripType, EcssAnatomy.NoGripType, StringComparison.Ordinal) &&
            profile.GripCapablePartCount != 0)
            issues.Add(Error("anatomy_grip_none",
                $"Entita {entity.Id} má typ úchopu zadny, ale nenulový počet částí schopných úchopu.", entity.Id));

        foreach (var part in profile.Parts)
        {
            if (!definition.PartTypes.Contains(part.Type, StringComparer.Ordinal))
                issues.Add(Error("anatomy_part_type",
                    $"Entita {entity.Id} má neznámý typ části {part.Type}.", entity.Id));
            if (part.Count < 0)
                issues.Add(Error("anatomy_part_count",
                    $"Počet části {part.Type} entity {entity.Id} není celé nezáporné číslo.", entity.Id));
            foreach (var function in part.Functions)
                if (!definition.Functions.Contains(function, StringComparer.Ordinal))
                    issues.Add(Error("anatomy_function",
                        $"Část {part.Type} entity {entity.Id} má neznámou funkci {function}.", entity.Id));
            foreach (var group in part.Functions.GroupBy(f => f, StringComparer.Ordinal).Where(g => g.Count() > 1))
                issues.Add(Error("anatomy_function_duplicate",
                    $"Část {part.Type} entity {entity.Id} má funkci {group.Key} vícekrát.", entity.Id));
            if (!definition.DefenseCodes.Contains(part.DefenseCode, StringComparer.Ordinal))
                issues.Add(Error("anatomy_defense_code",
                    $"Část {part.Type} entity {entity.Id} má neznámý kód obrany {part.DefenseCode}.", entity.Id));
            if (string.IsNullOrWhiteSpace(part.Source))
                issues.Add(Error("anatomy_provenance",
                    $"Část {part.Type} entity {entity.Id} nemá provenienci.", entity.Id));
        }

        int gripParts = EcssAnatomy.GripPartCount(profile);
        if (profile.GripCapablePartCount > gripParts)
            issues.Add(Error("anatomy_grip_count_exceeds",
                $"Entita {entity.Id} deklaruje {profile.GripCapablePartCount} částí schopných úchopu, " +
                $"ale částí s funkcí uchop je jen {gripParts} (R2-27).", entity.Id));

        if (!profile.Parts.Any(p => p.IsVital && p.Count > 0))
            issues.Add(new ValidationIssue(ValidationSeverity.Warning, "anatomy_no_vital",
                $"Anatomický profil entity {entity.Id} nemá vitální část (R2-16b).", entity.Id));

        bool hasGroundSpeed = entity.Observations.Any(o =>
            o.MetricId is "walk_speed_ms" or "trot_speed_ms" or "run_speed_ms" or "sprint_speed_ms" &&
            o.Value > 0);
        bool hasMovementPart = profile.Parts.Any(p => p.Count > 0 &&
            p.Functions.Contains(EcssAnatomy.MovementFunction, StringComparer.Ordinal));
        if (hasGroundSpeed && !hasMovementPart)
            issues.Add(new ValidationIssue(ValidationSeverity.Warning, "anatomy_no_movement",
                $"Entita {entity.Id} má rychlost po zemi, ale žádnou část s funkcí pohyb.", entity.Id));

        ValidateAnatomyLapses(entity, profile, definition, issues);
    }

    // Lapsy anatomie proti rozměrům a částem podle F1.A2, pracovní
    // provedení zapsané v plánu řezu 2: Jan rozhodl laps dodělat v 2A,
    // konkrétní pravidla a prahy jsou návrh, ne jeho rozhodnutí.
    // Vše je varování podle R2-11. Chybí-li oba rozměry nebo metrika,
    // laps se nezakládá, neznámá hodnota není nula, chybí-li jeden
    // rozměr, použije se druhý. Více hlav se nehlásí, fantazijní tvor
    // může být vědomý, ostatní fantazijní tvary varování povrchuje
    // k prohlédnutí. Prahy rozměrů se u anomálie nehlásí.
    static void ValidateAnatomyLapses(
        EcssEntity entity, AnatomyProfile profile, AnatomyDefinition definition, List<ValidationIssue> issues)
    {
        // Záporné počty a neznámé kódy už hlásí chyby výše, laps nad
        // neplatným profilem by byl šum. Pravidlo zná jen dnešních 12
        // typů částí, nový typ přidaný úpravou dat modelu laps
        // nepokrývá, dokud se pravidlo nerozšíří, viz plán řezu 2.
        if (profile.Parts.Any(p => p.Count < 0) || profile.GripCapablePartCount < 0) return;
        if (!definition.GripTypes.Contains(profile.GripType, StringComparer.Ordinal) ||
            profile.Parts.Any(part => !definition.PartTypes.Contains(part.Type, StringComparer.Ordinal) ||
                !definition.DefenseCodes.Contains(part.DefenseCode, StringComparer.Ordinal) ||
                part.Functions.Any(f => !definition.Functions.Contains(f, StringComparer.Ordinal)) ||
                part.Functions.Distinct(StringComparer.Ordinal).Count() != part.Functions.Count))
            return;

        void Warn(string code, string message, string? metricId = null) =>
            issues.Add(new ValidationIssue(ValidationSeverity.Warning, code, message, entity.Id, metricId));
        long CountOf(string type) => profile.Parts
            .Where(p => string.Equals(p.Type, type, StringComparison.Ordinal)).Sum(p => (long)p.Count);
        double? Raw(string id) => entity.RawValues?
            .FirstOrDefault(o => o.MetricId == id)?.Value;
        double? Observed(string id) => entity.Observations
            .FirstOrDefault(o => o.MetricId == id)?.Value;
        static string Num(double value) => value.ToString("0.###", CultureInfo.InvariantCulture);

        // Úchop proti částem: typ úchopu jiný než zadny, deklarovaný
        // počet nula a zároveň žádná část s funkcí uchop. Deklarovaný
        // počet menší než části s funkcí uchop, včetně nuly a typu
        // zadny, je podle R2-27 platný bez varování.
        bool noGrip = string.Equals(profile.GripType, EcssAnatomy.NoGripType, StringComparison.Ordinal);
        if (!noGrip && profile.GripCapablePartCount == 0 && EcssAnatomy.GripPartCount(profile) == 0)
            Warn("lapse_anatomy_grip_without_parts",
                $"Entita {entity.Id} má typ úchopu {profile.GripType}, ale žádnou část s funkcí uchop, laps anatomie.");

        // Párové části: lichý součet přes všechny záznamy typu je laps,
        // rozdělení do více záznamů samo laps není.
        foreach (var type in new[] { "oko", "ucho", "ruka", "noha", "kridlo", "ploutev" })
        {
            long count = CountOf(type);
            if (count % 2 != 0)
                Warn("lapse_anatomy_paired_parts_odd",
                    $"Entita {entity.Id} má lichý počet párové části {type}: {count}, laps anatomie.");
        }

        // Hlava a části, které na ni patří.
        long heads = CountOf("hlava");
        if (heads == 0 && (CountOf("oko") > 0 || CountOf("ucho") > 0 || CountOf("usta") > 0))
            Warn("lapse_anatomy_head_parts_without_head",
                $"Entita {entity.Id} má oko, ucho nebo ústa, ale žádnou hlavu, laps anatomie.");
        if (heads > 0 && CountOf("usta") > heads)
            Warn("lapse_anatomy_mouths_above_heads",
                $"Entita {entity.Id} má {CountOf("usta")} úst na {heads} hlav, laps anatomie.");

        // Smyslové orgány proti dosahům: kladný dosah zraku nebo sluchu
        // bez příslušného orgánu. Čich orgán v slovníku nemá, nehlásí se.
        if (Observed("vision_range_m") > 0 && CountOf("oko") == 0)
            Warn("lapse_anatomy_sense_without_organ",
                $"Entita {entity.Id} má dosah zraku, ale žádné oko, laps anatomie.", "vision_range_m");
        if (Observed("visual_field_deg") > 0 && CountOf("oko") == 0)
            Warn("lapse_anatomy_sense_without_organ",
                $"Entita {entity.Id} má zorné pole, ale žádné oko, laps anatomie.", "visual_field_deg");
        if (Observed("hearing_range_m") > 0 && CountOf("ucho") == 0)
            Warn("lapse_anatomy_sense_without_organ",
                $"Entita {entity.Id} má dosah sluchu, ale žádné ucho, laps anatomie.", "hearing_range_m");

        // Pohybové části proti rychlosti a rozměrům: jediná část
        // s funkcí pohyb u entity s rychlostí po zemi a sprint nad
        // pracovní práh délek těla za sekundu. Rovnost prahu projde.
        long movementParts = profile.Parts
            .Where(p => p.Functions.Contains(EcssAnatomy.MovementFunction, StringComparer.Ordinal))
            .Sum(p => (long)p.Count);
        bool hasGroundSpeed = entity.Observations.Any(o =>
            o.MetricId is "walk_speed_ms" or "trot_speed_ms" or "run_speed_ms" or "sprint_speed_ms" &&
            o.Value > 0);
        if (hasGroundSpeed && movementParts == 1)
            Warn("lapse_anatomy_single_movement_part",
                $"Entita {entity.Id} má rychlost po zemi, ale jen jednu část s funkcí pohyb, laps anatomie.");
        double? bodySize = new[] { Raw("height_m"), Raw("length_m") }
            .Where(v => v is > 0).Select(v => v!.Value).DefaultIfEmpty(0).Max();
        if (!entity.AllowAnomaly && Observed("sprint_speed_ms") is { } sprint &&
            double.IsFinite(sprint) && sprint > 0 && bodySize > 0 &&
            sprint / bodySize.Value > MaxSprintBodyLengthsPerSecond + 1e-9)
            Warn("lapse_anatomy_sprint_vs_body",
                $"Entita {entity.Id} sprintuje {Num(sprint / bodySize.Value)} délek těla za sekundu " +
                $"nad pracovní práh {Num(MaxSprintBodyLengthsPerSecond)}, laps anatomie proti rozměrům.",
                "sprint_speed_ms");

        // Křídla proti hmotnosti: rovnost prahu projde.
        if (!entity.AllowAnomaly && CountOf("kridlo") > 0 &&
            Raw("mass_kg") is { } mass && mass > WingedMassWarningKg)
            Warn("lapse_anatomy_wings_vs_mass",
                $"Entita {entity.Id} má křídla a hmotnost {Num(mass)} kg nad pracovní práh " +
                $"{Num(WingedMassWarningKg)} kg, laps anatomie proti hmotnosti.", "mass_kg");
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
            if (previous.HasValue && value <= previous.Value)
                issues.Add(Error("speed_order", $"Pořadí rychlostí entity {entity.Id} je porušené: {metricId} není větší než {previousId}.", entity.Id, metricId));
            previous = value;
            previousId = metricId;
        }
    }

    static ValidationIssue Error(string code, string message, string? entityId = null, string? metricId = null, string? propertyId = null) =>
        new(ValidationSeverity.Error, code, message, entityId, metricId, propertyId);
}
