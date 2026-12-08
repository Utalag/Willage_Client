using Willage.Organism.Attributes;

namespace Willage.Organism.Memory;

/// <summary>
/// Modul <c>pamet</c> (M08): krátkodobá a dlouhodobá paměť, zapomínání, naučené reakce a získané změny rysů.
/// Tvar úložiště je pracovní: krátkodobá paměť je buffer pevné kapacity (přetečení vyhodí nejstarší záznam),
/// dlouhodobá paměť má pevnou kapacitu a při přetečení vyhodí nejslabší záznam (při shodě nejstarší).
/// </summary>
public sealed class MemoryModule : IMemory
{
    /// <summary>Klíč vlastněné hodnoty „krátkodobá paměť“.</summary>
    public const string ShortTermKey = "memory_short_term";
    /// <summary>Klíč vlastněné hodnoty „dlouhodobá paměť“.</summary>
    public const string LongTermKey = "memory_long_term";
    /// <summary>Klíč vlastněné hodnoty „naučené reakce“.</summary>
    public const string LearnedResponsesKey = "learned_responses";
    /// <summary>Klíč vlastněné hodnoty „získané změny rysů“.</summary>
    public const string TraitDeltasKey = "acquired_trait_deltas";
    /// <summary>Klíč vlastněné hodnoty „poslední tik přepočtu“.</summary>
    public const string LastUpdateTickKey = "memory_last_update_tick";

    // PRACOVNÍ HODNOTA – nerozhodnuto Janem: docs M08 uvádějí závislosti „M4, M9, M10“ bez rozdělení na povinné a volitelné.
    // Moduly M09 a M10 v kódu zatím nejsou, proto jsou jejich Id jen deklarovaná jako volitelná a modul je v první verzi nečte.
    // Atributy jsou povinné, protože kapacitu upravuje inteligence (Jan, t1299u).
    const string SocialBondsModuleId = "socialni_vazby";
    const string EmotionsModuleId = "emoce_nalada";
    static readonly string[] RequiredDeps = { ModuleIds.Attributes };
    static readonly string[] OptionalDeps = { ModuleIds.Perception, SocialBondsModuleId, EmotionsModuleId };
    static readonly string[] Owned = { ShortTermKey, LongTermKey, LearnedResponsesKey, TraitDeltasKey, LastUpdateTickKey };

    /// <summary>Počet opakování, po kterém má naučená reakce plnou sílu. PRACOVNÍ HODNOTA – nerozhodnuto Janem (docs M08 číslo neuvádějí).</summary>
    public const int RepetitionsForFullStrength = 5;

    /// <summary>Posílení síly vzpomínky při opakování stejného klíče. PRACOVNÍ HODNOTA – nerozhodnuto Janem (docs M08 číslo neuvádějí).</summary>
    public const double RepetitionStrengthBonus = 10.0;

    readonly List<MemoryRecord> _shortTerm = new();
    readonly List<MemoryRecord> _longTerm = new();
    readonly List<LearnedResponse> _learnedResponses = new();
    readonly List<AcquiredTraitDelta> _traitDeltas = new();

    long _lastUpdateTick;

    /// <summary>Kadence <c>pamet</c>: pomalá úroveň (10 herních minut), kam patří zapomínání (Jan, t1321u / R-2026-12-06-03).</summary>
    public static ModuleCadence DefaultCadence => ModuleCadence.Slow();

    /// <summary>Deklarace modulu pro definici druhu.</summary>
    public static ModuleDescriptor Descriptor { get; } = new(ModuleIds.Memory, DefaultCadence, RequiredDeps, OptionalDeps, Owned);

    /// <summary>Vytvoří modul paměti jedince.</summary>
    /// <param name="species">Definice paměti druhu.</param>
    /// <param name="attributes">Atributy téhož jedince (úprava kapacity inteligencí).</param>
    /// <param name="genetics">Genetika paměti; null = prázdný slot.</param>
    /// <param name="initialTick">Tik, od kterého modul počítá zapomínání.</param>
    public MemoryModule(SpeciesMemory species, IAttributes attributes, GeneticMemory? genetics = null, long initialTick = 0)
    {
        ArgumentNullException.ThrowIfNull(species);
        ArgumentNullException.ThrowIfNull(attributes);
        if (initialTick < 0) throw new ArgumentOutOfRangeException(nameof(initialTick), initialTick, "Počáteční tik musí být ≥ 0.");
        Species = species;
        Attributes = attributes;
        Genetics = genetics ?? GeneticMemory.Empty;
        _lastUpdateTick = initialTick;
        ShortTermCapacity = MemoryRules.GetEffectiveCapacity(species, Genetics, attributes, species.ShortTermCapacity);
        LongTermCapacity = MemoryRules.GetEffectiveCapacity(species, Genetics, attributes, species.LongTermCapacity);
    }

    /// <inheritdoc />
    public string Id => ModuleIds.Memory;
    /// <inheritdoc />
    public IReadOnlyCollection<string> RequiredDependencies => RequiredDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OptionalDependencies => OptionalDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OwnedValues => Owned;
    /// <inheritdoc />
    public ModuleCadence Cadence => DefaultCadence;
    /// <inheritdoc />
    public SpeciesMemory Species { get; }
    /// <inheritdoc />
    public GeneticMemory Genetics { get; }
    /// <inheritdoc />
    public IAttributes Attributes { get; }
    /// <inheritdoc />
    public int ShortTermCapacity { get; }
    /// <inheritdoc />
    public int LongTermCapacity { get; }
    /// <inheritdoc />
    public IReadOnlyList<MemoryRecord> ShortTerm => _shortTerm;
    /// <inheritdoc />
    public IReadOnlyList<MemoryRecord> LongTerm => _longTerm;
    /// <inheritdoc />
    public IReadOnlyList<LearnedResponse> LearnedResponses => _learnedResponses;
    /// <inheritdoc />
    public IReadOnlyList<AcquiredTraitDelta> TraitDeltas => _traitDeltas;
    /// <inheritdoc />
    public long LastUpdateTick => _lastUpdateTick;

    /// <inheritdoc />
    public void Remember(long tick, MemoryRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        AdvanceTo(tick);

        var longIndex = _longTerm.FindIndex(r => r.SameKey(record));
        if (longIndex >= 0)
        {
            _longTerm[longIndex] = Reinforce(_longTerm[longIndex], record);
            return;
        }

        var shortIndex = _shortTerm.FindIndex(r => r.SameKey(record));
        if (shortIndex >= 0)
        {
            // opakování stejného klíče = záznam se posílí a přesune do dlouhodobé paměti (pracovní pravidlo)
            var reinforced = Reinforce(_shortTerm[shortIndex], record);
            _shortTerm.RemoveAt(shortIndex);
            AddLongTerm(reinforced);
            return;
        }

        if (record.Strength >= Species.LongTermPromotionStrength)
        {
            AddLongTerm(record);
            return;
        }

        AddShortTerm(record);
    }

    /// <inheritdoc />
    public void Update(long tick) => AdvanceTo(tick);

    /// <inheritdoc />
    public IReadOnlyList<MemoryRecord> Recall(string kind, string? subjectId = null, string? sourceEntityId = null)
    {
        ValidateKind(kind);
        var result = new List<MemoryRecord>();
        foreach (var record in _longTerm)
            if (record.Matches(kind, subjectId, sourceEntityId)) result.Add(record);
        foreach (var record in _shortTerm)
            if (record.Matches(kind, subjectId, sourceEntityId)) result.Add(record);
        return result;
    }

    /// <inheritdoc />
    public MemoryRecord? GetStrongest(string kind, string? subjectId = null, string? sourceEntityId = null)
    {
        ValidateKind(kind);
        MemoryRecord? best = null;
        foreach (var record in _longTerm.Concat(_shortTerm))
        {
            if (!record.Matches(kind, subjectId, sourceEntityId)) continue;
            if (best is null || record.Strength > best.Strength) best = record;
        }
        return best;
    }

    /// <inheritdoc />
    public MemoryRecord? FindPlace(string kind, string placeId)
    {
        if (!MemoryKindCatalog.IsPlaceKind(kind))
            throw new ArgumentException($"Druh „{kind}“ není paměť místa.", nameof(kind));
        if (string.IsNullOrEmpty(placeId)) throw new ArgumentException("Id místa nesmí být prázdné.", nameof(placeId));
        return GetStrongest(kind, placeId);
    }

    /// <inheritdoc />
    public LearnedResponse LearnResponse(long tick, string stimulusId, string activityId)
    {
        AdvanceTo(tick);
        var index = _learnedResponses.FindIndex(r => string.Equals(r.StimulusId, stimulusId, StringComparison.Ordinal));
        LearnedResponse response;
        if (index >= 0 && string.Equals(_learnedResponses[index].ActivityId, activityId, StringComparison.Ordinal))
        {
            var existing = _learnedResponses[index];
            response = new LearnedResponse(stimulusId, activityId, existing.Repetitions + 1, RepetitionsForFullStrength, tick);
            _learnedResponses[index] = response;
        }
        else
        {
            response = new LearnedResponse(stimulusId, activityId, 1, RepetitionsForFullStrength, tick);
            if (index >= 0) _learnedResponses[index] = response;
            else _learnedResponses.Add(response);
        }
        return response;
    }

    /// <inheritdoc />
    public LearnedResponse? GetLearnedResponse(string stimulusId)
    {
        if (string.IsNullOrEmpty(stimulusId)) throw new ArgumentException("Podnět nesmí být prázdný.", nameof(stimulusId));
        return _learnedResponses.Find(r => string.Equals(r.StimulusId, stimulusId, StringComparison.Ordinal));
    }

    /// <inheritdoc />
    public AcquiredTraitDelta AddTraitDelta(long tick, string traitId, double delta, string? sourceKind = null)
    {
        AdvanceTo(tick);
        var entry = new AcquiredTraitDelta(traitId, delta, tick, sourceKind);
        _traitDeltas.Add(entry);
        return entry;
    }

    /// <inheritdoc />
    public double GetTraitDelta(string traitId)
    {
        if (!MemoryKindCatalog.IsValidId(traitId))
            throw new ArgumentException($"Neplatný rys „{traitId}“.", nameof(traitId));
        var sum = 0.0;
        foreach (var entry in _traitDeltas)
            if (string.Equals(entry.TraitId, traitId, StringComparison.Ordinal)) sum += entry.Delta;
        return sum;
    }

    void AdvanceTo(long tick)
    {
        if (tick < _lastUpdateTick) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        if (tick == _lastUpdateTick) return;
        var gameHours = (tick - _lastUpdateTick) / (double)ModuleCadence.TicksPerGameHour;
        Decay(_shortTerm, gameHours, Species.ShortTermDecayPerGameHour);
        Decay(_longTerm, gameHours, Species.LongTermDecayPerGameHour);
        _lastUpdateTick = tick;
    }

    void Decay(List<MemoryRecord> records, double gameHours, double decayPerGameHour)
    {
        if (gameHours <= 0) return;
        for (var i = records.Count - 1; i >= 0; i--)
        {
            var strength = MemoryRules.GetDecayedStrength(Species, records[i], gameHours, decayPerGameHour);
            if (strength < Species.ForgettingThreshold) records.RemoveAt(i);
            else if (strength != records[i].Strength) records[i] = records[i].WithStrength(strength);
        }
    }

    static MemoryRecord Reinforce(MemoryRecord existing, MemoryRecord fresh)
    {
        var strength = Math.Clamp(Math.Max(existing.Strength, fresh.Strength) + RepetitionStrengthBonus, 0, 100);
        return MemoryRecord.Merge(existing, fresh, strength);
    }

    void AddShortTerm(MemoryRecord record)
    {
        while (_shortTerm.Count >= ShortTermCapacity) _shortTerm.RemoveAt(0);   // buffer pevné kapacity: vyhodí nejstarší
        _shortTerm.Add(record);
    }

    void AddLongTerm(MemoryRecord record)
    {
        while (_longTerm.Count >= LongTermCapacity)
        {
            var weakest = 0;
            for (var i = 1; i < _longTerm.Count; i++)
                if (_longTerm[i].Strength < _longTerm[weakest].Strength) weakest = i;
            _longTerm.RemoveAt(weakest);
        }
        _longTerm.Add(record);
    }

    static void ValidateKind(string kind)
    {
        if (!MemoryKindCatalog.IsValidId(kind))
            throw new ArgumentException($"Neplatný druh vzpomínky „{kind}“.", nameof(kind));
    }
}
