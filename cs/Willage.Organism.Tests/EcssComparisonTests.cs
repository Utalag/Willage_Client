using Willage.Organism.Attributes;
using Willage.Organism.Tests.Presets.Generated;

namespace Willage.Organism.Tests;

/// <summary>
/// F2.3 srovnávací test generovaných hodnot ECSS proti ručním
/// ReferenceCreatures podle R2-07. Rozdíly se jen hlásí do výpisu,
/// nic se nepřepíná a test na rozdíly nepadá. Stupně atributů
/// z presetu jsou jen nezávazný náhled, ne hodnoty k převzetí.
/// Scénáře a goldeny dál běží na ručních hodnotách.
/// </summary>
public static class EcssComparisonTests
{
    public static void Run()
    {
        T.Section("Srovnání generované vs ruční F2.3");
        var manual = new Dictionary<string, (double Lifespan, double Height, double Length,
            double? HeightMin, double? HeightMax, double? MassMin, double? MassMax,
            double Sleep, double Energy, double Water, double Stomach, double? StoreDays,
            double? Emptying, double? Intake, double VisionAngle, double VisionRange,
            double Hearing, double Smell, double Passive, double Walk, double Run,
            double SprintMult, double TrotMult, int Strength, int? Endurance,
            int Intelligence, int BaseMobility)>(StringComparer.Ordinal)
        {
            ["vlk_obecny"] = Manual(ReferenceCreatures.Wolf, ReferenceCreatures.WolfAnatomy,
                ReferenceCreatures.WolfNeeds, ReferenceCreatures.WolfNutrition,
                ReferenceCreatures.WolfPerception, ReferenceCreatures.WolfMovement,
                ReferenceCreatures.WolfAttributes),
            ["jelen_evropsky"] = Manual(ReferenceCreatures.Deer, ReferenceCreatures.DeerAnatomy,
                ReferenceCreatures.DeerNeeds, ReferenceCreatures.DeerNutrition,
                ReferenceCreatures.DeerPerception, ReferenceCreatures.DeerMovement,
                ReferenceCreatures.DeerAttributes),
            ["zajic_polni"] = Manual(ReferenceCreatures.Hare, ReferenceCreatures.HareAnatomy,
                ReferenceCreatures.HareNeeds, ReferenceCreatures.HareNutrition,
                ReferenceCreatures.HarePerception, ReferenceCreatures.HareMovement,
                ReferenceCreatures.HareAttributes),
            ["clovek"] = Manual(ReferenceCreatures.Human, ReferenceCreatures.HumanAnatomy,
                ReferenceCreatures.HumanNeeds, ReferenceCreatures.HumanNutrition,
                ReferenceCreatures.HumanPerception, ReferenceCreatures.HumanMovement,
                ReferenceCreatures.HumanAttributes),
        };

        int compared = 0;
        var differences = new List<string>();
        void Compare(string species, string field, double? generated, double? manualValue,
            bool preview = false)
        {
            compared++;
            bool same = generated.HasValue == manualValue.HasValue &&
                        (!generated.HasValue ||
                         Math.Abs(generated.Value - manualValue!.Value) < 1e-9);
            if (!same)
            {
                string kind = !generated.HasValue ? "jen ručně"
                    : !manualValue.HasValue ? "jen generováno" : "rozdíl hodnot";
                differences.Add(
                    $"{species} {field} ({kind}): generováno {Fmt(generated)}, ručně {Fmt(manualValue)}" +
                    (preview ? " (náhled stupně, nezávazný)" : ""));
            }
        }

        var manualIdentity = new Dictionary<string, (string Name, string[] Tags, bool IsHumanoid)>(
            StringComparer.Ordinal)
        {
            ["vlk_obecny"] = (ReferenceCreatures.Wolf.Name,
                ReferenceCreatures.Wolf.OrganismTags.ToArray(), false),
            ["jelen_evropsky"] = (ReferenceCreatures.Deer.Name,
                ReferenceCreatures.Deer.OrganismTags.ToArray(), false),
            ["zajic_polni"] = (ReferenceCreatures.Hare.Name,
                ReferenceCreatures.Hare.OrganismTags.ToArray(), false),
            ["clovek"] = (ReferenceCreatures.Human.Name,
                ReferenceCreatures.Human.OrganismTags.ToArray(), true),
        };
        foreach (var preset in EcssGeneratedPresets.All)
        {
            var m = manual[preset.SpeciesId];
            var identity = manualIdentity[preset.SpeciesId];
            if (preset.Name != identity.Name)
                differences.Add($"{preset.SpeciesId} Name: generováno {preset.Name}, ručně {identity.Name}");
            if (!preset.Tags.SequenceEqual(identity.Tags))
                differences.Add($"{preset.SpeciesId} Tags: generováno {string.Join(",", preset.Tags)}, " +
                                $"ručně {string.Join(",", identity.Tags)}");
            if (preset.IsHumanoid != identity.IsHumanoid)
                differences.Add($"{preset.SpeciesId} IsHumanoid: generováno {preset.IsHumanoid}, ručně {identity.IsHumanoid}");
            string id = preset.SpeciesId;
            Compare(id, "LifespanDays", preset.LifespanDays, m.Lifespan);
            Compare(id, "HeightM", preset.HeightM, m.Height);
            Compare(id, "LengthM", preset.LengthM, m.Length);
            Compare(id, "HeightMMin", preset.HeightMMin, m.HeightMin);
            Compare(id, "HeightMMax", preset.HeightMMax, m.HeightMax);
            Compare(id, "MassKgMin", preset.MassKgMin, m.MassMin);
            Compare(id, "MassKgMax", preset.MassKgMax, m.MassMax);
            Compare(id, "FullSleepBaseHours", preset.FullSleepBaseHours, m.Sleep);
            Compare(id, "DailyEnergyNeedKJ", preset.DailyEnergyNeedKJ, m.Energy);
            Compare(id, "DailyWaterNeedMl", preset.DailyWaterNeedMl, m.Water);
            Compare(id, "StomachCapacityKJ", preset.StomachCapacityKJ, m.Stomach);
            Compare(id, "EnergyStoreDays", preset.EnergyStoreDays, m.StoreDays);
            Compare(id, "StomachEmptyingHours", preset.StomachEmptyingHours, m.Emptying);
            Compare(id, "IntakeRateKJPerHour", preset.IntakeRateKJPerHour, m.Intake);
            Compare(id, "VisionAngleDeg", preset.VisionAngleDeg, m.VisionAngle);
            Compare(id, "VisionRangeM", preset.VisionRangeM, m.VisionRange);
            Compare(id, "HearingInputRadiusM", preset.HearingInputRadiusM, m.Hearing);
            Compare(id, "SmellInputRadiusM", preset.SmellInputRadiusM, m.Smell);
            Compare(id, "PassiveAwarenessPercent", preset.PassiveAwarenessPercent, m.Passive);
            Compare(id, "WalkSpeedMS", preset.WalkSpeedMS, m.Walk);
            Compare(id, "RunSpeedMS", preset.RunSpeedMS, m.Run);
            Compare(id, "SprintSpeedMult", preset.SprintSpeedMult, m.SprintMult);
            Compare(id, "TrotSpeedMult", preset.TrotSpeedMult, m.TrotMult);
            Compare(id, "StrengthPreview", preset.StrengthPreview, m.Strength, preview: true);
            Compare(id, "EndurancePreview", preset.EndurancePreview, m.Endurance, preview: true);
            Compare(id, "IntelligencePreview", preset.IntelligencePreview, m.Intelligence, preview: true);
            Compare(id, "BaseMobilityPreview", preset.BaseMobilityPreview, m.BaseMobility, preview: true);
        }

        foreach (var difference in differences)
            Console.WriteLine("  rozdíl F2.3: " + difference);
        Console.WriteLine($"  F2.3 celkem {differences.Count} rozdílů z {compared} srovnání.");
        // Úplnost polí presetu: srovnávaná pole plus výslovně vyloučená
        // mezivýsledky klusu a sprintu a rozsahy vlastností bez ručního
        // protějšku. Nové pole presetu bez srovnání test shodí.
        var comparedFields = new HashSet<string>(StringComparer.Ordinal)
        {
            "SpeciesId", "Name", "Tags", "IsHumanoid", "LifespanDays", "HeightM", "LengthM",
            "HeightMMin", "HeightMMax", "MassKgMin", "MassKgMax", "FullSleepBaseHours",
            "DailyEnergyNeedKJ", "DailyWaterNeedMl", "StomachCapacityKJ", "EnergyStoreDays",
            "StomachEmptyingHours", "IntakeRateKJPerHour", "VisionAngleDeg", "VisionRangeM",
            "HearingInputRadiusM", "SmellInputRadiusM", "PassiveAwarenessPercent",
            "WalkSpeedMS", "RunSpeedMS", "SprintSpeedMult", "TrotSpeedMult",
            "StrengthPreview", "EndurancePreview", "IntelligencePreview", "BaseMobilityPreview",
        };
        var excludedFields = new HashSet<string>(StringComparer.Ordinal)
        {
            "TrotSpeedMS", "SprintSpeedMS",
            "StrengthRangeMin", "StrengthRangeMax", "EnduranceRangeMin", "EnduranceRangeMax",
            "IntelligenceRangeMin", "IntelligenceRangeMax",
            "GroundMovementRangeMin", "GroundMovementRangeMax",
            // Anatomický profil F2.6 ruční protějšek nemá.
            "GripType", "GripCapablePartCount", "AnatomyNoTrunk", "AnatomyRows",
        };
        var presetFields = typeof(EcssGeneratedPresets.Preset).GetProperties()
            .Select(pr => pr.Name).ToHashSet(StringComparer.Ordinal);
        T.Is(presetFields.All(f => comparedFields.Contains(f) || excludedFields.Contains(f)) &&
             comparedFields.All(presetFields.Contains) && excludedFields.All(presetFields.Contains),
            "F2.3 každé pole presetu je srovnané, nebo výslovně vyloučené");
        T.Is(compared == EcssGeneratedPresets.All.Length * 27,
            $"F2.3 srovnání pokryje 27 polí na druh, celkem {compared}");
        T.Is(differences.Any(d => d.StartsWith("vlk_obecny EndurancePreview", StringComparison.Ordinal)),
            "F2.3 známý rozdíl náhledu Odolnosti vlka se hlásí, vědomá brzda proti rozbití srovnání");
        T.Is(differences.All(d => !d.Contains("Preview", StringComparison.Ordinal) ||
               d.Contains("náhled stupně, nezávazný", StringComparison.Ordinal)),
            "F2.3 rozdíly stupňů jsou označené jako nezávazný náhled");
    }

    static (double, double, double, double?, double?, double?, double?, double, double,
        double, double, double?, double?, double?, double, double, double, double, double,
        double, double, double, double, int, int?, int, int) Manual(
        Willage.Organism.Identity.SpeciesIdentity identity,
        Willage.Organism.Anatomy.SpeciesAnatomy anatomy,
        Willage.Organism.Needs.SpeciesNeeds needs,
        Willage.Organism.Nutrition.SpeciesNutrition nutrition,
        Willage.Organism.Perception.SpeciesPerception perception,
        Willage.Organism.Movement.SpeciesMovement movement,
        SpeciesAttributes attributes) =>
        (identity.LifespanDays, anatomy.HeightM, anatomy.LengthM, anatomy.HeightMMin,
         anatomy.HeightMMax, anatomy.MassKgMin, anatomy.MassKgMax, needs.FullSleepBaseHours,
         nutrition.DailyEnergyNeedKJ, nutrition.DailyWaterNeedMl, nutrition.StomachCapacityKJ,
         nutrition.EnergyStoreDays, nutrition.StomachEmptyingHours, nutrition.IntakeRateKJPerHour,
         perception.VisionAngleDeg, perception.VisionRangeM, perception.HearingInputRadiusM,
         perception.SmellInputRadiusM, perception.PassiveAwarenessPercent, movement.WalkSpeedMS,
         movement.RunSpeedMS, movement.SprintSpeedMult, movement.TrotSpeedMult,
         attributes.Baseline.Values[AttributeId.Strength],
         attributes.Endurance ?? attributes.Baseline.Values[AttributeId.Toughness],
         attributes.Baseline.Values[AttributeId.Intelligence], movement.BaseMobility);

    static string Fmt(double? value) => value.HasValue
        ? value.Value.ToString("R", System.Globalization.CultureInfo.InvariantCulture)
        : "null";
}
