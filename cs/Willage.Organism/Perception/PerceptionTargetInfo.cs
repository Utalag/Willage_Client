namespace Willage.Organism.Perception;

/// <summary>Kontext cíle pro <see cref="IPerception.GetRelation"/> a pravidla seznamů.</summary>
/// <param name="InstanceId">Id instance (prázdné, pokud jen druh).</param>
/// <param name="SpeciesId">Klíč druhu <c>snake_case</c>.</param>
/// <param name="OrganismTags">Štítky druhu z identity.</param>
public readonly record struct PerceptionTargetInfo(string InstanceId, string SpeciesId, IReadOnlyList<string> OrganismTags);