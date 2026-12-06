namespace Willage.Organism.Needs;

/// <summary>Záznam profilu potřeby druhu (váhy pro M06, v M03 jen aktivace slotu).</summary>
public sealed class NeedProfileEntry
{
    /// <summary>Která potřeba.</summary>
    public NeedId Need { get; }
    /// <summary>Důležitost (M06).</summary>
    public double Importance { get; }
    /// <summary>Citlivost (M06).</summary>
    public double Sensitivity { get; }
    /// <summary>Je potřeba u tohoto druhu aktivní?</summary>
    public bool IsActive { get; }

    /// <summary>Vytvoří záznam profilu.</summary>
    public NeedProfileEntry(NeedId need, double importance, double sensitivity, bool isActive)
    {
        if (!double.IsFinite(importance) || importance < 0) throw new ArgumentOutOfRangeException(nameof(importance), importance, "Důležitost musí být konečné číslo ≥ 0.");
        if (!double.IsFinite(sensitivity) || sensitivity < 0) throw new ArgumentOutOfRangeException(nameof(sensitivity), sensitivity, "Citlivost musí být konečné číslo ≥ 0.");
        Need = need;
        Importance = importance;
        Sensitivity = sensitivity;
        IsActive = isActive;
    }
}
