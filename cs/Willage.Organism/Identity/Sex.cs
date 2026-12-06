namespace Willage.Organism.Identity;

/// <summary>
/// Pohlaví jedince (odsouhlaseno Janem 2026-12-06, dávka M02). Jan psal „bez pohlaví“ = <see cref="Asexual"/>.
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
