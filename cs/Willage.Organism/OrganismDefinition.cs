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
    /// Sestaví entitu z instancí modulů. Moduly musí odpovídat deklaracím druhu (stejná Id, žádný navíc ani chybějící;
    /// povinné a volitelné závislosti, vlastněné hodnoty a kadence se shodují obsahem, ne referencí)
    /// a projdou stejným ověřením jako <see cref="OrganismFacade.Compose"/>.
    /// <see cref="IIdentity.Species"/> musí být tentýž objekt jako <see cref="Identity"/> (<see cref="object.ReferenceEquals"/>).
    /// </summary>
    /// <param name="modules">Instance modulů jedince.</param>
    /// <exception cref="ComposeException">Moduly neodpovídají definici druhu, identita patří jinému druhu, nebo je sada neplatná.</exception>
    public OrganismFacade Compose(IEnumerable<IOrganismModule> modules)
    {
        ArgumentNullException.ThrowIfNull(modules);
        var facade = OrganismFacade.Compose(modules);
        var expected = Modules.Select(m => m.Id).ToHashSet(StringComparer.Ordinal);
        var actual = facade.Modules.Select(m => m.Id).ToHashSet(StringComparer.Ordinal);
        var missing = expected.Except(actual).OrderBy(x => x, StringComparer.Ordinal).ToList();
        var extra = actual.Except(expected).OrderBy(x => x, StringComparer.Ordinal).ToList();
        if (missing.Count > 0 || extra.Count > 0)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Moduly jedince neodpovídají druhu „{SpeciesId}“ (chybí: {string.Join(", ", missing)}; navíc: {string.Join(", ", extra)}).",
                SpeciesId, missing.Concat(extra).ToList());

        var descriptors = Modules.ToDictionary(m => m.Id, StringComparer.Ordinal);
        foreach (var module in facade.Modules)
        {
            var declared = descriptors[module.Id];
            var fromModule = ModuleDescriptor.From(module);
            if (fromModule.Cadence != declared.Cadence
                || !SameItems(fromModule.RequiredDependencies, declared.RequiredDependencies)
                || !SameItems(fromModule.OptionalDependencies, declared.OptionalDependencies)
                || !SameItems(fromModule.OwnedValues, declared.OwnedValues))
                throw new ComposeException(ComposeError.ModuleMismatch,
                    $"Modul „{module.Id}“ neodpovídá deklaraci druhu „{SpeciesId}“.",
                    module.Id);
        }

        if (!ReferenceEquals(facade.Get<IIdentity>().Species, Identity))
            throw new ComposeException(ComposeError.SpeciesMismatch,
                $"Identita jedince nepatří k druhu „{SpeciesId}“ (IIdentity.Species musí být tentýž objekt jako definice).",
                ModuleIds.Identity, new[] { SpeciesId });
        return facade;
    }

    /// <summary>Porovná kolekce Id podle obsahu (pořadí nehraje roli, násobnost ano).</summary>
    static bool SameItems(IReadOnlyCollection<string> a, IReadOnlyCollection<string> b)
        => a.Count == b.Count
        && a.OrderBy(x => x, StringComparer.Ordinal).SequenceEqual(b.OrderBy(x => x, StringComparer.Ordinal), StringComparer.Ordinal);
}
