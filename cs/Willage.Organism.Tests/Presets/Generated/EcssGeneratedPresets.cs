// Generováno z ECSS, needitovat ručně. Ruční přepis odhalí kontrola regenerace.
// Model ecss-model-1a-2, katalog ecss-katalog-1a-3, odchylky ecss-odchylky-willage-1, adaptér ecss-adapter-willage-1b-2.
// Otisk vstupů 4db098abd7eab266d38c82403248fbf6704ea422b9fcf2b9398c1775fe31e7d3.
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
        new("clovek", "průměrný člověk", true, 1.4, 2.03, 2.7, 4.59, 1.45, 1.7, 3, 11, 11, 12, 11, 355, 445, 360, 440, 385, 475, 360, 440),
        new("jelen_evropsky", "jelen evropský", false, 1.4, 3.08, 6, 9.3, 2.2, 1.55, 40, 14, 11, 1, 15, 441.5263, 531.5263, 349.9812, 429.9812, 56.91, 146.91, 494.4563, 574.4563),
        new("vlk_obecny", "vlk obecný", false, 1.4, 2.38, 6.5, 10.4, 1.7, 1.6, 120, 11, 12, 1, 15, 369.4912, 459.4912, 394.6804, 474.6804, 113.24, 203.24, 502.1658, 582.1658),
        new("zajic_polni", "zajíc polní", false, 0.8, 1.8, 8.4, 12.012, 2.25, 1.43, 18, 2, 9, 1, 15, 13.9333, 103.9333, 262.6882, 342.6882, 33.26, 123.26, 499.6952, 579.6952),
    };
}
