using Willage.Organism.Attributes;
using Willage.Organism.Needs;
using Willage.Organism.Psychology;

namespace Willage.Organism.Combat;

/// <summary>
/// Veřejné rozhraní modulu <c>boj</c> (M11): bojové hodnoty (útok, obrana, iniciativa), přirozená zbraň, zranitelnost a vyhodnocení souboje.
/// Ostatní systémy pracují s modulem jen přes toto rozhraní a fasádu entity. Hodnoty jiných modulů modul jen čte.
/// </summary>
public interface ICombat : IOrganismModule
{
    /// <summary>Definice boje druhu.</summary>
    SpeciesCombat Species { get; }
    /// <summary>Genetika boje (korekce útoku a obrany; zatím prázdný slot).</summary>
    GeneticCombat Genetics { get; }
    /// <summary>Atributy téhož jedince (síla, obratnost).</summary>
    IAttributes Attributes { get; }
    /// <summary>Potřeby téhož jedince, pokud jsou v sadě (postihy z únavy).</summary>
    IPotreby? Needs { get; }
    /// <summary>Emoce a nálada téhož jedince, pokud jsou v sadě (psychika; bez ní boj nemá strach ani útěk z morálky).</summary>
    IEmotions? Emotions { get; }
    /// <summary>Aktuální zbraň jedince; bez výbavy přirozená zbraň druhu.</summary>
    WeaponProfile CurrentWeapon { get; }
    /// <summary>Aktuální kvalita zbroje; bez zbroje 0.</summary>
    int ArmorQuality { get; }
    /// <summary>Stav souboje.</summary>
    CombatState State { get; }

    /// <summary>Pět čísel souboje jedince (základ hodů).</summary>
    CombatSnapshot GetSnapshot();

    /// <summary>Hod útoku: útočné číslo + k6.</summary>
    /// <param name="seed">Semeno hodu.</param>
    int RollAttack(long seed);

    /// <summary>Hod obrany: obranné číslo + k6.</summary>
    /// <param name="seed">Semeno hodu.</param>
    int RollDefense(long seed);

    /// <summary>Hod iniciativy: iniciativa + k6.</summary>
    /// <param name="seed">Semeno hodu.</param>
    int RollInitiative(long seed);

    /// <summary>Útok na jiného jedince: hod útoku proti hodu obrany, zranění podle zranitelnosti obránce. Modul sám životy neodečítá (patří M12).</summary>
    /// <param name="defender">Obránce.</param>
    /// <param name="attackCode">Kód typu útoku (zbraň, přirozená zbraň, kouzlo).</param>
    /// <param name="seed">Semeno hodu.</param>
    /// <param name="requiresPlus">Útok vyžaduje variantu „Plus“ (C+/D+/H+/P+).</param>
    AttackResolution Attack(ICombat defender, VulnerabilityCode attackCode, long seed, bool requiresPlus = false);

    /// <summary>Nastaví aktuální zbraň; null vrátí přirozenou zbraň druhu.</summary>
    /// <param name="weapon">Zbraň, nebo null.</param>
    void Equip(WeaponProfile? weapon);

    /// <summary>Nastaví kvalitu zbroje (≥ 0).</summary>
    /// <param name="armorQuality">Kvalita zbroje.</param>
    void SetArmorQuality(int armorQuality);

    /// <summary>Vstoupí do souboje.</summary>
    void EnterCombat();

    /// <summary>Ustoupí ze souboje (útěk, vzdání se).</summary>
    void Withdraw();
}
