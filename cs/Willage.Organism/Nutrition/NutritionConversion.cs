using Willage.Organism.Needs;

namespace Willage.Organism.Nutrition;

/// <summary>Převody výživy podle RULE.M03.EatConversion (řez 5A: Feed bez žaludku).</summary>
internal static class NutritionConversion
{
    /// <summary>
    /// Body hladu snížené za jeden kg potravy o energii <paramref name="energyKJPer100g"/>
    /// pro druh s denní potřebou <paramref name="dailyEnergyNeedKJ"/> a růstem hladu
    /// <paramref name="dailyHungerGrowth"/> (RULE.M03.EatConversion).
    /// </summary>
    public static double HungerPointsPerKg(double energyKJPer100g, double dailyEnergyNeedKJ, double dailyHungerGrowth)
    {
        if (!double.IsFinite(energyKJPer100g) || energyKJPer100g < 0)
            throw new ArgumentOutOfRangeException(nameof(energyKJPer100g), energyKJPer100g,
                "Energie potravy musí být konečné číslo ≥ 0.");
        if (!double.IsFinite(dailyEnergyNeedKJ) || dailyEnergyNeedKJ <= 0)
            throw new ArgumentOutOfRangeException(nameof(dailyEnergyNeedKJ), dailyEnergyNeedKJ,
                "Denní energetická potřeba musí být konečné číslo > 0.");
        if (!double.IsFinite(dailyHungerGrowth) || dailyHungerGrowth < 0)
            throw new ArgumentOutOfRangeException(nameof(dailyHungerGrowth), dailyHungerGrowth,
                "Denní růst hladu musí být konečné číslo ≥ 0.");
        return energyKJPer100g * 10 * dailyHungerGrowth / dailyEnergyNeedKJ;
    }

    /// <summary>Zkratka pro <see cref="HungerPointsPerKg"/> z dat druhu a energie potravy.</summary>
    public static double HungerPointsPerKg(SpeciesNutrition species, SpeciesNeeds needs, double energyKJPer100g)
        => HungerPointsPerKg(energyKJPer100g, species.DailyEnergyNeedKJ,
            needs.GetDailyGrowthAtAverageActivity(NeedId.Hunger));
}