namespace Willage.Organism.Preferences;

/// <summary>
/// Preference vyměšování (docs M07, <c>EliminationPreferences</c>): jen chování. Fyzický objekt výkalu se nezavádí,
/// dokud nemá herní význam; značkování teritoria zůstává jako signál.
/// </summary>
public sealed class EliminationPreferences
{
    /// <summary>Preferovaný podklad (katalogový id, např. <c>trava</c>).</summary>
    public string PreferredSubstrate { get; }
    /// <summary>Preferované krytí 0–1.</summary>
    public double PreferredCover { get; }
    /// <summary>Preferovaná vzdálenost od domovského místa (m).</summary>
    public double PreferredDistanceFromHomeM { get; }
    /// <summary>Vyhýbá se místu, kde jí?</summary>
    public bool AvoidFoodArea { get; }
    /// <summary>Vyhýbá se místu, kde spí?</summary>
    public bool AvoidSleepArea { get; }
    /// <summary>Soukromí 0–1.</summary>
    public double Privacy { get; }
    /// <summary>Chová se při vyměšování skupinově?</summary>
    public bool GroupBehavior { get; }
    /// <summary>Značkuje teritorium pachem?</summary>
    public bool ScentMarking { get; }

    /// <summary>Vytvoří a ověří preferenci vyměšování.</summary>
    public EliminationPreferences(string preferredSubstrate, double preferredCover = 0.5, double preferredDistanceFromHomeM = 10,
        bool avoidFoodArea = true, bool avoidSleepArea = true, double privacy = 0.5, bool groupBehavior = false, bool scentMarking = false)
    {
        if (!PreferenceDomainCatalog.IsValidId(preferredSubstrate))
            throw new ArgumentException($"Neplatný podklad „{preferredSubstrate}“.", nameof(preferredSubstrate));
        if (!double.IsFinite(preferredCover) || preferredCover is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(preferredCover), preferredCover, "Krytí musí být 0–1.");
        if (!double.IsFinite(preferredDistanceFromHomeM) || preferredDistanceFromHomeM < 0)
            throw new ArgumentOutOfRangeException(nameof(preferredDistanceFromHomeM), preferredDistanceFromHomeM, "Vzdálenost musí být ≥ 0.");
        if (!double.IsFinite(privacy) || privacy is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(privacy), privacy, "Soukromí musí být 0–1.");
        PreferredSubstrate = preferredSubstrate;
        PreferredCover = preferredCover;
        PreferredDistanceFromHomeM = preferredDistanceFromHomeM;
        AvoidFoodArea = avoidFoodArea;
        AvoidSleepArea = avoidSleepArea;
        Privacy = privacy;
        GroupBehavior = groupBehavior;
        ScentMarking = scentMarking;
    }
}
