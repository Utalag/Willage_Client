using Willage.Organism.Attributes;

namespace Willage.Organism.Memory;

/// <summary>
/// Pravidla paměti: efektivní kapacita a úbytek síly. Kapacita z druhu upravená inteligencí je Janovo rozhodnutí (t1299u),
/// konkrétní vzorec (bod bonusu inteligence = <see cref="SpeciesMemory.CapacityPerIntelligenceBonusPoint"/> záznamů) je pracovní.
/// </summary>
public static class MemoryRules
{
    /// <summary>Efektivní kapacita: kapacita druhu + korekce genetiky + body za bonus inteligence, nejméně 1 záznam.</summary>
    /// <param name="species">Definice paměti druhu.</param>
    /// <param name="genetics">Genetika paměti; null = bez korekce.</param>
    /// <param name="attributes">Atributy jedince; null = bez úpravy inteligencí.</param>
    /// <param name="speciesCapacity">Kapacita druhu, která se upravuje.</param>
    public static int GetEffectiveCapacity(SpeciesMemory species, GeneticMemory? genetics, IAttributes? attributes, int speciesCapacity)
    {
        ArgumentNullException.ThrowIfNull(species);
        var capacity = speciesCapacity + (genetics?.CapacityBonus ?? 0);
        if (attributes is not null && attributes.Set.Contains(AttributeId.Intelligence))
            capacity += species.CapacityPerIntelligenceBonusPoint * attributes.GetBonus(AttributeId.Intelligence);
        return Math.Max(1, capacity);
    }

    /// <summary>Úbytek síly záznamu za zadaný počet herních hodin; silný zážitek mizí pomaleji (Jan, t1299u).</summary>
    /// <param name="species">Definice paměti druhu.</param>
    /// <param name="record">Záznam vzpomínky.</param>
    /// <param name="gameHours">Uplynulé herní hodiny (≥ 0).</param>
    /// <param name="decayPerGameHour">Sazba úbytku dané úrovně paměti.</param>
    public static double GetDecayedStrength(SpeciesMemory species, MemoryRecord record, double gameHours, double decayPerGameHour)
    {
        ArgumentNullException.ThrowIfNull(species);
        ArgumentNullException.ThrowIfNull(record);
        if (gameHours <= 0 || decayPerGameHour <= 0) return record.Strength;
        var factor = record.IsStrong ? species.StrongMemoryDecayFactor : 1.0;
        return Math.Max(0.0, record.Strength - decayPerGameHour * factor * gameHours);
    }
}
