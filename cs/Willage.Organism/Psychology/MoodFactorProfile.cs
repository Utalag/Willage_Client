namespace Willage.Organism.Psychology;

/// <summary>
/// Profil faktoru nálady u druhu (docs M10: <c>MoodProfile</c> — váha a citlivost). Objektivní podmínka (hodnota
/// faktoru) je oddělená od subjektivního hodnocení jedince: váha říká, jak je faktor důležitý, citlivost jak moc na něj jedinec reaguje.
/// </summary>
public sealed class MoodFactorProfile
{
    /// <summary>Id faktoru nálady.</summary>
    public string FactorId { get; }
    /// <summary>Váha faktoru Wᵢ (≥ 0).</summary>
    public double Weight { get; }
    /// <summary>Citlivost jedince na faktor Sᵢ (≥ 0).</summary>
    public double Sensitivity { get; }

    /// <summary>Vytvoří a ověří profil faktoru.</summary>
    /// <param name="factorId">Id faktoru ve formátu snake_case.</param>
    /// <param name="weight">Váha faktoru (≥ 0).</param>
    /// <param name="sensitivity">Citlivost na faktor (≥ 0).</param>
    public MoodFactorProfile(string factorId, double weight, double sensitivity)
    {
        if (!MoodFactorCatalog.IsValidId(factorId))
            throw new ArgumentException($"Neplatný faktor nálady „{factorId}“.", nameof(factorId));
        if (!double.IsFinite(weight) || weight < 0)
            throw new ArgumentOutOfRangeException(nameof(weight), weight, "Váha faktoru musí být konečné číslo ≥ 0.");
        if (!double.IsFinite(sensitivity) || sensitivity < 0)
            throw new ArgumentOutOfRangeException(nameof(sensitivity), sensitivity, "Citlivost na faktor musí být konečné číslo ≥ 0.");
        FactorId = factorId;
        Weight = weight;
        Sensitivity = sensitivity;
    }
}
