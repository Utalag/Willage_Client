namespace Willage.Organism.Attributes;

/// <summary>
/// Tabulka bonusů atributů pro stupně 0 (jen inteligence) a 1–32. Výjimka pro stupně 33–40 v <see cref="BonusFor"/> je provizorium, které zatím není rozhodnuté; Jan potvrdil jen ořez pohyblivosti na 1–32 (2026-12-06 20:49, R-2026-12-06-29).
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

    /// <summary>
    /// Bonus k hodnotě stupně pohyblivosti <c>P</c> (stejná tabulka jako u atributů M02, ne jde o <see cref="AttributeId"/>).
    /// <paramref name="mobilityDegree"/> se před čtením tabulky ořeže na 1–<see cref="MaxConfirmedDegree"/> (platí, potvrzeno Janem 2026-12-06 20:49, R-2026-12-06-29; variantou bylo rozšíření tabulky).
    /// </summary>
    public static int BonusForMobilityDegree(int mobilityDegree)
    {
        var clamped = Math.Clamp(mobilityDegree, 1, MaxConfirmedDegree);
        return BonusFor(clamped, AttributeId.Strength);
    }

    /// <summary>Ověří, že stupeň je v povoleném rozsahu pro daný atribut (hodí výjimku při neplatnosti).</summary>
    public static void ValidateDegree(int degree, AttributeId attribute)
    {
        if (degree < 0 || degree > 40)
            throw new ArgumentOutOfRangeException(nameof(degree), degree, "Stupeň atributu musí být v rozsahu 0 až 40.");
        if (degree is >= 33 and <= 40)
            throw new ArgumentOutOfRangeException(nameof(degree), degree,
                "Stupeň 33–40 zatím není povolený: tabulka bonusů je potvrzená jen do 32 (provizorium, které zatím není rozhodnuté; Jan potvrdil jen ořez pohyblivosti na 1–32, 2026-12-06 20:49, R-2026-12-06-29).");
        if (degree == 0 && attribute != AttributeId.Intelligence)
            throw new ArgumentOutOfRangeException(nameof(degree), degree, "Stupeň 0 je povolen jen u inteligence.");
        if (degree >= 1 && degree <= MaxConfirmedDegree) return;
        if (degree == 0) return;
        throw new ArgumentOutOfRangeException(nameof(degree), degree, $"Stupeň musí být 0 (jen inteligence) nebo 1–{MaxConfirmedDegree}.");
    }
}