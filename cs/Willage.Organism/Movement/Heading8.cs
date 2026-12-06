namespace Willage.Organism.Movement;

/// <summary>
/// Směr těla v rovině XZ v jedné z osmi výsečí po 45°.
/// Konvence: <see cref="North"/> = 0 směřuje +Z; index roste po směru hodinových ručiček (pohled shora).
/// </summary>
public enum Heading8
{
    /// <summary>+Z (sever).</summary>
    North = 0,
    /// <summary>+X +Z.</summary>
    NorthEast = 1,
    /// <summary>+X (východ).</summary>
    East = 2,
    /// <summary>+X −Z.</summary>
    SouthEast = 3,
    /// <summary>−Z (jih).</summary>
    South = 4,
    /// <summary>−X −Z.</summary>
    SouthWest = 5,
    /// <summary>−X (západ).</summary>
    West = 6,
    /// <summary>−X +Z.</summary>
    NorthWest = 7,
}