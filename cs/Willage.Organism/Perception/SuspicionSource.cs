namespace Willage.Organism.Perception;

/// <summary>Nejsilnější nedávný podnět podezření.</summary>
/// <param name="SourceId">Id entity nebo jiný identifikátor zdroje.</param>
/// <param name="Sense">Smysl podnětu.</param>
public readonly record struct SuspicionSource(string SourceId, SenseKind Sense);