namespace Willage.Organism.Decision;

/// <summary>Druh prostředku, na který se M06 ptá světa (rozsah řezu 2: potrava a voda).</summary>
public enum ResourceKind
{
    /// <summary>Zdroj potravy pro ACT.Eat.</summary>
    Food,
    /// <summary>Zdroj vody pro ACT.Drink.</summary>
    Water,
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
public readonly record struct WorldResourceInfo(string ResourceId, double X, double Z, bool Available);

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
}
