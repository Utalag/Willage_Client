namespace Willage.Organism.Combat;

/// <summary>
/// Definice boje druhu (<c>boj.definice</c>): přirozená zbraň, profil zranitelnosti, bojovnost a výchozí kvalita zbroje.
/// </summary>
public sealed class SpeciesCombat
{
    /// <summary>Přirozená zbraň druhu (tesáky, drápy, kopyta, pěsti).</summary>
    public WeaponProfile NaturalWeapon { get; }
    /// <summary>Profil zranitelnosti druhu (kódy A–P s násobiči).</summary>
    public VulnerabilityProfile Vulnerability { get; }
    /// <summary>Bojovnost / sklon k boji (≠ rys osobnosti, ale souvisí). Škála 0–100.</summary>
    public double CombatInclination { get; }
    /// <summary>Výchozí kvalita zbroje druhu; bez zbroje 0 (odečítá se od zranění, není to bonus atributu).</summary>
    public int DefaultArmorQuality { get; }

    /// <summary>Vytvoří definici boje druhu.</summary>
    /// <param name="naturalWeapon">Přirozená zbraň druhu.</param>
    /// <param name="vulnerability">Profil zranitelnosti druhu.</param>
    /// <param name="combatInclination">Bojovnost 0–100.</param>
    /// <param name="defaultArmorQuality">Výchozí kvalita zbroje (≥ 0).</param>
    /// <exception cref="ArgumentOutOfRangeException">Bojovnost mimo 0–100 nebo záporná kvalita zbroje.</exception>
    public SpeciesCombat(WeaponProfile naturalWeapon, VulnerabilityProfile vulnerability, double combatInclination = 0, int defaultArmorQuality = 0)
    {
        ArgumentNullException.ThrowIfNull(naturalWeapon);
        ArgumentNullException.ThrowIfNull(vulnerability);
        if (double.IsNaN(combatInclination) || combatInclination < 0 || combatInclination > 100)
            throw new ArgumentOutOfRangeException(nameof(combatInclination), combatInclination, "Bojovnost musí být v rozsahu 0 až 100.");
        if (defaultArmorQuality < 0)
            throw new ArgumentOutOfRangeException(nameof(defaultArmorQuality), defaultArmorQuality, "Kvalita zbroje nesmí být záporná.");
        NaturalWeapon = naturalWeapon;
        Vulnerability = vulnerability;
        CombatInclination = combatInclination;
        DefaultArmorQuality = defaultArmorQuality;
    }
}
