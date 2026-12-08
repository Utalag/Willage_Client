namespace Willage.Organism.Psychology;

/// <summary>
/// Definice přesvědčení druhu (<c>presvedceni.definice</c>, docs M10: „<c>Conviction</c> výchozí“).
/// U zvěře je výchozí <c>Conviction</c> 0 (docs M10).
/// </summary>
public sealed class SpeciesConviction
{
    /// <summary>Výchozí přesvědčení jedince −100…+100.</summary>
    public double DefaultConviction { get; }
    /// <summary>Zapojuje druh přesvědčení? PRACOVNÍ HODNOTA – nerozhodnuto Janem (docs M10: otevřená otázka „zda zvěř vždy zapojuje <c>Conviction</c>“).</summary>
    public bool IsActive { get; }

    /// <summary>Výchozí definice: přesvědčení 0, aktivní.</summary>
    public static SpeciesConviction Default { get; } = new();

    /// <summary>Vytvoří a ověří definici přesvědčení druhu.</summary>
    /// <param name="defaultConviction">Výchozí přesvědčení −100…+100.</param>
    /// <param name="isActive">Zapojuje druh přesvědčení?</param>
    public SpeciesConviction(double defaultConviction = 0.0, bool isActive = true)
    {
        if (!double.IsFinite(defaultConviction) || defaultConviction is < -100 or > 100)
            throw new ArgumentOutOfRangeException(nameof(defaultConviction), defaultConviction, "Přesvědčení musí být −100 až +100.");
        DefaultConviction = defaultConviction;
        IsActive = isActive;
    }
}
