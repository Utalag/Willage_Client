using System.Globalization;
namespace Willage.Ecss.Willage;

/// <summary>Verze adaptéru ECSS do Organismu.</summary>
public static class AdapterVersion
{
    /// <summary>Aktuální verze mapování. Náhled stupňů má vlastní označení.</summary>
    public const string Current = "ecss-adapter-willage-2b-3";
}

/// <summary>
/// Výchozí hodnoty entity pro Organismus odvozené adaptérem ze surových
/// hodnot a skóre ECSS, po uplatnění evidovaných odchylek. Stupně jsou
/// jen nezávazný náhled. Chybějící surová hodnota je null, ne nula.
/// </summary>
public sealed record WillagePreset(
    string EntityId,
    string Name,
    bool IsHumanoid,
    IReadOnlyList<string> Tags,
    IReadOnlyDictionary<string, double?> PropertyScores,
    IReadOnlyDictionary<string, string?> PropertyCategories,
    IReadOnlyDictionary<string, int?> PropertyRanks,
    IReadOnlyDictionary<string, double> PropertyCoverage,
    IReadOnlyDictionary<string, ScoreRange?> PropertyRanges,
    IReadOnlyDictionary<string, int> PreviewDegrees,
    IReadOnlyDictionary<string, double> EffectiveValues,
    IReadOnlyList<GameDeviation> AppliedDeviations,
    AnatomyProfile? Anatomy);

/// <summary>Výsledek adaptace: presety a validační nálezy včetně varování.</summary>
public sealed record AdapterResult(
    IReadOnlyList<WillagePreset> Presets,
    IReadOnlyList<ValidationIssue> Issues);

/// <summary>
/// Adaptér ECSS do výchozích hodnot Organismu podle inventury sekce 7
/// plánu. Čísla katalogu a modelu jsou pracovní odhady, adaptér je
/// nepřebírá jako doladěnou kalibraci. Referenční jedinec, například
/// člověk na lidském stropu, preset nedostává. Veřejný povrch
/// Organismu se nemění (P3).
/// </summary>
public static class WillageAdapter
{
    // Cíle odchylek a jejich vazba na vlastnost pro varování přes
    // kategorii jdou z registru cílů (F2.1), jeden zdroj pravdy.
    static readonly IReadOnlyDictionary<string, string?> NumericTargets =
        AdapterTargets.All.Where(t => AdapterTargets.DeviationKeys.Contains(t.Key))
            .ToDictionary(t => t.Key, t => t.PropertyId, StringComparer.Ordinal);

    static readonly IReadOnlySet<string> CategoricalTargets = AdapterTargets.Categorical;

    /// <summary>Odvodí presety a uplatní odchylky s validací mezí a pořadí.</summary>
    public static AdapterResult Adapt(EcssCatalog catalog, EcssModel model, DeviationSet deviations)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(deviations);

        var issues = new List<ValidationIssue>();
        issues.AddRange(EcssValidator.Validate(catalog, model));
        // Při chybě validace se katalog nevyhodnocuje: duplicitní entita
        // nebo nedefinovaná agregace by jinak shodila regeneraci
        // výjimkou místo čistého odmítnutí podle R2-10.
        if (issues.Any(i => i.Severity == ValidationSeverity.Error))
            return new AdapterResult(Array.Empty<WillagePreset>(), issues
                .OrderBy(i => i.Severity)
                .ThenBy(i => i.Code, StringComparer.Ordinal)
                .ThenBy(i => i.EntityId, StringComparer.Ordinal)
                .ToArray());
        string baseFingerprint = EcssFingerprint.Base(catalog, model);

        var evaluations = EcssEvaluator.Evaluate(catalog, model)
            .ToDictionary(e => e.EntityId, StringComparer.Ordinal);
        var entities = catalog.Entities
            .Where(e => !e.Tags.Contains("reference_individual", StringComparer.Ordinal))
            .OrderBy(e => e.Id, StringComparer.Ordinal)
            .ToArray();

        var baseValues = new Dictionary<string, Dictionary<string, double>>(StringComparer.Ordinal);
        foreach (var entity in entities)
            baseValues[entity.Id] = BaseValues(entity);

        var effective = baseValues.ToDictionary(
            kv => kv.Key,
            kv => new Dictionary<string, double>(kv.Value, StringComparer.Ordinal),
            StringComparer.Ordinal);
        var applied = entities.ToDictionary(
            e => e.Id, _ => new List<GameDeviation>(), StringComparer.Ordinal);

        var seenDeviationTargets = new HashSet<string>(StringComparer.Ordinal);
        foreach (var deviation in deviations.Deviations
                     .OrderBy(d => d.EntityId, StringComparer.Ordinal)
                     .ThenBy(d => d.Target, StringComparer.Ordinal))
        {
            if (!seenDeviationTargets.Add(deviation.EntityId + "|" + deviation.Target))
            {
                issues.Add(new ValidationIssue(ValidationSeverity.Error, "deviation_duplicate",
                    $"Duplicitní odchylka {deviation.Target} entity {deviation.EntityId}, uplatní se jen první.",
                    deviation.EntityId));
                continue;
            }
            // Otisk základu: odchylka schválená vůči jiným vstupům je zastaralá
            // a čeká na přezkoumání, uplatní se dál nad novým základem.
            if (deviation.BaseFingerprint is { } recordedFingerprint &&
                !string.Equals(recordedFingerprint, baseFingerprint, StringComparison.Ordinal))
                issues.Add(new ValidationIssue(ValidationSeverity.Warning, "deviation_stale",
                    $"Odchylka {deviation.Target} entity {deviation.EntityId} je zastaralá: otisk základu {recordedFingerprint} neodpovídá aktuálnímu otisku {baseFingerprint}. Čeká na přezkoumání.",
                    deviation.EntityId));
            ApplyDeviation(deviation, entities, baseValues, effective, applied, evaluations, model, issues);
        }

        // Po odchylkách se násobiče přepočítají z rychlostí, ledaže
        // odchylka mířila přímo na násobič jako konečné doladění (F2.4),
        // pak se naopak dopočítá mezivýsledek rychlosti, aby preset
        // nenesl dvě odporující si hodnoty. Doména se ověřuje až na
        // výsledném stavu entity, nezávisle na pořadí odchylek, a při
        // porušení se odchylky entity atomicky neuplatní.
        foreach (var entity in entities)
        {
            var deviated = applied[entity.Id].Select(d => d.Target).ToHashSet(StringComparer.Ordinal);
            var values = effective[entity.Id];
            if (deviated.Contains(AdapterTargets.TrotSpeedMult) &&
                values.TryGetValue(AdapterTargets.TrotSpeedMult, out var trotMult) &&
                values.TryGetValue(AdapterTargets.WalkSpeedMS, out var walkForTrot))
                values[AdapterTargets.TrotSpeedMS] = walkForTrot * trotMult;
            else if (values.TryGetValue(AdapterTargets.TrotSpeedMS, out var trot) &&
                     values.TryGetValue(AdapterTargets.WalkSpeedMS, out var walk) && walk > 0)
                values[AdapterTargets.TrotSpeedMult] = trot / walk;
            if (deviated.Contains(AdapterTargets.SprintSpeedMult) &&
                values.TryGetValue(AdapterTargets.SprintSpeedMult, out var sprintMult) &&
                values.TryGetValue(AdapterTargets.RunSpeedMS, out var runForSprint))
                values[AdapterTargets.SprintSpeedMS] = runForSprint * sprintMult;
            else if (values.TryGetValue(AdapterTargets.SprintSpeedMS, out var sprint) &&
                     values.TryGetValue(AdapterTargets.RunSpeedMS, out var run) && run > 0)
                values[AdapterTargets.SprintSpeedMult] = sprint / run;

            if (applied[entity.Id].Count == 0) continue;
            var domainErrors = EffectiveDomainErrors(values);
            if (domainErrors.Count == 0) continue;
            foreach (var error in domainErrors)
                issues.Add(new ValidationIssue(ValidationSeverity.Error, "deviation_result",
                    $"Odchylky entity {entity.Id} {error}, neuplatní se žádná z nich.", entity.Id));
            effective[entity.Id] = new Dictionary<string, double>(
                baseValues[entity.Id], StringComparer.Ordinal);
            applied[entity.Id].Clear();
        }

        var presets = entities.Select(entity =>
        {
            var evaluation = evaluations[entity.Id];
            var scores = evaluation.PropertyScores.ToDictionary(
                p => p.PropertyId, p => p.Score, StringComparer.Ordinal);
            var preview = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var (propertyId, key) in new[]
                     {
                         ("strength", "strength"), ("endurance", "endurance"),
                         ("intelligence", "intelligence"), ("ground_movement", "base_mobility"),
                     })
            {
                if (propertyId == "intelligence")
                {
                    scores.TryGetValue(propertyId, out var intelligence);
                    if (!entity.IsHumanoid || intelligence.HasValue)
                        preview[key] = DegreePreview.IntelligenceFor(entity, intelligence);
                    continue;
                }
                if (scores.TryGetValue(propertyId, out var score) && score.HasValue)
                    preview[key] = DegreePreview.FromScore(score.Value);
            }
            return new WillagePreset(
                entity.Id,
                entity.Name,
                entity.IsHumanoid,
                entity.Tags.ToArray(),
                scores,
                evaluation.PropertyScores.ToDictionary(p => p.PropertyId, p => p.CategoryId, StringComparer.Ordinal),
                evaluation.PropertyScores.ToDictionary(p => p.PropertyId, p => p.Rank, StringComparer.Ordinal),
                evaluation.PropertyScores.ToDictionary(p => p.PropertyId, p => p.Coverage, StringComparer.Ordinal),
                evaluation.PropertyScores.ToDictionary(p => p.PropertyId, p => p.Range, StringComparer.Ordinal),
                preview,
                effective[entity.Id],
                applied[entity.Id].ToArray(),
                entity.Anatomy);
        }).ToArray();

        return new AdapterResult(presets, issues
            .OrderBy(i => i.Severity)
            .ThenBy(i => i.Code, StringComparer.Ordinal)
            .ThenBy(i => i.EntityId, StringComparer.Ordinal)
            .ToArray());
    }

    static Dictionary<string, double> BaseValues(EcssEntity entity)
    {
        // Surové hodnoty jdou ze skórovaných i neskorovaných metrik
        // katalogu podle registru cílů (F2.1). Chybějící metrika cíl
        // nevytvoří, neznámá hodnota není nula.
        var raw = entity.Observations
            .GroupBy(o => o.MetricId, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First().Value, StringComparer.Ordinal);
        foreach (var observation in entity.RawValues ?? Array.Empty<RawObservation>())
            raw.TryAdd(observation.MetricId, observation.Value);
        var values = new Dictionary<string, double>(StringComparer.Ordinal);
        foreach (var target in AdapterTargets.All)
            if (target.SourceMetricId is { } metricId && raw.TryGetValue(metricId, out var value))
                values[target.Key] = value;
        // flee_safe_distance_m je rozhodnutá herní hodnota M06, ECSS ji
        // jen validuje vůči dosahu zraku a adaptér ji nikdy negeneruje,
        // v registru cílů proto není.
        RecomputeSpeedMultipliers(values);
        return values;
    }

    // Násobiče klusu a sprintu se odvozují z rychlostí, nejsou to
    // samostatné surové hodnoty. Přepočet po odchylce je F2.4.
    static void RecomputeSpeedMultipliers(Dictionary<string, double> values)
    {
        if (values.TryGetValue(AdapterTargets.TrotSpeedMS, out var trot) &&
            values.TryGetValue(AdapterTargets.WalkSpeedMS, out var walk) && walk > 0)
            values[AdapterTargets.TrotSpeedMult] = trot / walk;
        if (values.TryGetValue(AdapterTargets.SprintSpeedMS, out var sprint) &&
            values.TryGetValue(AdapterTargets.RunSpeedMS, out var run) && run > 0)
            values[AdapterTargets.SprintSpeedMult] = sprint / run;
    }

    static void ApplyDeviation(
        GameDeviation deviation,
        EcssEntity[] entities,
        Dictionary<string, Dictionary<string, double>> baseValues,
        Dictionary<string, Dictionary<string, double>> effective,
        Dictionary<string, List<GameDeviation>> applied,
        Dictionary<string, EntityEvaluation> evaluations,
        EcssModel model,
        List<ValidationIssue> issues)
    {
        ValidationIssue Issue(ValidationSeverity severity, string code, string message) =>
            new(severity, code, message, deviation.EntityId);

        var entity = entities.FirstOrDefault(e => e.Id == deviation.EntityId);
        if (entity is null)
        {
            issues.Add(Issue(ValidationSeverity.Error, "deviation_entity",
                $"Odchylka míří na neznámou entitu {deviation.EntityId} nebo referenčního jedince bez presetu."));
            return;
        }
        if (string.IsNullOrWhiteSpace(deviation.Reason) ||
            string.IsNullOrWhiteSpace(deviation.Author) ||
            string.IsNullOrWhiteSpace(deviation.Date))
        {
            issues.Add(Issue(ValidationSeverity.Error, "deviation_provenance",
                $"Odchylka {deviation.Target} entity {deviation.EntityId} nemá důvod, autora nebo datum."));
            return;
        }
        if (deviation.Target.Contains("Preview", StringComparison.Ordinal) ||
            deviation.Target.Contains("Degree", StringComparison.Ordinal))
        {
            issues.Add(Issue(ValidationSeverity.Error, "deviation_preview",
                "Odchylka náhledového stupně není závazné herní doladění."));
            return;
        }

        if (!Enum.IsDefined(deviation.Kind))
        {
            issues.Add(Issue(ValidationSeverity.Error, "deviation_kind",
                $"Odchylka {deviation.Target} entity {entity.Id} má nedefinovaný druh."));
            return;
        }
        if (deviation.Kind == DeviationKind.Set)
        {
            if (!CategoricalTargets.Contains(deviation.Target) ||
                string.IsNullOrWhiteSpace(deviation.CategoricalValue))
            {
                issues.Add(Issue(ValidationSeverity.Error, "deviation_set",
                    $"Odchylka set {deviation.Target} není kategorický cíl s hodnotou."));
                return;
            }
            applied[entity.Id].Add(deviation);
            return;
        }

        if (!NumericTargets.TryGetValue(deviation.Target, out var propertyId) ||
            deviation.Value is not { } value || !double.IsFinite(value))
        {
            issues.Add(Issue(ValidationSeverity.Error, "deviation_target",
                $"Odchylka míří na neznámý číselný parametr {deviation.Target}."));
            return;
        }

        // Základ z odchylky smí nahradit chybějící hodnotu jen u cílů
        // bez zdrojové metriky, jinak by odchylka hodnotu vymyslela.
        var target = AdapterTargets.All.First(t => t.Key == deviation.Target);
        double? baseValue = baseValues[entity.Id].TryGetValue(deviation.Target, out var known)
            ? known
            : target.SourceMetricId is null ? deviation.BaseValue : null;
        if (baseValue is not { } baseNumber)
        {
            issues.Add(Issue(ValidationSeverity.Error, "deviation_base_missing",
                $"Odchylka {deviation.Target} entity {entity.Id} nemá výchozí hodnotu ani základ v odchylce."));
            return;
        }
        if (deviation.BaseValue is { } recorded &&
            Math.Abs(recorded - baseNumber) > Math.Max(1e-9, Math.Abs(baseNumber) * 0.001))
        {
            issues.Add(Issue(ValidationSeverity.Warning, "deviation_stale",
                $"Odchylka {deviation.Target} entity {entity.Id} je zastaralá: základ {recorded} neodpovídá aktuální výchozí hodnotě {baseNumber}. Přepočítá se na nový základ a čeká na přezkoumání."));
        }

        double result;
        if (deviation.Kind == DeviationKind.Multiplier)
        {
            if (value <= 0)
            {
                issues.Add(Issue(ValidationSeverity.Error, "deviation_multiplier",
                    "Násobek odchylky musí být kladný."));
                return;
            }
            double changePercent = Math.Abs(value - 1) * 100;
            if (changePercent > 25 + 1e-9 && !deviation.IsApprovedByJan)
            {
                issues.Add(Issue(ValidationSeverity.Error, "deviation_limit",
                    FormattableString.Invariant($"Odchylka {deviation.Target} entity {entity.Id} mění hodnotu o {changePercent:0.#} %, nad 25 % vyžaduje schválení Jana.")));
                return;
            }
            if (changePercent > 10 + 1e-9)
                issues.Add(Issue(ValidationSeverity.Warning, "deviation_large",
                    FormattableString.Invariant($"Odchylka {deviation.Target} entity {entity.Id} mění hodnotu o {changePercent:0.#} %, nad 10 % je varování v přehledu.")));
            result = baseNumber * value;
            if (deviation.Target == "SpeciesPerception.PassiveAwarenessPercent")
            {
                double points = Math.Abs(result - baseNumber);
                if (points > 15 + 1e-9 && !deviation.IsApprovedByJan)
                {
                    issues.Add(Issue(ValidationSeverity.Error, "deviation_limit",
                        FormattableString.Invariant($"Odchylka {deviation.Target} entity {entity.Id} mění všímavost o {points:0.#} procentních bodů, nad 15 vyžaduje schválení Jana (E1-20).")));
                    return;
                }
            }
        }
        else
        {
            // Aditivní odchylka je v procentních bodech podle E1-20,
            // na fyzikální veličiny patří násobek.
            if (deviation.Target != "SpeciesPerception.PassiveAwarenessPercent")
            {
                issues.Add(Issue(ValidationSeverity.Error, "deviation_additive_target",
                    $"Aditivní odchylka {deviation.Target} entity {entity.Id} není procentní cíl, použij násobek (E1-20)."));
                return;
            }
            double points = Math.Abs(value);
            if (points > 15 + 1e-9 && !deviation.IsApprovedByJan)
            {
                issues.Add(Issue(ValidationSeverity.Error, "deviation_limit",
                    FormattableString.Invariant($"Aditivní odchylka {deviation.Target} entity {entity.Id} je {points:0.#} procentních bodů, nad 15 vyžaduje schválení Jana (E1-20).")));
                return;
            }
            if (points > 5 + 1e-9)
                issues.Add(Issue(ValidationSeverity.Warning, "deviation_large",
                    FormattableString.Invariant($"Aditivní odchylka {deviation.Target} entity {entity.Id} je {points:0.#} procentních bodů, nad 5 je varování (E1-20).")));
            result = baseNumber + value;
        }

        // Varování přes jiný druh na škále bez referenčních specialistů (E1-18).
        foreach (var other in entities.Where(e => e.Id != entity.Id && !e.IsReferenceSpecialist))
        {
            if (!baseValues[other.Id].TryGetValue(deviation.Target, out var otherBase)) continue;
            bool wasBelow = baseNumber < otherBase;
            bool wasAbove = baseNumber > otherBase;
            if ((wasBelow && result > otherBase) || (wasAbove && result < otherBase))
            {
                issues.Add(Issue(ValidationSeverity.Warning, "deviation_cross_species",
                    $"Odchylka {deviation.Target} posouvá entitu {entity.Id} přes druh {other.Id} na škále."));
                break;
            }
        }

        // Varování přes kategorii vlastnosti, odhad škálováním skóre násobkem.
        if (propertyId is not null && deviation.Kind == DeviationKind.Multiplier &&
            evaluations[entity.Id].PropertyScores.FirstOrDefault(p => p.PropertyId == propertyId) is { Score: { } score })
        {
            string? before = CategoryOf(model, score);
            string? after = CategoryOf(model, Math.Clamp(score * value, 0, 1000));
            if (!string.Equals(before, after, StringComparison.Ordinal))
                issues.Add(Issue(ValidationSeverity.Warning, "deviation_cross_category",
                    $"Odchylka {deviation.Target} posouvá entitu {entity.Id} mimo kategorii vlastnosti {propertyId} ({before} na {after})."));
        }

        effective[entity.Id][deviation.Target] = result;
        applied[entity.Id].Add(deviation);
    }

    // Doména výsledného stavu po odchylkách (F2.4): kladnost,
    // horní meze úhlu a všímavosti, rozsahy anatomie včetně typické
    // výšky, pořadí rychlostí včetně letu a plavání, násobiče nad 1
    // a příjem potravy vůči trávení. Všímavost smí být nula.
    static List<string> EffectiveDomainErrors(Dictionary<string, double> values)
    {
        var errors = new List<string>();
        double Value(string key) => values.TryGetValue(key, out var value) ? value : double.NaN;
        foreach (var (key, value) in values)
        {
            bool zeroAllowed = key == "SpeciesPerception.PassiveAwarenessPercent";
            if (!double.IsFinite(value) || value < 0 || (value == 0 && !zeroAllowed))
                errors.Add($"dávají nekladnou hodnotu {key}");
        }
        if (Value("SpeciesPerception.VisionAngleDeg") > 360)
            errors.Add("dávají úhel zraku nad 360 stupňů");
        if (Value("SpeciesPerception.PassiveAwarenessPercent") > 100)
            errors.Add("dávají všímavost nad 100 procent");
        foreach (var (minKey, maxKey) in new[]
                 {
                     ("SpeciesAnatomy.HeightMMin", "SpeciesAnatomy.HeightMMax"),
                     ("SpeciesAnatomy.MassKgMin", "SpeciesAnatomy.MassKgMax"),
                 })
        {
            double min = Value(minKey), max = Value(maxKey);
            if (double.IsFinite(min) && double.IsFinite(max) && min > max)
                errors.Add("obrací rozsah anatomie, minimum je nad maximem");
        }
        double height = Value("SpeciesAnatomy.HeightM");
        double heightMin = Value("SpeciesAnatomy.HeightMMin");
        double heightMax = Value("SpeciesAnatomy.HeightMMax");
        if (double.IsFinite(height) &&
            ((double.IsFinite(heightMin) && height < heightMin) ||
             (double.IsFinite(heightMax) && height > heightMax)))
            errors.Add("posouvají typickou výšku mimo rozsah anatomie");
        foreach (var chain in new[]
                 {
                     new[]
                     {
                         AdapterTargets.WalkSpeedMS, AdapterTargets.TrotSpeedMS,
                         AdapterTargets.RunSpeedMS, AdapterTargets.SprintSpeedMS,
                     },
                     new[] { "SpeciesMovement.FlightCruiseSpeedMS", "SpeciesMovement.FlightMaxSpeedMS" },
                     new[] { "SpeciesMovement.SwimCruiseSpeedMS", "SpeciesMovement.SwimMaxSpeedMS" },
                 })
        {
            var speeds = chain.Select(Value).ToArray();
            for (int i = 1; i < speeds.Length; i++)
                if (double.IsFinite(speeds[i - 1]) && double.IsFinite(speeds[i]) &&
                    speeds[i] <= speeds[i - 1])
                    errors.Add("porušují pořadí rychlostí");
        }
        if (Value(AdapterTargets.TrotSpeedMult) <= 1 || Value(AdapterTargets.SprintSpeedMult) <= 1)
            errors.Add("dávají násobič rychlosti nejvýš 1");
        double intake = Value("SpeciesNutrition.IntakeRateKJPerHour");
        double stomach = Value("SpeciesNutrition.StomachCapacityKJ");
        double emptying = Value("SpeciesNutrition.StomachEmptyingHours");
        if (double.IsFinite(intake) && double.IsFinite(stomach) &&
            double.IsFinite(emptying) && emptying > 0 && intake <= stomach / emptying + 1e-9)
            errors.Add("dávají příjem potravy nejvýš na úrovni toku trávení");
        return errors;
    }

    static string? CategoryOf(EcssModel model, double score) => model.Categories
        .OrderBy(c => c.MinScore)
        .FirstOrDefault(c => score >= c.MinScore && score <= c.MaxScore)?.Id;
}
