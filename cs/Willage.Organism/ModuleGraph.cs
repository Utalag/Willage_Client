namespace Willage.Organism;

/// <summary>Výsledek ověření grafu modulů: deklarace v pořadí výpočtu a vlastník každé hodnoty.</summary>
/// <param name="Order">Deklarace v pořadí výpočtu (závislosti dřív; při shodě pořadí předání).</param>
/// <param name="Owners">Klíč hodnoty → Id vlastnícího modulu.</param>
internal sealed record ModuleGraphResult(IReadOnlyList<ModuleDescriptor> Order, IReadOnlyDictionary<string, string> Owners);

/// <summary>
/// Ověření deklarací modulů (bez instancí): jediné místo pravidel pro <see cref="OrganismFacade.Compose"/>
/// i pro načtení druhu (<see cref="OrganismDefinition.Load"/>), takže oba selžou stejně a hned.
/// </summary>
internal static class ModuleGraph
{
    /// <summary>
    /// Ověří a seřadí deklarace; selže hned při první chybě. Pořadí kontrol: neplatné Id / kadence, duplicitní Id,
    /// chybějící <c>identita</c>, prázdné nebo neplatné prvky deklarací, duplicitní vlastník hodnoty, chybějící povinná závislost, cyklus.
    /// </summary>
    internal static ModuleGraphResult Validate(IReadOnlyList<ModuleDescriptor> descriptors)
    {
        // 1) platnost Id, kadence a duplicitní Id
        var byId = new Dictionary<string, ModuleDescriptor>(StringComparer.Ordinal);
        foreach (var d in descriptors)
        {
            if (d is null) throw new ComposeException(ComposeError.InvalidModule, "Sada modulů obsahuje null.");
            if (!IsValidId(d.Id)) throw new ComposeException(ComposeError.InvalidModule, $"Neplatné Id modulu „{d.Id}“ (povoleno: malá písmena a–z, číslice a „_“, začíná písmenem).", d.Id);
            if (!IsValidCadence(d.Cadence))
                throw new ComposeException(ComposeError.InvalidModule, $"Modul „{d.Id}“ má neplatnou kadenci ({d.Cadence.Kind}, interval {d.Cadence.IntervalTicks}).", d.Id);
            if (byId.ContainsKey(d.Id)) throw new ComposeException(ComposeError.DuplicateModuleId, $"Modul „{d.Id}“ je v sadě dvakrát.", d.Id, new[] { d.Id });
            byId[d.Id] = d;
        }

        // 2) identita a atributy jsou povinné pro každou entitu
        if (!byId.ContainsKey(ModuleIds.Identity))
            throw new ComposeException(ComposeError.MissingIdentity, $"Entita nemá povinný modul „{ModuleIds.Identity}“.", ModuleIds.Identity);
        if (!byId.ContainsKey(ModuleIds.Attributes))
            throw new ComposeException(ComposeError.MissingAttributes, $"Entita nemá povinný modul „{ModuleIds.Attributes}“.", ModuleIds.Attributes);

        // 3) deklarace závislostí a hodnot (bez null / prázdných / neplatných Id)
        var required = new Dictionary<string, string[]>(StringComparer.Ordinal);
        var optional = new Dictionary<string, string[]>(StringComparer.Ordinal);
        var owners = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var d in descriptors)
        {
            required[d.Id] = ReadDeclared(d, "RequiredDependencies", d.RequiredDependencies, validateIds: true);
            optional[d.Id] = ReadDeclared(d, "OptionalDependencies", d.OptionalDependencies, validateIds: true);
            foreach (var key in ReadDeclared(d, "OwnedValues", d.OwnedValues))
            {
                if (owners.TryGetValue(key, out var first))
                    throw new ComposeException(ComposeError.DuplicateOwnedValue,
                        first == d.Id ? $"Modul „{d.Id}“ deklaruje hodnotu „{key}“ dvakrát." : $"Hodnotu „{key}“ si nárokují dva moduly: „{first}“ a „{d.Id}“ (hodnotu smí vlastnit jen jeden).",
                        d.Id, new[] { key, first });
                owners[key] = d.Id;
            }
        }

        // 4) chybějící povinná závislost
        foreach (var d in descriptors)
            foreach (var dep in required[d.Id])
                if (!byId.ContainsKey(dep))
                    throw new ComposeException(ComposeError.MissingRequiredDependency, $"Modul „{d.Id}“ vyžaduje modul „{dep}“, který v sadě chybí.", d.Id, new[] { dep });

        // 5) pořadí výpočtu (Kahn, stabilní podle pořadí předání); hrany tvoří povinné i přítomné volitelné závislosti
        var edges = new Dictionary<string, List<string>>(StringComparer.Ordinal);   // modul -> na čem závisí (jen přítomné)
        foreach (var d in descriptors)
            edges[d.Id] = required[d.Id].Concat(optional[d.Id]).Where(byId.ContainsKey).Distinct(StringComparer.Ordinal).ToList();

        var done = new HashSet<string>(StringComparer.Ordinal);
        var order = new List<ModuleDescriptor>(descriptors.Count);
        while (order.Count < descriptors.Count)
        {
            var next = descriptors.FirstOrDefault(d => !done.Contains(d.Id) && edges[d.Id].All(done.Contains));
            if (next is null)
            {
                var cycle = FindCycle(descriptors.Where(d => !done.Contains(d.Id)).Select(d => d.Id).ToList(), edges, done);
                throw new ComposeException(ComposeError.DependencyCycle, "Cyklus závislostí modulů: " + string.Join(" → ", cycle) + ".", cycle[0], cycle);
            }
            done.Add(next.Id);
            order.Add(next);
        }
        return new ModuleGraphResult(order, owners);
    }

    /// <summary>Platné Id modulu, závislosti nebo druhu: malá písmena a–z, číslice a „_“, začíná písmenem.</summary>
    internal static bool IsValidId(string? id)
    {
        if (string.IsNullOrEmpty(id) || id[0] < 'a' || id[0] > 'z') return false;
        foreach (var c in id) if (!((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '_')) return false;
        return true;
    }

    static bool IsValidCadence(ModuleCadence cadence) => cadence.Kind switch
    {
        CadenceKind.Event => true,
        CadenceKind.EveryTick or CadenceKind.Seconds or CadenceKind.GameHourToDay or CadenceKind.Slow => cadence.IntervalTicks > 0,
        _ => false,
    };

    static string[] ReadDeclared(ModuleDescriptor d, string member, IReadOnlyCollection<string>? values, bool validateIds = false)
    {
        if (values is null) throw new ComposeException(ComposeError.InvalidModule, $"Modul „{d.Id}“ vrací null v {member}.", d.Id);
        var items = values.ToArray();
        if (items.Any(string.IsNullOrWhiteSpace)) throw new ComposeException(ComposeError.InvalidModule, $"Modul „{d.Id}“ má v {member} prázdný prvek.", d.Id);
        if (validateIds)
            foreach (var id in items)
                if (!IsValidId(id))
                    throw new ComposeException(ComposeError.InvalidModule, $"Modul „{d.Id}“ má v {member} neplatné Id „{id}“ (povoleno: malá písmena a–z, číslice a „_“, začíná písmenem).", d.Id, new[] { id });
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
