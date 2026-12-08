namespace Willage.Organism.Activities;

/// <summary>Výsledek prováděné akce (pole <c>Outcome</c> z docs M06).</summary>
public enum ActionOutcome
{
    /// <summary>Žádná akce neproběhla.</summary>
    None = 0,
    /// <summary>Akce právě probíhá.</summary>
    InProgress,
    /// <summary>Akce dokončena (došla, uspokojila potřebu nebo vypršel plánovaný čas).</summary>
    Completed,
    /// <summary>Akce přerušena (např. lov v pauze po neúspěchu).</summary>
    Interrupted,
    /// <summary>Akce selhala (neznámá činnost, vzdání honu).</summary>
    Failed,
    /// <summary>Kořist dostižena (u lovu).</summary>
    Caught,
}

/// <summary>Výsledek vyhodnocení honičky.</summary>
public enum ChaseVerdict
{
    /// <summary>Hon pokračuje.</summary>
    Continue = 0,
    /// <summary>Kořist je dostižena.</summary>
    Caught,
    /// <summary>Lovec hon vzdává.</summary>
    GiveUp,
}
