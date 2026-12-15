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

    /// <summary>Příkaz oficiální regenerace generovaných výstupů ECSS.</summary>
    const string RegenerateCommand = "dotnet run --project cs/Willage.Ecss.Tests -- --regeneruj";

    /// <summary>
    /// Vstupní bod testů ECSS. Bez přepínače je běh čistě kontrolní.
    /// Přepínač --regeneruj přegeneruje presety a přehled škál
    /// a skončí s kódem 0 (rozhodnutí Jana 2026-12-15).
    /// </summary>
    public static int Main(string[] args)
    {
        string root = FindRepoRoot();
        var model = EcssJson.LoadModel(Path.Combine(root, "ecss", "model", "model.json"));
        var catalog = EcssJson.LoadCatalog(Path.Combine(root, "ecss", "katalog"));

        if (args.Contains("--regeneruj", StringComparer.Ordinal))
            return Regenerate(root, catalog, model);
        if (args.Length > 0)
        {
            Console.WriteLine($"Neznámý přepínač {string.Join(" ", args)}. Povolený je jen --regeneruj.");
            return 2;
        }

        Section("Katalog a model 1A");
        Is(catalog.Entities.Count == 5, "katalog 1A má 5 entit");
        Is(model.Properties.Select(p => p.Id).OrderBy(x => x, StringComparer.Ordinal)
            .SequenceEqual(new[] { "endurance", "ground_movement", "intelligence", "smell", "strength" }),
            "vlastnosti 1A jsou Síla, Pohyb po zemi, Odolnost, Inteligence a Čich");
        Is(model.MinimumCoverage == 0.6, "minimální pokrytí je 0,6 podle E1-05");
        Is(model.Metrics.SelectMany(m => m.Anchors).All(a =>
               a.Source.Contains("pracovni odhad", StringComparison.Ordinal) &&
               a.Source.Contains("surova hodnota neschvalena", StringComparison.Ordinal) &&
               !a.Source.Contains("schvalene kotvy", StringComparison.Ordinal)),
            "provenience kotev je pravdivá: pracovní odhad, surová hodnota neschválená (Q7)");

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
        Is(Score(byId["vlk_obecny"], "smell") > Score(byId["jelen_evropsky"], "smell"),
            "vlk má vyšší Čich než jelen");
        var macrosmatic = catalog.Entities
            .Where(e => e.Tags.Contains("makrosmatik", StringComparer.Ordinal))
            .Select(e => e.Id).ToArray();
        Is(macrosmatic.Contains("jelen_evropsky") && macrosmatic.Contains("vlk_obecny") &&
           macrosmatic.All(id => Score(byId[id], "smell") > Score(byId["clovek"], "smell") &&
                                 MetricScore(byId[id], "smell_detection_threshold_ppm") >
                                 MetricScore(byId["clovek"], "smell_detection_threshold_ppm")),
            "každý makrosmatik, dravec i býložravec, má Čich i práh detekce lepší než člověk");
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
        Is(adapted.Presets.Where(p => !p.IsHumanoid).All(p => p.PreviewDegrees["intelligence"] == 1) &&
           adapted.Presets.Any(p => p.EntityId == "vlk_obecny") && adapted.Presets.Any(p => p.EntityId == "jelen_evropsky"),
            "náhled Inteligence zvířat, dravce i býložravce, je stupeň 1 podle sekce 0.6");
        var brainlessCatalog = catalog with
        {
            Entities = catalog.Entities
                .Select(e => e.Id == "zajic_polni" ? e with { Tags = e.Tags.Append(DegreePreview.BrainlessTag).ToArray() } : e)
                .ToArray(),
        };
        var brainless = WillageAdapter.Adapt(brainlessCatalog, model, deviations);
        Is(brainless.Presets.First(p => p.EntityId == "zajic_polni").PreviewDegrees["intelligence"] == 0 &&
           brainless.Presets.First(p => p.EntityId == "jelen_evropsky").PreviewDegrees["intelligence"] == 1 &&
           brainless.Presets.All(p => p.PreviewDegrees.Where(kv => kv.Key != "intelligence").All(kv => kv.Value >= 1)),
            "stupeň 0 dostane jen Inteligence entity se štítkem bez mozku, ostatní náhledy jsou 1 až 32");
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
        string storedCode = File.ReadAllText(PresetsPath(root));
        Is(generatedCode == storedCode,
            $"kontrola regenerace presetů prochází, při záměrné změně vstupů regeneruj příkazem {RegenerateCommand}");
        Is(!System.Text.RegularExpressions.Regex.IsMatch(generatedCode, @"\d\.\d{5,}"),
            "generované presety nemají šum desetinných čísel, nejvýše 4 desetinná místa");
        string overview = PresetGenerator.GenerateOverview(adapted, catalog, model, deviations);
        string storedOverview = File.ReadAllText(OverviewPath(root));
        Is(overview == storedOverview,
            $"kontrola regenerace přehledu prochází, při záměrné změně vstupů regeneruj příkazem {RegenerateCommand}");
        Is(overview.Contains(DegreePreview.Label, StringComparison.Ordinal), "přehled označuje náhled stupňů");
        Is(generatedCode.Contains(EcssFingerprint.Inputs(catalog, model, deviations), StringComparison.Ordinal) &&
           overview.Contains(EcssFingerprint.Inputs(catalog, model, deviations), StringComparison.Ordinal),
            "výstupy nesou aktuální otisk vstupů");

        Section("Otisk vstupů");
        TestFingerprint(catalog, model, deviations);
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


        Section("Rozsahy kolem indexu");
        var humanStrengthRange = Property(byId["clovek"], "strength").Range;
        Is(humanStrengthRange is { Index: 400, SpreadPoints: 45, MinScore: 355, MaxScore: 445 },
            "rozsah Síly člověka je index 400 plus minus rozptyl 45");
        var humanIntelligenceRange = Property(byId["clovek"], "intelligence").Range;
        Is(humanIntelligenceRange is not null &&
           Math.Abs(humanIntelligenceRange.MinScore - 385) < 0.001 &&
           Math.Abs(humanIntelligenceRange.MaxScore - 475) < 0.001,
            "rozsah Inteligence člověka je asi 385 až 475 kolem indexu 430");
        var humanMetricRange = byId["clovek"].MetricScores
            .First(m => m.MetricId == "upper_body_strength_n").Range;
        Is(humanMetricRange is { MinScore: 355, MaxScore: 445 },
            "dílčí parametr používá rozptyl své vlastnosti podle E1-34");
        Is(adapted.Presets.First(p => p.EntityId == "clovek").PropertyRanges["strength"] is { MinScore: 355, MaxScore: 445 },
            "adaptér nese rozsahy vlastností do presetu");

        // Stropy rozsahu: humanoid 700, biologický profil 800.
        var ceilingModel = TestModel() with
        {
            Properties = new[]
            {
                new PropertyDefinition("mixed", new[]
                {
                    new MetricWeight("speed_ms", 0.5),
                    new MetricWeight("threshold_ppm", 0.5),
                }, Spread: new ScoreSpread(45, EvidenceStatus.Estimated, "testovaci rozptyl")),
            },
        };
        var humanoidNearCeiling = Entity("humanoid", new[] { Obs("speed_ms", 8.75, "m/s") }) with { IsHumanoid = true };
        var beastNearCeiling = Entity("beast", new[] { Obs("speed_ms", 9.75, "m/s") });
        var ceilingEval = EcssEvaluator.Evaluate(
            new EcssCatalog("test", new[] { humanoidNearCeiling, beastNearCeiling }), ceilingModel)
            .ToDictionary(e => e.EntityId, StringComparer.Ordinal);
        Near(Property(ceilingEval["humanoid"], "mixed").Range?.MaxScore, 700, 0.001,
            "rozsah humanoida se ořízne na strop 700");
        Near(Property(ceilingEval["beast"], "mixed").Range?.MaxScore, 800, 0.001,
            "rozsah biologického profilu se ořízne na strop 800");
        Is(EcssValidator.Validate(new EcssCatalog("test", new[] { humanoidNearCeiling }), ceilingModel)
            .Any(i => i.Code == "range_ceiling_clipped"),
            "validace varuje u rozsahu přes strop podle E1-36");

        // Neaplikovatelné prostředí nemá rozsah ani u vlastnosti, ani u metriky.
        var rangedMovementModel = MovementModel() with
        {
            Properties = MovementModel().Properties
                .Select(p => p with { Spread = new ScoreSpread(40, EvidenceStatus.Estimated, "testovaci rozptyl") })
                .ToArray(),
        };
        var rangedMovementEval = EcssEvaluator.Evaluate(movementCatalog, rangedMovementModel)
            .ToDictionary(e => e.EntityId, StringComparer.Ordinal);
        Is(Property(rangedMovementEval["deer"], "flight").Range is null &&
           Property(rangedMovementEval["deer"], "ground_movement").Range is not null &&
           Property(rangedMovementEval["owl"], "flight").Range is not null,
            "neaplikovatelný let jelena nemá rozsah, pozemní pohyb a let sovy ano");

        // Překryv rozsahů není chyba, validace ho jen počítá.
        var overlaps = EcssRanges.Overlaps(evaluations);
        Is(overlaps.Count > 0 && overlaps.All(o => o.OverlapPoints > 0),
            "překryvy rozsahů se počítají pro dvojice entit");
        Is(issues.Any(i => i.Code == "range_overlap" && i.Severity == ValidationSeverity.Info) &&
           !issues.Any(i => i.Severity == ValidationSeverity.Error),
            "překryv rozsahů je informace, ne validační chyba");
        var wideModel = ceilingModel with
        {
            Properties = new[]
            {
                ceilingModel.Properties[0] with
                {
                    Spread = new ScoreSpread(150, EvidenceStatus.Estimated, "testovaci rozptyl"),
                },
            },
        };
        Is(EcssValidator.Validate(testCatalog, wideModel).Any(i => i.Code == "range_too_wide"),
            "validace varuje u příliš širokého rozsahu podle E1-36");
        var badSpreadModel = ceilingModel with
        {
            Properties = new[]
            {
                ceilingModel.Properties[0] with
                {
                    Spread = new ScoreSpread(-1, EvidenceStatus.Estimated, ""),
                },
            },
        };
        var badSpreadIssues = EcssValidator.Validate(testCatalog, badSpreadModel);
        Is(badSpreadIssues.Any(i => i.Code == "spread_range") &&
           badSpreadIssues.Any(i => i.Code == "spread_provenance"),
            "validace odmítne záporný rozptyl bez provenience");

        Section("Generování jedince z rozsahu");
        var humanEntity = catalog.Entities.First(e => e.Id == "clovek");
        var individual1 = IndividualGenerator.Generate(humanEntity, model, byId["clovek"], 42);
        var individual2 = IndividualGenerator.Generate(humanEntity, model, byId["clovek"], 42);
        var individual3 = IndividualGenerator.Generate(humanEntity, model, byId["clovek"], 43);
        Is(individual1.CommonFactor == individual2.CommonFactor &&
           individual1.MetricScores.Select(m => m.Score)
               .SequenceEqual(individual2.MetricScores.Select(m => m.Score)),
            "stejné semeno dá téhož jedince");
        Is(individual1.MetricScores.Select(m => m.Score)
               .Zip(individual3.MetricScores.Select(m => m.Score))
               .Any(pair => pair.First != pair.Second),
            "jiné semeno dá jiného jedince");
        Is(individual1.MetricScores.All(m => m.Score is null || m.Range is null ||
               (m.Score.Value >= m.Range.MinScore && m.Score.Value <= m.Range.MaxScore)),
            "hodnoty parametrů jedince jsou uvnitř rozsahů");
        Is(individual1.PropertyScores.All(p => p.Score is null || p.Range is null ||
               (p.Score.Value >= p.Range.MinScore && p.Score.Value <= p.Range.MaxScore)),
            "hodnoty vlastností jedince jsou uvnitř rozsahů a pod stropem");
        double populationMean = Enumerable.Range(0, 400)
            .Select(seed => IndividualGenerator.Generate(humanEntity, model, byId["clovek"], seed)
                .PropertyScores.First(p => p.PropertyId == "strength").Score!.Value)
            .Average();
        Near(populationMean, 400, 8, "průměr populace jedinců sedí na index druhu");
        var deerEntity = catalog.Entities.First(e => e.Id == "jelen_evropsky");
        var deerIndividual = IndividualGenerator.Generate(deerEntity, model, byId["jelen_evropsky"], 7);
        Is(deerIndividual.PropertyScores.All(p => p.Score is null || p.Score.Value <= 800),
            "jedinec biologického profilu nepřekročí strop 800");

        // Dílčí metrika nad stropem (P1) nesmí shodit generátor jedinců.
        var aboveCeilingModel = ceilingModel with
        {
            Metrics = ceilingModel.Metrics
                .Select(m => m.Id == "speed_ms"
                    ? m with { Anchors = new[] { Anchor(0, 0), Anchor(5, 400), Anchor(10, 800), Anchor(12, 1000) } }
                    : m)
                .ToArray(),
        };
        var aboveCeilingEntities = new[]
        {
            Entity("beast", new[] { Obs("speed_ms", 11.5, "m/s"), Obs("threshold_ppm", 0.01, "ppm") }),
            Entity("humanoid", new[] { Obs("speed_ms", 11.5, "m/s"), Obs("threshold_ppm", 0.01, "ppm") })
                with { IsHumanoid = true },
        };
        var aboveCeilingEval = EcssEvaluator.Evaluate(
            new EcssCatalog("test", aboveCeilingEntities), aboveCeilingModel)
            .ToDictionary(e => e.EntityId, StringComparer.Ordinal);
        bool generatorHolds = true;
        foreach (var entity in aboveCeilingEntities)
        {
            double cap = EcssRanges.CeilingFor(entity);
            var metricRange = aboveCeilingEval[entity.Id].MetricScores.First(s => s.MetricId == "speed_ms").Range!;
            generatorHolds &= metricRange.MinScore <= metricRange.MaxScore && metricRange.MaxScore == cap;
            for (long seed = 0; seed < 50; seed++)
            {
                var individual = IndividualGenerator.Generate(entity, aboveCeilingModel, aboveCeilingEval[entity.Id], seed);
                generatorHolds &= individual.MetricScores.All(m => m.Score is null || m.Score.Value <= cap) &&
                                  individual.PropertyScores.All(p => p.Score is null || p.Score.Value <= cap);
            }
        }
        Is(generatorHolds, "metrika nad stropem nespadne v generátoru a jedinec zůstane pod stropem 700 i 800");
        var invertedRange = EcssRanges.RangeFor(950, 50, 800);
        Is(invertedRange.MinScore == 750 && invertedRange.MaxScore == 800 && invertedRange.Index == 950,
            "rozsah indexu nad stropem počítá meze z ořezaného indexu");

        // Strop skóre vlastnosti podle P1 a Q1: ořez s příznakem, chyba jen mimo specialisty.
        var specialistBeast = aboveCeilingEntities[0] with { Id = "specialist", IsReferenceSpecialist = true };
        var specialistIssues = EcssValidator.Validate(new EcssCatalog("test", new[] { specialistBeast }), aboveCeilingModel);
        var specialistScore = Property(EcssEvaluator.Evaluate(
            new EcssCatalog("test", new[] { specialistBeast }), aboveCeilingModel)[0], "mixed");
        Is(!specialistIssues.Any(i => i.Severity == ValidationSeverity.Error) &&
           specialistIssues.Any(i => i.Code == "property_ceiling_clipped" && i.Severity == ValidationSeverity.Info) &&
           specialistScore.Score == 800 && specialistScore.WasCeilingClipped &&
           specialistScore.UnclippedScore > 800 && specialistScore.Range?.MaxScore == 800,
            "biologický specialista nad stropem projde validací, skóre je strop 800 s příznakem");
        Is(specialistIssues.Count(i => i.PropertyId == "mixed") == 1 &&
           !specialistIssues.Any(i => i.Code == "range_ceiling_clipped") &&
           EcssValidator.Validate(new EcssCatalog("test", new[] { aboveCeilingEntities[0] }), aboveCeilingModel)
               .Count(i => i.PropertyId == "mixed") == 1,
            "ořez skóre stropem se hlásí jednou, bez duplicitního varování range_ceiling_clipped");
        Is(Property(aboveCeilingEval["beast"], "mixed").Score == 800 &&
           EcssValidator.Validate(new EcssCatalog("test", new[] { aboveCeilingEntities[0] }), aboveCeilingModel)
               .Any(i => i.Code == "biological_ceiling" && i.Severity == ValidationSeverity.Error),
            "běžná biologická entita nad stropem má skóre 800 a chybu validace");
        Is(Property(aboveCeilingEval["humanoid"], "mixed").Score == 700 &&
           EcssValidator.Validate(new EcssCatalog("test", new[] { aboveCeilingEntities[1] with { IsReferenceSpecialist = true } }), aboveCeilingModel)
               .Any(i => i.Code == "humanoid_ceiling" && i.Severity == ValidationSeverity.Error),
            "humanoid nad stropem má skóre 700 a chybu i jako referenční jedinec");
        var anomaly = aboveCeilingEntities[0] with { Id = "anomaly", AllowAnomaly = true };
        var anomalyScore = Property(EcssEvaluator.Evaluate(new EcssCatalog("test", new[] { anomaly }), aboveCeilingModel)[0], "mixed");
        Is(!anomalyScore.WasCeilingClipped && anomalyScore.Score > 800 &&
           !EcssValidator.Validate(new EcssCatalog("test", new[] { anomaly }), aboveCeilingModel)
               .Any(i => i.Severity == ValidationSeverity.Error),
            "entita s povolenou anomálií se pod strop 800 neořezává");
        Is(evaluations.All(e => e.PropertyScores.All(p => !p.WasCeilingClipped)),
            "žádná entita katalogu 1A není ořezaná stropem");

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

    static double? MetricScore(EntityEvaluation evaluation, string metricId) =>
        evaluation.MetricScores.First(s => s.MetricId == metricId).Score;

    static double? Metric(EntityEvaluation evaluation, string metricId) =>
        evaluation.MetricScores.First(s => s.MetricId == metricId).Score;

    static string PresetsPath(string root) =>
        Path.Combine(root, "cs", "Willage.Organism.Tests", "Presets", "Generated", "EcssGeneratedPresets.cs");

    static string OverviewPath(string root) => Path.Combine(root, "ecss", "generovano", "prehled-skal.md");

    // Oficiální regenerace: zapíše oba generované výstupy jen při změně,
    // takže druhý běh nesáhne na žádný soubor.
    static int Regenerate(string root, EcssCatalog catalog, EcssModel model)
    {
        var deviations = DeviationJson.Load(Path.Combine(root, "ecss", "odchylky", "willage.json"));
        var adapted = WillageAdapter.Adapt(catalog, model, deviations);
        foreach (var issue in adapted.Issues.Where(i => i.Severity == ValidationSeverity.Error))
            Console.WriteLine($"  {issue.Severity} {issue.Code}: {issue.Message}");
        var outputs = new[]
        {
            (Path: PresetsPath(root), Text: PresetGenerator.GeneratePresetsCode(adapted, catalog, model, deviations)),
            (Path: OverviewPath(root), Text: PresetGenerator.GenerateOverview(adapted, catalog, model, deviations)),
        };
        foreach (var (path, text) in outputs)
        {
            bool same = File.Exists(path) && File.ReadAllText(path) == text;
            if (!same) File.WriteAllText(path, text);
            Console.WriteLine($"{(same ? "beze změny" : "přegenerováno")}: {Path.GetRelativePath(root, path)}");
        }
        Console.WriteLine($"Otisk vstupů {EcssFingerprint.Inputs(catalog, model, deviations)}.");
        return 0;
    }

    // Každá složka, která ovlivňuje výstup, musí změnit otisk vstupů.
    static void TestFingerprint(EcssCatalog catalog, EcssModel model, DeviationSet deviations)
    {
        string original = EcssFingerprint.Inputs(catalog, model, deviations);
        Is(EcssFingerprint.Inputs(catalog, model, deviations) == original,
            "nezměněný vstup dá stejný otisk");
        var shuffled = catalog with { Entities = catalog.Entities.Reverse().Select(e => e with
        {
            Tags = e.Tags.Reverse().ToArray(),
            Observations = e.Observations.Reverse().ToArray(),
        }).ToArray() };
        var shuffledModel = model with
        {
            Metrics = model.Metrics.Reverse().ToArray(),
            Properties = model.Properties.Reverse().ToArray(),
            Categories = model.Categories.Reverse().ToArray(),
        };
        Is(EcssFingerprint.Inputs(shuffled, shuffledModel, deviations) == original,
            "pořadí v souborech otisk nemění, serializace je kanonická");

        EcssCatalog WithEntity(Func<EcssEntity, EcssEntity> change) => catalog with
        {
            Entities = catalog.Entities.Select(e => e.Id == "jelen_evropsky" ? change(e) : e).ToArray(),
        };
        EcssModel WithMetric(Func<MetricDefinition, MetricDefinition> change) => model with
        {
            Metrics = model.Metrics.Select(m => m.Id == "smell_range_m" ? change(m) : m).ToArray(),
        };
        EcssModel WithProperty(Func<PropertyDefinition, PropertyDefinition> change) => model with
        {
            Properties = model.Properties.Select(p => p.Id == "smell" ? change(p) : p).ToArray(),
        };
        var spread = new ScoreSpread(33, EvidenceStatus.Estimated, "test");
        var variants = new (string Name, EcssCatalog Catalog, EcssModel Model, DeviationSet Deviations)[]
        {
            ("verze modelu", catalog, model with { Version = "jina" }, deviations),
            ("verze katalogu", catalog with { Version = "jina" }, model, deviations),
            ("minimální pokrytí", catalog, model with { MinimumCoverage = 0.7 }, deviations),
            ("surová hodnota kotvy", catalog, WithMetric(m => m with { Anchors = m.Anchors
                .Select((a, i) => i == 1 ? a with { RawValue = a.RawValue + 1 } : a).ToArray() }), deviations),
            ("úroveň kotvy", catalog, WithMetric(m => m with { Anchors = m.Anchors
                .Select((a, i) => i == 1 ? a with { Score = a.Score + 1 } : a).ToArray() }), deviations),
            ("směr metriky", catalog, WithMetric(m => m with { Direction = MetricDirection.LowerIsBetter }), deviations),
            ("rozptyl metriky", catalog, WithMetric(m => m with { Spread = spread }), deviations),
            ("váha", catalog, WithProperty(p => p with { Metrics = p.Metrics
                .Select((w, i) => i == 0 ? w with { Weight = w.Weight + 0.01 } : w).ToArray() }), deviations),
            ("agregace", catalog, WithProperty(p => p with { Aggregation = AggregationMethod.Minimum }), deviations),
            ("rozptyl vlastnosti", catalog, WithProperty(p => p with { Spread = spread }), deviations),
            ("práh kategorie", catalog, model with { Categories = model.Categories
                .Select((c, i) => i == 1 ? c with { MinScore = c.MinScore + 1 } : c).ToArray() }, deviations),
            ("id kategorie", catalog, model with { Categories = model.Categories
                .Select((c, i) => i == 1 ? c with { Id = "jina" } : c).ToArray() }, deviations),
            ("štítek bez mozku", WithEntity(e => e with { Tags = e.Tags.Append(DegreePreview.BrainlessTag).ToArray() }), model, deviations),
            ("is_humanoid", WithEntity(e => e with { IsHumanoid = !e.IsHumanoid }), model, deviations),
            ("is_reference_specialist", WithEntity(e => e with { IsReferenceSpecialist = !e.IsReferenceSpecialist }), model, deviations),
            ("allow_anomaly", WithEntity(e => e with { AllowAnomaly = !e.AllowAnomaly }), model, deviations),
            ("název entity", WithEntity(e => e with { Name = "jiny" }), model, deviations),
            ("prostředí pohybu", WithEntity(e => e with { MovementEnvironments = e.MovementEnvironments.Append("swimming").ToArray() }), model, deviations),
            ("surová hodnota", WithEntity(e => e with { Observations = e.Observations
                .Select((o, i) => i == 0 ? o with { Value = o.Value + 1 } : o).ToArray() }), model, deviations),
            ("rozptyl entity", WithEntity(e => e with { PropertySpreads = new[] { new PropertySpreadOverride("smell", spread) } }), model, deviations),
            ("odchylky", catalog, model, new DeviationSet(deviations.Version, new[]
            {
                new GameDeviation("clovek", "SpeciesMovement.RunSpeedMS", DeviationKind.Multiplier, 1.05, null,
                    "test", "test", "2026-12-15", 2.7),
            })),
            ("verze odchylek", catalog, model, deviations with { Version = "jina" }),
        };
        var unchanged = variants.Where(v => EcssFingerprint.Inputs(v.Catalog, v.Model, v.Deviations) == original)
            .Select(v => v.Name).ToArray();
        Is(unchanged.Length == 0, "změna každé složky vstupu změní otisk, beze změny: " + string.Join(", ", unchanged));
        Is(variants.Where(v => v.Name is not ("odchylky" or "verze odchylek"))
               .All(v => EcssFingerprint.Base(v.Catalog, v.Model) != EcssFingerprint.Base(catalog, model)) &&
           EcssFingerprint.Base(catalog, model) == EcssFingerprint.Base(shuffled, shuffledModel),
            "otisk základu bez odchylek reaguje na model a katalog a nezávisí na pořadí");

        var baseFingerprint = EcssFingerprint.Base(catalog, model);
        GameDeviation Recorded(string fingerprint) => new("clovek", "SpeciesMovement.RunSpeedMS",
            DeviationKind.Multiplier, 1.05, null, "test", "test", "2026-12-15", 2.7, fingerprint);
        var current = WillageAdapter.Adapt(catalog, model, new DeviationSet("test", new[] { Recorded(baseFingerprint) }));
        var outdated = WillageAdapter.Adapt(catalog, model with { MinimumCoverage = 0.7 },
            new DeviationSet("test", new[] { Recorded(baseFingerprint) }));
        Is(!current.Issues.Any(i => i.Code == "deviation_stale") &&
           outdated.Issues.Any(i => i.Code == "deviation_stale" && i.Severity == ValidationSeverity.Warning &&
                                    i.Message.Contains("otisk základu", StringComparison.Ordinal)),
            "odchylka s aktuálním otiskem základu projde, se starým otiskem je zastaralá");
    }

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
