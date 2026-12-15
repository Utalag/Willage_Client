using System.Text.Json;
using System.Text.Json.Serialization;

namespace Willage.Ecss.Willage;

/// <summary>Druh evidované herní odchylky nad výchozí hodnotou.</summary>
public enum DeviationKind
{
    /// <summary>Násobek kladné číselné hodnoty.</summary>
    Multiplier,
    /// <summary>Přičtení, pro procenta v procentních bodech (E1-20).</summary>
    Additive,
    /// <summary>Nastavení kategorické hodnoty.</summary>
    Set,
}

/// <summary>
/// Evidovaná herní odchylka nad výchozí hodnotou z převodníku.
/// Doladění se neukládá jako přepis výsledku, ale jako odchylka s důvodem.
/// </summary>
public sealed record GameDeviation(
    string EntityId,
    string Target,
    DeviationKind Kind,
    double? Value,
    string? CategoricalValue,
    string Reason,
    string Author,
    string Date,
    double? BaseValue = null,
    string? BaseFingerprint = null,
    string Review = "pracovni")
{
    /// <summary>Odchylka výslovně schválená Janem, smí překročit meze varování.</summary>
    public bool IsApprovedByJan =>
        string.Equals(Review, "schvalena_janem", StringComparison.Ordinal);
}

/// <summary>Verzovaná sada odchylek pro jeden cílový systém.</summary>
public sealed record DeviationSet(string Version, IReadOnlyList<GameDeviation> Deviations)
{
    /// <summary>Prázdná sada odchylek.</summary>
    public static DeviationSet Empty { get; } = new("none", Array.Empty<GameDeviation>());
}

/// <summary>Načtení odchylek z JSON dat oblasti ecss.</summary>
public static class DeviationJson
{
    static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) },
    };

    /// <summary>Načte sadu odchylek z jednoho JSON souboru.</summary>
    public static DeviationSet Load(string path)
    {
        string text = File.ReadAllText(path);
        RejectInvalidFields(text, path);
        var dto = JsonSerializer.Deserialize<DeviationSetDto>(text, Options)
            ?? throw new InvalidDataException($"Odchylky {path} jsou prázdné.");
        return new DeviationSet(dto.Version, dto.Deviations.Select(d => new GameDeviation(
            d.EntityId, d.Target, d.Kind, d.Value, d.CategoricalValue,
            d.Reason, d.Author, d.Date, d.BaseValue, d.BaseFingerprint,
            d.Review ?? "pracovni")).ToArray());
    }

    // Stejný přísný režim jako u modelu a katalogu: neznámá ani
    // duplicitní položka, chybějící povinná položka a nedefinovaný
    // druh odchylky jsou chyba načtení. Překlep v base_fingerprint
    // by jinak tiše vypnul kontrolu zastaralosti odchylky.
    static readonly string[] SetFields = { "version", "deviations" };
    static readonly string[] DeviationFields =
    {
        "entity_id", "target", "kind", "value", "categorical_value",
        "reason", "author", "date", "base_value", "base_fingerprint", "review",
    };
    static readonly string[] DeviationRequired =
        { "entity_id", "target", "kind", "reason", "author", "date" };
    static readonly string[] DeviationKindValues = { "multiplier", "additive", "set" };

    static void RejectInvalidFields(string text, string path)
    {
        using var document = JsonDocument.Parse(text);
        var root = document.RootElement;
        RejectDuplicateKeys(root, path);
        CheckObject(root, path, SetFields, SetFields);
        if (!root.TryGetProperty("deviations", out var deviations) ||
            deviations.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException($"Položka deviations v {path} musí být pole.");
        foreach (var deviation in deviations.EnumerateArray())
        {
            CheckObject(deviation, path, DeviationFields, DeviationRequired);
            var kind = deviation.GetProperty("kind");
            if (kind.ValueKind != JsonValueKind.String ||
                !DeviationKindValues.Contains(kind.GetString(), StringComparer.Ordinal))
                throw new InvalidDataException(
                    $"Položka kind v {path} musí být jedna z hodnot {string.Join(", ", DeviationKindValues)}.");
        }
    }

    static void CheckObject(JsonElement element, string path, string[] allowed, string[] required)
    {
        if (element.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException($"Očekáván objekt JSON v {path}.");
        foreach (var property in element.EnumerateObject())
            if (!allowed.Contains(property.Name, StringComparer.Ordinal))
                throw new InvalidDataException($"Neznámá položka {property.Name} v {path}.");
        foreach (string field in required)
            if (!element.TryGetProperty(field, out var value) ||
                value.ValueKind == JsonValueKind.Null)
                throw new InvalidDataException(
                    $"Chybí povinná položka {field} v {path}, výchozí hodnota se tiše nedosazuje.");
    }

    static void RejectDuplicateKeys(JsonElement element, string path)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in element.EnumerateObject())
            {
                if (!seen.Add(property.Name))
                    throw new InvalidDataException($"Duplicitní položka {property.Name} v {path}.");
                RejectDuplicateKeys(property.Value, path);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
            foreach (var item in element.EnumerateArray())
                RejectDuplicateKeys(item, path);
    }

    sealed record DeviationSetDto(string Version, List<DeviationDto> Deviations);

    sealed record DeviationDto(
        string EntityId,
        string Target,
        DeviationKind Kind,
        double? Value,
        string? CategoricalValue,
        string Reason,
        string Author,
        string Date,
        double? BaseValue = null,
        string? BaseFingerprint = null,
        string? Review = null);
}
