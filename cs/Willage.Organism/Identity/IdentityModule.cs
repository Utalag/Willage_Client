namespace Willage.Organism.Identity;

/// <summary>
/// Modul <c>identita</c> (M01): identita druhu (z definice) a instance jedince (jméno, pohlaví, věk).
/// Povinný pro každou entitu, bez závislostí. Genetika je zatím prázdný slot (identita se nekoriguje).
/// </summary>
public sealed class IdentityModule : IIdentity
{
    /// <summary>Klíč vlastněné hodnoty „jméno jedince“.</summary>
    public const string NameKey = "name";
    /// <summary>Klíč vlastněné hodnoty „pohlaví jedince“.</summary>
    public const string SexKey = "sex";
    /// <summary>Klíč vlastněné hodnoty „věk jedince ve dnech“.</summary>
    public const string AgeDaysKey = "age_days";

    static readonly string[] Owned = { NameKey, SexKey, AgeDaysKey };

    /// <summary>Kadence <c>identita</c>: herní hodina–den (stárnutí); zatím se nic nepočítá.</summary>
    public static ModuleCadence DefaultCadence => ModuleCadence.Periodic(CadenceKind.GameHourToDay, ModuleCadence.TicksPerGameHour);

    /// <summary>Deklarace modulu pro definici druhu (<see cref="OrganismDefinition.Load"/>): bez závislostí, vlastní jméno, pohlaví a věk.</summary>
    public static ModuleDescriptor Descriptor { get; } = new(ModuleIds.Identity, DefaultCadence, owned: Owned);

    /// <summary>Vytvoří identitu jedince druhu.</summary>
    /// <param name="species">Identita druhu (sdílená definice).</param>
    /// <param name="name">Jméno jedince; prázdné je v pořádku, null ne.</param>
    /// <param name="sex">Pohlaví; musí být definovaná hodnota <see cref="Identity.Sex"/>.</param>
    /// <param name="ageDays">Věk ve dnech, ≥ 0 a konečný. Věk nad délku života druhu se zatím nekontroluje.</param>
    /// <exception cref="ArgumentOutOfRangeException">Neplatné pohlaví nebo věk.</exception>
    public IdentityModule(SpeciesIdentity species, string name, Sex sex, double ageDays)
    {
        ArgumentNullException.ThrowIfNull(species);
        ArgumentNullException.ThrowIfNull(name);
        if (!Enum.IsDefined(sex)) throw new ArgumentOutOfRangeException(nameof(sex), sex, "Neznámá hodnota pohlaví.");
        if (!double.IsFinite(ageDays) || ageDays < 0) throw new ArgumentOutOfRangeException(nameof(ageDays), ageDays, "Věk musí být konečné číslo ≥ 0 (dny).");
        Species = species;
        Name = name;
        Sex = sex;
        AgeDays = ageDays;
    }

    /// <inheritdoc />
    public string Id => ModuleIds.Identity;
    /// <inheritdoc />
    public IReadOnlyCollection<string> RequiredDependencies => Array.Empty<string>();
    /// <inheritdoc />
    public IReadOnlyCollection<string> OptionalDependencies => Array.Empty<string>();
    /// <inheritdoc />
    public IReadOnlyCollection<string> OwnedValues => Owned;
    /// <inheritdoc />
    public ModuleCadence Cadence => DefaultCadence;

    /// <inheritdoc />
    public SpeciesIdentity Species { get; }
    /// <inheritdoc />
    public string Name { get; }
    /// <inheritdoc />
    public Sex Sex { get; }
    /// <inheritdoc />
    public double AgeDays { get; }

    /// <inheritdoc />
    public bool HasTag(string tag) => Species.HasTag(tag);
}
