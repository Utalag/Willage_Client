namespace Willage.Organism;

/// <summary>Id modulů, které model zná napevno. Ostatní Id jsou data z dokumentace (např. <c>potreby</c>) a drží se u modulů.</summary>
public static class ModuleIds
{
    /// <summary>Modul M01 <c>identita</c>; povinný pro každou entitu (Jan, 2026-12-05).</summary>
    public const string Identity = "identita";
    /// <summary>Modul M02 <c>anatomie</c>; volitelný (entita bez těla ji mít nemusí).</summary>
    public const string Anatomy = "anatomie";
    /// <summary>Modul M02 <c>atributy</c>; povinný pro každou entitu (Jan, 2026-12-06).</summary>
    public const string Attributes = "atributy";
    /// <summary>Modul M03 <c>potreby</c>; volitelný (kámen, golem ji mít nemusí).</summary>
    public const string Needs = "potreby";
    /// <summary>Modul M03 <c>vyziva</c>; volitelný, vyžaduje <see cref="Needs"/>.</summary>
    public const string Nutrition = "vyziva";
    /// <summary>Modul M04 <c>vnimani</c>; volitelný (kámen smysly nemá).</summary>
    public const string Perception = "vnimani";
    /// <summary>Modul M05 <c>pohyb</c>; volitelný pro entity bez přesunu, jinak očekáván u tvorů.</summary>
    public const string Movement = "pohyb";
}
