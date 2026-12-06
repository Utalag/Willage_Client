namespace Willage.Organism.Attributes;

/// <summary>
/// Atributy druhu (definice, sdílená a neměnná): explicitní sada a typické základní hodnoty.
/// </summary>
public sealed class SpeciesAttributes
{
    /// <summary>Sada atributů druhu.</summary>
    public AttributeSet Set { get; }
    /// <summary>Typické základní hodnoty atributů druhu (pro šablony; jedinec může mít jiné).</summary>
    public AttributeBaseline Baseline { get; }

    /// <summary>Vytvoří atributy druhu.</summary>
    public SpeciesAttributes(AttributeSet set, AttributeBaseline baseline)
    {
        ArgumentNullException.ThrowIfNull(set);
        ArgumentNullException.ThrowIfNull(baseline);
        foreach (var id in set.Attributes)
            _ = baseline.Get(id);
        Set = set;
        Baseline = baseline;
    }

    /// <summary>Vytvoří atributy druhu ze sady a slovníku hodnot.</summary>
    public SpeciesAttributes(AttributeSet set, IReadOnlyDictionary<AttributeId, int> baselineValues)
        : this(set, new AttributeBaseline(set, baselineValues)) { }
}