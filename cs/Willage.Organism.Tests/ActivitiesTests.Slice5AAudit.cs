using Willage.Organism.Activities;
using Willage.Organism.Decision;
using Willage.Organism.Needs;
using Willage.Organism.Nutrition;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

/// <summary>
/// Testy chování kroku Feed fáze 5A doplněné nezávislým auditem 5K a 5A:
/// průchod WF.Feed u vlka i býložravce, vazba hmoty a hladu, konec Sated
/// a CarcassDepleted, faktor pokračování ve skóre, kapacita kandidátů
/// a validace složení R5-12 (b).
/// </summary>
public static partial class ActivitiesTests
{
    static void Slice5AAudit()
    {
        FeedWolfUntilSated();
        FeedWolfCarcassDepleted();
        FeedHerbivoresShareCarcass();
        FeedZeroEnergyCarcass();
        FeedContinuationScore();
        FeedSixteenPrey();
        FeedCompositionHuntExecutedWithoutFeed();
        DefaultDefinitionNormalization();
    }

    static List<string> FeedTransitions(BufferedDecisionLogSink sink)
        => sink.Transitions.ToArray().Select(t => t.TransitionId).Where(t => t.StartsWith("TR.Feed.")).ToList();

    static double WolfHungerPerHour()
        => ReferenceCreatures.WolfNeeds.GetDailyGrowthAtAverageActivity(NeedId.Hunger) / 24;

    static double CarcassMass(WorldQueryStub world, double x, double z)
        => world.TryGetNearestResource(ResourceKind.Carcass, x, z, out var c) ? c.RemainingMassKg : 0;

    static IVyziva WolfVyziva(HuntRig rig) => rig.Activities.Vyziva!;

    static double ModelHunger(IVyziva v, long tick)
    {
        var c = v.Species.StomachCapacityKJ;
        var bref = v.EnergyStoreReferenceKJ;
        return (1 - v.StomachKJ(tick) / c) * (50 + 50 * Math.Max(0, 1 - v.EnergyStoreKJ(tick) / bref));
    }

    static void FeedWolfUntilSated()
    {
        T.Section("M06 rez 5B audit: vlk projde WF.Feed az do Sated, zaludek roste presne o energii snedene hmoty");
        var rig = BuildWolf(hunger: 50);
        var v = WolfVyziva(rig);
        rig.World.AddCarcass("mrtvola-1", 3, 0, 60, 502);
        rig.Decision.SelectIntent(0);
        T.Is(rig.Decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Feed
            && rig.Decision.GetCurrentIntent(0)?.Target.ResourceId == "mrtvola-1",
            "hladovy vlk bez koristi zvoli Feed s cilem na mrtvolu");
        var tick = 0L;
        ActivityStepResult result;
        var guard = 0;
        do
        {
            result = rig.Activities.StepActivity(tick, Terrain);
            tick++;
        } while (result.WorkflowStep != "ST.Feed.Feeding" && ++guard < 1000);
        T.Is(result.WorkflowStep == "ST.Feed.Feeding", "vlk dorazi k mrtvole a krmi se");

        var stepTick = tick - 1 + 60;
        var massBefore = CarcassMass(rig.World, 3, 0);
        var stomachBefore = v.StomachKJ(stepTick);
        var step = rig.Activities.StepActivity(stepTick, Terrain);
        var eatenKJ = (massBefore - CarcassMass(rig.World, 3, 0)) * 10 * 502;
        var expectedKJ = Math.Min(v.Species.IntakeRateKJPerHour!.Value * 60 / ModuleCadence.TicksPerGameHour,
            v.Species.StomachCapacityKJ - stomachBefore);
        T.Is(step.Outcome == ActivityOutcome.InProgress && Math.Abs(eatenKJ - expectedKJ) < 1e-6,
            $"za 60 tiku snedena energie = rychlost druhu krat cas oriznuta volnym mistem ({eatenKJ:F3} z {expectedKJ:F3} kJ)");
        T.Is(Math.Abs(v.StomachKJ(stepTick) - stomachBefore - eatenKJ) < 1e-6,
            "zaludek vzrostl presne o energii snedene hmoty (plan 6.1)");
        T.Is(Math.Abs(rig.Needs.Hunger - ModelHunger(v, stepTick)) < 1e-9,
            "hlad potreb je nasobici vzorec ze zaludku a zasobniku");

        guard = 0;
        do
        {
            stepTick += 1;
            result = rig.Activities.StepActivity(stepTick, Terrain);
        } while (result.Outcome == ActivityOutcome.InProgress && ++guard < 20000);
        var transitions = FeedTransitions(rig.Sink);
        T.Is(result.Outcome == ActivityOutcome.Completed && result.WorkflowStep == "ST.Feed.Done"
            && rig.Needs.Hunger == 0 && v.StomachKJ(stepTick) == v.Species.StomachCapacityKJ
            && transitions.SequenceEqual(new[] { "TR.Feed.01", "TR.Feed.02", "TR.Feed.03" }),
            "Feed konci v Done pri hladu 0 a plnem zaludku, prechody TR.Feed.01, 02, 03 v poradi");
        T.Is(HuntEvents(rig).Count(e => e.EventId == DecisionEvents.IntentCompleted
                && e.ActivityId == ActivityIds.Feed && e.CompletionReason == CompletionReason.Sated) == 1
            && !HuntEvents(rig).Any(e => e.CompletionReason == CompletionReason.StomachFull),
            "soubeh hladu 0 a plneho zaludku konci Sated, ne StomachFull (plan 6.1 a 5.7)");
        T.Is(CarcassMass(rig.World, 3, 0) > 0, "mrtvola po nasyceni zustava s hmotou");
    }

    static void FeedWolfCarcassDepleted()
    {
        T.Section("M06 rez 5B audit: mala mrtvola konci CarcassDepleted, ucet energie sedi");
        var rig = BuildWolf(hunger: 90);
        var v = WolfVyziva(rig);
        rig.World.AddCarcass("mrtvola-1", 3, 0, 0.5, 502);
        var s0 = v.StomachKJ(0);
        var b0 = v.EnergyStoreKJ(0);
        rig.Decision.SelectIntent(0);
        var tick = 0L;
        var last = 0L;
        ActivityStepResult result;
        var guard = 0;
        do
        {
            last = tick;
            result = rig.Activities.StepActivity(tick, Terrain);
            tick += 6;
        } while (result.Outcome == ActivityOutcome.InProgress && ++guard < 5000);
        rig.World.TryGetResource(ResourceKind.Carcass, "mrtvola-1", out var left);
        var hours = last / (double)ModuleCadence.TicksPerGameHour;
        var account = v.StomachKJ(last) + v.EnergyStoreKJ(last) - s0 - b0 + v.Species.EnergyPerGameHour * hours;
        T.Is(result.Outcome == ActivityOutcome.Completed && left.RemainingMassKg == 0 && !left.Available,
            "mrtvola je vycerpana, nedostupna a Feed dokoncen");
        T.Is(HuntEvents(rig).Any(e => e.EventId == DecisionEvents.IntentCompleted
                && e.ActivityId == ActivityIds.Feed && e.CompletionReason == CompletionReason.CarcassDepleted),
            "IntentCompleted Feed s duvodem CarcassDepleted");
        T.Is(Math.Abs(account - 0.5 * 10 * 502) < 1e-6,
            $"ucet energie: prirustek zaludku a zasobniku plus vydej = energie 0,5 kg ({account:F6} kJ)");
    }

    static void FeedHerbivoresShareCarcass()
    {
        T.Section("M06 rez 5B audit: dva byloziravci na jedne mrtvole, zachovani hmoty a energie, Q1 A");
        var world = new WorldQueryStub();
        world.AddCarcass("mrtvola-1", 3, 0, 1, 502);
        var a = Build(new[] { ActivityIds.Feed, ActivityIds.Idle }, new[] { ActivityIds.Feed },
            hunger: 80, sharedWorld: world);
        var b = Build(new[] { ActivityIds.Feed, ActivityIds.Idle }, new[] { ActivityIds.Feed },
            hunger: 80, sharedWorld: world, positionX: 1);
        var va = a.Activities.Vyziva!;
        var vb = b.Activities.Vyziva!;
        var start = va.StomachKJ(0) + va.EnergyStoreKJ(0) + vb.StomachKJ(0) + vb.EnergyStoreKJ(0);
        a.Decision.SelectIntent(0);
        b.Decision.SelectIntent(0);
        T.Is(a.Decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Feed
            && b.Decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Feed,
            "oba byloziravci zvoli Feed (Feed bez Hunt je dovoleny)");
        var tick = 0L;
        var last = 0L;
        ActivityStepResult ra = default, rb = default;
        var doneA = false;
        var doneB = false;
        var guard = 0;
        while ((!doneA || !doneB) && ++guard < 20000)
        {
            last = tick;
            if (!doneA) { ra = a.Activities.StepActivity(tick, Terrain); doneA = ra.Outcome != ActivityOutcome.InProgress; }
            if (!doneB) { rb = b.Activities.StepActivity(tick, Terrain); doneB = rb.Outcome != ActivityOutcome.InProgress; }
            tick += 6;
        }
        var hours = last / (double)ModuleCadence.TicksPerGameHour;
        var end = va.StomachKJ(last) + va.EnergyStoreKJ(last) + vb.StomachKJ(last) + vb.EnergyStoreKJ(last);
        var account = end - start + 2 * va.Species.EnergyPerGameHour * hours;
        T.Is(ra.Outcome == ActivityOutcome.Completed && rb.Outcome == ActivityOutcome.Completed
            && CarcassMass(world, 3, 0) == 0,
            $"obe krmeni skonci Completed, mrtvola je vycerpana ({ra.Outcome}, {rb.Outcome})");
        T.Is(Math.Abs(account - 1 * 10 * 502) < 1e-6,
            $"oba dohromady prijali presne energii 1 kg mrtvoly podle dat byloziravce ({account:F6} kJ)");
        T.Is(Events(b).Any(e => e.EventId == DecisionEvents.IntentCompleted
                && e.ActivityId == ActivityIds.Feed && e.CompletionReason == CompletionReason.CarcassDepleted)
            && FeedTransitions(b.Sink).SequenceEqual(new[] { "TR.Feed.01", "TR.Feed.02", "TR.Feed.03" })
            && FeedTransitions(a.Sink).SequenceEqual(new[] { "TR.Feed.01", "TR.Feed.02", "TR.Feed.03" }),
            "oba konci TR.Feed.03; druhy krmici po dojedene mrtvole CarcassDepleted (Q1 A)");
    }

    static void FeedZeroEnergyCarcass()
    {
        T.Section("M06 rez 5B audit: mrtvola s energii 0 neni zdroj Feed (Q2 A)");
        var rig = BuildWolf(hunger: 50);
        rig.World.AddCarcass("mrtvola-0", 3, 0, 2, 0);
        T.Is(rig.World.TryGetNearestResource(ResourceKind.Carcass, 0, 0, out var carcass)
            && !carcass.Available && carcass.RemainingMassKg == 2,
            "stub hlasi mrtvolu s energii 0 jako nedostupnou");
        rig.Decision.SelectIntent(0);
        var intent = rig.Decision.GetCurrentIntent(0);
        T.Is(intent?.ActivityId != ActivityIds.Feed || intent?.Target.ResourceId != "mrtvola-0",
            "hladovy vlk nezvoli Feed na mrtvolu bez energie");
        T.Is(CarcassMass(rig.World, 3, 0) == 2 && rig.Needs.Hunger >= 49,
            "hmota mrtvoly a hlad se nemeni bez platneho krmeni");
    }

    static double Priority(TraceCandidate c)
        => c.NeedStrength * c.TargetValue * c.DistanceFactor * c.Weight * c.Multiplier;

    static void FeedContinuationScore()
    {
        T.Section("M06 rez 5A audit: faktor pokracovani v skore po MarkExistingOrigins, trace s puvodni cenou");
        var rig = BuildWolf(hunger: 60);
        rig.World.AddCarcass("mrtvola-1", 30, 0, 60, 502);
        rig.Decision.SelectIntent(0);
        var fresh = TraceFor(rig, 0, ActivityIds.Feed);
        T.Is(fresh is { Selected: true } && fresh.Value.Origin != CandidateOrigin.Current
            && fresh.Value.Score < Priority(fresh.Value) - 1e-6,
            "novy kandidat Feed plati cenu");
        rig.Activities.StepActivity(0, Terrain);
        rig.Activities.StepActivity(1, Terrain);
        rig.Decision.SelectIntent(2);
        var current = TraceFor(rig, 2, ActivityIds.Feed);
        T.Is(current is { Origin: CandidateOrigin.Current }
            && Math.Abs(current.Value.Score - Priority(current.Value)) < 1e-9
            && current.Value.CostTime == 0.3 && current.Value.CostFatigue == 0.1 && current.Value.CostMaterial == 0.3,
            "bezici Feed ma cenu 0 ve skore, trace nese puvodni slozky ceny");

        var hunt = BuildWolf(hunger: 80);
        PerceivePrey(hunt, 60);
        hunt.Decision.SelectIntent(0);
        hunt.Activities.StepActivity(0, Terrain);
        hunt.Activities.StepActivity(1, Terrain);
        hunt.Decision.SelectIntent(2);
        var huntCurrent = TraceFor(hunt, 2, ActivityIds.Hunt);
        T.Is(huntCurrent is { Origin: CandidateOrigin.Current }
            && huntCurrent.Value.Score < Priority(huntCurrent.Value) - 1e-6,
            "bezici Hunt (faktor 1) cenu plati dal");
    }

    static void FeedSixteenPrey()
    {
        T.Section("M06 rez 5A audit: Feed pred Hunt neni vytlacen 16 vnimanymi korist");
        var rig = BuildWolf(hunger: 80);
        rig.World.AddCarcass("mrtvola-1", 5, 0, 60, 502);
        var perceived = new PerceivedEntity[16];
        for (var i = 0; i < perceived.Length; i++)
        {
            var id = "jelen-" + i;
            rig.World.AddEntity(id, 20 + i, 0, WorldEntityKind.Prey);
            perceived[i] = new PerceivedEntity(id, 0.9, RelationKind.Unlisted);
        }
        rig.Perception.Perceived = perceived;
        rig.Decision.SelectIntent(0);
        var feed = TraceFor(rig, 0, ActivityIds.Feed);
        T.Is(feed is { Admissible: true }, "kandidat Feed je v trace i pri 16 korist");
    }

    static void FeedCompositionHuntExecutedWithoutFeed()
    {
        T.Section("M06 rez 5A audit: R5-12 (b) provadeny Hunt vyzaduje provadeny Feed");
        T.Is(Throws<ArgumentException>(() => BuildWolf(
                decisionConfiguration: new DecisionConfiguration(new[]
                {
                    ActivityCatalog.DefinitionFor(ActivityIds.Drink),
                    ActivityCatalog.DefinitionFor(ActivityIds.Rest),
                    ActivityCatalog.DefinitionFor(ActivityIds.Idle),
                }),
                activitiesConfiguration: new ActivitiesConfiguration(
                    new[] { ActivityIds.Hunt, ActivityIds.Escape, ActivityIds.Drink, ActivityIds.Rest },
                    drinkEffectPointsPerGameHour: 30))),
            "Hunt v ExecutedActivities bez Feed se odmitne i bez Hunt v rozhodovani");
    }

    static void DefaultDefinitionNormalization()
    {
        T.Section("M06 rez 5K a 5A audit: default(ActivityDefinition) a default(ResponseCurve)");
        var definition = default(ActivityDefinition);
        T.Is(definition.ContinuationCostFactor == 1, "default definice ma faktor pokracovani 1");
        T.Is(definition.NeedCurve.Evaluate(0.3) == 0.3 && default(ResponseCurve).Evaluate(0.7) == 0.7,
            "default definice i default krivka jsou linearni identita");
    }
}
