using Willage.Organism.Attributes;
using Willage.Organism.Nutrition;

namespace Willage.Organism.Needs;

/// <summary>Modul <c>potreby</c> (M03): stav hladu, žízně, únavy a operace.</summary>
public sealed class PotrebyModule : IPotreby
{
    public const string HungerKey = "hunger";
    public const string ThirstKey = "thirst";
    public const string FatiguePointsKey = "fatigue_points";
    public const string ShadowFatiguePointsKey = "shadow_fatigue_points";
    public const string SprintStaminaKey = "sprint_stamina";
    public const string SafetyKey = "safety";
    public const string SocialContactKey = "social_contact";
    public const string ActivityLevelKey = "activity_level";
    public const string LastUpdateTickKey = "last_update_tick";
    public const string ActivityKindKey = "activity_kind";
    public const string IsNightKey = "is_night";
    public const string IsSprintingKey = "is_sprinting";
    public const string HungerCriticalHoursKey = "hunger_critical_hours";
    public const string ThirstCriticalHoursKey = "thirst_critical_hours";

    /// <summary>Tolerance při převodu nasbíraných hodin v Critical na celé herní dny, aby chyba sčítání <c>double</c> neposunula hranici dne.</summary>
    public const double CriticalDayCountTolerance = 1e-9;

    static readonly string[] OptionalDeps = { ModuleIds.Anatomy, "emoce_nalada", "socialni_vazby" };
    static readonly string[] RequiredDeps = { ModuleIds.Identity, ModuleIds.Attributes };

    readonly string[] _owned;
    double _shadowFatiguePoints;
    int _shadowIdleTicks;
    bool _shadowGapDecayApplied;

    ActivityKind _activityKind = ActivityKind.Rest;
    bool _isNight;
    bool _isSprinting;
    double _hunger;
    double _thirst;
    double _fatiguePoints;
    double _sprintStamina;
    double _safety;
    double _socialContact;
    double _activityLevel;
    long _lastUpdateTick;
    double _hungerCriticalHours;
    double _thirstCriticalHours;
    int _hungerCriticalDaysCompleted;
    int _thirstCriticalDaysCompleted;
    IHungerSource? _hungerSource;

    /// <summary>Kadence <c>potreby</c>: každou sekundu.</summary>
    public static ModuleCadence DefaultCadence => ModuleCadence.EverySeconds(1);

    /// <summary>Deklarace modulu pro druh; vlastněné klíče závisí na slotu sociálního kontaktu.</summary>
    public static ModuleDescriptor DescriptorFor(SpeciesNeeds species) =>
        new(ModuleIds.Needs, DefaultCadence, RequiredDeps, OptionalDeps, OwnedKeysFor(species));

    static string[] OwnedKeysFor(SpeciesNeeds species)
    {
        var list = new List<string>
        {
            HungerKey, ThirstKey, FatiguePointsKey, ShadowFatiguePointsKey, SprintStaminaKey, SafetyKey,
            ActivityLevelKey, LastUpdateTickKey, ActivityKindKey, IsNightKey, IsSprintingKey,
            HungerCriticalHoursKey, ThirstCriticalHoursKey,
        };
        if (species.HasSocialContactSlot) list.Add(SocialContactKey);
        return list.ToArray();
    }

    /// <summary>Vytvoří modul potřeb jedince.</summary>
    public PotrebyModule(
        SpeciesNeeds species,
        IAttributes attributes,
        long initialTick,
        double hunger = 0,
        double thirst = 0,
        double fatiguePoints = 0,
        double safety = 0,
        double socialContact = 0,
        ActivityKind activityKind = ActivityKind.Rest,
        double activityLevel = 0)
    {
        ArgumentNullException.ThrowIfNull(species);
        ArgumentNullException.ThrowIfNull(attributes);
        Species = species;
        Attributes = attributes;
        _owned = OwnedKeysFor(species);
        ValidateScale(hunger, nameof(hunger));
        ValidateScale(thirst, nameof(thirst));
        ValidateNonNeg(fatiguePoints, nameof(fatiguePoints));
        ValidateScale(safety, nameof(safety));
        if (species.HasSocialContactSlot) ValidateScale(socialContact, nameof(socialContact));
        else if (socialContact != 0) throw new ArgumentOutOfRangeException(nameof(socialContact), socialContact, "Druh nemá slot social_contact.");
        ValidateActivityLevel(activityLevel);
        _hunger = hunger;
        _thirst = thirst;
        _fatiguePoints = fatiguePoints;
        _safety = safety;
        _socialContact = socialContact;
        _activityKind = activityKind;
        _activityLevel = activityLevel;
        _lastUpdateTick = initialTick;
        _sprintStamina = SprintStaminaMax;
        _shadowFatiguePoints = 0;
    }

    /// <inheritdoc />
    public string Id => ModuleIds.Needs;
    /// <inheritdoc />
    public IReadOnlyCollection<string> RequiredDependencies => RequiredDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OptionalDependencies => OptionalDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OwnedValues => _owned;
    /// <inheritdoc />
    public ModuleCadence Cadence => DefaultCadence;
    /// <inheritdoc />
    public SpeciesNeeds Species { get; }
    /// <inheritdoc />
    public IAttributes Attributes { get; }
    /// <inheritdoc />
    public double Hunger => _hunger;
    /// <inheritdoc />
    public double Thirst => _thirst;
    /// <inheritdoc />
    public double FatiguePoints => _fatiguePoints + _shadowFatiguePoints;
    /// <inheritdoc />
    public double Safety => _safety;
    /// <inheritdoc />
    public double SocialContact
    {
        get
        {
            EnsureSocialSlot();
            return _socialContact;
        }
    }
    /// <inheritdoc />
    public double ActivityLevel => _activityLevel;
    /// <inheritdoc />
    public long LastUpdateTick => _lastUpdateTick;
    /// <inheritdoc />
    public HungerLevel HungerLevel => LevelBands.HungerLevel(_hunger, Species.HungerLevelThresholds);
    /// <inheritdoc />
    public ThirstLevel ThirstLevel => LevelBands.ThirstLevel(_thirst, Species.ThirstLevelThresholds);
    /// <inheritdoc />
    public FatigueStage FatigueStage => ComputeFatigueStage();
    /// <inheritdoc />
    public bool IsSprinting => _isSprinting;
    /// <inheritdoc />
    public double SprintStamina => _sprintStamina;
    /// <inheritdoc />
    public double SprintStaminaMax
    {
        get
        {
            var endurance = Attributes.GetEndurance();
            var dexBonus = Attributes.GetBonus(AttributeId.Dexterity);
            return Species.SprintSecondsPerPoint * (endurance + dexBonus);
        }
    }

    /// <inheritdoc />
    public void Update(long tick) => AdvanceTo(tick);

    /// <inheritdoc />
    public void ReportActivity(long tick, ActivityKind kind, double activityLevel, bool isNight = false)
    {
        AdvanceTo(tick);
        if (!Enum.IsDefined(kind)) throw new ArgumentOutOfRangeException(nameof(kind), kind, "Neznámá činnost.");
        ValidateActivityLevel(activityLevel);
        _activityKind = kind;
        _activityLevel = activityLevel;
        _isNight = isNight;
        if (kind == ActivityKind.Rest) EndSprintInternal();
    }

    /// <inheritdoc />
    public void SatisfyNeed(long tick, NeedId need, double points)
    {
        AdvanceTo(tick);
        if (!Species.IsActive(need)) throw new InvalidOperationException($"Potřeba „{need}“ není u druhu aktivní.");
        if (need == NeedId.Fatigue) throw new InvalidOperationException("Únavu nelze snížit přes SatisfyNeed (použij Rest nebo Sleep).");
        if (points <= 0 || !double.IsFinite(points)) throw new ArgumentOutOfRangeException(nameof(points), points, "Počet bodů musí být kladné konečné číslo.");
        switch (need)
        {
            case NeedId.Hunger:
                if (_hungerSource is not null)
                {
                    _hungerSource.IngestStomachPoints(tick, points);
                    SyncHungerFromSource(tick);
                }
                else
                    _hunger = Math.Max(0, _hunger - points);
                break;
            case NeedId.Thirst: _thirst = Math.Max(0, _thirst - points); break;
            case NeedId.Safety: _safety = Math.Max(0, _safety - points); break;
            case NeedId.SocialContact:
                EnsureSocialSlot();
                _socialContact = Math.Max(0, _socialContact - points);
                break;
            default: throw new ArgumentOutOfRangeException(nameof(need), need, "Neznámá potřeba.");
        }
        ResetCriticalCountersIfNeeded();
    }

    /// <inheritdoc />
    public void AddFatigue(long tick, double points)
    {
        AdvanceTo(tick);
        if (points <= 0 || !double.IsFinite(points)) throw new ArgumentOutOfRangeException(nameof(points), points, "Body únavy musí být kladné konečné číslo.");
        _fatiguePoints += points;
    }

    /// <inheritdoc />
    public void RaiseSafety(long tick, double points)
    {
        AdvanceTo(tick);
        if (!Species.IsActive(NeedId.Safety)) throw new InvalidOperationException("Potřeba safety není u druhu aktivní.");
        if (points <= 0 || !double.IsFinite(points)) throw new ArgumentOutOfRangeException(nameof(points), points, "Počet bodů musí být kladné konečné číslo.");
        _safety = Math.Min(100, _safety + points);
    }

    /// <inheritdoc />
    public void Rest(long tick, double hoursRested)
    {
        ValidateHours(hoursRested);
        AdvanceTo(tick);
        ApplySleepLikeRecovery(hoursRested * Species.RestEffectFactor);
    }

    /// <inheritdoc />
    public void Sleep(long tick, double hoursSlept)
    {
        ValidateHours(hoursSlept);
        AdvanceTo(tick);
        ApplySleepLikeRecovery(hoursSlept);
    }

    /// <inheritdoc />
    public bool BeginSprint(long tick)
    {
        AdvanceTo(tick);
        if (ComputeFatigueStage() != Needs.FatigueStage.Rested) return false;
        if (_sprintStamina <= 0) return false;
        _isSprinting = true;
        return true;
    }

    /// <inheritdoc />
    public void EndSprint(long tick)
    {
        AdvanceTo(tick);
        EndSprintInternal();
    }

    /// <inheritdoc />
    public double GetUrgency(NeedId need)
    {
        if (!Species.IsActive(need)) return 0;
        return need switch
        {
            NeedId.Hunger => Clamp01(_hunger / 100),
            NeedId.Thirst => Clamp01(_thirst / 100),
            NeedId.Safety => Clamp01(_safety / 100),
            NeedId.SocialContact => Species.HasSocialContactSlot ? Clamp01(_socialContact / 100) : 0,
            NeedId.Fatigue => Clamp01(FatiguePoints / (4 * Attributes.GetEndurance())),
            _ => 0,
        };
    }

    /// <inheritdoc />
    public bool HasNeed(NeedId need) => Species.IsActive(need);

    /// <inheritdoc />
    public double GetImportance(NeedId need)
        => Species.TryGetImportance(need, out var importance) ? importance : 0;

    /// <inheritdoc />
    public int GetFatiguePenalty(AttributeId id)
    {
        if (!Attributes.Set.Contains(id)) return 0;
        return FatigueStage switch
        {
            FatigueStage.Rested => 0,
            FatigueStage.Tired => id is AttributeId.Strength or AttributeId.Dexterity ? 1 : 0,
            FatigueStage.Exhausted => id switch
            {
                AttributeId.Strength or AttributeId.Dexterity => 2,
                AttributeId.Intelligence => 2,
                _ => 0,
            },
            FatigueStage.FullyExhausted or FatigueStage.Collapsed => id switch
            {
                AttributeId.Strength or AttributeId.Dexterity => 3,
                AttributeId.Intelligence => 2,
                AttributeId.Charisma => 2,
                _ => 0,
            },
            _ => 0,
        };
    }

    /// <inheritdoc />
    public AllowedMovement FastestAllowedMovement
    {
        get
        {
                return FatigueStage switch
            {
                FatigueStage.Collapsed => AllowedMovement.None,
                FatigueStage.FullyExhausted => AllowedMovement.Crawl,
                FatigueStage.Exhausted => AllowedMovement.Trot,
                FatigueStage.Tired => AllowedMovement.Run,
                _ => _sprintStamina > 0 ? AllowedMovement.Sprint : AllowedMovement.Run,
            };
        }
    }

    void ApplySleepLikeRecovery(double hours)
    {
        if (hours <= 0) return;
        var fullSleepHours = ComputeFullSleepHours();
        var fraction = Math.Min(1, hours / fullSleepHours);
        var reduction = fraction * Attributes.GetEndurance();
        if (IsThirstCritical()) reduction = 0;
        else if (IsHungerCritical() && _hungerSource is null) reduction *= HungerSleepFactor();
        if (reduction <= 0) return;
        ReduceFatigue(reduction);
    }

    /// <summary>Počet celých herních dní z nasbíraných hodin v Critical (s tolerancí proti chybě <c>double</c>).</summary>
    static int CompletedCriticalDays(double hours) => (int)Math.Floor(hours / 24 + CriticalDayCountTolerance);

    double HungerSleepFactor()
    {
        var days = CompletedCriticalDays(_hungerCriticalHours);
        return days < 8 ? 0.5 : 0;
    }

    double ComputeFullSleepHours()
    {
        var bonus = Attributes.GetBonus(AttributeId.Toughness);
        var adjust = bonus >= 0 ? (int)Math.Ceiling(bonus / 2.0) : (int)Math.Ceiling(-bonus / 2.0);
        return bonus >= 0 ? Species.FullSleepBaseHours - adjust : Species.FullSleepBaseHours + adjust;
    }

    void ReduceFatigue(double amount)
    {
        var remaining = amount;
        if (_shadowFatiguePoints > 0)
        {
            var fromShadow = Math.Min(_shadowFatiguePoints, remaining);
            _shadowFatiguePoints -= fromShadow;
            remaining -= fromShadow;
        }
        if (remaining > 0) _fatiguePoints = Math.Max(0, _fatiguePoints - remaining);
    }

    FatigueStage ComputeFatigueStage()
    {
        var endurance = Attributes.GetEndurance();
        var ratio = FatiguePoints / endurance;
        if (ratio <= 1) return FatigueStage.Rested;
        if (ratio <= 2) return FatigueStage.Tired;
        if (ratio <= 3) return FatigueStage.Exhausted;
        if (ratio <= 4) return FatigueStage.FullyExhausted;
        return FatigueStage.Collapsed;
    }

    void AdvanceTo(long tick)
    {
        if (tick < _lastUpdateTick) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        if (tick == _lastUpdateTick) return;
        ApplySimulation(_lastUpdateTick, tick);
        if (_hungerSource is not null)
        {
            _hungerSource.AdvanceDigestionTo(tick);
            SyncHungerFromSource(tick);
        }
        _lastUpdateTick = tick;
    }

    /// <summary>Připojení zdroje hladu z modulu <c>vyziva</c> (jen jednou).</summary>
    internal void ConnectHungerSource(IHungerSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (_hungerSource is not null)
            throw new InvalidOperationException("Zdroj hladu je už připojený.");
        _hungerSource = source;
    }

    /// <summary>Je připojený zdroj hladu z modulu <c>vyziva</c>?</summary>
    internal bool HasHungerSource => _hungerSource is not null;

    /// <summary>Přepíše signál hladu podle žaludku a zásobníku.</summary>
    internal void SyncHungerFromSource(long tick) => _hunger = _hungerSource!.HungerAt(tick);

    void ApplySimulation(long fromTick, long toTick)
    {
        var hoursPerTick = 1.0 / ModuleCadence.TicksPerGameHour;
        for (var t = fromTick; t < toTick;)
        {
            if (_isSprinting)
            {
                ApplySprintPhysics(t, t + 1);
                ApplyGameTimeNeeds(hoursPerTick);
                if (IsProducingShadowFatigue()) _shadowIdleTicks = 0;
                t++;
                continue;
            }

            var remaining = toTick - t;
            ApplySprintPhysics(t, toTick);
            var gameHours = remaining / (double)ModuleCadence.TicksPerGameHour;
            if (gameHours > 0) ApplyGameTimeNeeds(gameHours);
            ProcessShadowIdleBulk(remaining);
            break;
        }
    }

    void ProcessShadowIdleBulk(long totalTicks)
    {
        if (IsProducingShadowFatigue())
        {
            _shadowIdleTicks = 0;
            return;
        }

        if (_shadowFatiguePoints <= 0 || _shadowGapDecayApplied) return;
        var remaining = totalTicks;
        while (remaining > 0 && !_shadowGapDecayApplied && _shadowFatiguePoints > 0)
        {
            var need = ModuleCadence.SlowIntervalTicks - _shadowIdleTicks;
            if (remaining < need)
            {
                _shadowIdleTicks += (int)remaining;
                return;
            }

            remaining -= need;
            _shadowIdleTicks = 0;
            ApplyShadowDecayOnce();
        }
    }

    void ApplyGameTimeNeeds(double gameHours)
    {
        var hungerRate = Species.BaseHungerRate + Species.ActivityHungerRate * _activityLevel;
        var thirstRate = Species.BaseThirstRate + Species.ActivityThirstRate * _activityLevel;
        var wasHungerCritical = IsHungerCritical();
        var wasThirstCritical = IsThirstCritical();
        var hungerBefore = _hunger;
        var thirstBefore = _thirst;

        if (_hungerSource is null)
            _hunger = Clamp100(_hunger + hungerRate * gameHours);
        _thirst = Clamp100(_thirst + thirstRate * gameHours);
        if (Species.SafetyGrowthRate is { } sg) _safety = Clamp100(_safety + sg * gameHours);
        if (Species.SafetyDecayRate is { } sd) _safety = Clamp100(_safety - sd * gameHours);
        if (Species.HasSocialContactSlot && Species.SocialContactGrowthRate is { } sc)
            _socialContact = Clamp100(_socialContact + sc * gameHours);
        ApplyFatigueOverGameHours(gameHours);
        if (_hungerSource is null)
            TrackHungerCriticalHours(gameHours, wasHungerCritical, hungerBefore, hungerRate);
        TrackThirstCriticalHours(gameHours, wasThirstCritical, thirstBefore, thirstRate);
    }

    void ApplyFatigueOverGameHours(double gameHours)
    {
        if (_activityKind == ActivityKind.Rest) return;
        var rate = Species.FatigueRates.RateFor(_activityKind);
        if (_isNight && _activityKind != ActivityKind.Rest)
            rate += Species.NightWakeRate * Species.NightWakeFatigueMult;
        if (rate > 0) AddFatigueInternal(rate * gameHours, shadow: IsShadowActivity(_activityKind));
    }

    static bool IsShadowActivity(ActivityKind kind) =>
        kind is ActivityKind.Run or ActivityKind.Sprint or ActivityKind.Trot or ActivityKind.MentalWork;

    bool IsProducingShadowFatigue() => IsShadowActivity(_activityKind) || _isSprinting;

    void ApplyShadowDecayOnce()
    {
        if (_shadowFatiguePoints <= 0)
        {
            _shadowGapDecayApplied = true;
            _shadowIdleTicks = 0;
            return;
        }

        var keep = _shadowFatiguePoints / 4;
        _fatiguePoints += keep;
        _shadowFatiguePoints = 0;
        _shadowGapDecayApplied = true;
        _shadowIdleTicks = 0;
    }

    void AddFatigueInternal(double points, bool shadow)
    {
        if (shadow)
        {
            _shadowFatiguePoints += points;
            _shadowGapDecayApplied = false;
            _shadowIdleTicks = 0;
        }
        else _fatiguePoints += points;
    }

    void TrackHungerCriticalHours(double gameHours, bool wasCritical, double valueBefore, double rate)
    {
        if (!IsHungerCritical())
        {
            if (wasCritical) ResetHungerCritical();
            return;
        }

        var hoursInCritical = HoursSpentAboveCriticalThreshold(wasCritical, valueBefore, rate, gameHours);
        if (hoursInCritical <= 0) return;
        _hungerCriticalHours += hoursInCritical;
        var days = CompletedCriticalDays(_hungerCriticalHours);
        for (var d = _hungerCriticalDaysCompleted + 1; d <= days; d++)
        {
            if (d >= 15) _fatiguePoints += 2;
            _hungerCriticalDaysCompleted = d;
        }
    }

    void TrackThirstCriticalHours(double gameHours, bool wasCritical, double valueBefore, double rate)
    {
        if (!IsThirstCritical())
        {
            if (wasCritical) ResetThirstCritical();
            return;
        }

        var hoursInCritical = HoursSpentAboveCriticalThreshold(wasCritical, valueBefore, rate, gameHours);
        if (hoursInCritical <= 0) return;
        _thirstCriticalHours += hoursInCritical;
        var days = CompletedCriticalDays(_thirstCriticalHours);
        for (var d = _thirstCriticalDaysCompleted + 1; d <= days; d++)
        {
            _fatiguePoints += 10;
            _thirstCriticalDaysCompleted = d;
        }
    }

    static double HoursSpentAboveCriticalThreshold(bool wasCritical, double valueBefore, double rate, double gameHours)
    {
        if (wasCritical) return gameHours;
        if (rate <= 0 || valueBefore > 90) return gameHours;
        return gameHours - (90 - valueBefore) / rate;
    }

    void ResetCriticalCountersIfNeeded()
    {
        if (!IsHungerCritical()) ResetHungerCritical();
        if (!IsThirstCritical()) ResetThirstCritical();
    }

    void ResetHungerCritical()
    {
        _hungerCriticalHours = 0;
        _hungerCriticalDaysCompleted = 0;
    }

    void ResetThirstCritical()
    {
        _thirstCriticalHours = 0;
        _thirstCriticalDaysCompleted = 0;
    }

    bool IsHungerCritical() => _hunger > 90;
    bool IsThirstCritical() => _thirst > 90;

    void ApplySprintPhysics(long fromTick, long toTick)
    {
        var totalTicks = toTick - fromTick;
        if (totalTicks <= 0) return;
        var seconds = totalTicks / (double)ModuleCadence.TickHz;
        var max = SprintStaminaMax;
        var recoveryPerSecond = max / Species.SprintRecoverySeconds;
        if (_isSprinting)
        {
            if (seconds >= _sprintStamina)
            {
                var depletedAfter = _sprintStamina;
                _sprintStamina = 0;
                _isSprinting = false;
                AddFatigueInternal(1, shadow: true);
                seconds -= depletedAfter;
                if (seconds > 0 && _activityKind == ActivityKind.Rest)
                    _sprintStamina = Math.Min(max, _sprintStamina + recoveryPerSecond * seconds);
            }
            else _sprintStamina -= seconds;
        }
        else if (_activityKind == ActivityKind.Rest)
            _sprintStamina = Math.Min(max, _sprintStamina + recoveryPerSecond * seconds);
    }

    void EndSprintInternal() => _isSprinting = false;

    static double Clamp100(double v) => Math.Min(100, Math.Max(0, v));
    static double Clamp01(double v) => Math.Min(1, Math.Max(0, v));

    static void ValidateScale(double value, string name)
    {
        if (!double.IsFinite(value) || value < 0 || value > 100) throw new ArgumentOutOfRangeException(name, value, "Hodnota musí být 0–100.");
    }

    static void ValidateNonNeg(double value, string name)
    {
        if (!double.IsFinite(value) || value < 0) throw new ArgumentOutOfRangeException(name, value, "Hodnota musí být ≥ 0.");
    }

    static void ValidateActivityLevel(double a)
    {
        if (!double.IsFinite(a) || a < 0 || a > 1) throw new ArgumentOutOfRangeException(nameof(a), a, "A musí být 0–1.");
    }

    static void ValidateHours(double hours)
    {
        if (!double.IsFinite(hours) || hours < 0) throw new ArgumentOutOfRangeException(nameof(hours), hours, "Hodiny musí být konečné číslo ≥ 0.");
    }

    void EnsureSocialSlot()
    {
        if (!Species.HasSocialContactSlot) throw new InvalidOperationException("Druh nemá slot social_contact.");
    }

    static class LevelBands
    {
        public static HungerLevel HungerLevel(double value, IReadOnlyList<double> thresholds) => value switch
        {
            _ when value <= thresholds[0] => Needs.HungerLevel.Satiated,
            _ when value <= thresholds[1] => Needs.HungerLevel.SlightlyHungry,
            _ when value <= thresholds[2] => Needs.HungerLevel.Hungry,
            _ when value <= thresholds[3] => Needs.HungerLevel.VeryHungry,
            _ when value <= thresholds[4] => Needs.HungerLevel.Starving,
            _ => Needs.HungerLevel.Critical,
        };

        public static ThirstLevel ThirstLevel(double value, IReadOnlyList<double> thresholds) => value switch
        {
            _ when value <= thresholds[0] => Needs.ThirstLevel.Hydrated,
            _ when value <= thresholds[1] => Needs.ThirstLevel.SlightlyThirsty,
            _ when value <= thresholds[2] => Needs.ThirstLevel.Thirsty,
            _ when value <= thresholds[3] => Needs.ThirstLevel.VeryThirsty,
            _ when value <= thresholds[4] => Needs.ThirstLevel.Dehydrated,
            _ => Needs.ThirstLevel.Critical,
        };
    }
}
