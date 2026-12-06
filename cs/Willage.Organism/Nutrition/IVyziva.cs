using Willage.Organism.Needs;

namespace Willage.Organism.Nutrition;

/// <summary>Veřejné rozhraní modulu <c>vyziva</c> (M03): příjem jídla a pití.</summary>
public interface IVyziva : IOrganismModule
{
    /// <summary>Definice výživy druhu.</summary>
    SpeciesNutrition Species { get; }
    /// <summary>Potřeby téhož jedince.</summary>
    IPotreby Needs { get; }
    /// <summary>Příjem potravy (sníží hlad a případně žízeň z vody v jídle).</summary>
    void Eat(long tick, double energyKJPer100g, double massKg, double waterFraction = 0);
    /// <summary>Pití (sníží žízeň).</summary>
    void Drink(long tick, double volumeMl);
}
