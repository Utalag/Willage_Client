using Willage.Organism.Attributes;

namespace Willage.Organism.Memory;

/// <summary>
/// Veřejné rozhraní modulu <c>pamet</c> (M08): zápis a dotaz na vzpomínky (místa, události, jedinci), kapacita a zapomínání.
/// Krátkodobá a dlouhodobá paměť, kapacita z druhu upravená inteligencí a pomalé mizení silných zážitků jsou Janovo rozhodnutí (t1299u).
/// </summary>
public interface IMemory : IOrganismModule
{
    /// <summary>Definice paměti druhu.</summary>
    SpeciesMemory Species { get; }
    /// <summary>Genetika paměti (korekce kapacity; zatím prázdný slot).</summary>
    GeneticMemory Genetics { get; }
    /// <summary>Atributy téhož jedince (kapacita se upravuje inteligencí).</summary>
    IAttributes Attributes { get; }
    /// <summary>Efektivní kapacita krátkodobé paměti.</summary>
    int ShortTermCapacity { get; }
    /// <summary>Efektivní kapacita dlouhodobé paměti.</summary>
    int LongTermCapacity { get; }
    /// <summary>Záznamy krátkodobé paměti (od nejstaršího).</summary>
    IReadOnlyList<MemoryRecord> ShortTerm { get; }
    /// <summary>Záznamy dlouhodobé paměti (od nejstaršího).</summary>
    IReadOnlyList<MemoryRecord> LongTerm { get; }
    /// <summary>Naučené reakce jedince.</summary>
    IReadOnlyList<LearnedResponse> LearnedResponses { get; }
    /// <summary>Získané změny osobnostních rysů.</summary>
    IReadOnlyList<AcquiredTraitDelta> TraitDeltas { get; }
    /// <summary>Poslední tik přepočtu (zapomínání).</summary>
    long LastUpdateTick { get; }

    /// <summary>Zapíše vzpomínku: opakování stejného klíče posílí záznam, silný záznam jde rovnou do dlouhodobé paměti.</summary>
    /// <param name="tick">Tik zápisu.</param>
    /// <param name="record">Nový záznam.</param>
    void Remember(long tick, MemoryRecord record);

    /// <summary>Zapomínání: úbytek síly záznamů za uplynulý čas a odstranění záznamů pod prahem.</summary>
    /// <param name="tick">Aktuální tik.</param>
    void Update(long tick);

    /// <summary>Záznamy daného druhu (dlouhodobé i krátkodobé, v tomto pořadí); null v parametrech = libovolná hodnota.</summary>
    /// <param name="kind">Druh vzpomínky.</param>
    /// <param name="subjectId">Předmět (místo, jedinec, potrava); null = libovolný.</param>
    /// <param name="sourceEntityId">Původce; null = libovolný.</param>
    IReadOnlyList<MemoryRecord> Recall(string kind, string? subjectId = null, string? sourceEntityId = null);

    /// <summary>Nejsilnější záznam daného druhu; null, pokud žádný není. Při shodě sil vyhrává starší.</summary>
    /// <param name="kind">Druh vzpomínky.</param>
    /// <param name="subjectId">Předmět; null = libovolný.</param>
    /// <param name="sourceEntityId">Původce; null = libovolný.</param>
    MemoryRecord? GetStrongest(string kind, string? subjectId = null, string? sourceEntityId = null);

    /// <summary>Nejsilnější vzpomínka na místo daného druhu (voda, potrava, nebezpečí, úkryt); null, pokud si jedinec místo nepamatuje.</summary>
    /// <param name="kind">Druh paměti místa z <see cref="MemoryKindCatalog.PlaceKinds"/>.</param>
    /// <param name="placeId">Id místa.</param>
    MemoryRecord? FindPlace(string kind, string placeId);

    /// <summary>Zaznamená opakování naučené reakce (podnět → aktivita); jiná aktivita pro tentýž podnět reakci nahradí.</summary>
    /// <param name="tick">Tik záznamu.</param>
    /// <param name="stimulusId">Podnět.</param>
    /// <param name="activityId">Preferovaná aktivita.</param>
    LearnedResponse LearnResponse(long tick, string stimulusId, string activityId);

    /// <summary>Naučená reakce na podnět; null, pokud žádná není.</summary>
    /// <param name="stimulusId">Podnět.</param>
    LearnedResponse? GetLearnedResponse(string stimulusId);

    /// <summary>Přidá získanou změnu osobnostního rysu (jen evidence; ořez na rozsah rysu dělá psychika).</summary>
    /// <param name="tick">Tik vzniku.</param>
    /// <param name="traitId">Id rysu.</param>
    /// <param name="delta">Změna rysu −100…+100.</param>
    /// <param name="sourceKind">Druh vzpomínky, ze které změna vznikla; null = bez vazby.</param>
    AcquiredTraitDelta AddTraitDelta(long tick, string traitId, double delta, string? sourceKind = null);

    /// <summary>Součet získaných změn daného rysu (bez ořezu na rozsah rysu).</summary>
    /// <param name="traitId">Id rysu.</param>
    double GetTraitDelta(string traitId);
}
