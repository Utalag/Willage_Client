using System.Runtime.CompilerServices;
using Willage.Organism.Decision;
using Willage.Organism.Needs;

namespace Willage.Organism.Tests;

/// <summary>
/// Doplňkové testy řezu 1 po auditu: cesty událostí NotifyEvent, CompleteIntent,
/// CancelIntent, Collapsed jako vstup do L2, čistá obnova odloženého záměru bez
/// testovacího kandidáta a paměťová úspornost tří proudů logu.
/// </summary>
public static partial class ScenarioTests
{
    /// <summary>
    /// Vlk se záměrem Eat přerušeným vrstvou L2: odložený Eat, běžící Rest. Testovací
    /// kandidáti jsou po zvolení Eat zrušení, takže obnovu nic nemaskuje.
    /// </summary>
    static (DecisionModule Decision, PotrebyModule Needs) WolfRestingWithDeferredEat(BufferedDecisionLogSink sink)
    {
        var (_, decision, needs) = BuildWolf(sink, fatiguePoints: 54);
        decision.SetTestCandidates(new[] { EatCandidate() });
        decision.Update(0);
        decision.ClearTestCandidates();
        needs.AddFatigue(1, 18);
        decision.Update(10);
        return (decision, needs);
    }

    static IntentCandidate EatEntityCandidate(string targetId) => new(ActivityIds.Eat, IntentTarget.Entity(targetId, 5, 0),
        CandidateOrigin.Need, TriggerKind.Need, "NEED.Hunger", NeedId.Hunger, 0.8);

    static void EventPathsAndLogMemory()
    {
        T.Section("M06 řez 1: obnova odloženého záměru bez testovacího kandidáta");
        {
            var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
            var (decision, needs) = WolfRestingWithDeferredEat(sink);
            T.Is(decision.GetCurrentIntent(10)?.ActivityId == ActivityIds.Rest
                && decision.ExportState().DeferredAction == ActivityIds.Eat,
                "výchozí stav: běží L2 Rest, odložený Eat");
            needs.Sleep(11, 24);
            decision.Update(20);
            var trace = decision.GetDecisionTrace(20);
            T.Is(decision.GetCurrentIntent(20)?.ActivityId == ActivityIds.Eat, "obnova Eat bez testovacího kandidáta");
            T.Is(trace is { Layer: DecisionLayer.Layer3Utility, SelectedActivityId: ActivityIds.Eat, CandidateCount: 1 }
                && trace.Value.GetCandidate(0).Origin == CandidateOrigin.Deferred && trace.Value.GetCandidate(0).Selected,
                "trace: jediný kandidát s původem Deferred zvítězil");
            T.Is(decision.ExportState().DeferredAction == "", "odložený záměr po obnově prázdný");
        }

        T.Section("M06 řez 1: NotifyEvent WorkflowCompleted");
        {
            var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
            var (decision, needs) = WolfRestingWithDeferredEat(sink);
            needs.Sleep(11, 24);
            var restWorkflow = decision.GetCurrentIntent(11)!.Value.WorkflowId;
            decision.NotifyEvent(15, DecisionEventKind.WorkflowCompleted);
            var events = Events(sink).Where(e => e.Tick == 15).ToList();
            var transitions = Transitions(sink).Where(t => t.Tick == 15).ToList();
            var decisions = Decisions(sink).Where(d => d.Tick == 15).ToList();
            T.Is(events.Count(e => e.EventId == DecisionEvents.IntentCompleted && e.ActivityId == ActivityIds.Rest) == 1,
                "WorkflowCompleted: IntentCompleted pro Rest");
            T.Is(transitions.Count == 2
                && transitions[0] is { TransitionId: "TR.Prehled.19", ToStep: "" } && transitions[0].WorkflowId == restWorkflow
                && transitions[1].ActivityId == ActivityIds.Eat && transitions[1].FromStep == "",
                "WorkflowCompleted: výstup z WF.Rest (TR.Prehled.19) a jediný vstup do workflow Eat");
            T.Is(decisions.Count == 1 && decisions[0].Reason == RecalculationReason.WorkflowCompleted
                && decisions[0].SelectedActivityId == ActivityIds.Eat
                && sink.GetCandidates(decisions[0])[0].Origin == CandidateOrigin.Deferred,
                "WorkflowCompleted: jedno rozhodnutí, obnovený Eat z odloženého kandidáta");
            T.Is(events.Count(e => e.EventId == DecisionEvents.IntentSelected) == 1
                && events.Single(e => e.EventId == DecisionEvents.IntentSelected).ActivityId == ActivityIds.Eat,
                "WorkflowCompleted: jediné IntentSelected (Eat), žádný šum");
            T.Is(!transitions.Any(t => t.TransitionId == "TR.Prehled.20")
                && !decisions.Any(d => d.SelectedActivityId == ActivityIds.Idle),
                "WorkflowCompleted: obnovený záměr se vzápětí neukončí (žádné TR.Prehled.20 ani Idle)");
            T.Is(decision.GetCurrentIntent(15)?.ActivityId == ActivityIds.Eat && decision.ExportState().DeferredAction == "",
                "WorkflowCompleted: běží Eat, odložený záměr spotřebovaný");

            var sink2 = new BufferedDecisionLogSink(ScenarioLogCapacity);
            var (_, decision2, _) = BuildWolf(sink2);
            decision2.SetTestCandidates(new[] { EatCandidate() });
            decision2.Update(0);
            decision2.ClearTestCandidates();
            decision2.NotifyEvent(3, DecisionEventKind.WorkflowCompleted);
            T.Is(Transitions(sink2).Any(t => t.Tick == 3 && t.ActivityId == ActivityIds.Eat && t.TransitionId == "TR.Prehled.20")
                && decision2.GetCurrentIntent(3)?.ActivityId == ActivityIds.Idle
                && Decisions(sink2)[^1].Reason == RecalculationReason.WorkflowCompleted,
                "WorkflowCompleted bez odloženého záměru: výstup TR.Prehled.20 a nové rozhodnutí Idle");
        }

        T.Section("M06 řez 1: NotifyEvent WorkflowFailed a TargetLost");
        {
            var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
            var (_, decision, _) = BuildWolf(sink);
            decision.SetTestCandidates(new[] { EatCandidate() });
            decision.Update(0);
            var eatWorkflow = decision.GetCurrentIntent(0)!.Value.WorkflowId;
            decision.ClearTestCandidates();
            decision.NotifyEvent(2, DecisionEventKind.WorkflowFailed);
            var exit = Transitions(sink).Where(t => t.Tick == 2).ToList();
            T.Is(exit.Count >= 1 && exit[0].WorkflowId == eatWorkflow && exit[0].ToStep == ""
                && exit[0].TransitionId == "TR.Prehled.20" && exit[0].ActivityId == ActivityIds.Eat,
                "WorkflowFailed: výstup z workflow Eat zalogovaný");
            T.Is(Decisions(sink)[^1] is { Tick: 2, Reason: RecalculationReason.WorkflowFailed }
                && decision.GetCurrentIntent(2)?.ActivityId == ActivityIds.Idle,
                "WorkflowFailed: okamžitý přepočet, záměr Idle");
        }
        {
            var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
            var (_, decision, _) = BuildWolf(sink);
            decision.SetTestCandidates(new[] { EatEntityCandidate("mrsina-1") });
            decision.Update(0);
            var eatWorkflow = decision.GetCurrentIntent(0)!.Value.WorkflowId;
            decision.NotifyEvent(2, DecisionEventKind.TargetLost, "jiny-cil");
            T.Is(!Transitions(sink).Any(t => t.Tick == 2) && decision.GetCurrentIntent(2)?.ActivityId == ActivityIds.Eat,
                "TargetLost jiného cíle: workflow se neukončí, záměr běží dál");
            decision.ClearTestCandidates();
            decision.NotifyEvent(3, DecisionEventKind.TargetLost, "mrsina-1");
            var lost = Events(sink).SingleOrDefault(e => e.Tick == 3 && e.EventId == DecisionEvents.TargetLost);
            var exit = Transitions(sink).FirstOrDefault(t => t.Tick == 3 && t.ToStep == "");
            var redecision = Decisions(sink)[^1];
            T.Is(lost.EventId == DecisionEvents.TargetLost && lost.InterruptReason == InterruptReason.TargetLost,
                "TargetLost: událost se zalogovala");
            T.Is(exit.WorkflowId == eatWorkflow && exit.TransitionId == "TR.Prehled.20" && exit.ActivityId == ActivityIds.Eat
                && exit.FromStep != "",
                "TargetLost: výstup z workflow Eat zalogovaný (TR.Prehled.20) jako u WorkflowFailed");
            T.Is(redecision.Tick == 3 && redecision.Reason == RecalculationReason.TargetLost
                && lost.Sequence < exit.Sequence && exit.Sequence < redecision.Sequence,
                "TargetLost: pořadí událost, výstup z workflow, nové rozhodnutí");
            T.Is(decision.GetCurrentIntent(3)?.ActivityId == ActivityIds.Idle, "TargetLost: po ztrátě cíle Idle");
        }

        T.Section("M06 řez 1: NotifyEvent CombatStarted");
        {
            var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
            var (_, decision, _) = BuildWolf(sink);
            decision.SetTestCandidates(new[] { EatCandidate() });
            decision.Update(0);
            decision.NotifyEvent(4, DecisionEventKind.CombatStarted);
            var combat = Events(sink).SingleOrDefault(e => e.Tick == 4 && e.EventId == DecisionEvents.CombatStarted);
            T.Is(combat.InterruptReason == InterruptReason.CombatStarted && combat.ActivityId == ActivityIds.Eat,
                "CombatStarted: událost s běžící činností a důvodem boje");
            T.Is(Decisions(sink)[^1] is { Tick: 4, Reason: RecalculationReason.CombatStarted }
                && combat.Sequence < Decisions(sink)[^1].Sequence,
                "CombatStarted: okamžitý přepočet v témže tiku po události");
            T.Is(decision.GetCurrentIntent(4)?.ActivityId == ActivityIds.Eat && !Transitions(sink).Any(t => t.Tick == 4),
                "CombatStarted v řezu 1 činnost nepřeruší (přerušení bojem je řez 6)");
        }

        T.Section("M06 řez 1: CompleteIntent a CancelIntent");
        {
            var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
            var (decision, _) = WolfRestingWithDeferredEat(sink);
            var restored = decision.CompleteIntent(12);
            T.Is(restored?.ActivityId == ActivityIds.Eat && decision.ExportState().DeferredAction == "",
                "CompleteIntent obnoví odložený Eat");
            T.Is(Events(sink).Any(e => e.Tick == 12 && e.EventId == DecisionEvents.IntentCompleted && e.ActivityId == ActivityIds.Rest)
                && Transitions(sink).Any(t => t.Tick == 12 && t.TransitionId == "TR.Prehled.19")
                && Events(sink).Count(e => e.Tick == 12 && e.EventId == DecisionEvents.IntentSelected) == 1,
                "CompleteIntent: IntentCompleted Rest, výstup TR.Prehled.19, jediné IntentSelected");
            T.Is(decision.CompleteIntent(13) is null && decision.GetCurrentIntent(13) is null,
                "CompleteIntent bez odloženého záměru: žádný záměr");
            var countBefore = sink.Count;
            T.Is(decision.CompleteIntent(14) is null && sink.Count == countBefore,
                "CompleteIntent bez běžícího záměru nic nezaloguje");
        }
        {
            var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
            var (decision, _) = WolfRestingWithDeferredEat(sink);
            decision.CancelIntent(12);
            T.Is(Events(sink).Any(e => e.Tick == 12 && e.EventId == DecisionEvents.IntentInterrupted
                    && e.InterruptReason == InterruptReason.Cancelled && e.ActivityId == ActivityIds.Rest)
                && Transitions(sink).Any(t => t.Tick == 12 && t.ToStep == "" && t.ActivityId == ActivityIds.Rest),
                "CancelIntent: přerušení s důvodem Cancelled a výstup z workflow");
            T.Is(decision.GetCurrentIntent(12) is null && decision.ExportState().DeferredAction == "",
                "CancelIntent: žádný záměr a odložený záměr se nevrací");
        }

        T.Section("M06 řez 1: Collapsed jako vstup do L2, práh zůstává FullyExhausted");
        {
            var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
            // Vlk: vytrvalost 18; únava 73 je nad 4x vytrvalost = Collapsed.
            var (_, decision, needs) = BuildWolf(sink, fatiguePoints: 73);
            T.Is(needs.FatigueStage == FatigueStage.Collapsed, "stupeň únavy Collapsed");
            decision.Update(0);
            T.Is(decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Rest
                && Decisions(sink)[^1].Layer == DecisionLayer.Layer2ForcedRest,
                "Collapsed spustí L2 vynucený Rest");
            T.Is(Events(sink).Any(e => e.EventId == DecisionEvents.ForcedRestTriggered && e.FatigueStage == FatigueStage.Collapsed),
                "ForcedRestTriggered nese stupeň Collapsed");
            var (_, exhausted, exhaustedNeeds) = BuildWolf(new BufferedDecisionLogSink(16), fatiguePoints: 54);
            var (_, fully, fullyNeeds) = BuildWolf(new BufferedDecisionLogSink(16), fatiguePoints: 72);
            T.Is(exhaustedNeeds.FatigueStage == FatigueStage.Exhausted && exhausted.CheckLayers(0).Layer == DecisionLayer.Layer3Utility
                && fullyNeeds.FatigueStage == FatigueStage.FullyExhausted && fully.CheckLayers(0).Layer == DecisionLayer.Layer2ForcedRest,
                "práh L2 je FullyExhausted: Exhausted zůstává v L3");
        }

        T.Section("M06 řez 1: paměťová úspornost tří proudů logu");
        {
            var traceSize = Unsafe.SizeOf<DecisionTrace>();
            var decisionSize = Unsafe.SizeOf<DecisionLogEntry>();
            var transitionSize = Unsafe.SizeOf<WorkflowTransitionLogEntry>();
            var eventSize = Unsafe.SizeOf<DecisionEventLogEntry>();
            var candidateSize = Unsafe.SizeOf<TraceCandidate>();
            Console.WriteLine($"  velikosti: DecisionLogEntry {decisionSize} B, WorkflowTransitionLogEntry {transitionSize} B, "
                + $"DecisionEventLogEntry {eventSize} B, TraceCandidate {candidateSize} B, DecisionTrace {traceSize} B");
            T.Is(decisionSize < candidateSize * 2 && transitionSize < traceSize / 4 && eventSize < traceSize / 4,
                "záznamy proudů nenesou DecisionTrace ani fixní buffer kandidátů");
            T.Is(typeof(DecisionLogEntry).GetProperties().All(p => p.PropertyType != typeof(DecisionTrace) && p.PropertyType != typeof(TraceCandidateBuffer))
                && typeof(WorkflowTransitionLogEntry).GetProperties().All(p => p.PropertyType != typeof(DecisionTrace))
                && typeof(DecisionEventLogEntry).GetProperties().All(p => p.PropertyType != typeof(DecisionTrace)),
                "žádný záznam proudu nemá pole typu DecisionTrace");

            var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
            var (_, decision, _) = BuildWolf(sink, fatiguePoints: 73);
            decision.Update(0);
            var l2 = Decisions(sink)[^1];
            T.Is(l2.Layer == DecisionLayer.Layer2ForcedRest && l2.CandidateCount == 1 && sink.CandidateCount == 1
                && sink.GetCandidates(l2).Length == 1 && sink.GetCandidates(l2)[0].ActivityId == ActivityIds.Rest,
                "rozhodnutí s 1 kandidátem zabere v plochém bufferu 1 slot");
            decision.Update(10);
            var second = Decisions(sink)[^1];
            T.Is(second.CandidateOffset == 1 && sink.CandidateCount == 2, "další rozhodnutí navazuje v plochém bufferu");

            var tiny = new BufferedDecisionLogSink(1, 1, 1, 1);
            var (_, small, _) = BuildWolf(tiny);
            small.SetTestCandidates(new[] { EatCandidate(), EatEntityCandidate("mrsina-1") });
            small.Update(0);
            small.Update(10);
            T.Is(tiny.Decisions.Length == 1 && tiny.DroppedDecisions == 1 && tiny.DroppedCandidates == 1
                && tiny.Decisions[0].CandidateCount == 1 && tiny.Decisions[0].DroppedCandidates == 1
                && tiny.DroppedEvents > 0 && tiny.DroppedCount == tiny.DroppedDecisions + tiny.DroppedTransitions + tiny.DroppedEvents,
                "přetečení proudů i bufferu kandidátů se počítá, buffer neroste");
        }

        T.Section("M06 řez 1: nulové alokace na cestách událostí");
        {
            var sink = MeasurementSink(4_096, 4_096, 8_192, 8_192);
            var entities = BuildEntities(50, sink);
            void Cycle(long tick)
            {
                foreach (var e in entities)
                {
                    e.Update(tick);
                    e.NotifyEvent(tick, DecisionEventKind.CombatStarted);
                    e.NotifyEvent(tick, DecisionEventKind.TargetLost);
                    e.NotifyEvent(tick, DecisionEventKind.WorkflowCompleted);
                    e.NotifyEvent(tick, DecisionEventKind.WorkflowFailed);
                    e.CompleteIntent(tick);
                    e.CancelIntent(tick);
                    e.SelectIntent(tick, RecalculationReason.Cadence);
                }
            }
            Cycle(0);
            Cycle(1);
            sink.Clear();
            var before = GC.GetAllocatedBytesForCurrentThread();
            for (long tick = 10; tick < 20; tick++) Cycle(tick);
            var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            T.Is(allocated == 0, $"cesty událostí CombatStarted, TargetLost, WorkflowCompleted, WorkflowFailed, CompleteIntent a CancelIntent nealokují: {allocated} B");
            T.Is(sink.DroppedCount == 0 && sink.Count > 0, $"buffer cest událostí nepřetekl ({sink.Count} záznamů)");
        }
    }
}
