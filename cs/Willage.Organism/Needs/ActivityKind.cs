namespace Willage.Organism.Needs;

/// <summary>Druh činnosti pro sazby únavy (rozhodnutí v kódu, docs nejmenují).</summary>
public enum ActivityKind
{
    /// <summary>Klid (obnova sprintu, únava z činnosti neroste).</summary>
    Rest,
    /// <summary>Běžná činnost / chůze.</summary>
    Walk,
    /// <summary>Těžká práce.</summary>
    HeavyWork,
    /// <summary>Běh.</summary>
    Run,
    /// <summary>Poklus (stínová únava, krok 2).</summary>
    Trot,
    /// <summary>Psychická práce (stínová únava, krok 2).</summary>
    MentalWork,
}
