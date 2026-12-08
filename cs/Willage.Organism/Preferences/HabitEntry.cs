namespace Willage.Organism.Preferences;

/// <summary>
/// Návyk jedince (docs M07, <c>HabitState</c>): co pravidelně dělá, kde a kdy. Návyk není preference —
/// vzniká opakováním a odkazuje na konkrétní <see cref="HomeSite"/> nebo časové okno.
/// </summary>
public sealed class HabitEntry
{
    /// <summary>Druh návyku z <see cref="HabitCatalog"/>.</summary>
    public string Kind { get; }
    /// <summary>Domovské místo, ke kterému se návyk váže; null = bez místa.</summary>
    public string? HomeSiteId { get; }
    /// <summary>Začátek časového okna (herní hodina 0–24); null = bez okna.</summary>
    public double? StartHour { get; }
    /// <summary>Konec časového okna (herní hodina 0–24); null = bez okna.</summary>
    public double? EndHour { get; }
    /// <summary>Kolikrát se návyk zopakoval.</summary>
    public int Repetitions { get; }
    /// <summary>Síla návyku 0–1 (roste s opakováním).</summary>
    public double Strength { get; }

    /// <summary>Vytvoří a ověří návyk.</summary>
    public HabitEntry(string kind, string? homeSiteId = null, double? startHour = null, double? endHour = null,
        int repetitions = 1, double strength = 0)
    {
        if (!HabitCatalog.IsValidId(kind)) throw new ArgumentException($"Neplatný druh návyku „{kind}“.", nameof(kind));
        if (homeSiteId is not null && !PreferenceDomainCatalog.IsValidId(homeSiteId))
            throw new ArgumentException($"Neplatné id místa „{homeSiteId}“.", nameof(homeSiteId));
        if (startHour is { } s && (!double.IsFinite(s) || s is < 0 or > 24))
            throw new ArgumentOutOfRangeException(nameof(startHour), startHour, "Hodina musí být 0–24.");
        if (endHour is { } e && (!double.IsFinite(e) || e is < 0 or > 24))
            throw new ArgumentOutOfRangeException(nameof(endHour), endHour, "Hodina musí být 0–24.");
        if (repetitions < 1) throw new ArgumentOutOfRangeException(nameof(repetitions), repetitions, "Počet opakování musí být aspoň 1.");
        if (!double.IsFinite(strength) || strength is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(strength), strength, "Síla návyku musí být 0–1.");
        Kind = kind;
        HomeSiteId = homeSiteId;
        StartHour = startHour;
        EndHour = endHour;
        Repetitions = repetitions;
        Strength = strength;
    }

    /// <summary>Je to tentýž návyk (druh, místo, okno)?</summary>
    /// <param name="other">Druhý návyk.</param>
    public bool IsSameAs(HabitEntry other)
        => string.Equals(Kind, other.Kind, StringComparison.Ordinal)
        && string.Equals(HomeSiteId, other.HomeSiteId, StringComparison.Ordinal)
        && Nullable.Equals(StartHour, other.StartHour)
        && Nullable.Equals(EndHour, other.EndHour);

    /// <summary>Stejný návyk po dalším opakování (síla roste k 1).</summary>
    /// <param name="repetitionsForFullStrength">Počet opakování pro plnou sílu.</param>
    public HabitEntry Reinforced(int repetitionsForFullStrength)
    {
        var repetitions = Repetitions + 1;
        var strength = Math.Min(1.0, repetitions / (double)Math.Max(1, repetitionsForFullStrength));
        return new HabitEntry(Kind, HomeSiteId, StartHour, EndHour, repetitions, strength);
    }
}
