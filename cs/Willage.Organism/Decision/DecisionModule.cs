using Willage.Organism.Movement;
using Willage.Organism.Needs;
using Willage.Organism.Nutrition;
using Willage.Organism.Perception;

namespace Willage.Organism.Decision;

/// <summary>
/// Modul <c>rozhodovani</c> (M06): vybírá záměr ve třech vrstvách (L1 Escape při
/// Detected, L2 vynucený Rest při FullyExhausted, L3 utilita), v kadenci cca 1 s
/// plus okamžitý přepočet při události (OPEN.17). Kandidáty sestavuje M06
/// z katalogu činností konfigurace, potřeb, spouštěčů a vnímání, svět odpovídá
/// přes WorldQuery (OPEN.64, OPEN.66); skóre je priorita minus odečtená cena
/// (OPEN.15) se závazkem a hysterezí (K6).
/// </summary>
public sealed partial class DecisionModule : IDecision
{
    /// <summary>Klíč KEY.rozhodovani.current_action.</summary>
    public const string CurrentActionKey = "current_action";
    /// <summary>Klíč KEY.rozhodovani.current_target.</summary>
    public const string CurrentTargetKey = "current_target";
    /// <summary>Klíč KEY.rozhodovani.score_at_selection.</summary>
    public const string ScoreAtSelectionKey = "score_at_selection";
    /// <summary>Klíč KEY.rozhodovani.action_started_tick.</summary>
    public const string ActionStartedTickKey = "action_started_tick";
    /// <summary>Klíč KEY.rozhodovani.planned_ticks.</summary>
    public const string PlannedTicksKey = "planned_ticks";
    /// <summary>Klíč KEY.rozhodovani.action_interruptible.</summary>
    public const string ActionInterruptibleKey = "action_interruptible";
    /// <summary>Klíč KEY.rozhodovani.deferred_action.</summary>
    public const string DeferredActionKey = "deferred_action";
    /// <summary>Klíč KEY.rozhodovani.deferred_target.</summary>
    public const string DeferredTargetKey = "deferred_target";
    /// <summary>Klíč KEY.rozhodovani.deferred_score.</summary>
    public const string DeferredScoreKey = "deferred_score";
    /// <summary>Klíč KEY.rozhodovani.last_decision_tick.</summary>
    public const string LastDecisionTickKey = "last_decision_tick";
    /// <summary>Klíč KEY.rozhodovani.decision_trace.</summary>
    public const string DecisionTraceKey = "decision_trace";
    /// <summary>Klíč KEY.rozhodovani.workflow_step.</summary>
    public const string WorkflowStepKey = "workflow_step";
    /// <summary>Klíč KEY.rozhodovani.current_workflow.</summary>
    public const string CurrentWorkflowKey = "current_workflow";
    /// <summary>
    /// Klíč hunt_pause_until_tick pauzy po honu. Ve specifikaci ho vlastní cinnosti,
    /// drží ho modul rozhodovani podle rozhodnutí Jana 12. 12. 2026, aby nevznikl
    /// cyklus závislostí (cinnosti povinně závisí na rozhodovani).
    /// </summary>
    public const string HuntPauseUntilTickKey = "hunt_pause_until_tick";

    static readonly string[] RequiredDeps = { ModuleIds.Needs };
    static readonly string[] OptionalDeps = { ModuleIds.Perception, ModuleIds.Movement, ModuleIds.Nutrition };
    static readonly string[] Owned =
    {
        CurrentActionKey, CurrentTargetKey, ScoreAtSelectionKey, ActionStartedTickKey, PlannedTicksKey,
        ActionInterruptibleKey, DeferredActionKey, DeferredTargetKey, DeferredScoreKey, LastDecisionTickKey,
        DecisionTraceKey, WorkflowStepKey, CurrentWorkflowKey, HuntPauseUntilTickKey,
    };

    /// <summary>Nejvýše běžných kandidátů v rozhodnutí; poslední slot kapacity 16 je vyhrazený pro fallback Idle.</summary>
    internal const int MaxRegularCandidates = DecisionTrace.MaxCandidates - 1;

    readonly DecisionConfiguration _configuration;
    readonly IWorldQuery? _worldQuery;
    readonly IVyziva? _vyziva;
    readonly ModuleCadence _cadence;
    readonly IntentOption[] _options = new IntentOption[DecisionTrace.MaxCandidates];

    string _currentAction = "";
    IntentTarget _currentTarget = IntentTarget.None;
    double _scoreAtSelection;
    long _actionStartedTick;
    int _plannedTicks;
    bool _actionInterruptible = true;
    string _deferredAction = "";
    IntentTarget _deferredTarget = IntentTarget.None;
    double _deferredScore;
    long _lastDecisionTick = -1;
    DecisionTrace _trace = DecisionTrace.None;
    string _workflowStep = "";
    string _currentWorkflow = "";
    long _huntPauseUntilTick = -1;
    long _lastTickSeen;
    long _sequence;
    long _intentSequence;
    DecisionLayer _currentSelectionLayer;

    /// <summary>Deklarace modulu pro druh; kadence podle parametrů.</summary>
    /// <param name="parameters">Parametry modulu; null znamená výchozí pracovní hodnoty.</param>
    public static ModuleDescriptor DescriptorFor(DecisionParameters? parameters = null)
    {
        var p = parameters ?? new DecisionParameters();
        return new ModuleDescriptor(ModuleIds.Decision,
            ModuleCadence.EverySeconds(p.DecisionCadenceSeconds, p.Phase), RequiredDeps, OptionalDeps, Owned);
    }

    /// <summary>Vytvoří modul rozhodování jedince.</summary>
    /// <param name="needs">Potřeby téhož jedince (povinná závislost).</param>
    /// <param name="perception">Vnímání téhož jedince; null bez modulu vnimani.</param>
    /// <param name="movement">Pohyb téhož jedince; null bez modulu pohyb.</param>
    /// <param name="entityId">Id entity pro záznamy logu.</param>
    /// <param name="parameters">Parametry modulu jako data; null znamená výchozí pracovní hodnoty.</param>
    /// <param name="logSink">Sink logu; null znamená vypnuté logování.</param>
    /// <param name="initialTick">Počáteční tik jedince.</param>
    /// <param name="configuration">Konfigurace činností organismu jako data; null znamená výchozí konfiguraci rozsahu v1.</param>
    /// <param name="worldQuery">Dotaz na svět (OPEN.64); null bez světa, kandidáti s cílem Entita nevznikají a Eat/Drink vyřadí přípustnost.</param>
    public DecisionModule(IPotreby needs, IPerception? perception = null, IMovement? movement = null,
        string entityId = "", DecisionParameters? parameters = null, IDecisionLogSink? logSink = null,
        long initialTick = 0, DecisionConfiguration? configuration = null, IWorldQuery? worldQuery = null,
        IVyziva? vyziva = null)
    {
        ArgumentNullException.ThrowIfNull(needs);
        Needs = needs;
        _configuration = configuration ?? DecisionConfiguration.Default;
        _worldQuery = worldQuery;
        _vyziva = vyziva;
        Perception = perception;
        Movement = movement;
        EntityId = entityId ?? throw new ArgumentNullException(nameof(entityId));
        Parameters = parameters ?? new DecisionParameters();
        ValidateParameters(Parameters);
        LogSink = logSink ?? NullDecisionLogSink.Instance;
        _cadence = ModuleCadence.EverySeconds(Parameters.DecisionCadenceSeconds, Parameters.Phase);
        if (initialTick < 0) throw new ArgumentOutOfRangeException(nameof(initialTick), initialTick, "Počáteční tik musí být ≥ 0.");
        _lastTickSeen = initialTick;
    }

    static void ValidateParameters(DecisionParameters p)
    {
        if (p.DecisionCadenceSeconds is < 1 or > 10)
            throw new ArgumentOutOfRangeException(nameof(p), p.DecisionCadenceSeconds, "PAR.M06.decision_cadence_s má rozsah 1 až 10 s.");
        if (p.Phase < 0 || p.Phase >= p.DecisionCadenceSeconds * ModuleCadence.TickHz)
            throw new ArgumentOutOfRangeException(nameof(p), p.Phase, "Fáze kadence musí být v rozsahu 0 až interval−1.");
        if (p.ThreatUrgencyFloor is < 0 or > 1 || !double.IsFinite(p.ThreatUrgencyFloor))
            throw new ArgumentOutOfRangeException(nameof(p), p.ThreatUrgencyFloor, "PAR.M06.threat_urgency_floor má rozsah 0 až 1.");
        if (p.NoNeedStrength is < 0 or > 1 || !double.IsFinite(p.NoNeedStrength))
            throw new ArgumentOutOfRangeException(nameof(p), p.NoNeedStrength, "PAR.M06.no_need_strength má rozsah 0 až 1.");
        if (p.NoMovementDistanceFactor != 1.0)
            throw new ArgumentOutOfRangeException(nameof(p), p.NoMovementDistanceFactor, "PAR.M06.no_movement_distance_factor má rozsah 1 až 1.");
        if (p.CommitmentTicks is < 0 or > 1000)
            throw new ArgumentOutOfRangeException(nameof(p), p.CommitmentTicks, "PAR.M06.commitment_ticks má rozsah 0 až 1000 tiků.");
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
    public ModuleCadence Cadence => _cadence;
    /// <inheritdoc />
    public IPotreby Needs { get; }
    /// <summary>Modul výživy téhož jedince; volitelný pro brzdu žaludku v L3 (řez 5B).</summary>
    public IVyziva? Vyziva => _vyziva;
    /// <inheritdoc />
    public IPerception? Perception { get; }
    /// <inheritdoc />
    public IMovement? Movement { get; }
    /// <inheritdoc />
    public string EntityId { get; }
    /// <inheritdoc />
    public DecisionParameters Parameters { get; }
    /// <inheritdoc />
    public IDecisionLogSink LogSink { get; }
    /// <summary>Konfigurace činností organismu jako data; internal, veřejný povrch je IDecision (zásady API).</summary>
    internal DecisionConfiguration Configuration => _configuration;
    /// <summary>Dotaz na svět (OPEN.64); null bez světa; internal, veřejný povrch je IDecision (zásady API).</summary>
    internal IWorldQuery? WorldQuery => _worldQuery;
    /// <summary>Poslední vydané pořadové číslo záměru; internal pro validaci obnovení stavu činností.</summary>
    internal long IntentSequence => _intentSequence;

    /// <inheritdoc />
    public bool Update(long tick)
    {
        ValidateTick(tick);
        if (!_cadence.ShouldRun(tick)) return false;
        // Držení Escape, vynuceného Restu a lovu proti L3 (rozhodnutí Jana
        // 12. a 13. 12. 2026, plán řezu 3 sekce 4.8 a řezu 4 R4-06): držený záměr
        // běží do konce svého workflow, kadence
        // nepřepočítává a nezapíše záznam rozhodnutí. L1 držení přeruší stávající
        // cestou SelectIntent, L2 nepřerušuje běžící Escape (X6), kromě kolapsu:
        // Collapsed přeruší i držený Escape a vynutí Rest (rozhodnutí Jana 12. 12. 2026).
        var check = CheckLayers(tick);
        if (IsHeldIntent()
            && (check.Layer == DecisionLayer.Layer3Utility
                || (check.Layer == DecisionLayer.Layer2ForcedRest && _currentAction == ActivityIds.Escape
                    && check.FatigueStage != FatigueStage.Collapsed)))
            return false;
        SelectIntent(tick, RecalculationReason.Cadence);
        return true;
    }

    /// <summary>
    /// Je běžící záměr držený proti přepočtu v kadenci? Držený je Escape zvolený
    /// vrstvou L1, Rest zvolený vrstvou L2 a běžící Hunt, a to až od prvního posunu
    /// kroku workflow prováděním (krok už není Start). Bez provádění se tedy
    /// chování řezů 1 a 2 nemění. Běžný Rest L3 držený není. Držení lovu proti
    /// kadenci i událostem rozhodl Jan 13. 12. 2026 (R4-06): přepnout záměr
    /// uprostřed stíhání kvůli žízni by vzdání honu připravilo o pauzu i důvod;
    /// L1 a L2 lov dál přerušují a kroky lovu mají vlastní časové stropy.
    /// </summary>
    bool IsHeldIntent()
    {
        var held = (_currentAction == ActivityIds.Escape && _currentSelectionLayer == DecisionLayer.Layer1Escape)
            || (_currentAction == ActivityIds.Rest && _currentSelectionLayer == DecisionLayer.Layer2ForcedRest)
            || _currentAction == ActivityIds.Hunt;
        return held && _workflowStep.Length > 0
            && _workflowStep != ActivityCatalog.StartStepFor(_currentWorkflow);
    }

    /// <summary>
    /// Blokuje držený lov přepočet z události? Při drženém Hunt se nejprve
    /// zkontrolují vrstvy: vrátí-li <see cref="CheckLayers"/> L3 (L1 ani L2
    /// nezasáhly, například detekovaná entita není hrozba podle
    /// TreatUnlistedAsThreat nebo je dál než mez útěku), událost přepočet
    /// nevyvolá a lov běží dál bez záznamu rozhodnutí. Vrátí-li L1 nebo L2,
    /// jde se stávající cestou SelectIntent a lov se přeruší (R4-06).
    /// </summary>
    bool HeldHuntBlocksRecalculation(long tick)
        => _currentAction == ActivityIds.Hunt && IsHeldIntent()
            && CheckLayers(tick).Layer == DecisionLayer.Layer3Utility;

    /// <inheritdoc />
    public LayerCheck CheckLayers(long tick)
    {
        var fatigue = Needs.FatigueStage;
        // Kolaps (Collapsed) fyzicky vylučuje pohyb: L2 vynucený Rest má přednost i před
        // L1 Escape a přeruší i běžící útěk (X6 „kolaps přerušuje vše“, rozhodnutí Jana
        // 12. 12. 2026). Od Rested po FullyExhausted má organismus kapacitu na pohyb
        // a L1 Escape dál přebíjí nenucený i vynucený odpočinek.
        if (fatigue == FatigueStage.Collapsed)
            return new LayerCheck
            {
                Layer = DecisionLayer.Layer2ForcedRest,
                ForcedActivityId = ActivityIds.Rest,
                Threat = IntentTarget.None,
                FatigueStage = fatigue,
            };
        if (Perception is { AwarenessPhase: AwarenessPhase.Detected } perception)
        {
            var perceived = perception.GetPerceived();
            for (var i = 0; i < perceived.Count; i++)
            {
                var entity = perceived[i];
                if (IsThreatRelation(entity.Relation) && entity.Strength > 0
                    && IsThreatInsideFleeDistance(entity.EntityId))
                    return new LayerCheck
                    {
                        Layer = DecisionLayer.Layer1Escape,
                        ForcedActivityId = ActivityIds.Escape,
                        Threat = IntentTarget.Entity(entity.EntityId),
                        FatigueStage = fatigue,
                    };
            }
        }
        // L2 přerušuje cokoli kromě Escape (X6, TR.Prehled.16); běžící Escape s hrozbou
        // kryje přednost L1 výše, po zmizení hrozby už Escape není oprávněný a L2 platí
        // (držený Escape chrání Update). Práh je FullyExhausted a výše (OPEN.02,
        // TR.Prehled.12); Collapsed je ošetřen výše s předností před L1.
        if (fatigue >= FatigueStage.FullyExhausted)
            return new LayerCheck
            {
                Layer = DecisionLayer.Layer2ForcedRest,
                ForcedActivityId = ActivityIds.Rest,
                Threat = IntentTarget.None,
                FatigueStage = fatigue,
            };
        return new LayerCheck
        {
            Layer = DecisionLayer.Layer3Utility,
            ForcedActivityId = "",
            Threat = IntentTarget.None,
            FatigueStage = fatigue,
        };
    }

    /// <summary>
    /// Je vztah vnímané entity hrozbou pro L1 a nebezpečnou zónu cíle? Whitelist
    /// (Safety) hrozbou není nikdy. Entita mimo seznamy (Unlisted) je hrozbou jen
    /// při <see cref="DecisionConfiguration.TreatUnlistedAsThreat"/>; u predátora
    /// je hrozbou jen blacklist (Threat), aby detekovaná kořist nespustila útěk
    /// ani nevyřadila Hunt (rozhodnutí Jana 13. 12. 2026, varianta 1a, řez 4).
    /// </summary>
    bool IsThreatRelation(RelationKind relation)
        => relation == RelationKind.Threat
            || (relation == RelationKind.Unlisted && _configuration.TreatUnlistedAsThreat);

    /// <summary>
    /// Je vnímaná hrozba blíž než mez útěku? L1 vynutí Escape jen pro takovou hrozbu;
    /// hrozba dál a hrozba mimo svět L1 nespustí a platí L3 i při trvajícím Detected
    /// (rozhodnutí Jana 13. 12. 2026, varianta A auditu 3B). Mez má prostorovou hysterezi
    /// (varianta B proti kmitání): když organismus neutíká, platí vzdálenost spuštění
    /// <see cref="DecisionConfiguration.FleeTriggerDistanceM"/>; běžící Escape drží L1 až do
    /// <see cref="DecisionConfiguration.FleeSafeDistanceM"/>, na které ho provádění dokončí.
    /// Porovnání je ostré (&lt;), takže útěk dokončený přesně na bezpečné vzdálenosti
    /// se týmž tikem znovu nezvolí. Bez dotazu na svět nebo bez pohybu vzdálenost změřit
    /// nejde a platí chování řezů 1 a 2 (každá vnímaná hrozba). Bez alokací.
    /// </summary>
    bool IsThreatInsideFleeDistance(string entityId)
    {
        if (_worldQuery is null || Movement is not { } movement) return true;
        if (!_worldQuery.TryGetEntity(entityId, out var threat)) return false;
        var limit = _currentAction == ActivityIds.Escape
            ? _configuration.FleeSafeDistanceM
            : _configuration.FleeTriggerDistanceM;
        var dx = movement.PositionX - threat.X;
        var dz = movement.PositionZ - threat.Z;
        return Math.Sqrt(dx * dx + dz * dz) < limit;
    }

    /// <summary>
    /// Leží cíl při Detected blíž k některé vnímané hrozbě se známou polohou ve světě než
    /// bezpečná vzdálenost útěku? Takový cíl je v L3 nepřípustný (rozhodnutí Jana
    /// 13. 12. 2026, varianta A proti kmitání: jedinec se po útěku nevrací k hrozbě).
    /// Hrozba je jako u L1 vnímaná entita mimo whitelist se silou &gt; 0. Cíl bez polohy
    /// (Idle) nebezpečný není. Bez vnímání nebo bez dotazu na svět se nic nevyřazuje. Bez alokací.
    /// </summary>
    bool IsTargetInDanger(in IntentTarget target)
    {
        if (target.Kind != TargetKind.Point && target.Kind != TargetKind.Entity) return false;
        if (_worldQuery is null || Perception is not { AwarenessPhase: AwarenessPhase.Detected } perception)
            return false;
        var perceived = perception.GetPerceived();
        var safe = _configuration.FleeSafeDistanceM;
        for (var i = 0; i < perceived.Count; i++)
        {
            var entity = perceived[i];
            if (!IsThreatRelation(entity.Relation) || entity.Strength <= 0) continue;
            if (!_worldQuery.TryGetEntity(entity.EntityId, out var threat)) continue;
            var dx = target.X - threat.X;
            var dz = target.Z - threat.Z;
            if (Math.Sqrt(dx * dx + dz * dz) < safe) return true;
        }
        return false;
    }

    /// <inheritdoc />
    public IntentState? SelectIntent(long tick, RecalculationReason reason = RecalculationReason.Cadence)
    {
        ValidateTick(tick);
        var check = CheckLayers(tick);
        var optionCount = BuildOptions(tick, check, out var droppedCandidates);
        var selectedIndex = 0;
        for (var i = 0; i < optionCount; i++)
            if (_options[i].Selected) selectedIndex = i;
        var selected = _options[selectedIndex];
        RecordDecision(tick, check.Layer, reason, optionCount, droppedCandidates, selected);
        ApplySelection(tick, check, selected);
        return GetCurrentIntent(tick);
    }

    /// <summary>
    /// Sestaví volby rozhodnutí do _options a označí vítěze. Vrstva L3: kandidáti
    /// ze sestavování včetně fallbacku Idle. Vrstvy L1 a L2: vynucený záměr na
    /// prvním místě a sestavení kandidáti vrstvy L3 za ním: přípustní s důvodem
    /// LayerOverride, nepřípustní se skutečným důvodem vyřazení,
    /// aby záznam rozhodnutí vysvětlil i to, co vrstva přebila. Kapacita 16 drží
    /// vynucený záměr plus nejvýše 14 běžných kandidátů a rezervu; zahození nad
    /// limit se počítá do záznamu.
    /// </summary>
    int BuildOptions(long tick, LayerCheck check, out int droppedCandidates)
    {
        if (check.Layer == DecisionLayer.Layer3Utility)
            return AssembleCandidates(tick, _options, out droppedCandidates);

        IntentCandidate forced;
        if (check.Layer == DecisionLayer.Layer1Escape)
        {
            var strength = Math.Max(Needs.GetUrgency(NeedId.Safety), Parameters.ThreatUrgencyFloor);
            forced = new IntentCandidate(ActivityIds.Escape, check.Threat,
                CandidateOrigin.Forced, TriggerKind.Need, "NEED.Safety", NeedId.Safety, strength);
        }
        else
        {
            var target = Movement is { } movement
                ? IntentTarget.Point(movement.PositionX, movement.PositionZ)
                : IntentTarget.None;
            forced = new IntentCandidate(ActivityIds.Rest, target,
                CandidateOrigin.Forced, TriggerKind.Need, "NEED.Fatigue", NeedId.Fatigue,
                Needs.GetUrgency(NeedId.Fatigue));
        }
        _options[0] = Evaluate(forced) with { Selected = true, Rejection = RejectionReason.None };
        var assembled = AssembleCandidates(tick, _options.AsSpan(1), out droppedCandidates,
            includeIdleFallback: false);
        var count = 1;
        for (var i = 1; i <= assembled; i++)
        {
            // Běžící záměr shodný s vynuceným se v záznamu neopakuje.
            if (_options[i].Candidate.Origin == CandidateOrigin.Current
                && _options[i].Candidate.ActivityId == forced.ActivityId) continue;
            // Přípustný kandidát prohrál s vrstvou (LayerOverride); nepřípustný si
            // ponechá skutečný důvod vyřazení, aby trace neztratil informaci.
            _options[count++] = _options[i] with
            {
                Selected = false,
                Rejection = _options[i].Admissible ? RejectionReason.LayerOverride : _options[i].Rejection,
            };
        }
        return count;
    }

    IntentOption Evaluate(IntentCandidate candidate)
    {
        var known = ActivityCatalog.IsKnown(candidate.ActivityId);
        var score = known ? ComputeScore(candidate) : 0;
        return new IntentOption
        {
            Candidate = candidate,
            Admissible = known,
            Rejection = known ? RejectionReason.None : RejectionReason.UnknownActivity,
            Score = score,
        };
    }

    void ApplySelection(long tick, LayerCheck check, IntentOption selected)
    {
        var candidate = selected.Candidate;
        var previousAction = _currentAction;
        var previousTarget = _currentTarget;
        var previousWorkflow = _currentWorkflow;
        var previousStep = _workflowStep;
        // Totožnost záměru podle id cíle, ne souřadnic: pohybující se kořist ani
        // zdroj prostředku se stejným id záměr nemění (score_at_selection drží).
        var changed = candidate.ActivityId != previousAction || !SameTarget(candidate.Target, previousTarget);
        if (!changed)
        {
            // score_at_selection se drží jako hodnota při zvolení (hystereze K6);
            // podržení téhož záměru ho nepřepisuje aktuálním skóre. Vrstva zvolení se
            // ale aktualizuje: týž Rest potvrzený vrstvou L2 je vynucený a držený,
            // týž záměr znovu zvolený L3 držený být přestává.
            _currentSelectionLayer = check.Layer;
            return;
        }
        if (check.Layer == DecisionLayer.Layer1Escape)
        {
            // OPEN.14 varianta B (rozhodnuto Janem 2026-12-12): útěk odložený záměr ruší.
            // Přerušený záměr se neukládá a stávající odložený záměr z dřívějšího L2 Restu
            // se zahodí; po útěku rozhoduje M06 znovu z aktuální situace.
            ClearDeferred();
        }
        else if (previousAction.Length > 0 && check.Layer != DecisionLayer.Layer3Utility
            && previousAction is not (ActivityIds.Escape or ActivityIds.Rest or ActivityIds.Idle))
        {
            // Odložený záměr je hlavní záměr přerušený vrstvou L2 (INT.11);
            // vynucené činnosti Escape a Rest se jako odložené neukládají.
            _deferredAction = previousAction;
            _deferredTarget = previousTarget;
            _deferredScore = _scoreAtSelection;
        }
        if (previousAction.Length > 0)
        {
            if (check.Layer != DecisionLayer.Layer3Utility)
                WriteEvent(tick, DecisionEvents.IntentInterrupted, ModuleIds.Decision, previousAction,
                    previousTarget, 0, 0,
                    check.Layer == DecisionLayer.Layer1Escape ? InterruptReason.Layer1Escape : InterruptReason.Layer2ForcedRest,
                    check.FatigueStage);
            WriteTransition(tick, previousWorkflow, previousStep, "",
                ExitTransitionId(previousAction, check.Layer), previousAction);
        }
        _currentAction = candidate.ActivityId;
        _currentTarget = candidate.Target;
        _scoreAtSelection = selected.Score;
        _actionStartedTick = tick;
        _plannedTicks = candidate.PlannedTicks;
        _actionInterruptible = candidate.Interruptible;
        _currentWorkflow = ActivityCatalog.WorkflowFor(candidate.ActivityId);
        _workflowStep = ActivityCatalog.StartStepFor(_currentWorkflow);
        _currentSelectionLayer = check.Layer;
        _intentSequence++;
        if (_deferredAction == candidate.ActivityId)
        {
            ClearDeferred();
        }
        WriteTransition(tick, _currentWorkflow, "", _workflowStep,
            EnterTransitionId(previousAction, check.Layer), candidate.ActivityId);
        if (check.Layer == DecisionLayer.Layer2ForcedRest)
            WriteEvent(tick, DecisionEvents.ForcedRestTriggered, ModuleIds.Decision, candidate.ActivityId,
                candidate.Target, selected.Score, candidate.PlannedTicks, InterruptReason.None, check.FatigueStage);
        WriteEvent(tick, DecisionEvents.IntentSelected, ModuleIds.Decision, candidate.ActivityId,
            candidate.Target, selected.Score, candidate.PlannedTicks, InterruptReason.None, check.FatigueStage);
    }

    static string EnterTransitionId(string previousAction, DecisionLayer layer) => layer switch
    {
        DecisionLayer.Layer1Escape => previousAction == ActivityIds.Rest ? "TR.Prehled.17"
            : previousAction.Length > 0 && previousAction != ActivityIds.Idle ? "TR.Prehled.14" : "TR.Prehled.11",
        DecisionLayer.Layer2ForcedRest => previousAction.Length > 0 && previousAction != ActivityIds.Idle
            ? "TR.Prehled.16" : "TR.Prehled.12",
        _ => "",
    };

    static string ExitTransitionId(string previousAction, DecisionLayer layer) => layer switch
    {
        DecisionLayer.Layer1Escape => previousAction == ActivityIds.Rest ? "TR.Prehled.17" : "TR.Prehled.14",
        DecisionLayer.Layer2ForcedRest => "TR.Prehled.16",
        _ => previousAction switch
        {
            ActivityIds.Escape => "TR.Prehled.18",
            ActivityIds.Rest => "TR.Prehled.19",
            _ => "TR.Prehled.20",
        },
    };

    /// <summary>
    /// M06.OP.RecordDecision: zapíše rozhodnutí do klíče decision_trace, do proudu logu
    /// a událostí DecisionRecorded ze stejných dat. Volá ji SelectIntent; veřejný kontrakt
    /// řezu 1 je atomické rozhodnutí přes SelectIntent.
    /// </summary>
    void RecordDecision(long tick, DecisionLayer layer, RecalculationReason reason, int optionCount, int droppedCandidates, in IntentOption selected)
    {
        var selectedActivityId = selected.Candidate.ActivityId;
        var buffer = new TraceCandidateBuffer();
        var stored = Math.Min(optionCount, DecisionTrace.MaxCandidates);
        for (var i = 0; i < stored; i++)
        {
            var option = _options[i];
            var c = option.Candidate;
            buffer[i] = new TraceCandidate
            {
                ActivityId = c.ActivityId,
                Target = c.Target,
                Origin = c.Origin,
                Trigger = c.Trigger,
                TriggerSource = c.TriggerSource,
                Admissible = option.Admissible,
                Rejection = option.Rejection,
                NeedStrength = c.NeedStrength,
                TargetValue = c.TargetValue,
                DistanceFactor = c.DistanceFactor,
                CostTime = c.CostTime,
                CostFatigue = c.CostFatigue,
                CostMaterial = c.CostMaterial,
                CostWeightTime = _configuration.CostWeightTime,
                CostWeightFatigue = _configuration.CostWeightFatigue,
                CostWeightMaterial = _configuration.CostWeightMaterial,
                Weight = c.Weight,
                Multiplier = c.Multiplier,
                Score = option.Score,
                Selected = option.Selected,
            };
        }
        _trace = new DecisionTrace
        {
            Tick = tick,
            Layer = layer,
            Reason = reason,
            EntityId = EntityId,
            SelectedActivityId = selectedActivityId,
            CandidateCount = stored,
            DroppedCandidates = droppedCandidates + optionCount - stored,
            Candidates = buffer,
        };
        _lastDecisionTick = tick;
        // Do logu jde jen hlavička a skutečný počet kandidátů; sink si je zkopíruje
        // do plochého bufferu, takže záznam nenese celý fixní buffer DecisionTrace.
        ReadOnlySpan<TraceCandidate> candidates = buffer;
        LogSink.WriteDecision(new DecisionLogEntry
        {
            Tick = tick,
            Sequence = _sequence++,
            EntityId = EntityId,
            Layer = layer,
            Reason = reason,
            SelectedActivityId = selectedActivityId,
            SelectedTarget = selected.Candidate.Target,
            SelectedScore = selected.Score,
            CandidateCount = stored,
            DroppedCandidates = droppedCandidates + optionCount - stored,
        }, candidates[..stored]);
        WriteEvent(tick, DecisionEvents.DecisionRecorded, ModuleIds.Decision, selectedActivityId,
            IntentTarget.None, 0, 0, InterruptReason.None, Needs.FatigueStage);
    }

    void WriteTransition(long tick, string workflowId, string fromStep, string toStep, string transitionId, string activityId)
        => LogSink.WriteTransition(new WorkflowTransitionLogEntry
        {
            Tick = tick,
            Sequence = _sequence++,
            EntityId = EntityId,
            WorkflowId = workflowId,
            FromStep = fromStep,
            ToStep = toStep,
            TransitionId = transitionId,
            ActivityId = activityId,
        });

    void WriteEvent(long tick, string eventId, string producer, string activityId, IntentTarget target,
        double score, int plannedTicks, InterruptReason interruptReason, FatigueStage fatigueStage,
        CompletionReason completionReason = CompletionReason.None)
        => LogSink.WriteEvent(new DecisionEventLogEntry
        {
            Tick = tick,
            Sequence = _sequence++,
            EntityId = EntityId,
            EventId = eventId,
            Producer = producer,
            ActivityId = activityId,
            Target = target,
            Score = score,
            PlannedTicks = plannedTicks,
            InterruptReason = interruptReason,
            FatigueStage = fatigueStage,
            CompletionReason = completionReason,
        });

    /// <inheritdoc />
    public IntentState? GetCurrentIntent(long tick)
    {
        if (_currentAction.Length == 0) return null;
        return new IntentState
        {
            ActivityId = _currentAction,
            Target = _currentTarget,
            ScoreAtSelection = _scoreAtSelection,
            StartedTick = _actionStartedTick,
            PlannedTicks = _plannedTicks,
            Interruptible = _actionInterruptible,
            WorkflowId = _currentWorkflow,
            WorkflowStep = _workflowStep,
            Sequence = _intentSequence,
        };
    }

    /// <inheritdoc />
    public DecisionTrace? GetDecisionTrace(long tick) => _trace.HasDecision ? _trace : null;

    /// <inheritdoc />
    public IntentState? CompleteIntent(long tick)
    {
        ValidateTick(tick);
        if (!FinishCurrent(tick)) return null;
        if (_deferredAction.Length == 0) return null;
        _currentAction = _deferredAction;
        _currentTarget = _deferredTarget;
        _scoreAtSelection = _deferredScore;
        _actionStartedTick = tick;
        _plannedTicks = 0;
        _actionInterruptible = true;
        _currentWorkflow = ActivityCatalog.WorkflowFor(_currentAction);
        _workflowStep = ActivityCatalog.StartStepFor(_currentWorkflow);
        _currentSelectionLayer = DecisionLayer.Layer3Utility;
        _intentSequence++;
        ClearDeferred();
        WriteTransition(tick, _currentWorkflow, "", _workflowStep, "", _currentAction);
        WriteEvent(tick, DecisionEvents.IntentSelected, ModuleIds.Decision, _currentAction,
            _currentTarget, _scoreAtSelection, _plannedTicks, InterruptReason.None, Needs.FatigueStage);
        return GetCurrentIntent(tick);
    }

    /// <summary>
    /// Ukončí doběhlý záměr: událost IntentCompleted, přechod ven z workflow a vyčištění
    /// aktuálního záměru. Odložený záměr nechá beze změny.
    /// </summary>
    /// <returns>True, když běžel záměr k ukončení.</returns>
    bool FinishCurrent(long tick, CompletionReason completionReason = CompletionReason.None)
    {
        if (_currentAction.Length == 0) return false;
        WriteEvent(tick, DecisionEvents.IntentCompleted, ModuleIds.Activities, _currentAction,
            _currentTarget, _scoreAtSelection, _plannedTicks, InterruptReason.None, Needs.FatigueStage,
            completionReason);
        WriteTransition(tick, _currentWorkflow, _workflowStep, "",
            ExitTransitionId(_currentAction, DecisionLayer.Layer3Utility), _currentAction);
        ClearCurrent();
        return true;
    }

    /// <inheritdoc />
    public void CancelIntent(long tick)
    {
        ValidateTick(tick);
        if (_currentAction.Length > 0)
        {
            WriteEvent(tick, DecisionEvents.IntentInterrupted, ModuleIds.Decision, _currentAction,
                _currentTarget, 0, 0, InterruptReason.Cancelled, Needs.FatigueStage);
            WriteTransition(tick, _currentWorkflow, _workflowStep, "",
                ExitTransitionId(_currentAction, DecisionLayer.Layer3Utility), _currentAction);
        }
        ClearCurrent();
        ClearDeferred();
    }

    void ClearDeferred()
    {
        _deferredAction = "";
        _deferredTarget = IntentTarget.None;
        _deferredScore = 0;
    }

    void ClearCurrent()
    {
        _currentAction = "";
        _currentTarget = IntentTarget.None;
        _scoreAtSelection = 0;
        _plannedTicks = 0;
        _actionInterruptible = true;
        _currentWorkflow = "";
        _workflowStep = "";
        _currentSelectionLayer = DecisionLayer.None;
    }

    /// <inheritdoc />
    public void UpdateTarget(long tick, IntentTarget target)
    {
        ValidateTick(tick);
        if (_currentAction.Length == 0)
            throw new InvalidOperationException("Bez běžícího záměru nelze aktualizovat cíl.");
        if (target.Kind != _currentTarget.Kind)
            throw new ArgumentException("Typ cíle záměru se nesmí změnit.", nameof(target));
        // Aktualizace polohy bodu bez id zdroje id zdroje nemaže: totožnost cíle Bod
        // a převalidace zdroje v řezu 3 stojí na ResourceId.
        if (target.Kind == TargetKind.Point && target.ResourceId is not { Length: > 0 }
            && _currentTarget.ResourceId is { Length: > 0 })
            target = IntentTarget.Point(target.X, target.Z, _currentTarget.ResourceId);
        _currentTarget = target;
    }

    /// <inheritdoc />
    public void NotifyEvent(long tick, DecisionEventKind kind, string? targetId = null,
        CompletionReason completionReason = CompletionReason.None)
    {
        ValidateTick(tick);
        if (!Enum.IsDefined(completionReason))
            throw new ArgumentOutOfRangeException(nameof(completionReason), completionReason,
                "Neznámý důvod dokončení.");
        // Důvod neúspěchu lovu smí nést i WorkflowFailed (plán řezu 4, R4-08):
        // zapíše se do IntentCompleted před výstupním přechodem. Ostatní důvody
        // patří jen k WorkflowCompleted, bez důvodu se chování nemění a hashe
        // existujících testů zůstávají.
        var huntFailureReason = completionReason is CompletionReason.HuntGivenUpPerceptionLost
            or CompletionReason.HuntGivenUpFatigue or CompletionReason.HuntGivenUpTimeout
            or CompletionReason.HuntGivenUpStalkTimeout or CompletionReason.SearchTimeout;
        if (completionReason != CompletionReason.None && kind != DecisionEventKind.WorkflowCompleted
            && !(kind == DecisionEventKind.WorkflowFailed && huntFailureReason))
            throw new ArgumentException(
                "Důvod dokončení patří jen k události WorkflowCompleted, důvod neúspěchu lovu i k WorkflowFailed.",
                nameof(completionReason));
        switch (kind)
        {
            case DecisionEventKind.Detected:
                if (!HeldHuntBlocksRecalculation(tick))
                    SelectIntent(tick, RecalculationReason.Detected);
                break;
            case DecisionEventKind.CombatStarted:
                // Řez 1: okamžitý přepočet; vlastní přerušení bojem včetně Rest a Escape je řez 6 (INT.33).
                // Držený lov událost nepřepočítá, nezasáhne-li L1 ani L2 (R4-06); záznam události se píše jako dnes.
                WriteEvent(tick, DecisionEvents.CombatStarted, "boj", _currentAction, _currentTarget,
                    0, 0, InterruptReason.CombatStarted, Needs.FatigueStage);
                if (!HeldHuntBlocksRecalculation(tick))
                    SelectIntent(tick, RecalculationReason.CombatStarted);
                break;
            case DecisionEventKind.TargetLost:
                WriteEvent(tick, DecisionEvents.TargetLost, ModuleIds.Activities, _currentAction,
                    _currentTarget, 0, 0, InterruptReason.TargetLost, Needs.FatigueStage);
                if (_currentAction.Length > 0
                    && (targetId is null || _currentTarget.Id == targetId
                        || _currentTarget.ResourceId == targetId))
                {
                    // Ztráta cíle ukončí workflow stejně jako selhání: přechod ven se zaloguje
                    // před vyčištěním záměru.
                    WriteTransition(tick, _currentWorkflow, _workflowStep, "",
                        ExitTransitionId(_currentAction, DecisionLayer.Layer3Utility), _currentAction);
                    ClearCurrent();
                    SelectIntent(tick, RecalculationReason.TargetLost);
                }
                else if (!HeldHuntBlocksRecalculation(tick))
                {
                    // Ztráta cizího cíle držený lov nepřepočítá, nezasáhne-li L1 ani L2 (R4-06).
                    SelectIntent(tick, RecalculationReason.TargetLost);
                }
                break;
            case DecisionEventKind.WorkflowCompleted:
                // Dokončení bez přímé obnovy: odložený záměr vstupuje do následného rozhodnutí
                // jako kandidát s původem Deferred (odložený záměr po L2 Restu; útěk ho ruší, OPEN.14 B), takže se
                // neobnoví a vzápětí nezahodí a log nese jediný výběr s důvodem v trace.
                FinishCurrent(tick, completionReason);
                SelectIntent(tick, RecalculationReason.WorkflowCompleted);
                break;
            case DecisionEventKind.WorkflowFailed:
                if (_currentAction.Length > 0)
                {
                    if (completionReason != CompletionReason.None)
                        WriteEvent(tick, DecisionEvents.IntentCompleted, ModuleIds.Activities,
                            _currentAction, _currentTarget, _scoreAtSelection, _plannedTicks,
                            InterruptReason.None, Needs.FatigueStage, completionReason);
                    WriteTransition(tick, _currentWorkflow, _workflowStep, "",
                        ExitTransitionId(_currentAction, DecisionLayer.Layer3Utility), _currentAction);
                    ClearCurrent();
                }
                SelectIntent(tick, RecalculationReason.WorkflowFailed);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(kind), kind, "Neznámá událost rozhodování.");
        }
    }

    /// <inheritdoc />
    public void SetHuntPauseUntil(long tick) => _huntPauseUntilTick = tick;

    /// <summary>
    /// M06.OP.IsHuntPaused jako vnitřní čtení stavu v DecisionModule: pauza platí,
    /// dokud je aktuální tik menší než hunt_pause_until_tick. Na veřejné IActivities
    /// se operace nepřidává (rozhodnutí Jana 12. 12. 2026).
    /// </summary>
    /// <param name="tick">Aktuální tik.</param>
    internal bool IsHuntPaused(long tick) => tick < _huntPauseUntilTick;

    /// <inheritdoc />
    public bool TryAdvanceWorkflow(long tick, long expectedIntentSequence, string expectedStep,
        string nextStep, string transitionId)
    {
        ValidateTick(tick);
        ArgumentNullException.ThrowIfNull(expectedStep);
        ArgumentNullException.ThrowIfNull(nextStep);
        ArgumentNullException.ThrowIfNull(transitionId);
        if (_currentAction.Length == 0 || expectedIntentSequence != _intentSequence
            || expectedStep != _workflowStep)
            return false;
        if (!ActivityCatalog.IsWorkflowTransition(_currentWorkflow, expectedStep, nextStep, transitionId))
            throw new ArgumentException(
                $"Přechod {transitionId} z {expectedStep} do {nextStep} není v tabulce X8 workflow {_currentWorkflow}.",
                nameof(transitionId));
        WriteTransition(tick, _currentWorkflow, expectedStep, nextStep, transitionId, _currentAction);
        _workflowStep = nextStep;
        return true;
    }

    /// <inheritdoc />
    public BehaviorState ExportState() => new()
    {
        CurrentAction = _currentAction,
        CurrentTarget = _currentTarget,
        ScoreAtSelection = _scoreAtSelection,
        ActionStartedTick = _actionStartedTick,
        PlannedTicks = _plannedTicks,
        ActionInterruptible = _actionInterruptible,
        DeferredAction = _deferredAction,
        DeferredTarget = _deferredTarget,
        DeferredScore = _deferredScore,
        LastDecisionTick = _lastDecisionTick,
        DecisionTrace = _trace,
        WorkflowStep = _workflowStep,
        CurrentWorkflow = _currentWorkflow,
        HuntPauseUntilTick = _huntPauseUntilTick,
        IntentSequence = _intentSequence,
        CurrentSelectionLayer = _currentSelectionLayer,
    };

    /// <inheritdoc />
    public void ImportState(in BehaviorState state)
    {
        if (state.IntentSequence < 0)
            throw new ArgumentOutOfRangeException(nameof(state), state.IntentSequence,
                "Pořadové číslo záměru nesmí být záporné.");
        if (!Enum.IsDefined(state.CurrentSelectionLayer))
            throw new ArgumentOutOfRangeException(nameof(state), state.CurrentSelectionLayer,
                "Neznámá vrstva zvolení záměru.");
        _currentAction = state.CurrentAction ?? "";
        _currentTarget = state.CurrentTarget;
        _scoreAtSelection = state.ScoreAtSelection;
        _actionStartedTick = state.ActionStartedTick;
        _plannedTicks = state.PlannedTicks;
        _actionInterruptible = state.ActionInterruptible;
        _deferredAction = state.DeferredAction ?? "";
        _deferredTarget = state.DeferredTarget;
        _deferredScore = state.DeferredScore;
        _lastDecisionTick = state.LastDecisionTick;
        _trace = state.DecisionTrace;
        _workflowStep = state.WorkflowStep ?? "";
        _currentWorkflow = state.CurrentWorkflow ?? "";
        _huntPauseUntilTick = state.HuntPauseUntilTick;
        _intentSequence = state.IntentSequence;
        _currentSelectionLayer = state.CurrentSelectionLayer;
        _lastTickSeen = Math.Max(state.LastDecisionTick, state.ActionStartedTick);
    }

    void ValidateTick(long tick)
    {
        if (tick < _lastTickSeen)
            throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        _lastTickSeen = tick;
    }
}
