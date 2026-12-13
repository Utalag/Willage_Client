using System.Threading;
using Willage.Organism.Activities;
using Willage.Organism.Decision;
using Willage.Organism.Needs;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

/// <summary>
/// Testy oprav po auditu řezu 3A: Rest končí zlepšením proti stupni při zahájení (B1),
/// kolaps má přednost před L1 Escape (X6, rozhodnutí Jana 12. 12. 2026), validace
/// obnoveného stavu, druh činnosti při kolapsu, přesné pořadí logu, držení přes
/// uložení a obnovení a alokace Idle.
/// </summary>
public static partial class ActivitiesTests
{
    /// <summary>Záznamy všech tří proudů logu seřazené podle společného pořadového čísla.</summary>
    static List<string> MergedLog(Rig rig, long fromSequence = 0)
    {
        var all = new List<(long Seq, string Text)>();
        foreach (var t in rig.Sink.Transitions.ToArray())
            all.Add((t.Sequence, $"T:{t.TransitionId}:{t.FromStep}->{t.ToStep}"));
        foreach (var e in rig.Sink.Events.ToArray()) all.Add((e.Sequence, $"E:{e.EventId}:{e.ActivityId}"));
        foreach (var d in rig.Sink.Decisions.ToArray())
            all.Add((d.Sequence, $"D:{d.Layer}:{d.Reason}:{d.SelectedActivityId}"));
        return all.Where(x => x.Seq >= fromSequence).OrderBy(x => x.Seq).Select(x => x.Text).ToList();
    }

    /// <summary>
    /// Alokace v ustáleném stavu: zahřátí, pauza na dokončení kompilace JIT na pozadí,
    /// druhé zahřátí a teprve pak měření. Determinismus měření dál zajišťuje vypnutý
    /// souběžný GC v projektu testů.
    /// </summary>
    static long SteadyAllocatedBytes(Action<long> step, long fromTick, int warmup, int measured)
    {
        var tick = fromTick;
        for (var i = 0; i < warmup; i++) step(tick++);
        Thread.Sleep(300);
        for (var i = 0; i < warmup; i++) step(tick++);
        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < measured; i++) step(tick++);
        return GC.GetAllocatedBytesForCurrentThread() - before;
    }

    static int CountEvents(Rig rig, string eventId) => Events(rig).Count(e => e.EventId == eventId);

    static void Audit3A()
    {
        RestEndsOnImprovement();
        CollapseOverEscape();
        InvalidBehaviorState();
        ActivityKindPerPhase();
        ExactLogOrder();
        HoldingSurvivesExportImport();
    }

    static void RestEndsOnImprovement()
    {
        T.Section("M06 rez 3A audit: Rest konci az zlepsenim proti stupni pri zahajeni (B1)");
        // Jelen s vytrvalosti 13 a unavou 20 bodu je Tired; L3 zvoli Rest.
        var rig = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest },
            fatiguePoints: 20);
        rig.Decision.SelectIntent(0);
        T.Is(rig.Needs.FatigueStage == FatigueStage.Tired
            && rig.Decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Rest,
            "unaveny jelen (Tired) zvoli v L3 Rest");
        for (long tick = 0; tick < 50; tick++)
        {
            rig.Decision.Update(tick);
            rig.Activities.StepActivity(tick, Terrain);
        }
        T.Is(CountEvents(rig, DecisionEvents.IntentSelected) == 1
            && CountEvents(rig, DecisionEvents.IntentCompleted) == 0
            && rig.Decision.GetCurrentIntent(49)?.Sequence == 1
            && rig.Decision.GetCurrentIntent(49)?.WorkflowStep == "ST.Rest.Resting",
            "Rest zvoleny pri Tired se v temze tiku nedokonci a nevznika smycka vyberu");
        T.Is(rig.Activities.ExportState().StartFatigueStage == FatigueStage.Tired,
            "stav provadeni nese stupen unavy pri zahajeni");

        // Restore uprostred: zahajovaci stupen preziva ulozeni a obnoveni.
        var decisionState = rig.Decision.ExportState();
        var activitiesState = rig.Activities.ExportState();
        var restored = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest },
            fatiguePoints: rig.Needs.FatiguePoints);
        restored.Decision.ImportState(decisionState);
        restored.Activities.ImportState(activitiesState);
        for (long tick = 50; tick < 100; tick++)
        {
            restored.Decision.Update(tick);
            restored.Activities.StepActivity(tick, Terrain);
        }
        T.Is(CountEvents(restored, DecisionEvents.IntentCompleted) == 0
            && CountEvents(restored, DecisionEvents.IntentSelected) == 0
            && restored.Decision.GetCurrentIntent(99)?.ActivityId == ActivityIds.Rest,
            "po obnoveni stavu Rest zvoleny pri Tired dal bezi bez smycky");
        T.Is(Throws<ArgumentOutOfRangeException>(() => restored.Activities.ImportState(
                activitiesState with { StartFatigueStage = (FatigueStage)99 })),
            "neplatny zahajovaci stupen unavy se pri obnoveni odmitne");

        // Dlouhy odpocinek: Rest se dokonci az na Rested, pak se uz nezacykli.
        var done = rig.Activities.StepActivity(36000, Terrain);
        T.Is(done.Outcome == ActivityOutcome.Completed && rig.Needs.FatigueStage == FatigueStage.Rested
            && CountEvents(rig, DecisionEvents.IntentCompleted) == 1,
            "Rest zvoleny pri Tired se dokonci az pri Rested");
        for (long tick = 36001; tick < 36101; tick++)
        {
            rig.Decision.Update(tick);
            rig.Activities.StepActivity(tick, Terrain);
        }
        T.Is(CountEvents(rig, DecisionEvents.IntentCompleted) == 1,
            "Rest zvoleny pri Rested se unavou nedokonci, smycka dokonceni nevznika");

        // Vynuceny Rest se dokonci na Tired a znovu vyhraje Rest: bez smycky.
        var forced = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest },
            fatiguePoints: 45);
        forced.Decision.SelectIntent(0);
        forced.Activities.StepActivity(0, Terrain);
        var last = 0L;
        ActivityStepResult result;
        var guard = 0;
        do
        {
            last += 6000;
            result = forced.Activities.StepActivity(last, Terrain);
        } while (result.Outcome == ActivityOutcome.InProgress && ++guard < 20);
        T.Is(result.Outcome == ActivityOutcome.Completed && forced.Needs.FatigueStage == FatigueStage.Tired
            && forced.Decision.GetCurrentIntent(last)?.ActivityId == ActivityIds.Rest,
            "vynuceny Rest se dokonci na Tired a v L3 znovu vyhraje Rest");
        for (var tick = last + 1; tick < last + 51; tick++)
        {
            forced.Decision.Update(tick);
            forced.Activities.StepActivity(tick, Terrain);
        }
        T.Is(CountEvents(forced, DecisionEvents.IntentCompleted) == 1
            && forced.Decision.GetCurrentIntent(last + 50)?.WorkflowStep == "ST.Rest.Resting"
            && forced.Activities.ExportState().StartFatigueStage == FatigueStage.Tired,
            "novy Rest po vynucenem Restu se nedokonci hned, smycka nevznika");
    }

    static void CollapseOverEscape()
    {
        T.Section("M06 rez 3A audit: kolaps ma prednost pred L1 Escape (X6, rozhodnuti Jana 12. 12. 2026)");
        var rig = Build(new[] { ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Escape, ActivityIds.Rest }, withPerception: true);
        rig.World.AddEntity("vlk-1", 10, 0, WorldEntityKind.Threat);
        rig.Perception!.Phase = AwarenessPhase.Detected;
        rig.Perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Unlisted) };
        rig.Decision.SelectIntent(0);
        var escape = rig.Decision.GetCurrentIntent(0)!.Value;
        rig.Decision.TryAdvanceWorkflow(0, escape.Sequence, "ST.Escape.Start", "ST.Escape.EvaluateThreat",
            "TR.Escape.01");
        rig.Needs.AddFatigue(0, 60);
        T.Is(rig.Needs.FatigueStage == FatigueStage.Collapsed
            && rig.Decision.CheckLayers(10).Layer == DecisionLayer.Layer2ForcedRest,
            "pri Collapsed a Detected plati L2, ne L1");
        T.Is(rig.Decision.Update(10) && rig.Decision.GetCurrentIntent(10)?.ActivityId == ActivityIds.Rest
            && Events(rig).Any(e => e.EventId == DecisionEvents.IntentInterrupted
                && e.ActivityId == ActivityIds.Escape && e.InterruptReason == InterruptReason.Layer2ForcedRest)
            && TransitionIds(rig).Contains("TR.Prehled.16"),
            "kolaps prerusi drzeny Escape a vynuti Rest");
        rig.Decision.NotifyEvent(11, DecisionEventKind.Detected);
        T.Is(rig.Decision.GetCurrentIntent(11)?.ActivityId == ActivityIds.Rest,
            "udalost Detected pri kolapsu Rest neprerusi");

        // FullyExhausted (kapacita na pohyb) a konec Detected: drzeny Escape dal drzi.
        var tired = Build(new[] { ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Escape, ActivityIds.Rest }, withPerception: true);
        tired.World.AddEntity("vlk-1", 10, 0, WorldEntityKind.Threat);
        tired.Perception!.Phase = AwarenessPhase.Detected;
        tired.Perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Unlisted) };
        tired.Decision.SelectIntent(0);
        var tiredEscape = tired.Decision.GetCurrentIntent(0)!.Value;
        tired.Decision.TryAdvanceWorkflow(0, tiredEscape.Sequence, "ST.Escape.Start",
            "ST.Escape.EvaluateThreat", "TR.Escape.01");
        tired.Needs.AddFatigue(0, 45);
        tired.Perception.Phase = AwarenessPhase.Calm;
        tired.Perception.Perceived = Array.Empty<PerceivedEntity>();
        T.Is(tired.Needs.FatigueStage == FatigueStage.FullyExhausted && !tired.Decision.Update(10)
            && tired.Decision.GetCurrentIntent(10)?.ActivityId == ActivityIds.Escape,
            "pri FullyExhausted drzeny Escape L2 neprerusi");

        // FullyExhausted a Detected: L1 prerusi drzeny vynuceny Rest v kadenci.
        var rest = Build(new[] { ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Escape, ActivityIds.Rest }, fatiguePoints: 45, withPerception: true);
        rest.Decision.SelectIntent(0);
        rest.Activities.StepActivity(0, Terrain);
        T.Is(rest.Decision.GetCurrentIntent(0)?.WorkflowStep == "ST.Rest.Resting"
            && rest.Decision.ExportState().CurrentSelectionLayer == DecisionLayer.Layer2ForcedRest,
            "vynuceny Rest L2 bezi a je drzeny");
        rest.World.AddEntity("vlk-1", 10, 0, WorldEntityKind.Threat);
        rest.Perception!.Phase = AwarenessPhase.Detected;
        rest.Perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Unlisted) };
        T.Is(rest.Decision.Update(10) && rest.Decision.GetCurrentIntent(10)?.ActivityId == ActivityIds.Escape
            && TransitionIds(rest).Contains("TR.Prehled.17"),
            "FullyExhausted a Detected: L1 Escape prerusi drzeny vynuceny Rest (TR.Prehled.17)");
    }

    static void InvalidBehaviorState()
    {
        T.Section("M06 rez 3A audit: validace obnoveneho BehaviorState");
        var rig = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest });
        T.Is(Throws<ArgumentOutOfRangeException>(() => rig.Decision.ImportState(
                BehaviorState.Empty with { IntentSequence = -1 })),
            "zaporne IntentSequence se odmitne");
        T.Is(Throws<ArgumentOutOfRangeException>(() => rig.Decision.ImportState(
                BehaviorState.Empty with { CurrentSelectionLayer = (DecisionLayer)99 })),
            "neplatna CurrentSelectionLayer se odmitne");
        T.Is(rig.Decision.GetCurrentIntent(0) is null && rig.Decision.ExportState().IntentSequence == 0,
            "odmitnuty stav nic neprepise");
    }

    static void ActivityKindPerPhase()
    {
        T.Section("M06 rez 3A audit: druh a uroven cinnosti podle faze (tabulka 4.5)");
        var rig = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest },
            fatiguePoints: 30,
            activitiesConfiguration: new ActivitiesConfiguration(new[] { ActivityIds.Rest },
                movingActivityLevel: 0.7));
        rig.Decision.SelectIntent(0);
        rig.Decision.UpdateTarget(0, IntentTarget.Point(50, 0));
        var travel = rig.Activities.StepActivity(0, Terrain);
        T.Is(travel.WorkflowStep == "ST.Rest.FindPlace" && rig.Needs.ActivityLevel == 0.7
            && rig.Movement.HasMoveTarget,
            "presun ve FindPlace hlasi uroven movingActivityLevel");
        var moved = rig.Movement.PositionX;
        rig.Needs.AddFatigue(1, 40);
        var collapsed = rig.Activities.StepActivity(1, Terrain);
        T.Is(rig.Needs.FatigueStage == FatigueStage.Collapsed && collapsed.WorkflowStep == "ST.Rest.FindPlace"
            && rig.Needs.ActivityLevel == 0 && rig.Movement.PositionX == moved,
            "kolaps ve FindPlace hlasi Rest s urovni 0 a jedinec se nepohne");
        var fatigueBefore = rig.Needs.FatiguePoints;
        rig.Needs.Update(601);
        T.Is(rig.Needs.FatiguePoints <= fatigueBefore,
            "pri kolapsu ve FindPlace unava neroste (druh cinnosti Rest)");

        var resting = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest },
            fatiguePoints: 30,
            activitiesConfiguration: new ActivitiesConfiguration(new[] { ActivityIds.Rest },
                movingActivityLevel: 0.7));
        resting.Decision.SelectIntent(0);
        resting.Activities.StepActivity(0, Terrain);
        T.Is(resting.Needs.ActivityLevel == 0, "Resting hlasi Rest s urovni 0");

        var idle = Build(new[] { ActivityIds.Idle }, Array.Empty<string>());
        idle.Needs.ReportActivity(0, ActivityKind.Walk, 1);
        idle.Decision.SelectIntent(0);
        idle.Activities.StepActivity(0, Terrain);
        T.Is(idle.Needs.ActivityLevel == 0, "Idle (Waiting) hlasi Rest s urovni 0");
    }

    static void ExactLogOrder()
    {
        T.Section("M06 rez 3A audit: presne poradi logu pri dokonceni a selhani");
        var rig = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest },
            fatiguePoints: 45);
        rig.Decision.SelectIntent(0);
        rig.Activities.StepActivity(0, Terrain);
        var tick = 0L;
        ActivityStepResult result;
        var guard = 0;
        do
        {
            tick += 6000;
            result = rig.Activities.StepActivity(tick, Terrain);
        } while (result.Outcome == ActivityOutcome.InProgress && ++guard < 20);
        var expectedDone = new[]
        {
            "D:Layer2ForcedRest:Cadence:ACT.Rest",
            "E:M06.EV.DecisionRecorded:ACT.Rest",
            "T:TR.Prehled.12:->ST.Rest.Start",
            "E:M06.EV.ForcedRestTriggered:ACT.Rest",
            "E:M06.EV.IntentSelected:ACT.Rest",
            "T:TR.Rest.01:ST.Rest.Start->ST.Rest.FindPlace",
            "T:TR.Rest.02:ST.Rest.FindPlace->ST.Rest.LieDown",
            "T:TR.Rest.03:ST.Rest.LieDown->ST.Rest.Resting",
            "T:TR.Rest.04:ST.Rest.Resting->ST.Rest.WakeUp",
            "E:M06.EV.IntentCompleted:ACT.Rest",
            "T:TR.Prehled.19:ST.Rest.WakeUp->",
            "D:Layer3Utility:WorkflowCompleted:ACT.Rest",
            "E:M06.EV.DecisionRecorded:ACT.Rest",
            "T::->ST.Rest.Start",
            "E:M06.EV.IntentSelected:ACT.Rest",
        };
        T.Is(MergedLog(rig).SequenceEqual(expectedDone),
            "dokonceni: WakeUp, IntentCompleted, prechod ven, nove rozhodnuti WorkflowCompleted v presnem poradi");

        var failed = Build(new[] { ActivityIds.Idle }, Array.Empty<string>(), fatiguePoints: 30);
        failed.Decision.ImportState(BehaviorState.Empty with
        {
            CurrentAction = ActivityIds.Rest,
            CurrentTarget = IntentTarget.Point(0, 0),
            CurrentWorkflow = "WF.Rest",
            WorkflowStep = "ST.Rest.Start",
            IntentSequence = 1,
            CurrentSelectionLayer = DecisionLayer.Layer3Utility,
        });
        var failedResult = failed.Activities.StepActivity(0, Terrain);
        var expectedFailed = new[]
        {
            "T:TR.Prehled.19:ST.Rest.Start->",
            "D:Layer3Utility:WorkflowFailed:ACT.Idle",
            "E:M06.EV.DecisionRecorded:ACT.Idle",
            "T::->ST.Idle.Start",
            "E:M06.EV.IntentSelected:ACT.Idle",
        };
        T.Is(failedResult.Outcome == ActivityOutcome.Failed && MergedLog(failed).SequenceEqual(expectedFailed)
            && CountEvents(failed, DecisionEvents.IntentCompleted) == 0,
            "selhani: prechod ven, nove rozhodnuti WorkflowFailed, zadny IntentCompleted");
    }

    static void HoldingSurvivesExportImport()
    {
        T.Section("M06 rez 3A audit: drzeni vynuceneho Restu prezije ulozeni a obnoveni");
        var rig = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest },
            fatiguePoints: 45);
        rig.Decision.SelectIntent(0);
        rig.Activities.StepActivity(0, Terrain);
        rig.Activities.StepActivity(12000, Terrain);
        var decisionState = rig.Decision.ExportState();
        var activitiesState = rig.Activities.ExportState();
        var restored = Build(new[] { ActivityIds.Rest, ActivityIds.Idle }, new[] { ActivityIds.Rest },
            fatiguePoints: rig.Needs.FatiguePoints);
        restored.Decision.ImportState(decisionState);
        restored.Activities.ImportState(activitiesState);
        T.Is(decisionState.CurrentSelectionLayer == DecisionLayer.Layer2ForcedRest
            && restored.Needs.FatigueStage == FatigueStage.Exhausted
            && !restored.Decision.Update(12010)
            && restored.Decision.GetCurrentIntent(12010)?.ActivityId == ActivityIds.Rest
            && restored.Sink.Count == 0,
            "obnoveny vynuceny Rest drzi pres konec FullyExhausted bez noveho rozhodnuti");
    }
}
