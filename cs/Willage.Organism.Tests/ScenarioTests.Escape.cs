using Willage.Organism.Activities;
using Willage.Organism.Decision;
using Willage.Organism.Needs;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

/// <summary>
/// OPEN.14 varianta B (rozhodnuto Janem 2026-12-12): útěk (vrstva L1) odložený záměr ruší
/// a po útěku rozhoduje M06 znovu. Odložený záměr po vynuceném Restu (vrstva L2) zůstává.
/// </summary>
public static partial class ScenarioTests
{
    static void EscapeCancelsDeferredIntent()
    {
        T.Section("OPEN.14 B: útěk ruší odložený záměr, L2 Rest ho dál drží");
        {
            // Vlk: Eat přerušený L2 Restem, odložený Eat; pak Detected a L1 Escape z Restu.
            var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
            var perception = new StubPerception();
            var (_, decision, needs) = BuildWolf(sink, fatiguePoints: 54, perception);
            decision.SetTestCandidates(new[] { EatCandidate() });
            decision.Update(0);
            decision.ClearTestCandidates();
            needs.AddFatigue(1, 18);
            decision.Update(10);
            T.Is(decision.GetCurrentIntent(10)?.ActivityId == ActivityIds.Rest
                && decision.ExportState().DeferredAction == ActivityIds.Eat,
                "výchozí stav: L2 Rest běží, Eat je odložený (L2 odložený záměr drží)");
            perception.Phase = AwarenessPhase.Detected;
            perception.Perceived = new[] { new PerceivedEntity("clovek-1", 0.9, RelationKind.Threat) };
            decision.NotifyEvent(11, DecisionEventKind.Detected);
            T.Is(decision.GetCurrentIntent(11)?.ActivityId == ActivityIds.Escape,
                "L1 přeruší Rest, běží Escape");
            T.Is(decision.ExportState().DeferredAction == ""
                && decision.ExportState().DeferredTarget.Equals(IntentTarget.None)
                && decision.ExportState().DeferredScore == 0,
                "útěk zruší dřívější odložený záměr, deferred_action, target i score jsou prázdné");
            var escapeDecision = Decisions(sink)[^1];
            T.Is(escapeDecision.Layer == DecisionLayer.Layer1Escape, "rozhodnutí o útěku je z vrstvy L1");
            perception.Phase = AwarenessPhase.Calm;
            perception.Perceived = Array.Empty<PerceivedEntity>();
            needs.Sleep(12, 24);
            T.Is(needs.FatigueStage < FatigueStage.FullyExhausted, "po útěku je únava pod prahem L2");
            for (long tick = 12; tick <= 20; tick++) decision.Update(tick);
            var afterEscape = decision.GetDecisionTrace(20);
            var anyDeferred = false;
            for (var i = 0; afterEscape is not null && i < afterEscape.Value.CandidateCount; i++)
                anyDeferred |= afterEscape.Value.GetCandidate(i).Origin == CandidateOrigin.Deferred;
            T.Is(afterEscape is { Layer: DecisionLayer.Layer3Utility } && !anyDeferred,
                "po útěku nové rozhodnutí v M06 (L3) bez kandidáta s původem Deferred");
            T.Is(decision.GetCurrentIntent(20)?.ActivityId == ActivityIds.Idle,
                "Eat se po útěku neobnoví, bez kandidátů z M06 zůstává Idle");
        }
        {
            // Vlk s běžícím Eat a Detected: Eat se při L1 vůbec neukládá.
            var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
            var perception = new StubPerception();
            var (_, decision, _) = BuildWolf(sink, fatiguePoints: 0, perception);
            decision.SetTestCandidates(new[] { EatCandidate() });
            decision.Update(0);
            perception.Phase = AwarenessPhase.Detected;
            perception.Perceived = new[] { new PerceivedEntity("clovek-1", 0.9, RelationKind.Threat) };
            decision.NotifyEvent(3, DecisionEventKind.Detected);
            T.Is(decision.GetCurrentIntent(3)?.ActivityId == ActivityIds.Escape
                && decision.ExportState().DeferredAction == "",
                "L1 přeruší Eat a neuloží ho jako odložený záměr");
            T.Is(Events(sink).Any(r => r.EventId == DecisionEvents.IntentInterrupted
                    && r.InterruptReason == InterruptReason.Layer1Escape),
                "přerušení útěkem se dál loguje událostí IntentInterrupted");
        }
    }
}
