namespace Willage.Organism.Schedule;

/// <summary>
/// Definice rozvrhu druhu (<c>rozvrh.definice</c>): hrubý <see cref="ActivityPeriod"/>, cirkadiánní okna a pravidla spánku.
/// Pravidla „spát jednou denně, je-li aspoň unavená, dvakrát“ a „po 24 hodinách bez spánku se nicnedělání počítá
/// jako procházka“ jsou odsouhlasená (M03 docs), ale v M03/M06 zůstala odložená; tady se implementují.
/// </summary>
public sealed class SpeciesSchedule
{
    /// <summary>Hrubý rytmus druhu.</summary>
    public ActivityPeriod Period { get; }
    /// <summary>Okna bdělosti; null = výchozí okna z <see cref="CircadianProfile.ForPeriod"/>.</summary>
    public CircadianProfile Circadian { get; }
    /// <summary>
    /// Násobič hodnoty činnosti mimo okno bdělosti. PRACOVNÍ HODNOTA – nerozhodnuto Janem (docs M07 žádné číslo neuvádějí).
    /// </summary>
    public double InactiveValueFactor { get; }
    /// <summary>Kolikrát denně smí jedinec spát (pravidlo odsouhlasené Janem: jednou denně).</summary>
    public int SleepsPerDay { get; }
    /// <summary>Kolikrát denně smí spát, je-li aspoň unavená (pravidlo odsouhlasené Janem: dvakrát).</summary>
    public int SleepsPerDayWhenTired { get; }
    /// <summary>Po kolika herních hodinách bez spánku se nicnedělání počítá jako procházka (pravidlo odsouhlasené Janem: 24 h).</summary>
    public double HoursWithoutSleepForWalk { get; }

    /// <summary>Vytvoří a ověří definici rozvrhu druhu.</summary>
    /// <param name="period">Hrubý rytmus druhu.</param>
    /// <param name="circadian">Okna bdělosti; null = výchozí podle rytmu.</param>
    /// <param name="inactiveValueFactor">Násobič hodnoty činnosti mimo bdělost (0–1).</param>
    /// <param name="sleepsPerDay">Spánků za den (alespoň 1).</param>
    /// <param name="sleepsPerDayWhenTired">Spánků za den u unaveného jedince (alespoň tolik co <paramref name="sleepsPerDay"/>).</param>
    /// <param name="hoursWithoutSleepForWalk">Hodiny bez spánku, po kterých je nicnedělání procházka (kladné).</param>
    public SpeciesSchedule(
        ActivityPeriod period,
        CircadianProfile? circadian = null,
        double inactiveValueFactor = 0.5,
        int sleepsPerDay = 1,
        int sleepsPerDayWhenTired = 2,
        double hoursWithoutSleepForWalk = 24)
    {
        if (!Enum.IsDefined(period)) throw new ArgumentOutOfRangeException(nameof(period), period, "Neznámý rytmus aktivity.");
        if (!double.IsFinite(inactiveValueFactor) || inactiveValueFactor is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(inactiveValueFactor), inactiveValueFactor, "Násobič musí být 0–1.");
        if (sleepsPerDay < 1) throw new ArgumentOutOfRangeException(nameof(sleepsPerDay), sleepsPerDay, "Spánků za den musí být aspoň 1.");
        if (sleepsPerDayWhenTired < sleepsPerDay)
            throw new ArgumentOutOfRangeException(nameof(sleepsPerDayWhenTired), sleepsPerDayWhenTired, "Unavený jedinec smí spát aspoň tolikrát jako odpočatý.");
        if (!double.IsFinite(hoursWithoutSleepForWalk) || hoursWithoutSleepForWalk <= 0)
            throw new ArgumentOutOfRangeException(nameof(hoursWithoutSleepForWalk), hoursWithoutSleepForWalk, "Hodiny musí být kladné číslo.");
        Period = period;
        Circadian = circadian ?? CircadianProfile.ForPeriod(period);
        InactiveValueFactor = inactiveValueFactor;
        SleepsPerDay = sleepsPerDay;
        SleepsPerDayWhenTired = sleepsPerDayWhenTired;
        HoursWithoutSleepForWalk = hoursWithoutSleepForWalk;
    }
}
