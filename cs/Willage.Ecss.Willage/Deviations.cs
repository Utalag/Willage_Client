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
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) },
    };

    /// <summary>Načte sadu odchylek z jednoho JSON souboru.</summary>
    public static DeviationSet Load(string path)
    {
        var dto = JsonSerializer.Deserialize<DeviationSetDto>(File.ReadAllText(path), Options)
            ?? throw new InvalidDataException($"Odchylky {path} jsou prázdné.");
        return new DeviationSet(dto.Version, dto.Deviations.Select(d => new GameDeviation(
            d.EntityId, d.Target, d.Kind, d.Value, d.CategoricalValue,
            d.Reason, d.Author, d.Date, d.BaseValue, d.BaseFingerprint,
            d.Review ?? "pracovni")).ToArray());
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
