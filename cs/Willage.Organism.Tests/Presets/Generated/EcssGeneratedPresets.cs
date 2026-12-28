// Generováno z ECSS, needitovat ručně. Ruční přepis odhalí kontrola regenerace.
// Model ecss-model-2b-1, katalog ecss-katalog-2b-1, odchylky ecss-odchylky-willage-1, adaptér ecss-adapter-willage-2b-4.
// Otisk vstupů 88f718841635786764cad1bcabf024349f5d7691f8504d024394e20a173b2262.
// Hodnoty jsou pracovní odhady kalibrace, stupně jen nezávazný náhled pro porovnání s pravidly.
namespace Willage.Organism.Tests.Presets.Generated;

/// <summary>Generované výchozí hodnoty ECSS pro testy Organismu, bez změny veřejného povrchu.</summary>
internal static class EcssGeneratedPresets
{
    /// <summary>Jeden generovaný preset druhu. Číselná pole jsou cíle adaptéru F2.1, chybějící hodnota je null.</summary>
    internal sealed record Preset(
        string SpeciesId, string Name, bool IsHumanoid, string[] Tags,
        double? LifespanDays,
        double? HeightM,
        double? LengthM,
        double? HeightMMin,
        double? HeightMMax,
        double? MassKgMin,
        double? MassKgMax,
        double? FullSleepBaseHours,
        double? DailyEnergyNeedKJ,
        double? DailyWaterNeedMl,
        double? StomachCapacityKJ,
        double? EnergyStoreDays,
        double? StomachEmptyingHours,
        double? IntakeRateKJPerHour,
        double? VisionAngleDeg,
        double? VisionRangeM,
        double? HearingInputRadiusM,
        double? SmellInputRadiusM,
        double? PassiveAwarenessPercent,
        double? WalkSpeedMS,
        double? TrotSpeedMS,
        double? RunSpeedMS,
        double? SprintSpeedMS,
        double? TrotSpeedMult,
        double? SprintSpeedMult,
        int? StrengthPreview, int? EndurancePreview, int? IntelligencePreview, int? BaseMobilityPreview,
        double? StrengthRangeMin, double? StrengthRangeMax,
        double? EnduranceRangeMin, double? EnduranceRangeMax,
        double? IntelligenceRangeMin, double? IntelligenceRangeMax,
        double? GroundMovementRangeMin, double? GroundMovementRangeMax,
        string? GripType, int? GripCapablePartCount, bool AnatomyNoTrunk,
        AnatomyRow[] AnatomyRows);

    /// <summary>Jeden řádek plochého exportu anatomie presetu s vazbou na nadřazený objekt (D1), provenience zůstává v katalogu ECSS.</summary>
    internal sealed record AnatomyRow(
        string Group, string Variant, string? Entity, string? EntityVariant,
        int ParentRowIndex, int Count, int CountPerObject,
        string[] Functions, bool IsVital, string DefenseCode);

    /// <summary>Všechny generované presety v pořadí podle id.</summary>
    internal static readonly Preset[] All =
    {
        new("clovek", "průměrný člověk", true, new string[] { "humanoid" }, 26645, 1.75, 0.5, 1.55, 1.95, 50, 110, 8, 13150, 2500, 7890, 5, 5, 3156, 200, 125, 8, 3, null, 1.4, 2.03, 2.7, 4.59, 1.45, 1.7, 11, 11, 12, 11, 355, 445, 360, 440, 385, 475, 360, 440, "plny", 2, false, new AnatomyRow[] { new AnatomyRow("trup", "standardni", null, null, -1, 1, 0, new string[] { "obrana" }, true, "kuze"), new AnatomyRow("hlava", "standardni", null, null, -1, 1, 0, new string[] { "smysl" }, true, "kuze"), new AnatomyRow("hlava", "standardni", "oci", null, 1, 0, 2, new string[] { "smysl" }, false, "kuze"), new AnatomyRow("hlava", "standardni", "usi", null, 1, 0, 2, new string[] { "smysl" }, false, "kuze"), new AnatomyRow("hlava", "standardni", "usta", null, 1, 0, 1, new string[] { "utok", "smysl" }, false, "kuze"), new AnatomyRow("koncetina", "ruka", null, null, -1, 2, 0, new string[] { "uchop", "utok" }, false, "kuze"), new AnatomyRow("koncetina", "noha", null, null, -1, 2, 0, new string[] { "pohyb", "utok" }, false, "kuze") }),
        new("jelen_evropsky", "jelen evropský", false, new string[] { "lovna_zver", "makrosmatik" }, 3833, 1.1, 1.4, 1.2, 1.5, 120, 300, 8, 27000, 12000, 25380, 5, 21, 10152, 310, 40, 15, 40, null, 1.4, 3.08, 6, 9.3, 2.2, 1.55, 14, 11, 1, 15, 441.5263, 531.5263, 349.9812, 429.9812, 56.91, 146.91, 494.4563, 574.4563, "zadny", 0, false, new AnatomyRow[] { new AnatomyRow("trup", "standardni", null, null, -1, 1, 0, new string[] { "obrana" }, true, "srst"), new AnatomyRow("hlava", "standardni", null, null, -1, 1, 0, new string[] { "smysl" }, true, "srst"), new AnatomyRow("hlava", "standardni", "oci", null, 1, 0, 2, new string[] { "smysl" }, false, "srst"), new AnatomyRow("hlava", "standardni", "usi", null, 1, 0, 2, new string[] { "smysl" }, false, "srst"), new AnatomyRow("hlava", "standardni", "usta", null, 1, 0, 1, new string[] { "smysl" }, false, "srst"), new AnatomyRow("hlava", "standardni", "parohy", null, 1, 0, 2, new string[] { "utok", "obrana" }, false, "zadna"), new AnatomyRow("koncetina", "noha", null, null, -1, 4, 0, new string[] { "pohyb", "utok" }, false, "srst"), new AnatomyRow("ocas", "dlouhy", null, null, -1, 1, 0, new string[] {  }, false, "srst") }),
        new("vlk_obecny", "vlk obecný", false, new string[] { "dravec", "hrozba", "makrosmatik" }, 2008, 0.8, 1.1, 0.7, 0.95, 25, 55, 8, 16300, 2400, 44010, 5, 24, 26406, 250, 150, 25, 120, null, 1.4, 2.38, 6.5, 10.4, 1.7, 1.6, 11, 12, 1, 15, 369.4912, 459.4912, 394.6804, 474.6804, 113.24, 203.24, 502.1658, 582.1658, "castecny", 1, false, new AnatomyRow[] { new AnatomyRow("trup", "standardni", null, null, -1, 1, 0, new string[] { "obrana" }, true, "srst"), new AnatomyRow("hlava", "standardni", null, null, -1, 1, 0, new string[] { "smysl" }, true, "srst"), new AnatomyRow("hlava", "standardni", "oci", null, 1, 0, 2, new string[] { "smysl" }, false, "srst"), new AnatomyRow("hlava", "standardni", "usi", null, 1, 0, 2, new string[] { "smysl" }, false, "srst"), new AnatomyRow("hlava", "standardni", "usta", null, 1, 0, 1, new string[] { "uchop", "utok" }, false, "srst"), new AnatomyRow("koncetina", "noha", null, null, -1, 4, 0, new string[] { "pohyb", "utok" }, false, "srst"), new AnatomyRow("ocas", "dlouhy", null, null, -1, 1, 0, new string[] {  }, false, "srst") }),
        new("zajic_polni", "zajíc polní", false, new string[] { "lovna_zver", "samotar", "makrosmatik" }, 913, 0.35, 0.5, 0.25, 0.4, 2.5, 6.5, 8, 3200, 1000, 284.8, 3, 1.34, 684, 340, 35, 20, 18, null, 0.8, 1.8, 8.4, 12.012, 2.25, 1.43, 2, 9, 1, 15, 13.9333, 103.9333, 262.6882, 342.6882, 33.26, 123.26, 499.6952, 579.6952, "zadny", 0, false, new AnatomyRow[] { new AnatomyRow("trup", "standardni", null, null, -1, 1, 0, new string[] { "obrana" }, true, "srst"), new AnatomyRow("hlava", "standardni", null, null, -1, 1, 0, new string[] { "smysl" }, true, "srst"), new AnatomyRow("hlava", "standardni", "oci", null, 1, 0, 2, new string[] { "smysl" }, false, "srst"), new AnatomyRow("hlava", "standardni", "usi", null, 1, 0, 2, new string[] { "smysl" }, false, "srst"), new AnatomyRow("hlava", "standardni", "usta", null, 1, 0, 1, new string[] { "smysl" }, false, "srst"), new AnatomyRow("koncetina", "noha", null, null, -1, 4, 0, new string[] { "pohyb", "utok" }, false, "srst"), new AnatomyRow("ocas", "kratky", null, null, -1, 1, 0, new string[] {  }, false, "srst") }),
    };
}
