namespace Willage.Organism.Preferences;

/// <summary>
/// Definice preferencí druhu (<c>preference.definice</c>, docs M07: <c>SpeciesPreferences</c>): vrozené položky,
/// preference úkrytu, spánku a vyměšování. Biologie má přednost před chutí — preference jen řadí přípustné možnosti.
/// </summary>
public sealed class SpeciesPreferences
{
    /// <summary>Vrozené položky druhu.</summary>
    public IReadOnlyList<PreferenceEntry> Entries { get; }
    /// <summary>Preference úkrytu; null, pokud druh žádnou nemá.</summary>
    public ShelterPreference? Shelter { get; }
    /// <summary>Preference spánku; null, pokud druh žádnou nemá.</summary>
    public SleepPreferences? Sleep { get; }
    /// <summary>Preference vyměšování; null, pokud druh žádnou nemá.</summary>
    public EliminationPreferences? Elimination { get; }
    /// <summary>
    /// Nejvyšší přípustná toxicita jídla 0–1; nad ní se jídlo nebere, i když je oblíbené.
    /// PRACOVNÍ HODNOTA – nerozhodnuto Janem (docs M07 číslo neuvádějí; <c>Jed*</c> je v M03 mimo rozsah).
    /// </summary>
    public double ToxicityLimit { get; }
    /// <summary>
    /// Naléhavost hladu 0–1, od které hlad přebíjí chuť (neoblíbené a dříve odmítnuté jídlo se přijme).
    /// PRACOVNÍ HODNOTA – nerozhodnuto Janem (docs M07 jen říkají, že hlad má přednost).
    /// </summary>
    public double HungerOverridesPreferenceUrgency { get; }
    /// <summary>Skóre neznámého jídla. PRACOVNÍ HODNOTA – nerozhodnuto Janem (<c>Neophobia</c> / <c>Neophilia</c> chybí v docs).</summary>
    public double UnknownFoodScore { get; }
    /// <summary>Počet opakování, po kterém má návyk plnou sílu. PRACOVNÍ HODNOTA – nerozhodnuto Janem (<c>RoutineStrictness</c> chybí v docs).</summary>
    public int HabitRepetitionsForFullStrength { get; }

    /// <summary>Vytvoří a ověří definici preferencí druhu.</summary>
    public SpeciesPreferences(
        IEnumerable<PreferenceEntry>? entries = null,
        ShelterPreference? shelter = null,
        SleepPreferences? sleep = null,
        EliminationPreferences? elimination = null,
        double toxicityLimit = 0.0,
        double hungerOverridesPreferenceUrgency = 0.9,
        double unknownFoodScore = 0.0,
        int habitRepetitionsForFullStrength = 5)
    {
        var list = entries?.ToList() ?? new List<PreferenceEntry>();
        foreach (var entry in list)
        {
            ArgumentNullException.ThrowIfNull(entry);
            if (entry.Source != PreferenceSource.Innate)
                throw new ArgumentException($"Definice druhu smí obsahovat jen vrozené položky („{entry.PreferenceId}“ je {entry.Source}).", nameof(entries));
        }
        if (!double.IsFinite(toxicityLimit) || toxicityLimit is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(toxicityLimit), toxicityLimit, "Limit toxicity musí být 0–1.");
        if (!double.IsFinite(hungerOverridesPreferenceUrgency) || hungerOverridesPreferenceUrgency is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(hungerOverridesPreferenceUrgency), hungerOverridesPreferenceUrgency, "Naléhavost musí být 0–1.");
        if (!double.IsFinite(unknownFoodScore))
            throw new ArgumentOutOfRangeException(nameof(unknownFoodScore), unknownFoodScore, "Skóre musí být konečné číslo.");
        if (habitRepetitionsForFullStrength < 1)
            throw new ArgumentOutOfRangeException(nameof(habitRepetitionsForFullStrength), habitRepetitionsForFullStrength, "Počet opakování musí být aspoň 1.");
        Entries = list.AsReadOnly();
        Shelter = shelter;
        Sleep = sleep;
        Elimination = elimination;
        ToxicityLimit = toxicityLimit;
        HungerOverridesPreferenceUrgency = hungerOverridesPreferenceUrgency;
        UnknownFoodScore = unknownFoodScore;
        HabitRepetitionsForFullStrength = habitRepetitionsForFullStrength;
    }
}
