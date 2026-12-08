namespace Willage.Organism.Preferences;

/// <summary>Katalog druhů návyků (data, ne enum; docs M07: <c>HabitState</c>).</summary>
public static class HabitCatalog
{
    /// <summary>Opakovaný denní sled.</summary>
    public const string DailyRoutine = "daily_routine";
    /// <summary>Kdy a kde jí.</summary>
    public const string Feeding = "feeding";
    /// <summary>Místo a čas spánku.</summary>
    public const string Sleeping = "sleeping";
    /// <summary>Místo vyměšování.</summary>
    public const string Elimination = "elimination";
    /// <summary>S kým tráví čas.</summary>
    public const string Social = "social";

    /// <summary>Startovní sada návyků.</summary>
    public static IReadOnlyList<string> All { get; } = new[] { DailyRoutine, Feeding, Sleeping, Elimination, Social };

    /// <summary>Je id platné (malá písmena a–z, číslice a „_“, začíná písmenem)?</summary>
    /// <param name="id">Id návyku.</param>
    public static bool IsValidId(string? id) => ModuleGraph.IsValidId(id);
}
