namespace Willage.Organism.Identity;

/// <summary>
/// Pohlaví jedince. <b>Pracovní enum</b> (Jan, 2026-12-06): hodnoty se doladí později, proto na konkrétní hodnoty
/// nespoléhej mimo M01 a nic neukládej jako číslo.
/// </summary>
public enum Sex
{
    /// <summary>Nezjištěno (výchozí hodnota).</summary>
    Unknown = 0,
    /// <summary>Samec.</summary>
    Male,
    /// <summary>Samice.</summary>
    Female,
    /// <summary>Hermafrodit.</summary>
    Hermaphrodite,
    /// <summary>Bez pohlaví / nepohlavní jedinec (např. sliz).</summary>
    Asexual,
}
