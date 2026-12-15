using System.Globalization;
using System.Text;

namespace Willage.Ecss.Willage;

/// <summary>Zpráva o generování presetů a přehledu škál.</summary>
public sealed record GenerationReport(
    string Fingerprint,
    int PresetCount,
    IReadOnlyList<ValidationIssue> Issues);

/// <summary>
/// Deterministický generátor presetů do testovacího projektu Organismu
/// a přehledu škál. Stejný vstup dá bajtově stejný výstup, žádný čas
/// generování ve výstupu není. Generovaný soubor se needituje ručně,
/// kontrola regenerace rozdíl odhalí. Kalibrace vstupů je pracovní,
/// generátor ji nevydává za doladěnou.
/// </summary>
public static class PresetGenerator
{
    /// <summary>
    /// Otisk vstupů generování pro hlavičku výstupů, viz
    /// <see cref="EcssFingerprint.Inputs"/>.
    /// </summary>
    public static string Fingerprint(EcssCatalog catalog, EcssModel model, DeviationSet deviations) =>
        EcssFingerprint.Inputs(catalog, model, deviations);

    /// <summary>Vygeneruje kód presetů pro testovací projekt Organismu (P3).</summary>
    public static string GeneratePresetsCode(
        AdapterResult result, EcssCatalog catalog, EcssModel model, DeviationSet deviations)
    {
        string fingerprint = Fingerprint(catalog, model, deviations);
        var builder = new StringBuilder();
        builder.AppendLine("// Generováno z ECSS, needitovat ručně. Ruční přepis odhalí kontrola regenerace.");
        builder.AppendLine($"// Model {model.Version}, katalog {catalog.Version}, odchylky {deviations.Version}, adaptér {AdapterVersion.Current}.");
        builder.AppendLine($"// Otisk vstupů {fingerprint}.");
        builder.AppendLine("// Hodnoty jsou pracovní odhady kalibrace, stupně jen nezávazný náhled pro porovnání s pravidly.");
        builder.AppendLine("namespace Willage.Organism.Tests.Presets.Generated;");
        builder.AppendLine();
        builder.AppendLine("/// <summary>Generované výchozí hodnoty ECSS pro testy Organismu, bez změny veřejného povrchu.</summary>");
        builder.AppendLine("internal static class EcssGeneratedPresets");
        builder.AppendLine("{");
        builder.AppendLine("    /// <summary>Jeden generovaný preset druhu. Číselná pole jsou cíle adaptéru F2.1, chybějící hodnota je null.</summary>");
        builder.AppendLine("    internal sealed record Preset(");
        builder.AppendLine("        string SpeciesId, string Name, bool IsHumanoid, string[] Tags,");
        var presetTargets = AdapterTargets.All
            .Where(t => t.Kind != AdapterTargetKind.Future).ToArray();
        // Názvy polí presetu jsou názvy polí Species*, kolize nebo
        // neplatný identifikátor by vyrobily nepřeložitelný kód.
        var fieldNames = presetTargets.Select(t => FieldName(t.Key)).ToArray();
        if (fieldNames.Distinct(StringComparer.Ordinal).Count() != fieldNames.Length ||
            fieldNames.Any(name => name.Length == 0 || !char.IsLetter(name[0]) ||
                name.Any(c => !char.IsLetterOrDigit(c))))
            throw new InvalidOperationException(
                "Registr cílů adaptéru má kolizi nebo neplatný název pole generovaného presetu.");
        foreach (var target in presetTargets)
            builder.AppendLine($"        double? {FieldName(target.Key)},");
        builder.AppendLine("        int? StrengthPreview, int? EndurancePreview, int? IntelligencePreview, int? BaseMobilityPreview,");
        builder.AppendLine("        double? StrengthRangeMin, double? StrengthRangeMax,");
        builder.AppendLine("        double? EnduranceRangeMin, double? EnduranceRangeMax,");
        builder.AppendLine("        double? IntelligenceRangeMin, double? IntelligenceRangeMax,");
        builder.AppendLine("        double? GroundMovementRangeMin, double? GroundMovementRangeMax,");
        builder.AppendLine("        string? GripType, int? GripCapablePartCount,");
        builder.AppendLine("        AnatomyPart[] AnatomyParts);");
        builder.AppendLine();
        builder.AppendLine("    /// <summary>Jedna část těla strukturálního profilu presetu (F2.6), provenience zůstává v katalogu ECSS.</summary>");
        builder.AppendLine("    internal sealed record AnatomyPart(");
        builder.AppendLine("        string Type, int Count, string[] Functions, bool IsVital, string DefenseCode);");
        builder.AppendLine();
        builder.AppendLine("    /// <summary>Všechny generované presety v pořadí podle id.</summary>");
        builder.AppendLine("    internal static readonly Preset[] All =");
        builder.AppendLine("    {");
        foreach (var preset in result.Presets.OrderBy(p => p.EntityId, StringComparer.Ordinal))
        {
            builder.Append("        new(")
                .Append(Quote(preset.EntityId)).Append(", ")
                .Append(Quote(preset.Name)).Append(", ")
                .Append(preset.IsHumanoid ? "true" : "false").Append(", ")
                .Append("new string[] { " + string.Join(", ", preset.Tags.Select(Quote)) + " }, ");
            foreach (var target in presetTargets)
                builder.Append(Num(Value(preset, target.Key))).Append(", ");
            builder.Append(Int(Preview(preset, "strength"))).Append(", ")
                .Append(Int(Preview(preset, "endurance"))).Append(", ")
                .Append(Int(Preview(preset, "intelligence"))).Append(", ")
                .Append(Int(Preview(preset, "base_mobility"))).Append(", ")
                .Append(Num(RangeMin(preset, "strength"))).Append(", ")
                .Append(Num(RangeMax(preset, "strength"))).Append(", ")
                .Append(Num(RangeMin(preset, "endurance"))).Append(", ")
                .Append(Num(RangeMax(preset, "endurance"))).Append(", ")
                .Append(Num(RangeMin(preset, "intelligence"))).Append(", ")
                .Append(Num(RangeMax(preset, "intelligence"))).Append(", ")
                .Append(Num(RangeMin(preset, "ground_movement"))).Append(", ")
                .Append(Num(RangeMax(preset, "ground_movement"))).Append(", ")
                .Append(preset.Anatomy is null ? "null" : Quote(preset.Anatomy.GripType)).Append(", ")
                .Append(preset.Anatomy is null ? "null" : preset.Anatomy.GripCapablePartCount.ToString(CultureInfo.InvariantCulture)).Append(", ")
                .Append(AnatomyPartsCode(preset))
                .AppendLine("),");
        }
        builder.AppendLine("    };");
        builder.AppendLine("}");
        return NormalizeNewlines(builder.ToString());
    }

    /// <summary>Vygeneruje přehled škál v Markdownu.</summary>
    public static string GenerateOverview(
        AdapterResult result, EcssCatalog catalog, EcssModel model, DeviationSet deviations)
    {
        string fingerprint = Fingerprint(catalog, model, deviations);
        var builder = new StringBuilder();
        builder.AppendLine("# ECSS přehled škál");
        builder.AppendLine();
        builder.AppendLine("Generováno z ECSS, needitovat ručně. Hodnoty a kotvy jsou pracovní");
        builder.AppendLine("odhady kalibrace, ne doladěná kalibrace. Stupně jsou jen nezávazný");
        builder.AppendLine("náhled pro porovnání s pravidly Dračího doupě.");
        builder.AppendLine();
        builder.AppendLine($"Model {model.Version}, katalog {catalog.Version}, odchylky {deviations.Version}, adaptér {AdapterVersion.Current}.");
        builder.AppendLine($"Otisk vstupů {fingerprint}.");
        builder.AppendLine();

        var propertyIds = model.Properties.Select(p => p.Id).OrderBy(x => x, StringComparer.Ordinal).ToArray();
        builder.Append("| Entita |");
        foreach (var propertyId in propertyIds) builder.Append($" {propertyId} skóre / kategorie / pořadí / pokrytí |");
        builder.AppendLine(" náhled stupňů |");
        builder.Append("| --- |");
        foreach (var _ in propertyIds) builder.Append(" --- |");
        builder.AppendLine(" --- |");
        foreach (var preset in result.Presets.OrderBy(p => p.EntityId, StringComparer.Ordinal))
        {
            builder.Append($"| {preset.EntityId} |");
            foreach (var propertyId in propertyIds)
            {
                var score = preset.PropertyScores.GetValueOrDefault(propertyId);
                var range = preset.PropertyRanges.GetValueOrDefault(propertyId);
                builder.Append(score.HasValue
                    ? $" {Fmt(score.Value, "0.#")}" + (range is null ? "" : $" ({Fmt(range.MinScore, "0.#")}-{Fmt(range.MaxScore, "0.#")})") +
                      $" / {preset.PropertyCategories.GetValueOrDefault(propertyId)} / {preset.PropertyRanks.GetValueOrDefault(propertyId)} / {Fmt(preset.PropertyCoverage.GetValueOrDefault(propertyId), "0.00")} |"
                    : " bez skóre |");
            }
            builder.AppendLine(" " + string.Join(", ", preset.PreviewDegrees
                .OrderBy(kv => kv.Key, StringComparer.Ordinal)
                .Select(kv => $"{kv.Key} {kv.Value}")) + $" ({DegreePreview.Label}) |");
        }
        builder.AppendLine();
        builder.AppendLine("## Anatomie");
        builder.AppendLine();
        builder.AppendLine("Profil částí těla jako pracovní odhad podle R2-18. Volné části");
        builder.AppendLine("se odvozují v jádru ECSS podle R2-17 a R2-27, v datech nejsou.");
        builder.AppendLine();
        builder.AppendLine("| Entita | Úchop | Částí schopných úchopu | Volné části | Části těla |");
        builder.AppendLine("| --- | --- | --- | --- | --- |");
        foreach (var entity in catalog.Entities.OrderBy(e => e.Id, StringComparer.Ordinal))
        {
            if (entity.Anatomy is not { } profile)
            {
                builder.AppendLine($"| {entity.Id} | bez profilu | | | |");
                continue;
            }
            string parts = string.Join(", ", profile.Parts.OrderBy(part => part.Type, StringComparer.Ordinal).ThenBy(part => part.Count).Select(part =>
                $"{part.Type} x{part.Count}" +
                (part.Functions.Count == 0 ? "" : $" ({string.Join("+", part.Functions)})") +
                (part.IsVital ? " vitální" : "") +
                $" obrana {part.DefenseCode}"));
            builder.AppendLine(
                $"| {entity.Id} | {profile.GripType} | {profile.GripCapablePartCount} | " +
                $"{EcssAnatomy.FreePartCount(profile)} | {parts} |");
        }
        builder.AppendLine();
        builder.AppendLine("## Neskorované surové hodnoty");
        builder.AppendLine();
        builder.AppendLine("Tělo, výživa a další fyzikální hodnoty bez univerzálního skóre schopnosti.");
        builder.AppendLine();
        var rawMetricIds = (model.RawMetrics ?? Array.Empty<RawMetricDefinition>())
            .Select(m => m.Id).OrderBy(x => x, StringComparer.Ordinal).ToArray();
        builder.Append("| Entita |");
        foreach (var metricId in rawMetricIds) builder.Append(metricId == "flee_safe_distance_m" ? $" {metricId} (průchozí hodnota M06, adaptér negeneruje) |" : $" {metricId} |");
        builder.AppendLine();
        builder.Append("| --- |");
        foreach (var _ in rawMetricIds) builder.Append(" --- |");
        builder.AppendLine();
        foreach (var entity in catalog.Entities.OrderBy(e => e.Id, StringComparer.Ordinal))
        {
            var values = (entity.RawValues ?? Array.Empty<RawObservation>())
                .GroupBy(o => o.MetricId, StringComparer.Ordinal)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
            builder.Append($"| {entity.Id} |");
            foreach (var metricId in rawMetricIds)
                builder.Append(values.TryGetValue(metricId, out var value)
                    ? $" {value.Value.ToString("R", CultureInfo.InvariantCulture)} {value.Unit} |"
                    : " |");
            builder.AppendLine();
        }
        builder.AppendLine();
        builder.AppendLine("## Varování a chyby");
        builder.AppendLine();
        var issues = result.Issues.Where(i => i.Severity != ValidationSeverity.Info).ToArray();
        if (issues.Length == 0) builder.AppendLine("Žádné.");
        foreach (var issue in issues)
            builder.AppendLine($"- {SeverityLabel(issue.Severity)} {issue.Code}: {issue.Message}");
        builder.AppendLine();
        builder.AppendLine("## Odchylky");
        builder.AppendLine();
        var applied = result.Presets.SelectMany(p => p.AppliedDeviations).ToArray();
        if (applied.Length == 0) builder.AppendLine("Žádné uplatněné odchylky.");
        foreach (var deviation in applied)
            builder.AppendLine($"- {deviation.EntityId} {deviation.Target} {deviation.Kind} {Num(deviation.Value)} {deviation.CategoricalValue}: {deviation.Reason} ({deviation.Author}, {deviation.Date}, {deviation.Review})");
        return NormalizeNewlines(builder.ToString());
    }

    /// <summary>
    /// Debug výpis provenience (F2.5, R2-08): verze, otisk vstupů
    /// a konfigurace modulů presetu vedle sebe. Formát logu a záznam
    /// scénáře Organismu se nemění, výpis je jen pro ladění.
    /// </summary>
    public static string GenerateDebugReport(
        AdapterResult result, EcssCatalog catalog, EcssModel model, DeviationSet deviations)
    {
        var builder = new StringBuilder();
        builder.AppendLine("ECSS debug výpis provenience");
        builder.AppendLine($"model {model.Version}");
        builder.AppendLine($"katalog {catalog.Version}");
        builder.AppendLine($"odchylky {deviations.Version}");
        builder.AppendLine($"adaptér {AdapterVersion.Current}");
        builder.AppendLine($"otisk vstupů {Fingerprint(catalog, model, deviations)}");
        builder.AppendLine($"otisk základu {EcssFingerprint.Base(catalog, model)}");
        foreach (var preset in result.Presets.OrderBy(p => p.EntityId, StringComparer.Ordinal))
        {
            builder.AppendLine();
            builder.AppendLine($"entita {preset.EntityId} {OneLine(preset.Name)}");
            foreach (var group in AdapterTargets.All
                         .GroupBy(t => t.Key[..t.Key.IndexOf('.')], StringComparer.Ordinal)
                         .OrderBy(g => g.Key, StringComparer.Ordinal))
            {
                builder.AppendLine($"modul {group.Key}");
                foreach (var target in group.OrderBy(t => t.Key, StringComparer.Ordinal))
                {
                    string kind = target.Kind switch
                    {
                        AdapterTargetKind.Future => " (budoucí)",
                        AdapterTargetKind.Intermediate => " (mezivýsledek)",
                        _ => "",
                    };
                    builder.AppendLine(
                        $"  {target.Key}{kind} = {Num(Value(preset, target.Key))}");
                }
            }
            foreach (var deviation in preset.AppliedDeviations)
                builder.AppendLine(
                    $"  odchylka {deviation.Target} {deviation.Kind} {Num(deviation.Value)} " +
                    $"{OneLine(deviation.CategoricalValue)}: {OneLine(deviation.Reason)} " +
                    $"({OneLine(deviation.Author)}, {OneLine(deviation.Date)}, {OneLine(deviation.Review)})");
        }
        var issues = result.Issues.Where(i => i.Severity != ValidationSeverity.Info).ToArray();
        builder.AppendLine();
        builder.AppendLine($"nálezy {issues.Length}");
        foreach (var issue in issues)
            builder.AppendLine($"- {SeverityLabel(issue.Severity)} {issue.Code}: {issue.Message}");
        return NormalizeNewlines(builder.ToString());
    }

    /// <summary>Shrnutí generování pro report a testy.</summary>
    public static GenerationReport Report(
        AdapterResult result, EcssCatalog catalog, EcssModel model, DeviationSet deviations) =>
        new(Fingerprint(catalog, model, deviations), result.Presets.Count, result.Issues);

    static string AnatomyPartsCode(WillagePreset preset)
    {
        if (preset.Anatomy is null) return "Array.Empty<AnatomyPart>()";
        var parts = preset.Anatomy.Parts
            .OrderBy(part => part.Type, StringComparer.Ordinal)
            .ThenBy(part => part.Count)
            .ThenBy(part => string.Join(",", part.Functions.OrderBy(f => f, StringComparer.Ordinal)), StringComparer.Ordinal)
            .ThenBy(part => part.IsVital)
            .ThenBy(part => part.DefenseCode, StringComparer.Ordinal)
            .Select(part =>
                $"new AnatomyPart({Quote(part.Type)}, {part.Count}, " +
                $"new string[] {{ {string.Join(", ", part.Functions.OrderBy(f => f, StringComparer.Ordinal).Select(Quote))} }}, " +
                $"{(part.IsVital ? "true" : "false")}, {Quote(part.DefenseCode)})");
        return "new AnatomyPart[] { " + string.Join(", ", parts) + " }";
    }

    static string OneLine(string? text) => (text ?? "")
        .Replace("\r", " ", StringComparison.Ordinal)
        .Replace("\n", " ", StringComparison.Ordinal);

    static string FieldName(string key) => key[(key.IndexOf('.') + 1)..];

    static double? Value(WillagePreset preset, string target) =>
        preset.EffectiveValues.TryGetValue(target, out var value) ? value : null;

    static double? RangeMin(WillagePreset preset, string propertyId) =>
        preset.PropertyRanges.TryGetValue(propertyId, out var range) ? range?.MinScore : null;

    static double? RangeMax(WillagePreset preset, string propertyId) =>
        preset.PropertyRanges.TryGetValue(propertyId, out var range) ? range?.MaxScore : null;

    static int? Preview(WillagePreset preset, string key) =>
        preset.PreviewDegrees.TryGetValue(key, out var value) ? value : null;

    // Výstup je bajtově stejný bez ohledu na kulturu a OS: čísla se
    // formátují invariantně a konce řádků jsou pevně LF.
    static string NormalizeNewlines(string text) =>
        text.Replace("\r\n", "\n", StringComparison.Ordinal);

    static string Fmt(double value, string format) =>
        value.ToString(format, CultureInfo.InvariantCulture);

    static string SeverityLabel(ValidationSeverity severity) => severity switch
    {
        ValidationSeverity.Error => "Chyba",
        ValidationSeverity.Warning => "Varování",
        _ => "Informace",
    };

    // Zaokrouhlení na 4 desetinná místa odstraní šum plovoucí čárky
    // deterministicky, například 1,6999999999999997 na 1,7.
    static string Num(double? value) => value.HasValue
        ? Math.Round(value.Value, 4, MidpointRounding.AwayFromZero).ToString("R", CultureInfo.InvariantCulture)
        : "null";

    static string Int(int? value) => value?.ToString(CultureInfo.InvariantCulture) ?? "null";

    static string Quote(string value) =>
        "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"")
            .Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t") + "\"";
}
