using Willage.Organism.Decision;
using Willage.Organism.Needs;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

/// <summary>
/// Scénáře řezu 2 větve 2B: SCN.05 kandidáti a utilita, SCN.06 nepřípustnost
/// a závazek, plus jednotkové testy EvaluateCandidates a odloženého skóre.
/// Aserce nad logem a stavem, determinismus hashem celého logu ze dvou běhů.
/// Hodnoty nastavení jsou pracovní data konfigurace, ne skryté konstanty.
/// </summary>
public static partial class ScenarioTests
{
    /// <summary>
    /// Konfigurace dravce pro SCN.05 a SCN.06: Hunt, Drink, Rest, Idle,
    /// výchozí vyrovnané váhy ceny a half_distance 100 m jako pracovní data
    /// (Hunt s cenou 1/3 vyhraje na 50 m jen při dostatečně velkém dosahu).
    /// </summary>
    static DecisionConfiguration PredatorConfig => new(new[]
    {
        ActivityCatalog.DefinitionFor(ActivityIds.Hunt),
        ActivityCatalog.DefinitionFor(ActivityIds.Drink),
        ActivityCatalog.DefinitionFor(ActivityIds.Rest),
        ActivityCatalog.DefinitionFor(ActivityIds.Idle),
    }, halfDistanceM: 100);

    static TraceCandidate? TraceFind(DecisionTrace trace, string activityId)
    {
        for (var i = 0; i < trace.CandidateCount; i++)
            if (trace.GetCandidate(i).ActivityId == activityId) return trace.GetCandidate(i);
        return null;
    }

    static BufferedDecisionLogSink Scn05()
    {
        var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
        var perception = new StubPerception
        {
            Perceived = new[] { new PerceivedEntity("jelen-1", 0.9, RelationKind.Unlisted) },
        };
        var world = new WorldQueryStub();
        world.AddEntity("jelen-1", 50, 0, WorldEntityKind.Prey);
        world.AddResource(ResourceKind.Water, "potok", 10, 0);
        // Hlad 0,8, žízeň 0,2, kořist 50 m, voda 10 m, únava Rested, pauza neplatí.
        var (_, decision, _) = BuildWolf(sink, perception: perception, hunger: 80, thirst: 20,
            world: world, configuration: PredatorConfig);
        decision.SelectIntent(0);
        var trace = decision.GetDecisionTrace(0)!.Value;
        var hunt = TraceFind(trace, ActivityIds.Hunt);
        var drink = TraceFind(trace, ActivityIds.Drink);
        Is(hunt is { Admissible: true, Selected: true, Trigger: TriggerKind.Need, TriggerSource: "NEED.Hunger" }
            && hunt.Value.Target.Id == "jelen-1",
            "SCN.05 Hunt sestavený v M06 zvítězil, spouštěč a zdroj podle potřeby");
        Is(drink is { Admissible: true, Selected: false, Rejection: RejectionReason.LowerScore, TriggerSource: "NEED.Thirst" }
            && drink.Value.Target.ResourceId == "potok",
            "SCN.05 Drink prohrál na nižší skóre, cíl nese id zdroje vody");
        Is(hunt is { } h && Math.Abs(h.DistanceFactor - 1 / (1 + 50.0 / 100)) < 1e-9
            && drink is { } d && Math.Abs(d.DistanceFactor - 1 / (1 + 10.0 / 100)) < 1e-9,
            "SCN.05 faktory vzdálenosti ze skutečných vzdáleností 50 m a 10 m");
        var huntScore = 0.8 * (1 / (1 + 50.0 / 100)) - (0.5 + 0.5 + 0) / 3;
        var drinkScore = 0.2 * (1 / (1 + 10.0 / 100)) - (0.1 + 0.05 + 0.1) / 3;
        Is(hunt is { } h2 && Math.Abs(h2.Score - huntScore) < 1e-9
            && h2.CostTime == 0.5 && h2.CostFatigue == 0.5 && h2.CostWeightTime == 1
            && drink is { } d2 && Math.Abs(d2.Score - drinkScore) < 1e-9 && huntScore > drinkScore,
            "SCN.05 skóre má složky a cenu jako vážený průměr s vahami v záznamu");
        var intent = decision.GetCurrentIntent(0);
        Is(intent?.ActivityId == ActivityIds.Hunt && intent.Value.Target.Id == "jelen-1"
            && intent.Value.WorkflowId == "WF.Hunt" && intent.Value.WorkflowStep == "ST.Hunt.hlad",
            "SCN.05 aktuální záměr Hunt, cíl kořist, workflow WF.Hunt krok ST.Hunt.hlad");
        Is(Decisions(sink)[^1].Layer == DecisionLayer.Layer3Utility
            && Decisions(sink)[^1].SelectedActivityId == ActivityIds.Hunt,
            "SCN.05 rozhodnutí vrstvy L3 v logu");
        return sink;
    }

    static BufferedDecisionLogSink Scn06()
    {
        var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);

        // Pauza po honu: Hunt vyřazen přípustností, zvolí se Drink.
        {
            var perception = new StubPerception
            {
                Perceived = new[] { new PerceivedEntity("jelen-1", 0.9, RelationKind.Unlisted) },
            };
            var world = new WorldQueryStub();
            world.AddEntity("jelen-1", 50, 0, WorldEntityKind.Prey);
            world.AddResource(ResourceKind.Water, "potok", 10, 0);
            var (_, decision, _) = BuildWolf(sink, perception: perception, hunger: 80, thirst: 20,
                world: world, configuration: PredatorConfig);
            decision.SetHuntPauseUntil(6000);
            decision.SelectIntent(0);
            var trace = decision.GetDecisionTrace(0)!.Value;
            var hunt = TraceFind(trace, ActivityIds.Hunt);
            Is(hunt is { Admissible: false, Rejection: RejectionReason.HuntPaused, Score: 0 },
                "SCN.06 Hunt během pauzy vyřazen přípustností s důvodem HuntPaused");
            Is(decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Drink,
                "SCN.06 během pauzy se zvolí další přípustný kandidát Drink");
        }

        // Závazek: běžící Eat drží před uplynutím commitment_ticks i proti lepšímu
        // Drink, po uplynutí se záměr vymění.
        {
            var world = FoodWorld();
            world.AddResource(ResourceKind.Water, "potok", 100, 0);
            var eatDrink = new DecisionConfiguration(new[]
            {
                new ActivityDefinition(ActivityIds.Eat, NeedId.Hunger, TriggerKind.Need,
                    "NEED.Hunger", "WF.Eat", TargetKind.Point, ResourceKind.Food,
                    costTime: 0.2, costFatigue: 0.1, costMaterial: 0.3, continuationCostFactor: 1),
                ActivityCatalog.DefinitionFor(ActivityIds.Drink),
                ActivityCatalog.DefinitionFor(ActivityIds.Idle),
            });
            var (_, decision, _) = BuildWolf(sink, hunger: 80, thirst: 80, world: world,
                configuration: eatDrink, parameters: new DecisionParameters { CommitmentTicks = 100 });
            decision.SelectIntent(0);
            Is(decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Eat,
                "SCN.06 závazek: výchozí záměr Eat");
            // Zdroj potravy se vzdálí, Eat má záporné skóre a Drink je lepší,
            // ale závazek ještě neuplynul.
            world.RemoveResource("pastvina");
            world.AddResource(ResourceKind.Food, "pastvina", 100, 0);
            world.RemoveResource("potok");
            world.AddResource(ResourceKind.Water, "potok", 1, 0);
            decision.SelectIntent(10);
            var trace = decision.GetDecisionTrace(10)!.Value;
            var drink = TraceFind(trace, ActivityIds.Drink);
            Is(decision.GetCurrentIntent(10)?.ActivityId == ActivityIds.Eat
                && drink is { Rejection: RejectionReason.CommitmentHeld },
                "SCN.06 běžící záměr drží před uplynutím závazku, konkurent CommitmentHeld");
            decision.SelectIntent(100);
            Is(decision.GetCurrentIntent(100)?.ActivityId == ActivityIds.Drink,
                "SCN.06 po uplynutí závazku se záměr vymění na Drink");
        }

        // Hystereze: konkurent lepší než aktuální skóre, ale nepřekoná
        // score_at_selection, záměr drží; po překonání prahu se vymění.
        {
            var world = FoodWorld(1);
            world.AddResource(ResourceKind.Water, "potok", 100, 0);
            var eatDrink = new DecisionConfiguration(new[]
            {
                new ActivityDefinition(ActivityIds.Eat, NeedId.Hunger, TriggerKind.Need,
                    "NEED.Hunger", "WF.Eat", TargetKind.Point, ResourceKind.Food,
                    costTime: 0.2, costFatigue: 0.1, costMaterial: 0.3, continuationCostFactor: 1),
                new ActivityDefinition(ActivityIds.Drink, NeedId.Thirst, TriggerKind.Need,
                    "NEED.Thirst", "WF.Drink", TargetKind.Point, ResourceKind.Water),
                ActivityCatalog.DefinitionFor(ActivityIds.Idle),
            });
            var (_, decision, _) = BuildWolf(sink, hunger: 80, thirst: 80, world: world,
                configuration: eatDrink);
            decision.SelectIntent(0);
            var scoreAtSelection = decision.ExportState().ScoreAtSelection;
            Is(decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Eat && scoreAtSelection > 0,
                "SCN.06 hystereze: výchozí záměr Eat se score_at_selection");
            world.RemoveResource("pastvina");
            world.AddResource(ResourceKind.Food, "pastvina", 5, 0);
            world.RemoveResource("potok");
            world.AddResource(ResourceKind.Water, "potok", 15, 0);
            decision.SelectIntent(10);
            var trace = decision.GetDecisionTrace(10)!.Value;
            var drink = TraceFind(trace, ActivityIds.Drink);
            var eat = TraceFind(trace, ActivityIds.Eat);
            Is(decision.GetCurrentIntent(10)?.ActivityId == ActivityIds.Eat
                && drink is { Rejection: RejectionReason.CommitmentHeld }
                && eat is { } e && drink is { } d && d.Score > e.Score && d.Score <= scoreAtSelection
                && decision.ExportState().ScoreAtSelection == scoreAtSelection,
                "SCN.06 konkurent nepřekoná score_at_selection, záměr drží a práh se nepřepíše");
            world.RemoveResource("potok");
            world.AddResource(ResourceKind.Water, "potok", 1, 0);
            decision.SelectIntent(20);
            Is(decision.GetCurrentIntent(20)?.ActivityId == ActivityIds.Drink,
                "SCN.06 po překonání score_at_selection se záměr vymění na Drink");
        }

        // Remíza: aktuální záměr drží proti stejně dobrému konkurentovi.
        {
            var world = FoodWorld(1);
            world.AddResource(ResourceKind.Water, "potok", 1, 0);
            var noCost = new DecisionConfiguration(new[]
            {
                new ActivityDefinition(ActivityIds.Eat, NeedId.Hunger, TriggerKind.Need,
                    "NEED.Hunger", "WF.Eat", TargetKind.Point, ResourceKind.Food),
                new ActivityDefinition(ActivityIds.Drink, NeedId.Thirst, TriggerKind.Need,
                    "NEED.Thirst", "WF.Drink", TargetKind.Point, ResourceKind.Water),
                ActivityCatalog.DefinitionFor(ActivityIds.Idle),
            });
            var (_, decision, _) = BuildWolf(sink, hunger: 50, thirst: 50, world: world,
                configuration: noCost);
            decision.SelectIntent(0);
            decision.SelectIntent(10);
            var trace = decision.GetDecisionTrace(10)!.Value;
            var drink = TraceFind(trace, ActivityIds.Drink);
            Is(decision.GetCurrentIntent(10)?.ActivityId == ActivityIds.Eat
                && drink is { Rejection: RejectionReason.CommitmentHeld },
                "SCN.06 při remíze drží aktuální záměr");
        }

        // Práh proti Idle: přípustný kandidát se skóre menším nebo rovným 0 prohrává.
        {
            var world = new WorldQueryStub();
            world.AddResource(ResourceKind.Food, "pastvina", 100, 0);
            var (_, decision, _) = BuildWolf(sink, hunger: 10, world: world, configuration: EatOnly);
            decision.SelectIntent(0);
            var trace = decision.GetDecisionTrace(0)!.Value;
            var eat = TraceFind(trace, ActivityIds.Eat);
            Is(decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Idle
                && eat is { Admissible: true, Rejection: RejectionReason.NonPositiveScore }
                && eat.Value.Score <= 0,
                "SCN.06 při skóre menším nebo rovným 0 vyhraje Idle, důvod NonPositiveScore");
        }
        return sink;
    }

    /// <summary>
    /// Jednotkové testy 2B: EvaluateCandidates nemění stav a nealokuje, odložený
    /// záměr bez známé potřeby nemá cenu odečtenou dvakrát.
    /// </summary>
    static void UtilityUnitTests()
    {
        T.Section("M06 řez 2B: EvaluateCandidates a odložené skóre");
        var world = FoodWorld();
        world.AddResource(ResourceKind.Water, "potok", 1, 0);
        var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
        var (_, decision, _) = BuildWolf(sink, hunger: 80, thirst: 20, world: world,
            configuration: EatOnly);
        var optionBuffer = new IntentOption[DecisionTrace.MaxCandidates];
        Span<IntentOption> buffer = optionBuffer;
        var count = decision.EvaluateCandidates(0, buffer);
        var stateBefore = decision.ExportState();
        var total = 0;
        var allocated = AllocationProbe.Measure(tick => total += decision.EvaluateCandidates(tick, optionBuffer),
            0, 1_000, 10_000, "EvaluateCandidates");
        var stateAfter = decision.ExportState();
        T.Is(count > 0 && total > 0 && allocated == 0,
            $"EvaluateCandidates nealokuje ({allocated} B)");
        T.Is(stateAfter.CurrentAction == stateBefore.CurrentAction
            && stateAfter.LastDecisionTick == stateBefore.LastDecisionTick
            && sink.Count == 0,
            "EvaluateCandidates nemění stav ani neloguje");
        Span<IntentOption> small = new IntentOption[1];
        var smallCount = decision.EvaluateCandidates(0, small);
        T.Is(smallCount == 1 && small[0].Candidate.ActivityId == ActivityIds.Idle,
            "EvaluateCandidates do malého bufferu zapíše jen to, co se vejde (slot Idle)");

        // Odložený záměr s potřebou mimo profil: deferred_score je skóre po odečtu
        // ceny a použije se přímo, i když definice činnosti nese nenulovou cenu.
        var socialConfig = new DecisionConfiguration(new[]
        {
            new ActivityDefinition("ACT.Social", NeedId.SocialContact, TriggerKind.Need,
                "NEED.SocialContact", "WF.Idle", TargetKind.None,
                costTime: 0.5, costFatigue: 0.5),
            ActivityCatalog.DefinitionFor(ActivityIds.Idle),
        });
        var deferredNeeds = new PotrebyModule(DecisionAssemblyTests.CustomNeeds(),
            ReferenceCreatures.WolfAttributesModule(), 0);
        var deferredDecision = new DecisionModule(deferredNeeds, entityId: "vlk-1",
            logSink: new BufferedDecisionLogSink(64), configuration: socialConfig);
        deferredDecision.ImportState(deferredDecision.ExportState() with
        {
            DeferredAction = "ACT.Social",
            DeferredTarget = IntentTarget.None,
            DeferredScore = 0.7,
        });
        count = deferredDecision.EvaluateCandidates(0, buffer);
        IntentOption? deferred = null;
        for (var i = 0; i < count; i++)
            if (buffer[i].Candidate.Origin == CandidateOrigin.Deferred) deferred = buffer[i];
        T.Is(deferred is { Admissible: true, Selected: true } && deferred.Value.Score == 0.7,
            "odložený záměr bez známé potřeby: deferred_score bez druhého odečtu ceny");
        Audit2BTests();
        WeightedCostTests();
    }
}
