using System.Runtime.CompilerServices;
using Willage.Organism.Needs;

namespace Willage.Organism.Decision;

/// <summary>Proud záznamu logu rozhodování: rozhodnutí, přechody workflow a události.</summary>
public enum DecisionLogKind
{
    /// <summary>Záznam rozhodnutí (hlavička a odkaz do plochého bufferu kandidátů).</summary>
    Decision,
    /// <summary>Přechod stavu workflow (vstup, přerušení, dokončení, návrat do M06).</summary>
    WorkflowTransition,
    /// <summary>Událost, kterou M06 vyrábí nebo přijímá.</summary>
    Event,
}

/// <summary>
/// Záznam proudu rozhodnutí. Nese jen hlavičku rozhodnutí; kandidáti se složkami skóre
/// leží v plochém bufferu sinku od <see cref="CandidateOffset"/> v počtu
/// <see cref="CandidateCount"/>, takže rozhodnutí s jedním kandidátem zabere jeden slot.
/// Pořadí záznamů napříč proudy určuje tik, id entity a pořadové číslo.
/// </summary>
public readonly record struct DecisionLogEntry
{
    /// <summary>Tik rozhodnutí.</summary>
    public long Tick { get; init; }
    /// <summary>Pořadové číslo záznamu v rámci entity, společné pro všechny tři proudy.</summary>
    public long Sequence { get; init; }
    /// <summary>Id entity.</summary>
    public string EntityId { get; init; }
    /// <summary>Vrstva rozhodnutí.</summary>
    public DecisionLayer Layer { get; init; }
    /// <summary>Důvod přepočtu (kadence, nebo událost).</summary>
    public RecalculationReason Reason { get; init; }
    /// <summary>Id zvolené činnosti.</summary>
    public string SelectedActivityId { get; init; }
    /// <summary>Cíl zvoleného kandidáta.</summary>
    public IntentTarget SelectedTarget { get; init; }
    /// <summary>Skóre zvoleného kandidáta.</summary>
    public double SelectedScore { get; init; }
    /// <summary>Index prvního kandidáta v plochém bufferu sinku; nastavuje sink při zápisu.</summary>
    public int CandidateOffset { get; init; }
    /// <summary>Počet kandidátů uložených v plochém bufferu sinku.</summary>
    public int CandidateCount { get; init; }
    /// <summary>Počet kandidátů zahozených nad kapacitu záznamu rozhodnutí nebo bufferu sinku.</summary>
    public int DroppedCandidates { get; init; }
}

/// <summary>Záznam proudu přechodů workflow: jen pole přechodu, bez záznamu rozhodnutí.</summary>
public readonly record struct WorkflowTransitionLogEntry
{
    /// <summary>Tik přechodu.</summary>
    public long Tick { get; init; }
    /// <summary>Pořadové číslo záznamu v rámci entity, společné pro všechny tři proudy.</summary>
    public long Sequence { get; init; }
    /// <summary>Id entity.</summary>
    public string EntityId { get; init; }
    /// <summary>Id workflow.</summary>
    public string WorkflowId { get; init; }
    /// <summary>Krok workflow, ze kterého se přechází; prázdné při vstupu.</summary>
    public string FromStep { get; init; }
    /// <summary>Krok workflow, do kterého se přechází; prázdné při návratu do M06.</summary>
    public string ToStep { get; init; }
    /// <summary>Id přechodu TR z X8, pokud pro přechod existuje; jinak prázdné.</summary>
    public string TransitionId { get; init; }
    /// <summary>Id činnosti, jejíž workflow přechází (důvod přechodu nese id TR).</summary>
    public string ActivityId { get; init; }
}

/// <summary>Záznam proudu událostí: id události, výrobce a typovaný payload.</summary>
public readonly record struct DecisionEventLogEntry
{
    /// <summary>Tik události.</summary>
    public long Tick { get; init; }
    /// <summary>Pořadové číslo záznamu v rámci entity, společné pro všechny tři proudy.</summary>
    public long Sequence { get; init; }
    /// <summary>Id entity.</summary>
    public string EntityId { get; init; }
    /// <summary>Id události, např. M06.EV.IntentInterrupted.</summary>
    public string EventId { get; init; }
    /// <summary>Výrobce události (id modulu).</summary>
    public string Producer { get; init; }
    /// <summary>Id činnosti, které se událost týká (u přerušení přerušená činnost).</summary>
    public string ActivityId { get; init; }
    /// <summary>Cíl činnosti (payload).</summary>
    public IntentTarget Target { get; init; }
    /// <summary>Skóre (payload události IntentSelected).</summary>
    public double Score { get; init; }
    /// <summary>Plánovaná délka záměru v ticích (payload události IntentSelected).</summary>
    public int PlannedTicks { get; init; }
    /// <summary>Důvod přerušení (payload události IntentInterrupted).</summary>
    public InterruptReason InterruptReason { get; init; }
    /// <summary>Stupeň únavy (payload události ForcedRestTriggered).</summary>
    public FatigueStage FatigueStage { get; init; }
    /// <summary>Důvod dokončení (payload události IntentCompleted); u ostatních událostí None.</summary>
    public CompletionReason CompletionReason { get; init; }
}

/// <summary>Odkaz na záznam v jednom ze tří proudů; slouží ke sloučenému pořadí mimo tik.</summary>
/// <param name="Kind">Proud záznamu.</param>
/// <param name="Index">Index záznamu v proudu.</param>
public readonly record struct DecisionLogRef(DecisionLogKind Kind, int Index);

/// <summary>
/// Sink logu rozhodování se třemi typovanými proudy. Modul zapisuje do sinku předaného
/// volajícím; výchozí je prázdný sink (logování vypnuté). Zápis v ustáleném tiku nesmí alokovat.
/// </summary>
public interface IDecisionLogSink
{
    /// <summary>Zapíše rozhodnutí: hlavičku a kandidáty, které si sink zkopíruje.</summary>
    /// <param name="entry">Hlavička rozhodnutí; <see cref="DecisionLogEntry.CandidateOffset"/> nastaví sink.</param>
    /// <param name="candidates">Kandidáti rozhodnutí, platní jen během volání.</param>
    void WriteDecision(in DecisionLogEntry entry, ReadOnlySpan<TraceCandidate> candidates);

    /// <summary>Zapíše přechod workflow.</summary>
    /// <param name="entry">Záznam přechodu.</param>
    void WriteTransition(in WorkflowTransitionLogEntry entry);

    /// <summary>Zapíše událost.</summary>
    /// <param name="entry">Záznam události.</param>
    void WriteEvent(in DecisionEventLogEntry entry);
}

/// <summary>Prázdný sink: logování vypnuté, zápis nic nedělá a nealokuje.</summary>
public sealed class NullDecisionLogSink : IDecisionLogSink
{
    /// <summary>Sdílená instance prázdného sinku.</summary>
    public static NullDecisionLogSink Instance { get; } = new();

    /// <inheritdoc />
    public void WriteDecision(in DecisionLogEntry entry, ReadOnlySpan<TraceCandidate> candidates) { }
    /// <inheritdoc />
    public void WriteTransition(in WorkflowTransitionLogEntry entry) { }
    /// <inheritdoc />
    public void WriteEvent(in DecisionEventLogEntry entry) { }
}

/// <summary>
/// Sink do předalokovaných bufferů pro testy a ladění: tři proudy a plochý buffer
/// kandidátů. Přetečení se řeší počítadly zahozených záznamů, ne růstem v tiku.
/// Sloučené pořadí, hash a export se počítají mimo tik.
/// </summary>
public sealed class BufferedDecisionLogSink : IDecisionLogSink
{
    readonly DecisionLogEntry[] _decisions;
    readonly WorkflowTransitionLogEntry[] _transitions;
    readonly DecisionEventLogEntry[] _events;
    readonly TraceCandidate[] _candidates;
    int _decisionCount, _transitionCount, _eventCount, _candidateCount;

    /// <summary>Vytvoří sink se stejnou kapacitou všech tří proudů a dvojnásobkem pro kandidáty.</summary>
    /// <param name="capacity">Kapacita každého proudu v záznamech (kladná).</param>
    public BufferedDecisionLogSink(int capacity)
        : this(capacity, capacity, capacity, checked(capacity * 2)) { }

    /// <summary>Vytvoří sink s předalokovanými buffery daných kapacit.</summary>
    /// <param name="decisionCapacity">Kapacita proudu rozhodnutí (kladná).</param>
    /// <param name="transitionCapacity">Kapacita proudu přechodů workflow (kladná).</param>
    /// <param name="eventCapacity">Kapacita proudu událostí (kladná).</param>
    /// <param name="candidateCapacity">Kapacita plochého bufferu kandidátů (kladná).</param>
    public BufferedDecisionLogSink(int decisionCapacity, int transitionCapacity, int eventCapacity, int candidateCapacity)
    {
        _decisions = new DecisionLogEntry[Positive(decisionCapacity, nameof(decisionCapacity))];
        _transitions = new WorkflowTransitionLogEntry[Positive(transitionCapacity, nameof(transitionCapacity))];
        _events = new DecisionEventLogEntry[Positive(eventCapacity, nameof(eventCapacity))];
        _candidates = new TraceCandidate[Positive(candidateCapacity, nameof(candidateCapacity))];
    }

    static int Positive(int value, string name)
        => value >= 1 ? value : throw new ArgumentOutOfRangeException(name, value, "Kapacita bufferu musí být kladná.");

    /// <summary>Celkový počet zapsaných záznamů ve všech třech proudech.</summary>
    public int Count => _decisionCount + _transitionCount + _eventCount;
    /// <summary>Zapsaná rozhodnutí v pořadí zápisu.</summary>
    public ReadOnlySpan<DecisionLogEntry> Decisions => _decisions.AsSpan(0, _decisionCount);
    /// <summary>Zapsané přechody workflow v pořadí zápisu.</summary>
    public ReadOnlySpan<WorkflowTransitionLogEntry> Transitions => _transitions.AsSpan(0, _transitionCount);
    /// <summary>Zapsané události v pořadí zápisu.</summary>
    public ReadOnlySpan<DecisionEventLogEntry> Events => _events.AsSpan(0, _eventCount);
    /// <summary>Počet obsazených slotů plochého bufferu kandidátů.</summary>
    public int CandidateCount => _candidateCount;

    /// <summary>Rozhodnutí zahozená při přetečení proudu rozhodnutí.</summary>
    public long DroppedDecisions { get; private set; }
    /// <summary>Přechody zahozené při přetečení proudu přechodů.</summary>
    public long DroppedTransitions { get; private set; }
    /// <summary>Události zahozené při přetečení proudu událostí.</summary>
    public long DroppedEvents { get; private set; }
    /// <summary>Kandidáti zahození při přetečení plochého bufferu kandidátů.</summary>
    public long DroppedCandidates { get; private set; }
    /// <summary>Celkový počet zahozených záznamů všech tří proudů (bez kandidátů).</summary>
    public long DroppedCount => DroppedDecisions + DroppedTransitions + DroppedEvents;

    /// <summary>Velikost předalokovaných bufferů v bajtech (pro report paměti).</summary>
    public long AllocatedBytes =>
        (long)_decisions.Length * Unsafe.SizeOf<DecisionLogEntry>()
        + (long)_transitions.Length * Unsafe.SizeOf<WorkflowTransitionLogEntry>()
        + (long)_events.Length * Unsafe.SizeOf<DecisionEventLogEntry>()
        + (long)_candidates.Length * Unsafe.SizeOf<TraceCandidate>();

    /// <summary>Kandidáti daného rozhodnutí z plochého bufferu.</summary>
    /// <param name="entry">Rozhodnutí zapsané tímto sinkem.</param>
    public ReadOnlySpan<TraceCandidate> GetCandidates(in DecisionLogEntry entry)
    {
        if (entry.CandidateOffset < 0 || entry.CandidateCount < 0
            || entry.CandidateOffset + entry.CandidateCount > _candidateCount)
            throw new ArgumentOutOfRangeException(nameof(entry), "Rozhodnutí neodkazuje do bufferu kandidátů tohoto sinku.");
        return _candidates.AsSpan(entry.CandidateOffset, entry.CandidateCount);
    }

    /// <inheritdoc />
    public void WriteDecision(in DecisionLogEntry entry, ReadOnlySpan<TraceCandidate> candidates)
    {
        if (_decisionCount >= _decisions.Length)
        {
            DroppedDecisions++;
            return;
        }
        var stored = Math.Min(candidates.Length, _candidates.Length - _candidateCount);
        var missing = candidates.Length - stored;
        candidates[..stored].CopyTo(_candidates.AsSpan(_candidateCount));
        _decisions[_decisionCount++] = entry with
        {
            CandidateOffset = _candidateCount,
            CandidateCount = stored,
            DroppedCandidates = entry.DroppedCandidates + missing,
        };
        _candidateCount += stored;
        DroppedCandidates += missing;
    }

    /// <inheritdoc />
    public void WriteTransition(in WorkflowTransitionLogEntry entry)
    {
        if (_transitionCount < _transitions.Length) _transitions[_transitionCount++] = entry;
        else DroppedTransitions++;
    }

    /// <inheritdoc />
    public void WriteEvent(in DecisionEventLogEntry entry)
    {
        if (_eventCount < _events.Length) _events[_eventCount++] = entry;
        else DroppedEvents++;
    }

    /// <summary>Vyprázdní buffery a počítadla; kapacita zůstává předalokovaná.</summary>
    public void Clear()
    {
        _decisionCount = _transitionCount = _eventCount = _candidateCount = 0;
        DroppedDecisions = DroppedTransitions = DroppedEvents = DroppedCandidates = 0;
    }

    /// <summary>
    /// Sloučené deterministické pořadí všech tří proudů podle tiku, id entity (ordinálně)
    /// a pořadového čísla. Alokuje, volá se mimo tik.
    /// </summary>
    public DecisionLogRef[] GetMergedOrder()
    {
        var refs = new DecisionLogRef[Count];
        var n = 0;
        for (var i = 0; i < _decisionCount; i++) refs[n++] = new DecisionLogRef(DecisionLogKind.Decision, i);
        for (var i = 0; i < _transitionCount; i++) refs[n++] = new DecisionLogRef(DecisionLogKind.WorkflowTransition, i);
        for (var i = 0; i < _eventCount; i++) refs[n++] = new DecisionLogRef(DecisionLogKind.Event, i);
        Array.Sort(refs, (a, b) =>
        {
            var (ta, ea, sa) = Key(a);
            var (tb, eb, sb) = Key(b);
            var c = ta.CompareTo(tb);
            if (c != 0) return c;
            c = string.CompareOrdinal(ea, eb);
            if (c != 0) return c;
            c = sa.CompareTo(sb);
            return c != 0 ? c : a.Kind.CompareTo(b.Kind);
        });
        return refs;
    }

    (long Tick, string EntityId, long Sequence) Key(DecisionLogRef r) => r.Kind switch
    {
        DecisionLogKind.Decision => (_decisions[r.Index].Tick, _decisions[r.Index].EntityId, _decisions[r.Index].Sequence),
        DecisionLogKind.WorkflowTransition => (_transitions[r.Index].Tick, _transitions[r.Index].EntityId, _transitions[r.Index].Sequence),
        _ => (_events[r.Index].Tick, _events[r.Index].EntityId, _events[r.Index].Sequence),
    };

    /// <summary>
    /// Deterministický hash celého logu (FNV-1a 64) přes sloučené pořadí všech proudů
    /// včetně kandidátů rozhodnutí a počítadel zahození. Volá se mimo tik.
    /// </summary>
    public ulong ComputeHash()
    {
        var h = new Fnv();
        foreach (var r in GetMergedOrder())
        {
            h.Mix((ulong)r.Kind);
            switch (r.Kind)
            {
                case DecisionLogKind.Decision:
                {
                    var d = _decisions[r.Index];
                    h.Mix((ulong)d.Tick); h.Mix((ulong)d.Sequence); h.Mix(d.EntityId);
                    h.Mix((ulong)d.Layer); h.Mix((ulong)d.Reason); h.Mix(d.SelectedActivityId);
                    h.Mix(d.SelectedTarget); h.Mix(d.SelectedScore);
                    h.Mix((ulong)d.CandidateCount); h.Mix((ulong)d.DroppedCandidates);
                    foreach (var c in GetCandidates(d))
                    {
                        h.Mix(c.ActivityId); h.Mix(c.Target); h.Mix((ulong)c.Origin); h.Mix((ulong)c.Trigger);
                        h.Mix(c.TriggerSource); h.Mix(c.Admissible ? 1UL : 0UL); h.Mix((ulong)c.Rejection);
                        h.Mix(c.NeedStrength); h.Mix(c.TargetValue); h.Mix(c.DistanceFactor);
                        h.Mix(c.CostTime); h.Mix(c.CostFatigue); h.Mix(c.CostMaterial);
                        h.Mix(c.CostWeightTime); h.Mix(c.CostWeightFatigue); h.Mix(c.CostWeightMaterial);
                        h.Mix(c.Weight); h.Mix(c.Multiplier); h.Mix(c.Score); h.Mix(c.Selected ? 1UL : 0UL);
                    }
                    break;
                }
                case DecisionLogKind.WorkflowTransition:
                {
                    var t = _transitions[r.Index];
                    h.Mix((ulong)t.Tick); h.Mix((ulong)t.Sequence); h.Mix(t.EntityId); h.Mix(t.WorkflowId);
                    h.Mix(t.FromStep); h.Mix(t.ToStep); h.Mix(t.TransitionId); h.Mix(t.ActivityId);
                    break;
                }
                default:
                {
                    var e = _events[r.Index];
                    h.Mix((ulong)e.Tick); h.Mix((ulong)e.Sequence); h.Mix(e.EntityId); h.Mix(e.EventId);
                    h.Mix(e.Producer); h.Mix(e.ActivityId); h.Mix(e.Target); h.Mix(e.Score);
                    h.Mix((ulong)e.PlannedTicks); h.Mix((ulong)e.InterruptReason); h.Mix((ulong)e.FatigueStage);
                    h.Mix((ulong)e.CompletionReason);
                    break;
                }
            }
        }
        h.Mix((ulong)DroppedDecisions); h.Mix((ulong)DroppedTransitions);
        h.Mix((ulong)DroppedEvents); h.Mix((ulong)DroppedCandidates);
        return h.Value;
    }

    struct Fnv
    {
        ulong _hash;
        public Fnv() => _hash = 14695981039346656037UL;
        public readonly ulong Value => _hash;

        public void Mix(ulong value)
        {
            for (var i = 0; i < 8; i++)
            {
                _hash ^= (byte)(value >> (i * 8));
                _hash *= 1099511628211UL;
            }
        }

        public void Mix(double value) => Mix((ulong)BitConverter.DoubleToInt64Bits(value));

        public void Mix(string? value)
        {
            value ??= "";
            Mix((ulong)value.Length);
            foreach (var c in value) Mix(c);
        }

        public void Mix(IntentTarget target)
        {
            Mix((ulong)target.Kind); Mix(target.Id); Mix(target.ResourceId); Mix(target.X); Mix(target.Z);
        }
    }
}
