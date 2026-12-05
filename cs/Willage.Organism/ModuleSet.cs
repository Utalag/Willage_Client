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
        if (!CanWrite(moduleId, valueKey))
            throw new InvalidOperationException($"Modul „{moduleId}“ nesmí zapisovat hodnotu „{valueKey}“ (vlastník je „{OwnerOf(valueKey)}“).");
    }

    /// <summary>Prochází moduly v pořadí výpočtu.</summary>
    public IEnumerator<IOrganismModule> GetEnumerator() => ((IEnumerable<IOrganismModule>)_order).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>Ověří a seřadí moduly; selže hned při první chybě (pořadí kontrol: neplatný modul / kadence, duplicitní Id, neplatné Id závislostí, duplicitní vlastník hodnoty, nejednoznačné rozhraní, chybějící povinná závislost, cyklus).</summary>
    internal static ModuleSet Build(IEnumerable<IOrganismModule> modules)
    {
        var list = modules.ToList();

        // 1) platnost Id, kadence a duplicitní Id
        var byId = new Dictionary<string, IOrganismModule>(StringComparer.Ordinal);
        foreach (var module in list)
        {
            if (module is null) throw new ComposeException(ComposeError.InvalidModule, "Sada modulů obsahuje null.");
            var id = module.Id;
            if (!IsValidId(id)) throw new ComposeException(ComposeError.InvalidModule, $"Neplatné Id modulu „{id}“ (povoleno: malá písmena a–z, číslice a „_“, začíná písmenem).", id);
            if (!IsValidCadence(module.Cadence))
                throw new ComposeException(ComposeError.InvalidModule, $"Modul „{id}“ má neplatnou kadenci ({module.Cadence.Kind}, interval {module.Cadence.IntervalTicks}).", id);
            if (byId.ContainsKey(id)) throw new ComposeException(ComposeError.DuplicateModuleId, $"Modul „{id}“ je v sadě dvakrát.", id, new[] { id });
            byId[id] = module;
        }

        // 2) deklarace závislostí a hodnot (jedno čtení, bez null / prázdných / neplatných Id)
        var required = new Dictionary<string, string[]>(StringComparer.Ordinal);
        var optional = new Dictionary<string, string[]>(StringComparer.Ordinal);
        var owner = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var module in list)
        {
            required[module.Id] = ReadDeclared(module, "RequiredDependencies", module.RequiredDependencies, validateIds: true);
            optional[module.Id] = ReadDeclared(module, "OptionalDependencies", module.OptionalDependencies, validateIds: true);
            foreach (var key in ReadDeclared(module, "OwnedValues", module.OwnedValues))
            {
                if (owner.TryGetValue(key, out var first))
                    throw new ComposeException(ComposeError.DuplicateOwnedValue,
                        first == module.Id ? $"Modul „{module.Id}“ deklaruje hodnotu „{key}“ dvakrát." : $"Hodnotu „{key}“ si nárokují dva moduly: „{first}“ a „{module.Id}“ (hodnotu smí vlastnit jen jeden).",
                        module.Id, new[] { key, first });
                owner[key] = module.Id;
            }
        }

        // 3) veřejné rozhraní modulu (odvozené od IOrganismModule, kromě něj) smí implementovat jen jeden modul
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

        // 4) chybějící povinná závislost
        foreach (var module in list)
            foreach (var dep in required[module.Id])
                if (!byId.ContainsKey(dep))
                    throw new ComposeException(ComposeError.MissingRequiredDependency, $"Modul „{module.Id}“ vyžaduje modul „{dep}“, který v sadě chybí.", module.Id, new[] { dep });

        // 5) pořadí výpočtu (Kahn, stabilní podle pořadí předání); hrany tvoří povinné i přítomné volitelné závislosti
        var edges = new Dictionary<string, List<string>>(StringComparer.Ordinal);   // modul -> na čem závisí (jen přítomné)
        foreach (var module in list)
            edges[module.Id] = required[module.Id].Concat(optional[module.Id]).Where(byId.ContainsKey).Distinct(StringComparer.Ordinal).ToList();

        var done = new HashSet<string>(StringComparer.Ordinal);
        var order = new List<IOrganismModule>(list.Count);
        while (order.Count < list.Count)
        {
            var next = list.FirstOrDefault(m => !done.Contains(m.Id) && edges[m.Id].All(done.Contains));
            if (next is null)
            {
                var cycle = FindCycle(list.Where(m => !done.Contains(m.Id)).Select(m => m.Id).ToList(), edges, done);
                throw new ComposeException(ComposeError.DependencyCycle, "Cyklus závislostí modulů: " + string.Join(" → ", cycle) + ".", cycle[0], cycle);
            }
            done.Add(next.Id);
            order.Add(next);
        }
        return new ModuleSet(order.ToArray(), owner);
    }

    static bool IsPublicModuleInterface(Type type) =>
        type != typeof(IOrganismModule) && type.IsVisible && typeof(IOrganismModule).IsAssignableFrom(type);

    static bool IsValidCadence(ModuleCadence cadence) => cadence.Kind switch
    {
        CadenceKind.Event => true,
        CadenceKind.EveryTick or CadenceKind.Seconds or CadenceKind.GameMinute or CadenceKind.GameHourToDay => cadence.IntervalTicks > 0,
        _ => false,
    };

    static bool IsValidId(string? id)
    {
        if (string.IsNullOrEmpty(id) || id[0] < 'a' || id[0] > 'z') return false;
        foreach (var c in id) if (!((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '_')) return false;
        return true;
    }

    static string[] ReadDeclared(IOrganismModule module, string member, IReadOnlyCollection<string>? values, bool validateIds = false)
    {
        if (values is null) throw new ComposeException(ComposeError.InvalidModule, $"Modul „{module.Id}“ vrací null v {member}.", module.Id);
        var items = values.ToArray();
        if (items.Any(string.IsNullOrWhiteSpace)) throw new ComposeException(ComposeError.InvalidModule, $"Modul „{module.Id}“ má v {member} prázdný prvek.", module.Id);
        if (validateIds)
            foreach (var id in items)
                if (!IsValidId(id))
                    throw new ComposeException(ComposeError.InvalidModule, $"Modul „{module.Id}“ má v {member} neplatné Id „{id}“ (povoleno: malá písmena a–z, číslice a „_“, začíná písmenem).", module.Id, new[] { id });
        return items;
    }

    /// <summary>Cyklus mezi nezpracovanými moduly (každý z nich leží na cyklu nebo za ním): jdi po hranách, dokud se nevrátíš; výsledek začíná a končí stejným Id.</summary>
    static List<string> FindCycle(List<string> remaining, Dictionary<string, List<string>> edges, HashSet<string> done)
    {
        var path = new List<string>();
        var position = new Dictionary<string, int>(StringComparer.Ordinal);
        var current = remaining[0];
        while (!position.ContainsKey(current))
        {
            position[current] = path.Count;
            path.Add(current);
            current = edges[current].First(d => !done.Contains(d));   // nezpracovaný modul má vždy nezpracovanou závislost
        }
        var cycle = path.Skip(position[current]).ToList();
        cycle.Add(current);
        return cycle;
    }
}
