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
    /// <summary>Modul M06 <c>rozhodovani</c>; vyžaduje <see cref="Needs"/>, vnímání a pohyb má volitelné.</summary>
    public const string Decision = "rozhodovani";
    /// <summary>Modul M06 <c>cinnosti</c>; vyžaduje <see cref="Decision"/>, pohyb, potřeby a vnímání má volitelné.</summary>
    public const string Activities = "cinnosti";
    /// <summary>Modul M07 <c>preference</c>; potřeby, výživu a paměť má volitelné (docs M07: „M3 (jídlo), M8 (získané)“).</summary>
    public const string Preferences = "preference";
    /// <summary>Modul M07 <c>rozvrh</c>; potřeby má volitelné.</summary>
    public const string Schedule = "rozvrh";
    /// <summary>Modul M08 <c>pamet</c>; vyžaduje <see cref="Attributes"/>, vnímání, vztahy a emoce má volitelné.</summary>
    public const string Memory = "pamet";
    /// <summary>Modul M10 <c>povaha_rysy</c> (rysy osobnosti); vnímání, vztahy, potřeby a paměť má volitelné.</summary>
    public const string Personality = "povaha_rysy";
    /// <summary>Modul M10 <c>emoce_nalada</c> (emoce, nálada, stres); vnímání, vztahy a potřeby má volitelné.</summary>
    public const string Emotions = "emoce_nalada";
    /// <summary>Modul M10 <c>presvedceni</c> (přesvědčení); bez závislostí.</summary>
    public const string Conviction = "presvedceni";
    /// <summary>Modul M11 <c>boj</c> (útok, obrana, iniciativa, zranitelnost); vyžaduje <see cref="Attributes"/>, potřeby, psychiku, anatomii a zdraví má volitelné.</summary>
    public const string Combat = "boj";
}
