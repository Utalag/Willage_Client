namespace Willage.Organism.Attributes;

/// <summary>Výchozí / základní hodnoty atributů v sadě druhu nebo jedince (celá čísla).</summary>
public sealed class AttributeBaseline
{
    readonly Dictionary<AttributeId, int> _values;

    /// <summary>Vytvoří a ověří baseline pro danou sadu atributů.</summary>
    public AttributeBaseline(AttributeSet set, IReadOnlyDictionary<AttributeId, int> values)
    {
        ArgumentNullException.ThrowIfNull(set);
        ArgumentNullException.ThrowIfNull(values);
        _values = new Dictionary<AttributeId, int>();
        foreach (var id in set.Attributes)
        {
            if (!values.TryGetValue(id, out var degree))
                throw new ArgumentException($"Chybí hodnota atributu „{id}“.", nameof(values));
            AttributeBonusTable.ValidateDegree(degree, id);
            _values[id] = degree;
        }
        foreach (var kv in values)
            if (!set.Contains(kv.Key))
                throw new ArgumentException($"Atribut „{kv.Key}“ není v sadě druhu.", nameof(values));
    }

    /// <summary>Základní stupeň atributu.</summary>
    public int Get(AttributeId id) => _values.TryGetValue(id, out var v) ? v : throw new ArgumentOutOfRangeException(nameof(id), id, $"Atribut „{id}“ není v baseline.");

    /// <summary>Ověří, že baseline neobsahuje atributy mimo sadu a má hodnoty pro celou sadu.</summary>
    public void EnsureCompatibleWith(AttributeSet set)
    {
        ArgumentNullException.ThrowIfNull(set);
        foreach (var id in _values.Keys)
        {
            if (!set.Contains(id))
                throw new ArgumentException($"Atribut „{id}“ není v sadě druhu.", nameof(set));
        }

        foreach (var id in set.Attributes)
            _ = Get(id);
    }

    /// <summary>Klíče a hodnoty (jen atributy v sadě).</summary>
    internal IReadOnlyDictionary<AttributeId, int> Values => _values;
}