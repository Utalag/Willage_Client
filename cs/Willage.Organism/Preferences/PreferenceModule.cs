using Willage.Organism.Needs;
using Willage.Organism.Nutrition;

namespace Willage.Organism.Preferences;

/// <summary>
/// Modul <c>preference</c> (M07): vrstvy druh / genetika / zkušenost, návyky a domovské místo jedince.
/// Vrstvy se sčítají a získaná položka může přepsat váhu druhu pro stejný klíč (docs M07).
/// </summary>
public sealed class PreferenceModule : IPreference
{
    /// <summary>Klíč vlastněné hodnoty „získané preference“.</summary>
    public const string AcquiredPreferencesKey = "acquired_preferences";
    /// <summary>Klíč vlastněné hodnoty „návyky“.</summary>
    public const string HabitStateKey = "habit_state";
    /// <summary>Klíč vlastněné hodnoty „domovské místo“.</summary>
    public const string HomeSiteKey = "home_site";

    // PRACOVNÍ HODNOTA – nerozhodnuto Janem: docs M07 uvádějí závislosti „M3 (jídlo), M8 (získané)“ bez rozdělení
    // na povinné a volitelné; potreby a vyziva jsou tu volitelné, pamet (M08) zatím neexistuje.
    static readonly string[] RequiredDeps = Array.Empty<string>();
    static readonly string[] OptionalDeps = { ModuleIds.Needs, ModuleIds.Nutrition, ModuleIds.Memory };
    static readonly string[] Owned = { AcquiredPreferencesKey, HabitStateKey, HomeSiteKey };

    /// <summary>
    /// Násobič hodnoty činnosti z efektivní preference: 1 + hodnota / 100, ořezaný na 0–2.
    /// PRACOVNÍ HODNOTA – nerozhodnuto Janem (docs M07 čísla vah neuvádějí).
    /// </summary>
    public const double ActivityWeightPerPoint = 0.01;

    HomeSite? _homeSite;

    /// <summary>Kadence <c>preference</c>: na událost (učení, záznam návyku); rozhodování ji jen čte. PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public static ModuleCadence DefaultCadence => ModuleCadence.OnEvent;

    /// <summary>Deklarace modulu pro definici druhu.</summary>
    public static ModuleDescriptor Descriptor { get; } = new(ModuleIds.Preferences, DefaultCadence, RequiredDeps, OptionalDeps, Owned);

    /// <summary>Vytvoří modul preferencí jedince.</summary>
    /// <param name="species">Definice preferencí druhu.</param>
    /// <param name="genetics">Genetika preferencí; null = prázdný slot.</param>
    /// <param name="needs">Potřeby téhož jedince, pokud je v sadě.</param>
    /// <param name="nutrition">Výživa téhož jedince, pokud je v sadě.</param>
    public PreferenceModule(SpeciesPreferences species, GeneticPreferences? genetics = null, IPotreby? needs = null, IVyziva? nutrition = null)
    {
        ArgumentNullException.ThrowIfNull(species);
        Species = species;
        Genetics = genetics ?? GeneticPreferences.Empty;
        Needs = needs;
        Nutrition = nutrition;
    }

    /// <inheritdoc />
    public string Id => ModuleIds.Preferences;
    /// <inheritdoc />
    public IReadOnlyCollection<string> RequiredDependencies => RequiredDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OptionalDependencies => OptionalDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OwnedValues => Owned;
    /// <inheritdoc />
    public ModuleCadence Cadence => DefaultCadence;
    /// <inheritdoc />
    public SpeciesPreferences Species { get; }
    /// <inheritdoc />
    public GeneticPreferences Genetics { get; }
    /// <inheritdoc />
    public IPotreby? Needs { get; }
    /// <inheritdoc />
    public IVyziva? Nutrition { get; }
    /// <inheritdoc />
    public AcquiredPreferences Acquired { get; } = new();
    /// <inheritdoc />
    public HabitState Habits { get; } = new();
    /// <inheritdoc />
    public HomeSite? HomeSite => _homeSite;

    /// <inheritdoc />
    public double GetPreferenceValue(string domain, string? targetId = null, string? featureId = null, PreferenceContext context = default)
    {
        if (!PreferenceDomainCatalog.IsValidId(domain))
            throw new ArgumentException($"Neplatná doména preference „{domain}“.", nameof(domain));

        var value = 0.0;
        var weight = 0.0;
        var layer = -1;
        Accumulate(Species.Entries, domain, targetId, featureId, context, ref value, ref weight, ref layer);
        Accumulate(Genetics.Entries, domain, targetId, featureId, context, ref value, ref weight, ref layer);
        Accumulate(Acquired.Entries, domain, targetId, featureId, context, ref value, ref weight, ref layer);
        return layer < 0 ? 0.0 : value * weight;
    }

    /// <inheritdoc />
    public double GetActivityWeight(string activityId, string? targetId = null, PreferenceContext context = default)
    {
        if (!PreferenceDomainCatalog.IsValidId(activityId))
            throw new ArgumentException($"Neplatné id činnosti „{activityId}“.", nameof(activityId));
        var value = GetPreferenceValue(PreferenceDomainCatalog.Activity, activityId, null, context);
        if (value == 0 && !string.IsNullOrEmpty(targetId))
            value = GetPreferenceValue(PreferenceDomainCatalog.Activity, targetId, null, context);
        var multiplier = 1.0 + value * ActivityWeightPerPoint;
        return Math.Clamp(multiplier, 0.0, 2.0);
    }

    /// <inheritdoc />
    public FoodAcceptance EvaluateFood(FoodCandidate food, PreferenceContext context = default)
    {
        ArgumentNullException.ThrowIfNull(food);

        // 1) biologie má přednost: strava druhu a toxicita
        if (Nutrition is not null && !IsDietCompatible(Nutrition.Species.DietType, food.Kind))
            return new FoodAcceptance(false, 0, "strava druhu");
        if (food.Toxicity > Species.ToxicityLimit)
            return new FoodAcceptance(false, 0, "toxicita");

        // 2) hlad přebíjí chuť (získané odmítnutí se nepočítá, dokud není hlad dost velká)
        var hungerOverrides = Needs is not null && Needs.GetUrgency(NeedId.Hunger) >= Species.HungerOverridesPreferenceUrgency;

        // 3) znalost jídla a preference
        if (food.Knowledge == FoodKnowledge.PreviouslyRejected && !hungerOverrides)
            return new FoodAcceptance(false, 0, "dříve odmítnuté");
        var score = food.Knowledge == FoodKnowledge.Unknown
            ? Species.UnknownFoodScore
            : GetPreferenceValue(PreferenceDomainCatalog.Food, food.FoodId, food.FeatureId, context);
        if (hungerOverrides && score < 0) score = 0;
        return new FoodAcceptance(true, score, null);
    }

    /// <inheritdoc />
    public void Learn(PreferenceEntry entry) => Acquired.Learn(entry);

    /// <inheritdoc />
    public void SetHomeSite(HomeSite? site) => _homeSite = site;

    /// <inheritdoc />
    public HabitEntry RecordHabit(string kind, string? homeSiteId = null, double? startHour = null, double? endHour = null)
        => Habits.Record(kind, homeSiteId, startHour, endHour, Species.HabitRepetitionsForFullStrength);

    /// <inheritdoc />
    public HabitEntry? GetHabit(string kind) => Habits.Get(kind);

    /// <summary>Strava druhu a druh jídla (biologie před chutí). <see cref="FoodKind.Other"/> zatím nepřijme žádný druh.</summary>
    /// <param name="diet">Typ stravy druhu.</param>
    /// <param name="kind">Druh jídla.</param>
    public static bool IsDietCompatible(DietType diet, FoodKind kind) => (diet, kind) switch
    {
        (DietType.Herbivore, FoodKind.Plant) => true,
        (DietType.Carnivore, FoodKind.Meat) => true,
        (DietType.Omnivore, FoodKind.Plant) => true,
        (DietType.Omnivore, FoodKind.Meat) => true,
        _ => false,
    };

    static void Accumulate(IReadOnlyList<PreferenceEntry> entries, string domain, string? targetId, string? featureId,
        PreferenceContext context, ref double value, ref double weight, ref int layer)
    {
        foreach (var entry in entries)
        {
            if (!entry.Matches(domain, targetId, featureId, context)) continue;
            var rank = entry.Source switch
            {
                PreferenceSource.Innate => 0,
                PreferenceSource.Genetic => 1,
                _ => 2,
            };
            // získaná položka může přepsat váhu druhu pro stejný klíč; její hodnota se násobí silou naučení
            value += entry.PreferenceValue * (entry.Source == PreferenceSource.Acquired ? entry.Confidence : 1.0);
            if (rank >= layer) { layer = rank; weight = entry.Weight; }
        }
    }
}
