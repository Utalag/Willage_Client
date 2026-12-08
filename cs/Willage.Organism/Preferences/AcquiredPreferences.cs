namespace Willage.Organism.Preferences;

/// <summary>
/// Získané preference jedince (<c>preference.instance</c>, docs M07: <c>AcquiredPreferences</c>): vznikají zkušeností,
/// nejsou vrozené. Získaná položka může přepsat váhu druhu pro stejný klíč.
/// </summary>
public sealed class AcquiredPreferences
{
    readonly List<PreferenceEntry> _entries = new();

    /// <summary>Získané položky v pořadí, v jakém vznikly.</summary>
    public IReadOnlyList<PreferenceEntry> Entries => _entries;

    /// <summary>Naučí (nebo nahradí) položku se stejným id, doménou, cílem, vlastností a kontextem.</summary>
    /// <param name="entry">Položka vrstvy <see cref="PreferenceSource.Acquired"/>.</param>
    public void Learn(PreferenceEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        if (entry.Source != PreferenceSource.Acquired)
            throw new ArgumentException($"Získaná preference musí být vrstvy Acquired („{entry.PreferenceId}“ je {entry.Source}).", nameof(entry));
        var index = _entries.FindIndex(e => SameKey(e, entry));
        if (index >= 0) _entries[index] = entry;
        else _entries.Add(entry);
    }

    /// <summary>Zapomene položku podle id; vrátí true, pokud nějakou odstranila.</summary>
    /// <param name="preferenceId">Id položky.</param>
    public bool Forget(string preferenceId)
    {
        var removed = _entries.RemoveAll(e => string.Equals(e.PreferenceId, preferenceId, StringComparison.Ordinal));
        return removed > 0;
    }

    static bool SameKey(PreferenceEntry a, PreferenceEntry b)
        => string.Equals(a.PreferenceId, b.PreferenceId, StringComparison.Ordinal)
        && string.Equals(a.Domain, b.Domain, StringComparison.Ordinal)
        && string.Equals(a.TargetId, b.TargetId, StringComparison.Ordinal)
        && string.Equals(a.FeatureId, b.FeatureId, StringComparison.Ordinal)
        && Nullable.Equals(a.Context, b.Context);
}
