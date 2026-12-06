namespace Willage.Organism.Identity;

/// <summary>Nebezpečnost druhu (Resources: <c>velmi_nizka</c> … <c>vysoka</c>). Konečné hodnoty čekají na potvrzení; mezistupně se sjednotí s Resources.</summary>
public enum DangerLevel
{
    /// <summary>Nenastaveno (<c>default</c>); definice druhu s touto hodnotou je neplatná.</summary>
    None = 0,
    /// <summary>Velmi nízká.</summary>
    VeryLow,
    /// <summary>Nízká.</summary>
    Low,
    /// <summary>Střední.</summary>
    Medium,
    /// <summary>Vysoká.</summary>
    High,
}

/// <summary>Vzácnost výskytu druhu (běžný × vzácný). Škála čeká na potvrzení; zatím tři stupně z testovacích dat.</summary>
public enum SpeciesRarity
{
    /// <summary>Nenastaveno (<c>default</c>); definice druhu s touto hodnotou je neplatná.</summary>
    None = 0,
    /// <summary>Běžný.</summary>
    Common,
    /// <summary>Méně častý.</summary>
    Uncommon,
    /// <summary>Vzácný.</summary>
    Rare,
}
