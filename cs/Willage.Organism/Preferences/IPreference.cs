using Willage.Organism.Needs;
using Willage.Organism.Nutrition;

namespace Willage.Organism.Preferences;

/// <summary>
/// Veřejné rozhraní modulu <c>preference</c> (M07): co jedinec upřednostňuje (váhy pro rozhodování), návyky a domovské místo.
/// Rozhodování preference jen čte (R-2026-12-05-10). Biologie má přednost před chutí.
/// </summary>
public interface IPreference : IOrganismModule
{
    /// <summary>Definice preferencí druhu.</summary>
    SpeciesPreferences Species { get; }
    /// <summary>Genetika preferencí (zatím prázdný slot).</summary>
    GeneticPreferences Genetics { get; }
    /// <summary>Potřeby téhož jedince, pokud je v sadě; bez nich hlad nepřebíjí chuť.</summary>
    IPotreby? Needs { get; }
    /// <summary>Výživa téhož jedince, pokud je v sadě; bez ní se strava druhu nekontroluje.</summary>
    IVyziva? Nutrition { get; }
    /// <summary>Získané preference jedince.</summary>
    AcquiredPreferences Acquired { get; }
    /// <summary>Návyky jedince.</summary>
    HabitState Habits { get; }
    /// <summary>Domovské místo jedince; null, dokud si ho jedinec nevytvoří.</summary>
    HomeSite? HomeSite { get; }

    /// <summary>Efektivní hodnota preference (součet vrstev × váha nejvyšší vrstvy); 0, když nic neplatí.</summary>
    /// <param name="domain">Doména dotazu.</param>
    /// <param name="targetId">Cíl dotazu; null = libovolný.</param>
    /// <param name="featureId">Vlastnost dotazu; null = libovolná.</param>
    /// <param name="context">Kontext dotazu.</param>
    double GetPreferenceValue(string domain, string? targetId = null, string? featureId = null, PreferenceContext context = default);

    /// <summary>Násobič hodnoty činnosti pro rozhodování (1 = neutrální).</summary>
    /// <param name="activityId">Id činnosti.</param>
    /// <param name="targetId">Id cíle činnosti; prázdné = bez cíle.</param>
    /// <param name="context">Kontext dotazu.</param>
    double GetActivityWeight(string activityId, string? targetId = null, PreferenceContext context = default);

    /// <summary>Posoudí jídlo: nejdřív biologie (strava, toxicita), pak znalost a chuť.</summary>
    /// <param name="food">Kandidát na jídlo.</param>
    /// <param name="context">Kontext dotazu.</param>
    FoodAcceptance EvaluateFood(FoodCandidate food, PreferenceContext context = default);

    /// <summary>Naučí získanou preferenci (vrstva <see cref="PreferenceSource.Acquired"/>).</summary>
    /// <param name="entry">Nová položka.</param>
    void Learn(PreferenceEntry entry);

    /// <summary>Nastaví (nebo zruší) domovské místo jedince.</summary>
    /// <param name="site">Místo; null = jedinec žádné nemá.</param>
    void SetHomeSite(HomeSite? site);

    /// <summary>Zaznamená opakování návyku.</summary>
    /// <param name="kind">Druh návyku.</param>
    /// <param name="homeSiteId">Domovské místo.</param>
    /// <param name="startHour">Začátek okna.</param>
    /// <param name="endHour">Konec okna.</param>
    HabitEntry RecordHabit(string kind, string? homeSiteId = null, double? startHour = null, double? endHour = null);

    /// <summary>Nejsilnější návyk daného druhu; null, pokud žádný není.</summary>
    /// <param name="kind">Druh návyku.</param>
    HabitEntry? GetHabit(string kind);
}
