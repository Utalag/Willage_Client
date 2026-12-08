namespace Willage.Organism.Combat;

/// <summary>
/// Pět čísel souboje jedince (<c>CombatSnapshot</c>): útočné číslo, útočnost, obranné číslo, iniciativa a kvalita zbroje.
/// Základ hodu; do porovnání vstupují až s hodem k6. Životy nejsou součástí modulu <c>boj</c> (patří M12).
/// </summary>
/// <param name="AttackNumber">Útočné číslo: zbraň + bonus z průměru síly a obratnosti.</param>
/// <param name="Offense">Útočnost: zbraň + bonus síly.</param>
/// <param name="DefenseNumber">Obranné číslo: bonus obratnosti + zbraň.</param>
/// <param name="Initiative">Základ iniciativy (před hodem k6).</param>
/// <param name="ArmorQuality">Kvalita zbroje; odečítá se od zranění, není to bonus atributu.</param>
public sealed record CombatSnapshot(int AttackNumber, int Offense, int DefenseNumber, int Initiative, int ArmorQuality);
