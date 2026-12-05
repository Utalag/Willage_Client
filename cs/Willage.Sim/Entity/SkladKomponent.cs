namespace Willage.Sim.Entity;

/// <summary>
/// Typované úložiště komponent jednoho modulu po entitách (řídká množina: hustá pole dat a id, odebrání přesunem posledního).
/// <see cref="Vezmi"/>, <see cref="Entity"/> a <see cref="Data"/> jsou platné jen do příštího <see cref="Pridej"/> / <see cref="Nastav"/> / <see cref="Odeber"/>;
/// po změně skladu je nedržet. Není vláknově bezpečný.
/// </summary>
public sealed class SkladKomponent<T> : ISklad where T : struct, IKomponenta
{
    readonly Dictionary<int, int> _index = new();
    EntitaId[] _entity = new EntitaId[16];
    T[] _data = new T[16];
    int _pocet;

    public int Pocet => _pocet;

    Type ISklad.TypKomponenty => typeof(T);

    public bool Ma(EntitaId id) => _index.ContainsKey(id.Hodnota);

    /// <summary>Odkaz na data entity (změna se propíše do skladu). Chybí-li komponenta, vyhodí <see cref="KeyNotFoundException"/>.</summary>
    public ref T Vezmi(EntitaId id)
    {
        if (!_index.TryGetValue(id.Hodnota, out int i)) throw new KeyNotFoundException($"{id} nemá komponentu {typeof(T).Name}");
        return ref _data[i];
    }

    /// <summary>Odkaz na data entity jedním vyhledáním; když komponenta chybí, <paramref name="nalezeno"/> je <c>false</c> a odkaz se nesmí číst.</summary>
    public ref T ZkusVezmi(EntitaId id, out bool nalezeno)
    {
        if (_index.TryGetValue(id.Hodnota, out int i))
        {
            nalezeno = true;
            return ref _data[i];
        }
        nalezeno = false;
        return ref System.Runtime.CompilerServices.Unsafe.NullRef<T>();
    }

    public bool Zkus(EntitaId id, out T data)
    {
        if (_index.TryGetValue(id.Hodnota, out int i)) { data = _data[i]; return true; }
        data = default;
        return false;
    }

    /// <summary>Přidá komponentu. Entita ji už má → <see cref="InvalidOperationException"/>.</summary>
    public void Pridej(EntitaId id, in T data)
    {
        if (_index.ContainsKey(id.Hodnota)) throw new InvalidOperationException($"{id} už má komponentu {typeof(T).Name}");
        Vloz(id, data);
    }

    /// <summary>Přidá komponentu, nebo přepíše stávající.</summary>
    public void Nastav(EntitaId id, in T data)
    {
        if (_index.TryGetValue(id.Hodnota, out int i)) _data[i] = data;
        else Vloz(id, data);
    }

    /// <summary>Odebere komponentu; vrací, zda existovala.</summary>
    public bool Odeber(EntitaId id)
    {
        if (!_index.Remove(id.Hodnota, out int i)) return false;
        int posledni = --_pocet;
        if (i != posledni)
        {
            _entity[i] = _entity[posledni];
            _data[i] = _data[posledni];
            _index[_entity[i].Hodnota] = i;
        }
        _entity[posledni] = default;
        _data[posledni] = default;
        return true;
    }

    /// <summary>Entity souběžně s <see cref="Data"/> (stejný index = stejná entita).</summary>
    public ReadOnlySpan<EntitaId> Entity => new(_entity, 0, _pocet);

    public Span<T> Data => new(_data, 0, _pocet);

    void Vloz(EntitaId id, in T data)
    {
        if (!id.JePlatne) throw new ArgumentException("neplatné id entity", nameof(id));
        if (_pocet == _data.Length)
        {
            Array.Resize(ref _data, _pocet * 2);
            Array.Resize(ref _entity, _pocet * 2);
        }
        _entity[_pocet] = id;
        _data[_pocet] = data;
        _index[id.Hodnota] = _pocet++;
    }
}
