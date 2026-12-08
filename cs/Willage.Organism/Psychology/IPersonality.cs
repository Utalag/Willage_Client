using Willage.Organism.Memory;

namespace Willage.Organism.Psychology;

/// <summary>
/// Veřejné rozhraní modulu <c>povaha_rysy</c> (M10): rysy osobnosti jedince. Rys = vrozená část (definice druhu
/// + genetika) + získaná část (zážitky), omezená na rozsah rysu (Jan, t1299u). Rysy (např. bázlivost) vlastní
/// jen tento modul (Jan, t1319u).
/// </summary>
public interface IPersonality : IOrganismModule
{
    /// <summary>Definice povahy druhu.</summary>
    SpeciesPersonality Species { get; }
    /// <summary>Genetika povahy (vrozená korekce; zatím prázdný slot).</summary>
    PersonalityGenes Genetics { get; }
    /// <summary>Id rysů, které druh (definice nebo genetika) zná.</summary>
    IReadOnlyCollection<string> TraitIds { get; }
    /// <summary>Hrubý štítek temperamentu jedince; null = bez štítku.</summary>
    string? Temperament { get; }
    /// <summary>Získané změny rysů (evidence; součet a ořez dělá <see cref="GetEffective"/>).</summary>
    IReadOnlyList<AcquiredTraitDelta> Acquired { get; }

    /// <summary>Vrozená část rysu 0–100 (definice druhu + genetika, ořezaná na rozsah rysu).</summary>
    /// <param name="traitId">Id rysu, který druh zná.</param>
    double GetInnate(string traitId);

    /// <summary>Získaná část rysu (součet změn ze zážitků, bez ořezu).</summary>
    /// <param name="traitId">Id rysu, který druh zná.</param>
    double GetAcquired(string traitId);

    /// <summary>Výsledný rys 0–100: <c>clamp(Innate + Acquired)</c> (Jan, t1299u).</summary>
    /// <param name="traitId">Id rysu, který druh zná.</param>
    double GetEffective(string traitId);

    /// <summary>Přidá získanou změnu rysu (zážitek); rozsah rysu hlídá až <see cref="GetEffective"/>.</summary>
    /// <param name="tick">Tik vzniku.</param>
    /// <param name="traitId">Id rysu, který druh zná.</param>
    /// <param name="delta">Změna rysu −100…+100.</param>
    /// <param name="sourceKind">Druh vzpomínky, ze které změna vznikla; null = bez vazby.</param>
    AcquiredTraitDelta AddAcquired(long tick, string traitId, double delta, string? sourceKind = null);

    /// <summary>Nastaví hrubý štítek temperamentu jedince; null = bez štítku.</summary>
    /// <param name="temperament">Štítek ve formátu snake_case, nebo null.</param>
    void SetTemperament(string? temperament);
}
