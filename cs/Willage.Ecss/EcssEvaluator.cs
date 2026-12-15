namespace Willage.Ecss;

/// <summary>
/// Vyhodnocení katalogu vůči modelu: normalizace dílčích metrik,
/// agregace do vlastností, kategorie a pořadí na škálách.
/// </summary>
public static class EcssEvaluator
{
    /// <summary>Vyhodnotí všechny entity deterministicky podle id.</summary>
    public static IReadOnlyList<EntityEvaluation> Evaluate(EcssCatalog catalog, EcssModel model)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(model);

        if (model.Metrics.GroupBy(m => m.Id, StringComparer.Ordinal).Any(g => g.Count() > 1))
            throw new InvalidOperationException("Model obsahuje duplicitní id metriky, nejdřív projděte validací.");
        if (catalog.Entities.GroupBy(e => e.Id, StringComparer.Ordinal).Any(g => g.Count() > 1))
            throw new InvalidOperationException("Katalog obsahuje duplicitní id entity, nejdřív projděte validací.");
        var properties = model.Properties.OrderBy(p => p.Id, StringComparer.Ordinal).ToArray();
        var entities = catalog.Entities.OrderBy(e => e.Id, StringComparer.Ordinal).ToArray();

        var metricScores = new Dictionary<string, IReadOnlyList<MetricScore>>(StringComparer.Ordinal);
        var propertyScores = new Dictionary<string, Dictionary<string, PropertyScore>>(StringComparer.Ordinal);

        foreach (var entity in entities)
        {
            var observations = entity.Observations
                .GroupBy(o => o.MetricId, StringComparer.Ordinal)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
            var scores = new List<MetricScore>();
            var propertiesById = properties.ToDictionary(p => p.Id, StringComparer.Ordinal);
            foreach (var metric in model.Metrics.OrderBy(m => m.Id, StringComparer.Ordinal))
            {
                if (observations.TryGetValue(metric.Id, out var observation))
                {
                    var score = Normalize(metric, observation.Value, out var clipped);
                    ScoreRange? range = null;
                    if (propertiesById.TryGetValue(metric.PropertyId, out var property) &&
                        IsApplicable(entity, property) &&
                        EcssRanges.SpreadFor(entity, property, metric) is { } spread)
                    {
                        range = EcssRanges.RangeFor(score, spread.Points, EcssRanges.CeilingFor(entity));
                    }
                    scores.Add(new MetricScore(metric.Id, score, clipped, range));
                }
                else
                {
                    scores.Add(new MetricScore(metric.Id, null, false));
                }
            }
            metricScores[entity.Id] = scores;

            var byProperty = new Dictionary<string, PropertyScore>(StringComparer.Ordinal);
            var scoreByMetric = scores.ToDictionary(s => s.MetricId, s => s.Score, StringComparer.Ordinal);
            foreach (var property in properties)
            {
                byProperty[property.Id] = EvaluateProperty(entity, property, scoreByMetric, model);
            }
            propertyScores[entity.Id] = byProperty;
        }

        foreach (var property in properties)
        {
            var ranked = entities
                .Select(e => (Entity: e, Score: propertyScores[e.Id][property.Id]))
                .Where(x => x.Score.IsApplicable && x.Score.Score.HasValue)
                .OrderByDescending(x => x.Score.Score!.Value)
                .ThenBy(x => x.Entity.Id, StringComparer.Ordinal)
                .ToArray();
            int rank = 0;
            double? previous = null;
            for (int i = 0; i < ranked.Length; i++)
            {
                if (!previous.HasValue || ranked[i].Score.Score!.Value != previous.Value)
                {
                    rank = i + 1;
                    previous = ranked[i].Score.Score!.Value;
                }
                var old = propertyScores[ranked[i].Entity.Id][property.Id];
                propertyScores[ranked[i].Entity.Id][property.Id] = old with { Rank = rank };
            }
        }

        return entities.Select(entity => new EntityEvaluation(
            entity.Id,
            model.Version,
            metricScores[entity.Id],
            properties.Select(p => propertyScores[entity.Id][p.Id]).ToArray())).ToArray();
    }

    static PropertyScore EvaluateProperty(
        EcssEntity entity,
        PropertyDefinition property,
        IReadOnlyDictionary<string, double?> scoreByMetric,
        EcssModel model)
    {
        if (!IsApplicable(entity, property))
        {
            return new PropertyScore(property.Id, false, null, 0, false, null, null);
        }

        double totalWeight = property.Metrics.Sum(m => m.Weight);
        var known = property.Metrics
            .Where(m => scoreByMetric.TryGetValue(m.MetricId, out var score) && score.HasValue)
            .Select(m => (m.Weight, Score: scoreByMetric[m.MetricId]!.Value))
            .ToArray();
        double knownWeight = known.Sum(m => m.Weight);
        double coverage = totalWeight > 0 ? knownWeight / totalWeight : 0;
        if (known.Length == 0 || knownWeight <= 0)
        {
            return new PropertyScore(property.Id, true, null, coverage, true, null, null);
        }

        double score = property.Aggregation switch
        {
            AggregationMethod.WeightedAverage => known.Sum(m => m.Weight * m.Score) / knownWeight,
            AggregationMethod.GeometricMean => known.Any(m => m.Score <= 0)
                ? 0
                : Math.Exp(known.Sum(m => m.Weight * Math.Log(m.Score)) / knownWeight),
            AggregationMethod.Minimum => known.Min(m => m.Score),
            _ => throw new InvalidOperationException($"Neznámá agregační metoda {property.Aggregation}."),
        };
        // Strop platí pro skóre vlastnosti, ne pro dílčí metriku (P1).
        // Skóre nad stropem se ořízne s příznakem, o chybě rozhoduje validace.
        double ceiling = EcssRanges.CeilingFor(entity);
        bool ceilingClipped = score > ceiling;
        double? unclipped = ceilingClipped ? score : null;
        if (ceilingClipped) score = ceiling;
        var category = model.Categories
            .OrderBy(c => c.MinScore)
            .FirstOrDefault(c => score >= c.MinScore && score <= c.MaxScore);
        var range = EcssRanges.SpreadFor(entity, property) is { } spread
            ? EcssRanges.RangeFor(score, spread.Points, EcssRanges.CeilingFor(entity))
            : null;
        return new PropertyScore(
            property.Id,
            true,
            score,
            coverage,
            coverage < model.MinimumCoverage,
            category?.Id,
            null,
            range,
            ceilingClipped,
            unclipped);
    }

    static bool IsApplicable(EcssEntity entity, PropertyDefinition property) =>
        (property.MovementEnvironment is null ||
         entity.MovementEnvironments.Contains(property.MovementEnvironment, StringComparer.Ordinal)) &&
        (property.AppliesTo is null ||
         (property.AppliesTo == "humanoid" && entity.IsHumanoid));

    /// <summary>Normalizuje surovou hodnotu kusově lineární interpolací mezi kotvami.</summary>
    internal static double Normalize(MetricDefinition metric, double value, out bool clipped)
    {
        var anchors = metric.Anchors;
        clipped = false;
        if (anchors.Count == 0)
            throw new InvalidOperationException($"Metrika {metric.Id} nemá kotvy.");

        bool lowerIsBetter = metric.Direction == MetricDirection.LowerIsBetter;
        var ordered = lowerIsBetter
            ? anchors.OrderByDescending(a => a.RawValue).ToArray()
            : anchors.OrderBy(a => a.RawValue).ToArray();

        bool beyondFirst = lowerIsBetter ? value > ordered[0].RawValue : value < ordered[0].RawValue;
        bool beyondLast = lowerIsBetter ? value < ordered[^1].RawValue : value > ordered[^1].RawValue;
        if (beyondFirst)
        {
            clipped = true;
            return ordered[0].Score;
        }
        if (beyondLast)
        {
            clipped = true;
            return ordered[^1].Score;
        }

        for (int i = 0; i < ordered.Length - 1; i++)
        {
            var a = ordered[i];
            var b = ordered[i + 1];
            bool between = lowerIsBetter
                ? value <= a.RawValue && value >= b.RawValue
                : value >= a.RawValue && value <= b.RawValue;
            if (!between) continue;
            if (a.RawValue == b.RawValue) return b.Score;
            double t = (value - a.RawValue) / (b.RawValue - a.RawValue);
            return a.Score + t * (b.Score - a.Score);
        }
        return ordered[^1].Score;
    }
}
