using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Willage.Ecss.Willage;

/// <summary>
/// Otisk vstupů generovaných výstupů a odchylek (rozhodnutí Jana
/// 2026-12-15). Kanonická serializace zahrnuje vše, co ovlivňuje
/// výstup: verze modelu, katalogu a adaptéru, kotvy, váhy, agregaci,
/// kategorie s prahy, rozptyly, štítky a příznaky entit, surové
/// hodnoty a u otisku vstupů i odchylky. Řádky se řadí ordinálně
/// a čísla se zapisují v invariantní kultuře, takže stejný vstup dá
/// vždy stejný otisk bez ohledu na pořadí v souborech. Provenience
/// a stav důkazu výstup neovlivňují a v otisku nejsou.
/// </summary>
public static class EcssFingerprint
{
    const string Format = "ecss-otisk-5";

    /// <summary>
    /// Otisk základu bez odchylek: model, katalog a verze adaptéru.
    /// Odchylka ho nese jako otisk základu, vůči kterému byla schválená.
    /// </summary>
    public static string Base(EcssCatalog catalog, EcssModel model)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(model);
        var lines = BaseLines(catalog, model);
        return Hash(lines);
    }

    /// <summary>Otisk všech vstupů generování včetně odchylek pro hlavičku výstupů.</summary>
    public static string Inputs(EcssCatalog catalog, EcssModel model, DeviationSet deviations)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(deviations);
        var lines = BaseLines(catalog, model);
        lines.Add("deviations/version=" + S(deviations.Version));
        foreach (var d in deviations.Deviations)
        {
            lines.Add("deviations/item=" + string.Join("|",
                S(d.EntityId), S(d.Target), S(d.Kind.ToString()), N(d.Value), S(d.CategoricalValue),
                S(d.Reason), S(d.Author), S(d.Date), N(d.BaseValue), S(d.BaseFingerprint), S(d.Review)));
        }
        return Hash(lines);
    }

    static List<string> BaseLines(EcssCatalog catalog, EcssModel model)
    {
        var lines = new List<string>
        {
            "format=" + Format,
            "adapter/version=" + S(AdapterVersion.Current),
            "model/version=" + S(model.Version),
            "model/minimum_coverage=" + N(model.MinimumCoverage),
            "catalog/version=" + S(catalog.Version),
        };
        foreach (var t in AdapterTargets.All)
            lines.Add($"adapter/target/{S(t.Key)}={S(t.Kind.ToString())}|{S(t.PropertyId)}|{S(t.SourceMetricId)}");
        foreach (var key in AdapterTargets.DeviationKeys)
            lines.Add("adapter/deviation_target=" + S(key));
        foreach (var key in AdapterTargets.Categorical)
            lines.Add("adapter/categorical_target=" + S(key));
        foreach (var c in model.Categories)
            lines.Add($"model/category/{S(c.Id)}={N(c.MinScore)}|{N(c.MaxScore)}");
        foreach (var p in model.Properties)
        {
            string key = "model/property/" + S(p.Id);
            lines.Add($"{key}/aggregation={S(p.Aggregation.ToString())}");
            lines.Add($"{key}/movement_environment={S(p.MovementEnvironment)}");
            lines.Add($"{key}/applies_to={S(p.AppliesTo)}");
            lines.Add($"{key}/spread={Spread(p.Spread)}");
            foreach (var w in p.Metrics)
                lines.Add($"{key}/weight/{S(w.MetricId)}={N(w.Weight)}");
        }
        foreach (var m in model.Metrics)
        {
            string key = "model/metric/" + S(m.Id);
            lines.Add($"{key}/definition={S(m.PropertyId)}|{S(m.Unit)}|{S(m.Direction.ToString())}|{N(m.MinRawValue)}|{N(m.MaxRawValue)}");
            lines.Add($"{key}/spread={Spread(m.Spread)}");
            foreach (var a in m.Anchors)
                lines.Add($"{key}/anchor={N(a.RawValue)}|{N(a.Score)}");
        }
        foreach (var m in model.RawMetrics ?? Array.Empty<RawMetricDefinition>())
            lines.Add($"model/raw_metric/{S(m.Id)}/definition={S(m.GroupId)}|{S(m.Unit)}|{N(m.MinRawValue)}|{N(m.MaxRawValue)}");
        if (model.Anatomy is { } anatomy)
        {
            // Kanonický zápis vnořeného slovníku po migraci N1 (N1.5):
            // skupiny s povolenými entitami a variantami, entity
            // s uzavřenými variantami, funkce, úchopy a obrany.
            foreach (var group in anatomy.ObjectGroups)
                lines.Add($"model/anatomy/object_group/{S(group.Key)}=" +
                          $"entities:{string.Join(",", group.AllowedEntities.OrderBy(k => k, StringComparer.Ordinal).Select(S))}|" +
                          $"variants:{string.Join(",", group.Variants.OrderBy(k => k, StringComparer.Ordinal).Select(S))}");
            foreach (var entity in anatomy.EntityTypes)
                lines.Add($"model/anatomy/entity_type/{S(entity.Key)}=" +
                          $"variants:{string.Join(",", entity.Variants.OrderBy(k => k, StringComparer.Ordinal).Select(S))}");
            foreach (var key in anatomy.Functions)
                lines.Add("model/anatomy/function=" + S(key));
            foreach (var key in anatomy.GripTypes)
                lines.Add("model/anatomy/grip_type=" + S(key));
            foreach (var key in anatomy.DefenseCodes)
                lines.Add("model/anatomy/defense_code=" + S(key));
        }
        foreach (var e in catalog.Entities)
        {
            string key = "catalog/entity/" + S(e.Id);
            lines.Add($"{key}/identity={S(e.Name)}|{S(e.EntityType)}");
            lines.Add($"{key}/flags=humanoid:{B(e.IsHumanoid)}|reference_specialist:{B(e.IsReferenceSpecialist)}|allow_anomaly:{B(e.AllowAnomaly)}");
            foreach (var tag in e.Tags)
                lines.Add($"{key}/tag={S(tag)}");
            foreach (var env in e.MovementEnvironments)
                lines.Add($"{key}/movement_environment={S(env)}");
            foreach (var o in e.Observations)
                lines.Add($"{key}/observation/{S(o.MetricId)}={N(o.Value)}|{S(o.Unit)}|{S(o.ModelVersion)}");
            foreach (var o in e.RawValues ?? Array.Empty<RawObservation>())
                lines.Add($"{key}/raw_value/{S(o.MetricId)}={N(o.Value)}|{S(o.Unit)}|{S(o.ModelVersion)}");
            foreach (var s in e.PropertySpreads ?? Array.Empty<PropertySpreadOverride>())
                lines.Add($"{key}/property_spread/{S(s.PropertyId)}={Spread(s.Spread)}");
            // Profil anatomie je vstup výstupu (F1.A4), provenience
            // výstup neovlivňuje a v otisku není jako u ostatních hodnot.
            if (e.Anatomy is { } profile)
            {
                // Kanonický zápis vnořeného profilu po migraci N1
                // (N1.5): objekty s variantou, počtem, postavením
                // a entitami včetně varianty, schopností a parametrů.
                // Řádky se v Hash řadí, pořadí v JSON otisk nemění;
                // provenience v otisku není jako u ostatních hodnot.
                lines.Add($"{key}/anatomy/grip={S(profile.GripType)}|{profile.GripCapablePartCount}|no_trunk:{B(profile.NoTrunk)}");
                foreach (var obj in profile.Objects)
                {
                    string objectKey = $"{S(obj.Group)}|{S(obj.Variant)}";
                    lines.Add($"{key}/anatomy/object={objectKey}|{obj.Count}|" +
                              $"{string.Join(",", obj.Functions.OrderBy(f => f, StringComparer.Ordinal).Select(S))}|" +
                              $"{B(obj.IsVital)}|{S(obj.DefenseCode)}|side:{S(obj.Side)}|" +
                              $"pair:{obj.PairIndex?.ToString(CultureInfo.InvariantCulture) ?? "null"}|" +
                              $"order:{obj.Order?.ToString(CultureInfo.InvariantCulture) ?? "null"}|" +
                              $"orientation:{N(obj.OrientationDeg)}");
                    foreach (var entity in obj.Entities)
                        lines.Add($"{key}/anatomy/entity={objectKey}|{S(entity.Type)}|{S(entity.Variant)}|" +
                                  $"{entity.CountPerObject}|" +
                                  $"{string.Join(",", entity.Functions.OrderBy(f => f, StringComparer.Ordinal).Select(S))}|" +
                                  $"{S(entity.DefenseCode)}|" +
                                  $"abilities:{string.Join(",", (entity.Abilities ?? Array.Empty<string>()).OrderBy(a => a, StringComparer.Ordinal).Select(S))}|" +
                                  $"parameters:{string.Join(",", (entity.Parameters ?? new Dictionary<string, double>()).OrderBy(kv => kv.Key, StringComparer.Ordinal).Select(kv => S(kv.Key) + "=" + N(kv.Value)))}");
                }
            }
        }
        return lines;
    }

    static string Hash(List<string> lines)
    {
        lines.Sort(StringComparer.Ordinal);
        string canonical = string.Join("\n", lines);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical))).ToLowerInvariant();
    }

    static string Spread(ScoreSpread? spread) => spread is null ? "null" : N(spread.Points);

    static string N(double? value) => value.HasValue
        ? value.Value.ToString("R", CultureInfo.InvariantCulture)
        : "null";

    static string B(bool value) => value ? "1" : "0";

    // JSON zápis řetězce escapuje oddělovače a konce řádků, null je odlišený.
    static string S(string? value) => value is null ? "null" : JsonSerializer.Serialize(value);
}
