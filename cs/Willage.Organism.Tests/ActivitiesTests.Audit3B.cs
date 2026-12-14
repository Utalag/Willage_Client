using Willage.Organism.Activities;
using Willage.Organism.Decision;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

/// <summary>
/// Regresní testy rozhodnutí Jana z 13. 12. 2026 po auditu 3B: L1 vynutí Escape jen
/// pro hrozbu blíž než bezpečná vzdálenost (B1 varianta A), důvod dokončení útěku
/// v události IntentCompleted (D2) a přísnější konec útěku podle dosahu vidění (D3).
/// </summary>
public static partial class ActivitiesTests
{
    static void Audit3B()
    {
        SafeDistanceGate();
        CompletionReasonInLog();
        FleeSafeDistanceConfiguration();
        AntiOscillation();
    }

    static int EscapeSelections(Rig rig) => Events(rig).Count(e => e.EventId == DecisionEvents.IntentSelected
        && e.ActivityId == ActivityIds.Escape);

    static List<DecisionEventLogEntry> EscapeCompletions(Rig rig) => Events(rig).Where(e =>
        e.EventId == DecisionEvents.IntentCompleted && e.ActivityId == ActivityIds.Escape).ToList();

    /// <summary>
    /// Jelen bez potravy v okolí hrozby (L3 je Idle), aby se po útěku nevracel k hrozbě:
    /// testuje se samotné pravidlo L1, ne volba cíle L3 uvnitř nebezpečné zóny.
    /// </summary>
    static Rig IdleEscapeRig(double threatX)
    {
        var rig = Build(new[] { ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Escape, ActivityIds.Rest }, withPerception: true);
        rig.World.AddEntity("vlk-1", threatX, 0, WorldEntityKind.Threat);
        rig.Perception!.Phase = AwarenessPhase.Detected;
        rig.Perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Unlisted) };
        rig.Decision.SelectIntent(0);
        return rig;
    }

    static void RunTicks(Rig rig, long from, long to)
    {
        for (var tick = from; tick <= to; tick++)
        {
            rig.Decision.Update(tick);
            rig.Activities.StepActivity(tick, Terrain);
        }
    }

    static void SafeDistanceGate()
    {
        T.Section("M06 rez 3B audit: L1 jen pro hrozbu blize nez bezpecna vzdalenost (B1 varianta A)");

        // (a) Hrozba zustane Detected i po dosazeni bezpecne vzdalenosti: zadna smycka
        // vyberu a okamziteho dokonceni Escape, rozhodovani prejde na L3. Drzeny Escape
        // se pri trvajicim L1 v kadenci znovu voli s aktualni hrozbou (plan 4.8), proto
        // se pocita dokonceni a vybery po nem, ne vybery behem uteku.
        var stay = IdleEscapeRig(threatX: 10);
        stay.Activities.StepActivity(0, Terrain);
        RunTicks(stay, 1, 300);
        var stayCompletions = EscapeCompletions(stay);
        var selectionsAfter = stayCompletions.Count == 1 ? Events(stay).Count(e => e.EventId == DecisionEvents.IntentSelected
            && e.ActivityId == ActivityIds.Escape && e.Sequence > stayCompletions[0].Sequence) : -1;
        var stayEscapes = EscapeSelections(stay);
        T.Is(stayCompletions.Count == 1 && selectionsAfter == 0,
            $"Detected trva po SafeReached: Escape dokoncen jednou a po nem uz nezvolen ({selectionsAfter} vyberu po dokonceni)");
        T.Is(stay.Decision.GetCurrentIntent(300)?.ActivityId is { } stayActivity && stayActivity != ActivityIds.Escape
            && stay.Decision.CheckLayers(300).Layer == DecisionLayer.Layer3Utility
            && stay.Sink.Decisions.ToArray()[^1].Layer == DecisionLayer.Layer3Utility,
            "hrozba v bezpecne vzdalenosti pri trvajicim Detected: plati L3");

        // (d) Hrozba se pak znovu priblizi pod bezpecnou vzdalenost: L1 opet spusti Escape.
        stay.World.MoveEntity("vlk-1", stay.Movement.PositionX + 5, 0);
        stay.Decision.NotifyEvent(301, DecisionEventKind.Detected);
        T.Is(stay.Decision.GetCurrentIntent(301)?.ActivityId == ActivityIds.Escape
            && stay.Decision.CheckLayers(301).Layer == DecisionLayer.Layer1Escape
            && EscapeSelections(stay) == stayEscapes + 1,
            "hrozba znovu blize nez 30 m: L1 opet vynuti Escape");
        RunTicks(stay, 302, 600);
        var secondCompletions = EscapeCompletions(stay);
        T.Is(secondCompletions.Count == 2 && !Events(stay).Any(e => e.EventId == DecisionEvents.IntentSelected
                && e.ActivityId == ActivityIds.Escape && e.Sequence > secondCompletions[1].Sequence)
            && stay.Decision.GetCurrentIntent(600)?.ActivityId != ActivityIds.Escape,
            "druhy utek skonci v bezpecne vzdalenosti bez dalsi smycky");

        // (b) Prvni detekce hrozby dal nez bezpecna vzdalenost: L1 nenastane ani v kadenci.
        var far = Build(new[] { ActivityIds.Eat, ActivityIds.Drink, ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Escape, ActivityIds.Eat, ActivityIds.Drink, ActivityIds.Rest },
            hunger: 80, withPerception: true);
        far.World.AddResource(ResourceKind.Food, "pastvina", 1, 0);
        far.World.AddEntity("vlk-1", 40, 0, WorldEntityKind.Threat);
        far.Perception!.Phase = AwarenessPhase.Detected;
        far.Perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Unlisted) };
        far.Decision.NotifyEvent(0, DecisionEventKind.Detected);
        far.Activities.StepActivity(0, Terrain);
        RunTicks(far, 1, 200);
        T.Is(EscapeSelections(far) == 0 && far.Decision.GetCurrentIntent(200)?.ActivityId != ActivityIds.Escape
            && far.Sink.Decisions.ToArray().All(d => d.Layer == DecisionLayer.Layer3Utility),
            "prvni detekce hrozby na 40 m: L1 Escape nespusti, plati L3");

        // Hranice: jedinec neutika, plati vzdalenost spusteni 25 m (hystereze B): hrozba
        // presne na 25 m L1 nespusti (ostre porovnani <), na 24,999 m ano.
        var edge = Build(new[] { ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Escape, ActivityIds.Rest }, withPerception: true);
        edge.World.AddEntity("vlk-1", 25, 0, WorldEntityKind.Threat);
        edge.Perception!.Phase = AwarenessPhase.Detected;
        edge.Perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Unlisted) };
        var atEdge = edge.Decision.CheckLayers(0).Layer;
        edge.World.MoveEntity("vlk-1", 24.999, 0);
        T.Is(atEdge == DecisionLayer.Layer3Utility
            && edge.Decision.CheckLayers(0).Layer == DecisionLayer.Layer1Escape,
            "neutikajici jedinec: hrozba presne na 25 m L1 nespusti, na 24,999 m ano");

        // Vic vnimanych hrozeb: vzdalena se preskoci a L1 cili na tu blizkou.
        edge.World.MoveEntity("vlk-1", 50, 0);
        edge.World.AddEntity("vlk-2", -5, 0, WorldEntityKind.Threat);
        edge.Perception.Perceived = new[]
        {
            new PerceivedEntity("vlk-1", 0.9, RelationKind.Unlisted),
            new PerceivedEntity("vlk-2", 0.9, RelationKind.Unlisted),
        };
        var multi = edge.Decision.CheckLayers(0);
        T.Is(multi.Layer == DecisionLayer.Layer1Escape && multi.Threat.Id == "vlk-2",
            "z vice hrozeb L1 vybere tu blize nez bezpecna vzdalenost");

        // (c) Hrozba zmizi ze sveta, zatimco Detected trva: zadna smycka Escape.
        var gone = EscapeRig(threatX: 10);
        gone.Activities.StepActivity(0, Terrain);
        RunTicks(gone, 1, 3);
        var goneSelections = EscapeSelections(gone);
        gone.World.RemoveEntity("vlk-1");
        RunTicks(gone, 4, 300);
        var goneCompletions = EscapeCompletions(gone);
        T.Is(EscapeSelections(gone) == goneSelections && goneCompletions.Count == 1
            && gone.Decision.GetCurrentIntent(300)?.ActivityId != ActivityIds.Escape
            && gone.Decision.CheckLayers(300).Layer == DecisionLayer.Layer3Utility,
            $"hrozba zmizela pri trvajicim Detected: Escape dokoncen jednou, pak L3 ({EscapeSelections(gone)} vyberu)");
        // Hrozba se vrati do sveta blize nez 30 m: L1 opet vynuti Escape.
        gone.World.AddEntity("vlk-1", gone.Movement.PositionX + 3, 0, WorldEntityKind.Threat);
        gone.Decision.NotifyEvent(301, DecisionEventKind.Detected);
        T.Is(gone.Decision.GetCurrentIntent(301)?.ActivityId == ActivityIds.Escape,
            "hrozba se vrati do sveta blize nez 30 m: L1 opet vynuti Escape");
    }

    static void CompletionReasonInLog()
    {
        T.Section("M06 rez 3B audit: duvod dokonceni uteku v udalosti IntentCompleted (D2)");
        var safe = IdleEscapeRig(threatX: 10);
        safe.Activities.StepActivity(0, Terrain);
        RunTicks(safe, 1, 300);
        var safeEvent = EscapeCompletions(safe);
        T.Is(safeEvent.Count == 1 && safeEvent[0].CompletionReason == CompletionReason.SafeDistanceReached,
            "dokonceni na bezpecne vzdalenosti zapise duvod SafeDistanceReached");

        var gone = EscapeRig(threatX: 10);
        gone.Activities.StepActivity(0, Terrain);
        gone.World.RemoveEntity("vlk-1");
        gone.Decision.Update(1);
        gone.Activities.StepActivity(1, Terrain);
        var goneEvent = EscapeCompletions(gone);
        T.Is(goneEvent.Count == 1 && goneEvent[0].CompletionReason == CompletionReason.ThreatGone
            && goneEvent[0].Producer == ModuleIds.Activities,
            "zmizeni hrozby ze sveta zapise duvod ThreatGone do IntentCompleted od cinnosti");

        // D3: konec za dosahem videni (prisnejsi vyklad potvrzeny Janem) ma vlastni duvod.
        var vision = Build(new[] { ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Escape, ActivityIds.Rest }, withPerception: true, fleeSafeDistanceM: 100);
        vision.World.AddEntity("vlk-1", 10, 0, WorldEntityKind.Threat);
        vision.Perception!.Phase = AwarenessPhase.Detected;
        vision.Perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Unlisted) };
        vision.Decision.SelectIntent(0);
        vision.Activities.StepActivity(0, Terrain);
        vision.Perception.Phase = AwarenessPhase.Calm;
        vision.Perception.Perceived = Array.Empty<PerceivedEntity>();
        var visionRange = vision.Perception.Species.VisionRangeM;
        var beforeLast = 0.0;
        ActivityStepResult result;
        var tick = 0L;
        do
        {
            beforeLast = Math.Abs(vision.Movement.PositionX - 10);
            tick++;
            result = vision.Activities.StepActivity(tick, Terrain);
        } while (result.Outcome == ActivityOutcome.InProgress && tick < 2000);
        var visionEvent = EscapeCompletions(vision);
        T.Is(visionEvent.Count == 1 && visionEvent[0].CompletionReason == CompletionReason.ThreatOutOfSight
            && beforeLast < visionRange && Math.Abs(vision.Movement.PositionX - 10) >= visionRange,
            "nevnimana hrozba konci utek az za dosahem videni s duvodem ThreatOutOfSight");

        // Ostatni dokonceni nesou None.
        var eat = Build(new[] { ActivityIds.Eat, ActivityIds.Idle }, new[] { ActivityIds.Eat }, hunger: 80,
            deerNutrition: ReferenceCreatures.DeerFastEatNutrition,
            activitiesConfiguration: new ActivitiesConfiguration(new[] { ActivityIds.Eat }));
        eat.World.AddResource(ResourceKind.Food, "pastvina", 0, 0);
        eat.Decision.SelectIntent(0);
        eat.Activities.StepActivity(0, Terrain);
        long eatTick = 0;
        ActivityStepResult eatResult;
        do
        {
            eatTick += 60;
            eatResult = eat.Activities.StepActivity(eatTick, Terrain);
        } while (eatResult.Outcome == ActivityOutcome.InProgress && eatTick < 20_000);
        var eatEvents = Events(eat).Where(e => e.EventId == DecisionEvents.IntentCompleted).ToList();
        T.Is(eatEvents.Count == 1 && eatEvents[0].CompletionReason is CompletionReason.None
                or CompletionReason.StomachFull or CompletionReason.Sated,
            $"dokonceni Eat nese ocekavany duvod (5B), byl {eatEvents.FirstOrDefault().CompletionReason}");

        // Kontrakt NotifyEvent: duvod jen u WorkflowCompleted, neznama hodnota se odmitne.
        var contract = EscapeRig(threatX: 10);
        var logBefore = contract.Sink.Count;
        T.Is(Throws<ArgumentException>(() => contract.Decision.NotifyEvent(1, DecisionEventKind.WorkflowFailed,
                completionReason: CompletionReason.ThreatGone))
            && Throws<ArgumentOutOfRangeException>(() => contract.Decision.NotifyEvent(1,
                DecisionEventKind.WorkflowCompleted, completionReason: (CompletionReason)99))
            && contract.Sink.Count == logBefore
            && contract.Decision.GetCurrentIntent(1)?.ActivityId == ActivityIds.Escape,
            "duvod mimo WorkflowCompleted a neznamy duvod: vyjimka bez zapisu do logu");

        // Duvod je soucasti hashe logu.
        var sinkA = new BufferedDecisionLogSink(4);
        var sinkB = new BufferedDecisionLogSink(4);
        var entry = new DecisionEventLogEntry
        {
            Tick = 1, EntityId = "jelen-1", EventId = DecisionEvents.IntentCompleted,
            Producer = ModuleIds.Activities, ActivityId = ActivityIds.Escape, Target = IntentTarget.None,
        };
        sinkA.WriteEvent(entry);
        sinkB.WriteEvent(entry with { CompletionReason = CompletionReason.ThreatGone });
        T.Is(sinkA.ComputeHash() != sinkB.ComputeHash(), "duvod dokonceni meni hash logu");

        // Alokace: cesta dokonceni s duvodem a novy vyber L1 v ustalenem stavu bez alokaci.
        foreach (var withSink in new[] { false, true })
        {
            var rig = Build(new[] { ActivityIds.Rest, ActivityIds.Idle },
                new[] { ActivityIds.Escape, ActivityIds.Rest }, withPerception: true, withSink: withSink,
                sinkCapacity: 256);
            rig.World.AddEntity("vlk-1", 10, 0, WorldEntityKind.Threat);
            rig.Perception!.Phase = AwarenessPhase.Detected;
            rig.Perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Unlisted) };
            rig.Decision.SelectIntent(0);
            var decision = rig.Decision;
            Action<long> complete = t => decision.NotifyEvent(t, DecisionEventKind.WorkflowCompleted,
                completionReason: CompletionReason.ThreatGone);
            var allocated = SteadyAllocatedBytes(complete, 1, 1000, 10000);
            T.Is(allocated == 0,
                $"NotifyEvent s duvodem dokonceni nealokuje, sink {(withSink ? "zapnuty" : "vypnuty")} ({allocated} B)");
        }
    }

    static void FleeSafeDistanceConfiguration()
    {
        T.Section("M06 rez 3B audit: FleeSafeDistanceM v konfiguraci rozhodovani");
        var definitions = new[] { ActivityCatalog.DefinitionFor(ActivityIds.Rest), ActivityCatalog.DefinitionFor(ActivityIds.Idle) };
        T.Is(new DecisionConfiguration(definitions).FleeSafeDistanceM == 30
            && DecisionConfiguration.Default.FleeSafeDistanceM == 30
            && new DecisionConfiguration(definitions, fleeSafeDistanceM: 20, fleeTriggerDistanceM: 15).FleeSafeDistanceM == 20,
            "vychozi bezpecna vzdalenost rozhodovani je 30 m, hodnota podle druhu se prevezme");
        foreach (var bad in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity, 0, -1 })
            T.Is(Throws<ArgumentOutOfRangeException>(() => new DecisionConfiguration(definitions, fleeSafeDistanceM: bad)),
                $"bezpecna vzdalenost rozhodovani {bad} se odmitne");
        T.Is(Throws<ArgumentException>(() => Build(new[] { ActivityIds.Rest, ActivityIds.Idle },
                new[] { ActivityIds.Escape, ActivityIds.Rest }, withPerception: true,
                activitiesConfiguration: new ActivitiesConfiguration(
                    new[] { ActivityIds.Escape, ActivityIds.Rest }, fleeSafeDistanceM: 35))),
            "neshoda bezpecne vzdalenosti rozhodovani (30 m) a provadeni (35 m) se odmitne pri sestaveni");
        var matching = Build(new[] { ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Escape, ActivityIds.Rest }, withPerception: true, fleeSafeDistanceM: 35);
        T.Is(matching.Decision.Configuration.FleeSafeDistanceM == 35,
            "shodna bezpecna vzdalenost 35 m projde");
    }
}
