namespace Willage.Organism.Combat;

/// <summary>
/// Genetika boje (<c>boj.genetika</c>): individuální korekce vůči druhu. Vzorec dědičnosti je odložen.
/// PRACOVNÍ HODNOTA – nerozhodnuto Janem: docs M11 uvádějí „navržená korekce, čeká na potvrzení: korekce útoku / obrany“.
/// </summary>
/// <param name="AttackBonus">Korekce útočného čísla a útočnosti (celé číslo).</param>
/// <param name="DefenseBonus">Korekce obranného čísla (celé číslo).</param>
public sealed record GeneticCombat(int AttackBonus = 0, int DefenseBonus = 0)
{
    /// <summary>Prázdný slot genetiky (žádná korekce).</summary>
    public static GeneticCombat Empty { get; } = new();
}
