using Willage.Organism.Anatomy;
using Willage.Organism.Attributes;
using Willage.Organism.Identity;
using Willage.Organism.Movement;
using Willage.Organism.Needs;
using Willage.Organism.Nutrition;
using Willage.Organism.Perception;
using Willage.Organism.Tests.Presets.Generated;

namespace Willage.Organism.Tests;

/// <summary>
/// F2.2: z generovaného presetu ECSS jde v testech sestavit
/// OrganismDefinition.Load pro vlka, jelena, zajíce a člověka.
/// Mapované biologické hodnoty jdou z presetu, herní konfigurace
/// bez zdroje v ECSS (nebezpečnost, vzácnost, potravní hladina,
/// atributy, sazby potřeb, prahy vnímání, skupina pohybu) zůstává
/// ruční z ReferenceCreatures podle R2-03 a R2-07, nic se nepřepíná.
/// Výjimky: FullSleepBaseHours je v presetu, ale SpeciesNeeds se
/// sestavuje celý ručně, a PassiveAwarenessPercent preset nenese,
/// obojí srovná až F2.3.
/// </summary>
public static class EcssPresetTests
{
    public static void Run()
    {
        T.Section("Generovaný preset ECSS F2.2");
        var manual = new Dictionary<string, (SpeciesIdentity Identity, SpeciesAttributes Attributes,
            SpeciesNeeds Needs, SpeciesNutrition Nutrition, SpeciesPerception Perception,
            SpeciesMovement Movement)>(StringComparer.Ordinal)
        {
            ["vlk_obecny"] = (ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes,
                ReferenceCreatures.WolfNeeds, ReferenceCreatures.WolfNutrition,
                ReferenceCreatures.WolfPerception, ReferenceCreatures.WolfMovement),
            ["jelen_evropsky"] = (ReferenceCreatures.Deer, ReferenceCreatures.DeerAttributes,
                ReferenceCreatures.DeerNeeds, ReferenceCreatures.DeerNutrition,
                ReferenceCreatures.DeerPerception, ReferenceCreatures.DeerMovement),
            ["zajic_polni"] = (ReferenceCreatures.Hare, ReferenceCreatures.HareAttributes,
                ReferenceCreatures.HareNeeds, ReferenceCreatures.HareNutrition,
                ReferenceCreatures.HarePerception, ReferenceCreatures.HareMovement),
            ["clovek"] = (ReferenceCreatures.Human, ReferenceCreatures.HumanAttributes,
                ReferenceCreatures.HumanNeeds, ReferenceCreatures.HumanNutrition,
                ReferenceCreatures.HumanPerception, ReferenceCreatures.HumanMovement),
        };
        T.Is(EcssGeneratedPresets.All.Select(p => p.SpeciesId)
               .OrderBy(x => x, StringComparer.Ordinal)
               .SequenceEqual(manual.Keys.OrderBy(x => x, StringComparer.Ordinal)),
            "F2.2 generované presety jsou vlk, jelen, zajíc a člověk");

        foreach (var preset in EcssGeneratedPresets.All)
        {
            var m = manual[preset.SpeciesId];
            var definition = OrganismDefinition.Load(
                preset.SpeciesId,
                new SpeciesIdentity(preset.Name, preset.Tags, m.Identity.Danger,
                    Required(preset.LifespanDays, preset, nameof(preset.LifespanDays)), m.Identity.Rarity, m.Identity.TrophicLevel),
                m.Attributes,
                ReferenceCreatures.FullCreatureWithMovement(m.Needs, m.Attributes.Set)
                    .Append(PerceptionModule.Descriptor).ToArray(),
                anatomy: new SpeciesAnatomy(Required(preset.HeightM, preset, nameof(preset.HeightM)), Required(preset.LengthM, preset, nameof(preset.LengthM)),
                    preset.MassKgMin, preset.MassKgMax, preset.HeightMMin, preset.HeightMMax,
                    profile: preset.GripType is null ? null : new SpeciesAnatomyProfile(
                        preset.GripType, preset.GripCapablePartCount!.Value,
                        preset.AnatomyRows.Select(row => new SpeciesAnatomyRow(
                            row.Group, row.Variant, row.Entity, row.EntityVariant,
                            row.ParentRowIndex, row.Count, row.CountPerObject,
                            row.Functions, row.IsVital, row.DefenseCode)),
                        preset.AnatomyNoTrunk)),
                needs: m.Needs,
                nutrition: new SpeciesNutrition(m.Nutrition.DietType,
                    Required(preset.DailyEnergyNeedKJ, preset, nameof(preset.DailyEnergyNeedKJ)), Required(preset.DailyWaterNeedMl, preset, nameof(preset.DailyWaterNeedMl)),
                    Required(preset.StomachCapacityKJ, preset, nameof(preset.StomachCapacityKJ)), preset.EnergyStoreDays,
                    stomachEmptyingHours: preset.StomachEmptyingHours,
                    intakeRateKJPerHour: preset.IntakeRateKJPerHour),
                perception: new SpeciesPerception(
                    Required(preset.VisionAngleDeg, preset, nameof(preset.VisionAngleDeg)), Required(preset.VisionRangeM, preset, nameof(preset.VisionRangeM)),
                    Required(preset.HearingInputRadiusM, preset, nameof(preset.HearingInputRadiusM)), Required(preset.SmellInputRadiusM, preset, nameof(preset.SmellInputRadiusM)),
                    m.Perception.SoundOutputRadiusM, m.Perception.SmellOutputRadiusM,
                    m.Perception.VisibilityBase, m.Perception.PassiveAwarenessPercent,
                    m.Perception.ActiveAwarenessBonusPercent, m.Perception.SuspiciousThreshold,
                    m.Perception.DetectedThreshold, m.Perception.DetectedReturnThreshold,
                    m.Perception.SuspiciousReturnThreshold, m.Perception.FillRatePerSecond,
                    m.Perception.DecayRatePerSecond, m.Perception.BlacklistListMultiplier,
                    m.Perception.UnlistedListMultiplier, m.Perception.WhitelistListMultiplier,
                    m.Perception.DefaultWhitelist, m.Perception.DefaultBlacklist),
                movement: new SpeciesMovement(m.Movement.MovementGroup, m.Movement.BaseMobility,
                    m.Movement.SneakSpeedMS, Required(preset.WalkSpeedMS, preset, nameof(preset.WalkSpeedMS)), Required(preset.RunSpeedMS, preset, nameof(preset.RunSpeedMS)),
                    Required(preset.SprintSpeedMult, preset, nameof(preset.SprintSpeedMult)), Required(preset.TrotSpeedMult, preset, nameof(preset.TrotSpeedMult)),
                    m.Movement.CrawlSpeedMult, m.Movement.AvailableModes));
            T.Is(definition.SpeciesId == preset.SpeciesId &&
                 definition.Identity.Name == preset.Name &&
                 definition.Identity.OrganismTags.SequenceEqual(preset.Tags) &&
                 definition.Identity.LifespanDays == preset.LifespanDays &&
                 definition.Anatomy!.Profile is not null &&
                 definition.Anatomy.Profile.GripType == preset.GripType &&
                 definition.Anatomy.Profile.GripCapablePartCount == preset.GripCapablePartCount &&
                 definition.Anatomy.Profile.Rows.Select(row =>
                     $"{row.Group}/{row.Variant}/{row.Entity}/{row.EntityVariant}@{row.ParentRowIndex}" +
                     $"x{row.Count}/{row.CountPerObject}[{string.Join(",", row.Functions)}]" +
                     $"{(row.IsVital ? "!" : "")}:{row.DefenseCode}")
                     .SequenceEqual(preset.AnatomyRows.Select(row =>
                         $"{row.Group}/{row.Variant}/{row.Entity}/{row.EntityVariant}@{row.ParentRowIndex}" +
                         $"x{row.Count}/{row.CountPerObject}[{string.Join(",", row.Functions)}]" +
                         $"{(row.IsVital ? "!" : "")}:{row.DefenseCode}")) &&
                 definition.Anatomy.HeightM == preset.HeightM &&
                 definition.Anatomy.LengthM == preset.LengthM &&
                 definition.Anatomy.HeightMMin == preset.HeightMMin &&
                 definition.Anatomy.HeightMMax == preset.HeightMMax &&
                 definition.Anatomy.MassKgMin == preset.MassKgMin &&
                 definition.Anatomy.MassKgMax == preset.MassKgMax &&
                 definition.Nutrition!.DailyEnergyNeedKJ == preset.DailyEnergyNeedKJ &&
                 definition.Nutrition.DailyWaterNeedMl == preset.DailyWaterNeedMl &&
                 definition.Nutrition.StomachCapacityKJ == preset.StomachCapacityKJ &&
                 definition.Nutrition.EnergyStoreDays == preset.EnergyStoreDays &&
                 definition.Nutrition.StomachEmptyingHours == preset.StomachEmptyingHours &&
                 definition.Nutrition.IntakeRateKJPerHour == preset.IntakeRateKJPerHour &&
                 definition.Perception!.VisionAngleDeg == preset.VisionAngleDeg &&
                 definition.Perception.VisionRangeM == preset.VisionRangeM &&
                 definition.Perception.HearingInputRadiusM == preset.HearingInputRadiusM &&
                 definition.Perception.SmellInputRadiusM == preset.SmellInputRadiusM &&
                 definition.Movement!.WalkSpeedMS == preset.WalkSpeedMS &&
                 definition.Movement.RunSpeedMS == preset.RunSpeedMS &&
                 definition.Movement.SprintSpeedMult == preset.SprintSpeedMult &&
                 definition.Movement.TrotSpeedMult == preset.TrotSpeedMult,
                $"F2.2 definice druhu {preset.SpeciesId} se sestaví z presetu a projde Load");
        }

        // F2.6 strukturální anatomický profil v presetu beze ztráty,
        // provenience zůstává v katalogu ECSS. Přesné porovnání celých
        // profilů všech čtyř druhů, vlk a býložravec se liší jen daty.
        string ProfileText(EcssGeneratedPresets.Preset preset) =>
            $"{preset.GripType}/{preset.GripCapablePartCount} " + string.Join(";",
                preset.AnatomyRows.Select(row => row.Entity is null
                    ? $"{row.Group}/{row.Variant}x{row.Count}[{string.Join(",", row.Functions)}]" +
                      $"{(row.IsVital ? "!" : "")}:{row.DefenseCode}"
                    : $"{row.Entity}x{row.CountPerObject}@{row.ParentRowIndex}" +
                      $"[{string.Join(",", row.Functions)}]:{row.DefenseCode}"));
        var expectedProfiles = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["clovek"] = "plny/2 trup/standardnix1[obrana]!:kuze;hlava/standardnix1[smysl]!:kuze;ocix2@1[smysl]:kuze;usix2@1[smysl]:kuze;ustax1@1[utok,smysl]:kuze;koncetina/rukax2[uchop,utok]:kuze;koncetina/nohax2[pohyb,utok]:kuze",
            ["jelen_evropsky"] = "zadny/0 trup/standardnix1[obrana]!:srst;hlava/standardnix1[smysl]!:srst;ocix2@1[smysl]:srst;usix2@1[smysl]:srst;ustax1@1[smysl]:srst;parohyx2@1[utok,obrana]:zadna;koncetina/nohax4[pohyb,utok]:srst;ocas/dlouhyx1[]:srst",
            ["vlk_obecny"] = "castecny/1 trup/standardnix1[obrana]!:srst;hlava/standardnix1[smysl]!:srst;ocix2@1[smysl]:srst;usix2@1[smysl]:srst;ustax1@1[uchop,utok]:srst;koncetina/nohax4[pohyb,utok]:srst;ocas/dlouhyx1[]:srst",
            ["zajic_polni"] = "zadny/0 trup/standardnix1[obrana]!:srst;hlava/standardnix1[smysl]!:srst;ocix2@1[smysl]:srst;usix2@1[smysl]:srst;ustax1@1[smysl]:srst;koncetina/nohax4[pohyb,utok]:srst;ocas/kratkyx1[]:srst",
        };
        T.Is(EcssGeneratedPresets.All.All(p =>
               ProfileText(p) == expectedProfiles[p.SpeciesId]),
            "F2.6 a D1 strukturální profily čtyř druhů se přenesly přesně včetně trupu, parohů a vazeb řádků");
    }

    static double Required(double? value, EcssGeneratedPresets.Preset preset, string field) =>
        value ?? throw new InvalidOperationException(
            $"Generovaný preset {preset.SpeciesId} nemá povinnou hodnotu {field}.");
}
