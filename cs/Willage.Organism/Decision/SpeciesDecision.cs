namespace Willage.Organism.Decision;

/// <summary>
/// Definice rozhodování druhu (<c>rozhodovani.definice</c>): <c>InstinctProfile</c> (váhy instinktů), seznam činností
/// a parametry priority. Vzorec priority je odsouhlasený (t1270u): síla potřeby (lineární 0–1) × hodnota cíle ×
/// hyperbolický faktor vzdálenosti <c>1 / (1 + d / d½)</c>.
/// </summary>
public sealed class SpeciesDecision
{
    /// <summary>Poloviční vzdálenost <c>d½</c> druhu (m) ve faktoru vzdálenosti.</summary>
    public double HalfDistanceM { get; }
    /// <summary>Seznam činností druhu.</summary>
    public IReadOnlyList<ActivityDefinition> Activities { get; }
    /// <summary>Váhy instinktů (<c>InstinctProfile</c>).</summary>
    public IReadOnlyDictionary<string, double> InstinctWeights { get; }
    /// <summary>Minimální doba závazku v ticích. PRACOVNÍ HODNOTA – nerozhodnuto Janem (docs: <c>CommitmentStrength</c> je návrh).</summary>
    public int CommitmentTicks { get; }
    /// <summary>Spodní hranice síly potřeby u reakce na hrozbu. PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public double ThreatUrgencyFloor { get; }
    /// <summary>Váha instinktu, který není v profilu. PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public double DefaultInstinctWeight { get; }

    readonly Dictionary<string, ActivityDefinition> _byId;

    /// <summary>Vytvoří a ověří definici rozhodování druhu.</summary>
    public SpeciesDecision(
        double halfDistanceM,
        IReadOnlyList<ActivityDefinition> activities,
        IReadOnlyDictionary<string, double>? instinctWeights = null,
        int commitmentTicks = 0,
        double threatUrgencyFloor = 0.5,
        double defaultInstinctWeight = 1.0)
    {
        if (!double.IsFinite(halfDistanceM) || halfDistanceM <= 0)
            throw new ArgumentOutOfRangeException(nameof(halfDistanceM), halfDistanceM, "Poloviční vzdálenost musí být konečné číslo > 0.");
        ArgumentNullException.ThrowIfNull(activities);
        if (activities.Count == 0) throw new ArgumentException("Seznam činností nesmí být prázdný.", nameof(activities));
        if (commitmentTicks < 0) throw new ArgumentOutOfRangeException(nameof(commitmentTicks), commitmentTicks, "Doba závazku musí být ≥ 0.");
        if (!double.IsFinite(threatUrgencyFloor) || threatUrgencyFloor is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(threatUrgencyFloor), threatUrgencyFloor, "Hranice musí být 0–1.");
        if (!double.IsFinite(defaultInstinctWeight) || defaultInstinctWeight <= 0)
            throw new ArgumentOutOfRangeException(nameof(defaultInstinctWeight), defaultInstinctWeight, "Váha musí být konečné číslo > 0.");

        _byId = new Dictionary<string, ActivityDefinition>(StringComparer.Ordinal);
        foreach (var activity in activities)
        {
            ArgumentNullException.ThrowIfNull(activity);
            if (_byId.ContainsKey(activity.Id)) throw new ArgumentException($"Duplicitní činnost „{activity.Id}“ v seznamu druhu.", nameof(activities));
            _byId[activity.Id] = activity;
        }

        var weights = new Dictionary<string, double>(StringComparer.Ordinal);
        if (instinctWeights is not null)
            foreach (var (key, weight) in instinctWeights)
            {
                if (!InstinctCatalog.IsValidId(key)) throw new ArgumentException($"Neplatné id instinktu „{key}“.", nameof(instinctWeights));
                if (!double.IsFinite(weight) || weight <= 0) throw new ArgumentOutOfRangeException(nameof(instinctWeights), weight, "Váha instinktu musí být konečné číslo > 0.");
                weights[key] = weight;
            }

        HalfDistanceM = halfDistanceM;
        Activities = activities.ToList().AsReadOnly();
        InstinctWeights = weights;
        CommitmentTicks = commitmentTicks;
        ThreatUrgencyFloor = threatUrgencyFloor;
        DefaultInstinctWeight = defaultInstinctWeight;
    }

    /// <summary>Činnost druhu podle id; null, pokud ji druh nemá.</summary>
    /// <param name="id">Id činnosti.</param>
    public ActivityDefinition? Find(string id) => _byId.TryGetValue(id, out var activity) ? activity : null;

    /// <summary>Váha instinktu; chybějící instinkt dostane <see cref="DefaultInstinctWeight"/>, prázdné id váhu 1.</summary>
    /// <param name="instinct">Id instinktu.</param>
    public double GetInstinctWeight(string instinct)
    {
        if (string.IsNullOrEmpty(instinct)) return 1.0;
        return InstinctWeights.TryGetValue(instinct, out var weight) ? weight : DefaultInstinctWeight;
    }
}
