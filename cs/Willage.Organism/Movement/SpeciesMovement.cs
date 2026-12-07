namespace Willage.Organism.Movement;

/// <summary>Definice pohybu druhu (M05): rychlosti, násobiče a nabízené způsoby.</summary>
public sealed class SpeciesMovement
{
    const double SpeedTolerance = 1e-6;

    /// <summary>Štítek skupiny pohybu bez herní váhy (např. <c>zver</c>, <c>humanoid</c>).</summary>
    public string MovementGroup { get; }
    /// <summary>Základ pohyblivosti druhu pro výpočet <c>P</c> (pracovní hodnoty referenčních tvorů).</summary>
    public int BaseMobility { get; }
    /// <summary>Rychlost plížení (m/s, reálná sekunda).</summary>
    public double SneakSpeedMS { get; }
    /// <summary>Rychlost chůze (m/s).</summary>
    public double WalkSpeedMS { get; }
    /// <summary>Rychlost běhu (m/s).</summary>
    public double RunSpeedMS { get; }
    /// <summary>Násobič sprintu vůči <see cref="RunSpeedMS"/> (&gt; 1).</summary>
    public double SprintSpeedMult { get; }
    /// <summary>Násobič poklusu vůči <see cref="WalkSpeedMS"/> (&gt; 1, mezi chůzí a během).</summary>
    public double TrotSpeedMult { get; }
    /// <summary>Násobič plazení vůči <see cref="SneakSpeedMS"/> (0, 1); plazení je nejpomalejší způsob, pod plížením.</summary>
    public double CrawlSpeedMult { get; }
    /// <summary>Způsoby, které druh umí (podmnožina <see cref="MovementMode"/>).</summary>
    public IReadOnlyList<MovementMode> AvailableModes { get; }

    readonly HashSet<MovementMode> _available;

    /// <summary>Vytvoří definici pohybu druhu.</summary>
    public SpeciesMovement(
        string movementGroup,
        int baseMobility,
        double sneakSpeedMs,
        double walkSpeedMs,
        double runSpeedMs,
        double sprintSpeedMult,
        double trotSpeedMult,
        double crawlSpeedMult,
        IReadOnlyList<MovementMode> availableModes)
    {
        if (string.IsNullOrWhiteSpace(movementGroup)) throw new ArgumentException("Skupina pohybu nesmí být prázdná.", nameof(movementGroup));
        MovementGroup = movementGroup;
        BaseMobility = baseMobility;
        SneakSpeedMS = ValidateSpeed(sneakSpeedMs, nameof(sneakSpeedMs));
        WalkSpeedMS = ValidateSpeed(walkSpeedMs, nameof(walkSpeedMs));
        RunSpeedMS = ValidateSpeed(runSpeedMs, nameof(runSpeedMs));
        SprintSpeedMult = ValidateMultGreaterThanOne(sprintSpeedMult, nameof(sprintSpeedMult));
        TrotSpeedMult = ValidateMultGreaterThanOne(trotSpeedMult, nameof(trotSpeedMult));
        CrawlSpeedMult = ValidateCrawlMult(crawlSpeedMult, nameof(crawlSpeedMult));
        ArgumentNullException.ThrowIfNull(availableModes);
        if (availableModes.Count == 0) throw new ArgumentException("AvailableModes nesmí být prázdné.", nameof(availableModes));
        if (availableModes.Count != availableModes.Distinct().Count())
            throw new ArgumentException("AvailableModes nesmí obsahovat duplicity.", nameof(availableModes));
        foreach (var mode in availableModes)
        {
            if (!Enum.IsDefined(mode))
                throw new ArgumentException($"AvailableModes obsahuje neplatný způsob „{mode}“.", nameof(availableModes));
        }

        if (sneakSpeedMs > walkSpeedMs + SpeedTolerance)
            throw new ArgumentException("Plížení nesmí být rychlejší než chůze (Sneak ≤ Walk).", nameof(sneakSpeedMs));
        var trotSpeed = walkSpeedMs * trotSpeedMult;
        if (trotSpeed >= runSpeedMs - SpeedTolerance)
            throw new ArgumentException("Poklus musí být pomalejší než běh (Walk × Trot < Run).", nameof(trotSpeedMult));
        AvailableModes = availableModes.ToList().AsReadOnly();
        _available = AvailableModes.ToHashSet();
    }

    /// <summary>Je způsob u druhu nabízen?</summary>
    public bool Offers(MovementMode mode) => _available.Contains(mode);

    static double ValidateSpeed(double value, string name)
    {
        if (!double.IsFinite(value) || value <= 0) throw new ArgumentOutOfRangeException(name, value, "Rychlost musí být konečné číslo > 0.");
        return value;
    }

    static double ValidateMultGreaterThanOne(double value, string name)
    {
        if (!double.IsFinite(value) || value <= 1) throw new ArgumentOutOfRangeException(name, value, "Násobič musí být > 1.");
        return value;
    }

    static double ValidateCrawlMult(double value, string name)
    {
        if (!double.IsFinite(value) || value <= 0 || value >= 1) throw new ArgumentOutOfRangeException(name, value, "CrawlSpeedMult musí být v intervalu (0, 1).");
        return value;
    }
}