namespace Willage.Organism.Psychology;

/// <summary>
/// Katalog rysů osobnosti (data, ne enum; docs M10: <c>PersonalityTraitCatalog</c> = <c>RysyPovahy</c>).
/// Hodnota rysu je 0–100; katalog je otevřený, druh si může přidat vlastní id ve <see cref="SpeciesPersonality"/>.
/// </summary>
public static class PersonalityTraitCatalog
{
    /// <summary>Společenskost.</summary>
    public const string Sociability = "sociability";
    /// <summary>Agresivita.</summary>
    public const string Aggression = "aggression";
    /// <summary>Zvědavost.</summary>
    public const string Curiosity = "curiosity";
    /// <summary>Odvaha (<c>Statecnost</c> v mapování ZivaBytost).</summary>
    public const string Courage = "courage";
    /// <summary>Bázlivost (vlastník psychika, Jan t1319u).</summary>
    public const string Fearfulness = "fearfulness";
    /// <summary>Trpělivost.</summary>
    public const string Patience = "patience";
    /// <summary>Aktivita.</summary>
    public const string Activity = "activity";
    /// <summary>Přizpůsobivost.</summary>
    public const string Adaptability = "adaptability";
    /// <summary>Kognitivní sklony (≠ atribut Inteligence).</summary>
    public const string Intelligence = "intelligence";
    /// <summary>Empatie.</summary>
    public const string Empathy = "empathy";
    /// <summary>Dominance.</summary>
    public const string Dominance = "dominance";
    /// <summary>Loajalita (rys; ≠ důvěra ve vztahu).</summary>
    public const string Loyalty = "loyalty";

    /// <summary>Startovní sada rysů (docs M10, „Společný model skóre (0–100)“).</summary>
    public static IReadOnlyList<string> All { get; } = new[]
    {
        Sociability, Aggression, Curiosity, Courage, Fearfulness, Patience,
        Activity, Adaptability, Intelligence, Empathy, Dominance, Loyalty,
    };

    /// <summary>Je id rysu platné (malá písmena a–z, číslice a „_“, začíná písmenem)? Katalog je otevřený.</summary>
    /// <param name="id">Id rysu.</param>
    public static bool IsValidId(string? id) => ModuleGraph.IsValidId(id);
}
