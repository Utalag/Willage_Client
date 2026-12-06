namespace Willage.Organism.Identity;

/// <summary>
/// Veřejné rozhraní modulu <c>identita</c> (M01): kdo to je, ke kterému druhu patří, do jakých herních skupin.
/// Ostatní systémy pracují s identitou jen přes toto rozhraní a fasádu entity. Musí dědit z <see cref="IOrganismModule"/>,
/// jinak by <see cref="OrganismFacade.Compose"/> nemohl hlídat nejednoznačné rozhraní.
/// </summary>
public interface IIdentity : IOrganismModule
{
    /// <summary>Identita druhu (definice): jméno, štítky, nebezpečnost, délka života, vzácnost, potravní hladina.</summary>
    SpeciesIdentity Species { get; }
    /// <summary>Jméno jedince; smí být prázdné (zvířata), nikdy ne null.</summary>
    string Name { get; }
    /// <summary>Pohlaví jedince (<see cref="Identity.Sex"/>, odsouhlaseno 2026-12-06).</summary>
    Sex Sex { get; }
    /// <summary>Věk jedince ve dnech (≥ 0). Stárnutí zatím neběží; výpočet věku je mimo první krok M01.</summary>
    double AgeDays { get; }
    /// <summary>Má druh jedince štítek? Viz <see cref="SpeciesIdentity.HasTag"/>.</summary>
    /// <param name="tag">Id štítku, např. <c>hrozba</c>.</param>
    bool HasTag(string tag);
}
