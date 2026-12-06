namespace Willage.Organism.Perception;

/// <summary>Činnost pro násobiče výstupů vnímání (mapování z M05 dělá volající, ne tento modul).</summary>
public enum PerceptionActivity
{
    /// <summary>Stání.</summary>
    Standing,
    /// <summary>Plížení.</summary>
    Sneaking,
    /// <summary>Chůze (klidová hodnota výstupu zvuku).</summary>
    Walking,
    /// <summary>Poklus.</summary>
    Trotting,
    /// <summary>Běh.</summary>
    Running,
    /// <summary>Sprint.</summary>
    Sprinting,
}