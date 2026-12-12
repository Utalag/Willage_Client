namespace Willage.Organism.Needs;

/// <summary>Definice potřeb druhu (sdílený neměnný objekt).</summary>
public sealed class SpeciesNeeds
{
    static readonly NeedId[] MandatoryNeeds = { NeedId.Hunger, NeedId.Thirst, NeedId.Fatigue };

    /// <summary>Profil aktivních potřeb a vah.</summary>
    public IReadOnlyList<NeedProfileEntry> NeedProfile { get; }
    /// <summary>Základní sazba hladu (body 0–100 za herní hodinu).</summary>
    public double BaseHungerRate { get; }
    /// <summary>Sazba hladu za jednotku aktivity A.</summary>
    public double ActivityHungerRate { get; }
    /// <summary>Základní sazba žízně.</summary>
    public double BaseThirstRate { get; }
    /// <summary>Sazba žízně za jednotku aktivity A.</summary>
    public double ActivityThirstRate { get; }
    /// <summary>Sazby únavy podle činnosti.</summary>
    public FatigueRates FatigueRates { get; }
    /// <summary>Bdění v noci: extra body za herní hodinu (0,5 v datech).</summary>
    public double NightWakeRate { get; }
    /// <summary>Násobič bdění v noci (0 u nočních druhů).</summary>
    public double NightWakeFatigueMult { get; }
    /// <summary>Plný spánek v hodinách před úpravou odolností (8).</summary>
    public double FullSleepBaseHours { get; }
    /// <summary>Podíl účinku odpočinku bez spánku (0,5).</summary>
    public double RestEffectFactor { get; }
    /// <summary>Sekund sprintu na bod zásobníku ve vzorci (2).</summary>
    public double SprintSecondsPerPoint { get; }
    /// <summary>Sekund klidu na plnou obnovu sprintu (120).</summary>
    public double SprintRecoverySeconds { get; }
    /// <summary>Horní meze šesti pásem hladu.</summary>
    public IReadOnlyList<double> HungerLevelThresholds { get; }
    /// <summary>Horní meze šesti pásem žízně.</summary>
    public IReadOnlyList<double> ThirstLevelThresholds { get; }
    /// <summary>Růst Safety za hodinu; null = žádný automatický růst.</summary>
    public double? SafetyGrowthRate { get; }
    /// <summary>Úbytek Safety za hodinu; null = žádný automatický úbytek.</summary>
    public double? SafetyDecayRate { get; }
    /// <summary>Růst social_contact za hodinu; null = žádný automatický růst.</summary>
    public double? SocialContactGrowthRate { get; }

    readonly Dictionary<NeedId, NeedProfileEntry> _profile;

    /// <summary>Vytvoří definici potřeb ze sazeb a násobků času vůči referenčnímu člověku.</summary>
    public SpeciesNeeds(
        IReadOnlyList<NeedProfileEntry> needProfile,
        ReferenceNeedRates referenceRates,
        double hungerTimeMultiplier,
        double thirstTimeMultiplier,
        FatigueRates fatigueRates,
        double nightWakeRate,
        double nightWakeFatigueMult,
        double fullSleepBaseHours,
        double restEffectFactor,
        double sprintSecondsPerPoint,
        double sprintRecoverySeconds,
        IReadOnlyList<double> hungerLevelThresholds,
        IReadOnlyList<double> thirstLevelThresholds,
        double activityHungerRate = 0,
        double activityThirstRate = 0,
        double? safetyGrowthRate = null,
        double? safetyDecayRate = null,
        double? socialContactGrowthRate = null)
    {
        ArgumentNullException.ThrowIfNull(needProfile);
        ArgumentNullException.ThrowIfNull(referenceRates);
        ArgumentNullException.ThrowIfNull(fatigueRates);
        ValidateMultipliers(hungerTimeMultiplier, thirstTimeMultiplier);
        ValidateOptionalRate(safetyGrowthRate, nameof(safetyGrowthRate));
        ValidateOptionalRate(safetyDecayRate, nameof(safetyDecayRate));
        ValidateOptionalRate(socialContactGrowthRate, nameof(socialContactGrowthRate));
        _profile = BuildProfile(needProfile);
        NeedProfile = needProfile.ToList().AsReadOnly();
        var hungerHours = referenceRates.ReferenceHumanHungerHours * hungerTimeMultiplier;
        var thirstHours = referenceRates.ReferenceHumanThirstHours * thirstTimeMultiplier;
        BaseHungerRate = 100.0 / hungerHours;
        BaseThirstRate = 100.0 / thirstHours;
        ActivityHungerRate = ValidateFiniteNonNeg(activityHungerRate, nameof(activityHungerRate));
        ActivityThirstRate = ValidateFiniteNonNeg(activityThirstRate, nameof(activityThirstRate));
        FatigueRates = fatigueRates;
        NightWakeRate = ValidateFiniteNonNeg(nightWakeRate, nameof(nightWakeRate));
        NightWakeFatigueMult = ValidateFiniteNonNeg(nightWakeFatigueMult, nameof(nightWakeFatigueMult));
        FullSleepBaseHours = ValidatePositive(fullSleepBaseHours, nameof(fullSleepBaseHours));
        RestEffectFactor = ValidateFiniteNonNeg(restEffectFactor, nameof(restEffectFactor));
        SprintSecondsPerPoint = ValidatePositive(sprintSecondsPerPoint, nameof(sprintSecondsPerPoint));
        SprintRecoverySeconds = ValidatePositive(sprintRecoverySeconds, nameof(sprintRecoverySeconds));
        HungerLevelThresholds = ValidateThresholds(hungerLevelThresholds, nameof(hungerLevelThresholds));
        ThirstLevelThresholds = ValidateThresholds(thirstLevelThresholds, nameof(thirstLevelThresholds));
        SafetyGrowthRate = safetyGrowthRate;
        SafetyDecayRate = safetyDecayRate;
        SocialContactGrowthRate = socialContactGrowthRate;
    }

    /// <summary>Je potřeba u druhu aktivní?</summary>
    public bool IsActive(NeedId id) => _profile.TryGetValue(id, out var e) && e.IsActive;

    /// <summary>Má druh slot sociálního kontaktu?</summary>
    public bool HasSocialContactSlot => IsActive(NeedId.SocialContact);

    /// <summary>Denní přírůstek potřeby při průměrné aktivitě A=1 (24 h × efektivní sazba včetně activity).</summary>
    public double GetDailyGrowthAtAverageActivity(NeedId id) => id switch
    {
        NeedId.Hunger => 24 * (BaseHungerRate + ActivityHungerRate),
        NeedId.Thirst => 24 * (BaseThirstRate + ActivityThirstRate),
        _ => throw new ArgumentOutOfRangeException(nameof(id), id, "Denní přírůstek jen pro hlad a žízeň."),
    };

    internal NeedProfileEntry Profile(NeedId id) => _profile[id];

    /// <summary>Důležitost aktivní potřeby z profilu; false, když potřeba v profilu není nebo není aktivní. Bez alokací.</summary>
    internal bool TryGetImportance(NeedId id, out double importance)
    {
        if (_profile.TryGetValue(id, out var entry) && entry.IsActive)
        {
            importance = entry.Importance;
            return true;
        }
        importance = 0;
        return false;
    }

    static Dictionary<NeedId, NeedProfileEntry> BuildProfile(IReadOnlyList<NeedProfileEntry> entries)
    {
        if (entries.Count == 0) throw new ArgumentException("Profil potřeb nesmí být prázdný.", nameof(entries));
        var map = new Dictionary<NeedId, NeedProfileEntry>();
        foreach (var e in entries)
        {
            if (map.ContainsKey(e.Need)) throw new ArgumentException($"Duplicitní potřeba „{e.Need}“ v profilu.", nameof(entries));
            map[e.Need] = e;
        }
        foreach (var mandatory in MandatoryNeeds)
        {
            if (!map.TryGetValue(mandatory, out var entry) || !entry.IsActive)
                throw new ArgumentException($"Potřeba „{mandatory}“ musí být v profilu aktivní.", nameof(entries));
        }
        return map;
    }

    static void ValidateMultipliers(double hunger, double thirst)
    {
        if (!double.IsFinite(hunger) || hunger <= 0) throw new ArgumentOutOfRangeException(nameof(hunger), hunger, "Násobek času hladu musí být > 0.");
        if (!double.IsFinite(thirst) || thirst <= 0) throw new ArgumentOutOfRangeException(nameof(thirst), thirst, "Násobek času žízně musí být > 0.");
    }

    static void ValidateOptionalRate(double? rate, string name)
    {
        if (rate is null) return;
        if (!double.IsFinite(rate.Value) || rate.Value < 0) throw new ArgumentOutOfRangeException(name, rate, "Sazba musí být konečné číslo ≥ 0.");
    }

    static double ValidateFiniteNonNeg(double value, string name)
    {
        if (!double.IsFinite(value) || value < 0) throw new ArgumentOutOfRangeException(name, value, "Hodnota musí být konečné číslo ≥ 0.");
        return value;
    }

    static double ValidatePositive(double value, string name)
    {
        if (!double.IsFinite(value) || value <= 0) throw new ArgumentOutOfRangeException(name, value, "Hodnota musí být konečné číslo > 0.");
        return value;
    }

    static IReadOnlyList<double> ValidateThresholds(IReadOnlyList<double> thresholds, string name)
    {
        ArgumentNullException.ThrowIfNull(thresholds);
        if (thresholds.Count != 6) throw new ArgumentException("Očekáváno šest horních mezí pásem.", name);
        var prev = 0.0;
        for (var i = 0; i < thresholds.Count; i++)
        {
            var t = thresholds[i];
            if (!double.IsFinite(t) || t <= prev) throw new ArgumentException("Meze pásem musí striktně růst.", name);
            prev = t;
        }
        if (Math.Abs(prev - 100) > 1e-9) throw new ArgumentException("Poslední mez pásem musí být 100.", name);
        return thresholds.ToList().AsReadOnly();
    }
}
