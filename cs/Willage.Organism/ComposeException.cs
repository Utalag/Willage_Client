namespace Willage.Organism;

/// <summary>Důvod, proč se sada modulů nesestavila.</summary>
public enum ComposeError
{
    /// <summary>Modul je null, má prázdné nebo nepovolené Id, nebo prázdný / null prvek v deklaraci.</summary>
    InvalidModule,
    DuplicateModuleId,
    DuplicateOwnedValue,
    MissingRequiredDependency,
    DependencyCycle,
}

/// <summary>Chyba skládání entity z modulů; vzniká hned při <see cref="OrganismFacade.Compose"/> (tj. při načtení druhu), ne za běhu.</summary>
public sealed class ComposeException : Exception
{
    public ComposeError Error { get; }
    /// <summary>Modul, kterého se chyba týká (u cyklu první v cyklu); může být null.</summary>
    public string? ModuleId { get; }
    /// <summary>Další dotčená Id (chybějící závislost; cyklus v pořadí hran; druhý modul se stejným Id / hodnotou).</summary>
    public IReadOnlyList<string> Related { get; }

    public ComposeException(ComposeError error, string message, string? moduleId = null, IReadOnlyList<string>? related = null)
        : base(message)
    {
        Error = error; ModuleId = moduleId; Related = related ?? Array.Empty<string>();
    }
}
