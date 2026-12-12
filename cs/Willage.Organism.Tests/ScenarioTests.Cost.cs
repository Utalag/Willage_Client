using Willage.Organism.Decision;
using Willage.Organism.Needs;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

/// <summary>
/// Testy ceny jako váženého průměru složek (OPEN.15, rozhodnutí Jana 12. 12. 2026):
/// výchozí vyrovnané váhy 1, 1, 1, nulový součet vah, horní mez ceny 1,0
/// a skutečné vítězství Hunt a Eat s výchozí konfigurací.
/// </summary>
public static partial class ScenarioTests
{
    static void WeightedCostTests()
    {
        T.Section("M06 řez 2B: cena jako vážený průměr složek, výchozí vyrovnané váhy");
        var config = DecisionConfiguration.Default;
        T.Is(config.CostWeightTime == 1 && config.CostWeightFatigue == 1 && config.CostWeightMaterial == 1,
            "výchozí váhy ceny jsou vyrovnané 1, 1, 1");
        T.Is(Math.Abs(config.WeightedCost(0.5, 0.5, 0) - 1.0 / 3) < 1e-12
            && Math.Abs(config.WeightedCost(0.2, 0.1, 0.3) - 0.2) < 1e-12,
            "cena je prostý průměr složek při vyrovnaných vahách");
        var weighted = new DecisionConfiguration(new[] { ActivityCatalog.DefinitionFor(ActivityIds.Idle) },
            costWeightTime: 2, costWeightFatigue: 1, costWeightMaterial: 1);
        T.Is(Math.Abs(weighted.WeightedCost(1, 0, 0) - 0.5) < 1e-12
            && Math.Abs(weighted.WeightedCost(0, 1, 1) - 0.5) < 1e-12,
            "cena respektuje nerovné váhy: (2×1 + 0 + 0) / 4 = 0,5");

        // c) Nulový součet vah dává cenu 0, i v hodnocení kandidáta.
        var zero = new DecisionConfiguration(new[]
        {
            ActivityCatalog.DefinitionFor(ActivityIds.Eat),
            ActivityCatalog.DefinitionFor(ActivityIds.Idle),
        }, costWeightTime: 0, costWeightFatigue: 0, costWeightMaterial: 0);
        T.Is(zero.WeightedCost(1, 1, 1) == 0 && zero.WeightedCost(0.3, 0.2, 0.1) == 0,
            "nulový součet vah (0, 0, 0) dává cenu 0 a ne NaN");
        {
            var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
            var world = new WorldQueryStub();
            world.AddResource(ResourceKind.Food, "pastvina", 10, 0);
            var (_, decision, _) = BuildWolf(sink, hunger: 80, world: world, configuration: zero);
            decision.SelectIntent(0);
            var eat = TraceFind(decision.GetDecisionTrace(0)!.Value, ActivityIds.Eat);
            var priority = 0.8 * (1 / (1 + 10.0 / 25));
            T.Is(eat is { } e && Math.Abs(e.Score - priority) < 1e-9
                && decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Eat,
                "při nulových vahách je skóre rovné samotné prioritě");
        }

        // d) Všechny složky 1,0 a libovolné kladné váhy drží cenu přesně na 1,0.
        var worst = true;
        foreach (var (wt, wf, wm) in new[]
        {
            (1.0, 1.0, 1.0), (0.1, 0.1, 0.1), (0.1, 1.0, 7.0), (1e-9, 1e-9, 1e-9), (1e6, 3.3, 0.7),
            (0.3, 0.6, 0.1), (123.456, 0.001, 9.9),
        })
        {
            var c = new DecisionConfiguration(new[] { ActivityCatalog.DefinitionFor(ActivityIds.Idle) },
                costWeightTime: wt, costWeightFatigue: wf, costWeightMaterial: wm);
            worst &= c.WeightedCost(1, 1, 1) == 1.0 && c.WeightedCost(0, 0, 0) == 0.0;
        }
        T.Is(worst, "všechny složky 1,0 a libovolné kladné váhy drží cenu na 1,0, nulové složky na 0,0");
        {
            var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
            var world = new WorldQueryStub();
            world.AddResource(ResourceKind.Food, "pastvina", 0, 0);
            var maxCost = new DecisionConfiguration(new[]
            {
                new ActivityDefinition(ActivityIds.Eat, NeedId.Hunger, TriggerKind.Need, "NEED.Hunger",
                    "WF.Eat", TargetKind.Point, ResourceKind.Food, costTime: 1, costFatigue: 1, costMaterial: 1),
                ActivityCatalog.DefinitionFor(ActivityIds.Idle),
            }, costWeightTime: 5, costWeightFatigue: 0.2, costWeightMaterial: 3);
            var (_, decision, _) = BuildWolf(sink, hunger: 100, world: world, configuration: maxCost);
            decision.SelectIntent(0);
            var eat = TraceFind(decision.GetDecisionTrace(0)!.Value, ActivityIds.Eat);
            T.Is(eat is { } e && Math.Abs(e.Score - (1.0 - 1.0)) < 1e-9,
                "skóre kandidáta s cenou 1,0 je priorita minus přesně 1,0");
        }

        // a) Hunt vyhrává s výchozí konfigurací.
        {
            var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
            var perception = new StubPerception
            {
                Perceived = new[] { new PerceivedEntity("jelen-1", 0.9, RelationKind.Unlisted) },
            };
            var world = new WorldQueryStub();
            world.AddEntity("jelen-1", 10, 0, WorldEntityKind.Prey);
            var (_, decision, _) = BuildWolf(sink, perception: perception, hunger: 80, world: world,
                configuration: DecisionConfiguration.Default);
            decision.SelectIntent(0);
            var hunt = TraceFind(decision.GetDecisionTrace(0)!.Value, ActivityIds.Hunt);
            var expected = 0.8 * (1 / (1 + 10.0 / 25)) - 1.0 / 3;
            T.Is(decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Hunt
                && hunt is { Admissible: true, Selected: true } h && Math.Abs(h.Score - expected) < 1e-9 && h.Score > 0,
                "ACT.Hunt s výchozí konfigurací má kladné skóre a vyhrává");
        }

        // b) Eat na 10 m vyhrává s výchozí konfigurací.
        {
            var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
            var world = new WorldQueryStub();
            world.AddResource(ResourceKind.Food, "pastvina", 10, 0);
            var (_, decision, _) = BuildWolf(sink, hunger: 80, world: world,
                configuration: DecisionConfiguration.Default);
            decision.SelectIntent(0);
            var eat = TraceFind(decision.GetDecisionTrace(0)!.Value, ActivityIds.Eat);
            var expected = 0.8 * (1 / (1 + 10.0 / 25)) - 0.2;
            T.Is(decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Eat
                && eat is { Admissible: true, Selected: true } e && Math.Abs(e.Score - expected) < 1e-9 && e.Score > 0,
                "ACT.Eat na 10 m s výchozí konfigurací má kladné skóre a vyhrává");
        }
    }
}
