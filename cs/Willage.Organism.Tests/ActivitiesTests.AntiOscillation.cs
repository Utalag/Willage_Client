using Willage.Organism.Activities;
using Willage.Organism.Decision;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

/// <summary>
/// Regresní testy proti kmitání na hranici útěku (rozhodnutí Jana 13. 12. 2026,
/// kombinace A + B, časový debounce odložen): B prostorová hystereze L1
/// (spuštění pod FleeTriggerDistanceM, běžící útěk drží do FleeSafeDistanceM),
/// A vyřazení cílů L3 v nebezpečné zóně hrozby při Detected (TargetInDanger).
/// </summary>
public static partial class ActivitiesTests
{
    static void AntiOscillation()
    {
        T.Section("M06 rez 3B audit: hystereze L1 a vyrazeni nebezpecnych cilu (A + B proti kmitani)");

        // B: aktivni Escape zahajeny na 15 m projde pres pasmo 25..30 m az na 30 m.
        var flee = IdleEscapeRig(threatX: 15);
        flee.Activities.StepActivity(0, Terrain);
        var sawBand = false;
        var completedAt = -1.0;
        var lastTick = 0L;
        for (long tick = 1; tick <= 400 && completedAt < 0; tick++)
        {
            flee.Decision.Update(tick);
            var result = flee.Activities.StepActivity(tick, Terrain);
            var distance = Math.Abs(flee.Movement.PositionX - 15);
            if (result.Outcome == ActivityOutcome.InProgress && distance > 25 && distance < 30
                && flee.Decision.GetCurrentIntent(tick)?.ActivityId == ActivityIds.Escape)
                sawBand = true;
            if (result.Outcome == ActivityOutcome.Completed) completedAt = distance;
            lastTick = tick;
        }
        var fleeCompletions = EscapeCompletions(flee);
        T.Is(sawBand && completedAt >= 30 && completedAt < 31 && fleeCompletions.Count == 1
            && fleeCompletions[0].CompletionReason == CompletionReason.SafeDistanceReached
            && !Events(flee).Any(e => e.EventId == DecisionEvents.IntentInterrupted && e.ActivityId == ActivityIds.Escape),
            $"Escape zahajeny na 15 m bezi pres pasmo 25..30 m a konci az na 30 m ({completedAt:F2} m)");

        // B: po dosazeni 30 m hrozba v pasmu 25..30 m L1 nespusti, pod 25 m ano.
        // Tiky navazuji bez mezery, aby mezera nenapocitala unavu behu (L2).
        var bandTick = lastTick + 1;
        flee.World.MoveEntity("vlk-1", flee.Movement.PositionX + 27, 0);
        flee.Decision.NotifyEvent(bandTick, DecisionEventKind.Detected);
        RunTicks(flee, bandTick, bandTick + 60);
        var bandEnd = bandTick + 60;
        T.Is(flee.Decision.GetCurrentIntent(bandEnd)?.ActivityId != ActivityIds.Escape
            && flee.Decision.CheckLayers(bandEnd).Layer == DecisionLayer.Layer3Utility
            && EscapeCompletions(flee).Count == 1,
            "po dokonceni uteku hrozba na 27 m (pasmo 25..30 m) L1 nespusti");
        flee.World.MoveEntity("vlk-1", flee.Movement.PositionX + 24.9, 0);
        flee.Decision.NotifyEvent(bandEnd + 1, DecisionEventKind.Detected);
        T.Is(flee.Decision.GetCurrentIntent(bandEnd + 1)?.ActivityId == ActivityIds.Escape
            && flee.Decision.CheckLayers(bandEnd + 1).Layer == DecisionLayer.Layer1Escape,
            "hrozba na 24,9 m L1 znovu spusti");

        // A: zdroj 9 m od trvale Detected hrozby; po utku na 30 m je Eat/Drink vyrazen
        // jako TargetInDanger a 300+ tiku nevznikne kmitani ani nove zvoleni Escape.
        foreach (var (activity, kind, need) in new[]
                 {
                     (ActivityIds.Eat, ResourceKind.Food, "hunger"),
                     (ActivityIds.Drink, ResourceKind.Water, "thirst"),
                 })
        {
            var rig = Build(new[] { ActivityIds.Eat, ActivityIds.Drink, ActivityIds.Rest, ActivityIds.Idle },
                new[] { ActivityIds.Escape, ActivityIds.Eat, ActivityIds.Drink, ActivityIds.Rest },
                hunger: need == "hunger" ? 80 : 0, thirst: need == "thirst" ? 90 : 0, withPerception: true);
            rig.World.AddResource(kind, "zdroj", 1, 0);
            rig.World.AddEntity("vlk-1", 10, 0, WorldEntityKind.Threat);
            rig.Perception!.Phase = AwarenessPhase.Detected;
            rig.Perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Unlisted) };
            rig.Decision.SelectIntent(0);
            rig.Activities.StepActivity(0, Terrain);
            RunTicks(rig, 1, 400);
            var completions = EscapeCompletions(rig);
            var after = completions.Count == 1
                ? Events(rig).Count(e => e.EventId == DecisionEvents.IntentSelected
                    && e.Sequence > completions[0].Sequence
                    && (e.ActivityId == ActivityIds.Escape || e.ActivityId == activity))
                : -1;
            var trace = rig.Decision.GetDecisionTrace(400);
            var rejectedInDanger = false;
            for (var i = 0; trace is not null && i < trace.Value.CandidateCount; i++)
            {
                var candidate = trace.Value.GetCandidate(i);
                rejectedInDanger |= candidate.ActivityId == activity
                    && candidate.Rejection == RejectionReason.TargetInDanger;
            }
            T.Is(completions.Count == 1 && after == 0 && rejectedInDanger
                && rig.Decision.GetCurrentIntent(400)?.ActivityId == ActivityIds.Idle
                && Math.Abs(rig.Movement.PositionX - 10) >= 30,
                $"{activity} u zdroje 9 m od Detected hrozby: po utku vyrazen TargetInDanger, Idle, bez kmitani ({after} vyberu po dokonceni)");

            // Konec Detected: zdroj je znovu pripustny a jedinec ho zvoli.
            rig.Perception.Phase = AwarenessPhase.Calm;
            rig.Perception.Perceived = Array.Empty<PerceivedEntity>();
            rig.Decision.Update(410);
            T.Is(rig.Decision.GetCurrentIntent(410)?.ActivityId == activity,
                $"po konci Detected je {activity} znovu pripustny");
        }

        // A: Rest s cilem mimo nebezpecnou zonu zustava pouzitelny i pri Detected.
        var rest = Build(new[] { ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Escape, ActivityIds.Rest }, fatiguePoints: 30, withPerception: true);
        rest.World.AddEntity("vlk-1", 40, 0, WorldEntityKind.Threat);
        rest.Perception!.Phase = AwarenessPhase.Detected;
        rest.Perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Unlisted) };
        rest.Decision.SelectIntent(0);
        T.Is(rest.Decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Rest,
            "Rest na miste 40 m od Detected hrozby zustava pripustny");
        rest.World.MoveEntity("vlk-1", 27, 0);
        rest.Decision.SelectIntent(1);
        T.Is(rest.Decision.GetCurrentIntent(1)?.ActivityId == ActivityIds.Idle
            && rest.Decision.CheckLayers(1).Layer == DecisionLayer.Layer3Utility,
            "Rest na miste 27 m od Detected hrozby je v nebezpecne zone vyrazen, Idle bez cile zustava");

        // Validace FleeTriggerDistanceM.
        var definitions = new[] { ActivityCatalog.DefinitionFor(ActivityIds.Rest), ActivityCatalog.DefinitionFor(ActivityIds.Idle) };
        T.Is(new DecisionConfiguration(definitions).FleeTriggerDistanceM == 25
            && DecisionConfiguration.Default.FleeTriggerDistanceM == 25
            && new DecisionConfiguration(definitions, fleeSafeDistanceM: 30, fleeTriggerDistanceM: 30).FleeTriggerDistanceM == 30,
            "vychozi vzdalenost spusteni 25 m, rovnost spusteni a bezpecne vzdalenosti je povolena");
        foreach (var bad in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity, 0, -1, 30.001 })
            T.Is(Throws<ArgumentOutOfRangeException>(() => new DecisionConfiguration(definitions,
                    fleeSafeDistanceM: 30, fleeTriggerDistanceM: bad)),
                $"vzdalenost spusteni {bad} se odmitne");
        T.Is(Throws<ArgumentOutOfRangeException>(() => new DecisionConfiguration(definitions, fleeSafeDistanceM: 20)),
            "bezpecna vzdalenost 20 m s vychozim spustenim 25 m se odmitne");

        // Alokace: rozhodovani L3 s kontrolou nebezpecne zony a krok s hysterezi bez alokaci.
        foreach (var withSink in new[] { false, true })
        {
            var sinkLabel = withSink ? "zapnuty" : "vypnuty";
            var danger = Build(new[] { ActivityIds.Eat, ActivityIds.Drink, ActivityIds.Rest, ActivityIds.Idle },
                new[] { ActivityIds.Escape, ActivityIds.Eat, ActivityIds.Drink, ActivityIds.Rest },
                hunger: 80, thirst: 80, withPerception: true, withSink: withSink, sinkCapacity: 256);
            danger.World.AddResource(ResourceKind.Food, "pastvina", 1, 0);
            danger.World.AddResource(ResourceKind.Water, "potok", -1, 0);
            danger.World.AddEntity("vlk-1", 27, 0, WorldEntityKind.Threat);
            danger.Perception!.Phase = AwarenessPhase.Detected;
            danger.Perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Unlisted) };
            var dangerDecision = danger.Decision;
            Action<long> select = t => dangerDecision.SelectIntent(t);
            var allocated = SteadyAllocatedBytes(select, 0, 1000, 10000);
            T.Is(dangerDecision.GetCurrentIntent(11000)?.ActivityId == ActivityIds.Idle && allocated == 0,
                $"L3 s vyrazenim TargetInDanger nealokuje, sink {sinkLabel} ({allocated} B)");

            var running = RunningEscapeRig(withSink, sinkCapacity: 256);
            var runningDecision = running.Decision;
            var runningActivities = running.Activities;
            Action<long> step = t =>
            {
                runningDecision.Update(t);
                runningActivities.StepActivity(t, Terrain);
            };
            // 3 okna po 3 334 krocích: celkem jako dřív asi 10 000 kroků, běžící útěk by delší běh dokončil.
            allocated = SteadyAllocatedBytes(step, 0, 1000, 3334);
            T.Is(runningDecision.GetCurrentIntent(11000)?.ActivityId == ActivityIds.Escape && allocated == 0,
                $"bezici utek s hysterezi L1 v kadenci nealokuje, sink {sinkLabel} ({allocated} B)");
        }
    }
}
