using System.Collections;

namespace Willage.Organism;

/// <summary>
/// Sada modulů jedné entity: každý modul je jeden záznam s vlastním rozhraním. Vzniká jen přes
/// <see cref="OrganismFacade.Compose"/>, tedy vždy ověřená. <see cref="Modules"/> jsou v pořadí výpočtu
/// odvozeném ze závislostí (závislosti dřív; při shodě pořadí, v jakém byly moduly předány).
/// </summary>
public sealed class ModuleSet : IReadOnlyCollection<IOrganismModule>
{
    readonly IOrganismModule[] _poradi;
    readonly Dictionary<string, IOrganismModule> _poId;
    readonly Dictionary<string, string> _vlastnik;

    ModuleSet(IOrganismModule[] poradi, Dictionary<string, string> vlastnik)
    {
        _poradi = poradi;
        _poId = poradi.ToDictionary(m => m.Id, StringComparer.Ordinal);
        _vlastnik = vlastnik;
    }

    /// <summary>Moduly v pořadí výpočtu.</summary>
    public IReadOnlyList<IOrganismModule> Modules => _poradi;
    public int Count => _poradi.Length;

    public bool Contains(string id) => _poId.ContainsKey(id);
    public bool TryGet(string id, out IOrganismModule? modul) => _poId.TryGetValue(id, out modul);

    /// <summary>Modul podle Id, jinak <see cref="KeyNotFoundException"/>.</summary>
    public IOrganismModule Get(string id) => _poId.TryGetValue(id, out var m) ? m : throw new KeyNotFoundException($"Modul „{id}“ v sadě není.");

    /// <summary>Modul s daným veřejným rozhraním (např. <c>IPotreby</c>); null, pokud ho žádný modul neimplementuje. Implementuje-li ho víc modulů, je to chyba.</summary>
    public T? Find<T>() where T : class
    {
        T? nalez = null;
        foreach (var m in _poradi)
            if (m is T t)
            {
                if (nalez != null) throw new InvalidOperationException($"Rozhraní {typeof(T).Name} implementuje víc modulů.");
                nalez = t;
            }
        return nalez;
    }

    /// <summary>Modul s daným rozhraním; chybí-li, <see cref="InvalidOperationException"/> (pro volitelný modul použij <see cref="Find{T}"/>).</summary>
    public T Get<T>() where T : class => Find<T>() ?? throw new InvalidOperationException($"Žádný modul v sadě neimplementuje {typeof(T).Name}.");

    /// <summary>Id modulu, který vlastní hodnotu; null, pokud ji v sadě nikdo nevlastní.</summary>
    public string? OwnerOf(string valueKey) => _vlastnik.TryGetValue(valueKey, out var id) ? id : null;

    public IEnumerator<IOrganismModule> GetEnumerator() => ((IEnumerable<IOrganismModule>)_poradi).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>Ověří a seřadí moduly; selže hned při první chybě (pořadí kontrol: neplatný modul, duplicitní Id, duplicitní vlastník hodnoty, chybějící povinná závislost, cyklus).</summary>
    internal static ModuleSet Build(IEnumerable<IOrganismModule> moduly)
    {
        var seznam = moduly.ToList();

        // 1) platnost a duplicitní Id
        var poId = new Dictionary<string, IOrganismModule>(StringComparer.Ordinal);
        foreach (var m in seznam)
        {
            if (m is null) throw new ComposeException(ComposeError.InvalidModule, "Sada modulů obsahuje null.");
            var id = m.Id;
            if (!PlatneId(id)) throw new ComposeException(ComposeError.InvalidModule, $"Neplatné Id modulu „{id}“ (povoleno: malá písmena a–z, číslice a „_“, začíná písmenem).", id);
            if (poId.ContainsKey(id)) throw new ComposeException(ComposeError.DuplicateModuleId, $"Modul „{id}“ je v sadě dvakrát.", id, new[] { id });
            poId[id] = m;
        }

        // 2) deklarace závislostí a hodnot (jedno čtení, bez null / prázdných prvků)
        var povinne = new Dictionary<string, string[]>(StringComparer.Ordinal);
        var volitelne = new Dictionary<string, string[]>(StringComparer.Ordinal);
        var vlastnik = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var m in seznam)
        {
            povinne[m.Id] = Vycti(m, "RequiredDependencies", m.RequiredDependencies);
            volitelne[m.Id] = Vycti(m, "OptionalDependencies", m.OptionalDependencies);
            foreach (var klic in Vycti(m, "OwnedValues", m.OwnedValues))
            {
                if (vlastnik.TryGetValue(klic, out var prvni))
                    throw new ComposeException(ComposeError.DuplicateOwnedValue,
                        prvni == m.Id ? $"Modul „{m.Id}“ deklaruje hodnotu „{klic}“ dvakrát." : $"Hodnotu „{klic}“ si nárokují dva moduly: „{prvni}“ a „{m.Id}“ (hodnotu smí vlastnit jen jeden).",
                        m.Id, new[] { klic, prvni });
                vlastnik[klic] = m.Id;
            }
        }

        // 3) chybějící povinná závislost
        foreach (var m in seznam)
            foreach (var d in povinne[m.Id])
                if (!poId.ContainsKey(d))
                    throw new ComposeException(ComposeError.MissingRequiredDependency, $"Modul „{m.Id}“ vyžaduje modul „{d}“, který v sadě chybí.", m.Id, new[] { d });

        // 4) pořadí výpočtu (Kahn, stabilní podle pořadí předání); hrany tvoří povinné i přítomné volitelné závislosti
        var hrany = new Dictionary<string, List<string>>(StringComparer.Ordinal);   // modul -> na čem závisí (jen přítomné)
        foreach (var m in seznam)
            hrany[m.Id] = povinne[m.Id].Concat(volitelne[m.Id]).Where(poId.ContainsKey).Distinct(StringComparer.Ordinal).ToList();

        var hotovo = new HashSet<string>(StringComparer.Ordinal);
        var poradi = new List<IOrganismModule>(seznam.Count);
        while (poradi.Count < seznam.Count)
        {
            var dalsi = seznam.FirstOrDefault(m => !hotovo.Contains(m.Id) && hrany[m.Id].All(hotovo.Contains));
            if (dalsi is null)
            {
                var cyklus = NajdiCyklus(seznam.Where(m => !hotovo.Contains(m.Id)).Select(m => m.Id).ToList(), hrany, hotovo);
                throw new ComposeException(ComposeError.DependencyCycle, "Cyklus závislostí modulů: " + string.Join(" → ", cyklus) + ".", cyklus[0], cyklus);
            }
            hotovo.Add(dalsi.Id);
            poradi.Add(dalsi);
        }
        return new ModuleSet(poradi.ToArray(), vlastnik);
    }

    static bool PlatneId(string? id)
    {
        if (string.IsNullOrEmpty(id) || id[0] < 'a' || id[0] > 'z') return false;
        foreach (var c in id) if (!((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '_')) return false;
        return true;
    }

    static string[] Vycti(IOrganismModule m, string co, IReadOnlyCollection<string>? hodnoty)
    {
        if (hodnoty is null) throw new ComposeException(ComposeError.InvalidModule, $"Modul „{m.Id}“ vrací null v {co}.", m.Id);
        var pole = hodnoty.ToArray();
        if (pole.Any(string.IsNullOrWhiteSpace)) throw new ComposeException(ComposeError.InvalidModule, $"Modul „{m.Id}“ má v {co} prázdný prvek.", m.Id);
        return pole;
    }

    /// <summary>Cyklus mezi nezpracovanými moduly (každý z nich leží na cyklu nebo za ním): jdi po hranách, dokud se nevrátíš; výsledek začíná a končí stejným Id.</summary>
    static List<string> NajdiCyklus(List<string> zbyvajici, Dictionary<string, List<string>> hrany, HashSet<string> hotovo)
    {
        var cesta = new List<string>();
        var pozice = new Dictionary<string, int>(StringComparer.Ordinal);
        var aktualni = zbyvajici[0];
        while (!pozice.ContainsKey(aktualni))
        {
            pozice[aktualni] = cesta.Count;
            cesta.Add(aktualni);
            aktualni = hrany[aktualni].First(d => !hotovo.Contains(d));   // nezpracovaný modul má vždy nezpracovanou závislost
        }
        var cyklus = cesta.Skip(pozice[aktualni]).ToList();
        cyklus.Add(aktualni);
        return cyklus;
    }
}
