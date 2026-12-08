namespace Willage.Organism.Preferences;

/// <summary>
/// Společná položka preference (docs M07, <c>PreferenceEntry</c>): co jedinec upřednostňuje, v jaké doméně,
/// s jakou hodnotou a váhou a ve kterém kontextu. Vrstvy druh / genetika / zkušenost mají stejný tvar.
/// </summary>
public sealed class PreferenceEntry
{
    /// <summary>Id položky katalogu preferencí.</summary>
    public string PreferenceId { get; }
    /// <summary>Doména z <see cref="PreferenceDomainCatalog"/> (nebo vlastní id druhu).</summary>
    public string Domain { get; }
    /// <summary>Konkrétní položka (jablko, nora); null = libovolná v doméně.</summary>
    public string? TargetId { get; }
    /// <summary>Vlastnost cíle (čerstvé, kryté); null = libovolná.</summary>
    public string? FeatureId { get; }
    /// <summary>Hodnota preference −100…+100.</summary>
    public double PreferenceValue { get; }
    /// <summary>Důležitost (váha) položky, ≥ 0.</summary>
    public double Weight { get; }
    /// <summary>Kdy položka platí; null = vždy.</summary>
    public PreferenceContext? Context { get; }
    /// <summary>Vrstva, ze které položka pochází.</summary>
    public PreferenceSource Source { get; }
    /// <summary>Síla naučené preference 0–1 (u vrozených se nepoužívá, ale drží se).</summary>
    public double Confidence { get; }

    /// <summary>Vytvoří a ověří položku preference.</summary>
    public PreferenceEntry(
        string preferenceId,
        string domain,
        double preferenceValue,
        double weight = 1.0,
        PreferenceSource source = PreferenceSource.Innate,
        string? targetId = null,
        string? featureId = null,
        PreferenceContext? context = null,
        double confidence = 1.0)
    {
        if (!PreferenceDomainCatalog.IsValidId(preferenceId))
            throw new ArgumentException($"Neplatné id preference „{preferenceId}“.", nameof(preferenceId));
        if (!PreferenceDomainCatalog.IsValidId(domain))
            throw new ArgumentException($"Neplatná doména preference „{domain}“.", nameof(domain));
        if (targetId is not null && !PreferenceDomainCatalog.IsValidId(targetId))
            throw new ArgumentException($"Neplatné id cíle „{targetId}“.", nameof(targetId));
        if (featureId is not null && !PreferenceDomainCatalog.IsValidId(featureId))
            throw new ArgumentException($"Neplatné id vlastnosti „{featureId}“.", nameof(featureId));
        if (!double.IsFinite(preferenceValue) || preferenceValue is < -100 or > 100)
            throw new ArgumentOutOfRangeException(nameof(preferenceValue), preferenceValue, "Hodnota preference musí být −100 až +100.");
        if (!double.IsFinite(weight) || weight < 0)
            throw new ArgumentOutOfRangeException(nameof(weight), weight, "Váha musí být konečné číslo ≥ 0.");
        if (!Enum.IsDefined(source)) throw new ArgumentOutOfRangeException(nameof(source), source, "Neznámá vrstva preference.");
        if (!double.IsFinite(confidence) || confidence is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(confidence), confidence, "Síla naučené preference musí být 0–1.");
        PreferenceId = preferenceId;
        Domain = domain;
        TargetId = targetId;
        FeatureId = featureId;
        PreferenceValue = preferenceValue;
        Weight = weight;
        Context = context;
        Source = source;
        Confidence = confidence;
    }

    /// <summary>Platí položka pro daný dotaz (doména, cíl, vlastnost, kontext)?</summary>
    /// <param name="domain">Doména dotazu.</param>
    /// <param name="targetId">Cíl dotazu; null = libovolný.</param>
    /// <param name="featureId">Vlastnost dotazu; null = libovolná.</param>
    /// <param name="context">Kontext dotazu.</param>
    public bool Matches(string domain, string? targetId, string? featureId, PreferenceContext context)
    {
        if (!string.Equals(Domain, domain, StringComparison.Ordinal)) return false;
        if (TargetId is not null && !string.Equals(TargetId, targetId, StringComparison.Ordinal)) return false;
        if (FeatureId is not null && !string.Equals(FeatureId, featureId, StringComparison.Ordinal)) return false;
        return Context is null || Context.Value.Matches(context);
    }
}
