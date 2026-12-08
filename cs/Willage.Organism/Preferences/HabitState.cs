namespace Willage.Organism.Preferences;

/// <summary>
/// Návyky jedince (docs M07, <c>HabitState</c>): opakovaný denní sled, stravovací, spací, vyměšovací a sociální návyky.
/// Návyk vzniká opakováním; síla roste podle <see cref="SpeciesPreferences.HabitRepetitionsForFullStrength"/>.
/// </summary>
public sealed class HabitState
{
    readonly List<HabitEntry> _entries = new();

    /// <summary>Návyky v pořadí, v jakém vznikly.</summary>
    public IReadOnlyList<HabitEntry> Entries => _entries;

    /// <summary>Zaznamená opakování návyku; stejný návyk (druh, místo, okno) se posílí, jinak vznikne nový.</summary>
    /// <param name="kind">Druh návyku.</param>
    /// <param name="homeSiteId">Domovské místo.</param>
    /// <param name="startHour">Začátek okna.</param>
    /// <param name="endHour">Konec okna.</param>
    /// <param name="repetitionsForFullStrength">Počet opakování pro plnou sílu.</param>
    public HabitEntry Record(string kind, string? homeSiteId = null, double? startHour = null, double? endHour = null,
        int repetitionsForFullStrength = 5)
    {
        var full = Math.Max(1, repetitionsForFullStrength);
        var candidate = new HabitEntry(kind, homeSiteId, startHour, endHour);
        var index = _entries.FindIndex(e => e.IsSameAs(candidate));
        if (index < 0)
        {
            var created = new HabitEntry(kind, homeSiteId, startHour, endHour, 1, Math.Min(1.0, 1.0 / full));
            _entries.Add(created);
            return created;
        }
        var reinforced = _entries[index].Reinforced(full);
        _entries[index] = reinforced;
        return reinforced;
    }

    /// <summary>Nejsilnější návyk daného druhu; null, pokud žádný není.</summary>
    /// <param name="kind">Druh návyku.</param>
    public HabitEntry? Get(string kind)
    {
        HabitEntry? best = null;
        foreach (var entry in _entries)
            if (string.Equals(entry.Kind, kind, StringComparison.Ordinal) && (best is null || entry.Strength > best.Strength))
                best = entry;
        return best;
    }
}
