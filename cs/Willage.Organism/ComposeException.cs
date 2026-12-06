namespace Willage.Organism;

/// <summary>Důvod, proč se sada modulů nesestavila.</summary>
public enum ComposeError
{
    /// <summary>Modul je null, má prázdné nebo nepovolené Id, neplatnou kadenci, nebo prázdný / neplatný prvek v deklaraci (včetně Id závislostí).</summary>
    InvalidModule,
    /// <summary>Stejné Id má v sadě víc než jeden modul.</summary>
    DuplicateModuleId,
    /// <summary>Stejnou hodnotu si nárokuje víc než jeden modul, nebo ji jeden modul uvede dvakrát.</summary>
    DuplicateOwnedValue,
    /// <summary>Veřejné rozhraní modulu (odvozené od <see cref="IOrganismModule"/>, kromě něj samotného) implementuje víc než jeden modul.</summary>
    AmbiguousInterface,
    /// <summary>Povinná závislost v sadě chybí.</summary>
    MissingRequiredDependency,
    /// <summary>Závislosti tvoří cyklus.</summary>
    DependencyCycle,
    /// <summary>Entita nemá povinný modul <c>identita</c> (M01 je povinný pro každou entitu).</summary>
    MissingIdentity,
    /// <summary>Entita nemá povinný modul <c>atributy</c> (M02 je povinný pro každou entitu).</summary>
    MissingAttributes,
    /// <summary>Identita jedince odkazuje na jiný objekt druhu, než který patří definici (<c>IIdentity.Species</c> musí být tentýž objekt jako <c>OrganismDefinition.Identity</c>).</summary>
    SpeciesMismatch,
    /// <summary>Deklarace instance modulu (závislosti, vlastněné hodnoty, kadence) se neshoduje s <see cref="ModuleDescriptor"/> v definici druhu.</summary>
    ModuleMismatch,
}

/// <summary>Chyba skládání entity z modulů; vzniká hned při <see cref="OrganismFacade.Compose"/> (tj. při načtení druhu), ne za běhu.</summary>
public sealed class ComposeException : Exception
{
    /// <summary>Kód chyby.</summary>
    public ComposeError Error { get; }
    /// <summary>Modul, kterého se chyba týká (u cyklu první v cyklu); může být null.</summary>
    public string? ModuleId { get; }
    /// <summary>Další dotčená Id (chybějící závislost; cyklus v pořadí hran; druhý modul se stejným Id / hodnotou / rozhraním).</summary>
    public IReadOnlyList<string> Related { get; }

    /// <summary>Vytvoří výjimku skládání s kódem, textem a volitelně Id dotčených modulů.</summary>
    /// <param name="error">Důvod selhání.</param>
    /// <param name="message">České hlášení pro diagnostiku.</param>
    /// <param name="moduleId">Modul, kterého se chyba týká.</param>
    /// <param name="related">Další dotčená Id nebo názvy.</param>
    public ComposeException(ComposeError error, string message, string? moduleId = null, IReadOnlyList<string>? related = null)
        : base(message)
    {
        Error = error; ModuleId = moduleId; Related = related ?? Array.Empty<string>();
    }
}
