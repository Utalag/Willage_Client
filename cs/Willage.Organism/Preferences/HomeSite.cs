namespace Willage.Organism.Preferences;

/// <summary>
/// Domovské místo jedince nebo skupiny (docs M07, <c>HomeSite</c>): kam se jedinec skutečně vrací.
/// Není to vrozená preference druhu — vzniká až u jedince (nebo skupiny).
/// </summary>
/// <param name="Id">Id místa (snake_case).</param>
/// <param name="X">Souřadnice X (m).</param>
/// <param name="Z">Souřadnice Z (m).</param>
/// <param name="Kind">Typ místa z katalogu úkrytů (nora, jeskyně, hnízdo, stáj, louka).</param>
/// <param name="GroupId">Id skupiny, které místo patří; null = jen jedinec.</param>
public sealed record HomeSite
{
    /// <summary>Vytvoří a ověří domovské místo.</summary>
    public HomeSite(string id, double x, double z, string kind, string? groupId = null)
    {
        if (!PreferenceDomainCatalog.IsValidId(id)) throw new ArgumentException($"Neplatné id místa „{id}“.", nameof(id));
        if (!double.IsFinite(x)) throw new ArgumentOutOfRangeException(nameof(x), x, "Souřadnice musí být konečné číslo.");
        if (!double.IsFinite(z)) throw new ArgumentOutOfRangeException(nameof(z), z, "Souřadnice musí být konečné číslo.");
        if (!PreferenceDomainCatalog.IsValidId(kind)) throw new ArgumentException($"Neplatný typ místa „{kind}“.", nameof(kind));
        if (groupId is not null && !PreferenceDomainCatalog.IsValidId(groupId))
            throw new ArgumentException($"Neplatné id skupiny „{groupId}“.", nameof(groupId));
        Id = id;
        X = x;
        Z = z;
        Kind = kind;
        GroupId = groupId;
    }

    /// <summary>Id místa.</summary>
    public string Id { get; }
    /// <summary>Souřadnice X (m).</summary>
    public double X { get; }
    /// <summary>Souřadnice Z (m).</summary>
    public double Z { get; }
    /// <summary>Typ místa.</summary>
    public string Kind { get; }
    /// <summary>Id skupiny, které místo patří; null = jen jedinec.</summary>
    public string? GroupId { get; }
}
