using Willage.Organism.Needs;

namespace Willage.Organism.Nutrition;

/// <summary>Modul <c>vyziva</c> (M03): převod jídla a pití na body potřeb.</summary>
public sealed class VyzivaModule : IVyziva
{
    static readonly string[] Required = { ModuleIds.Needs };
    static readonly string[] Optional = { ModuleIds.Anatomy };

    /// <summary>Kadence <c>vyziva</c>: na událost.</summary>
    public static ModuleCadence DefaultCadence => ModuleCadence.OnEvent;

    /// <summary>Deklarace modulu pro druh.</summary>
    public static ModuleDescriptor Descriptor { get; } = new(ModuleIds.Nutrition, DefaultCadence, Required, Optional);

    /// <summary>Vytvoří modul výživy.</summary>
    public VyzivaModule(SpeciesNutrition species, IPotreby needs)
    {
        ArgumentNullException.ThrowIfNull(species);
        ArgumentNullException.ThrowIfNull(needs);
        Species = species;
        Needs = needs;
    }

    /// <inheritdoc />
    public string Id => ModuleIds.Nutrition;
    /// <inheritdoc />
    public IReadOnlyCollection<string> RequiredDependencies => Required;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OptionalDependencies => Optional;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OwnedValues => Array.Empty<string>();
    /// <inheritdoc />
    public ModuleCadence Cadence => DefaultCadence;
    /// <inheritdoc />
    public SpeciesNutrition Species { get; }
    /// <inheritdoc />
    public IPotreby Needs { get; }

    /// <inheritdoc />
    public void Eat(long tick, double energyKJPer100g, double massKg, double waterFraction = 0)
    {
        if (!double.IsFinite(energyKJPer100g) || energyKJPer100g < 0) throw new ArgumentOutOfRangeException(nameof(energyKJPer100g), energyKJPer100g, "Energie musí být konečné číslo ≥ 0.");
        if (!double.IsFinite(massKg) || massKg < 0) throw new ArgumentOutOfRangeException(nameof(massKg), massKg, "Hmotnost musí být konečné číslo ≥ 0.");
        if (!double.IsFinite(waterFraction) || waterFraction < 0 || waterFraction > 1) throw new ArgumentOutOfRangeException(nameof(waterFraction), waterFraction, "Podíl vody musí být 0–1.");
        var energyKJ = massKg * 1000 / 100 * energyKJPer100g;
        if (energyKJ > 0)
        {
            var hungerPoints = energyKJ / Species.DailyEnergyNeedKJ * Needs.Species.GetDailyGrowthAtAverageActivity(NeedId.Hunger);
            Needs.SatisfyNeed(tick, NeedId.Hunger, hungerPoints);
        }
        var waterMl = massKg * 1000 * waterFraction;
        if (waterMl > 0)
        {
            var thirstPoints = waterMl / Species.DailyWaterNeedMl * Needs.Species.GetDailyGrowthAtAverageActivity(NeedId.Thirst);
            Needs.SatisfyNeed(tick, NeedId.Thirst, thirstPoints);
        }
    }

    /// <inheritdoc />
    public void Drink(long tick, double volumeMl)
    {
        if (!double.IsFinite(volumeMl) || volumeMl <= 0) throw new ArgumentOutOfRangeException(nameof(volumeMl), volumeMl, "Objem musí být konečné číslo > 0.");
        var thirstPoints = volumeMl / Species.DailyWaterNeedMl * Needs.Species.GetDailyGrowthAtAverageActivity(NeedId.Thirst);
        Needs.SatisfyNeed(tick, NeedId.Thirst, thirstPoints);
    }
}
