namespace Willage.Organism.Perception;

/// <summary>Fáze pozornosti z prahů podezření (s hysterezí).</summary>
public enum AwarenessPhase
{
    /// <summary>Klid — nízké podezření.</summary>
    Calm,
    /// <summary>Podezření — střední úroveň.</summary>
    Suspicious,
    /// <summary>Zjištěno — vysoké podezření.</summary>
    Detected,
}