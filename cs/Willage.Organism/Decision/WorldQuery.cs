namespace Willage.Organism.Decision;

/// <summary>Druh prostředku, na který se M06 ptá světa (rozsah řezu 2: potrava a voda).</summary>
public enum ResourceKind
{
    /// <summary>Zdroj potravy pro ACT.Eat.</summary>
    Food,
    /// <summary>Zdroj vody pro ACT.Drink.</summary>
    Water,
    /// <summary>Mrtvola jako zdroj pro ACT.Feed (řez 5).</summary>
    Carcass,
}

/// <summary>
/// Druh entity ve světě pro porovnání s druhem cíle, který činnost vyžaduje
/// (data konfigurace). Pracovní výčet řezu 2; konkrétní druhy určí konfigurace
/// a svět, ne kód modulu.
/// </summary>
public enum WorldEntityKind
{
    /// <summary>Bez požadavku na druh cíle.</summary>
    None = 0,
    /// <summary>Kořist pro ACT.Hunt.</summary>
    Prey,
    /// <summary>Hrozba.</summary>
    Threat,
    /// <summary>Příslušník téhož druhu.</summary>
    Conspecific,
    /// <summary>Jiná entita.</summary>
    Other,
}

/// <summary>
/// Odpověď světa na dotaz na entitu: poloha x;z v metrech, druh entity
/// a rychlost pohybu. Rychlost je pozorovatelný projev entity; lov podle ní
/// pozná utíkající kořist (řez 4, R4-04), vnitřní stav kořisti svět nevystavuje.
/// </summary>
/// <param name="EntityId">Id entity.</param>
/// <param name="X">Poloha X (m).</param>
/// <param name="Z">Poloha Z (m).</param>
/// <param name="Kind">Druh entity.</param>
public readonly record struct WorldEntityInfo(string EntityId, double X, double Z, WorldEntityKind Kind)
{
    readonly double _speedMS;

    /// <summary>
    /// Rychlost pohybu entity v m/s (reálná sekunda), jak ji zná svět; výchozí 0.
    /// Nepoziční vlastnost, aby poziční konstruktor i čtyřprvková dekonstrukce
    /// zůstaly beze změny; rovnost záznamu rychlost zahrnuje. Hodnota musí být
    /// konečná a nezáporná, jinak ArgumentOutOfRangeException: NaN by lov tiše
    /// četl jako stojící kořist a nekonečno jako utíkající (audit 4A).
    /// </summary>
    public double SpeedMS
    {
        get => _speedMS;
        init
        {
            if (!double.IsFinite(value) || value < 0)
                throw new ArgumentOutOfRangeException(nameof(SpeedMS), value,
                    "Rychlost entity musí být konečné číslo ≥ 0.");
            _speedMS = value;
        }
    }
}

/// <summary>Odpověď světa na dotaz na zdroj prostředku: bod zdroje a dostupnost.</summary>
/// <param name="ResourceId">Id zdroje.</param>
/// <param name="X">Poloha X (m).</param>
/// <param name="Z">Poloha Z (m).</param>
/// <param name="Available">Je zdroj dostupný?</param>
public readonly record struct WorldResourceInfo(string ResourceId, double X, double Z, bool Available)
{
    readonly double _remainingMassKg;
    readonly double _energyKJPer100g;
    readonly double _smellOutputRadiusM;

    /// <summary>Zbývající hmota zdroje v kg; u mrtvoly, u Food a Water výchozí 0.</summary>
    public double RemainingMassKg
    {
        get => _remainingMassKg;
        init
        {
            if (!double.IsFinite(value) || value < 0)
                throw new ArgumentOutOfRangeException(nameof(RemainingMassKg), value,
                    "Zbývající hmota musí být konečné číslo ≥ 0.");
            _remainingMassKg = value;
        }
    }

    /// <summary>Energie potravy na 100 g v kJ; u mrtvoly, u Food a Water výchozí 0.</summary>
    public double EnergyKJPer100g
    {
        get => _energyKJPer100g;
        init
        {
            if (!double.IsFinite(value) || value < 0)
                throw new ArgumentOutOfRangeException(nameof(EnergyKJPer100g), value,
                    "Energie potravy musí být konečné číslo ≥ 0.");
            _energyKJPer100g = value;
        }
    }

    /// <summary>Výstupní rádius pachu v m (data mrtvoly, řez 5); Food a Water mají 0.</summary>
    public double SmellOutputRadiusM
    {
        get => _smellOutputRadiusM;
        init
        {
            if (!double.IsFinite(value) || value < 0)
                throw new ArgumentOutOfRangeException(nameof(SmellOutputRadiusM), value,
                    "Rádius pachu musí být konečné číslo ≥ 0.");
            _smellOutputRadiusM = value;
        }
    }
}

/// <summary>Zápisová služba světa pro usmrcení kořisti a krmení z mrtvoly (řez 5). Není modul.</summary>
public interface IWorldCarcassAccess
{
    /// <summary>
    /// Lovec ohlásí usmrcení kořisti v kroku ST.Hunt.ulovek. Svět kořist odebere
    /// a na jejím místě vytvoří mrtvolu; false, když entita už není živá kořist.
    /// </summary>
    bool TryReportKill(long tick, string preyEntityId, out WorldResourceInfo carcass);

    /// <summary>
    /// Odebere z mrtvoly nejvýše requestedKg hmoty a vrátí skutečně odebranou hmotu.
    /// </summary>
    double ConsumeCarcass(long tick, string carcassId, double requestedKg);
}

/// <summary>
/// Dotaz na svět (OPEN.64): svět kandidáty nesestavuje ani nehodnotí, jen odpovídá.
/// Není to modul organismu, je to služba světa předaná modulu rozhodování volajícím
/// přes konstruktor, stejně jako sink logu. Rozsah řezu 2: poloha a druh vnímané
/// entity a nejbližší zdroj prostředku podle druhu. Signatury jsou bez alokací
/// (bool a out struktura, žádné IEnumerable ani List). Produkční implementace
/// zatím neexistuje; ve scénářích svět nahrazuje testovací stub.
/// </summary>
public interface IWorldQuery
{
    /// <summary>Poloha a druh entity podle id; false, když entita ve světě není.</summary>
    /// <param name="entityId">Id vnímané entity.</param>
    /// <param name="entity">Poloha a druh entity.</param>
    bool TryGetEntity(string entityId, out WorldEntityInfo entity);

    /// <summary>Nejbližší zdroj prostředku daného druhu od polohy (x, z); false, když žádný není.</summary>
    /// <param name="kind">Druh prostředku.</param>
    /// <param name="x">Poloha jedince X (m).</param>
    /// <param name="z">Poloha jedince Z (m).</param>
    /// <param name="resource">Bod zdroje a dostupnost.</param>
    bool TryGetNearestResource(ResourceKind kind, double x, double z, out WorldResourceInfo resource);

    /// <summary>Zdroj prostředku podle id; false, když ve světě není (řez 5B).</summary>
    bool TryGetResource(ResourceKind kind, string resourceId, out WorldResourceInfo resource);
}
