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
    /// <summary>Kapacita žaludku (kJ); jen uložené pole, bez trávení.</summary>
    public double StomachCapacityKJ { get; }
    /// <summary>Startovací rezerva energie ve dnech (R5-52 b A); volitelné do fáze 5B.</summary>
    public double? EnergyStoreDays { get; }
    /// <summary>Dolní mez optima rezervy ve dnech (R5-52 c A); bez dat platí <see cref="EnergyStoreDays"/>.</summary>
    public double? EnergyStoreMinDays { get; }
    /// <summary>Horní mez optima rezervy ve dnech (R5-52 c A); v řezu 5 jen datum, nečte se v kódu.</summary>
    public double? EnergyStoreMaxDays { get; }

    /// <summary>Vytvoří definici výživy.</summary>
    public SpeciesNutrition(DietType dietType, double dailyEnergyNeedKJ, double dailyWaterNeedMl, double stomachCapacityKJ,
        double? energyStoreDays = null, double? energyStoreMinDays = null, double? energyStoreMaxDays = null)
    {
        if (!Enum.IsDefined(dietType)) throw new ArgumentOutOfRangeException(nameof(dietType), dietType, "Neznámý typ stravy.");
        DailyEnergyNeedKJ = ValidatePositive(dailyEnergyNeedKJ, nameof(dailyEnergyNeedKJ));
        DailyWaterNeedMl = ValidatePositive(dailyWaterNeedMl, nameof(dailyWaterNeedMl));
        StomachCapacityKJ = ValidatePositive(stomachCapacityKJ, nameof(stomachCapacityKJ));
        EnergyStoreDays = ValidateOptionalPositive(energyStoreDays, nameof(energyStoreDays));
        EnergyStoreMinDays = ValidateOptionalPositive(energyStoreMinDays, nameof(energyStoreMinDays));
        EnergyStoreMaxDays = ValidateOptionalPositive(energyStoreMaxDays, nameof(energyStoreMaxDays));
        if (EnergyStoreMinDays is { } min && EnergyStoreMaxDays is { } max && min > max)
            throw new ArgumentOutOfRangeException(nameof(energyStoreMaxDays), max,
                "Horní mez optima rezervy musí být ≥ dolní meze.");
        DietType = dietType;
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
