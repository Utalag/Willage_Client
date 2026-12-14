using Willage.Organism.Needs;

namespace Willage.Organism.Nutrition;

/// <summary>Modul <c>vyziva</c> (M03): žaludek, trávení, zásobník a signál hladu.</summary>
public sealed class VyzivaModule : IVyziva, IHungerSource
{
    public const string StomachKJKey = "stomach_kj";
    public const string StomachKgKey = "stomach_kg";
    public const string EnergyStoreKJKey = "energy_store_kj";
    public const string DigestionUpdatedTickKey = "digestion_updated_tick";
    public const string EnergyStoreDayAgoKJKey = "energy_store_day_ago_kj";
    public const string EnergyStoreDayAgoTickKey = "energy_store_day_ago_tick";

    static readonly string[] Required = { ModuleIds.Needs };
    static readonly string[] Optional = { ModuleIds.Anatomy };
    static readonly string[] Owned =
    {
        StomachKJKey, StomachKgKey, EnergyStoreKJKey, DigestionUpdatedTickKey,
        EnergyStoreDayAgoKJKey, EnergyStoreDayAgoTickKey,
    };

    readonly double _capacityKJ;
    readonly double _energyPerHour;
    readonly double _flowPerHour;
    readonly double _bref;

    double _stomachKJ;
    double _stomachKg;
    double _energyStoreKJ;
    long _digestionTick;
    double _energyStoreDayAgoKJ;
    long _energyStoreDayAgoTick;

    /// <summary>Kadence <c>vyziva</c>: na událost.</summary>
    public static ModuleCadence DefaultCadence => ModuleCadence.OnEvent;

    /// <summary>Deklarace modulu pro druh.</summary>
    public static ModuleDescriptor Descriptor { get; } = new(ModuleIds.Nutrition, DefaultCadence, Required, Optional, Owned);

    /// <summary>Vytvoří modul výživy a připojí zdroj hladu k <paramref name="needs"/>.</summary>
    public VyzivaModule(SpeciesNutrition species, IPotreby needs,
        double? stomachKJ = null, double? stomachKg = null, double? energyStoreKJ = null,
        long? digestionUpdatedTick = null, double? energyStoreDayAgoKJ = null, long? energyStoreDayAgoTick = null)
    {
        ArgumentNullException.ThrowIfNull(species);
        ArgumentNullException.ThrowIfNull(needs);
        if (needs is not PotrebyModule potreby)
            throw new ArgumentException("Modul vyziva vyžaduje PotrebyModule jako IPotreby.", nameof(needs));
        species.ValidateForDigestionModule();
        Species = species;
        Needs = needs;
        _capacityKJ = species.StomachCapacityKJ;
        _energyPerHour = species.EnergyPerGameHour;
        _flowPerHour = species.DigestionFlowKJPerHour;
        _bref = species.EnergyStoreReferenceKJ;

        var explicitState = stomachKJ is not null || energyStoreKJ is not null || digestionUpdatedTick is not null;
        if (explicitState)
        {
            if (stomachKJ is null || energyStoreKJ is null || digestionUpdatedTick is null)
                throw new ArgumentException("Explicitní stav žaludku vyžaduje stomachKJ, energyStoreKJ a digestionUpdatedTick.");
            _stomachKJ = ValidateStomachKJ(stomachKJ.Value);
            _stomachKg = stomachKg ?? 0;
            _energyStoreKJ = ValidateNonNeg(energyStoreKJ.Value, nameof(energyStoreKJ));
            _digestionTick = digestionUpdatedTick.Value;
            if (_digestionTick > potreby.LastUpdateTick)
                throw new ArgumentOutOfRangeException(nameof(digestionUpdatedTick), _digestionTick,
                    "Stav žaludku nesmí být v budoucnosti oproti potreby.LastUpdateTick.");
            if (_digestionTick < potreby.LastUpdateTick)
                AdvanceDigestionTo(potreby.LastUpdateTick);
            _energyStoreDayAgoKJ = energyStoreDayAgoKJ ?? _energyStoreKJ;
            _energyStoreDayAgoTick = energyStoreDayAgoTick ?? Math.Max(0, _digestionTick - ModuleCadence.TicksPerGameHour * 24);
        }
        else
        {
            DigestionMath.SeedFromHunger(potreby.Hunger, _capacityKJ, _bref, out _stomachKJ, out _energyStoreKJ);
            _stomachKg = 0;
            _digestionTick = potreby.LastUpdateTick;
            _energyStoreDayAgoKJ = _energyStoreKJ;
            _energyStoreDayAgoTick = Math.Max(0, _digestionTick - ModuleCadence.TicksPerGameHour * 24);
        }
        if (_energyStoreDayAgoTick > _digestionTick)
            throw new ArgumentOutOfRangeException(nameof(energyStoreDayAgoTick), _energyStoreDayAgoTick,
                "energy_store_day_ago_tick nesmí být za digestion_updated_tick.");

        potreby.ConnectHungerSource(this);
        potreby.SyncHungerFromSource(_digestionTick);
    }

    /// <inheritdoc />
    public string Id => ModuleIds.Nutrition;
    /// <inheritdoc />
    public IReadOnlyCollection<string> RequiredDependencies => Required;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OptionalDependencies => Optional;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OwnedValues => Owned;
    /// <inheritdoc />
    public ModuleCadence Cadence => DefaultCadence;
    /// <inheritdoc />
    public SpeciesNutrition Species { get; }
    /// <inheritdoc />
    public IPotreby Needs { get; }
    /// <inheritdoc />
    public double EnergyStoreReferenceKJ => _bref;
    /// <inheritdoc />
    public double EnergyStoreStartKJ => Species.EnergyStoreStartKJ;

    /// <inheritdoc />
    public double HungerPointsPerKg(double energyKJPer100g)
    {
        if (!double.IsFinite(energyKJPer100g) || energyKJPer100g < 0)
            throw new ArgumentOutOfRangeException(nameof(energyKJPer100g), energyKJPer100g, "Energie musí být ≥ 0.");
        var point = Species.StomachPointKJ;
        if (point <= 0) return 0;
        return energyKJPer100g * 10 / point;
    }

    /// <inheritdoc />
    public double Hunger(long tick) { AdvanceDigestionTo(tick); return DigestionMath.HungerFromState(_stomachKJ, _energyStoreKJ, _capacityKJ, _bref); }

    /// <inheritdoc />
    public double StomachPoints(long tick)
    {
        AdvanceDigestionTo(tick);
        var point = Species.StomachPointKJ;
        return point > 0 ? Math.Clamp(_stomachKJ / point, 0, 50) : 0;
    }

    /// <inheritdoc />
    public double StomachFreePoints(long tick) => Math.Max(0, 50 - StomachPoints(tick));

    /// <inheritdoc />
    public double StomachKJ(long tick) { AdvanceDigestionTo(tick); return _stomachKJ; }

    /// <inheritdoc />
    public double EnergyStoreKJ(long tick) { AdvanceDigestionTo(tick); return _energyStoreKJ; }

    /// <inheritdoc />
    public double EnergyStoreFraction(long tick)
    {
        AdvanceDigestionTo(tick);
        return _bref > 0 ? _energyStoreKJ / _bref : 0;
    }

    /// <inheritdoc />
    public bool IsStarving(long tick) { AdvanceDigestionTo(tick); return _stomachKJ <= 0 && _energyStoreKJ <= 0; }

    /// <inheritdoc />
    public bool IsReserveDeclining(long tick)
    {
        AdvanceDigestionTo(tick);
        RefreshDayAgoSample(tick);
        return _energyStoreKJ < _energyStoreDayAgoKJ - 1e-6;
    }

    /// <inheritdoc />
    public double Eat(long tick, double energyKJPer100g, double massKg, double waterFraction = 0)
    {
        if (!double.IsFinite(energyKJPer100g) || energyKJPer100g < 0) throw new ArgumentOutOfRangeException(nameof(energyKJPer100g), energyKJPer100g, "Energie musí být konečné číslo ≥ 0.");
        if (!double.IsFinite(massKg) || massKg < 0) throw new ArgumentOutOfRangeException(nameof(massKg), massKg, "Hmotnost musí být konečné číslo ≥ 0.");
        if (!double.IsFinite(waterFraction) || waterFraction < 0 || waterFraction > 1) throw new ArgumentOutOfRangeException(nameof(waterFraction), waterFraction, "Podíl vody musí být 0–1.");
        AdvanceDigestionTo(tick);
        var energyKJ = massKg * 10 * energyKJPer100g;
        var free = _capacityKJ - _stomachKJ;
        var accepted = energyKJ < free ? energyKJ : free;
        if (accepted <= 0)
        {
            ApplyWater(tick, massKg, waterFraction);
            if (Needs is PotrebyModule pm) pm.SyncHungerFromSource(tick);
            return 0;
        }
        var absorbedKg = energyKJPer100g > 0 ? accepted / (10 * energyKJPer100g) : 0;
        _stomachKJ += accepted;
        _stomachKg += absorbedKg;
        SnapFull();
        ApplyWater(tick, massKg, waterFraction);
        if (Needs is PotrebyModule potreby) potreby.SyncHungerFromSource(tick);
        return accepted;
    }

    /// <inheritdoc />
    public void Drink(long tick, double volumeMl)
    {
        if (!double.IsFinite(volumeMl) || volumeMl <= 0) throw new ArgumentOutOfRangeException(nameof(volumeMl), volumeMl, "Objem musí být konečné číslo > 0.");
        AdvanceDigestionTo(tick);
        var thirstPoints = volumeMl / Species.DailyWaterNeedMl * Needs.Species.GetDailyGrowthAtAverageActivity(NeedId.Thirst);
        Needs.SatisfyNeed(tick, NeedId.Thirst, thirstPoints);
    }

    /// <inheritdoc />
    double IHungerSource.HungerAt(long tick) => Hunger(tick);

    /// <inheritdoc />
    void IHungerSource.IngestStomachPoints(long tick, double points)
    {
        if (points <= 0 || !double.IsFinite(points)) throw new ArgumentOutOfRangeException(nameof(points), points, "Body žaludku musí být kladné.");
        AdvanceDigestionTo(tick);
        var kJ = points * Species.StomachPointKJ;
        var free = _capacityKJ - _stomachKJ;
        if (kJ > free) kJ = free;
        if (kJ <= 0) return;
        _stomachKJ += kJ;
        SnapFull();
        if (Needs is PotrebyModule pm) pm.SyncHungerFromSource(tick);
    }

    /// <inheritdoc />
    void IHungerSource.AdvanceDigestionTo(long tick) => AdvanceDigestionTo(tick);

    /// <summary>Líný dopočet trávení k tiku (vnitřní, ZASADY_API 1.3: bez nového veřejného členu třídy).</summary>
    void AdvanceDigestionTo(long tick)
    {
        if (tick < _digestionTick)
            throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase trávení.");
        if (tick == _digestionTick) return;
        var gameHours = (tick - _digestionTick) / (double)ModuleCadence.TicksPerGameHour;
        DigestionMath.Advance(ref _stomachKJ, ref _stomachKg, ref _energyStoreKJ, gameHours, _capacityKJ, _energyPerHour, _flowPerHour);
        _digestionTick = tick;
        RefreshDayAgoSample(tick);
    }

    /// <summary>
    /// Plnění oříznuté volným místem skončí přesně na kapacitě: zaokrouhlení
    /// v pohyblivé čárce by jinak nechalo nepatrný hlad i volné místo a krok
    /// by nikdy nepoznal souběh hladu 0 a plného žaludku (plán 6.1).
    /// </summary>
    void SnapFull()
    {
        if (_stomachKJ > _capacityKJ * (1 - 1e-12)) _stomachKJ = _capacityKJ;
    }

    void ApplyWater(long tick, double massKg, double waterFraction)
    {
        var waterMl = massKg * 1000 * waterFraction;
        if (waterMl <= 0) return;
        var thirstPoints = waterMl / Species.DailyWaterNeedMl * Needs.Species.GetDailyGrowthAtAverageActivity(NeedId.Thirst);
        Needs.SatisfyNeed(tick, NeedId.Thirst, thirstPoints);
    }

    void RefreshDayAgoSample(long tick)
    {
        if (tick - _energyStoreDayAgoTick >= ModuleCadence.TicksPerGameHour * 24)
        {
            _energyStoreDayAgoKJ = _energyStoreKJ;
            _energyStoreDayAgoTick = tick;
        }
    }

    double ValidateStomachKJ(double value)
    {
        if (!double.IsFinite(value) || value < 0 || value > _capacityKJ)
            throw new ArgumentOutOfRangeException(nameof(value), value, $"stomach_kj musí být 0 až {_capacityKJ}.");
        return value;
    }

    static double ValidateNonNeg(double value, string name)
    {
        if (!double.IsFinite(value) || value < 0) throw new ArgumentOutOfRangeException(name, value, "Hodnota musí být konečné číslo ≥ 0.");
        return value;
    }
}