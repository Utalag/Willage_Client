// Generováno z ECSS, needitovat ručně. Ruční přepis odhalí kontrola regenerace.
// Model ecss-model-1a-1, katalog ecss-katalog-1a-1, odchylky ecss-odchylky-willage-1, adaptér ecss-adapter-willage-1b-1.
// Otisk vstupů 4b202abf07fda9eb29802b7c6be00159933bba8262f8c5ab09801cf33583ea15.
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
        int? StrengthPreview, int? EndurancePreview, int? IntelligencePreview, int? BaseMobilityPreview);

    /// <summary>Všechny generované presety v pořadí podle id.</summary>
    internal static readonly Preset[] All =
    {
        new("clovek", "průměrný člověk", true, 1.4, 2.03, 2.7, 4.59, 1.45, 1.6999999999999997, 3, 11, 11, 12, 11),
        new("jelen_evropsky", "jelen evropský", false, 1.4, 3.08, 6, 9.3, 2.2, 1.55, 40, 14, 11, 4, 15),
        new("vlk_obecny", "vlk obecný", false, 1.4, 2.38, 6.5, 10.4, 1.7, 1.6, 120, 11, 12, 5, 15),
        new("zajic_polni", "zajíc polní", false, 0.8, 1.8, 8.4, 12.012, 2.25, 1.43, 18, 2, 9, 3, 15),
    };
}
