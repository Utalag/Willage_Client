using System.Globalization;
using System.Security.Cryptography;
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
    /// <summary>Otisk vstupů generování pro hlavičku a zastaralé odchylky.</summary>
    public static string Fingerprint(EcssCatalog catalog, EcssModel model, DeviationSet deviations)
    {
        var builder = new StringBuilder();
        builder.Append(model.Version).Append('|').Append(catalog.Version).Append('|')
            .Append(deviations.Version).Append('|').Append(AdapterVersion.Current).Append('\n');
        foreach (var property in model.Properties.OrderBy(p => p.Id, StringComparer.Ordinal))
            builder.Append("property|").Append(property.Id).Append('|')
                .Append(property.Spread?.Points.ToString("R", CultureInfo.InvariantCulture)).Append('\n');
        foreach (var metric in model.Metrics.OrderBy(m => m.Id, StringComparer.Ordinal))
            if (metric.Spread is not null)
                builder.Append("metric|").Append(metric.Id).Append('|')
                    .Append(metric.Spread.Points.ToString("R", CultureInfo.InvariantCulture)).Append('\n');
        foreach (var entity in catalog.Entities.OrderBy(e => e.Id, StringComparer.Ordinal))
        {
            builder.Append(entity.Id);
            foreach (var spreadOverride in (entity.PropertySpreads ?? Array.Empty<PropertySpreadOverride>())
                         .OrderBy(o => o.PropertyId, StringComparer.Ordinal))
                builder.Append('|').Append(spreadOverride.PropertyId).Append('~')
                    .Append(spreadOverride.Spread.Points.ToString("R", CultureInfo.InvariantCulture));
            foreach (var observation in entity.Observations.OrderBy(o => o.MetricId, StringComparer.Ordinal))
                builder.Append('|').Append(observation.MetricId).Append('=')
                    .Append(observation.Value.ToString("R", CultureInfo.InvariantCulture));
            builder.Append('\n');
        }
        foreach (var deviation in deviations.Deviations
                     .OrderBy(d => d.EntityId, StringComparer.Ordinal)
                     .ThenBy(d => d.Target, StringComparer.Ordinal))
        {
            builder.Append(deviation.EntityId).Append('|').Append(deviation.Target).Append('|')
                .Append(deviation.Kind).Append('|')
                .Append(deviation.Value?.ToString("R", CultureInfo.InvariantCulture))
                .Append('|').Append(deviation.CategoricalValue).Append('\n');
        }
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(builder.ToString())))
            .ToLowerInvariant();
    }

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
        builder.AppendLine("    /// <summary>Jeden generovaný preset druhu.</summary>");
        builder.AppendLine("    internal sealed record Preset(");
        builder.AppendLine("        string SpeciesId, string Name, bool IsHumanoid,");
        builder.AppendLine("        double? WalkSpeedMS, double? TrotSpeedMS, double? RunSpeedMS, double? SprintSpeedMS,");
        builder.AppendLine("        double? TrotSpeedMult, double? SprintSpeedMult, double? SmellInputRadiusM,");
        builder.AppendLine("        int? StrengthPreview, int? EndurancePreview, int? IntelligencePreview, int? BaseMobilityPreview,");
        builder.AppendLine("        double? StrengthRangeMin, double? StrengthRangeMax,");
        builder.AppendLine("        double? EnduranceRangeMin, double? EnduranceRangeMax,");
        builder.AppendLine("        double? IntelligenceRangeMin, double? IntelligenceRangeMax,");
        builder.AppendLine("        double? GroundMovementRangeMin, double? GroundMovementRangeMax);");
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
                .Append(Num(Value(preset, "SpeciesMovement.WalkSpeedMS"))).Append(", ")
                .Append(Num(Value(preset, "SpeciesMovement.TrotSpeedMS"))).Append(", ")
                .Append(Num(Value(preset, "SpeciesMovement.RunSpeedMS"))).Append(", ")
                .Append(Num(Value(preset, "SpeciesMovement.SprintSpeedMS"))).Append(", ")
                .Append(Num(Value(preset, "SpeciesMovement.TrotSpeedMult"))).Append(", ")
                .Append(Num(Value(preset, "SpeciesMovement.SprintSpeedMult"))).Append(", ")
                .Append(Num(Value(preset, "SpeciesPerception.SmellInputRadiusM"))).Append(", ")
                .Append(Int(Preview(preset, "strength"))).Append(", ")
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
                .Append(Num(RangeMax(preset, "ground_movement")))
                .AppendLine("),");
        }
        builder.AppendLine("    };");
        builder.AppendLine("}");
        return builder.ToString();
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
                    ? $" {score.Value:0.#}" + (range is null ? "" : $" ({range.MinScore:0.#}-{range.MaxScore:0.#})") +
                      $" / {preset.PropertyCategories.GetValueOrDefault(propertyId)} / {preset.PropertyRanks.GetValueOrDefault(propertyId)} / {preset.PropertyCoverage.GetValueOrDefault(propertyId):0.00} |"
                    : " bez skóre |");
            }
            builder.AppendLine(" " + string.Join(", ", preset.PreviewDegrees
                .OrderBy(kv => kv.Key, StringComparer.Ordinal)
                .Select(kv => $"{kv.Key} {kv.Value}")) + $" ({DegreePreview.Label}) |");
        }
        builder.AppendLine();
        builder.AppendLine("## Varování a chyby");
        builder.AppendLine();
        var issues = result.Issues.Where(i => i.Severity != ValidationSeverity.Info).ToArray();
        if (issues.Length == 0) builder.AppendLine("Žádné.");
        foreach (var issue in issues)
            builder.AppendLine($"- {issue.Severity} {issue.Code}: {issue.Message}");
        builder.AppendLine();
        builder.AppendLine("## Odchylky");
        builder.AppendLine();
        var applied = result.Presets.SelectMany(p => p.AppliedDeviations).ToArray();
        if (applied.Length == 0) builder.AppendLine("Žádné uplatněné odchylky.");
        foreach (var deviation in applied)
            builder.AppendLine($"- {deviation.EntityId} {deviation.Target} {deviation.Kind} {deviation.Value} {deviation.CategoricalValue}: {deviation.Reason} ({deviation.Author}, {deviation.Date}, {deviation.Review})");
        return builder.ToString();
    }

    /// <summary>Shrnutí generování pro report a testy.</summary>
    public static GenerationReport Report(
        AdapterResult result, EcssCatalog catalog, EcssModel model, DeviationSet deviations) =>
        new(Fingerprint(catalog, model, deviations), result.Presets.Count, result.Issues);

    static double? Value(WillagePreset preset, string target) =>
        preset.EffectiveValues.TryGetValue(target, out var value) ? value : null;

    static double? RangeMin(WillagePreset preset, string propertyId) =>
        preset.PropertyRanges.TryGetValue(propertyId, out var range) ? range?.MinScore : null;

    static double? RangeMax(WillagePreset preset, string propertyId) =>
        preset.PropertyRanges.TryGetValue(propertyId, out var range) ? range?.MaxScore : null;

    static int? Preview(WillagePreset preset, string key) =>
        preset.PreviewDegrees.TryGetValue(key, out var value) ? value : null;

    // Zaokrouhlení na 4 desetinná místa odstraní šum plovoucí čárky
    // deterministicky, například 1,6999999999999997 na 1,7.
    static string Num(double? value) => value.HasValue
        ? Math.Round(value.Value, 4, MidpointRounding.AwayFromZero).ToString("R", CultureInfo.InvariantCulture)
        : "null";

    static string Int(int? value) => value?.ToString(CultureInfo.InvariantCulture) ?? "null";

    static string Quote(string value) =>
        "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
}
