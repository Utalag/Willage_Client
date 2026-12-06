namespace Willage.Organism.Perception;

/// <summary>Položka seznamu zájmu (prioritu nepočítá M04).</summary>
/// <param name="TargetId">Id cíle.</param>
/// <param name="Priority">Priorita (ukládá volající, M06 počítá později).</param>
/// <param name="IsActive">Je položka aktivní.</param>
public readonly record struct InterestEntry(string TargetId, double Priority, bool IsActive);