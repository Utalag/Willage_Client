namespace Willage.Organism.Preferences;

/// <summary>Vrstva, ze které položka preference pochází (docs M07: druh / genetika / zkušenost).</summary>
public enum PreferenceSource
{
    /// <summary>Vrozená preference druhu.</summary>
    Innate,
    /// <summary>Individuální korekce z genetiky.</summary>
    Genetic,
    /// <summary>Získaná zkušeností jedince.</summary>
    Acquired,
}
