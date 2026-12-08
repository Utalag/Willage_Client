using Willage.Organism.Perception;

namespace Willage.Organism.Psychology;

/// <summary>
/// Emoce jedince (docs M10: <c>EmotionalState</c>): kategorie, volitelně id emoce z katalogu, síla 0–100,
/// zbývající doba trvání v herních hodinách, spouštěč a volitelně původce. Emoce vznikají z událostí.
/// </summary>
public sealed class EmotionalState
{
    /// <summary>Kategorie emoce.</summary>
    public EmotionCategory Category { get; }
    /// <summary>Id emoce z <see cref="EmotionCatalog"/>; null = jen kategorie.</summary>
    public string? EmotionId { get; }
    /// <summary>Síla emoce 0–100.</summary>
    public double Intensity { get; }
    /// <summary>Zbývající doba trvání v herních hodinách.</summary>
    public double DurationGameHours { get; }
    /// <summary>Spouštěč (událost) ve formátu snake_case.</summary>
    public string Trigger { get; }
    /// <summary>Id jedince, který emoci vyvolal; null = bez původce.</summary>
    public string? SourceEntityId { get; }
    /// <summary>Tik posledního záznamu emoce.</summary>
    public long Tick { get; }

    /// <summary>Vytvoří a ověří emoci.</summary>
    /// <param name="category">Kategorie emoce.</param>
    /// <param name="intensity">Síla 0–100.</param>
    /// <param name="durationGameHours">Doba trvání v herních hodinách (&gt; 0).</param>
    /// <param name="trigger">Spouštěč ve formátu snake_case.</param>
    /// <param name="tick">Tik záznamu (≥ 0).</param>
    /// <param name="sourceEntityId">Id původce; null = bez původce.</param>
    /// <param name="emotionId">Id emoce z katalogu; null = jen kategorie.</param>
    public EmotionalState(EmotionCategory category, double intensity, double durationGameHours, string trigger, long tick, string? sourceEntityId = null, string? emotionId = null)
    {
        if (!Enum.IsDefined(category))
            throw new ArgumentOutOfRangeException(nameof(category), category, "Neznámá kategorie emoce.");
        if (!double.IsFinite(intensity) || intensity is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(intensity), intensity, "Síla emoce musí být 0–100.");
        if (!double.IsFinite(durationGameHours) || durationGameHours <= 0)
            throw new ArgumentOutOfRangeException(nameof(durationGameHours), durationGameHours, "Doba trvání emoce musí být kladná.");
        if (!EmotionCatalog.IsValidId(trigger))
            throw new ArgumentException($"Neplatný spouštěč emoce „{trigger}“.", nameof(trigger));
        // id jedince: snake_case nebo instance s pomlčkou (stejné pravidlo jako u vzpomínek v M08)
        if (sourceEntityId is not null && !PerceptionModule.IsValidListTargetId(sourceEntityId))
            throw new ArgumentException($"Neplatný původce emoce „{sourceEntityId}“.", nameof(sourceEntityId));
        if (emotionId is not null && !EmotionCatalog.IsValidId(emotionId))
            throw new ArgumentException($"Neplatné id emoce „{emotionId}“.", nameof(emotionId));
        if (tick < 0) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik musí být ≥ 0.");
        Category = category;
        Intensity = intensity;
        DurationGameHours = durationGameHours;
        Trigger = trigger;
        SourceEntityId = sourceEntityId;
        EmotionId = emotionId;
        Tick = tick;
    }

    /// <summary>Stejná emoce vůči stejnému původci (sčítání a prodlužování podle docs M10).</summary>
    /// <param name="other">Porovnávaná emoce.</param>
    public bool SameKey(EmotionalState other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return Category == other.Category
            && string.Equals(EmotionId, other.EmotionId, StringComparison.Ordinal)
            && string.Equals(SourceEntityId, other.SourceEntityId, StringComparison.Ordinal);
    }

    /// <summary>Kopie emoce s novou silou a dobou trvání (po sčítání nebo úbytku).</summary>
    /// <param name="intensity">Nová síla 0–100.</param>
    /// <param name="durationGameHours">Nová zbývající doba trvání.</param>
    /// <param name="tick">Tik změny.</param>
    /// <param name="trigger">Nový spouštěč; null = původní.</param>
    public EmotionalState With(double intensity, double durationGameHours, long tick, string? trigger = null)
        => new(Category, intensity, durationGameHours, trigger ?? Trigger, tick, SourceEntityId, EmotionId);
}
