using Willage.Organism.Decision;
using Willage.Organism.Movement;
using Willage.Organism.Needs;
using Willage.Organism.Perception;

namespace Willage.Organism.Activities;

/// <summary>
/// Modul <c>cinnosti</c> (M06): každý tik provede záměr z modulu <c>rozhodovani</c> — pohyb k cíli, účinky na potřeby,
/// útěk do bezpečné vzdálenosti a vyhodnocení honu. Pravidlo vzdání honu a bezpečná vzdálenost útěku patří do M06
/// (R-2026-12-06-19), čísla jsou pracovní.
/// </summary>
public sealed class CinnostiModule : ICinnosti
{
    public const string ActionOutcomeKey = "action_outcome";
    public const string ActionArrivedKey = "action_arrived";
    public const string ActionElapsedTicksKey = "action_elapsed_ticks";
    public const string HuntPauseUntilTickKey = "hunt_pause_until_tick";
    public const string ChaseStartedTickKey = "chase_started_tick";

    // PRACOVNÍ HODNOTA – nerozhodnuto Janem: docs M06 neuvádějí závislosti modulu cinnosti; rozhodovani je povinné
    // (bez záměru není co vykonávat), pohyb, potřeby a vnímání jsou volitelné.
    static readonly string[] RequiredDeps = { ModuleIds.Decision };
    static readonly string[] OptionalDeps = { ModuleIds.Movement, ModuleIds.Needs, ModuleIds.Perception, ModuleIds.Nutrition };
    static readonly string[] Owned =
    {
        ActionOutcomeKey, ActionArrivedKey, ActionElapsedTicksKey, HuntPauseUntilTickKey, ChaseStartedTickKey,
    };

    ActionOutcome _outcome = ActionOutcome.None;
    bool _arrived;
    long _trackedStartedTick = -1;
    string? _trackedActivityId;
    long _huntPauseUntilTick;
    long _chaseStartedTick = -1;
    long _lastStepTick;

    /// <summary>Kadence <c>cinnosti</c>: každý tik (provádění činnosti).</summary>
    public static ModuleCadence DefaultCadence => ModuleCadence.EveryTick;

    /// <summary>Deklarace modulu pro definici druhu.</summary>
    public static ModuleDescriptor Descriptor { get; } = new(ModuleIds.Activities, DefaultCadence, RequiredDeps, OptionalDeps, Owned);

    /// <summary>Vytvoří modul činností jedince.</summary>
    public CinnostiModule(
        SpeciesActivities species,
        IRozhodovani decision,
        IMovement? movement = null,
        IPotreby? needs = null,
        IPerception? perception = null,
        long initialTick = 0)
    {
        ArgumentNullException.ThrowIfNull(species);
        ArgumentNullException.ThrowIfNull(decision);
        if (initialTick < 0) throw new ArgumentOutOfRangeException(nameof(initialTick), initialTick, "Počáteční tik musí být ≥ 0.");
        if (perception is not null)
        {
            // útěk končí v bezpečné vzdálenosti uvnitř poloměru vnímání, jinak by zvíře kmitalo
            var p = perception.Species;
            var maxRadius = Math.Max(p.VisionRangeM, Math.Max(p.HearingInputRadiusM, p.SmellInputRadiusM));
            if (species.FleeSafeDistanceM >= maxRadius)
                throw new ArgumentOutOfRangeException(nameof(species), species.FleeSafeDistanceM,
                    "Bezpečná vzdálenost útěku musí být menší než největší poloměr vnímání druhu.");
        }

        Species = species;
        Decision = decision;
        Movement = movement;
        Needs = needs;
        Perception = perception;
        _lastStepTick = initialTick;
    }

    /// <inheritdoc />
    public string Id => ModuleIds.Activities;
    /// <inheritdoc />
    public IReadOnlyCollection<string> RequiredDependencies => RequiredDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OptionalDependencies => OptionalDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OwnedValues => Owned;
    /// <inheritdoc />
    public ModuleCadence Cadence => DefaultCadence;
    /// <inheritdoc />
    public SpeciesActivities Species { get; }
    /// <inheritdoc />
    public IRozhodovani Decision { get; }
    /// <inheritdoc />
    public IMovement? Movement { get; }
    /// <inheritdoc />
    public IPotreby? Needs { get; }
    /// <inheritdoc />
    public IPerception? Perception { get; }
    /// <inheritdoc />
    public ActionOutcome Outcome => _outcome;
    /// <inheritdoc />
    public long HuntPauseUntilTick => _huntPauseUntilTick;

    /// <inheritdoc />
    public ActionProgress? Progress
    {
        get
        {
            if (Decision.CurrentAction is not { } action) return null;
            var elapsed = Math.Max(0, _lastStepTick - action.StartedTick);
            var progress = action.PlannedTicks > 0
                ? Math.Min(1.0, elapsed / (double)action.PlannedTicks)
                : (_arrived ? 1.0 : 0.0);
            return new ActionProgress(action.ActivityId, elapsed, _arrived, progress);
        }
    }

    /// <inheritdoc />
    public bool IsHuntPaused(long tick) => tick < _huntPauseUntilTick;

    /// <inheritdoc />
    public void Step(long tick, ITerrainSurface? terrain = null)
    {
        if (tick < _lastStepTick) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        _lastStepTick = tick;

        if (Decision.CurrentAction is not { } action)
        {
            _outcome = ActionOutcome.None;
            _arrived = false;
            _trackedActivityId = null;
            _trackedStartedTick = -1;
            Movement?.Stop();
            return;
        }

        var definition = Decision.Species.Find(action.ActivityId);
        if (definition is null)
        {
            _outcome = ActionOutcome.Failed;
            Decision.CancelCurrent(tick);
            return;
        }

        if (_trackedActivityId != action.ActivityId || _trackedStartedTick != action.StartedTick)
        {
            _trackedActivityId = action.ActivityId;
            _trackedStartedTick = action.StartedTick;
            _arrived = !action.Target.HasPosition;
            _outcome = ActionOutcome.InProgress;
            if (action.ActivityId == BehaviorCatalog.Hunt) _chaseStartedTick = tick;
            if (Movement is null) _arrived = true;   // bez pohybu se činnost provádí hned na místě
        }

        if (action.ActivityId == BehaviorCatalog.Hunt && IsHuntPaused(tick))
        {
            _outcome = ActionOutcome.Interrupted;
            Decision.CancelCurrent(tick);
            return;
        }

        var target = action.Target;
        if (Movement is { } movement && !_arrived)
        {
            movement.SetMode(tick, definition.MovementMode);
            var point = new MoveTarget(target.X, target.Z);
            if (definition.RequiresThreat)
            {
                movement.MoveAway(point);
            }
            else
            {
                movement.MoveToward(point);
                if (Distance(movement, point) <= Species.ArrivalToleranceM)
                {
                    _arrived = true;
                    movement.Stop();
                }
            }

            movement.Step(tick, terrain ?? AlwaysPassableTerrain.Instance);
        }

        Needs?.ReportActivity(tick, definition.ActivityKind, definition.ActivityLevel);

        if (definition.RequiresThreat && Movement is { } fleeing && target.HasPosition
            && Distance(fleeing, new MoveTarget(target.X, target.Z)) >= Species.FleeSafeDistanceM)
        {
            Finish(tick, ActionOutcome.Completed);
            return;
        }

        if (_arrived) ApplyEffect(tick, definition);

        if (action.IsPlannedEndReached(tick))
        {
            Finish(tick, ActionOutcome.Completed);
            return;
        }

        if (_arrived && definition.Effect.Kind == EffectKind.SatisfyNeed && definition.Need is { } need
            && Needs is not null && Needs.GetUrgency(need) <= 0)
        {
            Finish(tick, ActionOutcome.Completed);
        }
    }

    /// <inheritdoc />
    public ChaseVerdict EvaluateChase(long tick, double distanceM, double hunterSpeedMS, double preySpeedMS, double hunterSprintSecondsLeft)
    {
        if (!double.IsFinite(distanceM) || distanceM < 0) throw new ArgumentOutOfRangeException(nameof(distanceM), distanceM, "Vzdálenost musí být konečné číslo ≥ 0.");
        if (distanceM <= Species.CatchDistanceM) return ChaseVerdict.Caught;
        var started = _chaseStartedTick < 0 ? tick : _chaseStartedTick;
        if (tick - started >= Species.HuntGiveUpTicks) return ChaseVerdict.GiveUp;
        if (distanceM >= Species.HuntGiveUpRadiusM) return ChaseVerdict.GiveUp;
        // dostižení je fyzika (M05-4 A): lovec, který už nesprintuje a není rychlejší než kořist, kořist nedohoní
        if (hunterSpeedMS <= preySpeedMS && hunterSprintSecondsLeft <= 0) return ChaseVerdict.GiveUp;
        return ChaseVerdict.Continue;
    }

    /// <inheritdoc />
    public void ReportChaseCaught(long tick)
    {
        if (tick < _lastStepTick) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        _lastStepTick = tick;
        Finish(tick, ActionOutcome.Caught);
    }

    /// <inheritdoc />
    public void ReportChaseFailed(long tick)
    {
        if (tick < _lastStepTick) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        _lastStepTick = tick;
        _huntPauseUntilTick = tick + Species.HuntPauseTicks;
        Finish(tick, ActionOutcome.Failed);
    }

    void Finish(long tick, ActionOutcome outcome)
    {
        _outcome = outcome;
        _arrived = false;
        _trackedActivityId = null;
        _trackedStartedTick = -1;
        _chaseStartedTick = -1;
        if (outcome == ActionOutcome.Caught || outcome == ActionOutcome.Failed) Decision.CancelCurrent(tick);
        else Decision.CompleteCurrent(tick);
    }

    void ApplyEffect(long tick, ActivityDefinition definition)
    {
        if (Needs is null || definition.Effect.Kind == EffectKind.None) return;
        var seconds = 1.0 / ModuleCadence.TickHz;
        var amount = definition.Effect.AmountPerSecond * seconds;
        switch (definition.Effect.Kind)
        {
            case EffectKind.SatisfyNeed when definition.Need is { } need && Needs.Species.IsActive(need):
                Needs.SatisfyNeed(tick, need, amount);
                break;
            case EffectKind.Rest:
                Needs.Rest(tick, amount);
                break;
            case EffectKind.Sleep:
                Needs.Sleep(tick, amount);
                break;
        }
    }

    static double Distance(IMovement movement, MoveTarget point)
    {
        var dx = point.X - movement.PositionX;
        var dz = point.Z - movement.PositionZ;
        return Math.Sqrt(dx * dx + dz * dz);
    }

    /// <summary>Terén bez překážek; použije se, když volající terén nepředá (pohyb pak řídí on).</summary>
    sealed class AlwaysPassableTerrain : ITerrainSurface
    {
        public static readonly AlwaysPassableTerrain Instance = new();
        public bool IsPassable(double x, double z) => true;
    }
}
