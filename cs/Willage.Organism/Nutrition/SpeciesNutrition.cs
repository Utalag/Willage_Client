namespace Willage.Organism.Nutrition;

/// <summary>Definice výživy druhu (sdílený neměnný objekt).</summary>
public sealed class SpeciesNutrition
{
    /// <summary>Typ stravy.</summary>
    public DietType DietType { get; }
    /// <summary>Denní energetická potřeba (kJ).</summary>
    public double DailyEnergyNeedKJ { get; }
    /// <summary>Celková denní potřeba vody v ml (pití i voda v potravě).</summary>
    public double DailyWaterNeedMl { get; }
    /// <summary>Kapacita žaludku (kJ); C = E · b v řezu 5.</summary>
    public double StomachCapacityKJ { get; }
    /// <summary>Startovací rezerva energie ve dnech (R5-52 b A).</summary>
    public double? EnergyStoreDays { get; }
    /// <summary>Dolní mez optima rezervy ve dnech (R5-52 c A); bez dat platí <see cref="EffectiveEnergyStoreDays"/>.</summary>
    public double? EnergyStoreMinDays { get; }
    /// <summary>Horní mez optima rezervy ve dnech (R5-52 c A); v řezu 5 jen datum, nečte se v kódu.</summary>
    public double? EnergyStoreMaxDays { get; }
    /// <summary>Doba vyprázdnění žaludku při průtoku T (herní hodiny).</summary>
    public double? StomachEmptyingHours { get; }
    /// <summary>Rychlost žraní v kJ za herní hodinu (R5-50 A).</summary>
    public double? IntakeRateKJPerHour { get; }

    /// <summary>Energie za herní hodinu e = E / 24.</summary>
    internal double EnergyPerGameHour => DailyEnergyNeedKJ / 24;

    /// <summary>Startovací rezerva ve dnech; bez dat se nečte.</summary>
    internal double? EffectiveEnergyStoreDays => EnergyStoreDays;

    /// <summary>Dolní mez optima rezervy ve dnech pro Bref.</summary>
    internal double EffectiveEnergyStoreMinDays =>
        EnergyStoreMinDays ?? EnergyStoreDays
        ?? throw new InvalidOperationException("Chybí EnergyStoreDays pro výpočet Bref.");

    /// <summary>Reference deficitu rezervy Bref = E · dolní mez (R5-52 a A).</summary>
    internal double EnergyStoreReferenceKJ => DailyEnergyNeedKJ * EffectiveEnergyStoreMinDays;

    /// <summary>Startovací rezerva energie E · d (R5-52 b A).</summary>
    internal double EnergyStoreStartKJ
    {
        get
        {
            var d = EffectiveEnergyStoreDays
                    ?? throw new InvalidOperationException("Chybí EnergyStoreDays pro startovací rezervu.");
            return DailyEnergyNeedKJ * d;
        }
    }

    /// <summary>Průtok trávení r = C / T (kJ/h).</summary>
    internal double DigestionFlowKJPerHour
    {
        get
        {
            var t = StomachEmptyingHours
                    ?? throw new InvalidOperationException("Chybí StomachEmptyingHours pro průtok trávení.");
            return StomachCapacityKJ / t;
        }
    }

    /// <summary>Poměr průtoku k výdeji f = r / e (varování v datech, R5-48).</summary>
    public double? IntakeFlowRatio
    {
        get
        {
            if (IntakeRateKJPerHour is not { } rate) return null;
            var e = EnergyPerGameHour;
            if (e <= 0) return null;
            return DigestionFlowKJPerHour / e;
        }
    }

    /// <summary>Bod žaludku v kJ: C / 50.</summary>
    internal double StomachPointKJ => StomachCapacityKJ / 50;

    /// <summary>Vytvoří definici výživy.</summary>
    public SpeciesNutrition(DietType dietType, double dailyEnergyNeedKJ, double dailyWaterNeedMl, double stomachCapacityKJ,
        double? energyStoreDays = null, double? energyStoreMinDays = null, double? energyStoreMaxDays = null,
        double? stomachEmptyingHours = null, double? intakeRateKJPerHour = null)
    {
        if (!Enum.IsDefined(dietType)) throw new ArgumentOutOfRangeException(nameof(dietType), dietType, "Neznámý typ stravy.");
        DailyEnergyNeedKJ = ValidatePositive(dailyEnergyNeedKJ, nameof(dailyEnergyNeedKJ));
        DailyWaterNeedMl = ValidatePositive(dailyWaterNeedMl, nameof(dailyWaterNeedMl));
        StomachCapacityKJ = ValidatePositive(stomachCapacityKJ, nameof(stomachCapacityKJ));
        EnergyStoreDays = ValidateOptionalPositive(energyStoreDays, nameof(energyStoreDays));
        EnergyStoreMinDays = ValidateOptionalPositive(energyStoreMinDays, nameof(energyStoreMinDays));
        EnergyStoreMaxDays = ValidateOptionalPositive(energyStoreMaxDays, nameof(energyStoreMaxDays));
        StomachEmptyingHours = ValidateOptionalPositive(stomachEmptyingHours, nameof(stomachEmptyingHours));
        IntakeRateKJPerHour = ValidateOptionalPositive(intakeRateKJPerHour, nameof(intakeRateKJPerHour));
        if (EnergyStoreMinDays is { } min && EnergyStoreMaxDays is { } max && min > max)
            throw new ArgumentOutOfRangeException(nameof(energyStoreMaxDays), max,
                "Horní mez optima rezervy musí být ≥ dolní meze.");
        DietType = dietType;
    }

    /// <summary>Ověří pole povinná pro druh s modulem <c>vyziva</c> (7.1, R5-50 S-03).</summary>
    internal void ValidateForDigestionModule()
    {
        if (EnergyStoreDays is null)
            throw new InvalidOperationException("SpeciesNutrition.EnergyStoreDays je povinné pro modul vyziva.");
        if (StomachEmptyingHours is null)
            throw new InvalidOperationException("SpeciesNutrition.StomachEmptyingHours je povinné pro modul vyziva.");
        if (IntakeRateKJPerHour is not { } rate)
            throw new InvalidOperationException("SpeciesNutrition.IntakeRateKJPerHour je povinné pro modul vyziva.");
        var flow = DigestionFlowKJPerHour;
        if (rate <= flow)
            throw new InvalidOperationException(
                $"IntakeRateKJPerHour ({rate}) musí být > C/T ({flow}).");
    }

    static double? ValidateOptionalPositive(double? value, string name)
    {
        if (value is null) return null;
        if (!double.IsFinite(value.Value) || value.Value <= 0)
            throw new ArgumentOutOfRangeException(name, value, "Hodnota musí být konečné číslo > 0.");
        return value;
    }

    static double ValidatePositive(double value, string name)
    {
        if (!double.IsFinite(value) || value <= 0) throw new ArgumentOutOfRangeException(name, value, "Hodnota musí být konečné číslo > 0.");
        return value;
    }
}