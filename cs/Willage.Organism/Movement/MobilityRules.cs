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

    /// <summary>Dolní mez <c>P</c> před čtením tabulky bonusů (shodně s M02 1–32).</summary>
    public const int MinMobilityDegree = 1;

    /// <summary>Horní mez <c>P</c> před čtením tabulky bonusů (shodně s M02 1–32).</summary>
    public const int MaxMobilityDegree = AttributeBonusTable.MaxConfirmedDegree;

    /// <summary>Ořeže <c>P</c> na <see cref="MinMobilityDegree"/>–<see cref="MaxMobilityDegree"/> před <c>BonusForMobilityDegree</c>.</summary>
    public static int ClampMobilityDegree(int mobilityDegree)
        => Math.Clamp(mobilityDegree, MinMobilityDegree, MaxMobilityDegree);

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

    /// <summary>Násobič rychlosti <c>k</c>; bez atributů je 1. Jinak clamp <c>k</c> podle pracovních mezí; <c>P</c> se před tabulkou ořeže na 1–32.</summary>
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
