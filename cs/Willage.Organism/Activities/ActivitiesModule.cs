using Willage.Organism.Decision;
using Willage.Organism.Movement;
using Willage.Organism.Needs;

namespace Willage.Organism.Activities;

/// <summary>
/// Modul <c>cinnosti</c> (M06): provádí zvolený záměr krok za krokem podle
/// workflow X8. Řez 3A provádí WF.Idle a WF.Rest; WF.Escape, WF.Eat a WF.Drink
/// patří větvi 3B a krok pro ně v 3A skončí Failed. Bez konfigurace je
/// provádění vypnuté a chování řezů 1 a 2 se nemění. Dokončení, selhání
/// a ztráta cíle jdou jen přes NotifyEvent rozhodování, nikdy přes
/// CompleteIntent nebo CancelIntent (rozhodnutí Jana 12. 12. 2026).
/// Klíče provádění jsou přesně action_outcome, action_arrived
/// a action_elapsed_ticks; chase_started_tick patří řezu 4 a nedeklaruje se.
/// </summary>
public sealed class ActivitiesModule : IActivities
{
    /// <summary>Klíč KEY.cinnosti.action_outcome.</summary>
    public const string ActionOutcomeKey = "action_outcome";
    /// <summary>Klíč KEY.cinnosti.action_arrived.</summary>
    public const string ActionArrivedKey = "action_arrived";
    /// <summary>Klíč KEY.cinnosti.action_elapsed_ticks.</summary>
    public const string ActionElapsedTicksKey = "action_elapsed_ticks";

    static readonly string[] RequiredDeps = { ModuleIds.Decision };
    static readonly string[] OptionalDeps = { ModuleIds.Movement, ModuleIds.Needs, ModuleIds.Perception };
    static readonly string[] Owned = { ActionOutcomeKey, ActionArrivedKey, ActionElapsedTicksKey };

    readonly IWorldQuery? _worldQuery;
    readonly ActivitiesConfiguration? _configuration;

    ActivityOutcome _outcome;
    bool _arrived;
    long _elapsedTicks;
    long _lastStepTick = long.MinValue;
    long _steppedIntentSequence;
    FatigueStage _startFatigueStage;
    ActivityStepResult _lastResult;
    bool _hasLastResult;

    /// <summary>Deklarace modulu pro druh.</summary>
    public static ModuleDescriptor Descriptor { get; } =
        new(ModuleIds.Activities, ModuleCadence.EveryTick, RequiredDeps, OptionalDeps, Owned);

    /// <summary>
    /// Vytvoří modul činností jedince. Potřeby, pohyb a vnímání se berou přes
    /// <see cref="IDecision"/> téhož jedince; nově se injektuje jen dotaz na
    /// svět a konfigurace provádění jako data. Bez konfigurace je provádění
    /// vypnuté. S konfigurací se úplnost ověří při sestavení a neúplná
    /// konfigurace se odmítne výjimkou, ne selháním za běhu (rozhodnutí Jana
    /// 12. 12. 2026): vnímání v rozhodování vyžaduje prováděný Escape, Escape
    /// a Eat/Drink vyžadují dotaz na svět a pohyb a každá činnost konfigurace
    /// rozhodování kromě Idle musí být prováděná.
    /// </summary>
    /// <param name="decision">Rozhodování téhož jedince (povinná závislost).</param>
    /// <param name="worldQuery">Dotaz na svět pro polohu hrozby a převalidování zdroje; null bez světa.</param>
    /// <param name="configuration">Konfigurace provádění jako data; null znamená vypnuté provádění.</param>
    public ActivitiesModule(IDecision decision, IWorldQuery? worldQuery = null,
        ActivitiesConfiguration? configuration = null)
    {
        ArgumentNullException.ThrowIfNull(decision);
        Decision = decision;
        _worldQuery = worldQuery;
        _configuration = configuration;
        if (configuration is not null) ValidateCompleteness(decision, worldQuery, configuration);
    }

    static void ValidateCompleteness(IDecision decision, IWorldQuery? worldQuery,
        ActivitiesConfiguration configuration)
    {
        List<string>? missing = null;
        void Require(bool condition, string what)
        {
            if (!condition) (missing ??= new List<string>()).Add(what);
        }

        if (decision.Perception is not null)
            Require(configuration.Executes(ActivityIds.Escape),
                "ACT.Escape v ExecutedActivities (rozhodovani ma vnimani, L1 muze vynutit utek)");
        if (configuration.Executes(ActivityIds.Escape))
        {
            Require(worldQuery is not null, "IWorldQuery pro polohu hrozby pri ACT.Escape");
            Require(decision.Movement is not null, "modul pohyb pro ACT.Escape");
        }
        foreach (var activityId in new[] { ActivityIds.Eat, ActivityIds.Drink })
        {
            if (!configuration.Executes(activityId)) continue;
            Require(worldQuery is not null, $"IWorldQuery pro prevalidovani zdroje pri {activityId}");
            Require(decision.Movement is not null, $"modul pohyb pro {activityId}");
        }
        if (decision is DecisionModule decisionModule)
        {
            var activities = decisionModule.Configuration.Activities;
            for (var i = 0; i < activities.Count; i++)
            {
                var activityId = activities[i].ActivityId;
                if (activityId != ActivityIds.Idle)
                    Require(configuration.Executes(activityId),
                        $"{activityId} v ExecutedActivities (cinnost konfigurace rozhodovani)");
            }
        }
        if (missing is not null)
            throw new ArgumentException(
                "Neúplná konfigurace provádění, chybí: " + string.Join("; ", missing) + ".",
                nameof(configuration));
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
    public ModuleCadence Cadence => ModuleCadence.EveryTick;
    /// <inheritdoc />
    public IDecision Decision { get; }

    /// <inheritdoc />
    public ActivityStepResult StepActivity(long tick, ITerrainSurface terrain)
    {
        ArgumentNullException.ThrowIfNull(terrain);
        if (tick < _lastStepTick)
            throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        if (_configuration is null)
        {
            _lastStepTick = tick;
            return new ActivityStepResult(ActivityOutcome.None, null, null, null, 0, 0);
        }
        var intent = Decision.GetCurrentIntent(tick);
        if (intent is null)
        {
            _lastStepTick = tick;
            return new ActivityStepResult(ActivityOutcome.None, null, null, null, 0, 0);
        }
        var current = intent.Value;
        if (tick == _lastStepTick && current.Sequence == _steppedIntentSequence)
            return _hasLastResult ? _lastResult : ResultFor(current, ActivityOutcome.InProgress);
        if (tick == _lastStepTick && _steppedIntentSequence != 0)
        {
            // Záměr nově zvolený v témže tiku po dokončení nebo selhání předchozího
            // se v témže tiku neprovádí (plán řezu 3 sekce 4.2).
            return new ActivityStepResult(ActivityOutcome.InProgress, current.ActivityId,
                current.WorkflowId, current.WorkflowStep, 0, ProgressFor(current, arrived: false, elapsedTicks: 0));
        }

        long deltaTicks;
        if (current.Sequence != _steppedIntentSequence)
        {
            _elapsedTicks = Math.Max(0, tick - current.StartedTick);
            deltaTicks = _elapsedTicks;
            _arrived = false;
            _outcome = ActivityOutcome.InProgress;
            _steppedIntentSequence = current.Sequence;
            // Stupeň únavy na začátku provádění záměru: Rest končí až zlepšením proti
            // němu (oprava B1 auditu 3A), jinak by Rest zvolený při Tired skončil
            // v témže tiku a smyčka dokončení a nového výběru by běžela každý tik.
            _startFatigueStage = Decision.Needs.FatigueStage;
        }
        else
        {
            deltaTicks = tick - _lastStepTick;
            _elapsedTicks += deltaTicks;
        }
        _lastStepTick = tick;

        var result = current.ActivityId switch
        {
            ActivityIds.Idle => StepIdle(tick, terrain, current),
            ActivityIds.Rest when _configuration.Executes(ActivityIds.Rest) => StepRest(tick, terrain, current, deltaTicks),
            _ => Fail(tick, current),
        };
        _lastResult = result;
        _hasLastResult = true;
        return result;
    }

    ActivityStepResult StepIdle(long tick, ITerrainSurface terrain, IntentState intent)
    {
        var step = intent.WorkflowStep;
        if (step == "ST.Idle.Start")
        {
            Decision.Needs.ReportActivity(tick, ActivityKind.Rest, 0);
            Decision.Movement?.Stop();
            if (!Decision.TryAdvanceWorkflow(tick, intent.Sequence, step, "ST.Idle.Waiting", "TR.Idle.01"))
                return Interrupted(intent);
            step = "ST.Idle.Waiting";
        }
        else
        {
            Decision.Needs.ReportActivity(tick, ActivityKind.Rest, 0);
        }
        _arrived = true;
        _outcome = ActivityOutcome.InProgress;
        Decision.Movement?.Step(tick, terrain);
        return ResultFor(intent, _outcome, step);
    }

    ActivityStepResult StepRest(long tick, ITerrainSurface terrain, IntentState intent, long deltaTicks)
    {
        var configuration = _configuration!;
        var movement = Decision.Movement;
        var step = intent.WorkflowStep;
        if (step == "ST.Rest.Start")
        {
            if (!Decision.TryAdvanceWorkflow(tick, intent.Sequence, step, "ST.Rest.FindPlace", "TR.Rest.01"))
                return Interrupted(intent);
            step = "ST.Rest.FindPlace";
        }

        if (step == "ST.Rest.FindPlace" && !_arrived)
        {
            if (movement is null || intent.Target.Kind != TargetKind.Point
                || DistanceTo(movement, intent.Target) <= configuration.ArrivalToleranceM)
            {
                _arrived = true;
                movement?.Stop();
            }
            else if (Decision.Needs.FatigueStage == FatigueStage.Collapsed)
            {
                // Kolaps zakazuje pohyb: druh činnosti Rest s úrovní 0 (tabulka plánu 4.5),
                // přesun se nenastavuje; L2 vynucený Rest zasáhne v rozhodování.
                Decision.Needs.ReportActivity(tick, ActivityKind.Rest, 0);
            }
            else
            {
                if (movement.MovementMode != configuration.TravelMode)
                    movement.SetMode(tick, configuration.TravelMode);
                movement.MoveToward(new MoveTarget(intent.Target.X, intent.Target.Z));
                Decision.Needs.ReportActivity(tick, KindForMode(movement.MovementMode),
                    configuration.MovingActivityLevel);
            }
        }
        // Krok pohybu právě jednou za krok provádění, i bez cíle: jinak by pohyb
        // při pozdějším přesunu doháněl mezeru tiků skokem (plán řezu 3 sekce 5.1).
        movement?.Step(tick, terrain);
        if (step == "ST.Rest.FindPlace" && !_arrived && movement is not null
            && intent.Target.Kind == TargetKind.Point
            && DistanceTo(movement, intent.Target) <= configuration.ArrivalToleranceM)
        {
            _arrived = true;
            movement.Stop();
        }

        if (step == "ST.Rest.FindPlace" && _arrived)
        {
            if (!Decision.TryAdvanceWorkflow(tick, intent.Sequence, step, "ST.Rest.LieDown", "TR.Rest.02"))
                return Interrupted(intent);
            step = "ST.Rest.LieDown";
        }
        if (step == "ST.Rest.LieDown")
        {
            Decision.Needs.ReportActivity(tick, ActivityKind.Rest, 0);
            if (!Decision.TryAdvanceWorkflow(tick, intent.Sequence, step, "ST.Rest.Resting", "TR.Rest.03"))
                return Interrupted(intent);
            step = "ST.Rest.Resting";
        }
        if (step != "ST.Rest.Resting")
        {
            _outcome = ActivityOutcome.InProgress;
            return ResultFor(intent, _outcome, step);
        }

        Decision.Needs.ReportActivity(tick, ActivityKind.Rest, 0);
        if (deltaTicks > 0)
            Decision.Needs.Rest(tick, deltaTicks / (double)ModuleCadence.TicksPerGameHour);
        var plannedElapsed = intent.PlannedTicks > 0 && _elapsedTicks >= intent.PlannedTicks;
        // Dokončení: stupeň únavy klesl na RestCompleteStage nebo lepší a zároveň je lepší
        // než stupeň při zahájení záměru (Rest zvolený při Tired končí až na Rested;
        // zvolený při Rested se únavou nedokončí a končí plánem nebo novým rozhodnutím).
        var stage = Decision.Needs.FatigueStage;
        var rested = stage <= configuration.RestCompleteStage && stage < _startFatigueStage;
        if (rested || plannedElapsed)
        {
            if (!Decision.TryAdvanceWorkflow(tick, intent.Sequence, step, "ST.Rest.WakeUp", "TR.Rest.04"))
                return Interrupted(intent);
            _outcome = ActivityOutcome.Completed;
            var result = ResultFor(intent, _outcome, "ST.Rest.WakeUp");
            Decision.NotifyEvent(tick, DecisionEventKind.WorkflowCompleted);
            return result;
        }
        _outcome = ActivityOutcome.InProgress;
        return ResultFor(intent, _outcome, step);
    }

    ActivityStepResult Fail(long tick, IntentState intent)
    {
        // Neznámá činnost, činnost mimo ExecutedActivities a v řezu 3A i workflow
        // větve 3B (Escape, Eat, Drink) a pozdějších řezů: Failed přes NotifyEvent,
        // odložený záměr zůstává kandidátem (plán řezu 3 sekce 4.2 a 5.6).
        _outcome = ActivityOutcome.Failed;
        var result = ResultFor(intent, _outcome);
        Decision.NotifyEvent(tick, DecisionEventKind.WorkflowFailed);
        return result;
    }

    ActivityStepResult Interrupted(IntentState intent)
    {
        _outcome = ActivityOutcome.Interrupted;
        return ResultFor(intent, _outcome);
    }

    ActivityStepResult ResultFor(IntentState intent, ActivityOutcome outcome, string? step = null)
        => new(outcome, intent.ActivityId, intent.WorkflowId, step ?? intent.WorkflowStep,
            _elapsedTicks, ProgressFor(intent, _arrived, _elapsedTicks));

    double ProgressFor(IntentState intent, bool arrived, long elapsedTicks)
    {
        if (intent.ActivityId == ActivityIds.Idle) return 0;
        if (intent.ActivityId == ActivityIds.Escape)
        {
            if (_worldQuery is null || !_worldQuery.TryGetEntity(intent.Target.Id, out var threat))
                return 1;
            var movement = Decision.Movement;
            if (movement is null) return 1;
            var dx = movement.PositionX - threat.X;
            var dz = movement.PositionZ - threat.Z;
            return Clamp01(Math.Sqrt(dx * dx + dz * dz) / _configuration!.FleeSafeDistanceM);
        }
        if (intent.PlannedTicks > 0)
            return Clamp01(elapsedTicks / (double)intent.PlannedTicks);
        return intent.ActivityId switch
        {
            ActivityIds.Eat => arrived ? Clamp01(1 - Decision.Needs.Hunger / 100) : 0,
            ActivityIds.Drink => arrived ? Clamp01(1 - Decision.Needs.Thirst / 100) : 0,
            ActivityIds.Rest => arrived ? RestProgress() : 0,
            _ => 0,
        };
    }

    double RestProgress()
    {
        var endurance = Decision.Needs.Attributes.GetEndurance();
        if (endurance <= 0) return 0;
        var ratio = Decision.Needs.FatiguePoints / endurance;
        // Cílový stupeň: RestCompleteStage, nejvýš o stupeň lepší než stupeň při zahájení
        // (oprava B1); h je horní mez poměru cílového stupně (Rested 1, Tired 2, Exhausted 3).
        var target = _configuration!.RestCompleteStage;
        if (_startFatigueStage > FatigueStage.Rested && target >= _startFatigueStage)
            target = _startFatigueStage - 1;
        if (_startFatigueStage == FatigueStage.Rested) target = FatigueStage.Rested;
        var limit = target switch
        {
            FatigueStage.Rested => 1.0,
            FatigueStage.Tired => 2.0,
            _ => 3.0,
        };
        return Clamp01((4 - ratio) / (4 - limit));
    }

    static double Clamp01(double value) => double.IsFinite(value) ? Math.Clamp(value, 0, 1) : 0;

    static double DistanceTo(IMovement movement, IntentTarget target)
    {
        var dx = movement.PositionX - target.X;
        var dz = movement.PositionZ - target.Z;
        return Math.Sqrt(dx * dx + dz * dz);
    }

    /// <summary>Mapování režimu pohybu na druh činnosti pro sazby únavy (plán řezu 3 sekce 4.5).</summary>
    internal static ActivityKind KindForMode(MovementMode mode) => mode switch
    {
        MovementMode.Trot => ActivityKind.Trot,
        MovementMode.Run or MovementMode.Sprint => ActivityKind.Run,
        _ => ActivityKind.Walk,
    };

    /// <inheritdoc />
    public ActivityProgress? GetProgress(long tick)
    {
        if (_configuration is null) return null;
        var intent = Decision.GetCurrentIntent(tick);
        if (intent is null) return null;
        var current = intent.Value;
        var stepped = current.Sequence == _steppedIntentSequence;
        var elapsed = stepped ? _elapsedTicks : Math.Max(0, tick - current.StartedTick);
        var arrived = stepped && _arrived;
        return new ActivityProgress(current.ActivityId, current.WorkflowId, current.WorkflowStep,
            elapsed, current.PlannedTicks, arrived, ProgressFor(current, arrived, elapsed));
    }

    /// <inheritdoc />
    public ActivitiesState ExportState() => new(_outcome, _arrived, _elapsedTicks,
        _lastStepTick, _steppedIntentSequence, _startFatigueStage);

    /// <inheritdoc />
    public void ImportState(in ActivitiesState state)
    {
        if (!Enum.IsDefined(state.Outcome))
            throw new ArgumentOutOfRangeException(nameof(state), state.Outcome, "Neznámý výsledek provádění.");
        if (state.ElapsedTicks < 0)
            throw new ArgumentOutOfRangeException(nameof(state), state.ElapsedTicks,
                "Uplynulé tiky provádění nesmí být záporné.");
        if (state.SteppedIntentSequence < 0)
            throw new ArgumentOutOfRangeException(nameof(state), state.SteppedIntentSequence,
                "Pořadové číslo krokovaného záměru nesmí být záporné.");
        if (!Enum.IsDefined(state.StartFatigueStage))
            throw new ArgumentOutOfRangeException(nameof(state), state.StartFatigueStage,
                "Neznámý stupeň únavy při zahájení záměru.");
        var issuedSequence = Decision is DecisionModule decisionModule
            ? decisionModule.IntentSequence
            : Decision.GetCurrentIntent(long.MaxValue)?.Sequence ?? 0;
        if (state.SteppedIntentSequence > issuedSequence)
            throw new ArgumentOutOfRangeException(nameof(state), state.SteppedIntentSequence,
                "Pořadové číslo krokovaného záměru je větší než pořadové číslo záměru v rozhodování.");
        _outcome = state.Outcome;
        _arrived = state.Arrived;
        _elapsedTicks = state.ElapsedTicks;
        _lastStepTick = state.LastStepTick;
        _steppedIntentSequence = state.SteppedIntentSequence;
        _startFatigueStage = state.StartFatigueStage;
        _hasLastResult = false;
    }
}
