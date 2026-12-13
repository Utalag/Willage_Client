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
    /// <summary>Běh (30 bodů únavy za herní hodinu = 0,5 bodu za reálnou s).</summary>
    Run,
    /// <summary>Poklus (stínová únava, krok 2).</summary>
    Trot,
    /// <summary>Psychická práce (stínová únava, krok 2).</summary>
    MentalWork,
    /// <summary>Sprint (plná rychlost, 60 bodů únavy za herní hodinu = 1,0 bod za reálnou s). Přidán na konec enumu, číselné hodnoty ostatních činností se nemění.</summary>
    Sprint,
}
