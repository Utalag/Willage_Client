namespace Willage.Organism.Psychology;

/// <summary>Směr vývoje faktoru nálady (docs M10: <c>Trend</c>).</summary>
public enum MoodTrend
{
    /// <summary>Beze změny.</summary>
    Stable,
    /// <summary>Zlepšuje se.</summary>
    Improving,
    /// <summary>Zhoršuje se.</summary>
    Worsening,
}

/// <summary>
/// Faktor nálady jedince (docs M10: <c>MoodFactorInstance</c>): aktuální vliv Fᵢ ∈ [−100, +100] a tik poslední změny.
/// Váhu a citlivost dodává profil druhu (<see cref="MoodFactorProfile"/>); <see cref="Trend"/> je dopočítaný.
/// </summary>
public sealed class MoodFactorInstance
{
    /// <summary>Id faktoru nálady.</summary>
    public string FactorId { get; }
    /// <summary>Aktuální vliv faktoru −100…+100.</summary>
    public double Value { get; }
    /// <summary>Předchozí vliv faktoru (pro <see cref="Trend"/>).</summary>
    public double PreviousValue { get; }
    /// <summary>Tik poslední změny.</summary>
    public long Tick { get; }

    /// <summary>Směr vývoje faktoru: zlepšuje se / zhoršuje se / beze změny.</summary>
    public MoodTrend Trend => Value > PreviousValue ? MoodTrend.Improving : Value < PreviousValue ? MoodTrend.Worsening : MoodTrend.Stable;

    /// <summary>Vytvoří a ověří instanci faktoru.</summary>
    /// <param name="factorId">Id faktoru ve formátu snake_case.</param>
    /// <param name="value">Aktuální vliv −100…+100.</param>
    /// <param name="previousValue">Předchozí vliv −100…+100.</param>
    /// <param name="tick">Tik změny (≥ 0).</param>
    public MoodFactorInstance(string factorId, double value, double previousValue, long tick)
    {
        if (!MoodFactorCatalog.IsValidId(factorId))
            throw new ArgumentException($"Neplatný faktor nálady „{factorId}“.", nameof(factorId));
        if (!double.IsFinite(value) || value is < -100 or > 100)
            throw new ArgumentOutOfRangeException(nameof(value), value, "Vliv faktoru musí být −100 až +100.");
        if (!double.IsFinite(previousValue) || previousValue is < -100 or > 100)
            throw new ArgumentOutOfRangeException(nameof(previousValue), previousValue, "Předchozí vliv faktoru musí být −100 až +100.");
        if (tick < 0) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik musí být ≥ 0.");
        FactorId = factorId;
        Value = value;
        PreviousValue = previousValue;
        Tick = tick;
    }
}
