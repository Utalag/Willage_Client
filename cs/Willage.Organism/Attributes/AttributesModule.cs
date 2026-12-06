namespace Willage.Organism.Attributes;

/// <summary>
/// Modul <c>atributy</c> (M02): základní hodnoty jedince a bonus z tabulky.
/// Povinný pro každou entitu; vyžaduje <c>identita</c>.
/// </summary>
public sealed class AttributesModule : IAttributes
{
    static readonly string[] Required = { ModuleIds.Identity };

    readonly AttributeBaseline _baseline;
    readonly string[] _owned;

    /// <summary>Kadence <c>atributy</c>: na událost (trénink, změna).</summary>
    public static ModuleCadence DefaultCadence => ModuleCadence.OnEvent;

    /// <summary>Deklarace modulu pro definici druhu; vlastněné klíče závisí na sadě atributů druhu — použij <see cref="DescriptorFor"/>.</summary>
    public static ModuleDescriptor DescriptorFor(AttributeSet set) =>
        new(ModuleIds.Attributes, DefaultCadence, required: Required, owned: OwnedKeysFor(set));

    static string[] OwnedKeysFor(AttributeSet set) => set.Attributes.Select(KeyFor).ToArray();

    /// <summary>Klíč vlastněné hodnoty pro atribut (snake_case).</summary>
    public static string KeyFor(AttributeId id) => id switch
    {
        AttributeId.Strength => "strength",
        AttributeId.Dexterity => "dexterity",
        AttributeId.Toughness => "toughness",
        AttributeId.Intelligence => "intelligence",
        AttributeId.Charisma => "charisma",
        AttributeId.Appearance => "appearance",
        _ => throw new ArgumentOutOfRangeException(nameof(id), id, "Neznámý atribut."),
    };

    /// <summary>Vytvoří modul atributů jedince.</summary>
    public AttributesModule(SpeciesAttributes species, IReadOnlyDictionary<AttributeId, int> values)
    {
        ArgumentNullException.ThrowIfNull(species);
        Species = species;
        _baseline = new AttributeBaseline(species.Set, values);
        _owned = OwnedKeysFor(species.Set);
    }

    /// <inheritdoc />
    public string Id => ModuleIds.Attributes;
    /// <inheritdoc />
    public IReadOnlyCollection<string> RequiredDependencies => Required;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OptionalDependencies => Array.Empty<string>();
    /// <inheritdoc />
    public IReadOnlyCollection<string> OwnedValues => _owned;
    /// <inheritdoc />
    public ModuleCadence Cadence => DefaultCadence;

    /// <inheritdoc />
    public SpeciesAttributes Species { get; }
    /// <inheritdoc />
    public AttributeSet Set => Species.Set;

    /// <inheritdoc />
    public int GetBaseline(AttributeId id)
    {
        Species.Set.EnsureContains(id);
        return _baseline.Get(id);
    }

    /// <inheritdoc />
    public int GetBonus(AttributeId id)
    {
        Species.Set.EnsureContains(id);
        return AttributeBonusTable.BonusFor(_baseline.Get(id), id);
    }

    /// <inheritdoc />
    public int GetEndurance() => Species.Endurance ?? GetBaseline(AttributeId.Toughness);
}