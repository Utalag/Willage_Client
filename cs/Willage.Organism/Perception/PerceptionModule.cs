using Willage.Organism.Identity;

namespace Willage.Organism.Perception;

/// <summary>Modul <c>vnimani</c> (M04): podezření, seznamy, efektivní smysly a vnímané entity.</summary>
public sealed class PerceptionModule : IPerception
{
    public const string SuspicionKey = "suspicion";
    public const string IsActiveSensingKey = "is_active_sensing";
    public const string LastUpdateTickKey = "last_update_tick_vnimani";
    public const string WhitelistOverridesKey = "whitelist_overrides";
    public const string BlacklistOverridesKey = "blacklist_overrides";
    public const string InterestListKey = "interest_list";
    public const string SuspicionSourceKey = "suspicion_source";

    static readonly string[] RequiredDeps = { ModuleIds.Identity, ModuleIds.Anatomy };
    static readonly string[] Owned = { SuspicionKey, IsActiveSensingKey, LastUpdateTickKey, WhitelistOverridesKey, BlacklistOverridesKey, InterestListKey, SuspicionSourceKey };

    readonly HashSet<string> _whitelistOverrides;
    readonly HashSet<string> _blacklistOverrides;
    readonly List<InterestEntry> _interestList;
    readonly List<PerceivedEntity> _perceived = new();

    double _suspicion;
    bool _isActiveSensing;
    long _lastUpdateTick;
    SuspicionSource? _suspicionSource;

    double _ongoingStrength;
    string? _ongoingSourceId;
    SenseKind _ongoingSense;
    PerceptionTargetInfo? _ongoingTarget;

    AwarenessPhase _awarenessPhase = AwarenessPhase.Calm;

    /// <summary>Kadence <c>vnimani</c>: každou sekundu.</summary>
    public static ModuleCadence DefaultCadence => ModuleCadence.EverySeconds(1);

    /// <summary>Deklarace modulu pro druh.</summary>
    public static ModuleDescriptor Descriptor { get; } = new(ModuleIds.Perception, DefaultCadence, RequiredDeps, owned: Owned);

    /// <summary>Vytvoří modul vnímání jedince.</summary>
    public PerceptionModule(SpeciesPerception species, IIdentity identity, string speciesId, long initialTick, double suspicion = 0, bool isActiveSensing = false)
    {
        ArgumentNullException.ThrowIfNull(species);
        ArgumentNullException.ThrowIfNull(identity);
        if (!ModuleGraph.IsValidId(speciesId))
            throw new ArgumentException($"Neplatný klíč druhu „{speciesId}“.", nameof(speciesId));
        if (!double.IsFinite(suspicion) || suspicion is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(suspicion), suspicion, "Podezření musí být 0–100.");
        if (initialTick < 0) throw new ArgumentOutOfRangeException(nameof(initialTick), initialTick, "Počáteční tik musí být ≥ 0.");
        Species = species;
        Identity = identity;
        SpeciesId = speciesId;
        _suspicion = suspicion;
        _isActiveSensing = isActiveSensing;
        _lastUpdateTick = initialTick;
        _whitelistOverrides = new HashSet<string>(StringComparer.Ordinal);
        _blacklistOverrides = new HashSet<string>(StringComparer.Ordinal);
        _interestList = new List<InterestEntry>();
        _awarenessPhase = StimulusRules.ComputeAwarenessPhase(species, _suspicion, _awarenessPhase);
    }

    /// <inheritdoc />
    public string Id => ModuleIds.Perception;
    /// <inheritdoc />
    public IReadOnlyCollection<string> RequiredDependencies => RequiredDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OptionalDependencies => Array.Empty<string>();
    /// <inheritdoc />
    public IReadOnlyCollection<string> OwnedValues => Owned;
    /// <inheritdoc />
    public ModuleCadence Cadence => DefaultCadence;
    /// <inheritdoc />
    public SpeciesPerception Species { get; }
    /// <inheritdoc />
    public IIdentity Identity { get; }
    /// <inheritdoc />
    public string SpeciesId { get; }
    /// <inheritdoc />
    public double Suspicion => _suspicion;
    /// <inheritdoc />
    public AwarenessPhase AwarenessPhase => _awarenessPhase;
    /// <inheritdoc />
    public bool IsActiveSensing => _isActiveSensing;
    /// <inheritdoc />
    public long LastUpdateTick => _lastUpdateTick;
    /// <inheritdoc />
    public SuspicionSource? SuspicionSource => _suspicionSource;
    /// <inheritdoc />
    public IReadOnlyList<InterestEntry> InterestList => _interestList;

    /// <inheritdoc />
    public PerceptionInputs GetEffectiveInputs() =>
        new(Species.VisionRangeM, Species.VisionAngleDeg, Species.HearingInputRadiusM, Species.SmellInputRadiusM);

    /// <inheritdoc />
    public PerceptionOutputs GetEffectiveOutputs(PerceptionActivity activity)
    {
        if (!Enum.IsDefined(activity)) throw new ArgumentOutOfRangeException(nameof(activity), activity, "Neznámá činnost vnímání.");
        var mult = PerceptionActivityTables.Get(activity);
        return new PerceptionOutputs(
            Species.SoundOutputRadiusM * mult.Sound,
            Species.VisibilityBase * mult.Visibility,
            Species.SmellOutputRadiusM * mult.Smell);
    }

    /// <inheritdoc />
    public RelationKind GetRelation(PerceptionTargetInfo target)
    {
        ArgumentException.ThrowIfNullOrEmpty(target.SpeciesId);
        if (MatchesIndividualLayer(_blacklistOverrides, target)) return RelationKind.Threat;
        if (MatchesIndividualLayer(_whitelistOverrides, target)) return RelationKind.Safety;
        if (MatchesAny(Species.DefaultBlacklist, target)) return RelationKind.Threat;
        if (MatchesAny(Species.DefaultWhitelist, target)) return RelationKind.Safety;
        return RelationKind.Unlisted;
    }

    /// <inheritdoc />
    public IReadOnlyList<PerceivedEntity> GetPerceived() => _perceived;

    /// <inheritdoc />
    public void ReplacePerceived(IReadOnlyList<PerceivedEntity> perceived)
    {
        ArgumentNullException.ThrowIfNull(perceived);
        _perceived.Clear();
        _perceived.AddRange(perceived);
    }

    /// <inheritdoc />
    public void Update(long tick) => AdvanceTo(tick, applyOngoing: true);

    /// <inheritdoc />
    public void AddSuspicion(long tick, string sourceId, SenseKind sense, double stimulusStrength, PerceptionTargetInfo? targetForRelation = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(sourceId);
        if (!Enum.IsDefined(sense)) throw new ArgumentOutOfRangeException(nameof(sense), sense, "Neznámý smysl.");
        ValidateStrength(stimulusStrength);
        if (tick < _lastUpdateTick) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        var target = targetForRelation ?? _ongoingTarget;
        if (tick > _lastUpdateTick)
            ApplySuspicionDelta(_lastUpdateTick, tick, stimulusStrength, sourceId, sense, target);
        else if (stimulusStrength > 0)
            ApplySuspicionForSeconds(1.0 / ModuleCadence.TickHz, stimulusStrength, sourceId, sense, target);
        _lastUpdateTick = tick;
        SetOngoingInternal(sourceId, sense, stimulusStrength, target);
    }

    /// <inheritdoc />
    public void SetOngoingStimulus(long tick, string sourceId, SenseKind sense, double stimulusStrength, PerceptionTargetInfo? targetForRelation = null)
    {
        AdvanceToBefore(tick);
        _lastUpdateTick = tick;
        if (stimulusStrength <= 0)
        {
            ClearOngoing();
            return;
        }
        ArgumentException.ThrowIfNullOrEmpty(sourceId);
        if (!Enum.IsDefined(sense)) throw new ArgumentOutOfRangeException(nameof(sense), sense, "Neznámý smysl.");
        ValidateStrength(stimulusStrength);
        SetOngoingInternal(sourceId, sense, stimulusStrength, targetForRelation);
    }

    /// <inheritdoc />
    public void SetActiveSensing(long tick, bool active)
    {
        AdvanceToBefore(tick);
        _lastUpdateTick = tick;
        _isActiveSensing = active;
    }

    /// <inheritdoc />
    public void AddToWhitelist(long tick, string targetId)
    {
        ValidateTargetId(targetId);
        AdvanceToBefore(tick);
        _lastUpdateTick = tick;
        _whitelistOverrides.Add(targetId);
        _blacklistOverrides.Remove(targetId);
    }

    /// <inheritdoc />
    public void AddToBlacklist(long tick, string targetId)
    {
        ValidateTargetId(targetId);
        AdvanceToBefore(tick);
        _lastUpdateTick = tick;
        _blacklistOverrides.Add(targetId);
        _whitelistOverrides.Remove(targetId);
    }

    /// <inheritdoc />
    public void RemoveFromLists(long tick, string targetId)
    {
        ValidateTargetId(targetId);
        AdvanceToBefore(tick);
        _lastUpdateTick = tick;
        _whitelistOverrides.Remove(targetId);
        _blacklistOverrides.Remove(targetId);
    }

    /// <inheritdoc />
    public void SetInterest(long tick, InterestEntry entry)
    {
        ValidateListTargetId(entry.TargetId);
        if (!double.IsFinite(entry.Priority)) throw new ArgumentOutOfRangeException(nameof(entry), entry.Priority, "Priorita musí být konečné číslo.");
        AdvanceToBefore(tick);
        _lastUpdateTick = tick;
        var idx = _interestList.FindIndex(e => e.TargetId == entry.TargetId);
        if (idx >= 0) _interestList[idx] = entry;
        else _interestList.Add(entry);
    }

    void AdvanceTo(long tick, bool applyOngoing)
    {
        if (tick < _lastUpdateTick) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        if (tick == _lastUpdateTick) return;
        if (applyOngoing && _ongoingStrength > 0 && _ongoingSourceId is not null)
            ApplySuspicionDelta(_lastUpdateTick, tick, _ongoingStrength, _ongoingSourceId, _ongoingSense, _ongoingTarget);
        else
            ApplyDecayOnly(_lastUpdateTick, tick);
        _lastUpdateTick = tick;
    }

    long AdvanceToBefore(long tick)
    {
        if (tick < _lastUpdateTick) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        var from = _lastUpdateTick;
        if (tick > _lastUpdateTick)
        {
            if (_ongoingStrength > 0 && _ongoingSourceId is not null)
                ApplySuspicionDelta(_lastUpdateTick, tick, _ongoingStrength, _ongoingSourceId, _ongoingSense, _ongoingTarget);
            else
                ApplyDecayOnly(_lastUpdateTick, tick);
            _lastUpdateTick = tick;
        }
        return from;
    }

    void ApplyDecayOnly(long fromTick, long toTick)
    {
        var seconds = (toTick - fromTick) / (double)ModuleCadence.TickHz;
        if (seconds <= 0) return;
        _suspicion = Math.Clamp(_suspicion - Species.DecayRatePerSecond * seconds, 0, 100);
        RefreshPhaseAndSource();
    }

    void ApplySuspicionDelta(long fromTick, long toTick, double strength, string sourceId, SenseKind sense, PerceptionTargetInfo? target)
    {
        var seconds = (toTick - fromTick) / (double)ModuleCadence.TickHz;
        if (seconds <= 0) return;
        ApplySuspicionForSeconds(seconds, strength, sourceId, sense, target);
    }

    void ApplySuspicionForSeconds(double seconds, double strength, string sourceId, SenseKind sense, PerceptionTargetInfo? target)
    {
        if (seconds <= 0) return;
        var relation = target is { } t ? GetRelation(t) : RelationKind.Unlisted;
        var rate = StimulusRules.SuspicionRatePerSecond(Species, strength, _isActiveSensing, relation);
        _suspicion = Math.Clamp(_suspicion + rate * seconds, 0, 100);
        if (strength > 0)
            _suspicionSource = new SuspicionSource(sourceId, sense);
        RefreshPhaseAndSource();
    }

    void RefreshPhaseAndSource()
    {
        _awarenessPhase = StimulusRules.ComputeAwarenessPhase(Species, _suspicion, _awarenessPhase);
        if (_suspicion <= 0) _suspicionSource = null;
    }

    static bool MatchesAny(IReadOnlyList<PerceptionListRule> rules, PerceptionTargetInfo target)
    {
        foreach (var rule in rules)
            if (MatchesRule(rule.RuleId, target)) return true;
        return false;
    }

    static bool MatchesIndividualLayer(HashSet<string> overrides, PerceptionTargetInfo target)
    {
        if (!string.IsNullOrEmpty(target.InstanceId) && overrides.Contains(target.InstanceId)) return true;
        foreach (var ruleId in overrides)
            if (MatchesRule(ruleId, target)) return true;
        return false;
    }

    static bool MatchesRule(string ruleId, PerceptionTargetInfo target)
    {
        if (ruleId == target.SpeciesId) return true;
        if (!string.IsNullOrEmpty(target.InstanceId) && ruleId == target.InstanceId) return true;
        foreach (var tag in target.OrganismTags)
            if (ruleId == tag) return true;
        return false;
    }

    void SetOngoingInternal(string sourceId, SenseKind sense, double strength, PerceptionTargetInfo? target)
    {
        _ongoingSourceId = sourceId;
        _ongoingSense = sense;
        _ongoingStrength = strength;
        _ongoingTarget = target;
    }

    void ClearOngoing()
    {
        _ongoingSourceId = null;
        _ongoingStrength = 0;
        _ongoingTarget = null;
    }

    static void ValidateStrength(double strength)
    {
        if (!double.IsFinite(strength) || strength is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(strength), strength, "Síla podnětu musí být 0–1.");
    }

    static void ValidateTargetId(string targetId) => ValidateListTargetId(targetId);

    static void ValidateListTargetId(string targetId)
    {
        ArgumentException.ThrowIfNullOrEmpty(targetId);
        if (!IsValidListTargetId(targetId))
            throw new ArgumentException($"Neplatné id cíle „{targetId}“.", nameof(targetId));
    }

    /// <summary>Id cíle seznamu: <c>snake_case</c> nebo instance s pomlčkou (např. <c>slime-1</c>).</summary>
    internal static bool IsValidListTargetId(string targetId)
    {
        if (ModuleGraph.IsValidId(targetId)) return true;
        if (targetId[0] is < 'a' or > 'z') return false;
        foreach (var c in targetId)
            if (!((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c is '_' or '-')) return false;
        return true;
    }
}