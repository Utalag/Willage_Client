using System.Runtime.InteropServices;

namespace Willage.Sim.Entity;

/// <summary>
/// Registr entit a jejich komponent. Entita je jen <see cref="EntitaId"/> a sada zapojených modulů (komponent ve skladech);
/// žádný objekt se všemi daty a chováním. Id se po zrušení nepoužijí znovu. Není vláknově bezpečný.
/// </summary>
public sealed class RegistrEntit
{
    readonly List<EntitaId> _zive = new();
    readonly Dictionary<int, int> _pozice = new();
    readonly Dictionary<Type, ISklad> _sklady = new();
    readonly List<ISklad> _poradiSkladu = new();
    int _dalsi = 1;

    public int Pocet => _zive.Count;

    /// <summary>Živé entity v pořadí založení; po <see cref="Zrus"/> se pořadí změní (poslední nahradí zrušenou), ale je deterministické.</summary>
    public ReadOnlySpan<EntitaId> Zive => CollectionsMarshal.AsSpan(_zive);

    public EntitaId Zaloz()
    {
        var id = new EntitaId(_dalsi++);
        _pozice[id.Hodnota] = _zive.Count;
        _zive.Add(id);
        return id;
    }

    /// <summary>Zruší entitu a odstraní všechny její komponenty; vrací, zda existovala.</summary>
    public bool Zrus(EntitaId id)
    {
        if (!_pozice.Remove(id.Hodnota, out int i)) return false;
        int posledni = _zive.Count - 1;
        if (i != posledni)
        {
            _zive[i] = _zive[posledni];
            _pozice[_zive[i].Hodnota] = i;
        }
        _zive.RemoveAt(posledni);
        foreach (var s in _poradiSkladu) s.Odeber(id);
        return true;
    }

    public bool Existuje(EntitaId id) => _pozice.ContainsKey(id.Hodnota);

    /// <summary>Sklad komponent typu <typeparamref name="T"/> (založí se při prvním použití).</summary>
    public SkladKomponent<T> Sklad<T>() where T : struct, IKomponenta
    {
        if (_sklady.TryGetValue(typeof(T), out var s)) return (SkladKomponent<T>)s;
        var novy = new SkladKomponent<T>();
        _sklady[typeof(T)] = novy;
        _poradiSkladu.Add(novy);
        return novy;
    }

    /// <summary>Přidá komponentu entitě. Entita musí existovat (jinak <see cref="ArgumentException"/>), duplicita → <see cref="InvalidOperationException"/>.</summary>
    public void Pridej<T>(EntitaId id, in T data) where T : struct, IKomponenta
    {
        if (!Existuje(id)) throw new ArgumentException($"{id} neexistuje", nameof(id));
        Sklad<T>().Pridej(id, data);
    }

    public bool Ma<T>(EntitaId id) where T : struct, IKomponenta =>
        _sklady.TryGetValue(typeof(T), out var s) && s.Ma(id);

    /// <summary>Odkaz na data entity; chybí-li, <see cref="KeyNotFoundException"/>. Neplatný po změně skladu.</summary>
    public ref T Vezmi<T>(EntitaId id) where T : struct, IKomponenta => ref Sklad<T>().Vezmi(id);

    public bool Odeber<T>(EntitaId id) where T : struct, IKomponenta =>
        _sklady.TryGetValue(typeof(T), out var s) && s.Odeber(id);

    /// <summary>Typy komponent (moduly), které entita má, v pořadí založení skladů. Neexistující entita → prázdný seznam.</summary>
    public IReadOnlyList<Type> Komponenty(EntitaId id)
    {
        var typy = new List<Type>();
        foreach (var s in _poradiSkladu) if (s.Ma(id)) typy.Add(s.TypKomponenty);
        return typy;
    }
}
