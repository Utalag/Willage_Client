namespace Willage.Organism.Nutrition;

/// <summary>Výpočty žaludku a zásobníku energie (sekce 5.7 plánu M06 řez 5).</summary>
internal static class DigestionMath
{
    /// <summary>Násobicí tvar hladu 0 až 100 (R5-32, R5-52).</summary>
    public static double HungerFromState(double stomachKJ, double energyStoreKJ, double capacityKJ, double bref)
    {
        if (capacityKJ <= 0 || bref <= 0) return 100;
        var stomachFactor = 1 - stomachKJ / capacityKJ;
        if (stomachFactor < 0) stomachFactor = 0;
        var reserveFactor = 50 + 50 * Math.Max(0, 1 - energyStoreKJ / bref);
        return Math.Clamp(stomachFactor * reserveFactor, 0, 100);
    }

    /// <summary>Seed ze signálu hladu v <c>potreby</c> (R5-42, mapování s Bref).</summary>
    public static void SeedFromHunger(double hunger, double capacityKJ, double bref,
        out double stomachKJ, out double energyStoreKJ)
    {
        hunger = Math.Clamp(hunger, 0, 100);
        if (hunger <= 50)
        {
            energyStoreKJ = bref;
            stomachKJ = capacityKJ * (1 - hunger / 50);
        }
        else
        {
            stomachKJ = 0;
            energyStoreKJ = bref * (1 - (hunger - 50) / 50);
            if (energyStoreKJ < 0) energyStoreKJ = 0;
        }
    }

    /// <summary>Líné trávení po částech lineární po dobu <paramref name="gameHours"/>.</summary>
    public static void Advance(ref double stomachKJ, ref double stomachKg, ref double energyStoreKJ,
        double gameHours, double capacityKJ, double energyPerHour, double flowPerHour)
    {
        if (gameHours <= 0 || !double.IsFinite(gameHours)) return;
        var remaining = gameHours;
        while (remaining > 0)
        {
            if (stomachKJ > 0 && flowPerHour > 0)
            {
                var hoursToEmpty = stomachKJ / flowPerHour;
                var step = remaining < hoursToEmpty ? remaining : hoursToEmpty;
                var removed = flowPerHour * step;
                var ratio = stomachKJ > 0 ? removed / stomachKJ : 0;
                stomachKJ -= removed;
                if (stomachKg > 0) stomachKg *= 1 - ratio;
                if (stomachKJ < 0) stomachKJ = 0;
                if (stomachKg < 0) stomachKg = 0;
                energyStoreKJ += removed - energyPerHour * step;
                remaining -= step;
            }
            else
            {
                energyStoreKJ -= energyPerHour * remaining;
                remaining = 0;
            }
            if (energyStoreKJ < 0) energyStoreKJ = 0;
        }
    }
}