namespace Willage.Organism.Anatomy;

/// <summary>
/// Veřejné rozhraní modulu <c>anatomie</c> (M02): herní rozměry, reálná hmotnost a dopočtená třída velikosti.
/// Modul je volitelný (entita bez těla ji mít nemusí). Musí dědit z <see cref="IOrganismModule"/>.
/// </summary>
public interface IAnatomy : IOrganismModule
{
    /// <summary>Anatomie druhu (definice); sdílený neměnný objekt.</summary>
    SpeciesAnatomy Species { get; }
    /// <summary>Herní výška jedince (m).</summary>
    double HeightM { get; }
    /// <summary>Herní délka jedince (m); u humanoidů hloubka těla.</summary>
    double LengthM { get; }
    /// <summary>Reálná hmotnost jedince (kg).</summary>
    double MassKg { get; }
    /// <summary>Dopočtená třída velikosti z herních rozměrů jedince.</summary>
    SizeClass SizeClass { get; }
}