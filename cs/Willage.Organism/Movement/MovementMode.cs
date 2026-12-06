namespace Willage.Organism.Movement;

/// <summary>Logický způsob pohybu (M05); stání není způsob — použij <see cref="IMovement.Stop"/>.</summary>
public enum MovementMode
{
    /// <summary>Plížení.</summary>
    Sneak,
    /// <summary>Chůze.</summary>
    Walk,
    /// <summary>Poklus.</summary>
    Trot,
    /// <summary>Běh.</summary>
    Run,
    /// <summary>Sprint.</summary>
    Sprint,
    /// <summary>Plazení.</summary>
    Crawl,
}