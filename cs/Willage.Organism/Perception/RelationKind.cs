namespace Willage.Organism.Perception;

/// <summary>Vztah pozorovatele k cíli podle seznamů (reakce, ne viditelnost).</summary>
public enum RelationKind
{
    /// <summary>Whitelist — klid, podezření se neplní.</summary>
    Safety,
    /// <summary>Blacklist — zrychlené plnění podezření.</summary>
    Threat,
    /// <summary>Nezařazený — normální plnění.</summary>
    Unlisted,
}