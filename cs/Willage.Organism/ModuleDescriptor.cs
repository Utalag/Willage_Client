namespace Willage.Organism;

/// <summary>
/// Deklarace modulu bez jeho stavu: Id, závislosti, vlastněné hodnoty a kadence. Z ní se ověřuje sada modulů
/// už při načtení druhu (<see cref="OrganismDefinition.Load"/>), kdy ještě žádný jedinec ani instance modulu neexistuje.
/// Rovnost záznamu (<c>==</c> / <see cref="Equals"/>) porovnává kolekce závislostí a hodnot podle reference, ne podle obsahu;
/// na <c>==</c> se proto nespoléhej. Srovnání obsahu dělá <see cref="OrganismDefinition.Compose"/>.
/// </summary>
public sealed record ModuleDescriptor
{
    /// <summary>Id modulu (např. <c>identita</c>).</summary>
    public string Id { get; }
    /// <summary>Id povinných závislostí.</summary>
    public IReadOnlyCollection<string> RequiredDependencies { get; }
    /// <summary>Id volitelných závislostí.</summary>
    public IReadOnlyCollection<string> OptionalDependencies { get; }
    /// <summary>Klíče vlastněných hodnot.</summary>
    public IReadOnlyCollection<string> OwnedValues { get; }
    /// <summary>Vlastní frekvence modulu.</summary>
    public ModuleCadence Cadence { get; }

    /// <summary>Vytvoří deklaraci; chybějící seznamy jsou prázdné. Obsah se ověřuje až při načtení druhu / <see cref="OrganismFacade.Compose"/>.</summary>
    /// <param name="id">Id modulu.</param>
    /// <param name="cadence">Frekvence modulu.</param>
    /// <param name="required">Id povinných závislostí.</param>
    /// <param name="optional">Id volitelných závislostí.</param>
    /// <param name="owned">Klíče vlastněných hodnot.</param>
    public ModuleDescriptor(string id, ModuleCadence cadence, IEnumerable<string>? required = null, IEnumerable<string>? optional = null, IEnumerable<string>? owned = null)
    {
        Id = id;
        Cadence = cadence;
        RequiredDependencies = required?.ToArray() ?? Array.Empty<string>();
        OptionalDependencies = optional?.ToArray() ?? Array.Empty<string>();
        OwnedValues = owned?.ToArray() ?? Array.Empty<string>();
    }

    /// <summary>Přečte deklaraci z modulu (každý člen právě jednou). Modul, který vrací null seznam, selže jako <see cref="ComposeError.InvalidModule"/>.</summary>
    /// <param name="module">Modul, jehož deklarace se čte.</param>
    public static ModuleDescriptor From(IOrganismModule module)
    {
        ArgumentNullException.ThrowIfNull(module);
        var id = module.Id;
        return new ModuleDescriptor(id, module.Cadence,
            Declared(id, nameof(IOrganismModule.RequiredDependencies), module.RequiredDependencies),
            Declared(id, nameof(IOrganismModule.OptionalDependencies), module.OptionalDependencies),
            Declared(id, nameof(IOrganismModule.OwnedValues), module.OwnedValues));
    }

    static IReadOnlyCollection<string> Declared(string? moduleId, string member, IReadOnlyCollection<string>? values)
        => values ?? throw new ComposeException(ComposeError.InvalidModule, $"Modul „{moduleId}“ vrací null v {member}.", moduleId);
}
