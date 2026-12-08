namespace Willage.Organism.Schedule;

/// <summary>
/// Cirkadiánní profil druhu: okna bdělosti a odpočinku, která zpřesňují hrubý <see cref="ActivityPeriod"/>.
/// Čísla oken v docs M07 chybí („Čísla oken doplnit“), proto jsou výchozí okna v <see cref="ForPeriod"/> PRACOVNÍ HODNOTA – nerozhodnuto Janem.
/// </summary>
public sealed class CircadianProfile
{
    /// <summary>Okna bdělosti.</summary>
    public IReadOnlyList<CircadianWindow> AwakeWindows { get; }

    /// <summary>Vytvoří profil z oken bdělosti; prázdný seznam znamená, že jedinec nikdy nespí (bdí pořád).</summary>
    /// <param name="awakeWindows">Okna bdělosti.</param>
    public CircadianProfile(IEnumerable<CircadianWindow> awakeWindows)
    {
        ArgumentNullException.ThrowIfNull(awakeWindows);
        AwakeWindows = awakeWindows.ToList().AsReadOnly();
    }

    /// <summary>Je jedinec v danou herní hodinu vzhůru?</summary>
    /// <param name="hour">Herní hodina 0–24.</param>
    public bool IsAwakeAt(double hour)
    {
        foreach (var window in AwakeWindows)
            if (window.Contains(hour)) return true;
        return AwakeWindows.Count == 0;
    }

    /// <summary>Úroveň bdělosti v danou herní hodinu (0 = odpočinek; při překryvu oken se bere maximum).</summary>
    /// <param name="hour">Herní hodina 0–24.</param>
    public double GetActivityAt(double hour)
    {
        var activity = 0.0;
        var any = false;
        foreach (var window in AwakeWindows)
            if (window.Contains(hour) && (!any || window.Activity > activity)) { activity = window.Activity; any = true; }
        return any ? activity : (AwakeWindows.Count == 0 ? 1.0 : 0.0);
    }

    /// <summary>
    /// Výchozí okna bdělosti pro hrubý rytmus druhu. PRACOVNÍ HODNOTA – nerozhodnuto Janem: docs M07 uvádějí jen
    /// „okna bdělosti pro denní / noční / soumračný druh“ jako otevřenou otázku.
    /// </summary>
    /// <param name="period">Hrubý rytmus druhu.</param>
    public static CircadianProfile ForPeriod(ActivityPeriod period) => period switch
    {
        ActivityPeriod.Diurnal => new CircadianProfile(new[] { new CircadianWindow(6, 20) }),
        ActivityPeriod.Nocturnal => new CircadianProfile(new[] { new CircadianWindow(20, 6) }),
        ActivityPeriod.Crepuscular => new CircadianProfile(new[] { new CircadianWindow(4, 8), new CircadianWindow(18, 22) }),
        ActivityPeriod.Cathemeral => new CircadianProfile(new[] { new CircadianWindow(0, 24) }),
        _ => throw new ArgumentOutOfRangeException(nameof(period), period, "Neznámý rytmus aktivity."),
    };
}
