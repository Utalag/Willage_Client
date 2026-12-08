namespace Willage.Organism.Psychology;

/// <summary>
/// Pravidla rysů osobnosti. Vzorec <c>Effective = clamp(Innate + Acquired)</c> je Janovo rozhodnutí
/// (t1299u / R-2026-12-05-17): rys = vrozená část + získaná část, omezená na rozsah rysu.
/// </summary>
public static class PersonalityRules
{
    /// <summary>Dolní hranice rysu.</summary>
    public const double MinTrait = 0.0;
    /// <summary>Horní hranice rysu.</summary>
    public const double MaxTrait = 100.0;

    /// <summary>Výsledný rys: vrozená + získaná část, ořezaná na 0–100 (Jan, t1299u).</summary>
    /// <param name="innate">Vrozená část rysu.</param>
    /// <param name="acquired">Získaná část rysu (součet změn ze zážitků).</param>
    public static double GetEffective(double innate, double acquired) => Math.Clamp(innate + acquired, MinTrait, MaxTrait);
}
