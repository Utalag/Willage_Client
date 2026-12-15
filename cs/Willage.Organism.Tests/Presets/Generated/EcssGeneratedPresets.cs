// Generováno z ECSS, needitovat ručně. Ruční přepis odhalí kontrola regenerace.
// Model ecss-model-1a-2, katalog ecss-katalog-1a-2, odchylky ecss-odchylky-willage-1, adaptér ecss-adapter-willage-1b-1.
// Otisk vstupů c90a0851581c35e7c1cb6c18e8ca0fb662e0104e3d010ab47cd44ce5e7dd0306.
// Hodnoty jsou pracovní odhady kalibrace, stupně jen nezávazný náhled pro porovnání s pravidly.
namespace Willage.Organism.Tests.Presets.Generated;

/// <summary>Generované výchozí hodnoty ECSS pro testy Organismu, bez změny veřejného povrchu.</summary>
internal static class EcssGeneratedPresets
{
    /// <summary>Jeden generovaný preset druhu.</summary>
    internal sealed record Preset(
        string SpeciesId, string Name, bool IsHumanoid,
        double? WalkSpeedMS, double? TrotSpeedMS, double? RunSpeedMS, double? SprintSpeedMS,
        double? TrotSpeedMult, double? SprintSpeedMult, double? SmellInputRadiusM,
        int? StrengthPreview, int? EndurancePreview, int? IntelligencePreview, int? BaseMobilityPreview,
        double? StrengthRangeMin, double? StrengthRangeMax,
        double? EnduranceRangeMin, double? EnduranceRangeMax,
        double? IntelligenceRangeMin, double? IntelligenceRangeMax,
        double? GroundMovementRangeMin, double? GroundMovementRangeMax);

    /// <summary>Všechny generované presety v pořadí podle id.</summary>
    internal static readonly Preset[] All =
    {
        new("clovek", "průměrný člověk", true, 1.4, 2.03, 2.7, 4.59, 1.45, 1.6999999999999997, 3, 11, 11, 12, 11, 355, 445, 360, 440, 384.9999993629631, 474.9999993629631, 360, 440),
        new("jelen_evropsky", "jelen evropský", false, 1.4, 3.08, 6, 9.3, 2.2, 1.55, 40, 14, 11, 4, 15, 441.5263104842119, 531.5263104842119, 349.9811851099241, 429.9811851099241, 56.910000000000025, 146.91000000000003, 494.45633479397134, 574.4563347939713),
        new("vlk_obecny", "vlk obecný", false, 1.4, 2.38, 6.5, 10.4, 1.7, 1.6, 120, 11, 12, 5, 15, 369.49122666408164, 459.49122666408164, 394.68044704827383, 474.68044704827383, 113.24000000000004, 203.24000000000004, 502.1658105769327, 582.1658105769327),
        new("zajic_polni", "zajíc polní", false, 0.8, 1.8, 8.4, 12.012, 2.25, 1.43, 18, 2, 9, 3, 15, 13.933333333333337, 103.93333333333334, 262.68816937499435, 342.68816937499435, 33.26000000000002, 123.26000000000002, 499.6952463054188, 579.6952463054188),
    };
}
