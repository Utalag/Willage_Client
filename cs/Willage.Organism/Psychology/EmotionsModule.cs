namespace Willage.Organism.Psychology;

/// <summary>
/// Modul <c>emoce_nalada</c> (M10): emoce z událostí, faktory nálady, cílová nálada, stav nálady a stres.
/// Vrstvy se nesmí slít: emoce = událost, nálada = výsledek faktorů, rysy jsou v modulu <c>povaha_rysy</c>.
/// </summary>
public sealed class EmotionsModule : IEmotions
{
    /// <summary>Klíč vlastněné hodnoty „emoce“.</summary>
    public const string EmotionsKey = "emotion_states";
    /// <summary>Klíč vlastněné hodnoty „faktory nálady“.</summary>
    public const string MoodFactorsKey = "mood_factors";
    /// <summary>Klíč vlastněné hodnoty „stav nálady a stres“.</summary>
    public const string MoodStateKey = "mood_state";
    /// <summary>Klíč vlastněné hodnoty „poslední tik přepočtu“.</summary>
    public const string LastUpdateTickKey = "emotions_last_update_tick";

    // PRACOVNÍ HODNOTA – nerozhodnuto Janem: docs M10 uvádějí závislosti „M4, M9; volitelně M3“. Modul socialni_vazby (M09)
    // v kódu není, proto jsou závislosti deklarované jako volitelné; modul je v první verzi nečte (stejně jako M08).
    const string SocialBondsModuleId = "socialni_vazby";
    static readonly string[] OptionalDeps = { ModuleIds.Perception, SocialBondsModuleId, ModuleIds.Needs };
    static readonly string[] Owned = { EmotionsKey, MoodFactorsKey, MoodStateKey, LastUpdateTickKey };

    readonly List<EmotionalState> _emotions = new();
    readonly List<MoodFactorInstance> _factors = new();

    double _happiness;
    double _stress;
    long _lastUpdateTick;

    /// <summary>Kadence <c>emoce_nalada</c>: zhruba po sekundě (úroveň emocí podle Jana, t1321u). PRACOVNÍ HODNOTA – nerozhodnuto Janem: nálada patří do pomalé úrovně, ale modul má jednu kadenci.</summary>
    public static ModuleCadence DefaultCadence => ModuleCadence.EverySeconds(1);

    /// <summary>Deklarace modulu pro definici druhu.</summary>
    public static ModuleDescriptor Descriptor { get; } = new(ModuleIds.Emotions, DefaultCadence, null, OptionalDeps, Owned);

    /// <summary>Vytvoří modul emocí a nálady jedince.</summary>
    /// <param name="species">Definice emocí a nálady druhu.</param>
    /// <param name="initialTick">Tik, od kterého modul počítá úbytek a přibližování.</param>
    public EmotionsModule(SpeciesEmotions species, long initialTick = 0)
    {
        ArgumentNullException.ThrowIfNull(species);
        if (initialTick < 0) throw new ArgumentOutOfRangeException(nameof(initialTick), initialTick, "Počáteční tik musí být ≥ 0.");
        Species = species;
        _lastUpdateTick = initialTick;
    }

    /// <inheritdoc />
    public string Id => ModuleIds.Emotions;
    /// <inheritdoc />
    public IReadOnlyCollection<string> RequiredDependencies => Array.Empty<string>();
    /// <inheritdoc />
    public IReadOnlyCollection<string> OptionalDependencies => OptionalDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OwnedValues => Owned;
    /// <inheritdoc />
    public ModuleCadence Cadence => DefaultCadence;
    /// <inheritdoc />
    public SpeciesEmotions Species { get; }
    /// <inheritdoc />
    public IReadOnlyList<EmotionalState> Emotions => _emotions;
    /// <inheritdoc />
    public IReadOnlyList<MoodFactorInstance> MoodFactors => _factors;
    /// <inheritdoc />
    public double Happiness => _happiness;
    /// <inheritdoc />
    public double Stress => _stress;
    /// <inheritdoc />
    public MoodType MoodType => MoodRules.GetMoodType(_happiness, _stress);
    /// <inheritdoc />
    public long LastUpdateTick => _lastUpdateTick;

    /// <inheritdoc />
    public EmotionalState AddEmotion(long tick, EmotionCategory category, double intensity, double durationGameHours, string trigger, string? sourceEntityId = null, string? emotionId = null)
    {
        if (!Species.UsesEmotion(category))
            throw new ArgumentException($"Druh nesimuluje emoci kategorie {category}.", nameof(category));
        if (emotionId is not null && EmotionCatalog.TryGetCategory(emotionId, out var catalogCategory) && catalogCategory != category)
            throw new ArgumentException($"Emoce „{emotionId}“ patří do kategorie {catalogCategory}, ne {category}.", nameof(emotionId));
        AdvanceTo(tick);

        var fresh = new EmotionalState(category, intensity, durationGameHours, trigger, tick, sourceEntityId, emotionId);
        var index = _emotions.FindIndex(e => e.SameKey(fresh));
        if (index < 0)
        {
            _emotions.Add(fresh);
            return fresh;
        }

        // stejná emoce vůči stejnému původci: síla se sčítá, trvání prodlužuje (docs M10)
        var existing = _emotions[index];
        var merged = existing.With(Math.Clamp(existing.Intensity + fresh.Intensity, 0.0, 100.0), Math.Max(existing.DurationGameHours, fresh.DurationGameHours), tick, trigger);
        _emotions[index] = merged;
        return merged;
    }

    /// <inheritdoc />
    public void SetMoodFactor(long tick, string factorId, double value)
    {
        if (!Species.FactorProfiles.ContainsKey(factorId))
            throw new ArgumentException($"Druh nemá v profilu faktor nálady „{factorId}“.", nameof(factorId));
        AdvanceTo(tick);
        var index = _factors.FindIndex(f => string.Equals(f.FactorId, factorId, StringComparison.Ordinal));
        var previous = index >= 0 ? _factors[index].Value : 0.0;
        var instance = new MoodFactorInstance(factorId, value, previous, tick);
        if (index >= 0) _factors[index] = instance;
        else _factors.Add(instance);
    }

    /// <inheritdoc />
    public bool RemoveMoodFactor(long tick, string factorId)
    {
        if (!MoodFactorCatalog.IsValidId(factorId))
            throw new ArgumentException($"Neplatný faktor nálady „{factorId}“.", nameof(factorId));
        AdvanceTo(tick);
        return _factors.RemoveAll(f => string.Equals(f.FactorId, factorId, StringComparison.Ordinal)) > 0;
    }

    /// <inheritdoc />
    public double GetMoodTarget() => MoodRules.GetTarget(_factors.Select(f => (f.Value, Species.FactorProfiles[f.FactorId].Weight, Species.FactorProfiles[f.FactorId].Sensitivity)));

    /// <inheritdoc />
    public void Update(long tick) => AdvanceTo(tick);

    void AdvanceTo(long tick)
    {
        if (tick < _lastUpdateTick) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        if (tick == _lastUpdateTick) return;
        var gameHours = (tick - _lastUpdateTick) / (double)ModuleCadence.TicksPerGameHour;

        if (gameHours > 0)
        {
            for (var i = _emotions.Count - 1; i >= 0; i--)
            {
                var emotion = _emotions[i];
                var intensity = emotion.Intensity - Species.EmotionIntensityDecayPerGameHour * gameHours;
                var duration = emotion.DurationGameHours - gameHours;
                if (intensity <= 0 || duration <= 0) _emotions.RemoveAt(i);
                else if (intensity != emotion.Intensity || duration != emotion.DurationGameHours) _emotions[i] = emotion.With(intensity, duration, tick);
            }

            var target = GetMoodTarget();
            _happiness = Math.Clamp(MoodRules.Approach(_happiness, target, Species.MoodRatePerGameHour, gameHours), -100.0, 100.0);
            var stressTarget = MoodRules.GetStressTarget(Species, target, GetFearIntensity());
            _stress = Math.Clamp(MoodRules.Approach(_stress, stressTarget, Species.StressRatePerGameHour, gameHours), 0.0, 100.0);
        }
        _lastUpdateTick = tick;
    }

    double GetFearIntensity()
    {
        var sum = 0.0;
        foreach (var emotion in _emotions)
            if (emotion.Category == EmotionCategory.Fear) sum += emotion.Intensity;
        return Math.Clamp(sum, 0.0, 100.0);
    }
}
