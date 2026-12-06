namespace Willage.Organism.Needs;

/// <summary>
/// Referenční časy 0→100 u referenčního člověka (hodiny při průměrné aktivitě bez příjmu).
/// Konkrétní čísla zadává volající (testy / data druhu), v produkčním kódu nejsou konstanty 48 / 24.
/// </summary>
public sealed class ReferenceNeedRates
{
    /// <summary>Hodiny do sytosti 100 u referenčního člověka (hlad).</summary>
    public double ReferenceHumanHungerHours { get; }
    /// <summary>Hodiny do žízně 100 u referenčního člověka.</summary>
    public double ReferenceHumanThirstHours { get; }

    /// <summary>Vytvoří referenční časy.</summary>
    public ReferenceNeedRates(double referenceHumanHungerHours, double referenceHumanThirstHours)
    {
        ReferenceHumanHungerHours = Validate(referenceHumanHungerHours, nameof(referenceHumanHungerHours));
        ReferenceHumanThirstHours = Validate(referenceHumanThirstHours, nameof(referenceHumanThirstHours));
    }

    static double Validate(double hours, string name)
    {
        if (!double.IsFinite(hours) || hours <= 0) throw new ArgumentOutOfRangeException(name, hours, "Referenční čas musí být konečné číslo > 0.");
        return hours;
    }
}
