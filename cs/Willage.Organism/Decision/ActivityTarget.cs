namespace Willage.Organism.Decision;

/// <summary>Cíl akce: typ, id a poloha v rovině XZ (metry). Poloha je u entity jen poslední známá.</summary>
/// <param name="Type">Typ cíle.</param>
/// <param name="TargetId">Id entity nebo skupiny; u bodu prázdné.</param>
/// <param name="X">Souřadnice X (m).</param>
/// <param name="Z">Souřadnice Z (m).</param>
public readonly record struct ActivityTarget(TargetType Type, string TargetId, double X, double Z)
{
    /// <summary>Bez cíle.</summary>
    public static ActivityTarget None => new(TargetType.None, string.Empty, 0, 0);

    /// <summary>Místo ve světě.</summary>
    /// <param name="x">Souřadnice X (m).</param>
    /// <param name="z">Souřadnice Z (m).</param>
    public static ActivityTarget AtPoint(double x, double z) => new(TargetType.Point, string.Empty, x, z);

    /// <summary>Živá entita na dané poloze.</summary>
    /// <param name="id">Id entity.</param>
    /// <param name="x">Souřadnice X (m).</param>
    /// <param name="z">Souřadnice Z (m).</param>
    public static ActivityTarget Entity(string id, double x, double z) => new(TargetType.Entity, id, x, z);

    /// <summary>Skupina na dané poloze.</summary>
    /// <param name="id">Id skupiny.</param>
    /// <param name="x">Souřadnice X (m).</param>
    /// <param name="z">Souřadnice Z (m).</param>
    public static ActivityTarget Group(string id, double x, double z) => new(TargetType.Group, id, x, z);

    /// <summary>Má cíl polohu, ke které se dá jít?</summary>
    public bool HasPosition => Type != TargetType.None;

    /// <summary>Je to tentýž cíl? U entity a skupiny se porovnává jen typ a id (poloha se mění), u bodu i poloha.</summary>
    /// <param name="other">Druhý cíl.</param>
    public bool IsSameAs(ActivityTarget other)
    {
        if (Type != other.Type) return false;
        if (!string.Equals(TargetId, other.TargetId, StringComparison.Ordinal)) return false;
        return Type != TargetType.Point || (X == other.X && Z == other.Z);
    }
}
