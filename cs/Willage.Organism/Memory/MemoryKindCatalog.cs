namespace Willage.Organism.Memory;

/// <summary>
/// Katalog druhů vzpomínek (data, ne enum; docs M08: <c>MemoryKindCatalog</c> „neuzavřeno“).
/// Startovní sada vychází z Janova rozhodnutí t1299u: jako první paměť míst (voda, potrava, nebezpečí, úkryt);
/// ostatní druhy (útok, spojenec, zranění) jsou z příkladů v docs. Druh si může přidat vlastní id.
/// </summary>
public static class MemoryKindCatalog
{
    /// <summary>Místo s vodou.</summary>
    public const string PlaceWater = "place_water";
    /// <summary>Místo s potravou.</summary>
    public const string PlaceFood = "place_food";
    /// <summary>Místo, kde hrozí nebezpečí.</summary>
    public const string PlaceDanger = "place_danger";
    /// <summary>Úkryt.</summary>
    public const string PlaceShelter = "place_shelter";
    /// <summary>Útok na jedince (z příkladů docs).</summary>
    public const string Attack = "attack";
    /// <summary>Spojenec (z příkladů docs).</summary>
    public const string Ally = "ally";
    /// <summary>Zranění (silný zážitek).</summary>
    public const string Injury = "injury";

    /// <summary>Startovní sada druhů vzpomínek.</summary>
    public static IReadOnlyList<string> All { get; } = new[]
    {
        PlaceWater, PlaceFood, PlaceDanger, PlaceShelter, Attack, Ally, Injury,
    };

    /// <summary>Druhy paměti míst (Jan, t1299u: „jako první paměť míst“).</summary>
    public static IReadOnlyList<string> PlaceKinds { get; } = new[]
    {
        PlaceWater, PlaceFood, PlaceDanger, PlaceShelter,
    };

    /// <summary>Je id platné (malá písmena a–z, číslice a „_“, začíná písmenem)? Katalog je otevřený.</summary>
    /// <param name="id">Id druhu vzpomínky.</param>
    public static bool IsValidId(string? id) => ModuleGraph.IsValidId(id);

    /// <summary>Jde o druh paměti místa?</summary>
    /// <param name="kind">Id druhu vzpomínky.</param>
    public static bool IsPlaceKind(string? kind) => kind is PlaceWater or PlaceFood or PlaceDanger or PlaceShelter;
}
