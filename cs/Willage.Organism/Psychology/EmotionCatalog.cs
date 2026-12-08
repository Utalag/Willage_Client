namespace Willage.Organism.Psychology;

/// <summary>
/// Katalog doplňkových emocí mimo osm kategorií enumu (data, ne enum; docs M10: <c>EmotionCatalog</c>).
/// Každá položka má id a kategorii, do které spadá. Katalog je otevřený: neznámé id smí volat jen s výslovnou kategorií.
/// </summary>
public static class EmotionCatalog
{
    /// <summary>Zvědavost.</summary>
    public const string Curiosity = "curiosity";
    /// <summary>Frustrace.</summary>
    public const string Frustration = "frustration";
    /// <summary>Žal.</summary>
    public const string Grief = "grief";
    /// <summary>Žárlivost.</summary>
    public const string Jealousy = "jealousy";
    /// <summary>Vděčnost.</summary>
    public const string Gratitude = "gratitude";
    /// <summary>Stud.</summary>
    public const string Shame = "shame";
    /// <summary>Vina.</summary>
    public const string Guilt = "guilt";

    /// <summary>Startovní sada doplňkových emocí. PRACOVNÍ HODNOTA – nerozhodnuto Janem: docs M10 uvádějí jen příklady (Curiosity, Frustration, Grief, Jealousy) a zařazení do kategorií neřeší.</summary>
    public static IReadOnlyDictionary<string, EmotionCategory> All { get; } = new Dictionary<string, EmotionCategory>(StringComparer.Ordinal)
    {
        [Curiosity] = EmotionCategory.Surprise,
        [Frustration] = EmotionCategory.Anger,
        [Grief] = EmotionCategory.Sadness,
        [Jealousy] = EmotionCategory.Anger,
        [Gratitude] = EmotionCategory.Affection,
        [Shame] = EmotionCategory.Sadness,
        [Guilt] = EmotionCategory.Sadness,
    };

    /// <summary>Je id emoce platné (malá písmena a–z, číslice a „_“, začíná písmenem)?</summary>
    /// <param name="id">Id emoce.</param>
    public static bool IsValidId(string? id) => ModuleGraph.IsValidId(id);

    /// <summary>Kategorie, do které emoce spadá; false, pokud katalog emoci nezná.</summary>
    /// <param name="id">Id emoce.</param>
    /// <param name="category">Nalezená kategorie.</param>
    public static bool TryGetCategory(string? id, out EmotionCategory category)
    {
        if (id is not null && All.TryGetValue(id, out category)) return true;
        category = default;
        return false;
    }
}
