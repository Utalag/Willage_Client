namespace Willage.Organism.Combat;

/// <summary>Výsledek jednoho útoku v kole boje.</summary>
/// <param name="AttackRoll">Hod útoku: útočné číslo + k6.</param>
/// <param name="DefenseRoll">Hod obrany: obranné číslo + k6.</param>
/// <param name="Defended">Byla obrana úspěšná? (true jen když <c>AttackRoll ≤ DefenseRoll</c> nebo potenciální zranění ≤ 0; zranitelnost může zranění vynulovat i bez úspěšné obrany.)</param>
/// <param name="PotentialDamage">Potenciální zranění před zranitelností: <c>AttackRoll − DefenseRoll + Offense − 2 × ArmorQuality</c>.</param>
/// <param name="Damage">Výsledné zranění po zranitelnosti (0, pokud obrana uspěla nebo entita není zranitelná daným typem útoku).</param>
/// <param name="Vulnerable">Je obránce zranitelný daným typem útoku (včetně varianty „Plus“)?</param>
/// <param name="Multiplier">Použitý násobič zranitelnosti (0, pokud obránce zranitelný není).</param>
public sealed record AttackResolution(int AttackRoll, int DefenseRoll, bool Defended, int PotentialDamage, int Damage, bool Vulnerable, double Multiplier);
