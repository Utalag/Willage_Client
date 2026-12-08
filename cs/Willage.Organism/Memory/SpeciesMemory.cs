namespace Willage.Organism.Memory;

/// <summary>
/// Definice paměti druhu (<c>pamet.definice</c>, docs M08: „kapacita, rychlost zapomínání“).
/// Krátkodobá a dlouhodobá paměť, kapacita upravená inteligencí a pomalé mizení silných zážitků jsou Janovo rozhodnutí
/// (t1299u); konkrétní čísla a tvar úložiště jsou pracovní.
/// </summary>
public sealed class SpeciesMemory
{
    /// <summary>Kapacita krátkodobé paměti (počet záznamů). PRACOVNÍ HODNOTA – nerozhodnuto Janem (docs: návrh 8 záznamů).</summary>
    public int ShortTermCapacity { get; }
    /// <summary>Kapacita dlouhodobé paměti (počet záznamů). PRACOVNÍ HODNOTA – nerozhodnuto Janem (docs číslo neuvádějí).</summary>
    public int LongTermCapacity { get; }
    /// <summary>Úbytek síly záznamu krátkodobé paměti za herní hodinu. PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public double ShortTermDecayPerGameHour { get; }
    /// <summary>Úbytek síly záznamu dlouhodobé paměti za herní hodinu. PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public double LongTermDecayPerGameHour { get; }
    /// <summary>Násobič úbytku u silného zážitku 0–1 (menší = mizí pomaleji; Jan, t1299u). PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public double StrongMemoryDecayFactor { get; }
    /// <summary>Pod touto silou se záznam zapomene. PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public double ForgettingThreshold { get; }
    /// <summary>Síla, od které nový záznam rovnou vstoupí do dlouhodobé paměti. PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public double LongTermPromotionStrength { get; }
    /// <summary>Kolik záznamů kapacity přidá jeden bod bonusu inteligence. PRACOVNÍ HODNOTA – nerozhodnuto Janem (docs vzorec neuvádějí).</summary>
    public int CapacityPerIntelligenceBonusPoint { get; }

    /// <summary>Vytvoří a ověří definici paměti druhu.</summary>
    /// <param name="shortTermCapacity">Kapacita krátkodobé paměti (aspoň 1).</param>
    /// <param name="longTermCapacity">Kapacita dlouhodobé paměti (aspoň 1).</param>
    /// <param name="shortTermDecayPerGameHour">Úbytek síly krátkodobého záznamu za herní hodinu (≥ 0).</param>
    /// <param name="longTermDecayPerGameHour">Úbytek síly dlouhodobého záznamu za herní hodinu (≥ 0).</param>
    /// <param name="strongMemoryDecayFactor">Násobič úbytku u silného zážitku 0–1.</param>
    /// <param name="forgettingThreshold">Práh zapomenutí 0–100.</param>
    /// <param name="longTermPromotionStrength">Síla pro přímý vstup do dlouhodobé paměti 0–100.</param>
    /// <param name="capacityPerIntelligenceBonusPoint">Záznamy kapacity za bod bonusu inteligence (≥ 0).</param>
    public SpeciesMemory(
        int shortTermCapacity = 8,
        int longTermCapacity = 24,
        double shortTermDecayPerGameHour = 20.0,
        double longTermDecayPerGameHour = 2.0,
        double strongMemoryDecayFactor = 0.25,
        double forgettingThreshold = 5.0,
        double longTermPromotionStrength = 80.0,
        int capacityPerIntelligenceBonusPoint = 1)
    {
        if (shortTermCapacity < 1) throw new ArgumentOutOfRangeException(nameof(shortTermCapacity), shortTermCapacity, "Kapacita krátkodobé paměti musí být aspoň 1.");
        if (longTermCapacity < 1) throw new ArgumentOutOfRangeException(nameof(longTermCapacity), longTermCapacity, "Kapacita dlouhodobé paměti musí být aspoň 1.");
        ShortTermDecayPerGameHour = ValidateNonNegative(shortTermDecayPerGameHour, nameof(shortTermDecayPerGameHour));
        LongTermDecayPerGameHour = ValidateNonNegative(longTermDecayPerGameHour, nameof(longTermDecayPerGameHour));
        if (!double.IsFinite(strongMemoryDecayFactor) || strongMemoryDecayFactor is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(strongMemoryDecayFactor), strongMemoryDecayFactor, "Násobič úbytku silného zážitku musí být 0–1.");
        if (!double.IsFinite(forgettingThreshold) || forgettingThreshold is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(forgettingThreshold), forgettingThreshold, "Práh zapomenutí musí být 0–100.");
        if (!double.IsFinite(longTermPromotionStrength) || longTermPromotionStrength is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(longTermPromotionStrength), longTermPromotionStrength, "Síla pro vstup do dlouhodobé paměti musí být 0–100.");
        if (capacityPerIntelligenceBonusPoint < 0)
            throw new ArgumentOutOfRangeException(nameof(capacityPerIntelligenceBonusPoint), capacityPerIntelligenceBonusPoint, "Počet záznamů za bod bonusu musí být ≥ 0.");

        ShortTermCapacity = shortTermCapacity;
        LongTermCapacity = longTermCapacity;
        StrongMemoryDecayFactor = strongMemoryDecayFactor;
        ForgettingThreshold = forgettingThreshold;
        LongTermPromotionStrength = longTermPromotionStrength;
        CapacityPerIntelligenceBonusPoint = capacityPerIntelligenceBonusPoint;
    }

    static double ValidateNonNegative(double value, string name)
    {
        if (!double.IsFinite(value) || value < 0)
            throw new ArgumentOutOfRangeException(name, value, "Hodnota musí být konečné číslo ≥ 0.");
        return value;
    }
}
