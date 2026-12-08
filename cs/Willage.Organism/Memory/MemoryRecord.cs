using Willage.Organism.Movement;
using Willage.Organism.Perception;

namespace Willage.Organism.Memory;

/// <summary>
/// Záznam vzpomínky (<c>pamet.instance</c>, docs M08: <c>MemoryRecord</c>): co, kdy, <c>SourceEntityId?</c>,
/// vazba na emoci / konflikt a síla vzpomínky. Záznam je neměnný; modul ho při zapomínání nahrazuje kopií se slabší silou.
/// </summary>
public sealed class MemoryRecord
{
    /// <summary>Druh vzpomínky z <see cref="MemoryKindCatalog"/> (nebo vlastní id druhu).</summary>
    public string Kind { get; }
    /// <summary>Čeho se vzpomínka týká (id místa, jedince nebo potravy); null = obecná vzpomínka.</summary>
    public string? SubjectId { get; }
    /// <summary>Kdo vzpomínku způsobil (id jedince); null = bez původce.</summary>
    public string? SourceEntityId { get; }
    /// <summary>Vazba na emoci (id emoce); null = bez vazby.</summary>
    public string? EmotionId { get; }
    /// <summary>Vazba na konflikt (id konfliktu); null = bez vazby.</summary>
    public string? ConflictId { get; }
    /// <summary>Kde se to stalo (paměť míst); null = bez polohy.</summary>
    public MoveTarget? Position { get; }
    /// <summary>Kdy vzpomínka vznikla (tik).</summary>
    public long Tick { get; }
    /// <summary>Síla vzpomínky 0–100.</summary>
    public double Strength { get; }
    /// <summary>Silný zážitek (strach, zranění) — mizí pomalu (Jan, t1299u).</summary>
    public bool IsStrong { get; }

    /// <summary>Vytvoří a ověří záznam vzpomínky.</summary>
    /// <param name="kind">Druh vzpomínky.</param>
    /// <param name="tick">Tik vzniku.</param>
    /// <param name="strength">Síla vzpomínky 0–100.</param>
    /// <param name="subjectId">Čeho se týká; null = obecná.</param>
    /// <param name="sourceEntityId">Kdo ji způsobil; null = bez původce.</param>
    /// <param name="emotionId">Vazba na emoci; null = bez vazby.</param>
    /// <param name="conflictId">Vazba na konflikt; null = bez vazby.</param>
    /// <param name="position">Poloha (paměť míst); null = bez polohy.</param>
    /// <param name="isStrong">Silný zážitek (strach, zranění).</param>
    public MemoryRecord(
        string kind,
        long tick,
        double strength,
        string? subjectId = null,
        string? sourceEntityId = null,
        string? emotionId = null,
        string? conflictId = null,
        MoveTarget? position = null,
        bool isStrong = false)
    {
        if (!MemoryKindCatalog.IsValidId(kind))
            throw new ArgumentException($"Neplatný druh vzpomínky „{kind}“.", nameof(kind));
        if (tick < 0) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik musí být ≥ 0.");
        if (!double.IsFinite(strength) || strength is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(strength), strength, "Síla vzpomínky musí být 0–100.");
        ValidateOptionalId(subjectId, nameof(subjectId), "předmět");
        ValidateOptionalId(sourceEntityId, nameof(sourceEntityId), "původce");
        ValidateOptionalId(emotionId, nameof(emotionId), "emoce");
        ValidateOptionalId(conflictId, nameof(conflictId), "konflikt");
        if (position is { } p && (!double.IsFinite(p.X) || !double.IsFinite(p.Z)))
            throw new ArgumentOutOfRangeException(nameof(position), position, "Poloha musí být konečné číslo.");

        Kind = kind;
        Tick = tick;
        Strength = strength;
        SubjectId = subjectId;
        SourceEntityId = sourceEntityId;
        EmotionId = emotionId;
        ConflictId = conflictId;
        Position = position;
        IsStrong = isStrong;
    }

    MemoryRecord(MemoryRecord source, double strength, long tick, bool isStrong, MoveTarget? position)
    {
        Kind = source.Kind;
        SubjectId = source.SubjectId;
        SourceEntityId = source.SourceEntityId;
        EmotionId = source.EmotionId;
        ConflictId = source.ConflictId;
        Position = position;
        Tick = tick;
        Strength = strength;
        IsStrong = isStrong;
    }

    /// <summary>Kopie se zadanou silou (zapomínání); ostatní pole zůstávají.</summary>
    /// <param name="strength">Nová síla 0–100.</param>
    public MemoryRecord WithStrength(double strength) => new(this, strength, Tick, IsStrong, Position);

    /// <summary>Sloučí opakování stejného klíče: nové údaje z <paramref name="fresh"/>, poloha a příznak silného zážitku se slučují.</summary>
    /// <param name="existing">Původní záznam.</param>
    /// <param name="fresh">Nový výskyt téhož klíče.</param>
    /// <param name="strength">Výsledná síla 0–100.</param>
    internal static MemoryRecord Merge(MemoryRecord existing, MemoryRecord fresh, double strength)
    {
        ArgumentNullException.ThrowIfNull(existing);
        ArgumentNullException.ThrowIfNull(fresh);
        return new MemoryRecord(fresh.Kind, fresh.Tick, strength, fresh.SubjectId, fresh.SourceEntityId,
            fresh.EmotionId, fresh.ConflictId, fresh.Position ?? existing.Position, existing.IsStrong || fresh.IsStrong);
    }

    /// <summary>Stejný klíč vzpomínky (druh, předmět, původce)?</summary>
    /// <param name="other">Druhá vzpomínka.</param>
    public bool SameKey(MemoryRecord other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return string.Equals(Kind, other.Kind, StringComparison.Ordinal)
            && string.Equals(SubjectId, other.SubjectId, StringComparison.Ordinal)
            && string.Equals(SourceEntityId, other.SourceEntityId, StringComparison.Ordinal);
    }

    /// <summary>Platí záznam pro dotaz (druh, předmět, původce)? Null v dotazu = libovolná hodnota.</summary>
    /// <param name="kind">Druh dotazu.</param>
    /// <param name="subjectId">Předmět dotazu; null = libovolný.</param>
    /// <param name="sourceEntityId">Původce dotazu; null = libovolný.</param>
    public bool Matches(string kind, string? subjectId, string? sourceEntityId)
    {
        if (!string.Equals(Kind, kind, StringComparison.Ordinal)) return false;
        if (subjectId is not null && !string.Equals(SubjectId, subjectId, StringComparison.Ordinal)) return false;
        if (sourceEntityId is not null && !string.Equals(SourceEntityId, sourceEntityId, StringComparison.Ordinal)) return false;
        return true;
    }

    static void ValidateOptionalId(string? id, string paramName, string what)
    {
        if (id is null) return;
        if (!PerceptionModule.IsValidListTargetId(id))
            throw new ArgumentException($"Neplatné id ({what}) „{id}“.", paramName);
    }
}
