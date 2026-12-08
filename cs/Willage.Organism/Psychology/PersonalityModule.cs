using Willage.Organism.Memory;

namespace Willage.Organism.Psychology;

/// <summary>
/// Modul <c>povaha_rysy</c> (M10): rysy osobnosti jedince. Vrozená část = definice druhu + genetika,
/// získaná část = součet změn ze zážitků, výsledek <c>Effective = clamp(Innate + Acquired)</c> (Jan, t1299u).
/// </summary>
public sealed class PersonalityModule : IPersonality
{
    /// <summary>Klíč vlastněné hodnoty „získané rysy“.</summary>
    public const string AcquiredKey = "personality_acquired";
    /// <summary>Klíč vlastněné hodnoty „štítek temperamentu“.</summary>
    public const string TemperamentKey = "personality_temperament";

    // PRACOVNÍ HODNOTA – nerozhodnuto Janem: docs M10 uvádějí závislosti „M4, M9; volitelně M3“ bez rozlišení.
    // Modul socialni_vazby (M09) v kódu není, proto jsou všechny závislosti deklarované jako volitelné a modul je v první verzi nečte.
    const string SocialBondsModuleId = "socialni_vazby";
    static readonly string[] OptionalDeps = { ModuleIds.Perception, SocialBondsModuleId, ModuleIds.Needs, ModuleIds.Memory };
    static readonly string[] Owned = { AcquiredKey, TemperamentKey };

    readonly List<AcquiredTraitDelta> _acquired = new();
    string? _temperament;

    /// <summary>Kadence <c>povaha_rysy</c>: pomalá úroveň (10 herních minut). PRACOVNÍ HODNOTA – nerozhodnuto Janem (docs M10 kadenci neuvádějí; rysy jsou dlouhodobé).</summary>
    public static ModuleCadence DefaultCadence => ModuleCadence.Slow();

    /// <summary>Deklarace modulu pro definici druhu.</summary>
    public static ModuleDescriptor Descriptor { get; } = new(ModuleIds.Personality, DefaultCadence, null, OptionalDeps, Owned);

    /// <summary>Vytvoří modul povahy jedince.</summary>
    /// <param name="species">Definice povahy druhu.</param>
    /// <param name="genetics">Genetika povahy; null = prázdný slot.</param>
    public PersonalityModule(SpeciesPersonality species, PersonalityGenes? genetics = null)
    {
        ArgumentNullException.ThrowIfNull(species);
        Species = species;
        Genetics = genetics ?? PersonalityGenes.Empty;
        _temperament = species.Temperament;
        TraitIds = Species.Traits.Keys.Concat(Genetics.InnateDeltas.Keys).Distinct(StringComparer.Ordinal).OrderBy(id => id, StringComparer.Ordinal).ToArray();
    }

    /// <inheritdoc />
    public string Id => ModuleIds.Personality;
    /// <inheritdoc />
    public IReadOnlyCollection<string> RequiredDependencies => Array.Empty<string>();
    /// <inheritdoc />
    public IReadOnlyCollection<string> OptionalDependencies => OptionalDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OwnedValues => Owned;
    /// <inheritdoc />
    public ModuleCadence Cadence => DefaultCadence;
    /// <inheritdoc />
    public SpeciesPersonality Species { get; }
    /// <inheritdoc />
    public PersonalityGenes Genetics { get; }
    /// <inheritdoc />
    public IReadOnlyCollection<string> TraitIds { get; }
    /// <inheritdoc />
    public string? Temperament => _temperament;
    /// <inheritdoc />
    public IReadOnlyList<AcquiredTraitDelta> Acquired => _acquired;

    /// <inheritdoc />
    public double GetInnate(string traitId)
    {
        EnsureKnown(traitId);
        var speciesValue = Species.Traits.TryGetValue(traitId, out var value) ? value : 0.0;
        var delta = Genetics.InnateDeltas.TryGetValue(traitId, out var correction) ? correction : 0.0;
        return Math.Clamp(speciesValue + delta, PersonalityRules.MinTrait, PersonalityRules.MaxTrait);
    }

    /// <inheritdoc />
    public double GetAcquired(string traitId)
    {
        EnsureKnown(traitId);
        var sum = 0.0;
        foreach (var entry in _acquired)
            if (string.Equals(entry.TraitId, traitId, StringComparison.Ordinal)) sum += entry.Delta;
        return sum;
    }

    /// <inheritdoc />
    public double GetEffective(string traitId) => PersonalityRules.GetEffective(GetInnate(traitId), GetAcquired(traitId));

    /// <inheritdoc />
    public AcquiredTraitDelta AddAcquired(long tick, string traitId, double delta, string? sourceKind = null)
    {
        EnsureKnown(traitId);
        var entry = new AcquiredTraitDelta(traitId, delta, tick, sourceKind);
        _acquired.Add(entry);
        return entry;
    }

    /// <inheritdoc />
    public void SetTemperament(string? temperament)
    {
        if (temperament is not null && !PersonalityTraitCatalog.IsValidId(temperament))
            throw new ArgumentException($"Neplatný štítek temperamentu „{temperament}“.", nameof(temperament));
        _temperament = temperament;
    }

    void EnsureKnown(string traitId)
    {
        if (!PersonalityTraitCatalog.IsValidId(traitId))
            throw new ArgumentException($"Neplatný rys „{traitId}“.", nameof(traitId));
        if (!Species.Traits.ContainsKey(traitId) && !Genetics.InnateDeltas.ContainsKey(traitId))
            throw new ArgumentException($"Druh nezná rys „{traitId}“.", nameof(traitId));
    }
}
