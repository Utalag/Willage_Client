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

    /// <summary>Vytvoří definici výživy.</summary>
    public SpeciesNutrition(DietType dietType, double dailyEnergyNeedKJ, double dailyWaterNeedMl, double stomachCapacityKJ)
    {
        if (!Enum.IsDefined(dietType)) throw new ArgumentOutOfRangeException(nameof(dietType), dietType, "Neznámý typ stravy.");
        DailyEnergyNeedKJ = ValidatePositive(dailyEnergyNeedKJ, nameof(dailyEnergyNeedKJ));
        DailyWaterNeedMl = ValidatePositive(dailyWaterNeedMl, nameof(dailyWaterNeedMl));
        StomachCapacityKJ = ValidatePositive(stomachCapacityKJ, nameof(stomachCapacityKJ));
        DietType = dietType;
    }

    static double ValidatePositive(double value, string name)
    {
        if (!double.IsFinite(value) || value <= 0) throw new ArgumentOutOfRangeException(name, value, "Hodnota musí být konečné číslo > 0.");
        return value;
    }
}
