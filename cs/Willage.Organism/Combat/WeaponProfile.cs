namespace Willage.Organism.Combat;

/// <summary>
/// Zbraň nebo přirozená zbraň se stejnými poli (docs M11, „Zbraň nebo přirozená zbraň“).
/// Tabulku zbraní dodá Zbraně zvlášť; zvíře použije stejná pole u tesáků, drápů nebo kopyt.
/// </summary>
public sealed record WeaponProfile
{
    /// <summary>Id zbraně (snake_case, např. <c>tesaky</c>).</summary>
    public string Id { get; }
    /// <summary>Útočné číslo zbraně (<c>WeaponAttackNumber</c>).</summary>
    public int AttackNumber { get; }
    /// <summary>Útočnost zbraně (<c>WeaponOffense</c>).</summary>
    public int Offense { get; }
    /// <summary>Obranné číslo zbraně (<c>WeaponDefenseNumber</c>).</summary>
    public int DefenseNumber { get; }
    /// <summary>U zvířete část těla (<c>tesaky</c>, <c>drapy</c>, <c>kopyta</c>); null u vyrobené zbraně.</summary>
    public string? NaturalWeaponPartId { get; }

    /// <summary>Je to přirozená zbraň (část těla)?</summary>
    public bool IsNatural => NaturalWeaponPartId is not null;

    /// <summary>Vytvoří zbraň; Id nesmí být prázdné.</summary>
    /// <param name="id">Id zbraně.</param>
    /// <param name="attackNumber">Útočné číslo zbraně.</param>
    /// <param name="offense">Útočnost zbraně.</param>
    /// <param name="defenseNumber">Obranné číslo zbraně.</param>
    /// <param name="naturalWeaponPartId">Část těla u přirozené zbraně; null u vyrobené.</param>
    /// <exception cref="ArgumentException">Id je prázdné nebo obsahuje jen mezery.</exception>
    public WeaponProfile(string id, int attackNumber, int offense, int defenseNumber, string? naturalWeaponPartId = null)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Id zbraně nesmí být prázdné.", nameof(id));
        Id = id;
        AttackNumber = attackNumber;
        Offense = offense;
        DefenseNumber = defenseNumber;
        NaturalWeaponPartId = naturalWeaponPartId;
    }
}
