namespace Willage.Organism.Preferences;

/// <summary>
/// Preference spánku (docs M07, <c>SleepPreferences</c>): délka, souvislost a citlivost na rušení.
/// <c>Sleep</c> (deficit) ≠ <c>Rest</c> (ležení bez spánku) — obojí řeší M03, tady jen chování.
/// </summary>
public sealed class SleepPreferences
{
    /// <summary>Nejkratší spánek (herní hodiny).</summary>
    public double SleepDurationMinHours { get; }
    /// <summary>Nejdelší spánek (herní hodiny).</summary>
    public double SleepDurationMaxHours { get; }
    /// <summary>Spí jedinec souvisle, nebo po kratších úsecích?</summary>
    public bool Continuous { get; }
    /// <summary>Citlivost na hluk 0–1.</summary>
    public double NoiseSensitivity { get; }
    /// <summary>Citlivost na světlo 0–1.</summary>
    public double LightSensitivity { get; }
    /// <summary>Spí jedinec ve skupině?</summary>
    public bool Group { get; }

    /// <summary>Vytvoří a ověří preferenci spánku.</summary>
    public SleepPreferences(double sleepDurationMinHours = 4, double sleepDurationMaxHours = 10, bool continuous = true,
        double noiseSensitivity = 0.5, double lightSensitivity = 0.5, bool group = false)
    {
        if (!double.IsFinite(sleepDurationMinHours) || sleepDurationMinHours <= 0)
            throw new ArgumentOutOfRangeException(nameof(sleepDurationMinHours), sleepDurationMinHours, "Délka musí být kladné číslo.");
        if (!double.IsFinite(sleepDurationMaxHours) || sleepDurationMaxHours < sleepDurationMinHours)
            throw new ArgumentOutOfRangeException(nameof(sleepDurationMaxHours), sleepDurationMaxHours, "Horní mez nesmí být menší než dolní.");
        if (!double.IsFinite(noiseSensitivity) || noiseSensitivity is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(noiseSensitivity), noiseSensitivity, "Citlivost musí být 0–1.");
        if (!double.IsFinite(lightSensitivity) || lightSensitivity is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(lightSensitivity), lightSensitivity, "Citlivost musí být 0–1.");
        SleepDurationMinHours = sleepDurationMinHours;
        SleepDurationMaxHours = sleepDurationMaxHours;
        Continuous = continuous;
        NoiseSensitivity = noiseSensitivity;
        LightSensitivity = lightSensitivity;
        Group = group;
    }
}
