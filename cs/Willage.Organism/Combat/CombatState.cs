namespace Willage.Organism.Combat;

/// <summary>Stav souboje jedince (<c>boj.instance</c>, „stav souboje“).</summary>
public enum CombatState
{
    /// <summary>Mimo boj.</summary>
    Idle = 0,
    /// <summary>V souboji (kola boje běží).</summary>
    Engaged = 1,
    /// <summary>Z boje ustoupil (útěk, vzdání se) a souboj pro něj skončil.</summary>
    Withdrawn = 2,
}
