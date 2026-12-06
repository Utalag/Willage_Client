namespace Willage.Organism.Perception;

/// <summary>Násobiče výstupů podle činnosti (odsouhlasená společná tabulka; data druhu ji může později přepsat).</summary>
public readonly record struct PerceptionActivityMultipliers(double Sound, double Visibility, double Smell);

/// <summary>Společná tabulka násobičů výstupů podle <see cref="PerceptionActivity"/>.</summary>
public static class PerceptionActivityTables
{
    /// <summary>Výchozí odsouhlasené násobiče (v1 pach vždy 1).</summary>
    public static PerceptionActivityMultipliers Get(PerceptionActivity activity) => activity switch
    {
        PerceptionActivity.Standing => new(0.3, 1.0, 1.0),
        PerceptionActivity.Sneaking => new(0.4, 0.5, 1.0),
        PerceptionActivity.Walking => new(1.0, 1.0, 1.0),
        PerceptionActivity.Trotting => new(1.6, 1.1, 1.0),
        PerceptionActivity.Running => new(2.5, 1.3, 1.0),
        PerceptionActivity.Sprinting => new(3.5, 1.5, 1.0),
        _ => throw new ArgumentOutOfRangeException(nameof(activity), activity, "Neznámá činnost vnímání."),
    };
}