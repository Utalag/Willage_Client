using Willage.Organism.Attributes;

namespace Willage.Organism.Movement;

/// <summary>
/// Pravidla individuálního násobiče rychlosti z pohyblivosti (M05). Sklon a clamp jsou pracovní hodnoty (Willage-source).
/// </summary>
public static class MobilityRules
{
    /// <summary>Pracovní dělitel ve vzorci <c>k = 1 + (b − b_ref) / SlopeDivisor</c> (~11 % za bod bonusu).</summary>
    public const double SlopeDivisor = 9;

    /// <summary>Pracovní dolní mez násobiče <c>k</c>.</summary>
    public const double MinMultiplier = 0.5;

    /// <summary>Pracovní horní mez násobiče <c>k</c>.</summary>
    public const double MaxMultiplier = 1.5;

    /// <summary>Spočte stupeň pohyblivosti <c>P</c> z základu druhu a bonusů Síly a Obratnosti.</summary>
    public static int ComputeP(int baseMobility, int strengthBonus, int dexterityBonus)
        => baseMobility + 2 * strengthBonus + dexterityBonus;

    /// <summary><c>P_ref</c> průměrného jedince druhu z <see cref="SpeciesMovement.BaseMobility"/> a typického baseline M02.</summary>
    public static int ComputeSpeciesReferenceP(SpeciesMovement species, SpeciesAttributes speciesAttributes)
    {
        ArgumentNullException.ThrowIfNull(species);
        ArgumentNullException.ThrowIfNull(speciesAttributes);
        var baseline = speciesAttributes.Baseline;
        var strengthBonus = AttributeBonusTable.BonusFor(baseline.Get(AttributeId.Strength), AttributeId.Strength);
        var dexterityBonus = AttributeBonusTable.BonusFor(baseline.Get(AttributeId.Dexterity), AttributeId.Dexterity);
        return ComputeP(species.BaseMobility, strengthBonus, dexterityBonus);
    }

    /// <summary>
    /// Násobič rychlosti <c>k</c>; bez atributů je 1. Jinak clamp podle pracovních mezí.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><c>P</c> nebo <c>P_ref</c> mimo tabulku bonusů 1–32.</exception>
    public static double ComputeMultiplier(IAttributes? attributes, SpeciesMovement species)
    {
        ArgumentNullException.ThrowIfNull(species);
        if (attributes is null) return 1;
        var strengthBonus = attributes.GetBonus(AttributeId.Strength);
        var dexterityBonus = attributes.GetBonus(AttributeId.Dexterity);
        var p = ComputeP(species.BaseMobility, strengthBonus, dexterityBonus);
        var b = AttributeBonusTable.BonusForMobilityDegree(p);
        var pRef = ComputeSpeciesReferenceP(species, attributes.Species);
        var bRef = AttributeBonusTable.BonusForMobilityDegree(pRef);
        var raw = 1.0 + (b - bRef) / SlopeDivisor;
        return Math.Clamp(raw, MinMultiplier, MaxMultiplier);
    }
}