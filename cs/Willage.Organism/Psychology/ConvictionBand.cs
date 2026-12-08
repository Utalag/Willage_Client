namespace Willage.Organism.Psychology;

/// <summary>Pásmo přesvědčení (docs M10, „ConvictionBand“; hranice ze Spolecne Tvor, t1216).</summary>
public enum ConvictionBand
{
    /// <summary>Zákonně zlý: −100 až −61.</summary>
    LawfulEvil,
    /// <summary>Zmateně zlý: −60 až −21.</summary>
    ChaoticEvil,
    /// <summary>Neutrální: −20 až +20.</summary>
    Neutral,
    /// <summary>Zmateně dobrý: +21 až +60.</summary>
    ChaoticGood,
    /// <summary>Zákonně dobrý: +61 až +100.</summary>
    LawfulGood,
}
