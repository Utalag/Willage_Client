namespace Willage.Organism.Psychology;

/// <summary>
/// Genetika povahy (<c>povaha_rysy.genetika</c>): individuální korekce vrozeného skóre rysu vůči druhu.
/// PRACOVNÍ HODNOTA – nerozhodnuto Janem: docs M10 uvádějí genetiku jako prázdný slot a <c>PersonalityGenes</c>
/// jen jako návrh čekající na potvrzení; vzorec dědičnosti je odložen (Spolecne).
/// </summary>
public sealed class PersonalityGenes
{
    /// <summary>Korekce vrozeného skóre rysu (přičítá se k definici druhu před ořezem na 0–100).</summary>
    public IReadOnlyDictionary<string, double> InnateDeltas { get; }

    /// <summary>Prázdný slot genetiky.</summary>
    public static PersonalityGenes Empty { get; } = new(Array.Empty<KeyValuePair<string, double>>());

    /// <summary>Vytvoří a ověří genetiku povahy.</summary>
    /// <param name="innateDeltas">Korekce rysů −100…+100; id ve formátu snake_case, bez duplicit.</param>
    public PersonalityGenes(IEnumerable<KeyValuePair<string, double>> innateDeltas)
    {
        ArgumentNullException.ThrowIfNull(innateDeltas);
        var map = new Dictionary<string, double>(StringComparer.Ordinal);
        foreach (var (id, delta) in innateDeltas)
        {
            if (!PersonalityTraitCatalog.IsValidId(id))
                throw new ArgumentException($"Neplatný rys „{id}“.", nameof(innateDeltas));
            if (map.ContainsKey(id))
                throw new ArgumentException($"Rys „{id}“ je v genetice dvakrát.", nameof(innateDeltas));
            if (!double.IsFinite(delta) || delta is < -100 or > 100)
                throw new ArgumentOutOfRangeException(nameof(innateDeltas), delta, $"Korekce rysu „{id}“ musí být −100 až +100.");
            map[id] = delta;
        }
        InnateDeltas = map;
    }
}
