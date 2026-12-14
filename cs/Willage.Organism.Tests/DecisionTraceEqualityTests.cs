using Willage.Organism.Decision;

namespace Willage.Organism.Tests;

/// <summary>
/// Testy obsahové rovnosti DecisionTrace, BehaviorState a TraceCandidateBuffer
/// (mini řez po 4B): rovnost přes prvních CandidateCount kandidátů, smetí za nimi
/// se ignoruje, použitelnost v HashSet a nulové alokace porovnání i hashe.
/// </summary>
public static class DecisionTraceEqualityTests
{
    public static void Run()
    {
        T.Section("M06 drobnosti 4B: obsahová rovnost DecisionTrace, BehaviorState a TraceCandidateBuffer");
        TraceEquality();
        GarbageBeyondCount();
        BufferEquality();
        FloatingPointAndFieldCoverage();
        HashSetUsage();
        BehaviorStateEquality();
        EqualityAllocations();
    }

    static TraceCandidate Candidate(int seed) => new()
    {
        ActivityId = seed % 2 == 0 ? ActivityIds.Hunt : ActivityIds.Eat,
        Target = IntentTarget.Entity("jelen-" + seed, seed, -seed),
        Trigger = TriggerKind.Need,
        TriggerSource = "NEED.Hunger",
        Admissible = true,
        NeedStrength = 0.5 + seed / 100.0,
        Score = seed * 0.25,
        Selected = seed == 0,
    };

    /// <summary>Záznam s <paramref name="count"/> kandidáty ze semínek 0 až count-1; sloty za počtem dostanou <paramref name="garbageSeed"/>.</summary>
    static DecisionTrace Trace(int count, int garbageSeed = -1, long tick = 7)
    {
        var buffer = new TraceCandidateBuffer();
        for (var i = 0; i < DecisionTrace.MaxCandidates; i++)
            buffer[i] = i < count ? Candidate(i) : garbageSeed >= 0 ? Candidate(garbageSeed + i) : default;
        return new DecisionTrace
        {
            Tick = tick, Layer = DecisionLayer.Layer3Utility, Reason = RecalculationReason.Cadence,
            EntityId = "vlk-1", SelectedActivityId = ActivityIds.Hunt,
            CandidateCount = count, DroppedCandidates = 0, Candidates = buffer,
        };
    }

    static void TraceEquality()
    {
        var a = Trace(5);
        var b = Trace(5);
        T.Is(a == b && a.Equals(b) && a.Equals((object)b) && !(a != b) && a.GetHashCode() == b.GetHashCode(),
            "dva stejné záznamy rozhodnutí jsou rovné a mají stejný hash");
        T.Is(DecisionTrace.None == DecisionTrace.None && default(DecisionTrace) == default(DecisionTrace)
            && DecisionTrace.None != default,
            "None a výchozí záznam se porovnají bez výjimky (null řetězce jsou v pořádku)");

        foreach (var index in new[] { 0, 2, 4 })
        {
            var buffer = a.Candidates;
            buffer[index] = buffer[index] with { Score = buffer[index].Score + 1 };
            var different = a with { Candidates = buffer };
            T.Is(a != different && !a.Equals(different),
                $"rozdíl ve skóre kandidáta {index} ze 5 se pozná");
        }
        var otherTarget = a.Candidates;
        otherTarget[3] = otherTarget[3] with { Target = IntentTarget.Point(1, 2) };
        T.Is(a != a with { Candidates = otherTarget }, "rozdíl v cíli kandidáta se pozná");

        T.Is(a != a with { Tick = 8 } && a != a with { EntityId = "vlk-2" }
            && a != a with { Reason = RecalculationReason.Detected } && a != a with { DroppedCandidates = 1 },
            "rozdíl ve skalárních polích záznamu se pozná");

        T.Is(Trace(5) != Trace(6) && Trace(5) != Trace(4),
            "rozdíl v počtu kandidátů se pozná, i když společné kandidáty jsou stejné");
        T.Is(Trace(0) == Trace(0) && Trace(DecisionTrace.MaxCandidates) == Trace(DecisionTrace.MaxCandidates),
            "prázdný a plný záznam jsou rovné sobě samým");
        var oversized = a with { CandidateCount = 99 };
        T.Is(oversized == oversized with { } && oversized.GetHashCode() == (oversized with { }).GetHashCode(),
            "CandidateCount nad kapacitou se ořízne a neháže výjimku");
    }

    static void GarbageBeyondCount()
    {
        var clean = Trace(4);
        var dirty = Trace(4, garbageSeed: 100);
        T.Is(clean == dirty && clean.Equals(dirty) && clean.GetHashCode() == dirty.GetHashCode(),
            "smetí v bufferu za CandidateCount se v rovnosti a hashi ignoruje");
        var buffer = clean.Candidates;
        buffer[4] = Candidate(55);
        T.Is(clean == clean with { Candidates = buffer },
            "i změna prvního slotu za CandidateCount rovnost nezmění");
        buffer = clean.Candidates;
        buffer[3] = Candidate(55);
        T.Is(clean != clean with { Candidates = buffer }, "změna posledního platného slotu rovnost změní");
    }

    static void BufferEquality()
    {
        var a = Trace(3).Candidates;
        var b = Trace(3).Candidates;
        T.Is(a == b && a.Equals(b) && a.Equals((object)b) && a.GetHashCode() == b.GetHashCode(),
            "dva stejné buffery jsou rovné a mají stejný hash");
        b[10] = Candidate(9);
        T.Is(a != b && !a.Equals(b) && !a.Equals(null) && !a.Equals("jiný typ"),
            "samotný buffer porovnává všech 16 slotů, tedy i slot za platnými kandidáty");
    }

    static void FloatingPointAndFieldCoverage()
    {
        // NaN a znaménková nula: rovnost kandidáta jde přes double.Equals, hash musí s ní souhlasit.
        var nan = Trace(3);
        var nanBuffer = nan.Candidates;
        nanBuffer[1] = nanBuffer[1] with { Score = double.NaN, NeedStrength = double.NaN };
        nan = nan with { Candidates = nanBuffer };
        var nanCopy = nan with { };
        T.Is(nan == nanCopy && nan.GetHashCode() == nanCopy.GetHashCode()
            && new HashSet<DecisionTrace> { nan }.Contains(nanCopy),
            "záznam s NaN ve skóre je rovný sám sobě a má stejný hash (rovnost je reflexivní)");
        var positiveZero = Trace(2);
        var zeroBuffer = positiveZero.Candidates;
        zeroBuffer[0] = zeroBuffer[0] with { Score = 0.0 };
        positiveZero = positiveZero with { Candidates = zeroBuffer };
        zeroBuffer[0] = zeroBuffer[0] with { Score = -0.0 };
        var negativeZero = positiveZero with { Candidates = zeroBuffer };
        T.Is(positiveZero == negativeZero && positiveZero.GetHashCode() == negativeZero.GetHashCode(),
            "kladná a záporná nula ve skóre jsou rovné a mají stejný hash (konzistence Equals a GetHashCode)");

        // Vlastní Equals a GetHashCode záznamu se nepíšou generátorem: nové pole by se do rovnosti
        // samo nedostalo. Tento počet vlastností se musí změnit spolu s Equals a GetHashCode.
        var properties = typeof(DecisionTrace).GetProperties(
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)
            .Where(p => p.Name != nameof(DecisionTrace.HasDecision)).Select(p => p.Name).Order().ToArray();
        T.Is(properties.SequenceEqual(new[]
            {
                nameof(DecisionTrace.Candidates), nameof(DecisionTrace.CandidateCount),
                nameof(DecisionTrace.DroppedCandidates), nameof(DecisionTrace.EntityId),
                nameof(DecisionTrace.Layer), nameof(DecisionTrace.Reason),
                nameof(DecisionTrace.SelectedActivityId), nameof(DecisionTrace.Tick),
            }.Order()),
            "DecisionTrace má právě 8 datových vlastností, které ručně psaná rovnost porovnává; po přidání pole uprav Equals a GetHashCode: " + string.Join(", ", properties));
        var a = Trace(3);
        T.Is(a != a with { Layer = DecisionLayer.Layer1Escape } && a != a with { SelectedActivityId = ActivityIds.Eat }
            && a != a with { CandidateCount = 2 },
            "rozdíl ve vrstvě, zvolené činnosti a počtu kandidátů se pozná");
    }

    static void HashSetUsage()
    {
        var traces = new HashSet<DecisionTrace> { Trace(5), Trace(5, garbageSeed: 40), Trace(6) };
        T.Is(traces.Count == 2 && traces.Contains(Trace(5, garbageSeed: 77)) && traces.Contains(Trace(6))
            && !traces.Contains(Trace(7)),
            "HashSet<DecisionTrace> slučuje obsahově stejné záznamy a rozliší různé");
        var buffers = new HashSet<TraceCandidateBuffer> { Trace(2).Candidates, Trace(2).Candidates, Trace(3).Candidates };
        T.Is(buffers.Count == 2 && buffers.Contains(Trace(3).Candidates),
            "HashSet<TraceCandidateBuffer> slučuje stejné buffery");
        var dictionary = new Dictionary<DecisionTrace, int> { [Trace(3)] = 3 };
        T.Is(dictionary.TryGetValue(Trace(3, garbageSeed: 9), out var found) && found == 3,
            "DecisionTrace je použitelný jako klíč slovníku");
    }

    static BehaviorState State(int count, int garbageSeed = -1) => BehaviorState.Empty with
    {
        CurrentAction = ActivityIds.Hunt, CurrentTarget = IntentTarget.Entity("jelen-1", 3, 4),
        ScoreAtSelection = 0.75, ActionStartedTick = 3, LastDecisionTick = 7,
        WorkflowStep = "ST.Hunt.plizeni", CurrentWorkflow = "WF.Hunt",
        DecisionTrace = Trace(count, garbageSeed),
    };

    static void BehaviorStateEquality()
    {
        var a = State(4);
        var b = State(4, garbageSeed: 30);
        T.Is(a == b && a.Equals(b) && a.Equals((object)b) && a.GetHashCode() == b.GetHashCode(),
            "BehaviorState je rovný přes obsah decision_trace, smetí za CandidateCount nevadí");
        T.Is(a != State(5) && a != a with { CurrentAction = ActivityIds.Eat } && a != a with { HuntPauseUntilTick = 9 },
            "BehaviorState pozná rozdíl v záznamu i v ostatních klíčích");
        T.Is(BehaviorState.Empty == BehaviorState.Empty && BehaviorState.Empty != a,
            "BehaviorState.Empty je rovný sobě a liší se od naplněného stavu");
        var set = new HashSet<BehaviorState> { a, b, State(5) };
        T.Is(set.Count == 2 && set.Contains(State(4, garbageSeed: 8)), "HashSet<BehaviorState> funguje");
    }

    static void EqualityAllocations()
    {
        var a = Trace(8);
        var b = Trace(8, garbageSeed: 20);
        var stateA = State(8);
        var stateB = State(8, garbageSeed: 20);
        var set = new HashSet<DecisionTrace> { a };
        var hits = 0L;
        var calls = 0L;
        var allocated = AllocationProbe.Measure(tick =>
        {
            if (a == b) hits++;
            if (a.Equals(b)) hits++;
            if (stateA == stateB) hits++;
            if (set.Contains(b)) hits++;
            if (a.GetHashCode() == b.GetHashCode()) hits++;
            if (stateA.GetHashCode() == stateB.GetHashCode()) hits++;
            if (a.Candidates != b.Candidates) hits++;
            calls++;
        }, 0, 200, 2_000, "rovnost DecisionTrace a BehaviorState");
        T.Is(allocated == 0 && calls > 0 && hits == 7 * calls,
            $"rovnost, hash a HashSet nad záznamy nealokují ({allocated} B)");
    }
}
