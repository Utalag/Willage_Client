namespace Willage.Organism;

/// <summary>
/// Společný kontrakt modulu organismu. Modul je jeden záznam v <see cref="ModuleSet"/>; vedle tohoto kontraktu
/// implementuje vlastní veřejné rozhraní (např. <c>IPotreby</c>), přes které s ním pracují simulace, boj a UI.
/// Všechny členy musí být po celý život modulu neměnné (čtou se při skládání entity).
/// </summary>
public interface IOrganismModule
{
    /// <summary>Id modulu v <see cref="ModuleSet"/> (např. <c>identita</c>, <c>potreby</c>); malá písmena, číslice a „_“.</summary>
    string Id { get; }

    /// <summary>Id modulů, bez kterých entita nejde sestavit (chybí-li, <see cref="OrganismFacade.Compose"/> selže).</summary>
    IReadOnlyCollection<string> RequiredDependencies { get; }

    /// <summary>Id modulů, které modul využije, jsou-li přítomné; bez nich pracuje s menším kontextem.</summary>
    IReadOnlyCollection<string> OptionalDependencies { get; }

    /// <summary>Klíče hodnot, které modul vlastní (jen on je ukládá a mění; jedna hodnota = jeden vlastník).</summary>
    IReadOnlyCollection<string> OwnedValues { get; }

    /// <summary>Vlastní frekvence modulu.</summary>
    ModuleCadence Cadence { get; }
}
