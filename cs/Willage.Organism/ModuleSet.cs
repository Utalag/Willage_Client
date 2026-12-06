using System.Collections;

namespace Willage.Organism;

/// <summary>
/// Sada modulů jedné entity: každý modul je jeden záznam s vlastním rozhraním. Vzniká jen přes
/// <see cref="OrganismFacade.Compose"/>, tedy vždy ověřená. <see cref="Modules"/> jsou v pořadí výpočtu
/// odvozeném ze závislostí (závislosti dřív; při shodě pořadí, v jakém byly moduly předány).
/// </summary>
public sealed class ModuleSet : IReadOnlyCollection<IOrganismModule>
{
    readonly IOrganismModule[] _order;
    readonly Dictionary<string, IOrganismModule> _byId;
    readonly Dictionary<string, string> _owner;

    ModuleSet(IOrganismModule[] order, Dictionary<string, string> owner)
    {
        _order = order;
        _byId = order.ToDictionary(m => m.Id, StringComparer.Ordinal);
        _owner = owner;
    }

    /// <summary>Moduly v pořadí výpočtu.</summary>
    public IReadOnlyList<IOrganismModule> Modules => _order;
    /// <summary>Počet modulů v sadě.</summary>
    public int Count => _order.Length;

    /// <summary>Zjistí, zda sada obsahuje modul s daným Id.</summary>
    /// <param name="id">Id modulu (např. <c>identita</c>).</param>
    public bool Contains(string id) => _byId.ContainsKey(id);

    /// <summary>Zkusí najít modul podle Id.</summary>
    /// <param name="id">Id hledaného modulu.</param>
    /// <param name="module">Nalezený modul, nebo null.</param>
    /// <returns><see langword="true"/>, pokud modul v sadě je.</returns>
    public bool TryGet(string id, out IOrganismModule? module) => _byId.TryGetValue(id, out module);

    /// <summary>Modul podle Id, jinak <see cref="KeyNotFoundException"/>.</summary>
    /// <param name="id">Id hledaného modulu.</param>
    public IOrganismModule Get(string id) => _byId.TryGetValue(id, out var module) ? module : throw new KeyNotFoundException($"Modul „{id}“ v sadě není.");

    /// <summary>Modul s daným veřejným rozhraním (např. <c>IPotreby</c>); null, pokud ho žádný modul neimplementuje. Duplicitní veřejné rozhraní modulu Compose odmítne, takže po sestavení není výsledek nejednoznačný.</summary>
    /// <typeparam name="T">Veřejné rozhraní hledaného modulu.</typeparam>
    public T? Find<T>() where T : class
    {
        T? found = null;
        foreach (var module in _order)
            if (module is T match)
            {
                if (found != null) throw new InvalidOperationException($"Rozhraní {typeof(T).Name} implementuje víc modulů.");
                found = match;
            }
        return found;
    }

    /// <summary>Modul s daným rozhraním; chybí-li, <see cref="InvalidOperationException"/> (pro volitelný modul použij <see cref="Find{T}"/>).</summary>
    /// <typeparam name="T">Veřejné rozhraní hledaného modulu.</typeparam>
    public T Get<T>() where T : class => Find<T>() ?? throw new InvalidOperationException($"Žádný modul v sadě neimplementuje {typeof(T).Name}.");

    /// <summary>Id modulu, který vlastní hodnotu; null, pokud ji v sadě nikdo nevlastní.</summary>
    /// <param name="valueKey">Klíč hodnoty (např. <c>hlad</c>).</param>
    public string? OwnerOf(string valueKey) => _owner.TryGetValue(valueKey, out var id) ? id : null;

    /// <summary>Zápis hodnoty je dovolený jen vlastníkovi: <c>OwnerOf(key) == module.Id</c>. Stejné pravidlo bude vynucovat <c>IEntityStore</c>.</summary>
    /// <param name="moduleId">Id modulu, který chce zapisovat.</param>
    /// <param name="valueKey">Klíč zapisované hodnoty.</param>
    public bool CanWrite(string moduleId, string valueKey) => OwnerOf(valueKey) == moduleId;

    /// <summary>Ověří právo zápisu; cizí nebo neexistující hodnota hodí <see cref="InvalidOperationException"/>.</summary>
    /// <param name="moduleId">Id modulu, který chce zapisovat.</param>
    /// <param name="valueKey">Klíč zapisované hodnoty.</param>
    public void EnsureCanWrite(string moduleId, string valueKey)
    {
        if (CanWrite(moduleId, valueKey)) return;
        var owner = OwnerOf(valueKey);
        throw new InvalidOperationException(owner is null
            ? $"Modul „{moduleId}“ nesmí zapisovat hodnotu „{valueKey}“ (hodnota nemá vlastníka)."
            : $"Modul „{moduleId}“ nesmí zapisovat hodnotu „{valueKey}“ (vlastník je „{owner}“).");
    }

    /// <summary>Prochází moduly v pořadí výpočtu.</summary>
    public IEnumerator<IOrganismModule> GetEnumerator() => ((IEnumerable<IOrganismModule>)_order).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// Ověří a seřadí moduly. Pravidla grafu (Id, kadence, <c>identita</c>, závislosti, vlastnictví hodnot, cykly) jsou v <see cref="ModuleGraph"/>
    /// a sdílí je načtení druhu; navíc se tu hlídá nejednoznačné veřejné rozhraní modulu.
    /// </summary>
    internal static ModuleSet Build(IEnumerable<IOrganismModule> modules)
    {
        var list = modules.ToList();
        if (list.Any(m => m is null)) throw new ComposeException(ComposeError.InvalidModule, "Sada modulů obsahuje null.");

        var graph = ModuleGraph.Validate(list.Select(ModuleDescriptor.From).ToList());
        var byId = list.ToDictionary(m => m.Id, StringComparer.Ordinal);

        // veřejné rozhraní modulu (odvozené od IOrganismModule, kromě něj) smí implementovat jen jeden modul
        var interfaces = new Dictionary<Type, string>();
        foreach (var module in list)
            foreach (var type in module.GetType().GetInterfaces().Where(IsPublicModuleInterface))
            {
                if (interfaces.TryGetValue(type, out var first))
                    throw new ComposeException(ComposeError.AmbiguousInterface,
                        $"Rozhraní {type.Name} implementují dva moduly: „{first}“ a „{module.Id}“.",
                        module.Id, new[] { type.Name, first });
                interfaces[type] = module.Id;
            }

        var owners = graph.Owners.ToDictionary(kv => kv.Key, kv => kv.Value, StringComparer.Ordinal);
        return new ModuleSet(graph.Order.Select(d => byId[d.Id]).ToArray(), owners);
    }

    static bool IsPublicModuleInterface(Type type) =>
        type != typeof(IOrganismModule) && type.IsVisible && typeof(IOrganismModule).IsAssignableFrom(type);
}
