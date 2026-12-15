namespace Willage.Ecss.Willage;

/// <summary>
/// Nezávazný náhled stupňů 1 až 32 pro hrubou kategorizaci a porovnání
/// s hodnotami z pravidel Dračího doupě. Není součástí univerzálního
/// jádra ECSS ani závazným mapováním na herní škálu (E1-06 odložené,
/// E1-21 ořez na 1 až 32, stupeň 0 zůstává jen hodnotou Organismu).
/// </summary>
public static class DegreePreview
{
    /// <summary>Označení náhledu, které musí nést každý výstup se stupni.</summary>
    public const string Label = "náhled, nezávazné";

    static readonly (double Score, double Degree)[] Anchors =
    {
        (0, 1), (400, 11), (700, 20), (800, 24), (1000, 32),
    };

    /// <summary>Převede univerzální skóre na náhledový stupeň 1 až 32.</summary>
    public static int FromScore(double score)
    {
        if (!double.IsFinite(score))
            throw new ArgumentOutOfRangeException(nameof(score), score, "Skóre musí být konečné číslo.");
        double clamped = Math.Clamp(score, 0, 1000);
        for (int i = 0; i < Anchors.Length - 1; i++)
        {
            var a = Anchors[i];
            var b = Anchors[i + 1];
            if (clamped > b.Score) continue;
            double t = (clamped - a.Score) / (b.Score - a.Score);
            double degree = a.Degree + t * (b.Degree - a.Degree);
            return Math.Clamp((int)Math.Round(degree, MidpointRounding.AwayFromZero), 1, 32);
        }
        return 32;
    }
}
