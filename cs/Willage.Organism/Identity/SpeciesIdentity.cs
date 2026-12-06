namespace Willage.Organism.Identity;

/// <summary>
/// Identita druhu (definice, sdílená a neměnná): právě šestice polí schválená pro M01 (Jan, 2026-12-06).
/// Klíč druhu <c>SpeciesId</c> není tady, patří <see cref="OrganismDefinition"/>. Neplatná hodnota hodí výjimku už při vytvoření.
/// </summary>
public sealed class SpeciesIdentity
{
    /// <summary>Nejnižší potravní hladina (rostlinožravci a nižší); škála 1–4 odsouhlasena 2026-12-06.</summary>
    public const int MinTrophicLevel = 1;
    /// <summary>Nejvyšší potravní hladina; škála 1–4 odsouhlasena 2026-12-06.</summary>
    public const int MaxTrophicLevel = 4;

    /// <summary>Zobrazované jméno druhu (neprázdné).</summary>
    public string Name { get; }
    /// <summary>Herní štítky druhu (<c>OrganismTags</c>), bez duplicit, v pořadí zadání; každý ve tvaru Id (snake_case). Katalog štítků zatím není, platí jen tvar. Kolekce je jen ke čtení (nejde přetypovat na <c>string[]</c> a měnit).</summary>
    public IReadOnlyList<string> OrganismTags { get; }
    /// <summary>Nebezpečnost druhu.</summary>
    public DangerLevel Danger { get; }
    /// <summary>Typická délka života druhu ve dnech (kladná, konečná). Rok = 365 dní; herní kalendář může být jiný.</summary>
    public double LifespanDays { get; }
    /// <summary>Vzácnost výskytu druhu.</summary>
    public SpeciesRarity Rarity { get; }
    /// <summary>Potravní hladina, celé číslo <see cref="MinTrophicLevel"/> až <see cref="MaxTrophicLevel"/>.</summary>
    public int TrophicLevel { get; }

    /// <summary>Vytvoří a ověří identitu druhu.</summary>
    /// <param name="name">Zobrazované jméno druhu.</param>
    /// <param name="organismTags">Herní štítky (smí být prázdné).</param>
    /// <param name="danger">Nebezpečnost; <see cref="DangerLevel.None"/> je neplatná.</param>
    /// <param name="lifespanDays">Délka života ve dnech, &gt; 0.</param>
    /// <param name="rarity">Vzácnost; <see cref="SpeciesRarity.None"/> je neplatná.</param>
    /// <param name="trophicLevel">Potravní hladina 1–4.</param>
    /// <exception cref="ArgumentException">Prázdné jméno, neplatný nebo duplicitní štítek.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Hodnota mimo povolený rozsah.</exception>
    public SpeciesIdentity(string name, IEnumerable<string> organismTags, DangerLevel danger, double lifespanDays, SpeciesRarity rarity, int trophicLevel)
    {
        ArgumentNullException.ThrowIfNull(organismTags);
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Název druhu nesmí být prázdný.", nameof(name));
        var tags = organismTags.ToArray();
        foreach (var tag in tags)
            if (!ModuleGraph.IsValidId(tag)) throw new ArgumentException($"Neplatný štítek „{tag}“ (povoleno: malá písmena a–z, číslice a „_“, začíná písmenem).", nameof(organismTags));
        var duplicate = tags.GroupBy(t => t, StringComparer.Ordinal).FirstOrDefault(g => g.Count() > 1);
        if (duplicate != null) throw new ArgumentException($"Štítek „{duplicate.Key}“ je v druhu dvakrát.", nameof(organismTags));
        if (danger is < DangerLevel.VeryLow or > DangerLevel.High) throw new ArgumentOutOfRangeException(nameof(danger), danger, "Nebezpečnost musí být VeryLow až High.");
        if (!double.IsFinite(lifespanDays) || lifespanDays <= 0) throw new ArgumentOutOfRangeException(nameof(lifespanDays), lifespanDays, "Délka života musí být kladné konečné číslo (dny).");
        if (rarity is < SpeciesRarity.Common or > SpeciesRarity.Rare) throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Vzácnost musí být Common až Rare.");
        if (trophicLevel is < MinTrophicLevel or > MaxTrophicLevel) throw new ArgumentOutOfRangeException(nameof(trophicLevel), trophicLevel, $"Potravní hladina musí být {MinTrophicLevel}–{MaxTrophicLevel}.");

        Name = name;
        OrganismTags = Array.AsReadOnly(tags);
        Danger = danger;
        LifespanDays = lifespanDays;
        Rarity = rarity;
        TrophicLevel = trophicLevel;
    }

    /// <summary>Má druh štítek? Porovnává přesně (malá písmena, snake_case); neznámý štítek vrací <see langword="false"/>.</summary>
    /// <param name="tag">Id štítku, např. <c>dravec</c>.</param>
    public bool HasTag(string tag)
    {
        ArgumentNullException.ThrowIfNull(tag);
        return OrganismTags.Contains(tag, StringComparer.Ordinal);
    }
}
