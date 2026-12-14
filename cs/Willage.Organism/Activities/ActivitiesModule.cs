using Willage.Organism.Decision;
using Willage.Organism.Movement;
using Willage.Organism.Needs;
using Willage.Organism.Nutrition;

namespace Willage.Organism.Activities;

/// <summary>
/// Modul <c>cinnosti</c> (M06): provádí zvolený záměr krok za krokem podle
/// workflow X8. Řez 3 provádí WF.Escape, WF.Rest, WF.Idle, WF.Eat a WF.Drink
/// (strana jelena), řez 4 lov WF.Hunt; krmení patří řezu 5 a krok pro ně
/// skončí Failed. Bez konfigurace je provádění vypnuté a chování řezů 1 a 2
/// se nemění. Dokončení, selhání a ztráta cíle jdou jen přes NotifyEvent
/// rozhodování, nikdy přes CompleteIntent nebo CancelIntent (rozhodnutí
/// Jana 12. 12. 2026). Klíče provádění jsou přesně action_outcome,
/// action_arrived, action_elapsed_ticks, chase_started_tick a
/// stalk_started_tick; žádný další skrytý stav lovu se nedrží.
/// </summary>
public sealed class ActivitiesModule : IActivities
{
    /// <summary>Klíč KEY.cinnosti.action_outcome.</summary>
    public const string ActionOutcomeKey = "action_outcome";
    /// <summary>Klíč KEY.cinnosti.action_arrived.</summary>
    public const string ActionArrivedKey = "action_arrived";
    /// <summary>Klíč KEY.cinnosti.action_elapsed_ticks.</summary>
    public const string ActionElapsedTicksKey = "action_elapsed_ticks";
    /// <summary>Klíč KEY.cinnosti.chase_started_tick (M06.S2): tik začátku výpadu nebo stíhání, minus 1 když hon neběží.</summary>
    public const string ChaseStartedTickKey = "chase_started_tick";
    /// <summary>
    /// Klíč stalk_started_tick (řez 4, není ve specifikaci, odchylka v plánu řezu 4):
    /// tik prvního vstupu do pásma Sneak během plížení, minus 1 před ním a mimo
    /// plížení; návrat kořisti do pásma Walk ho nenuluje (audit 4A, bod A).
    /// </summary>
    public const string StalkStartedTickKey = "stalk_started_tick";

    static readonly string[] RequiredDeps = { ModuleIds.Decision };
    static readonly string[] OptionalDeps =
        { ModuleIds.Movement, ModuleIds.Needs, ModuleIds.Perception, ModuleIds.Nutrition };
    static readonly string[] Owned =
    {
        ActionOutcomeKey, ActionArrivedKey, ActionElapsedTicksKey,
        ChaseStartedTickKey, StalkStartedTickKey,
    };

    readonly IWorldQuery? _worldQuery;
    readonly IVyziva? _vyziva;
    readonly ActivitiesConfiguration? _configuration;

    ActivityOutcome _outcome;
    bool _arrived;
    long _elapsedTicks;
    long _lastStepTick = long.MinValue;
    long _steppedIntentSequence;
    FatigueStage _startFatigueStage;
    long _chaseStartedTick = -1;
    long _stalkStartedTick = -1;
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
    /// <param name="vyziva">Modul výživy téhož jedince; povinný při prováděném Feed (řez 5).</param>
    public ActivitiesModule(IDecision decision, IWorldQuery? worldQuery = null,
        ActivitiesConfiguration? configuration = null, IVyziva? vyziva = null)
    {
        ArgumentNullException.ThrowIfNull(decision);
        Decision = decision;
        _worldQuery = worldQuery;
        _vyziva = vyziva;
        _configuration = configuration;
        if (configuration is not null) ValidateCompleteness(decision, worldQuery, vyziva, configuration);
    }

    static void ValidateCompleteness(IDecision decision, IWorldQuery? worldQuery, IVyziva? vyziva,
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
            // L1 rozhoduje o útěku podle bezpečné vzdálenosti v konfiguraci rozhodování,
            // provádění podle své; neshoda by vrátila smyčku výběru a dokončení Escape.
            if (decision is DecisionModule escapeDecision)
                Require(escapeDecision.Configuration.FleeSafeDistanceM == configuration.FleeSafeDistanceM,
                    $"shodna bezpecna vzdalenost uteku v konfiguraci rozhodovani "
                    + $"({escapeDecision.Configuration.FleeSafeDistanceM} m) a provadeni ({configuration.FleeSafeDistanceM} m)");
        }
        foreach (var activityId in new[] { ActivityIds.Eat, ActivityIds.Drink })
        {
            if (!configuration.Executes(activityId)) continue;
            Require(worldQuery is not null, $"IWorldQuery pro prevalidovani zdroje pri {activityId}");
            Require(decision.Movement is not null, $"modul pohyb pro {activityId}");
        }
        if (configuration.Executes(ActivityIds.Eat))
        {
            if (vyziva is null)
            {
                Require(configuration.EatEffectPointsPerGameHour > 0,
                    "ACT.Eat bez IVyziva vyžaduje eatEffectPointsPerGameHour > 0 (legacy druhy bez vyziva, Q3)");
                // Q3 A: legacy Eat bez IVyziva jen pro druh bez vyziva; druh, jehož
                // potreby čtou hlad z vyziva, jí povinnou rychlostí druhu v kJ/h.
                Require(decision.Needs is not PotrebyModule { HasHungerSource: true },
                    "ACT.Eat u druhu s vyziva vyžaduje IVyziva (Q3 A, R5-50 A)");
            }
            else
            {
                if (!ReferenceEquals(vyziva.Needs, decision.Needs))
                    Require(false, "IVyziva.Needs musi byt stejna instance jako Decision.Needs pri ACT.Eat (Q3)");
            }
        }
        if (configuration.Executes(ActivityIds.Feed) && vyziva is null)
            Require(configuration.FeedEffectPointsPerGameHour > 0,
                "ACT.Feed bez IVyziva vyžaduje feedEffectPointsPerGameHour > 0 (legacy, Q3)");
        if (configuration.Executes(ActivityIds.Hunt))
        {
            Require(worldQuery is not null, "IWorldQuery pro polohu a rychlost koristi pri ACT.Hunt");
            Require(decision.Movement is not null, "modul pohyb pro ACT.Hunt");
            Require(decision.Perception is not null, "modul vnimani pro ACT.Hunt (ztrata koristi)");
            Require(worldQuery is IWorldCarcassAccess,
                "IWorldCarcassAccess pro ohlaseni usmrceni pri ACT.Hunt (rez 5)");
            // R5-12 (b): prováděný Hunt bez prováděného Feed by zabíjel opakovaně a hlad by neklesal.
            Require(configuration.Executes(ActivityIds.Feed),
                "ACT.Feed v ExecutedActivities pri provadenem ACT.Hunt (R5-12)");
        }
        if (configuration.Executes(ActivityIds.Feed))
        {
            Require(worldQuery is not null, "IWorldQuery pro prevalidovani mrtvoly pri ACT.Feed");
            Require(worldQuery is IWorldCarcassAccess,
                "IWorldCarcassAccess pro spotrebu mrtvoly pri ACT.Feed");
            Require(decision.Movement is not null, "modul pohyb pro ACT.Feed");
            Require(vyziva is not null, "IVyziva pro ACT.Feed (rez 5)");
            Require(vyziva is not null && ReferenceEquals(vyziva.Needs, decision.Needs),
                "IVyziva.Needs musi byt stejna instance jako Decision.Needs pri ACT.Feed");
        }
        if (decision is DecisionModule decisionModule)
        {
            var hasHunt = false;
            var hasFeed = false;
            var activities = decisionModule.Configuration.Activities;
            for (var i = 0; i < activities.Count; i++)
            {
                var activityId = activities[i].ActivityId;
                if (activityId == ActivityIds.Hunt) hasHunt = true;
                if (activityId == ActivityIds.Feed) hasFeed = true;
                if (activityId != ActivityIds.Idle)
                    Require(configuration.Executes(activityId),
                        $"{activityId} v ExecutedActivities (cinnost konfigurace rozhodovani)");
            }
            if (hasHunt)
                Require(hasFeed, "ACT.Feed v konfiguraci rozhodovani pri ACT.Hunt (R5-12)");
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
    /// <inheritdoc cref="IVyziva" />
    public IVyziva? Vyziva => _vyziva;
    /// <summary>Konfigurace provádění; null při vypnutém provádění.</summary>
    internal ActivitiesConfiguration? Configuration => _configuration;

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
            _chaseStartedTick = -1;
            _stalkStartedTick = -1;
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
            ActivityIds.Escape when _configuration.Executes(ActivityIds.Escape) => StepEscape(tick, terrain, current),
            ActivityIds.Eat when _configuration.Executes(ActivityIds.Eat) => StepEatDrink(tick, terrain, current, deltaTicks, isEat: true),
            ActivityIds.Drink when _configuration.Executes(ActivityIds.Drink) => StepEatDrink(tick, terrain, current, deltaTicks, isEat: false),
            ActivityIds.Hunt when _configuration.Executes(ActivityIds.Hunt) => StepHunt(tick, terrain, current),
            ActivityIds.Feed when _configuration.Executes(ActivityIds.Feed) => StepFeed(tick, terrain, current, deltaTicks),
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

    ActivityStepResult StepEscape(long tick, ITerrainSurface terrain, IntentState intent)
    {
        var configuration = _configuration!;
        var movement = Decision.Movement!;
        var step = intent.WorkflowStep;
        // Řetěz Start-stavů v jednom kroku (plán řezu 3 sekce 5.2): bezpečný bod se
        // v řezu 3 nepočítá jako bod světa, směr útěku je pryč od polohy hrozby.
        if (step == "ST.Escape.Start")
        {
            if (!Decision.TryAdvanceWorkflow(tick, intent.Sequence, step,
                    "ST.Escape.EvaluateThreat", "TR.Escape.01"))
                return Interrupted(intent);
            step = "ST.Escape.EvaluateThreat";
        }
        if (step == "ST.Escape.EvaluateThreat")
        {
            if (!Decision.TryAdvanceWorkflow(tick, intent.Sequence, step,
                    "ST.Escape.ChooseSafePoint", "TR.Escape.02"))
                return Interrupted(intent);
            step = "ST.Escape.ChooseSafePoint";
        }
        if (step == "ST.Escape.ChooseSafePoint")
        {
            if (!Decision.TryAdvanceWorkflow(tick, intent.Sequence, step,
                    "ST.Escape.Running", "TR.Escape.03"))
                return Interrupted(intent);
            step = "ST.Escape.Running";
        }
        if (step != "ST.Escape.Running")
        {
            _outcome = ActivityOutcome.InProgress;
            return ResultFor(intent, _outcome, step);
        }

        if (Decision.Needs.FatigueStage == FatigueStage.Collapsed)
        {
            // Kolaps zakazuje pohyb; L2 vynucený Rest přeruší i držený Escape
            // v rozhodování (rozhodnutí Jana 12. 12. 2026, plán sekce 4.8 a 5.6).
            Decision.Needs.ReportActivity(tick, ActivityKind.Rest, 0);
            movement.Step(tick, terrain);
            _outcome = ActivityOutcome.InProgress;
            return ResultFor(intent, _outcome, step);
        }

        if (!_worldQuery!.TryGetEntity(intent.Target.Id, out var threat))
            return CompleteEscape(tick, intent, CompletionReason.ThreatGone);
        var distance = DistanceTo(movement, threat.X, threat.Z);
        if (distance >= configuration.FleeSafeDistanceM)
            return CompleteEscape(tick, intent, CompletionReason.SafeDistanceReached);
        if (SafeByVision(intent, distance))
            return CompleteEscape(tick, intent, CompletionReason.ThreatOutOfSight);

        if (movement.MovementMode != configuration.EscapeMode)
            movement.SetMode(tick, configuration.EscapeMode);
        if (distance > 0)
        {
            movement.MoveAway(new MoveTarget(threat.X, threat.Z));
        }
        else if (movement.HasMoveTarget)
        {
            // Přesně na poloze hrozby: směr útěku je aktuální směr pohybu
            // (pracovní pravidlo plánu sekce 5.4). Aktivní cíl pohybu se nechá
            // být: buď je to pohyb před útěkem, nebo směr útěku nastavený
            // v předchozím kroku, kdy pohyb v tiku zvolení ještě nestál.
        }
        else
        {
            // Stojící jedinec na poloze hrozby utíká ve směru kladné osy x.
            movement.MoveAway(new MoveTarget(movement.PositionX - 1, movement.PositionZ));
        }
        Decision.Needs.ReportActivity(tick, KindForMode(movement.MovementMode),
            configuration.MovingActivityLevel);
        movement.Step(tick, terrain);

        // Kontrola bezpečné vzdálenosti až po kroku pohybu podle výsledné polohy
        // (plán sekce 5.1); hrozba se může pohybovat, další krok ji dotáže znovu.
        distance = DistanceTo(movement, threat.X, threat.Z);
        if (distance >= configuration.FleeSafeDistanceM)
            return CompleteEscape(tick, intent, CompletionReason.SafeDistanceReached);
        if (SafeByVision(intent, distance))
            return CompleteEscape(tick, intent, CompletionReason.ThreatOutOfSight);
        _outcome = ActivityOutcome.InProgress;
        return ResultFor(intent, _outcome, step);
    }

    bool SafeByVision(IntentState intent, double distance)
    {
        // Pracovní výklad rozhodnutí Jana z 10. 12. 2026: bezpečná vzdálenost se
        // porovnává s dosahem vidění. Když je dosah vidění menší než bezpečná
        // vzdálenost a hrozba už není mezi vnímanými entitami, útěk končí.
        var perception = Decision.Perception;
        if (perception is null || distance < perception.Species.VisionRangeM)
            return false;
        if (perception.Species.VisionRangeM >= _configuration!.FleeSafeDistanceM)
            return false;
        var perceived = perception.GetPerceived();
        for (var i = 0; i < perceived.Count; i++)
            if (perceived[i].EntityId == intent.Target.Id)
                return false;
        return true;
    }

    /// <summary>
    /// Dokončí útěk přes SafeReached (TR.Escape.04) a předá rozhodování důvod dokončení,
    /// který se zapíše do IntentCompleted (plán řezu 3 sekce 5.4, rozhodnutí Jana 13. 12. 2026).
    /// </summary>
    ActivityStepResult CompleteEscape(long tick, IntentState intent, CompletionReason reason)
    {
        Decision.Movement?.Stop();
        if (!Decision.TryAdvanceWorkflow(tick, intent.Sequence, "ST.Escape.Running",
                "ST.Escape.SafeReached", "TR.Escape.04"))
            return Interrupted(intent);
        _arrived = true;
        _outcome = ActivityOutcome.Completed;
        var result = ResultFor(intent, _outcome, "ST.Escape.SafeReached");
        Decision.NotifyEvent(tick, DecisionEventKind.WorkflowCompleted, completionReason: reason);
        return result;
    }

    ActivityStepResult StepEatDrink(long tick, ITerrainSurface terrain, IntentState intent,
        long deltaTicks, bool isEat)
    {
        var configuration = _configuration!;
        var movement = Decision.Movement!;
        var kind = isEat ? ResourceKind.Food : ResourceKind.Water;
        var startStep = isEat ? "ST.Eat.Start" : "ST.Drink.Start";
        var findStep = isEat ? "ST.Eat.FindSource" : "ST.Drink.FindSource";
        var chooseStep = isEat ? "ST.Eat.ChooseFood" : "ST.Drink.CheckSafety";
        var effectStep = isEat ? "ST.Eat.Eating" : "ST.Drink.Drinking";
        var doneStep = isEat ? "ST.Eat.Done" : "ST.Drink.Done";
        var trPrefix = isEat ? "TR.Eat" : "TR.Drink";
        var step = intent.WorkflowStep;
        if (step == startStep)
        {
            if (!Decision.TryAdvanceWorkflow(tick, intent.Sequence, step, findStep, trPrefix + ".01"))
                return Interrupted(intent);
            step = findStep;
        }

        var collapsed = Decision.Needs.FatigueStage == FatigueStage.Collapsed;
        if (step == findStep && !_arrived)
        {
            if (DistanceTo(movement, intent.Target) <= configuration.ArrivalToleranceM)
            {
                _arrived = true;
                movement.Stop();
            }
            else if (collapsed)
            {
                // Kolaps mimo Rest a Escape: bez pokroku, druh činnosti Rest
                // s úrovní 0, L2 zasáhne v kadenci (plán sekce 5.6).
                Decision.Needs.ReportActivity(tick, ActivityKind.Rest, 0);
            }
            else
            {
                // Zdroj zmizel před dorazením a žádný jiný zdroj druhu ve světě
                // není: ztráta cíle hned, ne až po přesunu k prázdnému bodu.
                // Převalidování podle ResourceId patří dorazení a účinku (sekce 4.4),
                // při přesunu může být nejbližší jiný zdroj než cílový.
                if (!_worldQuery!.TryGetNearestResource(kind, movement.PositionX, movement.PositionZ, out _))
                    return LoseTarget(tick, intent);
                if (movement.MovementMode != configuration.TravelMode)
                    movement.SetMode(tick, configuration.TravelMode);
                movement.MoveToward(new MoveTarget(intent.Target.X, intent.Target.Z));
                Decision.Needs.ReportActivity(tick, KindForMode(movement.MovementMode),
                    configuration.MovingActivityLevel);
            }
        }
        movement.Step(tick, terrain);
        if (step == findStep && !_arrived
            && DistanceTo(movement, intent.Target) <= configuration.ArrivalToleranceM)
        {
            _arrived = true;
            movement.Stop();
        }

        if (step == findStep && _arrived)
        {
            // Převalidování zdroje při dorazení podle ResourceId (plán sekce 4.4);
            // CheckSafety u Drink znamená v řezu 3 jen toto převalidování.
            if (!SourceValid(kind, intent))
                return LoseTarget(tick, intent);
            if (!Decision.TryAdvanceWorkflow(tick, intent.Sequence, step, chooseStep, trPrefix + ".02"))
                return Interrupted(intent);
            step = chooseStep;
        }
        if (step == chooseStep)
        {
            if (!Decision.TryAdvanceWorkflow(tick, intent.Sequence, step, effectStep, trPrefix + ".03"))
                return Interrupted(intent);
            step = effectStep;
        }
        if (step != effectStep)
        {
            _outcome = ActivityOutcome.InProgress;
            return ResultFor(intent, _outcome, step);
        }

        if (collapsed)
        {
            Decision.Needs.ReportActivity(tick, ActivityKind.Rest, 0);
            _outcome = ActivityOutcome.InProgress;
            return ResultFor(intent, _outcome, step);
        }
        // Zdroj se převaliduje v každém kroku účinku (plán sekce 4.4): zmizení,
        // vyčerpání nebo jiné id je ztráta cíle, ne dokončení.
        if (!SourceValid(kind, intent))
            return LoseTarget(tick, intent);
        Decision.Needs.ReportActivity(tick, ActivityKind.Walk, configuration.FeedingActivityLevel);
        if (deltaTicks > 0)
        {
            if (isEat && _vyziva is not null)
            {
                var species = _vyziva.Species;
                var rateKj = species.IntakeRateKJPerHour!.Value;
                var kj = rateKj * deltaTicks / ModuleCadence.TicksPerGameHour;
                var freeKj = _vyziva.StomachFreePoints(tick) * species.StomachPointKJ;
                if (kj > freeKj) kj = freeKj;
                if (kj > 0
                    && _worldQuery!.TryGetNearestResource(ResourceKind.Food, movement.PositionX,
                        movement.PositionZ, out var food)
                    && food.ResourceId == intent.Target.ResourceId)
                {
                    if (food.EnergyKJPer100g > 0)
                    {
                        var massKg = kj / (10 * food.EnergyKJPer100g);
                        _vyziva.Eat(tick, food.EnergyKJPer100g, massKg);
                    }
                    else
                    {
                        // Pastva bez energie ve světě: jen kJ do žaludku, stomach_kg ne (B-09).
                        var points = kj / species.StomachPointKJ;
                        Decision.Needs.SatisfyNeed(tick, NeedId.Hunger, points);
                    }
                }
            }
            else
            {
                var rate = isEat
                    ? configuration.EatEffectPointsPerGameHour
                    : configuration.DrinkEffectPointsPerGameHour;
                Decision.Needs.SatisfyNeed(tick, isEat ? NeedId.Hunger : NeedId.Thirst,
                    rate * deltaTicks / ModuleCadence.TicksPerGameHour);
            }
        }
        var needValue = isEat ? Decision.Needs.Hunger : Decision.Needs.Thirst;
        var plannedElapsed = intent.PlannedTicks > 0 && _elapsedTicks >= intent.PlannedTicks;
        if (needValue <= 0 || plannedElapsed)
        {
            movement.Stop();
            if (!Decision.TryAdvanceWorkflow(tick, intent.Sequence, step, doneStep, trPrefix + ".04"))
                return Interrupted(intent);
            _outcome = ActivityOutcome.Completed;
            var result = ResultFor(intent, _outcome, doneStep);
            Decision.NotifyEvent(tick, DecisionEventKind.WorkflowCompleted);
            return result;
        }
        // Plný žaludek až po hladu 0 (plán 5.7 a 6.1: v násobicím tvaru nastávají
        // současně a platí hlad 0 s důvodem None); StomachFull je pojistka.
        if (isEat && _vyziva is not null && _vyziva.StomachFreePoints(tick) <= 0)
        {
            movement.Stop();
            if (!Decision.TryAdvanceWorkflow(tick, intent.Sequence, step, doneStep, trPrefix + ".04"))
                return Interrupted(intent);
            _outcome = ActivityOutcome.Completed;
            var full = ResultFor(intent, _outcome, doneStep);
            Decision.NotifyEvent(tick, DecisionEventKind.WorkflowCompleted,
                completionReason: CompletionReason.StomachFull);
            return full;
        }
        _outcome = ActivityOutcome.InProgress;
        return ResultFor(intent, _outcome, step);
    }

    ActivityStepResult StepFeed(long tick, ITerrainSurface terrain, IntentState intent, long deltaTicks)
    {
        var configuration = _configuration!;
        var movement = Decision.Movement!;
        var vyziva = _vyziva!;
        var carcassAccess = (IWorldCarcassAccess)_worldQuery!;
        const ResourceKind kind = ResourceKind.Carcass;
        var step = intent.WorkflowStep;
        if (step == "ST.Feed.Start")
        {
            if (!Decision.TryAdvanceWorkflow(tick, intent.Sequence, step, "ST.Feed.GoToCarcass", "TR.Feed.01"))
                return Interrupted(intent);
            step = "ST.Feed.GoToCarcass";
        }

        var collapsed = Decision.Needs.FatigueStage == FatigueStage.Collapsed;
        if (step == "ST.Feed.GoToCarcass" && !_arrived)
        {
            if (DistanceTo(movement, intent.Target) <= configuration.ArrivalToleranceM)
            {
                _arrived = true;
                movement.Stop();
            }
            else if (collapsed)
                Decision.Needs.ReportActivity(tick, ActivityKind.Rest, 0);
            else
            {
                if (!_worldQuery!.TryGetNearestResource(kind, movement.PositionX, movement.PositionZ, out _))
                    return LoseTarget(tick, intent);
                if (movement.MovementMode != configuration.TravelMode)
                    movement.SetMode(tick, configuration.TravelMode);
                movement.MoveToward(new MoveTarget(intent.Target.X, intent.Target.Z));
                Decision.Needs.ReportActivity(tick, KindForMode(movement.MovementMode),
                    configuration.MovingActivityLevel);
            }
        }
        movement.Step(tick, terrain);
        if (step == "ST.Feed.GoToCarcass" && !_arrived
            && DistanceTo(movement, intent.Target) <= configuration.ArrivalToleranceM)
        {
            _arrived = true;
            movement.Stop();
        }

        if (step == "ST.Feed.GoToCarcass" && _arrived)
        {
            if (!SourceValid(kind, intent))
            {
                if (TryCompleteFeedDepleted(tick, intent, step, out var depleted)) return depleted;
                return LoseTarget(tick, intent);
            }
            if (!Decision.TryAdvanceWorkflow(tick, intent.Sequence, step, "ST.Feed.Feeding", "TR.Feed.02"))
                return Interrupted(intent);
            step = "ST.Feed.Feeding";
        }
        if (step != "ST.Feed.Feeding")
        {
            _outcome = ActivityOutcome.InProgress;
            return ResultFor(intent, _outcome, step);
        }

        if (collapsed)
        {
            Decision.Needs.ReportActivity(tick, ActivityKind.Rest, 0);
            _outcome = ActivityOutcome.InProgress;
            return ResultFor(intent, _outcome, step);
        }
        if (!SourceValid(kind, intent)
            || !_worldQuery!.TryGetNearestResource(kind, movement.PositionX, movement.PositionZ,
                out var resource))
        {
            if (TryCompleteFeedDepleted(tick, intent, step, out var depletedEarly)) return depletedEarly;
            return LoseTarget(tick, intent);
        }

        Decision.Needs.ReportActivity(tick, ActivityKind.Walk, configuration.FeedingActivityLevel);
        if (deltaTicks > 0 && resource.EnergyKJPer100g > 0)
        {
            var species = vyziva.Species;
            var rateKj = species.IntakeRateKJPerHour!.Value;
            var kj = rateKj * deltaTicks / ModuleCadence.TicksPerGameHour;
            var freeKj = vyziva.StomachFreePoints(tick) * species.StomachPointKJ;
            if (kj > freeKj) kj = freeKj;
            if (kj > 0)
            {
                var requestedKg = kj / (10 * resource.EnergyKJPer100g);
                var consumedKg = carcassAccess.ConsumeCarcass(tick, intent.Target.ResourceId, requestedKg);
                if (consumedKg > 0)
                    vyziva.Eat(tick, resource.EnergyKJPer100g, consumedKg);
            }
        }

        // Pořadí konců podle plánu 6.1: hlad 0 (Sated), vyčerpaná mrtvola
        // (CarcassDepleted), plný žaludek (StomachFull) jako pojistka.
        if (Decision.Needs.Hunger <= 0)
            return CompleteFeedWorkflow(tick, intent, step, CompletionReason.Sated);
        if (!SourceValid(kind, intent))
        {
            if (TryCompleteFeedDepleted(tick, intent, step, out var depleted)) return depleted;
            return LoseTarget(tick, intent);
        }
        if (vyziva.StomachFreePoints(tick) <= 0)
            return CompleteFeedWorkflow(tick, intent, step, CompletionReason.StomachFull);
        _outcome = ActivityOutcome.InProgress;
        return ResultFor(intent, _outcome, step);
    }

    /// <summary>Výsledek čistého vyhodnocení kroku lovu (plán řezu 4 sekce 5.1 a 5.2).</summary>
    internal enum HuntOutcome
    {
        /// <summary>Řetěz rozhodovacích kroků se vrátil do téhož kroku: tichá smyčka bez zápisu.</summary>
        Stay,
        /// <summary>Řetěz skončil v jiném krokovém kroku: projitá cesta se provede a zaloguje.</summary>
        Advance,
        /// <summary>Kořist v dosahu úlovku: řetěz do ulovek, výsledek Caught.</summary>
        Caught,
        /// <summary>Hon vzdán: řetěz přes vzdani a pauza do m06, pauza lovu se nasadí.</summary>
        GivenUp,
        /// <summary>Hledání skončilo limitem bez kořisti: konec bez pauzy lovu.</summary>
        SearchEnded,
    }

    /// <summary>
    /// Čisté vyhodnocení jednoho kroku WF.Hunt: výsledek, cílový krok, důvod
    /// ukončení a u tiché smyčky id zpětné hrany, která se do logu nezapisuje
    /// (TR.Hunt.40, TR.Hunt.73, TR.Hunt.64 zůstávají v tabulce přechodů, grafu
    /// a tady jako konstanty vyhodnocení).
    /// </summary>
    internal readonly record struct HuntEvaluation(
        HuntOutcome Outcome, string NextStep, CompletionReason Reason, string LoopTransitionId);

    /// <summary>Vstupy čistého vyhodnocení kroku lovu; žádný skrytý stav navíc.</summary>
    internal readonly record struct HuntInputs(
        string Step, bool Perceived, bool InWorld, double Distance, double PreySpeedMS,
        FatigueStage FatigueStage, double SprintStamina,
        long Tick, long IntentStartedTick, long ChaseStartedTick, long StalkStartedTick);

    /// <summary>
    /// Čisté vyhodnocení řetězu rozhodovacích kroků WF.Hunt v1 podle plánu řezu 4
    /// sekce 5.2, bez zápisu a bez alokací. Pořadí kontrol: v plížení blizko,
    /// vsimla, ztrata (vnímání a svět, únava, strop plížení); ve výpadu úlovek,
    /// útěk kořisti nad dosah výpadu, vzdání (vnímání a svět, únava a sprint,
    /// čas); ve stíhání dostižení, vnímání, únava, čas. Dosažení má přednost
    /// před vzdáním v témže tiku. Kořist mimo svět má vzdálenost nekonečnou
    /// a rychlost 0, takže cesta vede přes ztrátu vnímání (R4-09).
    /// </summary>
    internal static HuntEvaluation EvaluateHunt(in HuntInputs input, ActivitiesConfiguration configuration,
        FatigueStage giveUpStage)
    {
        var fleeing = input.InWorld && input.PreySpeedMS > configuration.PreyFleeSpeedThresholdMS;
        switch (input.Step)
        {
            case "ST.Hunt.hlad":
            case "ST.Hunt.hledani":
                if (input.Perceived)
                    return fleeing
                        ? new HuntEvaluation(HuntOutcome.Advance, "ST.Hunt.stihani", CompletionReason.None, "")
                        : new HuntEvaluation(HuntOutcome.Advance, "ST.Hunt.plizeni", CompletionReason.None, "");
                if (input.Tick - input.IntentStartedTick >= configuration.SearchLimitTicks)
                    return new HuntEvaluation(HuntOutcome.SearchEnded, "ST.Hunt.m06",
                        CompletionReason.SearchTimeout, "");
                return input.Step == "ST.Hunt.hlad"
                    ? new HuntEvaluation(HuntOutcome.Advance, "ST.Hunt.hledani", CompletionReason.None, "")
                    : new HuntEvaluation(HuntOutcome.Stay, "ST.Hunt.hledani", CompletionReason.None, "TR.Hunt.73");
            case "ST.Hunt.plizeni":
                if (input.Distance <= configuration.LungeRangeM)
                    return new HuntEvaluation(HuntOutcome.Advance, "ST.Hunt.vypad", CompletionReason.None, "");
                if (fleeing)
                    return new HuntEvaluation(HuntOutcome.Advance, "ST.Hunt.stihani", CompletionReason.None, "");
                if (!input.Perceived || !input.InWorld)
                    return new HuntEvaluation(HuntOutcome.GivenUp, "ST.Hunt.m06",
                        CompletionReason.HuntGivenUpPerceptionLost, "");
                if (input.FatigueStage >= giveUpStage)
                    return new HuntEvaluation(HuntOutcome.GivenUp, "ST.Hunt.m06",
                        CompletionReason.HuntGivenUpFatigue, "");
                if (input.StalkStartedTick >= 0
                    && input.Tick - input.StalkStartedTick >= configuration.StalkMaxTicks)
                    return new HuntEvaluation(HuntOutcome.GivenUp, "ST.Hunt.m06",
                        CompletionReason.HuntGivenUpStalkTimeout, "");
                // Pojistný strop celého přiblížení (A4-02): kořist odcházející
                // v pásmu Walk rychlostí chůze lovce až po práh útěku by jinak
                // držela hon bez limitu. Měří se od začátku záměru, bez nového
                // klíče stavu; důvod je stejný jako strop plížení.
                if (input.Tick - input.IntentStartedTick >= configuration.HuntApproachMaxTicks)
                    return new HuntEvaluation(HuntOutcome.GivenUp, "ST.Hunt.m06",
                        CompletionReason.HuntGivenUpStalkTimeout, "");
                return new HuntEvaluation(HuntOutcome.Stay, "ST.Hunt.plizeni", CompletionReason.None, "TR.Hunt.40");
            case "ST.Hunt.vypad":
                if (input.Distance <= configuration.CatchRangeM)
                    return new HuntEvaluation(HuntOutcome.Caught, "ST.Hunt.ulovek", CompletionReason.Caught, "");
                if (fleeing && input.Distance > configuration.LungeRangeM)
                    return new HuntEvaluation(HuntOutcome.Advance, "ST.Hunt.stihani", CompletionReason.None, "");
                return GiveUpOrStay(input, configuration, giveUpStage, "ST.Hunt.vypad", "");
            case "ST.Hunt.stihani":
                if (input.Distance <= configuration.CatchRangeM)
                    return new HuntEvaluation(HuntOutcome.Caught, "ST.Hunt.ulovek", CompletionReason.Caught, "");
                return GiveUpOrStay(input, configuration, giveUpStage, "ST.Hunt.stihani", "TR.Hunt.64");
            default:
                return new HuntEvaluation(HuntOutcome.Stay, input.Step, CompletionReason.None, "");
        }
    }

    static HuntEvaluation GiveUpOrStay(in HuntInputs input, ActivitiesConfiguration configuration,
        FatigueStage giveUpStage, string step, string loopTransitionId)
    {
        if (!input.Perceived || !input.InWorld)
            return new HuntEvaluation(HuntOutcome.GivenUp, "ST.Hunt.m06",
                CompletionReason.HuntGivenUpPerceptionLost, "");
        if (input.FatigueStage >= giveUpStage || input.SprintStamina <= 0)
            return new HuntEvaluation(HuntOutcome.GivenUp, "ST.Hunt.m06",
                CompletionReason.HuntGivenUpFatigue, "");
        if (input.ChaseStartedTick >= 0
            && input.Tick - input.ChaseStartedTick >= configuration.HuntMaxChaseTicks)
            return new HuntEvaluation(HuntOutcome.GivenUp, "ST.Hunt.m06",
                CompletionReason.HuntGivenUpTimeout, "");
        return new HuntEvaluation(HuntOutcome.Stay, step, CompletionReason.None, loopTransitionId);
    }

    /// <summary>
    /// Krok WF.Hunt v1 (plán řezu 4 sekce 5): hledání na místě, plížení ve dvou
    /// pásmech, výpad, stíhání, úlovek bez hodu a vzdání s pauzou. Rozhodovací
    /// kroky se vyhodnotí čistě; tichá smyčka nezapíše nic a uložený krok
    /// zůstane, opuštění smyčky zaloguje skutečně projitou cestu. Poloha
    /// a rychlost kořisti se čtou ze světa každý krok, cíl záměru se nikdy
    /// neaktualizuje. Hlad úlovkem neklesá, klesne až krmením v řezu 5.
    /// </summary>
    ActivityStepResult StepHunt(long tick, ITerrainSurface terrain, IntentState intent)
    {
        var configuration = _configuration!;
        var movement = Decision.Movement;
        var perception = Decision.Perception;
        if (intent.Target.Kind != TargetKind.Entity || movement is null || perception is null
            || _worldQuery is null)
            return Fail(tick, intent);
        var step = intent.WorkflowStep;
        if (step is not ("ST.Hunt.hlad" or "ST.Hunt.hledani" or "ST.Hunt.plizeni"
                or "ST.Hunt.vypad" or "ST.Hunt.stihani"))
            return Fail(tick, intent);

        if (Decision.Needs.FatigueStage == FatigueStage.Collapsed)
        {
            // Kolaps zakazuje pohyb a lovec kořist nechytá ani v dosahu;
            // L2 vynucený Rest lov přeruší v rozhodování (plán sekce 4.7).
            Decision.Needs.ReportActivity(tick, ActivityKind.Rest, 0);
            movement.Step(tick, terrain);
            _outcome = ActivityOutcome.InProgress;
            return ResultFor(intent, _outcome, step);
        }

        var perceived = false;
        var perceivedEntities = perception.GetPerceived();
        for (var i = 0; i < perceivedEntities.Count; i++)
            if (perceivedEntities[i].EntityId == intent.Target.Id && perceivedEntities[i].Strength > 0)
                perceived = true;
        var inWorld = _worldQuery.TryGetEntity(intent.Target.Id, out var prey);
        var distance = inWorld ? DistanceTo(movement, prey.X, prey.Z) : double.PositiveInfinity;

        // Tiky lovu: strop plížení se měří až v pásmu Sneak (O4-12), strop honu
        // od vstupu do výpadu nebo stíhání; při přechodu vypad na stihani se
        // chase_started_tick nepřepisuje. Návrat kořisti z pásma Sneak do pásma
        // Walk stalk_started_tick vědomě nenuluje: kořist kmitající kolem hranice
        // by jinak strop plížení odkládala donekonečna (audit 4A, bod A).
        if (step == "ST.Hunt.plizeni" && _stalkStartedTick < 0
            && distance <= configuration.StalkSneakDistanceM)
            _stalkStartedTick = tick;
        if (step is "ST.Hunt.vypad" or "ST.Hunt.stihani" && _chaseStartedTick < 0)
            _chaseStartedTick = tick;

        var giveUpStage = Decision is DecisionModule decisionModule
            ? decisionModule.Configuration.HuntGiveUpFatigueStage
            : FatigueStage.Tired;
        var evaluation = EvaluateHunt(new HuntInputs(step, perceived, inWorld, distance,
            inWorld ? prey.SpeedMS : 0, Decision.Needs.FatigueStage, Decision.Needs.SprintStamina,
            tick, intent.StartedTick, _chaseStartedTick, _stalkStartedTick), configuration, giveUpStage);

        if (!AdvanceHunt(tick, intent, step, evaluation))
            return Interrupted(intent);
        var nextStep = evaluation.NextStep;
        if (nextStep is "ST.Hunt.vypad" or "ST.Hunt.stihani")
        {
            if (_chaseStartedTick < 0) _chaseStartedTick = tick;
            _stalkStartedTick = -1;
        }
        if (nextStep == "ST.Hunt.plizeni" && _stalkStartedTick < 0
            && distance <= configuration.StalkSneakDistanceM)
            _stalkStartedTick = tick;

        switch (evaluation.Outcome)
        {
            case HuntOutcome.Caught:
                return CompleteHuntCaught(tick, terrain, intent);
            case HuntOutcome.GivenUp:
                return CompleteHuntGivenUp(tick, terrain, intent, evaluation.Reason);
            case HuntOutcome.SearchEnded:
                return CompleteHuntSearchEnded(tick, terrain, intent);
        }

        // Pohyb podle cílového kroku právě jednou za krok provádění.
        if (nextStep == "ST.Hunt.hledani")
        {
            // Hledání bez vnímání kořisti stojí na místě a polohu neviděné
            // kořisti ze světa nečte pro pohyb (R4-02).
            SetModeIfNeeded(tick, movement, configuration.HuntApproachMode);
            movement.Stop();
            Decision.Needs.ReportActivity(tick, ActivityKind.Rest, 0);
        }
        else
        {
            var mode = nextStep == "ST.Hunt.plizeni"
                ? distance > configuration.StalkSneakDistanceM
                    ? configuration.HuntApproachMode
                    : configuration.HuntStalkMode
                : configuration.HuntChaseMode;
            SetModeIfNeeded(tick, movement, mode);
            if (inWorld && distance > 0)
                movement.MoveToward(new MoveTarget(prey.X, prey.Z));
            Decision.Needs.ReportActivity(tick, KindForMode(movement.MovementMode),
                configuration.MovingActivityLevel);
        }
        movement.Step(tick, terrain);
        _outcome = ActivityOutcome.InProgress;
        return ResultFor(intent, _outcome, nextStep);
    }

    static void SetModeIfNeeded(long tick, IMovement movement, MovementMode mode)
    {
        if (movement.MovementMode != mode) movement.SetMode(tick, mode);
    }

    /// <summary>
    /// Provede a zaloguje cestu řetězu rozhodovacích kroků od uloženého kroku
    /// k cílovému kroku vyhodnocení; tichá smyčka neprovede nic. False znamená
    /// změnu záměru uvnitř kroku.
    /// </summary>
    bool AdvanceHunt(long tick, IntentState intent, string step, in HuntEvaluation evaluation)
    {
        bool Advance(string from, string to, string transitionId)
            => Decision.TryAdvanceWorkflow(tick, intent.Sequence, from, to, transitionId);

        switch (step)
        {
            case "ST.Hunt.hlad":
                if (!Advance(step, "ST.Hunt.hledani", "TR.Hunt.01")
                    || !Advance("ST.Hunt.hledani", "ST.Hunt.vnimana", "TR.Hunt.05"))
                    return false;
                return AdvanceFromVnimana(tick, intent, evaluation);
            case "ST.Hunt.hledani":
                if (evaluation.Outcome == HuntOutcome.Stay) return true;
                if (!Advance(step, "ST.Hunt.vnimana", "TR.Hunt.05")) return false;
                return AdvanceFromVnimana(tick, intent, evaluation);
            case "ST.Hunt.plizeni":
                if (evaluation.Outcome == HuntOutcome.Stay) return true;
                if (!Advance(step, "ST.Hunt.blizko", "TR.Hunt.34")) return false;
                if (evaluation.NextStep == "ST.Hunt.vypad")
                    return Advance("ST.Hunt.blizko", "ST.Hunt.vypad", "TR.Hunt.35");
                if (!Advance("ST.Hunt.blizko", "ST.Hunt.vsimla", "TR.Hunt.36")) return false;
                if (evaluation.NextStep == "ST.Hunt.stihani")
                    return Advance("ST.Hunt.vsimla", "ST.Hunt.stihani", "TR.Hunt.37");
                return Advance("ST.Hunt.vsimla", "ST.Hunt.ztrata", "TR.Hunt.38")
                    && AdvanceGiveUp(tick, intent);
            case "ST.Hunt.vypad":
                if (evaluation.Outcome == HuntOutcome.Stay) return true;
                if (evaluation.Outcome == HuntOutcome.Caught)
                    return Advance(step, "ST.Hunt.boj", "TR.Hunt.41") && AdvanceCatch(tick, intent);
                if (evaluation.NextStep == "ST.Hunt.stihani")
                    return Advance(step, "ST.Hunt.stihani", "TR.Hunt.79");
                return Advance(step, "ST.Hunt.vzdani", "TR.Hunt.80")
                    && Advance("ST.Hunt.vzdani", "ST.Hunt.pauza", "TR.Hunt.65")
                    && Advance("ST.Hunt.pauza", "ST.Hunt.m06", "TR.Hunt.66");
            case "ST.Hunt.stihani":
                if (evaluation.Outcome == HuntOutcome.Stay) return true;
                if (!Advance(step, "ST.Hunt.dosazeno", "TR.Hunt.56")) return false;
                if (evaluation.Outcome == HuntOutcome.Caught)
                    return Advance("ST.Hunt.dosazeno", "ST.Hunt.dostizeni", "TR.Hunt.57")
                        && Advance("ST.Hunt.dostizeni", "ST.Hunt.boj", "TR.Hunt.43")
                        && AdvanceCatch(tick, intent);
                if (!Advance("ST.Hunt.dosazeno", "ST.Hunt.vz_vnimani", "TR.Hunt.58")) return false;
                if (evaluation.Reason == CompletionReason.HuntGivenUpPerceptionLost)
                    return Advance("ST.Hunt.vz_vnimani", "ST.Hunt.vzdani", "TR.Hunt.59")
                        && AdvanceGiveUpTail(tick, intent);
                if (!Advance("ST.Hunt.vz_vnimani", "ST.Hunt.unava", "TR.Hunt.60")) return false;
                if (evaluation.Reason == CompletionReason.HuntGivenUpFatigue)
                    return Advance("ST.Hunt.unava", "ST.Hunt.vzdani", "TR.Hunt.61")
                        && AdvanceGiveUpTail(tick, intent);
                return Advance("ST.Hunt.unava", "ST.Hunt.vz_cas", "TR.Hunt.62")
                    && Advance("ST.Hunt.vz_cas", "ST.Hunt.vzdani", "TR.Hunt.63")
                    && AdvanceGiveUpTail(tick, intent);
            default:
                return false;
        }
    }

    bool AdvanceFromVnimana(long tick, IntentState intent, in HuntEvaluation evaluation)
    {
        bool Advance(string from, string to, string transitionId)
            => Decision.TryAdvanceWorkflow(tick, intent.Sequence, from, to, transitionId);

        if (evaluation.NextStep is "ST.Hunt.plizeni" or "ST.Hunt.stihani")
            return Advance("ST.Hunt.vnimana", "ST.Hunt.utika", "TR.Hunt.06")
                && (evaluation.NextStep == "ST.Hunt.plizeni"
                    ? Advance("ST.Hunt.utika", "ST.Hunt.plizeni", "TR.Hunt.20")
                    : Advance("ST.Hunt.utika", "ST.Hunt.stihani", "TR.Hunt.19"));
        return Advance("ST.Hunt.vnimana", "ST.Hunt.hledani_konec", "TR.Hunt.09")
            && (evaluation.Outcome == HuntOutcome.SearchEnded
                ? Advance("ST.Hunt.hledani_konec", "ST.Hunt.m06", "TR.Hunt.74")
                : Advance("ST.Hunt.hledani_konec", "ST.Hunt.hledani", "TR.Hunt.73"));
    }

    bool AdvanceCatch(long tick, IntentState intent)
        => Decision.TryAdvanceWorkflow(tick, intent.Sequence, "ST.Hunt.boj", "ST.Hunt.boj_vysl", "TR.Hunt.42")
            && Decision.TryAdvanceWorkflow(tick, intent.Sequence, "ST.Hunt.boj_vysl", "ST.Hunt.uloveni", "TR.Hunt.45")
            && Decision.TryAdvanceWorkflow(tick, intent.Sequence, "ST.Hunt.uloveni", "ST.Hunt.ulovek", "TR.Hunt.52");

    bool AdvanceGiveUp(long tick, IntentState intent)
        => Decision.TryAdvanceWorkflow(tick, intent.Sequence, "ST.Hunt.ztrata", "ST.Hunt.vzdani", "TR.Hunt.39")
            && AdvanceGiveUpTail(tick, intent);

    bool AdvanceGiveUpTail(long tick, IntentState intent)
        => Decision.TryAdvanceWorkflow(tick, intent.Sequence, "ST.Hunt.vzdani", "ST.Hunt.pauza", "TR.Hunt.65")
            && Decision.TryAdvanceWorkflow(tick, intent.Sequence, "ST.Hunt.pauza", "ST.Hunt.m06", "TR.Hunt.66");

    void StopHuntMovement(long tick, ITerrainSurface terrain)
    {
        var movement = Decision.Movement!;
        SetModeIfNeeded(tick, movement, _configuration!.HuntApproachMode);
        movement.Stop();
        Decision.Needs.ReportActivity(tick, ActivityKind.Rest, 0);
        movement.Step(tick, terrain);
        _chaseStartedTick = -1;
        _stalkStartedTick = -1;
    }

    ActivityStepResult CompleteHuntCaught(long tick, ITerrainSurface terrain, IntentState intent)
    {
        StopHuntMovement(tick, terrain);
        _arrived = true;
        _outcome = ActivityOutcome.Caught;
        if (_worldQuery is IWorldCarcassAccess carcassAccess)
            carcassAccess.TryReportKill(tick, intent.Target.Id, out _);
        var result = ResultFor(intent, _outcome, "ST.Hunt.ulovek");
        Decision.NotifyEvent(tick, DecisionEventKind.WorkflowCompleted,
            completionReason: CompletionReason.Caught);
        return result;
    }

    ActivityStepResult CompleteHuntGivenUp(long tick, ITerrainSurface terrain, IntentState intent,
        CompletionReason reason)
    {
        StopHuntMovement(tick, terrain);
        _outcome = ActivityOutcome.Failed;
        // Pauza se nasadí před přepočtem v NotifyEvent, aby trace dalšího
        // rozhodnutí nesla Hunt jako nepřípustný s důvodem HuntPaused.
        Decision.SetHuntPauseUntil(tick + _configuration!.HuntPauseTicks);
        var result = ResultFor(intent, _outcome, "ST.Hunt.m06");
        Decision.NotifyEvent(tick, DecisionEventKind.WorkflowFailed, completionReason: reason);
        return result;
    }

    ActivityStepResult CompleteHuntSearchEnded(long tick, ITerrainSurface terrain, IntentState intent)
    {
        StopHuntMovement(tick, terrain);
        _outcome = ActivityOutcome.Failed;
        var result = ResultFor(intent, _outcome, "ST.Hunt.m06");
        Decision.NotifyEvent(tick, DecisionEventKind.WorkflowFailed,
            completionReason: CompletionReason.SearchTimeout);
        return result;
    }

    bool SourceValid(ResourceKind kind, IntentState intent)
    {
        var movement = Decision.Movement!;
        if (!_worldQuery!.TryGetNearestResource(kind, movement.PositionX, movement.PositionZ,
                out var resource))
            return false;
        if (!resource.Available || resource.ResourceId != intent.Target.ResourceId)
            return false;
        return kind != ResourceKind.Carcass || (resource.RemainingMassKg > 0 && resource.EnergyKJPer100g > 0);
    }

    bool TryCompleteFeedDepleted(long tick, IntentState intent, string step, out ActivityStepResult result)
    {
        if (_worldQuery is IWorldCarcassAccess carcassQuery
            && carcassQuery.TryGetCarcass(intent.Target.ResourceId, out var carcass)
            && carcass.RemainingMassKg <= 0)
        {
            result = CompleteFeedWorkflow(tick, intent, step, CompletionReason.CarcassDepleted);
            return true;
        }
        result = default;
        return false;
    }

    ActivityStepResult CompleteFeedWorkflow(long tick, IntentState intent, string step,
        CompletionReason reason)
    {
        Decision.Movement?.Stop();
        if (!Decision.TryAdvanceWorkflow(tick, intent.Sequence, step, "ST.Feed.Done", "TR.Feed.03"))
            return Interrupted(intent);
        _outcome = ActivityOutcome.Completed;
        var done = ResultFor(intent, _outcome, "ST.Feed.Done");
        Decision.NotifyEvent(tick, DecisionEventKind.WorkflowCompleted, completionReason: reason);
        return done;
    }

    ActivityStepResult LoseTarget(long tick, IntentState intent)
    {
        // Ztráta cíle jen přes NotifyEvent (plán sekce 4.2): rozhodování zapíše
        // TargetLost od cinnosti, ukončí workflow a okamžitě přepočítá.
        Decision.Movement?.Stop();
        _outcome = ActivityOutcome.Failed;
        var result = ResultFor(intent, _outcome);
        Decision.NotifyEvent(tick, DecisionEventKind.TargetLost,
            intent.Target.ResourceId.Length > 0 ? intent.Target.ResourceId : intent.Target.Id);
        return result;
    }

    ActivityStepResult Fail(long tick, IntentState intent)
    {
        // Neznámá činnost, činnost mimo ExecutedActivities a workflow pozdějších
        // řezů (lov, krmení, boj): Failed přes NotifyEvent, odložený záměr zůstává
        // kandidátem (plán řezu 3 sekce 4.2 a 5.6).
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
        if (intent.ActivityId == ActivityIds.Hunt)
            // Postup lovu je 0 do úlovku a 1 po něm (plán řezu 4 sekce 5.3,
            // otevřený bod O4-07): vzdálenost při začátku záměru bez nového
            // stavu odvodit nejde a postup není součástí logu ani hashe.
            return arrived ? 1 : 0;
        if (intent.PlannedTicks > 0)
            return Clamp01(elapsedTicks / (double)intent.PlannedTicks);
        return intent.ActivityId switch
        {
            ActivityIds.Eat => arrived ? Clamp01(1 - Decision.Needs.Hunger / 100) : 0,
            ActivityIds.Feed => arrived ? Clamp01(1 - Decision.Needs.Hunger / 100) : 0,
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
        => DistanceTo(movement, target.X, target.Z);

    static double DistanceTo(IMovement movement, double x, double z)
    {
        var dx = movement.PositionX - x;
        var dz = movement.PositionZ - z;
        return Math.Sqrt(dx * dx + dz * dz);
    }

    /// <summary>Mapování režimu pohybu na druh činnosti pro sazby únavy (plán řezu 3 sekce 4.5).</summary>
    internal static ActivityKind KindForMode(MovementMode mode) => mode switch
    {
        MovementMode.Sprint => ActivityKind.Sprint,
        MovementMode.Run => ActivityKind.Run,
        MovementMode.Trot => ActivityKind.Trot,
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
        _lastStepTick, _steppedIntentSequence, _startFatigueStage,
        _chaseStartedTick, _stalkStartedTick);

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
        // Tiky lovu: minus 1, nebo tik ne větší než poslední krokovaný tik;
        // chase_started_tick smí být nastavený jen v krocích vypad a stihani
        // a stalk_started_tick jen v kroku plizeni (krok čte stav rozhodování,
        // proto se rozhodování obnovuje před činnostmi; plán řezu 4 sekce 4.5).
        var workflowStep = Decision is DecisionModule decision
            ? decision.ExportState().WorkflowStep
            : Decision.GetCurrentIntent(long.MaxValue)?.WorkflowStep ?? "";
        ValidateHuntTick(state.ChaseStartedTick, state.LastStepTick, nameof(state.ChaseStartedTick),
            workflowStep is "ST.Hunt.vypad" or "ST.Hunt.stihani", "vypad a stihani");
        ValidateHuntTick(state.StalkStartedTick, state.LastStepTick, nameof(state.StalkStartedTick),
            workflowStep == "ST.Hunt.plizeni", "plizeni");
        _outcome = state.Outcome;
        _arrived = state.Arrived;
        _elapsedTicks = state.ElapsedTicks;
        _lastStepTick = state.LastStepTick;
        _steppedIntentSequence = state.SteppedIntentSequence;
        _startFatigueStage = state.StartFatigueStage;
        _chaseStartedTick = state.ChaseStartedTick;
        _stalkStartedTick = state.StalkStartedTick;
        _hasLastResult = false;
    }

    static void ValidateHuntTick(long value, long lastStepTick, string name, bool stepAllows, string steps)
    {
        if (value < -1)
            throw new ArgumentOutOfRangeException(name, value,
                "Tik lovu smí být minus 1, nebo nezáporný tik.");
        if (value >= 0 && value > lastStepTick)
            throw new ArgumentOutOfRangeException(name, value,
                "Tik lovu nesmí být větší než poslední krokovaný tik.");
        if (value >= 0 && !stepAllows)
            throw new ArgumentOutOfRangeException(name, value,
                $"Tik lovu smí být nastavený jen v krocích {steps} workflow WF.Hunt.");
    }
}
