using Willage.Organism.Decision;

namespace Willage.Organism.Activities;

/// <summary>
/// Veřejné rozhraní modulu <c>cinnosti</c> (M06): provádění zvoleného záměru.
/// V řezu 1 modul drží vazbu na rozhodovani a deklaraci; krok workflow
/// (StepActivity) a klíče provádění činností patří řezu 3 a 4, provádění
/// se v řezu 1 nepředstírá.
/// </summary>
public interface IActivities : IOrganismModule
{
    /// <summary>Rozhodování téhož jedince (povinná závislost rozhodovani).</summary>
    IDecision Decision { get; }
}
