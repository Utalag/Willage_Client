namespace Willage.Organism;

/// <summary>
/// Fasáda entity: jediné místo, přes které ostatní systémy (simulace, boj, UI) sahají na moduly organismu.
/// Sestavení ověří celou sadu a při chybě selže hned (<see cref="ComposeException"/>), tedy při načtení druhu.
/// </summary>
public sealed class OrganismFacade
{
    /// <summary>Ověřená sada modulů v pořadí výpočtu.</summary>
    public ModuleSet Modules { get; }

    OrganismFacade(ModuleSet moduly) => Modules = moduly;

    /// <summary>
    /// Sestaví a ověří sadu modulů. Selže s <see cref="ComposeException"/>, když je Id modulu neplatné nebo
    /// duplicitní, hodnotu si nárokují dva moduly, chybí povinná závislost nebo závislosti tvoří cyklus.
    /// Chybějící volitelná závislost je v pořádku.
    /// </summary>
    public static OrganismFacade Compose(IEnumerable<IOrganismModule> moduly)
    {
        ArgumentNullException.ThrowIfNull(moduly);
        return new OrganismFacade(ModuleSet.Build(moduly));
    }

    /// <summary>Modul s veřejným rozhraním <typeparamref name="T"/>; null, pokud ho entita nemá.</summary>
    public T? Find<T>() where T : class => Modules.Find<T>();

    /// <summary>Modul s veřejným rozhraním <typeparamref name="T"/>; chybí-li, výjimka.</summary>
    public T Get<T>() where T : class => Modules.Get<T>();

    public bool Has(string moduleId) => Modules.Contains(moduleId);
}
