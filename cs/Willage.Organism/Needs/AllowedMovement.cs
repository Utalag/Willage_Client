namespace Willage.Organism.Needs;

/// <summary>Nejrychlejší dovolený způsob pohybu podle únavy a sprintového zásobníku (logika M05).</summary>
public enum AllowedMovement
{
    /// <summary>Žádný (omdlení).</summary>
    None,
    /// <summary>Plazení / chůze s postihem.</summary>
    Crawl,
    /// <summary>Poklus.</summary>
    Trot,
    /// <summary>Běh.</summary>
    Run,
    /// <summary>Sprint (vyžaduje zásobník).</summary>
    Sprint,
}
