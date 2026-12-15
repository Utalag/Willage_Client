namespace Willage.Ecss;

/// <summary>Překryv rozsahů individuality dvou entit v jedné vlastnosti.</summary>
public sealed record RangeOverlap(
    string PropertyId,
    string EntityIdA,
    string EntityIdB,
    double OverlapPoints);

/// <summary>
/// Rozsahy individuality kolem indexu podle E1-34 a E1-36. Index je
/// průměrná hodnota druhu, rozsah je index plus minus rozptyl v bodech
/// skóre, omezený škálou a stropem vlastnosti. Překryv rozsahů sám
/// není laps, pořadí druhů určuje index.
/// </summary>
public static class EcssRanges
{
    /// <summary>Strop skóre vlastnosti humanoida (R2-09, hlídá test konstant).</summary>
    public const double HumanoidCeiling = 700;

    /// <summary>Strop skóre vlastnosti biologického profilu (R2-09, hlídá test konstant).</summary>
    public const double BiologicalCeiling = 800;

    /// <summary>Absolutní strop škály pro povolenou anomálii (R2-09, hlídá test konstant).</summary>
    public const double AnomalyCeiling = 1000;

    /// <summary>Strop skóre vlastnosti entity: humanoid 700, biologický profil 800, anomálie 1000.</summary>
    public static double CeilingFor(EcssEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        if (entity.AllowAnomaly) return AnomalyCeiling;
        return entity.IsHumanoid ? HumanoidCeiling : BiologicalCeiling;
    }

    /// <summary>
    /// Odvodí rozsah kolem indexu a omezí ho škálou a stropem. Obě meze
    /// se počítají z indexu ořezaného na škálu a strop, takže dolní mez
    /// nikdy nepřekročí horní ani u dílčí metriky nad stropem (P1).
    /// Index v rozsahu zůstává původní hodnotou druhu.
    /// </summary>
    public static ScoreRange RangeFor(double index, double spreadPoints, double ceiling)
    {
        if (!double.IsFinite(index))
            throw new ArgumentOutOfRangeException(nameof(index), index, "Index musí být konečné číslo.");
        if (!double.IsFinite(spreadPoints) || spreadPoints < 0)
            throw new ArgumentOutOfRangeException(nameof(spreadPoints), spreadPoints, "Rozptyl musí být nezáporné konečné číslo.");
        double cap = double.IsFinite(ceiling) ? Math.Clamp(ceiling, 0, 1000) : 1000;
        double cappedIndex = Math.Clamp(index, 0, cap);
        double max = Math.Min(cap, cappedIndex + spreadPoints);
        double min = Math.Min(max, Math.Max(0, cappedIndex - spreadPoints));
        return new ScoreRange(index, spreadPoints, min, max);
    }

    /// <summary>
    /// Účinný rozptyl vlastnosti entity: přepis v katalogu má přednost
    /// před rozptylem definice vlastnosti v modelu.
    /// </summary>
    public static ScoreSpread? SpreadFor(EcssEntity entity, PropertyDefinition property)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(property);
        return entity.PropertySpreads?
                   .FirstOrDefault(o => string.Equals(o.PropertyId, property.Id, StringComparison.Ordinal))
                   ?.Spread
               ?? property.Spread;
    }

    /// <summary>
    /// Účinný rozptyl dílčí metriky: vlastní rozptyl metriky má přednost,
    /// jinak platí rozptyl její vlastnosti podle E1-34.
    /// </summary>
    public static ScoreSpread? SpreadFor(
        EcssEntity entity, PropertyDefinition property, MetricDefinition metric)
    {
        ArgumentNullException.ThrowIfNull(metric);
        return metric.Spread ?? SpreadFor(entity, property);
    }

    /// <summary>
    /// Spočítá překryvy rozsahů vlastností mezi entitami. Překryv je
    /// informace o individualitě, ne chyba, pořadí určuje index.
    /// </summary>
    public static IReadOnlyList<RangeOverlap> Overlaps(IReadOnlyList<EntityEvaluation> evaluations)
    {
        ArgumentNullException.ThrowIfNull(evaluations);
        var overlaps = new List<RangeOverlap>();
        var ordered = evaluations.OrderBy(e => e.EntityId, StringComparer.Ordinal).ToArray();
        for (int i = 0; i < ordered.Length; i++)
        for (int j = i + 1; j < ordered.Length; j++)
        {
            var rangesB = ordered[j].PropertyScores
                .Where(p => p.Range is not null)
                .ToDictionary(p => p.PropertyId, p => p.Range!, StringComparer.Ordinal);
            foreach (var property in ordered[i].PropertyScores.Where(p => p.Range is not null))
            {
                if (!rangesB.TryGetValue(property.PropertyId, out var other)) continue;
                double overlap = Math.Min(property.Range!.MaxScore, other.MaxScore)
                                 - Math.Max(property.Range.MinScore, other.MinScore);
                if (overlap > 0)
                    overlaps.Add(new RangeOverlap(
                        property.PropertyId, ordered[i].EntityId, ordered[j].EntityId, overlap));
            }
        }
        return overlaps
            .OrderBy(o => o.PropertyId, StringComparer.Ordinal)
            .ThenBy(o => o.EntityIdA, StringComparer.Ordinal)
            .ThenBy(o => o.EntityIdB, StringComparer.Ordinal)
            .ToArray();
    }
}

/// <summary>
/// Vygenerovaný jedinec: konkrétní hodnoty instanci Organismu, ne
/// katalogu druhu. Společný faktor je v rozsahu minus 1 až 1 a nese
/// celkovou zdatnost jedince, dílčí odchylky parametrů se k němu
/// přidávají menší vahou.
/// </summary>
public sealed record IndividualProfile(
    string EntityId,
    long Seed,
    double CommonFactor,
    IReadOnlyList<MetricScore> MetricScores,
    IReadOnlyList<PropertyScore> PropertyScores);

/// <summary>
/// Generování jedince z rozsahu kolem indexu deterministicky podle
/// semene podle E1-35. Stejné semeno dá téhož jedince na každém běhu,
/// průměr populace sedí na index. Tvar rozdělení je pracovní: trojúhelníkový
/// faktor ze dvou rovnoměrných losů, společný faktor váhou 0,6 a dílčí
/// odchylka parametru váhou 0,4, výsledek vždy uvnitř rozsahu a pod
/// stropem vlastnosti. Konečný tvar se rozhodne před 1C.
/// </summary>
public static class IndividualGenerator
{
    /// <summary>Váha společného faktoru jedince (R2-09, hlídá test konstant).</summary>
    public const double CommonFactorWeight = 0.6;

    /// <summary>Váha dílčí odchylky parametru jedince (R2-09, hlídá test konstant).</summary>
    public const double PartialDeviationWeight = 0.4;

    /// <summary>Vygeneruje jedince entity ze semene vůči vyhodnocení druhu.</summary>
    public static IndividualProfile Generate(
        EcssEntity entity, EcssModel model, EntityEvaluation evaluation, long seed)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(evaluation);
        if (!string.Equals(entity.Id, evaluation.EntityId, StringComparison.Ordinal))
            throw new ArgumentException("Vyhodnocení patří jiné entitě.", nameof(evaluation));

        double ceiling = EcssRanges.CeilingFor(entity);
        double commonFactor = TriangularFactor(seed, entity.Id, "common");
        var propertiesById = model.Properties.ToDictionary(p => p.Id, StringComparer.Ordinal);
        var metricsById = model.Metrics.ToDictionary(m => m.Id, StringComparer.Ordinal);
        var propertyById = evaluation.PropertyScores.ToDictionary(p => p.PropertyId, StringComparer.Ordinal);

        var metricScores = new List<MetricScore>();
        foreach (var metricScore in evaluation.MetricScores)
        {
            if (metricScore.Score is not { } index ||
                !metricsById.TryGetValue(metricScore.MetricId, out var metric) ||
                !propertiesById.TryGetValue(metric.PropertyId, out var property) ||
                !propertyById.TryGetValue(metric.PropertyId, out var propertyScore) ||
                !propertyScore.IsApplicable)
            {
                metricScores.Add(metricScore with { Score = null, Range = null });
                continue;
            }
            var spread = EcssRanges.SpreadFor(entity, property, metric);
            if (spread is null)
            {
                metricScores.Add(metricScore);
                continue;
            }
            var range = EcssRanges.RangeFor(index, spread.Points, ceiling);
            double factor = CommonFactorWeight * commonFactor
                            + PartialDeviationWeight * TriangularFactor(seed, entity.Id, metric.Id);
            double score = Math.Clamp(index + spread.Points * factor, range.MinScore, range.MaxScore);
            metricScores.Add(new MetricScore(metric.Id, score, metricScore.WasClipped, range));
        }

        var individualByMetric = metricScores.ToDictionary(s => s.MetricId, s => s.Score, StringComparer.Ordinal);
        var propertyScores = new List<PropertyScore>();
        foreach (var propertyScore in evaluation.PropertyScores)
        {
            if (!propertyScore.IsApplicable || propertyScore.Score is null ||
                !propertiesById.TryGetValue(propertyScore.PropertyId, out var property))
            {
                propertyScores.Add(propertyScore with { Rank = null });
                continue;
            }
            var known = property.Metrics
                .Where(m => individualByMetric.TryGetValue(m.MetricId, out var s) && s.HasValue)
                .Select(m => (m.Weight, Score: individualByMetric[m.MetricId]!.Value))
                .ToArray();
            double knownWeight = known.Sum(m => m.Weight);
            if (known.Length == 0 || knownWeight <= 0)
            {
                propertyScores.Add(propertyScore with { Score = null, Rank = null, CategoryId = null });
                continue;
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
            if (propertyScore.Range is { } range)
                score = Math.Clamp(score, range.MinScore, range.MaxScore);
            score = Math.Clamp(score, 0, ceiling);
            var category = model.Categories
                .OrderBy(c => c.MinScore)
                .FirstOrDefault(c => score >= c.MinScore && score <= c.MaxScore);
            propertyScores.Add(propertyScore with
            {
                Score = score,
                CategoryId = category?.Id,
                Rank = null,
            });
        }

        return new IndividualProfile(entity.Id, seed, commonFactor, metricScores, propertyScores);
    }

    // Trojúhelníkový faktor v rozsahu minus 1 až 1 se středem 0 ze dvou
    // deterministických losů. Pracovní tvar rozdělení podle E1-35.
    static double TriangularFactor(long seed, string entityId, string key)
    {
        ulong state = StableHash(entityId) ^ StableHash(key) ^ unchecked((ulong)seed * 0x9E3779B97F4A7C15UL);
        double first = NextUnit(ref state);
        double second = NextUnit(ref state);
        return first + second - 1;
    }

    // SplitMix64: deterministický generátor nezávislý na platformě a běhu.
    static double NextUnit(ref ulong state)
    {
        state += 0x9E3779B97F4A7C15UL;
        ulong z = state;
        z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
        z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
        z ^= z >> 31;
        return (z >> 11) * (1.0 / (1UL << 53));
    }

    // FNV-1a nad znaky, stabilní napříč běhy na rozdíl od GetHashCode.
    static ulong StableHash(string value)
    {
        ulong hash = 14695981039346656037UL;
        foreach (char c in value)
        {
            hash ^= c;
            hash *= 1099511628211UL;
        }
        return hash;
    }
}
