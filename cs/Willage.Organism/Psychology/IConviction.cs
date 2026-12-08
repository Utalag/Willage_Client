namespace Willage.Organism.Psychology;

/// <summary>
/// Veřejné rozhraní modulu <c>presvedceni</c> (M10): přesvědčení jedince −100…+100 a jeho dopočítané pásmo.
/// </summary>
public interface IConviction : IOrganismModule
{
    /// <summary>Definice přesvědčení druhu.</summary>
    SpeciesConviction Species { get; }
    /// <summary>Přesvědčení jedince −100…+100.</summary>
    double Value { get; }
    /// <summary>Dopočítané pásmo přesvědčení.</summary>
    ConvictionBand Band { get; }
    /// <summary>Tik poslední změny.</summary>
    long LastUpdateTick { get; }

    /// <summary>Posune přesvědčení o zadanou hodnotu (ořez na −100…+100).</summary>
    /// <param name="tick">Tik změny.</param>
    /// <param name="delta">Změna přesvědčení.</param>
    void Shift(long tick, double delta);

    /// <summary>Nastaví přesvědčení (ořez na −100…+100).</summary>
    /// <param name="tick">Tik změny.</param>
    /// <param name="value">Nové přesvědčení.</param>
    void SetValue(long tick, double value);
}
