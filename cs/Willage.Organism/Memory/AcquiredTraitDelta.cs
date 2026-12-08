namespace Willage.Organism.Memory;

/// <summary>
/// Získaná změna osobnostního rysu (<c>pamet.instance</c>, docs M08: <c>AcquiredTraitDelta</c>; viz M10 <c>Acquired</c>).
/// Modul <c>pamet</c> změnu jen drží; součet a ořez na rozsah rysu (<c>Effective = clamp(Innate + Acquired)</c>,
/// Jan t1299u) dělá modul psychiky, který v kódu zatím není.
/// </summary>
public sealed class AcquiredTraitDelta
{
    /// <summary>Id rysu osobnosti.</summary>
    public string TraitId { get; }
    /// <summary>Změna rysu. PRACOVNÍ HODNOTA – nerozhodnuto Janem: rozsah −100…+100 podle škály rysů 0–100 v M10.</summary>
    public double Delta { get; }
    /// <summary>Druh vzpomínky, ze které změna vznikla; null = bez vazby.</summary>
    public string? SourceKind { get; }
    /// <summary>Tik vzniku.</summary>
    public long Tick { get; }

    /// <summary>Vytvoří a ověří získanou změnu rysu.</summary>
    /// <param name="traitId">Id rysu.</param>
    /// <param name="delta">Změna rysu −100…+100.</param>
    /// <param name="tick">Tik vzniku.</param>
    /// <param name="sourceKind">Druh vzpomínky, ze které změna vznikla; null = bez vazby.</param>
    public AcquiredTraitDelta(string traitId, double delta, long tick, string? sourceKind = null)
    {
        if (!MemoryKindCatalog.IsValidId(traitId))
            throw new ArgumentException($"Neplatný rys „{traitId}“.", nameof(traitId));
        if (!double.IsFinite(delta) || delta is < -100 or > 100)
            throw new ArgumentOutOfRangeException(nameof(delta), delta, "Změna rysu musí být −100 až +100.");
        if (tick < 0) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik musí být ≥ 0.");
        if (sourceKind is not null && !MemoryKindCatalog.IsValidId(sourceKind))
            throw new ArgumentException($"Neplatný druh vzpomínky „{sourceKind}“.", nameof(sourceKind));
        TraitId = traitId;
        Delta = delta;
        Tick = tick;
        SourceKind = sourceKind;
    }
}
