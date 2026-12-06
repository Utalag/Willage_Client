namespace Willage.Organism.Anatomy;

/// <summary>
/// Pravidla zařazení do <see cref="SizeClass"/> z herních rozměrů. Mez patří nižší třídě.
/// Horní mez třídy <see cref="SizeClass.D"/> je provizorium (docs uvádí jen A0–C).
/// </summary>
public static class SizeClassRules
{
    /// <summary>Provizorní horní mez třídy D v metrech (v dokumentaci chybí; čeká na potvrzení Jana).</summary>
    public const double ProvisionalClassDUpperBoundM = 20;

    static readonly (double UpperBoundM, SizeClass Class)[] Bounds =
    {
        (0.25, SizeClass.A0),
        (1.5, SizeClass.A),
        (2, SizeClass.B),
        (3, SizeClass.C),
        (ProvisionalClassDUpperBoundM, SizeClass.D),
    };

    /// <summary>
    /// Zařadí tělo podle maxima z herní výšky a délky. Hodnota přesně na mezi patří do nižší třídy.
    /// </summary>
    /// <param name="heightM">Herní výška v metrech.</param>
    /// <param name="lengthM">Herní délka (u humanoidů hloubka těla) v metrech.</param>
    public static SizeClass FromGameDimensions(double heightM, double lengthM)
    {
        if (!double.IsFinite(heightM) || heightM <= 0) throw new ArgumentOutOfRangeException(nameof(heightM), heightM, "Herní výška musí být konečné číslo větší než 0.");
        if (!double.IsFinite(lengthM) || lengthM <= 0) throw new ArgumentOutOfRangeException(nameof(lengthM), lengthM, "Herní délka musí být konečné číslo větší než 0.");
        var extent = Math.Max(heightM, lengthM);
        foreach (var (upper, sizeClass) in Bounds)
            if (extent <= upper) return sizeClass;
        return SizeClass.E;
    }
}