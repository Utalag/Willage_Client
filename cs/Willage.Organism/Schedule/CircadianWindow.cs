namespace Willage.Organism.Schedule;

/// <summary>
/// Okno bdělosti v cirkadiánním profilu: od <see cref="StartHour"/> do <see cref="EndHour"/> (herní hodiny 0–24).
/// Když je začátek větší než konec, okno přechází přes půlnoc (např. 20 → 6).
/// </summary>
public readonly record struct CircadianWindow
{
    /// <summary>Začátek okna (herní hodina 0–24).</summary>
    public double StartHour { get; }
    /// <summary>Konec okna (herní hodina 0–24).</summary>
    public double EndHour { get; }
    /// <summary>Úroveň bdělosti v okně 0–1.</summary>
    public double Activity { get; }

    /// <summary>Vytvoří a ověří okno bdělosti.</summary>
    /// <param name="startHour">Začátek okna (0–24).</param>
    /// <param name="endHour">Konec okna (0–24).</param>
    /// <param name="activity">Úroveň bdělosti 0–1.</param>
    public CircadianWindow(double startHour, double endHour, double activity = 1.0)
    {
        if (!double.IsFinite(startHour) || startHour is < 0 or > 24)
            throw new ArgumentOutOfRangeException(nameof(startHour), startHour, "Začátek okna musí být 0–24.");
        if (!double.IsFinite(endHour) || endHour is < 0 or > 24)
            throw new ArgumentOutOfRangeException(nameof(endHour), endHour, "Konec okna musí být 0–24.");
        if (!double.IsFinite(activity) || activity is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(activity), activity, "Úroveň bdělosti musí být 0–1.");
        StartHour = startHour;
        EndHour = endHour;
        Activity = activity;
    }

    /// <summary>Je daná herní hodina v okně? Okno přes půlnoc se bere jako dvě části.</summary>
    /// <param name="hour">Herní hodina 0–24.</param>
    public bool Contains(double hour)
    {
        if (StartHour <= EndHour) return hour >= StartHour && hour < EndHour;
        return hour >= StartHour || hour < EndHour;
    }
}
