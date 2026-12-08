namespace Willage.Organism.Schedule;

/// <summary>
/// Část dne pro kontext preference a pro hlášení noci modulu potřeb.
/// Hranice jsou PRACOVNÍ HODNOTA – nerozhodnuto Janem (docs M07 čísla oken neuvádějí).
/// </summary>
public enum DayPart
{
    /// <summary>Noc (20:00–4:00).</summary>
    Night,
    /// <summary>Svítání (4:00–6:00).</summary>
    Dawn,
    /// <summary>Den (6:00–18:00).</summary>
    Day,
    /// <summary>Soumrak (18:00–20:00).</summary>
    Dusk,
}
