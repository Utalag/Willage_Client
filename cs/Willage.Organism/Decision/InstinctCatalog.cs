namespace Willage.Organism.Decision;

/// <summary>Katalog instinktů (<c>InstinctCatalog</c> z docs M06): váhy položek drží <see cref="SpeciesDecision.InstinctWeights"/>.</summary>
public static class InstinctCatalog
{
    /// <summary>Lov.</summary>
    public const string Hunting = "hunting";
    /// <summary>Úkryt / skrývání.</summary>
    public const string Hiding = "hiding";
    /// <summary>Migrace.</summary>
    public const string Migration = "migration";
    /// <summary>Hnízdění.</summary>
    public const string Nesting = "nesting";

    static readonly string[] Known = { Hunting, Hiding, Migration, Nesting };

    /// <summary>Startovní sada katalogu.</summary>
    public static IReadOnlyList<string> All => Known;

    /// <summary>Je id platné (malá písmena a–z, číslice a „_“, začíná písmenem)?</summary>
    /// <param name="id">Id instinktu.</param>
    public static bool IsValidId(string? id) => ModuleGraph.IsValidId(id);

    /// <summary>Je id ve startovní sadě katalogu?</summary>
    /// <param name="id">Id instinktu.</param>
    public static bool IsKnown(string id) => Array.IndexOf(Known, id) >= 0;
}
