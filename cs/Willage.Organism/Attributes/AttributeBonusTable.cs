namespace Willage.Organism.Attributes;

/// <summary>
/// Tabulka bonusů atributů pro stupně 0 (jen inteligence) a 1–32. Stupně 33–40 tabulku nemají (provizorium schválené Janem).
/// </summary>
public static class AttributeBonusTable
{
    /// <summary>Nejvyšší potvrzený stupeň s tabulkou bonusů.</summary>
    public const int MaxConfirmedDegree = 32;
    /// <summary>Nejnižší povolený stupeň inteligence (bonus −10).</summary>
    public const int IntelligenceMinDegree = 0;
    /// <summary>Nejnižší povolený stupeň ostatních atributů.</summary>
    public const int OtherAttributesMinDegree = 1;

    /// <summary>Bonus stupně 2 (−4); podlaha výsledného bonusu inteligence po únavě.</summary>
    public const int IntelligenceFloorBonus = -4;

    /// <summary>Vrátí bonus pro daný stupeň atributu (neukládá se, počítá se za běhu).</summary>
    /// <exception cref="ArgumentOutOfRangeException">Stupeň mimo povolený rozsah nebo 33–40 bez tabulky.</exception>
    public static int BonusFor(int degree, AttributeId attribute)
    {
        ValidateDegree(degree, attribute);
        if (degree == 0) return -10;
        return degree switch
        {
            1 => -5,
            >= 2 and <= 3 => -4,
            >= 4 and <= 5 => -3,
            >= 6 and <= 7 => -2,
            >= 8 and <= 9 => -1,
            >= 10 and <= 12 => 0,
            >= 13 and <= 14 => 1,
            >= 15 and <= 16 => 2,
            >= 17 and <= 18 => 3,
            >= 19 and <= 20 => 4,
            21 or 22 => 5,
            >= 23 and <= 24 => 6,
            >= 25 and <= 26 => 7,
            >= 27 and <= 28 => 8,
            >= 29 and <= 30 => 9,
            >= 31 and <= 32 => 10,
        };
    }

    /// <summary>Bonus k hodnotě stupně pohyblivosti <c>P</c> (stejná tabulka jako u atributů M02, ne jde o <see cref="AttributeId"/>).</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="mobilityDegree"/> mimo 1–32 (otevřený bod; bez ořezu a bez bonusů 33–40).</exception>
    public static int BonusForMobilityDegree(int mobilityDegree)
    {
        if (mobilityDegree is < 1 or > MaxConfirmedDegree)
            throw new ArgumentOutOfRangeException(nameof(mobilityDegree), mobilityDegree,
                $"Stupeň pohyblivosti P musí být 1–{MaxConfirmedDegree}, aby šel přečíst z tabulky bonusů (mimo rozsah se neřeže; otevřený bod).");
        return BonusFor(mobilityDegree, AttributeId.Strength);
    }

    /// <summary>Ověří, že stupeň je v povoleném rozsahu pro daný atribut (hodí výjimku při neplatnosti).</summary>
    public static void ValidateDegree(int degree, AttributeId attribute)
    {
        if (degree < 0 || degree > 40)
            throw new ArgumentOutOfRangeException(nameof(degree), degree, "Stupeň atributu musí být v rozsahu 0 až 40.");
        if (degree is >= 33 and <= 40)
            throw new ArgumentOutOfRangeException(nameof(degree), degree,
                "Stupeň 33–40 zatím není povolený: tabulka bonusů je potvrzená jen do 32 (provizorium schválené Janem).");
        if (degree == 0 && attribute != AttributeId.Intelligence)
            throw new ArgumentOutOfRangeException(nameof(degree), degree, "Stupeň 0 je povolen jen u inteligence.");
        if (degree >= 1 && degree <= MaxConfirmedDegree) return;
        if (degree == 0) return;
        throw new ArgumentOutOfRangeException(nameof(degree), degree, $"Stupeň musí být 0 (jen inteligence) nebo 1–{MaxConfirmedDegree}.");
    }
}