using Willage.Organism.Decision;
using Willage.Organism.Needs;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

/// <summary>
/// Doplňkové testy auditu řezu 2B: nepřerušitelný záměr do plánovaného konce,
/// totožnost cíle Bod podle ResourceId (stejný zdroj jinde, jiný zdroj na stejném
/// místě, uložení a obnovení, UpdateTarget), odložený záměr se známou potřebou
/// a nulovou naléhavostí a zachování důvodu vyřazení pod vrstvou L2.
/// </summary>
public static partial class ScenarioTests
{
    static void Audit2BTests()
    {
        T.Section("M06 řez 2B audit: nepřerušitelný záměr drží do plánovaného konce");
        foreach (var interruptible in new[] { false, true })
        {
            var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
            var world = FoodWorld();
            world.AddResource(ResourceKind.Water, "potok", 100, 0);
            var config = new DecisionConfiguration(new[]
            {
                new ActivityDefinition(ActivityIds.Eat, NeedId.Hunger, TriggerKind.Need, "NEED.Hunger",
                    "WF.Eat", TargetKind.Point, ResourceKind.Food, costTime: 0.2, costFatigue: 0.1,
                    costMaterial: 0.3, plannedTicks: 50, interruptible: interruptible),
                ActivityCatalog.DefinitionFor(ActivityIds.Drink),
                ActivityCatalog.DefinitionFor(ActivityIds.Idle),
            });
            var (_, decision, _) = BuildWolf(sink, hunger: 80, thirst: 80, world: world, configuration: config);
            decision.SelectIntent(0);
            var state = decision.ExportState();
            T.Is(decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Eat
                && state.PlannedTicks == 50 && state.ActionInterruptible == interruptible,
                $"výchozí Eat s planned_ticks 50 a příznakem přerušitelnosti {interruptible} uloženým ve stavu");
            world.RemoveResource("pastvina");
            world.AddResource(ResourceKind.Food, "pastvina", 100, 0);
            world.RemoveResource("potok");
            world.AddResource(ResourceKind.Water, "potok", 1, 0);
            decision.SelectIntent(10);
            var drink = TraceFind(decision.GetDecisionTrace(10)!.Value, ActivityIds.Drink);
            if (!interruptible)
            {
                T.Is(decision.GetCurrentIntent(10)?.ActivityId == ActivityIds.Eat
                    && drink is { Admissible: true, Rejection: RejectionReason.CommitmentHeld },
                    "nepřerušitelný Eat drží před plánovaným koncem i proti lepšímu Drink (CommitmentHeld)");
                decision.SelectIntent(49);
                T.Is(decision.GetCurrentIntent(49)?.ActivityId == ActivityIds.Eat,
                    "nepřerušitelný Eat drží i v posledním tiku před plánovaným koncem");
                decision.SelectIntent(50);
                T.Is(decision.GetCurrentIntent(50)?.ActivityId == ActivityIds.Drink,
                    "po plánovaném konci nepřerušitelný záměr závazek nedrží, vyhraje Drink");
            }
            else
            {
                T.Is(decision.GetCurrentIntent(10)?.ActivityId == ActivityIds.Drink,
                    "kontrola: přerušitelný Eat se stejnou plánovanou délkou nedrží, vyhraje Drink");
            }
        }
        {
            // Vrstva L2 nepřerušitelný záměr přeruší (X6).
            var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
            var config = new DecisionConfiguration(new[]
            {
                new ActivityDefinition(ActivityIds.Eat, NeedId.Hunger, TriggerKind.Need, "NEED.Hunger",
                    "WF.Eat", TargetKind.Point, ResourceKind.Food, plannedTicks: 500, interruptible: false),
                ActivityCatalog.DefinitionFor(ActivityIds.Idle),
            });
            var (_, decision, needs) = BuildWolf(sink, fatiguePoints: 54, hunger: 80,
                world: FoodWorld(), configuration: config);
            decision.Update(0);
            needs.AddFatigue(1, 18);
            decision.Update(10);
            T.Is(decision.GetCurrentIntent(10)?.ActivityId == ActivityIds.Rest
                && decision.ExportState().DeferredAction == ActivityIds.Eat,
                "L2 přeruší nepřerušitelný Eat před plánovaným koncem, Eat je odložený");
        }

        T.Section("M06 řez 2B audit: totožnost cíle Bod podle ResourceId");
        {
            var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
            var world = FoodWorld();
            var (_, decision, _) = BuildWolf(sink, hunger: 80, world: world, configuration: EatOnly);
            decision.SelectIntent(0);
            var scoreAtSelection = decision.ExportState().ScoreAtSelection;
            T.Is(decision.ExportState().CurrentTarget.ResourceId == "pastvina",
                "aktuální záměr Eat nese ResourceId zdroje");
            var selectedBefore = Events(sink).Count(r => r.EventId == DecisionEvents.IntentSelected);
            // Tentýž zdroj na jiných souřadnicích: tentýž cíl, žádný duplikát ani nový výběr.
            world.RemoveResource("pastvina");
            world.AddResource(ResourceKind.Food, "pastvina", 2, 0);
            decision.SelectIntent(10);
            var trace = decision.GetDecisionTrace(10)!.Value;
            var eats = 0;
            var currentOrigin = false;
            for (var i = 0; i < trace.CandidateCount; i++)
            {
                if (trace.GetCandidate(i).ActivityId != ActivityIds.Eat) continue;
                eats++;
                currentOrigin |= trace.GetCandidate(i).Origin == CandidateOrigin.Current;
            }
            T.Is(eats == 1 && currentOrigin
                && Events(sink).Count(r => r.EventId == DecisionEvents.IntentSelected) == selectedBefore
                && decision.ExportState().ScoreAtSelection == scoreAtSelection,
                "stejný ResourceId na jiném místě: jeden kandidát s původem Current, záměr se nemění");
            // Jiný zdroj na stejném místě jako běžící cíl: jiný cíl.
            world.RemoveResource("pastvina");
            world.AddResource(ResourceKind.Food, "pastvina-2", 2, 0);
            decision.SelectIntent(20);
            trace = decision.GetDecisionTrace(20)!.Value;
            eats = 0;
            for (var i = 0; i < trace.CandidateCount; i++)
                if (trace.GetCandidate(i).ActivityId == ActivityIds.Eat) eats++;
            T.Is(eats == 2, "jiný ResourceId na stejném místě je jiný cíl: dva kandidáti Eat");

            // Uložení a obnovení ResourceId.
            var exported = decision.ExportState();
            var (_, restored, _) = BuildWolf(new BufferedDecisionLogSink(64), hunger: 80,
                world: FoodWorld(), configuration: EatOnly);
            restored.ImportState(exported);
            T.Is(restored.ExportState().CurrentTarget.ResourceId == exported.CurrentTarget.ResourceId
                && exported.CurrentTarget.ResourceId.Length > 0,
                "ResourceId cíle se uloží a obnoví přes ExportState a ImportState");

            // UpdateTarget bodem bez id zdroje id zdroje nemaže.
            var id = decision.ExportState().CurrentTarget.ResourceId;
            decision.UpdateTarget(21, IntentTarget.Point(3, 0));
            var target = decision.ExportState().CurrentTarget;
            T.Is(target.ResourceId == id && target.X == 3, "UpdateTarget bodem bez id zdroje zachová ResourceId");
        }

        T.Section("M06 řez 2B audit: odložený záměr se známou potřebou a nulovou naléhavostí");
        {
            var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
            var (decision, needs) = WolfRestingWithDeferredEat(sink);
            needs.SatisfyNeed(11, NeedId.Hunger, 100);
            needs.Sleep(11, 24);
            decision.Update(20);
            var trace = decision.GetDecisionTrace(20)!.Value;
            TraceCandidate? deferred = null;
            for (var i = 0; i < trace.CandidateCount; i++)
                if (trace.GetCandidate(i).Origin == CandidateOrigin.Deferred) deferred = trace.GetCandidate(i);
            T.Is(needs.GetUrgency(NeedId.Hunger) == 0
                && deferred is { Admissible: false, Rejection: RejectionReason.TriggerNotMet, Score: 0 }
                && decision.GetCurrentIntent(20)?.ActivityId == ActivityIds.Idle,
                "nasycený odložený Eat vyřadí TriggerNotMet, vyhraje Idle (potřeba je naplněná)");
        }

        T.Section("M06 řez 2B audit: vrstva L2 zachová skutečný důvod vyřazení");
        {
            var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
            var perception = new StubPerception
            {
                Perceived = new[] { new PerceivedEntity("jelen-1", 0.9, RelationKind.Unlisted) },
            };
            var world = new WorldQueryStub();
            world.AddEntity("jelen-1", 5, 0, WorldEntityKind.Prey);
            world.AddResource(ResourceKind.Water, "potok", 1, 0);
            var (_, decision, _) = BuildWolf(sink, fatiguePoints: 72, perception: perception, hunger: 80,
                thirst: 80, world: world, configuration: PredatorConfig);
            decision.SetHuntPauseUntil(6000);
            decision.SelectIntent(0);
            var trace = decision.GetDecisionTrace(0)!.Value;
            var hunt = TraceFind(trace, ActivityIds.Hunt);
            var drink = TraceFind(trace, ActivityIds.Drink);
            T.Is(trace.Layer == DecisionLayer.Layer2ForcedRest
                && hunt is { Admissible: false, Rejection: RejectionReason.HuntPaused }
                && drink is { Admissible: true, Selected: false, Rejection: RejectionReason.LayerOverride },
                "pod L2 má nepřípustný Hunt dál HuntPaused, přípustný Drink LayerOverride");
        }
    }
}
