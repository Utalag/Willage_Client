namespace Willage.Organism.Needs;

/// <summary>Štítek pásma žízně (0–100); důsledek v M03 jen u <see cref="Critical"/>.</summary>
public enum ThirstLevel
{
    /// <summary>0–10.</summary>
    Hydrated,
    /// <summary>11–30.</summary>
    SlightlyThirsty,
    /// <summary>31–50.</summary>
    Thirsty,
    /// <summary>51–70.</summary>
    VeryThirsty,
    /// <summary>71–90.</summary>
    Dehydrated,
    /// <summary>91–100.</summary>
    Critical,
}
