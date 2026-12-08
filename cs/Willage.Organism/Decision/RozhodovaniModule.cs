using Willage.Organism.Movement;
using Willage.Organism.Needs;
using Willage.Organism.Perception;
using Willage.Organism.Preferences;
using Willage.Organism.Schedule;

namespace Willage.Organism.Decision;

/// <summary>
/// Modul <c>rozhodovani</c> (M06): z potřeb, vnímání a kandidátů ze světa vybere záměr.
/// Priorita = síla potřeby (lineární 0–1) × hodnota cíle × <c>1 / (1 + d / d½)</c> (schváleno t1270u);
/// závazek a hystereze proti kmitání záměru (ověřeno v simulaci, opravy ve <c>sim-npc</c> a <c>sim-zver</c>).
/// </summary>
public sealed class RozhodovaniModule : IRozhodovani
{
    public const string CurrentActionKey = "current_action";
    public const string CurrentTargetKey = "current_target";
    public const string ScoreAtSelectionKey = "score_at_selection";
    public const string ActionStartedTickKey = "action_started_tick";
    public const string PlannedTicksKey = "planned_ticks";
    public const string ActionInterruptibleKey = "action_interruptible";
    public const string DeferredActionKey = "deferred_action";
    public const string DeferredTargetKey = "deferred_target";
    public const string DeferredScoreKey = "deferred_score";
    public const string LastDecisionTickKey = "last_decision_tick";

    // PRACOVNÍ HODNOTA – nerozhodnuto Janem: docs M06 uvádějí závislosti „M3, M4, M5, M7; později M8, M10“ bez rozdělení
    // na povinné a volitelné. Rozhodnuto je jen to, že vnimani je volitelná; potreby zde jsou povinné.
    static readonly string[] RequiredDeps = { ModuleIds.Needs };
    static readonly string[] OptionalDeps =
    {
        ModuleIds.Perception, ModuleIds.Movement, ModuleIds.Nutrition, ModuleIds.Preferences, ModuleIds.Schedule, "pamet", "emoce_nalada",
    };
    static readonly string[] Owned =
    {
        CurrentActionKey, CurrentTargetKey, ScoreAtSelectionKey, ActionStartedTickKey, PlannedTicksKey,
        ActionInterruptibleKey, DeferredActionKey, DeferredTargetKey, DeferredScoreKey, LastDecisionTickKey,
    };

    ActionState? _current;
    ActionState? _deferred;
    long _lastDecisionTick;

    /// <summary>Kadence <c>rozhodovani</c>: zhruba po sekundě (Organismus.md, časování modulů).</summary>
    public static ModuleCadence DefaultCadence => ModuleCadence.EverySeconds(1);

    /// <summary>Deklarace modulu pro definici druhu.</summary>
    public static ModuleDescriptor Descriptor { get; } = new(ModuleIds.Decision, DefaultCadence, RequiredDeps, OptionalDeps, Owned);

    /// <summary>Vytvoří modul rozhodování jedince.</summary>
    public RozhodovaniModule(
        SpeciesDecision species,
        IPotreby needs,
        IPerception? perception = null,
        IMovement? movement = null,
        long initialTick = 0,
        IPreference? preferences = null,
        IRozvrh? schedule = null)
    {
        ArgumentNullException.ThrowIfNull(species);
        ArgumentNullException.ThrowIfNull(needs);
        if (initialTick < 0) throw new ArgumentOutOfRangeException(nameof(initialTick), initialTick, "Počáteční tik musí být ≥ 0.");
        Species = species;
        Needs = needs;
        Perception = perception;
        Movement = movement;
        Preferences = preferences;
        Schedule = schedule;
        _lastDecisionTick = initialTick;
    }

    /// <inheritdoc />
    public string Id => ModuleIds.Decision;
    /// <inheritdoc />
    public IReadOnlyCollection<string> RequiredDependencies => RequiredDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OptionalDependencies => OptionalDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OwnedValues => Owned;
    /// <inheritdoc />
    public ModuleCadence Cadence => DefaultCadence;
    /// <inheritdoc />
    public SpeciesDecision Species { get; }
    /// <inheritdoc />
    public IPotreby Needs { get; }
    /// <inheritdoc />
    public IPerception? Perception { get; }
    /// <inheritdoc />
    public IMovement? Movement { get; }
    /// <inheritdoc />
    public IPreference? Preferences { get; }
    /// <inheritdoc />
    public IRozvrh? Schedule { get; }
    /// <inheritdoc />
    public ActionState? CurrentAction => _current;
    /// <inheritdoc />
    public ActionState? DeferredAction => _deferred;
    /// <inheritdoc />
    public long LastDecisionTick => _lastDecisionTick;

    /// <inheritdoc />
    public IReadOnlyList<ActionCandidate> Evaluate(long tick, IReadOnlyList<ActionOption> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var list = new List<ActionCandidate>(options.Count + 1);
        foreach (var option in options)
        {
            var candidate = Score(option.ActivityId, option.Target, option.Value);
            if (candidate is { } c) list.Add(c);
        }

        // aktuální cíl zůstává kandidátem, aby se při stejném skóre nepřeskakovalo
        if (_current is { } current && !list.Any(c => c.ActivityId == current.ActivityId && c.Target.IsSameAs(current.Target)))
        {
            var kept = Score(current.ActivityId, current.Target, null);
            if (kept is { } k) list.Add(k);
        }

        return list;
    }

    /// <inheritdoc />
    public void Decide(long tick, IReadOnlyList<ActionOption> options)
    {
        if (tick < _lastDecisionTick) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        var candidates = Evaluate(tick, options);
        _lastDecisionTick = tick;

        if (_current is { } current)
        {
            if (!current.Interruptible && !current.IsPlannedEndReached(tick)) return;   // nepřerušitelný záměr drží
            if (candidates.Count == 0) return;                                          // není kam přejít

            var currentIndex = IndexOf(candidates, current.ActivityId, current.Target);
            var currentScore = currentIndex >= 0 ? candidates[currentIndex].Score : 0;
            var bestIndex = BestIndex(candidates);
            var best = candidates[bestIndex];
            if (bestIndex == currentIndex) return;                                      // aktuální záměr je nejlepší
            if (!best.IsThreatResponse && tick - current.StartedTick < Species.CommitmentTicks) return;   // minimální doba závazku
            if (!best.IsThreatResponse && currentScore >= current.ScoreAtSelection) return;              // vlastní skóre nekleslo
            if (currentScore >= best.Score) return;

            // odložený hlavní záměr: přerušený záměr se vrátí po krátké činnosti
            var next = Species.Find(best.ActivityId)!;
            var nextPlannedTicks = PlannedTicks(next);
            if (nextPlannedTicks > 0 && !next.RequiresThreat)
            {
                _deferred = _deferred is { } d && d.ActivityId == current.ActivityId && d.Target.IsSameAs(current.Target)
                    ? _deferred
                    : current;
            }
            else _deferred = null;

            _current = new ActionState(next.Id, best.Target, best.Score, tick, nextPlannedTicks, next.Interruptible);
            return;
        }

        if (candidates.Count == 0) return;
        var pick = candidates[BestIndex(candidates)];
        var definition = Species.Find(pick.ActivityId)!;
        if (_deferred is { } deferred && deferred.ActivityId == pick.ActivityId && deferred.Target.IsSameAs(pick.Target))
            _deferred = null;
        _current = new ActionState(definition.Id, pick.Target, pick.Score, tick, PlannedTicks(definition), definition.Interruptible);
    }

    /// <inheritdoc />
    public void CompleteCurrent(long tick)
    {
        if (tick < _lastDecisionTick) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        _lastDecisionTick = tick;
        if (_current is null) return;
        if (_deferred is { } deferred && IsStillWanted(deferred))
        {
            var resumed = Score(deferred.ActivityId, deferred.Target, null);
            _current = resumed is { } r
                ? deferred with { ScoreAtSelection = r.Score, StartedTick = tick }
                : deferred with { StartedTick = tick };
            _deferred = null;
            return;
        }

        _deferred = null;
        _current = null;
    }

    /// <inheritdoc />
    public void CancelCurrent(long tick)
    {
        if (tick < _lastDecisionTick) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        _lastDecisionTick = tick;
        _current = null;
    }

    /// <inheritdoc />
    public void UpdateTarget(long tick, ActivityTarget target)
    {
        if (tick < _lastDecisionTick) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        if (_current is not { } current) return;
        if (!current.Target.IsSameAs(target) && target.Type != current.Target.Type)
            throw new ArgumentException("Typ cíle záměru se nesmí změnit.", nameof(target));
        _current = current with { Target = target };
    }

    bool IsStillWanted(ActionState action)
    {
        var definition = Species.Find(action.ActivityId);
        if (definition is null) return false;
        if (definition.Need is not { } need) return true;
        return Needs.GetUrgency(need) > 0;
    }

    static int PlannedTicks(ActivityDefinition definition)
        => definition.PlannedSeconds > 0 ? (int)Math.Round(definition.PlannedSeconds * ModuleCadence.TickHz) : 0;

    static int IndexOf(IReadOnlyList<ActionCandidate> candidates, string activityId, ActivityTarget target)
    {
        for (var i = 0; i < candidates.Count; i++)
            if (candidates[i].ActivityId == activityId && candidates[i].Target.IsSameAs(target)) return i;
        return -1;
    }

    /// <summary>Nejlepší kandidát; při shodě skóre vyhrává dřívější v seznamu (deterministické).</summary>
    static int BestIndex(IReadOnlyList<ActionCandidate> candidates)
    {
        var best = 0;
        for (var i = 1; i < candidates.Count; i++)
            if (candidates[i].Score > candidates[best].Score) best = i;
        return best;
    }

    ActionCandidate? Score(string activityId, ActivityTarget target, double? valueOverride)
    {
        var definition = Species.Find(activityId);
        if (definition is null) return null;

        double needStrength;
        double value = valueOverride ?? definition.Value;
        if (definition.RequiresThreat)
        {
            // bez vnímání jedinec hrozbu nevidí (rozhodnuto Janem); hrozba musí být vnímaná a nesmí být na whitelistu
            if (Perception is null) return null;
            if (target.Type != TargetType.Entity) return null;
            var perceived = Perception.GetPerceived().FirstOrDefault(p => p.EntityId == target.TargetId);
            if (perceived.EntityId is null || perceived.Strength <= 0 || perceived.Relation == RelationKind.Safety) return null;
            if (perceived.Relation != RelationKind.Threat && Perception.AwarenessPhase != AwarenessPhase.Detected) return null;
            var baseUrgency = definition.Need is { } threatNeed ? Needs.GetUrgency(threatNeed) : 0;
            needStrength = Math.Max(baseUrgency, Species.ThreatUrgencyFloor);
            value *= perceived.Strength;
        }
        else if (definition.Need is { } need)
        {
            // síla potřeby je lineární 0–1 (schváleno t1270u); váhu důležitosti potřeby dodává profil druhu z M03
            if (!Needs.Species.IsActive(need)) return null;
            needStrength = Needs.GetUrgency(need) * Needs.Species.Profile(need).Importance;
            if (needStrength <= 0) return null;
        }
        else needStrength = 1.0;   // PRACOVNÍ HODNOTA – nerozhodnuto Janem: činnost bez potřeby má sílu 1

        value *= Species.GetInstinctWeight(definition.Instinct);

        // M07: preference jen čtou (R-2026-12-05-10); mimo okno bdělosti se hodnota činnosti snižuje
        if (Preferences is not null) value *= Preferences.GetActivityWeight(definition.Id, target.TargetId, PreferenceContextOf());
        if (Schedule is not null && !definition.RequiresThreat && !Schedule.IsAwake
            && definition.Need != NeedId.Fatigue && definition.ActivityKind != ActivityKind.Rest)
            value *= Schedule.Species.InactiveValueFactor;

        var factor = DistanceFactor(target);
        return new ActionCandidate(definition.Id, target, needStrength * value * factor, needStrength, value, factor, definition.RequiresThreat);
    }

    /// <summary>Kontext pro čtení preferencí: část dne z rozvrhu a pásmo hladu z potřeb.</summary>
    PreferenceContext PreferenceContextOf()
        => new(Schedule?.DayPart, Needs.HungerLevel);

    double DistanceFactor(ActivityTarget target)
    {
        if (Movement is null || !target.HasPosition) return 1.0;   // PRACOVNÍ HODNOTA – nerozhodnuto Janem: bez pohybu se vzdálenost nepočítá
        var dx = target.X - Movement.PositionX;
        var dz = target.Z - Movement.PositionZ;
        var distance = Math.Sqrt(dx * dx + dz * dz);
        return 1.0 / (1.0 + distance / Species.HalfDistanceM);
    }
}
