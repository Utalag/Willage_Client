using Willage.Organism.Needs;

namespace Willage.Organism.Decision;

/// <summary>Proud záznamu logu rozhodování: rozhodnutí, přechody workflow a události.</summary>
public enum DecisionLogKind
{
    /// <summary>Záznam rozhodnutí včetně kandidátů a složek skóre.</summary>
    Decision,
    /// <summary>Přechod stavu workflow (vstup, přerušení, dokončení, návrat do M06).</summary>
    WorkflowTransition,
    /// <summary>Událost, kterou M06 vyrábí nebo přijímá.</summary>
    Event,
}

/// <summary>
/// Typovaný záznam logu rozhodování. Žádné skládání řetězců v tiku; id činností,
/// workflow a událostí jsou stabilní identifikátory ze specifikace. Pořadí záznamů
/// je deterministické: tik, id entity, pořadové číslo v rámci tiku a entity.
/// </summary>
public readonly record struct DecisionLogRecord
{
    /// <summary>Proud záznamu.</summary>
    public DecisionLogKind Kind { get; init; }
    /// <summary>Tik záznamu.</summary>
    public long Tick { get; init; }
    /// <summary>Pořadové číslo záznamu v rámci entity.</summary>
    public long Sequence { get; init; }
    /// <summary>Id entity.</summary>
    public string EntityId { get; init; }
    /// <summary>Vrstva rozhodnutí; jen u záznamu rozhodnutí.</summary>
    public DecisionLayer Layer { get; init; }
    /// <summary>Důvod přepočtu; jen u záznamu rozhodnutí.</summary>
    public RecalculationReason Reason { get; init; }
    /// <summary>Záznam rozhodnutí; jen u proudu rozhodnutí.</summary>
    public DecisionTrace Trace { get; init; }
    /// <summary>Id workflow; jen u přechodu workflow.</summary>
    public string WorkflowId { get; init; }
    /// <summary>Krok workflow, ze kterého se přechází; prázdné při vstupu.</summary>
    public string FromStep { get; init; }
    /// <summary>Krok workflow, do kterého se přechází; prázdné při návratu do M06.</summary>
    public string ToStep { get; init; }
    /// <summary>Id přechodu TR z X8, pokud pro přechod existuje; jinak prázdné.</summary>
    public string TransitionId { get; init; }
    /// <summary>Id události, např. M06.EV.IntentInterrupted; jen u proudu událostí.</summary>
    public string EventId { get; init; }
    /// <summary>Výrobce události (id modulu); jen u proudu událostí.</summary>
    public string Producer { get; init; }
    /// <summary>Id činnosti záznamu (payload události nebo přechodu).</summary>
    public string ActivityId { get; init; }
    /// <summary>Cíl záznamu (payload události).</summary>
    public IntentTarget Target { get; init; }
    /// <summary>Skóre záznamu (payload události IntentSelected).</summary>
    public double Score { get; init; }
    /// <summary>Plánovaná délka záměru v ticích (payload události IntentSelected).</summary>
    public int PlannedTicks { get; init; }
    /// <summary>Důvod přerušení (payload události IntentInterrupted).</summary>
    public InterruptReason InterruptReason { get; init; }
    /// <summary>Stupeň únavy (payload události ForcedRestTriggered).</summary>
    public FatigueStage FatigueStage { get; init; }
}

/// <summary>
/// Sink logu rozhodování. Modul zapisuje do sinku předaného volajícím; výchozí je
/// prázdný sink (logování vypnuté). Zápis v ustáleném tiku nesmí alokovat.
/// </summary>
public interface IDecisionLogSink
{
    /// <summary>Zapíše záznam logu.</summary>
    /// <param name="record">Záznam rozhodnutí, přechodu workflow nebo události.</param>
    void Write(in DecisionLogRecord record);
}

/// <summary>Prázdný sink: logování vypnuté, zápis nic nedělá a nealokuje.</summary>
public sealed class NullDecisionLogSink : IDecisionLogSink
{
    /// <summary>Sdílená instance prázdného sinku.</summary>
    public static NullDecisionLogSink Instance { get; } = new();

    /// <inheritdoc />
    public void Write(in DecisionLogRecord record) { }
}

/// <summary>
/// Sink do předalokovaného bufferu pro testy a ladění. Přetečení se řeší počítadlem
/// zahozených záznamů, ne růstem v tiku. Export do textu se dělá mimo tik z bufferu.
/// </summary>
public sealed class BufferedDecisionLogSink : IDecisionLogSink
{
    readonly DecisionLogRecord[] _records;
    int _count;

    /// <summary>Vytvoří sink s předalokovaným bufferem dané kapacity.</summary>
    /// <param name="capacity">Kapacita bufferu v záznamech (kladná).</param>
    public BufferedDecisionLogSink(int capacity)
    {
        if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity), capacity, "Kapacita bufferu musí být kladná.");
        _records = new DecisionLogRecord[capacity];
    }

    /// <summary>Počet zapsaných záznamů.</summary>
    public int Count => _count;
    /// <summary>Počet záznamů zahozených při přetečení bufferu.</summary>
    public long Dropped { get; private set; }
    /// <summary>Kapacita bufferu.</summary>
    public int Capacity => _records.Length;

    /// <summary>Záznam na indexu v pořadí zápisu.</summary>
    /// <param name="index">Index 0 až <see cref="Count"/>−1.</param>
    public DecisionLogRecord this[int index]
    {
        get
        {
            if ((uint)index >= (uint)_count)
                throw new ArgumentOutOfRangeException(nameof(index), index, "Index záznamu mimo buffer logu.");
            return _records[index];
        }
    }

    /// <inheritdoc />
    public void Write(in DecisionLogRecord record)
    {
        if (_count < _records.Length) _records[_count++] = record;
        else Dropped++;
    }

    /// <summary>Vyprázdní buffer; kapacita zůstává předalokovaná.</summary>
    public void Clear()
    {
        _count = 0;
        Dropped = 0;
    }
}
