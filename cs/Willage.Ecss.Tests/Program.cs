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
        if (args.Contains("--debug", StringComparer.Ordinal))
        {
            var debugDeviations = DeviationJson.Load(
                Path.Combine(root, "ecss", "odchylky", "willage.json"));
            var debugResult = WillageAdapter.Adapt(catalog, model, debugDeviations);
            Console.Write(PresetGenerator.GenerateDebugReport(
                debugResult, catalog, model, debugDeviations));
            return debugResult.Issues.Any(i => i.Severity == ValidationSeverity.Error) ? 1 : 0;
        }
        if (args.Length > 0)
        {
            Console.WriteLine($"Neznámý přepínač {string.Join(" ", args)}. Povolené jsou --regeneruj a --debug.");
            return 2;
        }

        Section("Katalog a model 2A");
        Is(catalog.Entities.Count == 5, "katalog 2A má 5 entit podle R2-02");
        Is(model.Properties.Select(p => p.Id).OrderBy(x => x, StringComparer.Ordinal)
            .SequenceEqual(new[]
            {
                "agility", "appearance", "charisma", "endurance", "explosiveness",
                "ground_movement", "hearing", "intelligence", "smell", "strength", "vision",
            }),
            "F1.3 plná sada vlastností bez letu a plavání odložených podle R2-05");
        Is(model.Metrics.Count == 35 && (model.RawMetrics?.Count ?? 0) == 18,
            "F1.3 model má 35 skórovaných a 18 neskorovaných metrik");
        var expectedNewMetrics = new Dictionary<string, (string Property, string Unit, MetricDirection Direction, double Weight, (double Raw, double Score)[] Anchors)>
        {
            ["direction_change_s"] = ("agility", "s", MetricDirection.LowerIsBetter, 1,
                new[] { (0.1, 800.0), (0.25, 700.0), (0.5, 500.0), (0.8, 400.0), (1.5, 200.0), (3.0, 0.0) }),
            ["acceleration_ms2"] = ("explosiveness", "m/s2", MetricDirection.HigherIsBetter, 1,
                new[] { (0.0, 0.0), (1.5, 200.0), (3.0, 400.0), (6.0, 700.0), (9.0, 800.0), (14.0, 1000.0) }),
            ["vision_range_m"] = ("vision", "m", MetricDirection.HigherIsBetter, 0.7,
                new[] { (0.0, 0.0), (20.0, 200.0), (80.0, 400.0), (200.0, 700.0), (400.0, 800.0), (1000.0, 1000.0) }),
            ["visual_field_deg"] = ("vision", "deg", MetricDirection.HigherIsBetter, 0.3,
                new[] { (0.0, 0.0), (100.0, 200.0), (200.0, 400.0), (300.0, 700.0), (350.0, 800.0), (360.0, 1000.0) }),
            ["hearing_range_m"] = ("hearing", "m", MetricDirection.HigherIsBetter, 1,
                new[] { (0.0, 0.0), (5.0, 200.0), (20.0, 400.0), (80.0, 700.0), (200.0, 800.0), (500.0, 1000.0) }),
            ["charisma_index"] = ("charisma", "index", MetricDirection.HigherIsBetter, 1,
                new[] { (0.0, 0.0), (50.0, 200.0), (100.0, 400.0), (175.0, 700.0), (200.0, 800.0), (250.0, 1000.0) }),
            ["appearance_index"] = ("appearance", "index", MetricDirection.HigherIsBetter, 1,
                new[] { (0.0, 0.0), (50.0, 200.0), (100.0, 400.0), (175.0, 700.0), (200.0, 800.0), (250.0, 1000.0) }),
        };
        Is(expectedNewMetrics.All(expected =>
           {
               var metric = model.Metrics.First(m => m.Id == expected.Key);
               var property = model.Properties.First(p => p.Id == expected.Value.Property);
               return metric.PropertyId == expected.Value.Property && metric.Unit == expected.Value.Unit &&
                      metric.Direction == expected.Value.Direction &&
                      property.Metrics.First(w => w.MetricId == expected.Key).Weight == expected.Value.Weight &&
                      metric.Anchors.Select(a => (a.RawValue, a.Score)).SequenceEqual(expected.Value.Anchors);
           }),
            "kotvy, váhy, jednotky a směry všech nových metrik F1.3 jsou přesně z exportu F0.1");
        Is(model.Properties.First(p => p.Id == "agility").Spread?.Points == 45 &&
           model.Properties.First(p => p.Id == "explosiveness").Spread?.Points == 45 &&
           model.Properties.First(p => p.Id == "vision").Spread?.Points == 35 &&
           model.Properties.First(p => p.Id == "hearing").Spread?.Points == 35 &&
           model.Properties.Where(p => p.Id is "charisma" or "appearance")
               .All(p => p.AppliesTo == "humanoid" && p.Spread is null),
            "rozptyly nových vlastností jsou z exportu, Charisma a Vzhled jsou jen pro humanoidy a vědomě bez rozptylu");
        Is(model.MinimumCoverage == 0.6, "minimální pokrytí je 0,6 podle E1-05");
        Is(model.Metrics.SelectMany(m => m.Anchors).All(a =>
               a.Source.Contains("pracovni odhad", StringComparison.Ordinal) &&
               a.Source.Contains("surova hodnota neschvalena", StringComparison.Ordinal) &&
               !a.Source.Contains("schvalene kotvy", StringComparison.Ordinal)),
            "provenience kotev je pravdivá: pracovní odhad, surová hodnota neschválená (Q7)");

        var issues = EcssValidator.Validate(catalog, model);
        foreach (var issue in issues)
            Console.WriteLine($"  {issue.Severity} {issue.Code}: {issue.Message}");
        Is(!issues.Any(i => i.Severity == ValidationSeverity.Error), "katalog 2A nemá validační chyby");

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
        Is(evaluations.All(e => e.PropertyScores
               .Where(p => p.IsApplicable)
               .All(p => p.Coverage == 1 && !p.IsProvisional)),
            "všechny aplikovatelné vlastnosti mají po F1.4 plné pokrytí");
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

        Section("Surové hodnoty F1.4");
        Is(catalog.Version == "ecss-katalog-2b-1" && catalog.Entities.All(e =>
               e.Observations.All(o => o.ModelVersion == model.Version) &&
               (e.RawValues ?? Array.Empty<RawObservation>()).All(o => o.ModelVersion == model.Version)),
            "katalog má novou verzi a všechny hodnoty jsou přerazítkované na aktuální model");
        double Raw(string entityId, string metricId) => catalog.Entities.First(e => e.Id == entityId)
            .RawValues!.First(o => o.MetricId == metricId).Value;
        double Observed(string entityId, string metricId) => catalog.Entities.First(e => e.Id == entityId)
            .Observations.First(o => o.MetricId == metricId).Value;
        Is(Observed("jelen_evropsky", "vision_range_m") == 40 &&
           Observed("vlk_obecny", "hearing_range_m") == 25 &&
           Observed("zajic_polni", "direction_change_s") == 0.25 &&
           Observed("clovek", "charisma_index") == 100 &&
           Raw("jelen_evropsky", "daily_energy_kj") == 27000 &&
           Raw("vlk_obecny", "stomach_capacity_kj") == 44010 &&
           Raw("zajic_polni", "flee_safe_distance_m") == 20 &&
           Raw("clovek", "flee_safe_distance_m") == 35,
            "hodnoty F1.4 vlka, býložravců i člověka jsou z exportu F0.1");
        Is(catalog.Entities.Where(e => !e.IsHumanoid).All(e =>
               e.Observations.All(o => o.MetricId is not ("charisma_index" or "appearance_index"))) &&
           catalog.Entities.First(e => e.Id == "clovek").RawValues!
               .All(o => o.MetricId is not ("length_min_m" or "length_max_m")),
            "neznámé a neaplikovatelné hodnoty F1.4 chybí, nezapisují se jako nula");
        var ceilingEntity = catalog.Entities.First(e => e.Id == "clovek_lidsky_strop");
        Is(ceilingEntity.Observations.Where(o => model.Metrics.First(m => m.Id == o.MetricId).PropertyId != "intelligence")
               .All(o => o.Source.Contains("predpoklad referencniho jedince", StringComparison.Ordinal)) &&
           ceilingEntity.RawValues!.All(o => o.Source.Contains("predpoklad referencniho jedince", StringComparison.Ordinal)),
            "hodnoty lidského stropu mimo Inteligenci jsou výslovně předpoklad, export ho neobsahuje");
        var expectedRaw = new Dictionary<string, string[]>
        {
            ["clovek"] = new[] { "mass_kg", "mass_min_kg", "mass_max_kg", "height_m", "height_min_m", "height_max_m", "length_m", "daily_energy_kj", "daily_water_ml", "stomach_capacity_kj", "energy_store_days", "stomach_emptying_hours", "intake_rate_kj_per_hour", "sleep_hours", "lifespan_days", "flee_safe_distance_m" },
            ["clovek_lidsky_strop"] = new[] { "mass_kg", "mass_min_kg", "mass_max_kg", "height_m", "height_min_m", "height_max_m", "length_m", "daily_energy_kj", "daily_water_ml", "stomach_capacity_kj", "energy_store_days", "stomach_emptying_hours", "intake_rate_kj_per_hour", "sleep_hours", "lifespan_days", "flee_safe_distance_m" },
            ["jelen_evropsky"] = model.RawMetrics!.Select(m => m.Id).ToArray(),
            ["vlk_obecny"] = model.RawMetrics!.Select(m => m.Id).ToArray(),
            ["zajic_polni"] = model.RawMetrics!.Select(m => m.Id).ToArray(),
        };
        Is(expectedRaw.All(expected => catalog.Entities.First(e => e.Id == expected.Key).RawValues!
               .Select(o => o.MetricId).OrderBy(id => id, StringComparer.Ordinal)
               .SequenceEqual(expected.Value.OrderBy(id => id, StringComparer.Ordinal))),
            "raw hodnoty F1.4 jsou úplné podle očekávaného seznamu, smazaná hodnota neprojde tiše");
        var humanF14 = catalog.Entities.First(e => e.Id == "clovek");
        Is(ceilingEntity.Observations.Where(o => model.Metrics.First(m => m.Id == o.MetricId).PropertyId != "intelligence")
               .All(o => humanF14.Observations.First(h => h.MetricId == o.MetricId).Value == o.Value) &&
           ceilingEntity.RawValues!.All(o => humanF14.RawValues!.First(h => h.MetricId == o.MetricId).Value == o.Value),
            "lidský strop má mimo Inteligenci přesně hodnoty průměrného člověka, jak tvrdí provenience");
        Is(catalog.Entities.Where(e => e.Id != "clovek_lidsky_strop").All(e =>
               e.RawValues!.Where(o => o.MetricId != "flee_safe_distance_m")
                   .All(o => o.EvidenceStatus == EvidenceStatus.Estimated &&
                             o.Source.StartsWith("pracovni odhad, export tabulky ECSS prototyp F0.1", StringComparison.Ordinal)) &&
               e.RawValues!.First(o => o.MetricId == "flee_safe_distance_m").Source
                   .StartsWith("rozhodnuta herni hodnota M06", StringComparison.Ordinal)),
            "provenience F1.4 je pracovní odhad z exportu, bezpečná vzdálenost rozhodnutá hodnota M06");
        Near(Score(byId["clovek"], "agility"), 400, 0.001, "Obratnost průměrného člověka je 400 podle exportu");
        Is(Score(byId["zajic_polni"], "agility") > Score(byId["vlk_obecny"], "agility") &&
           Score(byId["vlk_obecny"], "vision") > Score(byId["jelen_evropsky"], "vision"),
            "nové vlastnosti se vyhodnocují z dat, zajíc je obratnější než vlk a vlk vidí dál než jelen");

        Section("Lapsy F1.5");
        Is(issues.Count(i => i.Code == "lapse_stomach_below_daily_energy" && i.Severity == ValidationSeverity.Warning) == 4 &&
           issues.Count(i => i.Code == "lapse_flee_below_vision" && i.Severity == ValidationSeverity.Warning) == 5 &&
           issues.Count(i => i.Code == "lapse_typical_outside_range" && i.Severity == ValidationSeverity.Warning) == 2 &&
           !issues.Any(i => i.Code == "lapse_intake_below_digestion") &&
           !issues.Any(i => i.Severity == ValidationSeverity.Error),
            "katalog hlásí lapsy žaludku, bezpečné vzdálenosti a jelenových rozměrů jako varování, ne chyby");
        var lapseEntity = catalog.Entities.First(e => e.Id == "vlk_obecny") with
        {
            RawValues = catalog.Entities.First(e => e.Id == "vlk_obecny").RawValues!
                .Select(o => o.MetricId switch
                {
                    "intake_rate_kj_per_hour" => o with { Value = 100 },
                    "mass_min_kg" => o with { Value = 60 },
                    _ => o,
                }).ToArray(),
        };
        var lapseIssues = EcssValidator.Validate(catalog with
        {
            Entities = catalog.Entities.Select(e => e.Id == "vlk_obecny" ? lapseEntity : e).ToArray(),
        }, model);
        Is(lapseIssues.Any(i => i.Code == "lapse_intake_below_digestion" && i.Severity == ValidationSeverity.Warning) &&
           lapseIssues.Any(i => i.Code == "raw_range_order" && i.Severity == ValidationSeverity.Error),
            "příjem pod tokem trávení je varování, obrácený rozsah min a max je chyba");
        var boundaryEntity = catalog.Entities.First(e => e.Id == "vlk_obecny") with
        {
            Observations = catalog.Entities.First(e => e.Id == "vlk_obecny").Observations
                .Select(o => o.MetricId == "vision_range_m" ? o with { Value = 30 } : o).ToArray(),
            RawValues = catalog.Entities.First(e => e.Id == "vlk_obecny").RawValues!
                .Select(o => o.MetricId switch
                {
                    "stomach_capacity_kj" => o with { Value = 16300 },
                    "stomach_emptying_hours" => o with { Value = 25 },
                    "intake_rate_kj_per_hour" => o with { Value = 16300.0 / 25 },
                    _ => o,
                }).ToArray(),
        };
        var boundaryIssues = EcssValidator.Validate(catalog with
        {
            Entities = catalog.Entities.Select(e => e.Id == "vlk_obecny" ? boundaryEntity : e).ToArray(),
        }, model).Where(i => i.EntityId == "vlk_obecny").ToArray();
        Is(!boundaryIssues.Any(i => i.Code == "lapse_stomach_below_daily_energy") &&
           boundaryIssues.Any(i => i.Code == "lapse_intake_below_digestion") &&
           boundaryIssues.Any(i => i.Code == "lapse_digestion_below_daily_energy") &&
           !boundaryIssues.Any(i => i.Code == "lapse_flee_below_vision"),
            "hranice lapsů: žaludek roven denní energii a bezpečná vzdálenost rovna zraku projdou, příjem rovný toku trávení a průtok pod výdejem jsou laps");
        var equalSpeeds = catalog with
        {
            Entities = catalog.Entities.Select(e => e.Id == "vlk_obecny"
                ? e with { Observations = e.Observations.Select(o => o.MetricId == "trot_speed_ms"
                    ? o with { Value = e.Observations.First(x => x.MetricId == "walk_speed_ms").Value } : o).ToArray() }
                : e).ToArray(),
        };
        Is(EcssValidator.Validate(equalSpeeds, model).Any(i => i.Code == "speed_order" && i.Severity == ValidationSeverity.Error),
            "rovnost rychlostí je porušené pořadí podle listu 06, chyba");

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

        var rawBadCatalog = catalog with
        {
            Entities = catalog.Entities.Select(e => e.Id == "clovek"
                ? e with
                {
                    RawValues = new[]
                    {
                        new RawObservation("mass_kg", -1, "g", EvidenceStatus.Estimated, ""),
                        new RawObservation("mass_kg", 81, "kg", EvidenceStatus.Estimated, "testovaci odhad"),
                        new RawObservation("neznama_surova_metrika", 1, "m", EvidenceStatus.Estimated, "testovaci odhad"),
                    },
                }
                : e).ToArray(),
        };
        var rawBadIssues = EcssValidator.Validate(rawBadCatalog, model);
        Is(rawBadIssues.Any(i => i.Code == "duplicate_raw_value") &&
           rawBadIssues.Any(i => i.Code == "unknown_raw_metric") &&
           rawBadIssues.Any(i => i.Code == "raw_unit_mismatch") &&
           rawBadIssues.Any(i => i.Code == "raw_value_range") &&
           rawBadIssues.Any(i => i.Code == "raw_value_provenance") &&
           rawBadIssues.Any(i => i.Code == "raw_value_positive"),
            "validace neskorovaných metrik odmítne duplicitu, neznámou metriku, jednotku, rozsah, nulu i chybějící provenienci");
        Is(evaluations.Where(e => e.EntityId is "jelen_evropsky" or "vlk_obecny" or "zajic_polni")
               .All(e => e.PropertyScores.Where(p => p.PropertyId is "charisma" or "appearance")
                   .All(p => !p.IsApplicable && p.Score is null && p.Rank is null)) &&
           !issues.Any(i => i.Code == "property_unknown" && i.PropertyId is "charisma" or "appearance" &&
                            i.EntityId is "jelen_evropsky" or "vlk_obecny" or "zajic_polni"),
            "Charisma a Vzhled zvířat nejsou aplikovatelné a nehlásí se jako neznámé");
        var animalCharisma = catalog with
        {
            Entities = catalog.Entities.Select(e => e.Id == "vlk_obecny"
                ? e with { Observations = e.Observations.Append(Obs("charisma_index", 100, "index")).ToArray() }
                : e).ToArray(),
        };
        Is(EcssValidator.Validate(animalCharisma, model)
               .Any(i => i.Code == "property_not_applicable_values" && i.Severity == ValidationSeverity.Error),
            "validace odmítne Charisma zapsané zvířeti");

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
        Is(adapted.Presets.All(p => p.EffectiveValues.Keys.All(key =>
               !key.Contains("Flee", StringComparison.Ordinal) &&
               !key.Contains("SafeDistance", StringComparison.Ordinal))),
            "bezpečná vzdálenost útěku je průchozí hodnota M06 a adaptér ji nikdy negeneruje");

        Section("Cíle adaptéru F2.1");
        var speciesTypes = new Dictionary<string, Type>(StringComparer.Ordinal)
        {
            ["SpeciesIdentity"] = typeof(global::Willage.Organism.Identity.SpeciesIdentity),
            ["SpeciesAnatomy"] = typeof(global::Willage.Organism.Anatomy.SpeciesAnatomy),
            ["SpeciesNeeds"] = typeof(global::Willage.Organism.Needs.SpeciesNeeds),
            ["SpeciesNutrition"] = typeof(global::Willage.Organism.Nutrition.SpeciesNutrition),
            ["SpeciesPerception"] = typeof(global::Willage.Organism.Perception.SpeciesPerception),
            ["SpeciesMovement"] = typeof(global::Willage.Organism.Movement.SpeciesMovement),
        };
        bool TargetFieldExists(string key)
        {
            var parts = key.Split('.');
            var property = speciesTypes.TryGetValue(parts[0], out var type)
                ? type.GetProperty(parts[1])
                : null;
            return property is not null &&
                   (property.PropertyType == typeof(double) || property.PropertyType == typeof(double?));
        }
        Is(AdapterTargets.All.Where(t => t.Kind == AdapterTargetKind.Existing)
               .All(t => TargetFieldExists(t.Key)) &&
           AdapterTargets.Categorical.All(key =>
           {
               var parts = key.Split('.');
               return speciesTypes[parts[0]].GetProperty(parts[1])?.PropertyType == typeof(string);
           }),
            "F2.1 každý existující cíl adaptéru odpovídá číselnému poli Species* v Organismu (reflexe)");
        Is(AdapterTargets.All.Where(t => t.Kind != AdapterTargetKind.Existing)
               .Select(t => t.Key).OrderBy(k => k, StringComparer.Ordinal)
               .SequenceEqual(new[]
               {
                   "SpeciesMovement.FlightCruiseSpeedMS", "SpeciesMovement.FlightMaxSpeedMS",
                   "SpeciesMovement.SprintSpeedMS", "SpeciesMovement.SwimCruiseSpeedMS",
                   "SpeciesMovement.SwimMaxSpeedMS", "SpeciesMovement.TrotSpeedMS",
               }) &&
           AdapterTargets.All.Where(t => t.Kind != AdapterTargetKind.Existing)
               .All(t => !TargetFieldExists(t.Key)),
            "F2.1 neexistující cíle jsou jen budoucí let a plavání a mezivýsledky klusu a sprintu");
        Is(AdapterTargets.All.Select(t => t.Key).Distinct(StringComparer.Ordinal).Count() == AdapterTargets.All.Count &&
           AdapterTargets.All.All(t => t.PropertyId is null ||
               model.Properties.Any(p => p.Id == t.PropertyId) ||
               t.PropertyId is "flight" or "swimming") &&
           AdapterTargets.All.Where(t => t.Kind == AdapterTargetKind.Future)
               .Select(t => t.SourceMetricId).OrderBy(x => x, StringComparer.Ordinal)
               .SequenceEqual(new[]
               {
                   "flight_cruise_speed_ms", "flight_max_speed_ms",
                   "swim_cruise_speed_ms", "swim_max_speed_ms",
               }),
            "F2.1 klíče cílů jsou jedinečné, vlastnosti existují a budoucí metriky jsou přesně let a plavání");
        // Úplnost metrik: každá metrika modelu je zdroj cíle, vyloučená
        // s důvodem, nebo dílčí metrika vlastnosti, jejíž výstup je
        // skóre a náhled stupňů, ne pole Species*.
        var mappedMetrics = AdapterTargets.All.Select(t => t.SourceMetricId)
            .Where(m => m is not null).ToHashSet(StringComparer.Ordinal);
        Is(model.Metrics.All(m => mappedMetrics.Contains(m.Id) ||
               AdapterTargets.ExcludedMetrics.ContainsKey(m.Id) ||
               m.PropertyId is "strength" or "endurance" or "intelligence" or "smell" or
                   "agility" or "explosiveness" or "charisma" or "appearance") &&
           (model.RawMetrics ?? Array.Empty<RawMetricDefinition>())
               .All(m => mappedMetrics.Contains(m.Id) || AdapterTargets.ExcludedMetrics.ContainsKey(m.Id)),
            "F2.1 každá metrika modelu je mapovaná, vyloučená s důvodem, nebo jen do skóre a náhledu");
        // Úplnost polí: každé číselné pole šesti tříd Species* je cíl
        // adaptéru, nebo výslovně herní ladění či odvozené pole.
        var excludedFields = new HashSet<string>(StringComparer.Ordinal)
        {
            // Herní konfigurace a ladění podle R2-03.
            "SpeciesIdentity.Danger", "SpeciesIdentity.Rarity", "SpeciesIdentity.TrophicLevel",
            "SpeciesAnatomy.SizeClass",
            "SpeciesNeeds.BaseHungerRate", "SpeciesNeeds.ActivityHungerRate",
            "SpeciesNeeds.BaseThirstRate", "SpeciesNeeds.ActivityThirstRate",
            "SpeciesNeeds.NightWakeRate", "SpeciesNeeds.NightWakeFatigueMult",
            "SpeciesNeeds.RestEffectFactor", "SpeciesNeeds.SprintSecondsPerPoint",
            "SpeciesNeeds.SprintRecoverySeconds", "SpeciesNeeds.SafetyGrowthRate",
            "SpeciesNeeds.SafetyDecayRate", "SpeciesNeeds.SocialContactGrowthRate",
            "SpeciesNutrition.EnergyStoreMinDays", "SpeciesNutrition.EnergyStoreMaxDays",
            "SpeciesNutrition.IntakeFlowRatio", "SpeciesNutrition.DietType",
            "SpeciesPerception.SoundOutputRadiusM", "SpeciesPerception.SmellOutputRadiusM",
            "SpeciesPerception.VisibilityBase", "SpeciesPerception.ActiveAwarenessBonusPercent",
            "SpeciesPerception.SuspiciousThreshold", "SpeciesPerception.DetectedThreshold",
            "SpeciesPerception.DetectedReturnThreshold", "SpeciesPerception.SuspiciousReturnThreshold",
            "SpeciesPerception.FillRatePerSecond", "SpeciesPerception.DecayRatePerSecond",
            "SpeciesPerception.BlacklistListMultiplier", "SpeciesPerception.UnlistedListMultiplier",
            "SpeciesPerception.WhitelistListMultiplier",
            "SpeciesMovement.BaseMobility", "SpeciesMovement.SneakSpeedMS",
            "SpeciesMovement.CrawlSpeedMult",
        };
        var numericFields = speciesTypes.SelectMany(kv => kv.Value.GetProperties()
                .Where(pr => pr.PropertyType == typeof(double) || pr.PropertyType == typeof(double?) ||
                             pr.PropertyType == typeof(int) || pr.PropertyType.IsEnum)
                .Select(pr => kv.Key + "." + pr.Name))
            .ToHashSet(StringComparer.Ordinal);
        Is(numericFields.All(field => AdapterTargets.All.Any(t => t.Key == field) ||
               excludedFields.Contains(field)) &&
           excludedFields.All(numericFields.Contains),
            "F2.1 každé číselné pole Species* je cíl adaptéru, nebo výslovně vyloučené herní ladění");
        var wolfPreset = adapted.Presets.First(p => p.EntityId == "vlk_obecny");
        var deerPreset = adapted.Presets.First(p => p.EntityId == "jelen_evropsky");
        Is(wolfPreset.EffectiveValues["SpeciesIdentity.LifespanDays"] == 2008 &&
           wolfPreset.EffectiveValues["SpeciesAnatomy.HeightM"] == 0.8 &&
           wolfPreset.EffectiveValues["SpeciesNutrition.DailyEnergyNeedKJ"] == 16300 &&
           wolfPreset.EffectiveValues["SpeciesNeeds.FullSleepBaseHours"] == 8 &&
           deerPreset.EffectiveValues["SpeciesNutrition.DailyWaterNeedMl"] == 12000 &&
           deerPreset.EffectiveValues["SpeciesAnatomy.MassKgMax"] == 300,
            "F2.1 adaptér mapuje identitu, anatomii, potřeby a výživu vlka i býložravce ze surových hodnot");
        Is(wolfPreset.EffectiveValues.ContainsKey("SpeciesPerception.VisionRangeM") &&
           wolfPreset.EffectiveValues.ContainsKey("SpeciesPerception.VisionAngleDeg") &&
           wolfPreset.EffectiveValues.ContainsKey("SpeciesPerception.HearingInputRadiusM") &&
           adapted.Presets.All(p => p.EffectiveValues.Keys.All(key =>
               AdapterTargets.All.Any(t => t.Key == key))),
            "F2.1 vstupy vnímání se mapují a preset nenese klíč mimo registr cílů");
        var earlyDeviation = WillageAdapter.Adapt(catalog, model, new DeviationSet("test", new[]
        {
            new GameDeviation("vlk_obecny", "SpeciesAnatomy.HeightM", DeviationKind.Additive, -5, null,
                "testovaci duvod", "test", "2026-12-15", 0.8),
        }));
        Is(earlyDeviation.Issues.Any(i => i.Code == "deviation_additive_target" && i.Severity == ValidationSeverity.Error),
            "F2.4 aditivní odchylka na fyzikální veličinu se odmítne, patří násobek");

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
            Deviation("clovek", "SpeciesMovement.TrotSpeedMS", DeviationKind.Multiplier, 1.2, 2.03),
        }));
        Is(crossSpecies.Issues.Any(i => i.Code == "deviation_cross_species"),
            "odchylka přes jiný druh na škále varuje podle E1-18");
        var overLimit = WillageAdapter.Adapt(catalog, model, new DeviationSet("test", new[]
        {
            Deviation("clovek", "SpeciesMovement.RunSpeedMS", DeviationKind.Multiplier, 1.4, 2.7),
        }));
        Is(overLimit.Issues.Any(i => i.Code == "deviation_limit" && i.Severity == ValidationSeverity.Error),
            "odchylka nad 25 procent bez schválení Jana je chyba");

        Section("Odchylky na všechny parametry F2.4");
        var heightDeviation = WillageAdapter.Adapt(catalog, model, new DeviationSet("test", new[]
        {
            Deviation("vlk_obecny", "SpeciesAnatomy.HeightM", DeviationKind.Multiplier, 1.05, 0.8),
        }));
        Near(heightDeviation.Presets.First(p => p.EntityId == "vlk_obecny")
                .EffectiveValues["SpeciesAnatomy.HeightM"], 0.84, 0.001,
            "F2.4 odchylka násobkem projde na nový parametr anatomie");
        var staleNew = WillageAdapter.Adapt(catalog, model, new DeviationSet("test", new[]
        {
            Deviation("vlk_obecny", "SpeciesAnatomy.HeightM", DeviationKind.Multiplier, 1.05, 0.5),
        }));
        Is(staleNew.Issues.Any(i => i.Code == "deviation_stale"),
            "F2.4 zastaralá odchylka na nový parametr se označí deviation_stale");
        var angleDeviation = WillageAdapter.Adapt(catalog, model, new DeviationSet("test", new[]
        {
            Deviation("zajic_polni", "SpeciesPerception.VisionAngleDeg", DeviationKind.Multiplier, 1.1, 340),
        }));
        Is(angleDeviation.Issues.Any(i => i.Code == "deviation_result" && i.Severity == ValidationSeverity.Error),
            "F2.4 odchylka úhlu zraku nad 360 stupňů je chyba domény");
        var rangeDeviation = WillageAdapter.Adapt(catalog, model, new DeviationSet("test", new[]
        {
            Deviation("vlk_obecny", "SpeciesAnatomy.HeightMMin", DeviationKind.Multiplier, 1.4, 0.7, review: "schvalena_janem"),
        }));
        Is(rangeDeviation.Issues.Any(i => i.Code == "deviation_result" && i.Severity == ValidationSeverity.Error) &&
           rangeDeviation.Presets.First(p => p.EntityId == "vlk_obecny")
               .EffectiveValues["SpeciesAnatomy.HeightMMin"] == 0.7,
            "F2.4 odchylka obracející rozsah anatomie je chyba a neuplatní se");
        var speedDeviation = WillageAdapter.Adapt(catalog, model, new DeviationSet("test", new[]
        {
            Deviation("clovek", "SpeciesMovement.TrotSpeedMS", DeviationKind.Multiplier, 1.1),
        }));
        var speedPreset = speedDeviation.Presets.First(p => p.EntityId == "clovek");
        Near(speedPreset.EffectiveValues["SpeciesMovement.TrotSpeedMult"],
            speedPreset.EffectiveValues["SpeciesMovement.TrotSpeedMS"] /
            speedPreset.EffectiveValues["SpeciesMovement.WalkSpeedMS"], 0.001,
            "F2.4 po odchylce rychlosti se násobič přepočítá");
        var multDeviation = WillageAdapter.Adapt(catalog, model, new DeviationSet("test", new[]
        {
            Deviation("clovek", "SpeciesMovement.TrotSpeedMult", DeviationKind.Multiplier, 1.05, 1.45),
        }));
        Near(multDeviation.Presets.First(p => p.EntityId == "clovek")
                .EffectiveValues["SpeciesMovement.TrotSpeedMult"], 1.5225, 0.001,
            "F2.4 odchylka přímo na násobič je konečné doladění a nepřepočítá se");
        var orderDeviation = WillageAdapter.Adapt(catalog, model, new DeviationSet("test", new[]
        {
            Deviation("clovek", "SpeciesMovement.WalkSpeedMS", DeviationKind.Multiplier, 1.2, 1.4),
            Deviation("clovek", "SpeciesMovement.TrotSpeedMS", DeviationKind.Multiplier, 0.8),
        }));
        Is(orderDeviation.Issues.Any(i => i.Code == "deviation_result"),
            "F2.4 odchylka porušující pořadí rychlostí je chyba domény");

        var badMult = WillageAdapter.Adapt(catalog, model, new DeviationSet("test", new[]
        {
            Deviation("clovek", "SpeciesMovement.SprintSpeedMult", DeviationKind.Multiplier, 0.5, 1.7,
                review: "schvalena_janem"),
        }));
        Is(badMult.Issues.Any(i => i.Code == "deviation_result"),
            "F2.4 násobič nejvýš 1 je chyba domény");
        Near(badMult.Presets.First(p => p.EntityId == "clovek")
                .EffectiveValues["SpeciesMovement.SprintSpeedMult"], 1.7, 0.001,
            "F2.4 odchylky entity s chybou domény se atomicky neuplatní");
        var inventedFlight = WillageAdapter.Adapt(catalog, model, new DeviationSet("test", new[]
        {
            Deviation("vlk_obecny", "SpeciesMovement.FlightCruiseSpeedMS", DeviationKind.Multiplier, 1.05, 10),
        }));
        Is(inventedFlight.Issues.Any(i => i.Code == "deviation_base_missing") &&
           !inventedFlight.Presets.First(p => p.EntityId == "vlk_obecny")
               .EffectiveValues.ContainsKey("SpeciesMovement.FlightCruiseSpeedMS"),
            "F2.4 odchylka nevymyslí rychlost letu druhu bez zdrojové metriky");
        var duplicateDeviation = WillageAdapter.Adapt(catalog, model, new DeviationSet("test", new[]
        {
            Deviation("clovek", "SpeciesMovement.RunSpeedMS", DeviationKind.Multiplier, 1.05, 2.7),
            Deviation("clovek", "SpeciesMovement.RunSpeedMS", DeviationKind.Multiplier, 1.1, 2.7),
        }));
        Is(duplicateDeviation.Issues.Any(i => i.Code == "deviation_duplicate" &&
               i.Severity == ValidationSeverity.Error),
            "F2.4 duplicitní odchylka na tentýž cíl je chyba");
        var zeroAwareness = WillageAdapter.Adapt(catalog, model, new DeviationSet("test", new[]
        {
            Deviation("clovek", "SpeciesPerception.PassiveAwarenessPercent", DeviationKind.Additive, -15, 15),
        }));
        Is(zeroAwareness.Presets.First(p => p.EntityId == "clovek")
               .EffectiveValues["SpeciesPerception.PassiveAwarenessPercent"] == 0 &&
           !zeroAwareness.Issues.Any(i => i.Code == "deviation_result"),
            "F2.4 všímavost smí být nula");
        var percentMultiplier = WillageAdapter.Adapt(catalog, model, new DeviationSet("test", new[]
        {
            Deviation("clovek", "SpeciesPerception.PassiveAwarenessPercent", DeviationKind.Multiplier, 2, 15),
        }));
        Is(percentMultiplier.Issues.Any(i => i.Code == "deviation_limit" &&
               i.Severity == ValidationSeverity.Error),
            "F2.4 násobek na procentech se posuzuje v procentních bodech podle E1-20");

        Section("Generátor 1B");
        string generatedCode = PresetGenerator.GeneratePresetsCode(adapted, catalog, model, deviations);
        string storedCode = File.ReadAllText(PresetsPath(root));
        Is(generatedCode == storedCode,
            $"kontrola regenerace presetů prochází, při záměrné změně vstupů regeneruj příkazem {RegenerateCommand}");
        Is(!System.Text.RegularExpressions.Regex.IsMatch(generatedCode, @"\d\.\d{5,}"),
            "generované presety nemají šum desetinných čísel, nejvýše 4 desetinná místa");
        Is(!generatedCode.Contains("flee", StringComparison.OrdinalIgnoreCase) &&
           !generatedCode.Contains("SafeDistance", StringComparison.Ordinal),
            "generované presety bezpečnou vzdálenost útěku nenesou, je to hodnota M06");
        string overview = PresetGenerator.GenerateOverview(adapted, catalog, model, deviations);
        string storedOverview = File.ReadAllText(OverviewPath(root));
        Is(overview == storedOverview,
            $"kontrola regenerace přehledu prochází, při záměrné změně vstupů regeneruj příkazem {RegenerateCommand}");
        Is(overview.Contains(DegreePreview.Label, StringComparison.Ordinal), "přehled označuje náhled stupňů");
        Is(generatedCode.Contains(EcssFingerprint.Inputs(catalog, model, deviations), StringComparison.Ordinal) &&
           overview.Contains(EcssFingerprint.Inputs(catalog, model, deviations), StringComparison.Ordinal),
            "výstupy nesou aktuální otisk vstupů");

        Section("Debug výpis provenience F2.5");
        string debugReport = PresetGenerator.GenerateDebugReport(adapted, catalog, model, deviations);
        Is(debugReport.Contains(model.Version, StringComparison.Ordinal) &&
           debugReport.Contains(catalog.Version, StringComparison.Ordinal) &&
           debugReport.Contains(deviations.Version, StringComparison.Ordinal) &&
           debugReport.Contains(AdapterVersion.Current, StringComparison.Ordinal) &&
           debugReport.Contains(EcssFingerprint.Inputs(catalog, model, deviations), StringComparison.Ordinal),
            "F2.5 debug výpis nese verze modelu, katalogu, odchylek a adaptéru i otisk vstupů");
        Is(debugReport.Contains("modul SpeciesMovement", StringComparison.Ordinal) &&
           debugReport.Contains("modul SpeciesNutrition", StringComparison.Ordinal) &&
           debugReport.Contains("SpeciesMovement.WalkSpeedMS", StringComparison.Ordinal) &&
           !debugReport.Contains("flee_safe_distance_m =", StringComparison.Ordinal),
            "F2.5 debug výpis ukazuje konfiguraci modulů vedle provenience, bezpečná vzdálenost není parametr presetu");
        Is(PresetGenerator.GenerateDebugReport(adapted, catalog, model, deviations) == debugReport &&
           adapted.Presets.All(p => debugReport.Contains($"entita {p.EntityId}", StringComparison.Ordinal)) &&
           debugReport.Contains("SpeciesMovement.FlightCruiseSpeedMS (budoucí) = null", StringComparison.Ordinal) &&
           debugReport.Contains(EcssFingerprint.Base(catalog, model), StringComparison.Ordinal),
            "F2.5 debug výpis je deterministický, má všechny entity, budoucí cíle a otisk základu");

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
            "žádná entita katalogu 2A není ořezaná stropem");

        Section("Anatomie vnořená migrace N1");
        // N1.1 slovník: skupiny objektů, entity s uzavřenými
        // variantami podle D4, funkce, úchopy a obrany jako data.
        Is(model.Anatomy is not null &&
           model.Anatomy.ObjectGroups.Select(g => g.Key).SequenceEqual(new[]
               { "hlava", "trup", "koncetina", "ocas", "kridlo", "ploutev", "chapadlo" }) &&
           model.Anatomy.Functions.SequenceEqual(new[] { "pohyb", "uchop", "utok", "smysl", "obrana" }) &&
           model.Anatomy.GripTypes.SequenceEqual(new[] { "plny", "castecny", "zobak", "chapadlo", "chobot", "zadny" }) &&
           model.Anatomy.DefenseCodes.SequenceEqual(new[] { "kuze", "srst", "krunyr", "zadna" }),
            "model nese 7 skupin objektů včetně trupu, 5 funkcí, 6 typů úchopu a 4 kódy obrany po migraci N1");
        Is(model.Anatomy!.ObjectGroups.All(g =>
               g.AllowedEntities.All(a => model.Anatomy.EntityTypes.Any(e => e.Key == a)) &&
               g.Variants.Count > 0) &&
           model.Anatomy.EntityTypes.First(e => e.Key == "oci").Variants
               .SequenceEqual(new[] { "predni", "bocni", "temenni", "slozene", "jednoduche" }) &&
           model.Anatomy.EntityTypes.First(e => e.Key == "usta").Variants.Count == 0,
            "povolené entity existují ve slovníku, oči mají uzavřené varianty podle D4 a ústa žádné");
        Is(model.Anatomy.ObjectGroups.Select(g => g.Key)
               .Concat(model.Anatomy.ObjectGroups.SelectMany(g => g.AllowedEntities.Concat(g.Variants)))
               .Concat(model.Anatomy.EntityTypes.SelectMany(e => e.Variants.Prepend(e.Key)))
               .Concat(model.Anatomy.Functions).Concat(model.Anatomy.GripTypes)
               .Concat(model.Anatomy.DefenseCodes)
               .All(EcssAnatomy.IsValidKey),
            "všechny klíče anatomie projdou tvarem IsValidId podle R2-23");
        // N1.3 katalog: profily vnořené, provenience pracovní odhad.
        Is(catalog.Entities.All(e => e.Anatomy is not null &&
               e.Anatomy.EvidenceStatus == EvidenceStatus.Estimated &&
               e.Anatomy.Source.StartsWith("pracovní odhad, R2-18", StringComparison.Ordinal) &&
               e.Anatomy.Objects.All(obj => obj.EvidenceStatus == EvidenceStatus.Estimated &&
                   obj.Entities.All(en => en.EvidenceStatus == EvidenceStatus.Estimated))),
            "každá entita má vnořený profil anatomie s proveniencí pracovní odhad");
        AnatomyProfile ProfileOf(string id) => catalog.Entities.First(e => e.Id == id).Anatomy!;
        Is(ProfileOf("clovek").GripCapablePartCount == 2 &&
           ProfileOf("clovek_lidsky_strop").GripCapablePartCount == 2 &&
           ProfileOf("vlk_obecny").GripCapablePartCount == 1 &&
           ProfileOf("jelen_evropsky").GripCapablePartCount == 0 &&
           ProfileOf("jelen_evropsky").GripType == "zadny" &&
           ProfileOf("zajic_polni").GripCapablePartCount == 0 &&
           ProfileOf("zajic_polni").GripType == "zadny",
            "části schopné úchopu: člověk a lidský strop 2, vlk 1, jelen a zajíc 0 a úchop zadny");
        Is(!issues.Any(i => i.Code.StartsWith("anatomy", StringComparison.Ordinal) ||
                            i.Code.StartsWith("lapse_anatomy", StringComparison.Ordinal)),
            "data anatomie katalogu po migraci nemají chybu ani laps anatomie");
        // Ekvivalence proti základně N1.0: celky sedí, jediné věcné
        // odchylky jsou přidaný trup a jelení parohy místo rohu.
        var baselineTotals = new Dictionary<string, Dictionary<string, int>>
        {
            ["clovek"] = new() { ["hlava"] = 1, ["trup"] = 1, ["ruka"] = 2, ["noha"] = 2, ["oci"] = 2, ["usi"] = 2, ["usta"] = 1 },
            ["clovek_lidsky_strop"] = new() { ["hlava"] = 1, ["trup"] = 1, ["ruka"] = 2, ["noha"] = 2, ["oci"] = 2, ["usi"] = 2, ["usta"] = 1 },
            ["vlk_obecny"] = new() { ["hlava"] = 1, ["trup"] = 1, ["noha"] = 4, ["ocas"] = 1, ["oci"] = 2, ["usi"] = 2, ["usta"] = 1 },
            ["jelen_evropsky"] = new() { ["hlava"] = 1, ["trup"] = 1, ["noha"] = 4, ["ocas"] = 1, ["oci"] = 2, ["usi"] = 2, ["usta"] = 1, ["parohy"] = 2 },
            ["zajic_polni"] = new() { ["hlava"] = 1, ["trup"] = 1, ["noha"] = 4, ["ocas"] = 1, ["oci"] = 2, ["usi"] = 2, ["usta"] = 1 },
        };
        Is(baselineTotals.All(expected =>
           {
               var profile = ProfileOf(expected.Key);
               var totals = new Dictionary<string, int>(StringComparer.Ordinal);
               foreach (var obj in profile.Objects)
               {
                   string key = obj.Group == "koncetina" ? obj.Variant : obj.Group;
                   totals[key] = totals.GetValueOrDefault(key) + obj.Count;
                   foreach (var en in obj.Entities)
                       totals[en.Type] = totals.GetValueOrDefault(en.Type) +
                           obj.Count * en.CountPerObject;
               }
               return totals.Count == expected.Value.Count &&
                      expected.Value.All(kv => totals.GetValueOrDefault(kv.Key) == kv.Value);
           }),
            "ekvivalence N1.3: celky 5 profilů sedí se základnou, odchylky jen trup a parohy");
        Is(catalog.Entities.All(e => EcssAnatomy.VitalObjectCount(ProfileOf(e.Id)) == 2),
            "vitální objekty jsou po migraci 2 u každého profilu, hlava a trup");
        Is(EcssAnatomy.FreePartCount(ProfileOf("clovek")) == 2 &&
           EcssAnatomy.FreePartCount(ProfileOf("clovek_lidsky_strop")) == 2 &&
           EcssAnatomy.FreePartCount(ProfileOf("vlk_obecny")) == 1 &&
           EcssAnatomy.FreePartCount(ProfileOf("jelen_evropsky")) == 0 &&
           EcssAnatomy.FreePartCount(ProfileOf("zajic_polni")) == 0,
            "volné části 2, 2, 1, 0, 0, vlk přes ústa uvnitř hlavy a člověk přes variantu ruka");
        Is(ProfileOf("jelen_evropsky").Objects
               .SelectMany(o => o.Entities).Any(en => en.Type == "parohy" &&
                   en.Source.Contains("migrace N1", StringComparison.Ordinal)) &&
           catalog.Entities.All(e => ProfileOf(e.Id).Objects
               .First(o => o.Group == "trup").Source.Contains("D5", StringComparison.Ordinal)),
            "jelení parohy a pracovní trup podle D5 nesou poznámku migrace v provenienci");

        // Dopočty nad vnořeným tvarem: hydra, ztráta hlavy, nasycení.
        AnatomyEntity Ent(string type, int count, params string[] functions) =>
            new(type, count, functions, "kuze", EvidenceStatus.Estimated, "testovaci odhad");
        AnatomyObject Obj(string group, string variant, int count, string[] functions,
                params AnatomyEntity[] entities) =>
            new(group, variant, count, functions, group is "hlava" or "trup", "kuze",
                entities, EvidenceStatus.Estimated, "testovaci odhad");
        var hydra = new AnatomyProfile("zadny", 0, new[]
        {
            Obj("trup", "standardni", 1, new[] { "obrana" }),
            Obj("hlava", "standardni", 3, new[] { "smysl" },
                Ent("oci", 2, "smysl"), Ent("usi", 2, "smysl"), Ent("usta", 1, "utok")),
        }, EvidenceStatus.Fictional, "testovaci hydra");
        Is(EcssAnatomy.TotalEntityCount(hydra, "oci") == 6 &&
           EcssAnatomy.TotalEntityCount(hydra, "usta") == 3 &&
           EcssAnatomy.ObjectCount(hydra, "hlava") == 3,
            "hydra se 3 hlavami má oči 6 a ústa 3 dopočtem z počtu na hlavu");
        var hydraMinusHead = hydra with
        {
            Objects = hydra.Objects.Select(o => o.Group == "hlava" ? o with { Count = 2 } : o).ToArray(),
        };
        Is(EcssAnatomy.TotalEntityCount(hydraMinusHead, "oci") == 4,
            "ztráta hlavy odebere její entity v dopočtu bez ručních celkových počtů");
        var minimumProfile = new AnatomyProfile("plny", 1, new[]
        {
            Obj("trup", "standardni", 1, new[] { "obrana" }),
            Obj("hlava", "standardni", 1, new[] { "smysl" }),
            Obj("koncetina", "ruka", 2, new[] { "uchop" }),
            Obj("koncetina", "noha", 2, new[] { "pohyb", "uchop" }),
        }, EvidenceStatus.Estimated, "testovaci odhad");
        Is(EcssAnatomy.FreePartCount(minimumProfile) == 1 &&
           EcssAnatomy.FreePartCount(minimumProfile with { GripCapablePartCount = 5 }) == 2,
            "volné části jsou minimum a nositel s úchopem i pohybem se nepočítá");
        var hugeProfile = new AnatomyProfile("plny", int.MaxValue, new[]
        {
            Obj("trup", "standardni", 1, new[] { "obrana" }),
            Obj("chapadlo", "uchopove", int.MaxValue, new[] { "uchop" },
                Ent("prisavky", int.MaxValue, "uchop")),
        }, EvidenceStatus.Estimated, "testovaci odhad");
        Is(EcssAnatomy.GripPartCount(hugeProfile) == int.MaxValue &&
           EcssAnatomy.FreePartCount(hugeProfile) == int.MaxValue &&
           EcssAnatomy.TotalEntityCount(hugeProfile, "prisavky") == int.MaxValue,
            "extrémní počty objektů a entit nepřetečou do záporna a neobejdou R2-27");

        // Validace profilu a slovníku, každé pravidlo s chybnými daty.
        EcssCatalog WithAnatomy(string id, AnatomyProfile? profile) => catalog with
        {
            Entities = catalog.Entities.Select(e => e.Id == id ? e with { Anatomy = profile } : e).ToArray(),
        };
        bool HasCode(EcssCatalog testCatalog, string code) =>
            EcssValidator.Validate(testCatalog, model).Any(i => i.Code == code);
        var wolfProfile = ProfileOf("vlk_obecny");
        AnatomyProfile WolfObjects(Func<AnatomyObject, AnatomyObject> change) => wolfProfile with
        {
            Objects = wolfProfile.Objects.Select(change).ToArray(),
        };
        Is(HasCode(WithAnatomy("vlk_obecny", wolfProfile with
                { Objects = wolfProfile.Objects.Append(Obj("kridlo2", "pernate", 1, new[] { "pohyb" })).ToArray() }),
                "anatomy_object_group"),
            "validace odmítne neznámou skupinu objektu");
        Is(HasCode(WithAnatomy("vlk_obecny", WolfObjects(o => o.Group == "koncetina"
                ? o with { Variant = "kridlova" } : o)), "anatomy_object_variant"),
            "validace odmítne neznámou variantu objektu podle D4");
        Is(HasCode(WithAnatomy("vlk_obecny", WolfObjects(o => o.Group == "hlava"
                ? o with { Entities = o.Entities.Select(en => en.Type == "oci"
                    ? en with { Variant = "zadni" } : en).ToArray() } : o)), "anatomy_entity_variant"),
            "validace odmítne neznámou variantu entity podle D4");
        Is(HasCode(WithAnatomy("vlk_obecny", WolfObjects(o => o.Group == "hlava"
                ? o with { Entities = o.Entities.Append(Ent("prsty", 5, "uchop")).ToArray() } : o)),
                "anatomy_entity_not_allowed"),
            "validace odmítne entitu v nepovolené skupině");
        Is(HasCode(WithAnatomy("vlk_obecny", wolfProfile with
                { Objects = wolfProfile.Objects.Append(wolfProfile.Objects.First(o => o.Group == "ocas")).ToArray() }),
                "anatomy_object_duplicate"),
            "validace odmítne duplicitu skupiny a varianty objektu");
        Is(HasCode(WithAnatomy("vlk_obecny", WolfObjects(o => o.Group == "hlava"
                ? o with { Functions = new[] { "let" } } : o)), "anatomy_function"),
            "validace odmítne neznámou funkci objektu");
        Is(HasCode(WithAnatomy("vlk_obecny", wolfProfile with { GripType = "magicky" }),
                "anatomy_grip_type"),
            "validace odmítne neznámý typ úchopu");
        Is(HasCode(WithAnatomy("vlk_obecny", WolfObjects(o => o.Group == "hlava"
                ? o with { DefenseCode = "ocel" } : o)), "anatomy_defense_code"),
            "validace odmítne neznámý kód obrany");
        Is(HasCode(WithAnatomy("vlk_obecny", WolfObjects(o => o.Group == "hlava"
                ? o with { Count = 0 } : o)), "anatomy_object_count"),
            "validace odmítne nulový počet objektu, neaplikovatelný se vynechá");
        Is(HasCode(WithAnatomy("jelen_evropsky", ProfileOf("jelen_evropsky") with
                { GripCapablePartCount = 1 }), "anatomy_grip_none"),
            "typ úchopu zadny s nenulovým deklarovaným počtem je chyba");
        Is(EcssValidator.Validate(WithAnatomy("vlk_obecny",
                    wolfProfile with { GripCapablePartCount = 2 }), model)
                .Any(i => i.Code == "anatomy_grip_count_exceeds" && i.Severity == ValidationSeverity.Error),
            "deklarovaný počet větší než nositelé úchopu je chyba podle R2-27");
        Is(EcssValidator.Validate(WithAnatomy("clovek",
                    ProfileOf("clovek") with { GripCapablePartCount = 1 }), model)
                .Where(i => i.EntityId == "clovek" &&
                        (i.Code.StartsWith("anatomy", StringComparison.Ordinal) ||
                         i.Code.StartsWith("lapse_anatomy", StringComparison.Ordinal)))
                .ToArray().Length == 0,
            "deklarovaný počet menší než nositelé úchopu projde bez nálezu podle R2-27");
        Is(EcssValidator.Validate(WithAnatomy("vlk_obecny", wolfProfile with
                { Objects = wolfProfile.Objects.Where(o => o.Group != "trup").ToArray() }), model)
                .Any(i => i.Code == "anatomy_no_trunk" && i.Severity == ValidationSeverity.Error) &&
           !HasCode(WithAnatomy("vlk_obecny", wolfProfile with
                {
                    NoTrunk = true,
                    Objects = wolfProfile.Objects.Where(o => o.Group != "trup").ToArray(),
                }), "anatomy_no_trunk"),
            "profil bez trupu je chyba podle D7, označený organismus bez trupu projde");
        Is(EcssValidator.Validate(WithAnatomy("vlk_obecny",
                    WolfObjects(o => o with { IsVital = false })), model)
                .Any(i => i.Code == "anatomy_no_vital" && i.Severity == ValidationSeverity.Warning),
            "profil bez vitálního objektu je varování podle R2-16b");
        Is(EcssValidator.Validate(WithAnatomy("vlk_obecny", WolfObjects(o => o with
                {
                    Functions = o.Functions.Where(f => f != "pohyb").ToArray(),
                    Entities = o.Entities.Select(en => en with
                    {
                        Functions = en.Functions.Where(f => f != "pohyb").ToArray(),
                    }).ToArray(),
                })), model)
                .Any(i => i.Code == "anatomy_no_movement" && i.Severity == ValidationSeverity.Warning),
            "entita s rychlostí po zemi bez nositele pohybu je laps varování");
        Is(HasCode(WithAnatomy("vlk_obecny", null), "anatomy_missing"),
            "chybějící profil anatomie je chyba, když model slovník má");
        Is(HasCode(WithAnatomy("vlk_obecny", wolfProfile with { NoTrunk = true }),
                "anatomy_no_trunk_contradiction"),
            "označení bez trupu u profilu s trupem je rozpor a chyba podle D7");
        Is(HasCode(WithAnatomy("vlk_obecny",
                    WolfHeadEntities(en => en.Type == "oci" ? en with { CountPerObject = 0 } : en)),
                "anatomy_entity_count"),
            "validace odmítne nulový počet entity na objekt");
        Is(HasCode(WithAnatomy("vlk_obecny",
                    WolfHeadEntities(en => en.Type == "oci"
                        ? en with { Abilities = new[] { "Noční vidění" } } : en)),
                "anatomy_key") &&
           HasCode(WithAnatomy("vlk_obecny",
                    WolfHeadEntities(en => en.Type == "oci"
                        ? en with { Parameters = new Dictionary<string, double> { ["EyeRange"] = 10 } } : en)),
                "anatomy_key"),
            "schopnosti a parametry entity hlídá validace tvarem klíče podle R2-23");
        var brokenDictionary = model with
        {
            Anatomy = model.Anatomy! with
            {
                ObjectGroups = model.Anatomy.ObjectGroups.Select(g => g.Key == "hlava"
                    ? g with { AllowedEntities = g.AllowedEntities.Append("krk").ToArray() } : g).ToArray(),
            },
        };
        Is(EcssValidator.Validate(catalog, brokenDictionary)
                .Any(i => i.Code == "anatomy_allowed_entity" && i.Severity == ValidationSeverity.Error),
            "povolená entita mimo slovník entit je chyba slovníku anatomie");
        var duplicateVariant = model with
        {
            Anatomy = model.Anatomy! with
            {
                EntityTypes = model.Anatomy.EntityTypes.Select(e => e.Key == "oci"
                    ? e with { Variants = e.Variants.Append("predni").ToArray() } : e).ToArray(),
            },
        };
        Is(EcssValidator.Validate(catalog, duplicateVariant)
                .Any(i => i.Code == "anatomy_definition_duplicate" && i.Severity == ValidationSeverity.Error),
            "duplicitní varianta entity ve slovníku je chyba podle D4");

        // Lapsy anatomie přesunuté na entity a objekty, vše varování.
        bool HasLapse(EcssCatalog testCatalog, string code) =>
            EcssValidator.Validate(testCatalog, model)
                .Any(i => i.Code == code && i.Severity == ValidationSeverity.Warning);
        EcssCatalog WithRaw(string id, string metricId, double value) => catalog with
        {
            Entities = catalog.Entities.Select(e => e.Id == id
                ? e with { RawValues = e.RawValues!.Select(o => o.MetricId == metricId
                    ? o with { Value = value } : o).ToArray() }
                : e).ToArray(),
        };
        EcssCatalog WithObserved(string id, string metricId, double value) => catalog with
        {
            Entities = catalog.Entities.Select(e => e.Id == id
                ? e with { Observations = e.Observations.Select(o => o.MetricId == metricId
                    ? o with { Value = value } : o).ToArray() }
                : e).ToArray(),
        };
        AnatomyProfile WolfHeadEntities(Func<AnatomyEntity, AnatomyEntity> change) =>
            WolfObjects(o => o.Group == "hlava"
                ? o with { Entities = o.Entities.Select(change).ToArray() } : o);
        Is(!HasLapse(WithAnatomy("vlk_obecny", wolfProfile with { GripCapablePartCount = 0 }),
                "lapse_anatomy_grip_without_parts"),
            "deklarovaná nula při nositeli úchopu je menší případ podle R2-27 bez varování");
        Is(HasLapse(WithAnatomy("vlk_obecny", WolfObjects(o => o with
                {
                    Functions = o.Functions.Where(f => f != "uchop").ToArray(),
                    Entities = o.Entities.Select(en => en with
                    {
                        Functions = en.Functions.Where(f => f != "uchop").ToArray(),
                    }).ToArray(),
                }) with { GripCapablePartCount = 0 }),
                "lapse_anatomy_grip_without_parts"),
            "typ úchopu bez jediného nositele úchopu je laps varování");
        Is(HasLapse(WithAnatomy("vlk_obecny",
                    WolfHeadEntities(en => en.Type == "oci" ? en with { CountPerObject = 1 } : en)),
                "lapse_anatomy_paired_parts_odd") &&
           HasLapse(WithAnatomy("vlk_obecny",
                    WolfObjects(o => o.Group == "koncetina" ? o with { Count = 3 } : o)),
                "lapse_anatomy_paired_parts_odd"),
            "lichý počet párové entity oci i párového objektu koncetina je laps varování");
        Is(HasLapse(WithAnatomy("vlk_obecny",
                    WolfHeadEntities(en => en.Type == "usta" ? en with { CountPerObject = 2 } : en)),
                "lapse_anatomy_mouths_above_heads"),
            "více úst než hlav je laps varování");
        Is(HasLapse(WithAnatomy("vlk_obecny", WolfObjects(o => o.Group == "hlava"
                ? o with { Entities = o.Entities.Where(en => en.Type != "oci").ToArray() } : o)),
                "lapse_anatomy_sense_without_organ") &&
           HasLapse(WithAnatomy("vlk_obecny", WolfObjects(o => o.Group == "hlava"
                ? o with { Entities = o.Entities.Where(en => en.Type != "usi").ToArray() } : o)),
                "lapse_anatomy_sense_without_organ"),
            "dosah zraku bez očí a dosah sluchu bez uší jsou laps varování");
        Is(HasLapse(WithAnatomy("vlk_obecny",
                    WolfObjects(o => o.Group == "koncetina" ? o with { Count = 1 } : o)),
                "lapse_anatomy_single_movement_part"),
            "jediný nositel pohybu u entity s rychlostí po zemi je laps varování");
        Is(!HasLapse(WithObserved("vlk_obecny", "sprint_speed_ms", 33),
                "lapse_anatomy_sprint_vs_body") &&
           HasLapse(WithObserved("vlk_obecny", "sprint_speed_ms", 33.1),
                "lapse_anatomy_sprint_vs_body") &&
           !HasLapse(WithObserved("jelen_evropsky", "sprint_speed_ms", 42),
                "lapse_anatomy_sprint_vs_body"),
            "sprint na prahu 30 délek těla projde, nad prahem je laps varování");
        var wingedWolf = WithAnatomy("vlk_obecny", wolfProfile with
        {
            Objects = wolfProfile.Objects.Append(Obj("kridlo", "pernate", 2, new[] { "pohyb" })).ToArray(),
        });
        Is(!HasLapse(wingedWolf, "lapse_anatomy_wings_vs_mass"),
            "křídla při hmotnosti na prahu 30 kg projdou");
        var heavyWingedWolf = wingedWolf with
        {
            Entities = wingedWolf.Entities.Select(e => e.Id == "vlk_obecny"
                ? e with { RawValues = e.RawValues!.Select(o => o.MetricId == "mass_kg"
                    ? o with { Value = 30.1 } : o).ToArray() }
                : e).ToArray(),
        };
        Is(HasLapse(heavyWingedWolf, "lapse_anatomy_wings_vs_mass") &&
           !HasLapse(WithRaw("vlk_obecny", "mass_kg", 500), "lapse_anatomy_wings_vs_mass") &&
           !HasLapse(heavyWingedWolf with
           {
               Entities = heavyWingedWolf.Entities.Select(e => e.Id == "vlk_obecny"
                   ? e with { AllowAnomaly = true } : e).ToArray(),
           }, "lapse_anatomy_wings_vs_mass"),
            "křídla nad prahem hmotnosti jsou laps, bez křídel ani u anomálie se nehlásí");
        var noDimensions = catalog with
        {
            Entities = catalog.Entities.Select(e => e.Id == "vlk_obecny"
                ? e with
                {
                    Observations = e.Observations.Select(o => o.MetricId == "sprint_speed_ms"
                        ? o with { Value = 100 } : o).ToArray(),
                    RawValues = e.RawValues!.Where(o => o.MetricId is not ("height_m" or "length_m")).ToArray(),
                }
                : e).ToArray(),
        };
        Is(!HasLapse(noDimensions, "lapse_anatomy_sprint_vs_body"),
            "chybí-li oba rozměry, sprint laps anatomie nezakládá");
        Is(!HasLapse(WithAnatomy("vlk_obecny", wolfProfile with
                { Objects = wolfProfile.Objects.Append(Obj("kridlo2", "pernate", 1, new[] { "pohyb" })).ToArray() }),
                "lapse_anatomy_paired_parts_odd"),
            "neznámá skupina hlásí chybu a laps nad neplatným profilem se nehlásí podruhé");

        // Načítání: volné části v datech, starý plochý tvar podle D6
        // a staré verze podle D3 se odmítnou.
        string anatomyTemp = Path.Combine(Path.GetTempPath(), "ecss-anatomie-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(anatomyTemp);
            File.Copy(Path.Combine(root, "ecss", "katalog", "katalog.json"),
                Path.Combine(anatomyTemp, "katalog.json"));
            string wolfJson = File.ReadAllText(Path.Combine(root, "ecss", "katalog", "vlk_obecny.json"));
            bool RejectsCatalog(string json)
            {
                File.WriteAllText(Path.Combine(anatomyTemp, "vlk_obecny.json"), json);
                try { EcssJson.LoadCatalog(anatomyTemp); return false; }
                catch (InvalidDataException) { return true; }
            }
            Is(RejectsCatalog(wolfJson.Replace(
                    "\"grip_capable_part_count\": 1,",
                    "\"grip_capable_part_count\": 1, \"free_parts\": 1,", StringComparison.Ordinal)),
                "pole free_parts v datech načtení odmítne jako neznámou položku podle R2-17");
            Is(RejectsCatalog(wolfJson.Replace(
                    "\"objects\":", "\"parts\":", StringComparison.Ordinal)),
                "starý plochý tvar anatomie s polem parts načtení odmítne podle D6");
            string catalogJson = File.ReadAllText(Path.Combine(anatomyTemp, "katalog.json"));
            File.WriteAllText(Path.Combine(anatomyTemp, "katalog.json"),
                catalogJson.Replace("ecss-katalog-2b-1", "ecss-katalog-2a-2", StringComparison.Ordinal));
            Is(RejectsCatalog(wolfJson),
                "stará verze katalogu před migrací N1 se odmítne podle D3");
            File.WriteAllText(Path.Combine(anatomyTemp, "katalog.json"), catalogJson);
            string modelJson = File.ReadAllText(Path.Combine(root, "ecss", "model", "model.json"));
            string brokenModelPath = Path.Combine(anatomyTemp, "model.json");
            bool RejectsModel(string json)
            {
                File.WriteAllText(brokenModelPath, json);
                try { EcssJson.LoadModel(brokenModelPath); return false; }
                catch (InvalidDataException) { return true; }
            }
            Is(RejectsModel(modelJson.Replace(
                    "\"applies_to\": \"humanoid\"",
                    "\"applies_too\": \"humanoid\"", StringComparison.Ordinal)) &&
               RejectsModel(modelJson.Replace(
                    "ecss-model-2b-1", "ecss-model-2a-2", StringComparison.Ordinal)),
                "neznámá vnořená položka modelu i stará verze modelu se odmítnou");
            Is(RejectsCatalog(wolfJson.Replace(
                    "\"metric_id\": \"mass_kg\"",
                    "\"metric_id\": \"mass_kg\", \"hodnota_navic\": 1", StringComparison.Ordinal)) &&
               RejectsCatalog(wolfJson.Replace(
                    "\"evidence_status\": \"estimated\"",
                    "\"evidence_statusx\": \"estimated\"", StringComparison.Ordinal)) &&
               RejectsCatalog(wolfJson.Replace(
                    "\"is_humanoid\": false,", "", StringComparison.Ordinal)) &&
               RejectsCatalog(wolfJson.Replace(
                    "\"id\": \"vlk_obecny\"",
                    "\"id\": \"vlk_obecny\", \"id\": \"jiny\"", StringComparison.Ordinal)) &&
               RejectsCatalog(wolfJson.Replace(
                    "\"evidence_status\": \"estimated\"",
                    "\"evidence_status\": 99", StringComparison.Ordinal)),
                "neznámá položka hodnoty, chybějící povinná položka, duplicitní klíč ani číselný enum se tiše nedosadí");
            File.WriteAllText(Path.Combine(anatomyTemp, "odchylky.json"),
                "{\"version\": \"test\", \"deviations\": [{\"entity_id\": \"vlk_obecny\", " +
                "\"target\": \"SpeciesMovement.RunSpeedMS\", \"kind\": \"multiplier\", " +
                "\"value\": 1.1, \"reason\": \"test\", \"author\": \"test\", " +
                "\"date\": \"2026-12-15\", \"base_fingerprintx\": \"abc\"}]}");
            bool deviationRejected = false;
            try { DeviationJson.Load(Path.Combine(anatomyTemp, "odchylky.json")); }
            catch (InvalidDataException) { deviationRejected = true; }
            Is(deviationRejected,
                "překlep v base_fingerprint odchylky načtení odmítne, kontrola zastaralosti se tiše nevypne");
            string emptyCatalog = Path.Combine(anatomyTemp, "prazdny");
            Directory.CreateDirectory(emptyCatalog);
            bool emptyRejected = false;
            try { EcssJson.LoadCatalog(emptyCatalog); }
            catch (InvalidDataException) { emptyRejected = true; }
            File.WriteAllText(Path.Combine(emptyCatalog, "katalog.json"), "{\"version\": \"test\"}");
            bool noEntityRejected = false;
            try { EcssJson.LoadCatalog(emptyCatalog); }
            catch (InvalidDataException) { noEntityRejected = true; }
            Is(emptyRejected && noEntityRejected,
                "chybějící katalog.json i prázdný katalog načtení odmítne");
        }
        finally
        {
            if (Directory.Exists(anatomyTemp)) Directory.Delete(anatomyTemp, recursive: true);
        }

        // F1.A4: změna profilu změní otisk vstupů i základu.
        var anatomyChanged = WithAnatomy("vlk_obecny", wolfProfile with { GripCapablePartCount = 0 });
        Is(EcssFingerprint.Inputs(anatomyChanged, model, deviations) !=
               EcssFingerprint.Inputs(catalog, model, deviations) &&
           EcssFingerprint.Base(anatomyChanged, model) != EcssFingerprint.Base(catalog, model),
            "změna profilu anatomie změní otisk vstupů a zastará odchylky");
        Is(overview.Contains("## Anatomie", StringComparison.Ordinal) &&
           overview.Contains("vlk_obecny | castecny | 1 | 1 |", StringComparison.Ordinal) &&
           overview.Contains("trup/standardni x1", StringComparison.Ordinal) &&
           overview.Contains("parohy x2/objekt", StringComparison.Ordinal) &&
           overview.Contains("koncetina/ruka x2", StringComparison.Ordinal),
            "přehled škál ukazuje vnořený profil anatomie včetně trupu, parohů a variant a volné části vedle škál");

        // Audit N1.8: volitelná pole, která řádek herního exportu
        // zatím nenese, export hlasitě odmítne místo tichého zahození.
        bool ExportRejects(EcssCatalog testCatalog)
        {
            try
            {
                PresetGenerator.GeneratePresetsCode(
                    WillageAdapter.Adapt(testCatalog, model, deviations),
                    testCatalog, model, deviations);
                return false;
            }
            catch (InvalidOperationException) { return true; }
        }
        Is(ExportRejects(WithAnatomy("vlk_obecny", WolfObjects(o => o.Group == "hlava"
                ? o with { OrientationDeg = 15 } : o))) &&
           ExportRejects(WithAnatomy("vlk_obecny",
                WolfHeadEntities(en => en.Type == "oci"
                    ? en with { Abilities = new[] { "nocni_videni" } } : en))) &&
           ExportRejects(WithAnatomy("vlk_obecny",
                WolfHeadEntities(en => en.Type == "oci"
                    ? en with { Parameters = new Dictionary<string, double> { ["eye_range_m"] = 80 } } : en))),
            "herní export anatomie odmítne postavení, schopnosti i parametry, které řádek zatím nenese");

        Section("Konstanty a regenerace řezu 2A");
        // F1.1 podle R2-09: změna konstanty musí shodit test a připomenout
        // ruční zvýšení AdapterVersion, konstanty nejsou v otisku vstupů.
        const string constantsHint =
            "při záměrné změně konstanty ručně zvýšit AdapterVersion a upravit hlídanou hodnotu (R2-09)";
        Is(EcssRanges.HumanoidCeiling == 700 && EcssRanges.BiologicalCeiling == 800 &&
           EcssRanges.AnomalyCeiling == 1000,
            "stropy 700, 800 a 1000 drží, " + constantsHint);
        Is(IndividualGenerator.CommonFactorWeight == 0.6 &&
           IndividualGenerator.PartialDeviationWeight == 0.4,
            "faktory generování jedince 0,6 a 0,4 drží, " + constantsHint);
        Is(EcssValidator.WideSpreadPoints == 100,
            "práh příliš širokého rozsahu 100 drží, " + constantsHint);
        Is(EcssValidator.MaxSprintBodyLengthsPerSecond == 30 &&
           EcssValidator.WingedMassWarningKg == 30,
            "pracovní prahy lapsu anatomie 30 délek těla a 30 kg drží, " + constantsHint);
        Is(DegreePreview.FromScore(0) == 1 && DegreePreview.FromScore(400) == 11 &&
           DegreePreview.FromScore(700) == 20 && DegreePreview.FromScore(800) == 24 &&
           DegreePreview.FromScore(1000) == 32,
            "kotvy náhledu stupňů drží, " + constantsHint);

        // F1.2 podle R2-10: chyba validace nic nezapíše a dá nenulový kód,
        // pouhé varování regeneraci povolí s kódem 0.
        string tempRoot = Path.Combine(Path.GetTempPath(), "ecss-regeneruj-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(Path.Combine(tempRoot, "ecss", "odchylky"));
            Directory.CreateDirectory(Path.Combine(tempRoot, "ecss", "generovano"));
            Directory.CreateDirectory(Path.GetDirectoryName(PresetsPath(tempRoot))!);
            File.Copy(Path.Combine(root, "ecss", "odchylky", "willage.json"),
                Path.Combine(tempRoot, "ecss", "odchylky", "willage.json"));
            File.WriteAllText(PresetsPath(tempRoot), "puvodni presety");
            File.WriteAllText(OverviewPath(tempRoot), "puvodni prehled");

            var brokenCatalog = catalog with
            {
                Entities = catalog.Entities.Select(e => e.Id == "vlk_obecny"
                    ? e with
                    {
                        Observations = e.Observations
                            .Append(new RawObservation("neznama_metrika", 1, "m",
                                EvidenceStatus.Estimated, "testovaci odhad"))
                            .ToArray(),
                    }
                    : e).ToArray(),
            };
            int brokenCode = Regenerate(tempRoot, brokenCatalog, model);
            Is(brokenCode != 0 &&
               File.ReadAllText(PresetsPath(tempRoot)) == "puvodni presety" &&
               File.ReadAllText(OverviewPath(tempRoot)) == "puvodni prehled",
                "--regeneruj při chybě validace nic nezapíše a skončí nenulovým kódem (R2-10)");
            var duplicateCatalog = catalog with
            {
                Entities = catalog.Entities.Append(catalog.Entities[0]).ToArray(),
            };
            int duplicateCode = Regenerate(tempRoot, duplicateCatalog, model);
            Is(duplicateCode != 0 &&
               File.ReadAllText(PresetsPath(tempRoot)) == "puvodni presety",
                "--regeneruj s duplicitní entitou skončí chybou validace, ne výjimkou (R2-10)");
            var zeroLowerCatalog = catalog with
            {
                Entities = catalog.Entities.Select(e => e.Id == "vlk_obecny"
                    ? e with
                    {
                        Observations = e.Observations.Select(o =>
                            o.MetricId == "direction_change_s" ? o with { Value = 0 } : o).ToArray(),
                    }
                    : e).ToArray(),
            };
            Is(EcssValidator.Validate(zeroLowerCatalog, model)
                   .Any(i => i.Code == "value_positive" && i.Severity == ValidationSeverity.Error),
                "nula u metriky nižší-je-lepší je chyba, neznámá se nezapisuje jako nula");
            var noAnatomyCatalog = catalog with
            {
                Entities = catalog.Entities.Select(e => e.Id == "vlk_obecny"
                    ? e with { Anatomy = null } : e).ToArray(),
            };
            Is(EcssValidator.Validate(noAnatomyCatalog, model)
                   .Any(i => i.Code == "anatomy_missing" && i.Severity == ValidationSeverity.Error),
                "entita bez profilu anatomie při slovníku v modelu je chyba podle F1.A3");

            var warningCatalog = catalog with
            {
                Entities = catalog.Entities.Select(e => e.Id == "vlk_obecny"
                    ? e with
                    {
                        Observations = e.Observations.Select((o, i) => i == 0
                            ? o with { ModelVersion = "jina-verze-modelu" }
                            : o).ToArray(),
                    }
                    : e).ToArray(),
            };
            int warningCode = Regenerate(tempRoot, warningCatalog, model);
            Is(warningCode == 0 &&
               File.ReadAllText(PresetsPath(tempRoot)) != "puvodni presety" &&
               File.ReadAllText(OverviewPath(tempRoot)) != "puvodni prehled",
                "--regeneruj s pouhým varováním zapíše výstupy a skončí kódem 0 (R2-10)");
        }
        finally
        {
            if (Directory.Exists(tempRoot)) Directory.Delete(tempRoot, recursive: true);
        }

        Section("Determinismus");
        string first = EcssJson.SerializeEvaluations(EcssEvaluator.Evaluate(catalog, model));
        string second = EcssJson.SerializeEvaluations(EcssEvaluator.Evaluate(catalog, model));
        Is(first == second, "opakované vyhodnocení je bajtově stejné");
        var previousCulture = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            System.Globalization.CultureInfo.CurrentCulture =
                System.Globalization.CultureInfo.GetCultureInfo("cs-CZ");
            Is(PresetGenerator.GenerateOverview(adapted, catalog, model, deviations) == overview &&
               PresetGenerator.GeneratePresetsCode(adapted, catalog, model, deviations) == generatedCode &&
               !overview.Contains("\r", StringComparison.Ordinal),
                "generované výstupy jsou bajtově stejné i pod kulturou cs-CZ a mají konce řádků LF");
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentCulture = previousCulture;
        }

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
    // takže druhý běh nesáhne na žádný soubor. Při chybě validace podle
    // R2-10 nic nezapíše a skončí nenulovým kódem, varování kód nemění.
    static int Regenerate(string root, EcssCatalog catalog, EcssModel model)
    {
        var deviations = DeviationJson.Load(Path.Combine(root, "ecss", "odchylky", "willage.json"));
        var adapted = WillageAdapter.Adapt(catalog, model, deviations);
        foreach (var issue in adapted.Issues.Where(i => i.Severity == ValidationSeverity.Error))
            Console.WriteLine($"  {issue.Severity} {issue.Code}: {issue.Message}");
        if (adapted.Issues.Any(i => i.Severity == ValidationSeverity.Error))
        {
            Console.WriteLine("Regenerace zastavena chybou validace, žádný výstup se nezapsal (R2-10).");
            return 1;
        }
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
            RawValues = e.RawValues?.Reverse().ToArray(),
        }).ToArray() };
        var shuffledModel = model with
        {
            Metrics = model.Metrics.Reverse().ToArray(),
            Properties = model.Properties.Reverse().ToArray(),
            Categories = model.Categories.Reverse().ToArray(),
            RawMetrics = model.RawMetrics?.Reverse().ToArray(),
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
            ("aplikovatelnost vlastnosti", catalog, model with
            {
                Properties = model.Properties.Select(p => p.Id == "charisma" ? p with { AppliesTo = null } : p).ToArray(),
            }, deviations),
            ("definice neskorované metriky", catalog, model with
            {
                RawMetrics = model.RawMetrics!.Select(m => m.Id == "mass_kg" ? m with { MaxRawValue = m.MaxRawValue + 1 } : m).ToArray(),
            }, deviations),
            ("neskorovaná hodnota", WithEntity(e => e with
            {
                RawValues = new[] { Obs("mass_kg", 120, "kg") },
            }), model, deviations),
            ("rozptyl entity", WithEntity(e => e with { PropertySpreads = new[] { new PropertySpreadOverride("smell", spread) } }), model, deviations),
            ("slovník anatomie", catalog, model with
            {
                Anatomy = model.Anatomy! with { Functions = model.Anatomy.Functions.Append("let").ToArray() },
            }, deviations),
            ("počet objektu anatomie", WithEntity(e => e with
            {
                Anatomy = e.Anatomy! with
                {
                    Objects = e.Anatomy.Objects.Select((obj, i) => i == 1
                        ? obj with { Count = obj.Count + 1 } : obj).ToArray(),
                },
            }), model, deviations),
            ("funkce objektu anatomie", WithEntity(e => e with
            {
                Anatomy = e.Anatomy! with
                {
                    Objects = e.Anatomy.Objects.Select((obj, i) => i == 1
                        ? obj with { Functions = obj.Functions.Append("obrana").ToArray() } : obj).ToArray(),
                },
            }), model, deviations),
            ("vitalita objektu anatomie", WithEntity(e => e with
            {
                Anatomy = e.Anatomy! with
                {
                    Objects = e.Anatomy.Objects.Select((obj, i) => i == 1
                        ? obj with { IsVital = !obj.IsVital } : obj).ToArray(),
                },
            }), model, deviations),
            ("obrana objektu anatomie", WithEntity(e => e with
            {
                Anatomy = e.Anatomy! with
                {
                    Objects = e.Anatomy.Objects.Select((obj, i) => i == 1
                        ? obj with { DefenseCode = "krunyr" } : obj).ToArray(),
                },
            }), model, deviations),
            ("varianta objektu anatomie", WithEntity(e => e with
            {
                Anatomy = e.Anatomy! with
                {
                    Objects = e.Anatomy.Objects.Select(obj => obj.Group == "ocas"
                        ? obj with { Variant = "kratky" } : obj).ToArray(),
                },
            }), model, deviations),
            ("obrana trupu anatomie", WithEntity(e => e with
            {
                Anatomy = e.Anatomy! with
                {
                    Objects = e.Anatomy.Objects.Select(obj => obj.Group == "trup"
                        ? obj with { DefenseCode = "krunyr" } : obj).ToArray(),
                },
            }), model, deviations),
            ("počet entity anatomie na objekt", WithEntity(e => e with
            {
                Anatomy = e.Anatomy! with
                {
                    Objects = e.Anatomy.Objects.Select(obj => obj.Group == "hlava"
                        ? obj with { Entities = obj.Entities.Select(en => en.Type == "parohy"
                            ? en with { CountPerObject = 3 } : en).ToArray() } : obj).ToArray(),
                },
            }), model, deviations),
            ("varianta entity anatomie", WithEntity(e => e with
            {
                Anatomy = e.Anatomy! with
                {
                    Objects = e.Anatomy.Objects.Select(obj => obj.Group == "hlava"
                        ? obj with { Entities = obj.Entities.Select(en => en.Type == "oci"
                            ? en with { Variant = "bocni" } : en).ToArray() } : obj).ToArray(),
                },
            }), model, deviations),
            ("slovník variant anatomie", catalog, model with
            {
                Anatomy = model.Anatomy! with
                {
                    ObjectGroups = model.Anatomy.ObjectGroups.Select(g => g.Key == "ocas"
                        ? g with { Variants = g.Variants.Append("stredni").ToArray() } : g).ToArray(),
                },
            }, deviations),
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
