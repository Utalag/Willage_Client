namespace Willage.Organism.Attributes;

/// <summary>
/// Veřejné rozhraní modulu <c>atributy</c> (M02): základní hodnoty a bonus z tabulky.
/// Povinný pro každou entitu. Postih z únavy řeší fasáda, ne tento modul.
/// </summary>
public interface IAttributes : IOrganismModule
{
    /// <summary>Atributy druhu (definice); sdílený neměnný objekt.</summary>
    SpeciesAttributes Species { get; }
    /// <summary>Sada atributů jedince (stejná jako u druhu).</summary>
    AttributeSet Set { get; }
    /// <summary>Základní stupeň atributu, který jedinec má.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Atribut není v sadě druhu.</exception>
    int GetBaseline(AttributeId id);
    /// <summary>Bonus atributu z tabulky (nepočítá únavu).</summary>
    /// <exception cref="ArgumentOutOfRangeException">Atribut není v sadě druhu.</exception>
    int GetBonus(AttributeId id);
    /// <summary>Vytrvalost jedince (pole druhu nebo základní odolnost).</summary>
    int GetEndurance();
}