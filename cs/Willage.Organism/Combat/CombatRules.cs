using Willage.Organism.Attributes;

namespace Willage.Organism.Combat;

/// <summary>
/// Pravidla boje podle logiky DrD (docs M11, „Podrobný model“; cílový bojový systém odsouhlasen Janem, t1293u):
/// čísla bojovníka, hod k6, porovnání hodů a zranění. Vzorce jsou z docs M11; pracovní volby jsou označené v komentářích.
/// </summary>
public static class CombatRules
{
    /// <summary>
    /// Bonus z průměru síly a obratnosti: <c>B(ceil((Síla + Obratnost) / 2))</c>. Nejdřív se z průměru vezme bonus z tabulky, ten se teprve přičte.
    /// </summary>
    /// <param name="strengthDegree">Stupeň síly.</param>
    /// <param name="dexterityDegree">Stupeň obratnosti.</param>
    public static int AverageBonus(int strengthDegree, int dexterityDegree)
        => AttributeBonusTable.BonusFor((int)Math.Ceiling((strengthDegree + dexterityDegree) / 2.0), AttributeId.Strength);

    /// <summary>
    /// Sestaví pět čísel souboje ze zbraně, atributů a postihů z únavy.
    /// Postih z únavy se odečítá od bonusu atributu (R-2026-12-05-12), ne od základu.
    /// </summary>
    /// <param name="weapon">Zbraň nebo přirozená zbraň.</param>
    /// <param name="strengthDegree">Stupeň síly.</param>
    /// <param name="dexterityDegree">Stupeň obratnosti.</param>
    /// <param name="strengthBonus">Bonus síly z tabulky.</param>
    /// <param name="dexterityBonus">Bonus obratnosti z tabulky.</param>
    /// <param name="strengthPenalty">Postih síly z únavy (≥ 0).</param>
    /// <param name="dexterityPenalty">Postih obratnosti z únavy (≥ 0).</param>
    /// <param name="armorQuality">Kvalita zbroje (≥ 0).</param>
    /// <param name="genetics">Genetika boje (korekce útoku a obrany).</param>
    public static CombatSnapshot CreateSnapshot(
        WeaponProfile weapon, int strengthDegree, int dexterityDegree, int strengthBonus, int dexterityBonus,
        int strengthPenalty, int dexterityPenalty, int armorQuality, GeneticCombat? genetics = null)
    {
        ArgumentNullException.ThrowIfNull(weapon);
        if (strengthPenalty < 0) throw new ArgumentOutOfRangeException(nameof(strengthPenalty), strengthPenalty, "Postih z únavy nesmí být záporný.");
        if (dexterityPenalty < 0) throw new ArgumentOutOfRangeException(nameof(dexterityPenalty), dexterityPenalty, "Postih z únavy nesmí být záporný.");
        if (armorQuality < 0) throw new ArgumentOutOfRangeException(nameof(armorQuality), armorQuality, "Kvalita zbroje nesmí být záporná.");
        var genes = genetics ?? GeneticCombat.Empty;
        // PRACOVNÍ HODNOTA – nerozhodnuto Janem: u útočného čísla se z průměru stupňů vezme bonus z tabulky a od něj se odečte
        // větší z obou postihů síly a obratnosti; docs M11 postih z únavy u složeného bonusu neřeší.
        var attackNumber = weapon.AttackNumber + AverageBonus(strengthDegree, dexterityDegree) - Math.Max(strengthPenalty, dexterityPenalty) + genes.AttackBonus;
        var offense = weapon.Offense + strengthBonus - strengthPenalty + genes.AttackBonus;
        var defenseNumber = dexterityBonus - dexterityPenalty + weapon.DefenseNumber + genes.DefenseBonus;
        // PRACOVNÍ HODNOTA – nerozhodnuto Janem: „Z čeho je základ Initiative před hodem k6“ je otevřená otázka docs M11;
        // pracovně základ iniciativy = bonus obratnosti po únavě.
        var initiative = dexterityBonus - dexterityPenalty;
        return new CombatSnapshot(attackNumber, offense, defenseNumber, initiative, armorQuality);
    }

    /// <summary>
    /// Zásah: porovnává se hod, ne holé číslo. <c>AttackRoll ≤ DefenseRoll</c> je úspěšná obrana;
    /// jinak je potenciální zranění <c>AttackRoll − DefenseRoll + Offense − 2 × ArmorQuality</c> a zranění je jen kladný výsledek.
    /// </summary>
    /// <param name="attackRoll">Hod útoku.</param>
    /// <param name="defenseRoll">Hod obrany.</param>
    /// <param name="offense">Útočnost útočníka.</param>
    /// <param name="armorQuality">Kvalita zbroje obránce.</param>
    /// <param name="defenderVulnerability">Profil zranitelnosti obránce.</param>
    /// <param name="attackCode">Kód typu útoku.</param>
    /// <param name="requiresPlus">Útok vyžaduje variantu „Plus“ (C+/D+/H+/P+).</param>
    public static AttackResolution ResolveHit(
        int attackRoll, int defenseRoll, int offense, int armorQuality,
        VulnerabilityProfile defenderVulnerability, VulnerabilityCode attackCode, bool requiresPlus = false)
    {
        ArgumentNullException.ThrowIfNull(defenderVulnerability);
        if (!Enum.IsDefined(attackCode)) throw new ArgumentOutOfRangeException(nameof(attackCode), attackCode, "Neplatný kód typu útoku.");
        var potential = attackRoll - defenseRoll + offense - 2 * armorQuality;
        if (attackRoll <= defenseRoll || potential <= 0)
            return new AttackResolution(attackRoll, defenseRoll, true, potential, 0,
                defenderVulnerability.IsVulnerable(attackCode), defenderVulnerability.MultiplierFor(attackCode));
        // Zranitelnost může zranění vynulovat (kód mimo profil, nesedící varianta „Plus“); obrana to ale není.
        var damage = defenderVulnerability.Apply(potential, attackCode, requiresPlus);
        return new AttackResolution(attackRoll, defenseRoll, false, potential, damage, damage > 0,
            damage > 0 ? defenderVulnerability.MultiplierFor(attackCode) : 0.0);
    }

    /// <summary>
    /// Kdo začíná: vyšší <c>InitiativeRoll</c> začíná nebo si vybírá akci. Při shodě rozhoduje vyšší Obratnost, pak vyšší Síla.
    /// </summary>
    /// <param name="rollA">Hod iniciativy prvního.</param>
    /// <param name="dexterityA">Stupeň obratnosti prvního.</param>
    /// <param name="strengthA">Stupeň síly prvního.</param>
    /// <param name="rollB">Hod iniciativy druhého.</param>
    /// <param name="dexterityB">Stupeň obratnosti druhého.</param>
    /// <param name="strengthB">Stupeň síly druhého.</param>
    /// <returns>Kladné číslo, když začíná první; záporné, když druhý; 0 při úplné shodě.</returns>
    public static int CompareInitiative(int rollA, int dexterityA, int strengthA, int rollB, int dexterityB, int strengthB)
    {
        if (rollA != rollB) return rollA > rollB ? 1 : -1;
        if (dexterityA != dexterityB) return dexterityA > dexterityB ? 1 : -1;
        if (strengthA != strengthB) return strengthA > strengthB ? 1 : -1;
        return 0;
    }
}
