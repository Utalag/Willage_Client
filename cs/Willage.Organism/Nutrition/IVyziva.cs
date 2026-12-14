using Willage.Organism.Needs;

namespace Willage.Organism.Nutrition;

/// <summary>Veřejné rozhraní modulu <c>vyziva</c> (M03): žaludek, zásobník a příjem.</summary>
public interface IVyziva : IOrganismModule
{
    /// <summary>Definice výživy druhu.</summary>
    SpeciesNutrition Species { get; }
    /// <summary>Potřeby téhož jedince.</summary>
    IPotreby Needs { get; }
    /// <summary>Reference deficitu rezervy Bref.</summary>
    double EnergyStoreReferenceKJ { get; }
    /// <summary>Startovací rezerva E · d.</summary>
    double EnergyStoreStartKJ { get; }
    /// <summary>Body žaludku na kg potravy o energii <paramref name="energyKJPer100g"/>.</summary>
    double HungerPointsPerKg(double energyKJPer100g);
    /// <summary>Hlad v bodě tiku (signál z žaludku a zásobníku).</summary>
    double Hunger(long tick);
    /// <summary>Obsah žaludku jako body 0 až 50.</summary>
    double StomachPoints(long tick);
    /// <summary>Volné místo v žaludku v bodech 0 až 50.</summary>
    double StomachFreePoints(long tick);
    /// <summary>Obsah žaludku S v kJ.</summary>
    double StomachKJ(long tick);
    /// <summary>Zásobník energie B v kJ.</summary>
    double EnergyStoreKJ(long tick);
    /// <summary>Podíl rezervy B / Bref (R5-48).</summary>
    double EnergyStoreFraction(long tick);
    /// <summary>Hladovění: prázdný žaludek i zásobník.</summary>
    bool IsStarving(long tick);
    /// <summary>Rezerva klesá oproti vzorku před 24 h (R5-48).</summary>
    bool IsReserveDeclining(long tick);
    /// <summary>Příjem potravy do žaludku; vrátí přijatou energii v kJ.</summary>
    double Eat(long tick, double energyKJPer100g, double massKg, double waterFraction = 0);
    /// <summary>Pití (sníží žízeň).</summary>
    void Drink(long tick, double volumeMl);
}