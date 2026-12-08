namespace Willage.Organism.Psychology;

/// <summary>
/// Definice emocí a nálady druhu (<c>emoce_nalada.definice</c>, docs M10: „profil emocí“): které kategorie emocí
/// druh simuluje, profily faktorů nálady (váhy a citlivosti) a rychlosti úbytku a přibližování.
/// Časová jednotka je herní hodina (<see cref="ModuleCadence.TicksPerGameHour"/>).
/// </summary>
public sealed class SpeciesEmotions
{
    /// <summary>Kategorie emocí, které druh simuluje (prázdná množina = žádné).</summary>
    public IReadOnlyCollection<EmotionCategory> Emotions { get; }
    /// <summary>Profily faktorů nálady (váha a citlivost) podle id faktoru.</summary>
    public IReadOnlyDictionary<string, MoodFactorProfile> FactorProfiles { get; }
    /// <summary>Úbytek síly emoce za herní hodinu. PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public double EmotionIntensityDecayPerGameHour { get; }
    /// <summary>Konstanta k přibližování nálady k cíli (za herní hodinu). PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public double MoodRatePerGameHour { get; }
    /// <summary>Konstanta k přibližování stresu k cíli (za herní hodinu). PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public double StressRatePerGameHour { get; }
    /// <summary>Kolik stresu přinese záporná cílová nálada (0–1). PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public double StressFromNegativeMood { get; }
    /// <summary>Kolik stresu přinese síla strachu (0–1). PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public double StressFromFear { get; }

    /// <summary>Výchozí definice: všech osm kategorií emocí a všechny faktory katalogu s váhou 1 a citlivostí 1.</summary>
    public static SpeciesEmotions Default { get; } = new();

    /// <summary>Vytvoří a ověří definici emocí a nálady druhu.</summary>
    /// <param name="emotions">Kategorie emocí druhu; null = všech osm.</param>
    /// <param name="factors">Profily faktorů nálady; null = všechny faktory katalogu s váhou 1 a citlivostí 1.</param>
    /// <param name="emotionIntensityDecayPerGameHour">Úbytek síly emoce za herní hodinu (≥ 0).</param>
    /// <param name="moodRatePerGameHour">Konstanta k přibližování nálady (≥ 0).</param>
    /// <param name="stressRatePerGameHour">Konstanta k přibližování stresu (≥ 0).</param>
    /// <param name="stressFromNegativeMood">Podíl záporné cílové nálady na stresu 0–1.</param>
    /// <param name="stressFromFear">Podíl síly strachu na stresu 0–1.</param>
    public SpeciesEmotions(
        IEnumerable<EmotionCategory>? emotions = null,
        IEnumerable<MoodFactorProfile>? factors = null,
        double emotionIntensityDecayPerGameHour = 120.0,
        double moodRatePerGameHour = 0.5,
        double stressRatePerGameHour = 1.0,
        double stressFromNegativeMood = 1.0,
        double stressFromFear = 0.5)
    {
        var emotionSet = new HashSet<EmotionCategory>();
        foreach (var category in emotions ?? Enum.GetValues<EmotionCategory>())
        {
            if (!Enum.IsDefined(category))
                throw new ArgumentOutOfRangeException(nameof(emotions), category, "Neznámá kategorie emoce.");
            if (!emotionSet.Add(category))
                throw new ArgumentException($"Kategorie emoce {category} je v definici dvakrát.", nameof(emotions));
        }

        var profiles = new Dictionary<string, MoodFactorProfile>(StringComparer.Ordinal);
        foreach (var profile in factors ?? MoodFactorCatalog.All.Keys.Select(id => new MoodFactorProfile(id, 1.0, 1.0)))
        {
            ArgumentNullException.ThrowIfNull(profile);
            if (profiles.ContainsKey(profile.FactorId))
                throw new ArgumentException($"Faktor nálady „{profile.FactorId}“ je v definici dvakrát.", nameof(factors));
            profiles[profile.FactorId] = profile;
        }

        EmotionIntensityDecayPerGameHour = NonNegative(emotionIntensityDecayPerGameHour, nameof(emotionIntensityDecayPerGameHour));
        MoodRatePerGameHour = NonNegative(moodRatePerGameHour, nameof(moodRatePerGameHour));
        StressRatePerGameHour = NonNegative(stressRatePerGameHour, nameof(stressRatePerGameHour));
        StressFromNegativeMood = Fraction(stressFromNegativeMood, nameof(stressFromNegativeMood));
        StressFromFear = Fraction(stressFromFear, nameof(stressFromFear));

        Emotions = emotionSet;
        FactorProfiles = profiles;
    }

    /// <summary>Simuluje druh tuto kategorii emoce?</summary>
    /// <param name="category">Kategorie emoce.</param>
    public bool UsesEmotion(EmotionCategory category) => Emotions.Contains(category);

    static double NonNegative(double value, string name)
    {
        if (!double.IsFinite(value) || value < 0)
            throw new ArgumentOutOfRangeException(name, value, "Hodnota musí být konečné číslo ≥ 0.");
        return value;
    }

    static double Fraction(double value, string name)
    {
        if (!double.IsFinite(value) || value is < 0 or > 1)
            throw new ArgumentOutOfRangeException(name, value, "Hodnota musí být 0–1.");
        return value;
    }
}
