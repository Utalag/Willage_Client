namespace Willage.Organism.Psychology;

/// <summary>
/// Definice povahy druhu (<c>povaha_rysy.definice</c>, docs M10: „druhová povaha“): výchozí skóre rysů 0–100
/// a hrubý štítek temperamentu (<c>Povaha</c>). Druh určuje, které rysy vůbec používá.
/// </summary>
public sealed class SpeciesPersonality
{
    /// <summary>Výchozí skóre rysů druhu (0–100).</summary>
    public IReadOnlyDictionary<string, double> Traits { get; }
    /// <summary>Hrubý štítek temperamentu druhu (snake_case id, např. <c>klidna</c>); null = bez štítku.</summary>
    public string? Temperament { get; }

    /// <summary>Prázdná definice (druh bez rysů).</summary>
    public static SpeciesPersonality Empty { get; } = new(Array.Empty<KeyValuePair<string, double>>());

    /// <summary>Vytvoří a ověří definici povahy druhu.</summary>
    /// <param name="traits">Výchozí skóre rysů 0–100; id ve formátu snake_case, bez duplicit.</param>
    /// <param name="temperament">Hrubý štítek temperamentu; null = bez štítku.</param>
    public SpeciesPersonality(IEnumerable<KeyValuePair<string, double>> traits, string? temperament = null)
    {
        ArgumentNullException.ThrowIfNull(traits);
        var map = new Dictionary<string, double>(StringComparer.Ordinal);
        foreach (var (id, value) in traits)
        {
            if (!PersonalityTraitCatalog.IsValidId(id))
                throw new ArgumentException($"Neplatný rys „{id}“.", nameof(traits));
            if (map.ContainsKey(id))
                throw new ArgumentException($"Rys „{id}“ je v definici dvakrát.", nameof(traits));
            if (!double.IsFinite(value) || value is < 0 or > 100)
                throw new ArgumentOutOfRangeException(nameof(traits), value, $"Skóre rysu „{id}“ musí být 0–100.");
            map[id] = value;
        }
        if (temperament is not null && !PersonalityTraitCatalog.IsValidId(temperament))
            throw new ArgumentException($"Neplatný štítek temperamentu „{temperament}“.", nameof(temperament));
        Traits = map;
        Temperament = temperament;
    }
}
