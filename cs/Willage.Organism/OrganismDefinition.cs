using Willage.Organism.Identity;

namespace Willage.Organism;

/// <summary>
/// Definice druhu (sdílená, neměnná): klíč druhu, identita druhu (M01) a deklarace modulů, ze kterých se jedinec skládá.
/// Sestavení se ověří už při načtení druhu (<see cref="Load"/>), ne až při vzniku jedince: chybějící povinná závislost,
/// cyklus, duplicitní vlastník hodnoty nebo chybějící <c>identita</c> selžou hned s <see cref="ComposeException"/>.
/// </summary>
public sealed class OrganismDefinition
{
    /// <summary>Stabilní klíč druhu (snake_case, např. <c>vlk_obecny</c>); po zveřejnění se nemění.</summary>
    public string SpeciesId { get; }
    /// <summary>Identita druhu (M01).</summary>
    public SpeciesIdentity Identity { get; }
    /// <summary>Deklarace modulů druhu v pořadí výpočtu odvozeném ze závislostí.</summary>
    public IReadOnlyList<ModuleDescriptor> Modules { get; }

    OrganismDefinition(string speciesId, SpeciesIdentity identity, IReadOnlyList<ModuleDescriptor> modules)
    {
        SpeciesId = speciesId; Identity = identity; Modules = modules;
    }

    /// <summary>Načte a ověří definici druhu.</summary>
    /// <param name="speciesId">Klíč druhu (snake_case).</param>
    /// <param name="identity">Identita druhu (M01).</param>
    /// <param name="modules">Deklarace modulů; musí obsahovat <see cref="ModuleIds.Identity"/>.</param>
    /// <exception cref="ComposeException">Sada modulů je neplatná (včetně <see cref="ComposeError.MissingIdentity"/>) nebo je klíč druhu neplatný (<see cref="ComposeError.InvalidModule"/>).</exception>
    public static OrganismDefinition Load(string speciesId, SpeciesIdentity identity, IEnumerable<ModuleDescriptor> modules)
    {
        ArgumentNullException.ThrowIfNull(identity);
        ArgumentNullException.ThrowIfNull(modules);
        if (!ModuleGraph.IsValidId(speciesId))
            throw new ComposeException(ComposeError.InvalidModule, $"Neplatný klíč druhu „{speciesId}“ (povoleno: malá písmena a–z, číslice a „_“, začíná písmenem).", speciesId);
        var graph = ModuleGraph.Validate(modules.ToList());
        return new OrganismDefinition(speciesId, identity, graph.Order);
    }

    /// <summary>
    /// Sestaví entitu z instancí modulů. Moduly musí odpovídat deklaracím druhu (stejná Id, žádný navíc ani chybějící)
    /// a projdou stejným ověřením jako <see cref="OrganismFacade.Compose"/>.
    /// </summary>
    /// <param name="modules">Instance modulů jedince.</param>
    /// <exception cref="ComposeException">Moduly neodpovídají definici druhu, nebo je sada neplatná.</exception>
    public OrganismFacade Compose(IEnumerable<IOrganismModule> modules)
    {
        ArgumentNullException.ThrowIfNull(modules);
        var list = modules.ToList();
        var facade = OrganismFacade.Compose(list);
        var expected = Modules.Select(m => m.Id).ToHashSet(StringComparer.Ordinal);
        var actual = facade.Modules.Select(m => m.Id).ToHashSet(StringComparer.Ordinal);
        var missing = expected.Except(actual).OrderBy(x => x, StringComparer.Ordinal).ToList();
        var extra = actual.Except(expected).OrderBy(x => x, StringComparer.Ordinal).ToList();
        if (missing.Count > 0 || extra.Count > 0)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Moduly jedince neodpovídají druhu „{SpeciesId}“ (chybí: {string.Join(", ", missing)}; navíc: {string.Join(", ", extra)}).",
                SpeciesId, missing.Concat(extra).ToList());
        return facade;
    }
}
