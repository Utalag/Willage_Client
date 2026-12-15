using Willage.Ecss;
using Willage.Ecss.Willage;
using Willage.Organism;
using Willage.Organism.Attributes;
using Willage.Organism.Identity;
using Willage.Organism.Movement;

namespace Willage.Ecss.Tests;

/// <summary>Minimální běžec testů jádra ECSS ve stejném stylu jako testy Organismu.</summary>
public static class Program
{
    static int errors;
    static int ok;

    /// <summary>Vstupní bod testů fáze 1A.</summary>
    public static int Main()
    {
        string root = FindRepoRoot();
        var model = EcssJson.LoadModel(Path.Combine(root, "ecss", "model", "model.json"));
        var catalog = EcssJson.LoadCatalog(Path.Combine(root, "ecss", "katalog"));

        Section("Katalog a model 1A");
        Is(catalog.Entities.Count == 5, "katalog 1A má 5 entit");
        Is(model.Properties.Select(p => p.Id).OrderBy(x => x, StringComparer.Ordinal)
            .SequenceEqual(new[] { "endurance", "ground_movement", "intelligence", "smell", "strength" }),
            "vlastnosti 1A jsou Síla, Pohyb po zemi, Odolnost, Inteligence a Čich");
        Is(model.MinimumCoverage == 0.6, "minimální pokrytí je 0,6 podle E1-05");

        var issues = EcssValidator.Validate(catalog, model);
        foreach (var issue in issues)
            Console.WriteLine($"  {issue.Severity} {issue.Code}: {issue.Message}");
        Is(!issues.Any(i => i.Severity == ValidationSeverity.Error), "katalog 1A nemá validační chyby");

        var evaluations = EcssEvaluator.Evaluate(catalog, model);
        var byId = evaluations.ToDictionary(e => e.EntityId, StringComparer.Ordinal);

        Section("Kalibrace člověka");
        Near(Score(byId["clovek"], "strength"), 400, 0.001, "Síla průměrného člověka je 400");
        Near(Score(byId["clovek"], "intelligence"), 430, 0.001, "souhrnná Inteligence průměrného člověka je 430 jako celkový průměr");
        Near(Score(byId["clovek_lidsky_strop"], "intelligence"), 633, 0.1, "Inteligence lidského stropu je asi 633");
        var humanIntelligence = byId["clovek"].MetricScores
            .Where(s => s.MetricId.EndsWith("_index", StringComparison.Ordinal) &&
                        model.Metrics.First(m => m.Id == s.MetricId).PropertyId == "intelligence")
            .Select(s => s.Score!.Value).ToArray();
        Is(humanIntelligence.Length == 10 && humanIntelligence.Distinct().Count() > 5,
            "dílčí skóre Inteligence člověka se liší, 430 není v každém parametru");
        Near(Score(byId["clovek_lidsky_strop"], "strength"), 400, 0.001,
            "lidský strop má mimo Inteligenci stejný předpoklad jako průměrný člověk");
        Is(evaluations.All(e => e.PropertyScores.All(p => p.Coverage == 1 && !p.IsProvisional)),
            "všechny vlastnosti entit 1A mají plné pokrytí");
        Is(Rank(byId["clovek"], "intelligence") == 2 && Rank(byId["clovek_lidsky_strop"], "intelligence") == 1,
            "pořadí Inteligence vede lidský strop před průměrným člověkem");
        Is(Score(byId["vlk_obecny"], "smell") > Score(byId["clovek"], "smell"),
            "vlk má vyšší Čich než člověk při přírodní kalibraci");
        Is(Score(byId["zajic_polni"], "ground_movement") > Score(byId["clovek"], "ground_movement"),
            "zajíc má vyšší Pohyb po zemi než člověk");

        Section("Normalizace a agregace");
        var testModel = TestModel();
        var testCatalog = new EcssCatalog("test", new[]
        {
            Entity("a", new[] { Obs("speed_ms", 5, "m/s"), Obs("threshold_ppm", 1, "ppm") }),
            Entity("b", new[] { Obs("speed_ms", 50, "m/s") }),
            Entity("c", Array.Empty<RawObservation>()),
        });
        var testEval = EcssEvaluator.Evaluate(testCatalog, testModel)
            .ToDictionary(e => e.EntityId, StringComparer.Ordinal);
        Near(Metric(testEval["a"], "speed_ms"), 400, 0.001, "normalizace na kotvě");
        Near(Metric(testEval["a"], "threshold_ppm"), 400, 0.001, "normalizace metriky nižší je lepší");
        Near(Metric(testEval["b"], "speed_ms"), 800, 0.001, "hodnota nad kotvou se ořízne na skóre kotvy");
        Is(testEval["b"].MetricScores.First(s => s.MetricId == "speed_ms").WasClipped,
            "ořez na kotvě je označený");
        Is(Metric(testEval["b"], "threshold_ppm") is null, "chybějící údaj není nula");
        Near(Score(testEval["b"], "mixed"), 800, 0.001, "provizorní skóre se počítá jen ze známých složek");
        Is(Property(testEval["b"], "mixed").IsProvisional, "pokrytí pod 0,6 je provizorní");
        Is(Score(testEval["c"], "mixed") is null, "entita bez dat nemá souhrnné skóre");

        var geometric = EcssEvaluator.Evaluate(
            new EcssCatalog("test", new[] { Entity("g", new[] { Obs("speed_ms", 0, "m/s"), Obs("threshold_ppm", 1, "ppm") }) }),
            TestModel(AggregationMethod.GeometricMean));
        Near(Score(geometric[0], "mixed"), 0, 0.001, "geometrický průměr s nulou dává 0 podle explicitního pravidla");

        Section("Neaplikovatelné prostředí pohybu");
        var movementModel = MovementModel();
        var movementCatalog = new EcssCatalog("test", new[]
        {
            Entity("deer", new[] { Obs("walk_speed_ms", 1.4, "m/s") }, environments: new[] { "ground" }),
            Entity("owl", new[] { Obs("walk_speed_ms", 0.3, "m/s"), Obs("flight_speed_ms", 8, "m/s") },
                environments: new[] { "ground", "flight" }),
        });
        var movementEval = EcssEvaluator.Evaluate(movementCatalog, movementModel)
            .ToDictionary(e => e.EntityId, StringComparer.Ordinal);
        var deerFlight = Property(movementEval["deer"], "flight");
        Is(!deerFlight.IsApplicable && deerFlight.Score is null && deerFlight.CategoryId is null && deerFlight.Rank is null,
            "jelen nemá skóre, kategorii ani pořadí letu");
        Is(Property(movementEval["owl"], "flight").Rank == 1, "sova má pořadí v letu");
        Is(!EcssValidator.Validate(movementCatalog, movementModel)
            .Any(i => i.Severity == ValidationSeverity.Error), "neaplikovatelné prostředí není validační chyba");

        Section("Validace lapsů");
        var badCatalog = new EcssCatalog("test", new[]
        {
            Entity("bad", new[] { Obs("speed_ms", 5, "km/h"), Obs("threshold_ppm", 1, "ppm", source: "") }),
        });
        var badIssues = EcssValidator.Validate(badCatalog, testModel);
        Is(badIssues.Any(i => i.Code == "unit_mismatch"), "validace odmítne špatnou jednotku");
        Is(badIssues.Any(i => i.Code == "value_provenance"), "validace odmítne chybějící provenienci");

        // Pořadí rychlostí se ověřuje nad katalogem 1A úpravou kopie entity.
        var catalogCopy = catalog with
        {
            Entities = catalog.Entities.Select(e => e.Id == "clovek"
                ? e with
                {
                    Observations = e.Observations.Select(o => o.MetricId == "sprint_speed_ms"
                        ? o with { Value = 1 }
                        : o).ToArray(),
                }
                : e).ToArray(),
        };
        Is(EcssValidator.Validate(catalogCopy, model).Any(i => i.Code == "speed_order"),
            "validace odmítne porušené pořadí rychlostí");

        Section("Audit 1A");
        var duplicateSpeed = new EcssCatalog("test", new[]
        {
            Entity("dup", new[] { Obs("walk_speed_ms", 1, "m/s"), Obs("walk_speed_ms", 2, "m/s") },
                environments: new[] { "ground" }),
        });
        Is(EcssValidator.Validate(duplicateSpeed, movementModel).Any(i => i.Code == "duplicate_observation"),
            "validace duplicitní rychlosti vrátí nález, ne výjimku");
        var doubleCountModel = TestModel() with
        {
            Properties = new[]
            {
                new PropertyDefinition("mixed", new[]
                {
                    new MetricWeight("speed_ms", 0.5),
                    new MetricWeight("speed_ms", 0.5),
                }),
            },
        };
        var doubleCountIssues = EcssValidator.Validate(testCatalog, doubleCountModel);
        Is(doubleCountIssues.Any(i => i.Code == "duplicate_property_metric"),
            "validace odmítne dvojí započtení metriky ve vlastnosti");
        Is(doubleCountIssues.Any(i => i.Code == "metric_not_in_property"),
            "validace odmítne metriku nezapočtenou ve své vlastnosti");

        Section("Adaptér a náhled stupňů 1B");
        Is(DegreePreview.FromScore(0) == 1 && DegreePreview.FromScore(400) == 11 &&
           DegreePreview.FromScore(430) == 12 && DegreePreview.FromScore(633) == 18 &&
           DegreePreview.FromScore(700) == 20 && DegreePreview.FromScore(800) == 24 &&
           DegreePreview.FromScore(1000) == 32 && DegreePreview.FromScore(-50) == 1 &&
           DegreePreview.FromScore(5000) == 32,
            "náhled stupňů drží kotvy, zaokrouhlení a ořez 1 až 32 podle E1-21");
        var deviations = DeviationJson.Load(Path.Combine(root, "ecss", "odchylky", "willage.json"));
        var adapted = WillageAdapter.Adapt(catalog, model, deviations);
        Is(adapted.Presets.Count == 4 &&
           adapted.Presets.All(p => p.EntityId != "clovek_lidsky_strop"),
            "adaptér dá presety čtyřem entitám, referenční jedinec preset nedostává");
        var humanPreset = adapted.Presets.First(p => p.EntityId == "clovek");
        Is(humanPreset.PreviewDegrees["strength"] == 11 &&
           humanPreset.PreviewDegrees["intelligence"] == 12 &&
           humanPreset.PreviewDegrees["base_mobility"] == 11,
            "náhled člověka Síla 11, Inteligence 12 a BaseMobility jen z pozemního pohybu");
        Near(humanPreset.EffectiveValues["SpeciesMovement.SprintSpeedMult"], 1.7, 0.001,
            "násobič sprintu se odvodí ze surových rychlostí");
        Near(adapted.Presets.First(p => p.EntityId == "vlk_obecny")
                .EffectiveValues["SpeciesPerception.SmellInputRadiusM"], 120, 0.001,
            "dosah čichu přechází jako surová hodnota");

        Section("Odchylky 1B");
        GameDeviation Deviation(string entity, string target, DeviationKind kind, double value,
            double? baseValue = null, string review = "pracovni") =>
            new(entity, target, kind, value, null, "testovaci duvod", "test", "2026-12-15",
                baseValue, Review: review);
        var withDeviation = WillageAdapter.Adapt(catalog, model, new DeviationSet("test", new[]
        {
            Deviation("clovek", "SpeciesMovement.RunSpeedMS", DeviationKind.Multiplier, 1.05, 2.7),
        }));
        Near(withDeviation.Presets.First(p => p.EntityId == "clovek")
                .EffectiveValues["SpeciesMovement.RunSpeedMS"], 2.835, 0.001,
            "odchylka násobkem se uplatní nad výchozí hodnotou");
        var additive = WillageAdapter.Adapt(catalog, model, new DeviationSet("test", new[]
        {
            Deviation("clovek", "SpeciesPerception.PassiveAwarenessPercent", DeviationKind.Additive, 10, 15),
        }));
        Near(additive.Presets.First(p => p.EntityId == "clovek")
                .EffectiveValues["SpeciesPerception.PassiveAwarenessPercent"], 25, 0.001,
            "aditivní odchylka procent se uplatní v procentních bodech");
        Is(additive.Issues.Any(i => i.Code == "deviation_large"),
            "aditivní odchylka nad 5 bodů varuje podle E1-20");
        var stale = WillageAdapter.Adapt(catalog, model, new DeviationSet("test", new[]
        {
            Deviation("clovek", "SpeciesMovement.RunSpeedMS", DeviationKind.Multiplier, 1.05, 2.0),
        }));
        Is(stale.Issues.Any(i => i.Code == "deviation_stale"),
            "zastaralá odchylka se označí k přezkoumání");
        var crossSpecies = WillageAdapter.Adapt(catalog, model, new DeviationSet("test", new[]
        {
            Deviation("clovek", "SpeciesMovement.RunSpeedMS", DeviationKind.Multiplier, 2.5, 2.7,
                review: "schvalena_janem"),
        }));
        Is(crossSpecies.Issues.Any(i => i.Code == "deviation_cross_species"),
            "odchylka přes jiný druh na škále varuje podle E1-18");
        var overLimit = WillageAdapter.Adapt(catalog, model, new DeviationSet("test", new[]
        {
            Deviation("clovek", "SpeciesMovement.RunSpeedMS", DeviationKind.Multiplier, 1.4, 2.7),
        }));
        Is(overLimit.Issues.Any(i => i.Code == "deviation_limit" && i.Severity == ValidationSeverity.Error),
            "odchylka nad 25 procent bez schválení Jana je chyba");

        Section("Generátor 1B");
        string generatedCode = PresetGenerator.GeneratePresetsCode(adapted, catalog, model, deviations);
        string storedCode = File.ReadAllText(Path.Combine(root,
            "cs", "Willage.Organism.Tests", "Presets", "Generated", "EcssGeneratedPresets.cs"));
        Is(generatedCode == storedCode, "kontrola regenerace presetů prochází");
        string overview = PresetGenerator.GenerateOverview(adapted, catalog, model, deviations);
        string storedOverview = File.ReadAllText(Path.Combine(root, "ecss", "generovano", "prehled-skal.md"));
        Is(overview == storedOverview && overview.Contains(DegreePreview.Label, StringComparison.Ordinal),
            "kontrola regenerace přehledu prochází a náhled je označený");
        Is(PresetGenerator.GeneratePresetsCode(adapted, catalog, model, deviations) == generatedCode,
            "generování je deterministické");

        // Generovaný preset projde OrganismDefinition.Load. Atributy mimo
        // náhled 1A jsou testovací zástupné hodnoty, ne kalibrace.
        var definition = OrganismDefinition.Load(
            humanPreset.EntityId,
            new SpeciesIdentity(humanPreset.Name, new[] { "humanoid" }, DangerLevel.Low, 26645,
                SpeciesRarity.Common, 3),
            new SpeciesAttributes(AttributeSet.Humanoid, new Dictionary<AttributeId, int>
            {
                [AttributeId.Strength] = humanPreset.PreviewDegrees["strength"],
                [AttributeId.Dexterity] = 10,
                [AttributeId.Toughness] = humanPreset.PreviewDegrees["endurance"],
                [AttributeId.Intelligence] = humanPreset.PreviewDegrees["intelligence"],
                [AttributeId.Charisma] = 10,
                [AttributeId.Appearance] = 10,
            }),
            new[] { IdentityModule.Descriptor, AttributesModule.DescriptorFor(AttributeSet.Humanoid) },
            movement: null);
        Is(definition.SpeciesId == "clovek", "preset projde OrganismDefinition.Load");
        var movement = new SpeciesMovement("humanoid", humanPreset.PreviewDegrees["base_mobility"],
            0.6, humanPreset.EffectiveValues["SpeciesMovement.WalkSpeedMS"],
            humanPreset.EffectiveValues["SpeciesMovement.RunSpeedMS"],
            humanPreset.EffectiveValues["SpeciesMovement.SprintSpeedMult"],
            humanPreset.EffectiveValues["SpeciesMovement.TrotSpeedMult"], 0.5,
            new[] { MovementMode.Walk, MovementMode.Trot, MovementMode.Run, MovementMode.Sprint });
        Is(movement.BaseMobility == 11, "pohyb z presetu projde konstrukcí SpeciesMovement");

        Section("Determinismus");
        string first = EcssJson.SerializeEvaluations(EcssEvaluator.Evaluate(catalog, model));
        string second = EcssJson.SerializeEvaluations(EcssEvaluator.Evaluate(catalog, model));
        Is(first == second, "opakované vyhodnocení je bajtově stejné");

        Console.WriteLine(errors == 0 ? $"OK {ok}, chyb 0" : $"CHYB {errors}, OK {ok}");
        return errors == 0 ? 0 : 1;
    }

    static EcssModel TestModel(AggregationMethod aggregation = AggregationMethod.WeightedAverage) => new(
        "test-model",
        0.6,
        new[]
        {
            new PropertyDefinition("mixed", new[]
            {
                new MetricWeight("speed_ms", 0.5),
                new MetricWeight("threshold_ppm", 0.5),
            }, aggregation),
        },
        new[]
        {
            new MetricDefinition("speed_ms", "mixed", "m/s", MetricDirection.HigherIsBetter, 0, 100,
                new[] { Anchor(0, 0), Anchor(5, 400), Anchor(10, 800) }),
            new MetricDefinition("threshold_ppm", "mixed", "ppm", MetricDirection.LowerIsBetter, 0, 100,
                new[] { Anchor(100, 0), Anchor(1, 400), Anchor(0.01, 800) }),
        },
        new[] { new ScoreCategory("all", 0, 1000) });

    static EcssModel MovementModel() => new(
        "test-model",
        0.6,
        new[]
        {
            new PropertyDefinition("ground_movement", new[] { new MetricWeight("walk_speed_ms", 1) },
                MovementEnvironment: "ground"),
            new PropertyDefinition("flight", new[] { new MetricWeight("flight_speed_ms", 1) },
                MovementEnvironment: "flight"),
        },
        new[]
        {
            new MetricDefinition("walk_speed_ms", "ground_movement", "m/s", MetricDirection.HigherIsBetter, 0, 20,
                new[] { Anchor(0, 0), Anchor(1.4, 400), Anchor(4, 800) }),
            new MetricDefinition("flight_speed_ms", "flight", "m/s", MetricDirection.HigherIsBetter, 0, 100,
                new[] { Anchor(0, 0), Anchor(8, 400), Anchor(30, 800) }),
        },
        new[] { new ScoreCategory("all", 0, 1000) });

    static NormalizationAnchor Anchor(double raw, double score) =>
        new(raw, score, EvidenceStatus.Estimated, "testovaci kotva");

    static RawObservation Obs(string metricId, double value, string unit, string source = "testovaci odhad") =>
        new(metricId, value, unit, EvidenceStatus.Estimated, source);

    static EcssEntity Entity(string id, IReadOnlyList<RawObservation> observations, string[]? environments = null) =>
        new(id, id, "real_species", Array.Empty<string>(), environments ?? Array.Empty<string>(),
            false, false, false, observations);

    static PropertyScore Property(EntityEvaluation evaluation, string propertyId) =>
        evaluation.PropertyScores.First(p => p.PropertyId == propertyId);

    static double? Score(EntityEvaluation evaluation, string propertyId) => Property(evaluation, propertyId).Score;

    static int? Rank(EntityEvaluation evaluation, string propertyId) => Property(evaluation, propertyId).Rank;

    static double? Metric(EntityEvaluation evaluation, string metricId) =>
        evaluation.MetricScores.First(s => s.MetricId == metricId).Score;

    static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "ecss", "model", "model.json")))
                return dir.FullName;
            dir = dir.Parent;
        }
        dir = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "ecss", "model", "model.json")))
                return dir.FullName;
            dir = dir.Parent;
        }
        throw new InvalidOperationException("Kořen repa s ecss/model/model.json nebyl nalezen.");
    }

    static void Section(string name) => Console.WriteLine("- " + name);

    static void Is(bool condition, string what)
    {
        if (condition) ok++;
        else { errors++; Console.WriteLine("  CHYBA: " + what); }
    }

    static void Near(double? actual, double expected, double tolerance, string what) =>
        Is(actual.HasValue && Math.Abs(actual.Value - expected) <= tolerance,
            $"{what}: {actual} místo {expected}");
}
