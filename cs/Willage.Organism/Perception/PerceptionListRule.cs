namespace Willage.Organism.Perception;

/// <summary>Pravidlo whitelistu nebo blacklistu: id druhu (<c>snake_case</c>), štítek z <c>OrganismTags</c> nebo id instance.</summary>
/// <param name="RuleId">Klíč pravidla (druh, štítek nebo id entity).</param>
public readonly record struct PerceptionListRule(string RuleId);