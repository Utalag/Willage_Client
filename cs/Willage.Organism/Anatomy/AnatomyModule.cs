namespace Willage.Organism.Anatomy;

/// <summary>
/// Modul <c>anatomie</c> (M02): rozměry a hmotnost jedince, třída velikosti se dopočítá.
/// Volitelný modul; vyžaduje <c>identita</c>.
/// </summary>
public sealed class AnatomyModule : IAnatomy
{
    /// <summary>Klíč vlastněné hodnoty „herní výška“.</summary>
    public const string HeightMKey = "height_m";
    /// <summary>Klíč vlastněné hodnoty „herní délka“.</summary>
    public const string LengthMKey = "length_m";
    /// <summary>Klíč vlastněné hodnoty „reálná hmotnost“.</summary>
    public const string MassKgKey = "mass_kg";

    static readonly string[] Owned = { HeightMKey, LengthMKey, MassKgKey };
    static readonly string[] Required = { ModuleIds.Identity };

    /// <summary>Kadence <c>anatomie</c>: na událost (změna rozměrů).</summary>
    public static ModuleCadence DefaultCadence => ModuleCadence.OnEvent;

    /// <summary>Deklarace modulu pro definici druhu.</summary>
    public static ModuleDescriptor Descriptor { get; } = new(ModuleIds.Anatomy, DefaultCadence, required: Required, owned: Owned);

    /// <summary>Vytvoří anatomii jedince druhu.</summary>
    public AnatomyModule(SpeciesAnatomy species, double heightM, double lengthM, double massKg)
    {
        ArgumentNullException.ThrowIfNull(species);
        SpeciesAnatomy.ValidateIndividualDimensions(heightM, lengthM, massKg, species);
        Species = species;
        HeightM = heightM;
        LengthM = lengthM;
        MassKg = massKg;
    }

    /// <inheritdoc />
    public string Id => ModuleIds.Anatomy;
    /// <inheritdoc />
    public IReadOnlyCollection<string> RequiredDependencies => Required;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OptionalDependencies => Array.Empty<string>();
    /// <inheritdoc />
    public IReadOnlyCollection<string> OwnedValues => Owned;
    /// <inheritdoc />
    public ModuleCadence Cadence => DefaultCadence;

    /// <inheritdoc />
    public SpeciesAnatomy Species { get; }
    /// <inheritdoc />
    public double HeightM { get; }
    /// <inheritdoc />
    public double LengthM { get; }
    /// <inheritdoc />
    public double MassKg { get; }
    /// <inheritdoc />
    public SizeClass SizeClass => SizeClassRules.FromGameDimensions(HeightM, LengthM);
}