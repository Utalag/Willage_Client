namespace Willage.Organism.Perception;

/// <summary>Vnímaná entita (podoba souseda ze simulace).</summary>
/// <param name="EntityId">Id entity.</param>
/// <param name="Strength">Síla podnětu 0–1 (nejsilnější smysl).</param>
/// <param name="Relation">Vztah podle seznamů.</param>
public readonly record struct PerceivedEntity(string EntityId, double Strength, RelationKind Relation);