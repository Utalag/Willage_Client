namespace Willage.Organism.Preferences;

/// <summary>
/// Katalog domén preferencí (data, ne enum — druh si může přidat vlastní doménu).
/// Startovní sada odpovídá docs M07: Food, Shelter, Sleep, Elimination, Social, Activity.
/// </summary>
public static class PreferenceDomainCatalog
{
    /// <summary>Potrava.</summary>
    public const string Food = "food";
    /// <summary>Úkryt.</summary>
    public const string Shelter = "shelter";
    /// <summary>Spánek.</summary>
    public const string Sleep = "sleep";
    /// <summary>Vyměšování.</summary>
    public const string Elimination = "elimination";
    /// <summary>Sociální.</summary>
    public const string Social = "social";
    /// <summary>Aktivita (činnost).</summary>
    public const string Activity = "activity";

    /// <summary>Startovní sada domén.</summary>
    public static IReadOnlyList<string> All { get; } = new[] { Food, Shelter, Sleep, Elimination, Social, Activity };

    /// <summary>Je id platné (malá písmena a–z, číslice a „_“, začíná písmenem)?</summary>
    /// <param name="id">Id domény.</param>
    public static bool IsValidId(string? id) => ModuleGraph.IsValidId(id);

    /// <summary>Je id ve startovní sadě katalogu? Neznámé id není chyba — druh si může přidat vlastní doménu.</summary>
    /// <param name="id">Id domény.</param>
    public static bool IsKnown(string? id) => id is not null && All.Contains(id, StringComparer.Ordinal);
}
