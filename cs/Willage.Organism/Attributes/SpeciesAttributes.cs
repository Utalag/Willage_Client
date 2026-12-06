namespace Willage.Organism.Attributes;

/// <summary>
/// Atributy druhu (definice, sdílená a neměnná): explicitní sada a typické základní hodnoty.
/// </summary>
public sealed class SpeciesAttributes
{
    /// <summary>Provizorní horní mez vytrvalosti (stejně jako atributy 1–32).</summary>
    public const int MaxEndurance = 32;

    /// <summary>Sada atributů druhu.</summary>
    public AttributeSet Set { get; }
    /// <summary>Typické základní hodnoty atributů druhu (pro šablony; jedinec může mít jiné).</summary>
    public AttributeBaseline Baseline { get; }
    /// <summary>Volitelná vytrvalost druhu (zvířata z DrD); humanoidi null → odolnost jedince.</summary>
    public int? Endurance { get; }

    /// <summary>Vytvoří atributy druhu.</summary>
    public SpeciesAttributes(AttributeSet set, AttributeBaseline baseline, int? endurance = null)
    {
        ArgumentNullException.ThrowIfNull(set);
        ArgumentNullException.ThrowIfNull(baseline);
        foreach (var id in set.Attributes)
            _ = baseline.Get(id);
        ValidateEndurance(endurance);
        Set = set;
        Baseline = baseline;
        Endurance = endurance;
    }

    /// <summary>Vytvoří atributy druhu ze sady a slovníku hodnot.</summary>
    public SpeciesAttributes(AttributeSet set, IReadOnlyDictionary<AttributeId, int> baselineValues, int? endurance = null)
        : this(set, new AttributeBaseline(set, baselineValues), endurance) { }

    static void ValidateEndurance(int? endurance)
    {
        if (endurance is null) return;
        if (endurance is < 1 or > MaxEndurance)
            throw new ArgumentOutOfRangeException(nameof(endurance), endurance,
                $"Vytrvalost musí být 1–{MaxEndurance} (33–40 zatím zakázáno, provizorium).");
    }
}