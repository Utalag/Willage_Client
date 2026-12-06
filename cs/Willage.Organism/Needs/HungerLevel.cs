namespace Willage.Organism.Needs;

/// <summary>Štítek pásma hladu (0–100); důsledek v M03 jen u <see cref="Critical"/>.</summary>
public enum HungerLevel
{
    /// <summary>0–10.</summary>
    Satiated,
    /// <summary>11–30.</summary>
    SlightlyHungry,
    /// <summary>31–50.</summary>
    Hungry,
    /// <summary>51–70.</summary>
    VeryHungry,
    /// <summary>71–90.</summary>
    Starving,
    /// <summary>91–100.</summary>
    Critical,
}
