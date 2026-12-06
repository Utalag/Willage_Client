using Willage.Organism.Anatomy;
using Willage.Organism.Attributes;
using Willage.Organism.Identity;

namespace Willage.Organism;

/// <summary>
/// Definice druhu (sdílená, neměnná): klíč druhu, identita druhu (M01), atributy (M02), volitelná anatomie (M02)
/// a deklarace modulů, ze kterých se jedinec skládá.
/// Sestavení se ověří už při načtení druhu (<see cref="Load"/>), ne až při vzniku jedince.
/// </summary>
public sealed class OrganismDefinition
{
    /// <summary>Stabilní klíč druhu (snake_case, např. <c>vlk_obecny</c>); po zveřejnění se nemění.</summary>
    public string SpeciesId { get; }
    /// <summary>Identita druhu (M01).</summary>
    public SpeciesIdentity Identity { get; }
    /// <summary>Atributy druhu (M02); povinné.</summary>
    public SpeciesAttributes Attributes { get; }
    /// <summary>Anatomie druhu (M02); null, pokud druh nemá tělo.</summary>
    public SpeciesAnatomy? Anatomy { get; }
    /// <summary>Deklarace modulů druhu v pořadí výpočtu odvozeném ze závislostí.</summary>
    public IReadOnlyList<ModuleDescriptor> Modules { get; }

    OrganismDefinition(string speciesId, SpeciesIdentity identity, SpeciesAttributes attributes, SpeciesAnatomy? anatomy, IReadOnlyList<ModuleDescriptor> modules)
    {
        SpeciesId = speciesId; Identity = identity; Attributes = attributes; Anatomy = anatomy; Modules = modules;
    }

    /// <summary>Načte a ověří definici druhu.</summary>
    /// <param name="speciesId">Klíč druhu (snake_case).</param>
    /// <param name="identity">Identita druhu (M01).</param>
    /// <param name="attributes">Atributy druhu (M02); povinné.</param>
    /// <param name="modules">Deklarace modulů; musí obsahovat <see cref="ModuleIds.Identity"/> a <see cref="ModuleIds.Attributes"/>.</param>
    /// <param name="anatomy">Anatomie druhu (M02); null, pokud druh nemá tělo — pak nesmí být v <paramref name="modules"/> deklarace <see cref="ModuleIds.Anatomy"/>.</param>
    /// <exception cref="ComposeException">Sada modulů je neplatná nebo je nesoulad anatomie a deklarací.</exception>
    public static OrganismDefinition Load(string speciesId, SpeciesIdentity identity, SpeciesAttributes attributes, IEnumerable<ModuleDescriptor> modules, SpeciesAnatomy? anatomy = null)
    {
        ArgumentNullException.ThrowIfNull(identity);
        ArgumentNullException.ThrowIfNull(attributes);
        ArgumentNullException.ThrowIfNull(modules);
        if (!ModuleGraph.IsValidId(speciesId))
            throw new ComposeException(ComposeError.InvalidModule, $"Neplatný klíč druhu „{speciesId}“ (povoleno: malá písmena a–z, číslice a „_“, začíná písmenem).", speciesId);
        var graph = ModuleGraph.Validate(modules.ToList());
        var moduleIds = graph.Order.Select(m => m.Id).ToHashSet(StringComparer.Ordinal);
        var hasAnatomyDecl = moduleIds.Contains(ModuleIds.Anatomy);
        if (anatomy is null && hasAnatomyDecl)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ nemá anatomii, ale deklarace obsahuje modul „{ModuleIds.Anatomy}“.", ModuleIds.Anatomy);
        if (anatomy is not null && !hasAnatomyDecl)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ má anatomii, ale v deklaracích chybí modul „{ModuleIds.Anatomy}“.", ModuleIds.Anatomy);
        return new OrganismDefinition(speciesId, identity, attributes, anatomy, graph.Order);
    }

    /// <summary>
    /// Sestaví entitu z instancí modulů. Moduly musí odpovídat deklaracím druhu a sdílet objekty druhu
    /// (<see cref="IIdentity.Species"/>, <see cref="IAttributes.Species"/>, případně <see cref="IAnatomy.Species"/>).
    /// </summary>
    /// <param name="modules">Instance modulů jedince.</param>
    /// <exception cref="ComposeException">Moduly neodpovídají definici druhu nebo je sada neplatná.</exception>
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

        if (!ReferenceEquals(facade.Get<IAttributes>().Species, Attributes))
            throw new ComposeException(ComposeError.SpeciesMismatch,
                $"Atributy jedince nepatří k druhu „{SpeciesId}“ (IAttributes.Species musí být tentýž objekt jako definice).",
                ModuleIds.Attributes, new[] { SpeciesId });

        if (Anatomy is not null)
        {
            if (facade.Find<IAnatomy>() is not { } anatomy || !ReferenceEquals(anatomy.Species, Anatomy))
                throw new ComposeException(ComposeError.SpeciesMismatch,
                    $"Anatomie jedince nepatří k druhu „{SpeciesId}“ (IAnatomy.Species musí být tentýž objekt jako definice).",
                    ModuleIds.Anatomy, new[] { SpeciesId });
        }
        else if (facade.Find<IAnatomy>() is not null)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{SpeciesId}“ nemá anatomii, ale jedinec modul „{ModuleIds.Anatomy}“ obsahuje.", ModuleIds.Anatomy);

        return facade;
    }

    /// <summary>Porovná kolekce Id podle obsahu (pořadí nehraje roli, násobnost ano).</summary>
    static bool SameItems(IReadOnlyCollection<string> a, IReadOnlyCollection<string> b)
        => a.Count == b.Count
        && a.OrderBy(x => x, StringComparer.Ordinal).SequenceEqual(b.OrderBy(x => x, StringComparer.Ordinal), StringComparer.Ordinal);
}