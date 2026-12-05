namespace Willage.Organism;

/// <summary>
/// Fasáda entity: jediné místo, přes které ostatní systémy (simulace, boj, UI) sahají na moduly organismu.
/// Sestavení ověří celou sadu a při chybě selže hned (<see cref="ComposeException"/>), tedy při načtení druhu.
/// </summary>
public sealed class OrganismFacade
{
    /// <summary>Ověřená sada modulů v pořadí výpočtu.</summary>
    public ModuleSet Modules { get; }

    OrganismFacade(ModuleSet modules) => Modules = modules;

    /// <summary>
    /// Sestaví a ověří sadu modulů. Selže s <see cref="ComposeException"/>, když je Id modulu nebo závislosti
    /// neplatné, kadence je <see cref="CadenceKind.None"/> nebo periodická s intervalem ≤ 0, Id je duplicitní,
    /// hodnotu si nárokují dva moduly, stejné veřejné rozhraní implementuje víc modulů, chybí povinná závislost
    /// nebo závislosti tvoří cyklus. Chybějící volitelná závislost je v pořádku.
    /// </summary>
    /// <param name="modules">Moduly entity; pořadí předání slouží jako tie-break při stejném pořadí výpočtu.</param>
    public static OrganismFacade Compose(IEnumerable<IOrganismModule> modules)
    {
        ArgumentNullException.ThrowIfNull(modules);
        return new OrganismFacade(ModuleSet.Build(modules));
    }

    /// <summary>Modul s veřejným rozhraním <typeparamref name="T"/>; null, pokud ho entita nemá.</summary>
    /// <typeparam name="T">Veřejné rozhraní hledaného modulu.</typeparam>
    public T? Find<T>() where T : class => Modules.Find<T>();

    /// <summary>Modul s veřejným rozhraním <typeparamref name="T"/>; chybí-li, výjimka.</summary>
    /// <typeparam name="T">Veřejné rozhraní hledaného modulu.</typeparam>
    public T Get<T>() where T : class => Modules.Get<T>();

    /// <summary>Zjistí, zda entita obsahuje modul s daným Id.</summary>
    /// <param name="moduleId">Id hledaného modulu.</param>
    public bool Has(string moduleId) => Modules.Contains(moduleId);
}
