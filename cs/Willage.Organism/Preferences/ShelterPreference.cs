namespace Willage.Organism.Preferences;

/// <summary>
/// Preference úkrytu (docs M07, <c>ShelterPreference</c>): typ místa a jeho vlastnosti.
/// Stupnice vlastností jsou 0–1; čísla konkrétních druhů jsou data.
/// </summary>
public sealed class ShelterPreference
{
    /// <summary>Typ místa z katalogu (nora, jeskyně, hnízdo, stáj, louka).</summary>
    public string Kind { get; }
    /// <summary>Krytí 0–1.</summary>
    public double Cover { get; }
    /// <summary>Rozhled 0–1.</summary>
    public double View { get; }
    /// <summary>Možnost úniku 0–1.</summary>
    public double Escape { get; }
    /// <summary>Teplota 0–1.</summary>
    public double Temperature { get; }
    /// <summary>Vlhkost 0–1.</summary>
    public double Humidity { get; }
    /// <summary>Blízkost vody 0–1.</summary>
    public double WaterProximity { get; }
    /// <summary>Vyžaduje jedinec úkryt ve skupině?</summary>
    public bool Group { get; }

    /// <summary>Vytvoří a ověří preferenci úkrytu.</summary>
    public ShelterPreference(string kind, double cover = 0.5, double view = 0.5, double escape = 0.5,
        double temperature = 0.5, double humidity = 0.5, double waterProximity = 0.5, bool group = false)
    {
        if (!PreferenceDomainCatalog.IsValidId(kind))
            throw new ArgumentException($"Neplatný typ úkrytu „{kind}“.", nameof(kind));
        Kind = kind;
        Cover = Unit(cover, nameof(cover));
        View = Unit(view, nameof(view));
        Escape = Unit(escape, nameof(escape));
        Temperature = Unit(temperature, nameof(temperature));
        Humidity = Unit(humidity, nameof(humidity));
        WaterProximity = Unit(waterProximity, nameof(waterProximity));
        Group = group;
    }

    static double Unit(double value, string name)
    {
        if (!double.IsFinite(value) || value is < 0 or > 1)
            throw new ArgumentOutOfRangeException(name, value, "Hodnota musí být 0–1.");
        return value;
    }
}
