namespace Willage.Organism.Decision;

/// <summary>
/// Katalog činností (<c>BehaviorCatalog</c> z docs M06). Katalog je data, ne enum: nové položky se přidávají
/// v datech druhu, proto modul neznámé id neodmítá, jen je nezná.
/// </summary>
public static class BehaviorCatalog
{
    /// <summary>Nicnedělání.</summary>
    public const string Idle = "idle";
    /// <summary>Hledat vodu (startovní akce docs).</summary>
    public const string SeekWater = "seek_water";
    /// <summary>Pít (startovní akce docs).</summary>
    public const string Drink = "drink";
    /// <summary>Hledat potravu.</summary>
    public const string SeekFood = "seek_food";
    /// <summary>Jíst (startovní akce docs).</summary>
    public const string Eat = "eat";
    /// <summary>Odpočívat (startovní akce docs).</summary>
    public const string Rest = "rest";
    /// <summary>Spát.</summary>
    public const string Sleep = "sleep";
    /// <summary>Utéct (startovní akce docs).</summary>
    public const string Flee = "flee";
    /// <summary>Následovat stádo (startovní akce docs).</summary>
    public const string FollowHerd = "follow_herd";
    /// <summary>Lovit (plížení, honička).</summary>
    public const string Hunt = "hunt";
    /// <summary>Zkoumání.</summary>
    public const string Explore = "explore";
    /// <summary>Čištění.</summary>
    public const string Groom = "groom";

    static readonly string[] Known =
    {
        Idle, SeekWater, Drink, SeekFood, Eat, Rest, Sleep, Flee, FollowHerd, Hunt, Explore, Groom,
    };

    /// <summary>Startovní sada katalogu.</summary>
    public static IReadOnlyList<string> All => Known;

    /// <summary>Je id platné (malá písmena a–z, číslice a „_“, začíná písmenem)?</summary>
    /// <param name="id">Id činnosti.</param>
    public static bool IsValidId(string? id) => ModuleGraph.IsValidId(id);

    /// <summary>Je id ve startovní sadě katalogu? Neznámé id není chyba — druh si může přidat vlastní činnost.</summary>
    /// <param name="id">Id činnosti.</param>
    public static bool IsKnown(string id) => Array.IndexOf(Known, id) >= 0;
}
