namespace Willage.Organism.Psychology;

/// <summary>
/// Pravidla nálady: cílová nálada, přibližování v čase, stres a dopočítaný štítek.
/// Vzorec <c>M_target = Σ(Fᵢ·Wᵢ·Sᵢ) / Σ(Wᵢ·Sᵢ)</c> a dynamika <c>M_{t+Δt} = M_t + (M_target − M_t)·(1 − e^{−k·Δt})</c>
/// jsou z docs M10; prahy štítků a výpočet stresu jsou pracovní.
/// </summary>
public static class MoodRules
{
    /// <summary>Práh stresu pro štítek <see cref="MoodType.Stressed"/>. PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public const double StressedThreshold = 80.0;
    /// <summary>Práh stresu pro štítek <see cref="MoodType.Tense"/>. PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public const double TenseThreshold = 50.0;
    /// <summary>Práh štěstí pro štítek <see cref="MoodType.Depressed"/>. PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public const double DepressedThreshold = -60.0;
    /// <summary>Práh štěstí pro štítek <see cref="MoodType.Sad"/>. PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public const double SadThreshold = -25.0;
    /// <summary>Práh štěstí pro štítek <see cref="MoodType.Apathetic"/>. PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public const double ApatheticThreshold = -10.0;
    /// <summary>Práh štěstí pro štítek <see cref="MoodType.Excited"/>. PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public const double ExcitedThreshold = 60.0;
    /// <summary>Práh štěstí pro štítek <see cref="MoodType.Happy"/>. PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public const double HappyThreshold = 25.0;

    /// <summary>Cílová nálada: vážený průměr vlivů faktorů; bez faktorů s kladnou váhou je 0. Výsledek −100…+100.</summary>
    /// <param name="factors">Dvojice (vliv Fᵢ, váha Wᵢ, citlivost Sᵢ).</param>
    public static double GetTarget(IEnumerable<(double Value, double Weight, double Sensitivity)> factors)
    {
        ArgumentNullException.ThrowIfNull(factors);
        var numerator = 0.0;
        var denominator = 0.0;
        foreach (var (value, weight, sensitivity) in factors)
        {
            var w = weight * sensitivity;
            numerator += value * w;
            denominator += w;
        }
        return denominator > 0 ? Math.Clamp(numerator / denominator, -100.0, 100.0) : 0.0;
    }

    /// <summary>Exponenciální přiblížení hodnoty k cíli za zadaný počet herních hodin.</summary>
    /// <param name="current">Současná hodnota.</param>
    /// <param name="target">Cílová hodnota.</param>
    /// <param name="ratePerGameHour">Konstanta k (≥ 0).</param>
    /// <param name="gameHours">Uplynulé herní hodiny (≥ 0).</param>
    public static double Approach(double current, double target, double ratePerGameHour, double gameHours)
    {
        if (gameHours <= 0 || ratePerGameHour <= 0) return current;
        return current + (target - current) * (1.0 - Math.Exp(-ratePerGameHour * gameHours));
    }

    /// <summary>
    /// Cílový stres 0–100: záporná cílová nálada a síla strachu. PRACOVNÍ HODNOTA – nerozhodnuto Janem
    /// (docs M10 uvádějí <c>Stres</c> jako složku MoodState, ale ne jeho výpočet).
    /// </summary>
    /// <param name="species">Definice emocí a nálady druhu.</param>
    /// <param name="moodTarget">Cílová nálada −100…+100.</param>
    /// <param name="fearIntensity">Součet síly emocí kategorie strach, ořezaný na 0–100.</param>
    public static double GetStressTarget(SpeciesEmotions species, double moodTarget, double fearIntensity)
    {
        ArgumentNullException.ThrowIfNull(species);
        var negative = Math.Max(0.0, -moodTarget);
        return Math.Clamp(negative * species.StressFromNegativeMood + Math.Clamp(fearIntensity, 0.0, 100.0) * species.StressFromFear, 0.0, 100.0);
    }

    /// <summary>Dopočítaný štítek nálady z prahů nad štěstím a stresem (docs M10: <c>MoodType</c> je jen štítek).</summary>
    /// <param name="happiness">Štěstí −100…+100.</param>
    /// <param name="stress">Stres 0–100.</param>
    public static MoodType GetMoodType(double happiness, double stress)
    {
        if (stress >= StressedThreshold) return MoodType.Stressed;
        if (stress >= TenseThreshold) return MoodType.Tense;
        if (happiness <= DepressedThreshold) return MoodType.Depressed;
        if (happiness <= SadThreshold) return MoodType.Sad;
        if (happiness <= ApatheticThreshold) return MoodType.Apathetic;
        if (happiness >= ExcitedThreshold) return MoodType.Excited;
        if (happiness >= HappyThreshold) return MoodType.Happy;
        return happiness > 0.0 ? MoodType.Calm : MoodType.Neutral;
    }
}
