using System.Diagnostics;
using Willage.Organism.Activities;
using Willage.Organism.Decision;
using Willage.Organism.Movement;
using Willage.Organism.Needs;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

/// <summary>
/// Testy řezu 3B M06: WF.Escape, WF.Eat a WF.Drink, scénář SCN.07 jelen
/// s potřebami a útěk, alokace a výkon celého kroku včetně WorldQuery.
/// Hodnoty nastavení jsou pracovní, pokud nejsou rozhodnuté (bezpečná
/// vzdálenost jelena 30 m, jednotky účinku body za herní hodinu).
/// </summary>
public static partial class ActivitiesTests
{
    static void Slice3B()
    {
        EscapeWorkflow();
        EscapeEdgeCases();
        EatWorkflow();
        DrinkWorkflow();
        EatDrinkTargetLost();
        StateMidWorkflow();
        Scenario07();
        Slice3BAllocationsAndPerformance();
    }

    static Rig EscapeRig(double threatX, double threatZ = 0)
    {
        var rig = Build(new[] { ActivityIds.Eat, ActivityIds.Drink, ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Escape, ActivityIds.Eat, ActivityIds.Drink, ActivityIds.Rest },
            hunger: 80, withPerception: true);
        rig.World.AddResource(ResourceKind.Food, "pastvina", 1, 0);
        rig.World.AddEntity("vlk-1", threatX, threatZ, WorldEntityKind.Threat);
        rig.Perception!.Phase = AwarenessPhase.Detected;
        rig.Perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Unlisted) };
        rig.Decision.SelectIntent(0);
        return rig;
    }

    static void EscapeWorkflow()
    {
        T.Section("M06 rez 3B: WF.Escape do bezpecne vzdalenosti s drzenim");
        var rig = EscapeRig(threatX: 10);
        T.Is(rig.Decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Escape,
            "Detected hrozba vynuti Escape vrstvou L1");
        var first = rig.Activities.StepActivity(0, Terrain);
        T.Is(first.Outcome == ActivityOutcome.InProgress && first.WorkflowStep == "ST.Escape.Running"
            && TransitionIds(rig).Contains("TR.Escape.01")
            && TransitionIds(rig).Contains("TR.Escape.02")
            && TransitionIds(rig).Contains("TR.Escape.03"),
            "Escape projde retez Start -> EvaluateThreat -> ChooseSafePoint -> Running v jednom kroku");
        T.Is(rig.Movement.PositionX <= 0, "jelen v prvnim kroku jeste stoji na miste (pohyb krok 0)");
        rig.Activities.StepActivity(1, Terrain);
        T.Is(rig.Movement.PositionX < 0, "jelen utika pryc od hrozby na zapad");

        // Detected mezitim skonci, ale Escape drzi az do bezpecne vzdalenosti.
        rig.Perception!.Phase = AwarenessPhase.Calm;
        rig.Perception.Perceived = Array.Empty<PerceivedEntity>();
        var tick = 0L;
        var distanceBeforeLast = 0.0;
        ActivityStepResult result;
        var guard = 0;
        do
        {
            distanceBeforeLast = Math.Abs(rig.Movement.PositionX - 10);
            tick++;
            rig.Decision.Update(tick);
            result = rig.Activities.StepActivity(tick, Terrain);
        } while (result.Outcome == ActivityOutcome.InProgress && ++guard < 1000);
        var finalDistance = Math.Abs(rig.Movement.PositionX - 10);
        T.Is(result.Outcome == ActivityOutcome.Completed
            && result.WorkflowStep == "ST.Escape.SafeReached"
            && TransitionIds(rig).Contains("TR.Escape.04"),
            "Escape se dokonci pres SafeReached s TR.Escape.04");
        T.Is(distanceBeforeLast < 30 && finalDistance >= 30 && finalDistance < 31,
            $"utek konci az na bezpecne vzdalenosti 30 m, ne driv ({distanceBeforeLast:F2} -> {finalDistance:F2} m)");
        T.Is(Events(rig).Any(e => e.EventId == DecisionEvents.IntentCompleted
                && e.ActivityId == ActivityIds.Escape && e.Producer == ModuleIds.Activities),
            "IntentCompleted Escape od cinnosti v logu");
        T.Is(rig.Decision.GetCurrentIntent(tick)?.ActivityId != ActivityIds.Escape,
            "po SafeReached rozhoduje M06 znovu a Escape uz nebezi");
        T.Is(!rig.Movement.HasMoveTarget, "po SafeReached pohyb stoji");
    }

    static void EscapeEdgeCases()
    {
        T.Section("M06 rez 3B: WF.Escape hranicni stavy");
        // Hrozba se pohybuje: poloha se dotazuje kazdy krok, smer uteku se obnovuje.
        var moving = EscapeRig(threatX: 10);
        moving.Activities.StepActivity(0, Terrain);
        var xAfterFirst = moving.Movement.PositionX;
        moving.World.MoveEntity("vlk-1", -20, 0);
        moving.Activities.StepActivity(1, Terrain);
        T.Is(moving.Movement.PositionX > xAfterFirst,
            "hrozba presunuta na druhou stranu obrati smer uteku");

        // Vzdalenost 0, stojici jelen: utek ve smeru kladne osy x, zadny NaN.
        var zero = EscapeRig(threatX: 0);
        var zeroResult = zero.Activities.StepActivity(0, Terrain);
        zero.Activities.StepActivity(1, Terrain);
        T.Is(zeroResult.Outcome == ActivityOutcome.InProgress
            && zero.Movement.PositionX > 0 && double.IsFinite(zero.Movement.PositionX),
            "vzdalenost 0 u stojiciho jelena: utek smerem +x bez NaN");

        // Vzdalenost 0, jelen v pohybu na sever: utek pokracuje smerem pohybu.
        var running = EscapeRig(threatX: 0);
        running.Movement.MoveToward(new MoveTarget(0, 100));
        running.Movement.Step(1, Terrain);
        var zBefore = running.Movement.PositionZ;
        running.Activities.StepActivity(2, Terrain);
        T.Is(running.Movement.PositionZ > zBefore && Math.Abs(running.Movement.PositionX) < 1e-9,
            "vzdalenost 0 u beziciho jelena: utek smerem aktualniho pohybu");

        // Dosah vidění mensi nez bezpecna vzdalenost a hrozba uz neni vnimana:
        // utek konci driv nez na 30 m (pracovni vyklad rozhodnuti Jana).
        var vision = Build(new[] { ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Escape, ActivityIds.Rest }, withPerception: true,
            activitiesConfiguration: new ActivitiesConfiguration(
                new[] { ActivityIds.Escape, ActivityIds.Rest }, fleeSafeDistanceM: 100));
        vision.World.AddEntity("vlk-1", 10, 0, WorldEntityKind.Threat);
        vision.Perception!.Phase = AwarenessPhase.Detected;
        vision.Perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Unlisted) };
        vision.Decision.SelectIntent(0);
        vision.Activities.StepActivity(0, Terrain);
        vision.Perception.Phase = AwarenessPhase.Calm;
        vision.Perception.Perceived = Array.Empty<PerceivedEntity>();
        ActivityStepResult visionResult;
        var visionTick = 0L;
        var guard = 0;
        do
        {
            visionTick++;
            visionResult = vision.Activities.StepActivity(visionTick, Terrain);
        } while (visionResult.Outcome == ActivityOutcome.InProgress && ++guard < 1000);
        var visionDistance = Math.Abs(vision.Movement.PositionX - 10);
        T.Is(visionResult.Outcome == ActivityOutcome.Completed && visionDistance < 100
            && visionDistance >= vision.Perception.Species.VisionRangeM,
            $"utek konci za dosahem videni, kdyz je mensi nez bezpecna vzdalenost ({visionDistance:F1} m)");

        // Hrozba zmizi ze sveta uprostred drzeneho uteku (Detected uz skoncil):
        // Escape se dokonci jako bezpecny pres SafeReached, ne Failed (plan 5.4 bod 2).
        var vanished = EscapeRig(threatX: 10);
        vanished.Activities.StepActivity(0, Terrain);
        vanished.Perception!.Phase = AwarenessPhase.Calm;
        vanished.Perception.Perceived = Array.Empty<PerceivedEntity>();
        vanished.Decision.Update(1);
        var vanishedRunning = vanished.Activities.StepActivity(1, Terrain);
        vanished.World.RemoveEntity("vlk-1");
        vanished.Decision.Update(2);
        var vanishedResult = vanished.Activities.StepActivity(2, Terrain);
        T.Is(vanishedRunning.Outcome == ActivityOutcome.InProgress
            && Math.Abs(vanished.Movement.PositionX - 10) < 30
            && vanishedResult.Outcome == ActivityOutcome.Completed
            && vanishedResult.WorkflowStep == "ST.Escape.SafeReached"
            && !vanished.Movement.HasMoveTarget
            && vanished.Decision.GetCurrentIntent(2)?.ActivityId != ActivityIds.Escape,
            "hrozba zmizela ze sveta behem uteku pod 30 m: SafeReached, pohyb stoji, M06 rozhoduje znovu");

        // Kolaps behem uteku: krok bez pokroku, L2 prerusi i drzeny Escape.
        var collapsed = EscapeRig(threatX: 10);
        collapsed.Activities.StepActivity(0, Terrain);
        collapsed.Needs.AddFatigue(1, 80);
        var xBeforeCollapse = collapsed.Movement.PositionX;
        var collapsedStep = collapsed.Activities.StepActivity(2, Terrain);
        T.Is(collapsedStep.Outcome == ActivityOutcome.InProgress
            && collapsed.Movement.PositionX == xBeforeCollapse,
            "kolaps behem Escape: krok bez pohybu");
        collapsed.Decision.Update(10);
        T.Is(collapsed.Decision.GetCurrentIntent(10)?.ActivityId == ActivityIds.Rest,
            "L2 vynuceny Rest prerusi i drzeny Escape pri kolapsu");
    }

    static void EatWorkflow()
    {
        T.Section("M06 rez 3B: WF.Eat presun, ucinek a dokonceni");
        var rig = Build(new[] { ActivityIds.Eat, ActivityIds.Drink, ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Escape, ActivityIds.Eat, ActivityIds.Drink, ActivityIds.Rest },
            hunger: 80, withPerception: true);
        rig.World.AddResource(ResourceKind.Food, "pastvina", 5, 0);
        rig.Decision.SelectIntent(0);
        T.Is(rig.Decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Eat
            && rig.Decision.GetCurrentIntent(0)?.Target.ResourceId == "pastvina",
            "hladovy jelen zvoli Eat s cilem nesoucim ResourceId");
        var tick = 0L;
        ActivityStepResult result;
        var guard = 0;
        do
        {
            result = rig.Activities.StepActivity(tick, Terrain);
            tick++;
        } while (result.WorkflowStep != "ST.Eat.Eating" && ++guard < 1000);
        T.Is(result.WorkflowStep == "ST.Eat.Eating"
            && TransitionIds(rig).Contains("TR.Eat.01")
            && TransitionIds(rig).Contains("TR.Eat.02")
            && TransitionIds(rig).Contains("TR.Eat.03")
            && Math.Abs(rig.Movement.PositionX - 5) <= 1,
            "jelen dorazi ke zdroji v toleranci a prejde do Eating s TR.Eat.01 az 03");
        var hungerAtEating = rig.Needs.Hunger;
        T.Is(hungerAtEating > 79, "hlad behem presunu neklesa, ucinek bezi az po dorazeni");

        // Ucinek presnou hodnotou: rychlost 20 bodu za herni hodinu, mezera 600 tiku
        // je jedna herni hodina; rust hladu za tu dobu je pod 2 body.
        var eatingTick = tick - 1;
        var afterHour = rig.Activities.StepActivity(eatingTick + 600, Terrain);
        var drop = hungerAtEating - rig.Needs.Hunger;
        T.Is(afterHour.Outcome == ActivityOutcome.InProgress && drop > 18 && drop <= 20,
            $"Eating snizi hlad o rychlost krat tiky/600 ({drop:F2} bodu za herni hodinu)");

        // Dokonceni na nule.
        var doneTick = eatingTick + 600;
        ActivityStepResult done;
        guard = 0;
        do
        {
            doneTick += 600;
            done = rig.Activities.StepActivity(doneTick, Terrain);
        } while (done.Outcome == ActivityOutcome.InProgress && ++guard < 20);
        T.Is(done.Outcome == ActivityOutcome.Completed && done.WorkflowStep == "ST.Eat.Done"
            && TransitionIds(rig).Contains("TR.Eat.04") && rig.Needs.Hunger <= 0.01,
            "Eat se dokonci pres Done, kdyz hlad klesne na 0");
        T.Is(Events(rig).Any(e => e.EventId == DecisionEvents.IntentCompleted
                && e.ActivityId == ActivityIds.Eat && e.Producer == ModuleIds.Activities),
            "IntentCompleted Eat od cinnosti v logu");

        // Jednotky: rychlost 6000 bodu za herni hodinu a mezera 6 tiku je 60 bodu,
        // ne 60krat vic ani min (zamena realnych a hernich sekund je chyba radu 60x).
        var units = Build(new[] { ActivityIds.Eat, ActivityIds.Idle },
            new[] { ActivityIds.Eat }, hunger: 80,
            activitiesConfiguration: new ActivitiesConfiguration(new[] { ActivityIds.Eat },
                eatEffectPointsPerGameHour: 6000));
        units.World.AddResource(ResourceKind.Food, "pastvina", 0, 0);
        units.Decision.SelectIntent(0);
        units.Activities.StepActivity(0, Terrain);
        units.Activities.StepActivity(6, Terrain);
        T.Is(Math.Abs(units.Needs.Hunger - 20) < 0.05,
            $"ucinek Eat je rate krat tiky/600 ({units.Needs.Hunger:F3} bodu po 6 ticich)");

        // Planovane tiky ukonci Eat driv nez nula hladu.
        var plannedDefinition = new ActivityDefinition(ActivityIds.Eat, NeedId.Hunger, TriggerKind.Need,
            "NEED.Hunger", "WF.Eat", TargetKind.Point, ResourceKind.Food,
            costTime: 0.2, costFatigue: 0.1, costMaterial: 0.3, plannedTicks: 600);
        var planned = Build(Array.Empty<string>(), new[] { ActivityIds.Eat }, hunger: 80,
            decisionConfiguration: new DecisionConfiguration(new[]
            {
                plannedDefinition, ActivityCatalog.DefinitionFor(ActivityIds.Idle),
            }));
        planned.World.AddResource(ResourceKind.Food, "pastvina", 0, 0);
        planned.Decision.SelectIntent(0);
        planned.Activities.StepActivity(0, Terrain);
        var plannedDone = planned.Activities.StepActivity(600, Terrain);
        T.Is(plannedDone.Outcome == ActivityOutcome.Completed && planned.Needs.Hunger > 0,
            "uplynule PlannedTicks dokonci Eat i pred nulou hladu");
    }

    static void DrinkWorkflow()
    {
        T.Section("M06 rez 3B: WF.Drink presun, CheckSafety a ucinek");
        var rig = Build(new[] { ActivityIds.Eat, ActivityIds.Drink, ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Escape, ActivityIds.Eat, ActivityIds.Drink, ActivityIds.Rest },
            thirst: 90, withPerception: true);
        rig.World.AddResource(ResourceKind.Water, "potok", 3, 0);
        rig.Decision.SelectIntent(0);
        T.Is(rig.Decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Drink
            && rig.Decision.GetCurrentIntent(0)?.Target.ResourceId == "potok",
            "ziznivy jelen zvoli Drink s cilem nesoucim ResourceId");
        var tick = 0L;
        ActivityStepResult result;
        var guard = 0;
        do
        {
            result = rig.Activities.StepActivity(tick, Terrain);
            tick++;
        } while (result.WorkflowStep != "ST.Drink.Drinking" && ++guard < 1000);
        T.Is(result.WorkflowStep == "ST.Drink.Drinking"
            && TransitionIds(rig).Contains("TR.Drink.01")
            && TransitionIds(rig).Contains("TR.Drink.02")
            && TransitionIds(rig).Contains("TR.Drink.03"),
            "jelen dorazi k vode a prejde pres CheckSafety do Drinking");
        var thirstAtDrinking = rig.Needs.Thirst;
        var drinkingTick = tick - 1;
        rig.Activities.StepActivity(drinkingTick + 600, Terrain);
        var drop = thirstAtDrinking - rig.Needs.Thirst;
        T.Is(drop > 27 && drop <= 30,
            $"Drinking snizi zizen o rychlost krat tiky/600 ({drop:F2} bodu za herni hodinu)");
        var doneTick = drinkingTick + 600;
        ActivityStepResult done;
        guard = 0;
        do
        {
            doneTick += 600;
            done = rig.Activities.StepActivity(doneTick, Terrain);
        } while (done.Outcome == ActivityOutcome.InProgress && ++guard < 20);
        T.Is(done.Outcome == ActivityOutcome.Completed && done.WorkflowStep == "ST.Drink.Done"
            && TransitionIds(rig).Contains("TR.Drink.04") && rig.Needs.Thirst <= 0.01,
            "Drink se dokonci pres Done, kdyz zizen klesne na 0");
    }

    static void EatDrinkTargetLost()
    {
        T.Section("M06 rez 3B: ztrata zdroje pres TargetLost");
        // Zdroj zmizi pred dorazenim a zadny jiny ve svete neni.
        var before = Build(new[] { ActivityIds.Eat, ActivityIds.Idle },
            new[] { ActivityIds.Eat }, hunger: 80);
        before.World.AddResource(ResourceKind.Food, "pastvina", 20, 0);
        before.Decision.SelectIntent(0);
        before.Activities.StepActivity(0, Terrain);
        before.World.RemoveResource("pastvina");
        var lostBefore = before.Activities.StepActivity(1, Terrain);
        T.Is(lostBefore.Outcome == ActivityOutcome.Failed
            && Events(before).Any(e => e.EventId == DecisionEvents.TargetLost
                && e.Producer == ModuleIds.Activities)
            && before.Decision.GetCurrentIntent(1)?.ActivityId == ActivityIds.Idle,
            "zdroj zmizely pred dorazenim: Failed, TargetLost a prepoctet na Idle");

        // Zdroj zmizi behem ucinku.
        var during = Build(new[] { ActivityIds.Eat, ActivityIds.Idle },
            new[] { ActivityIds.Eat }, hunger: 80);
        during.World.AddResource(ResourceKind.Food, "pastvina", 0, 0);
        during.Decision.SelectIntent(0);
        during.Activities.StepActivity(0, Terrain);
        during.World.RemoveResource("pastvina");
        var lostDuring = during.Activities.StepActivity(10, Terrain);
        T.Is(lostDuring.Outcome == ActivityOutcome.Failed
            && Events(during).Any(e => e.EventId == DecisionEvents.TargetLost),
            "zdroj zmizely behem Eating: Failed a TargetLost");

        // Jine id zdroje u jelena behem ucinku neni tyz zdroj.
        var other = Build(new[] { ActivityIds.Eat, ActivityIds.Idle },
            new[] { ActivityIds.Eat }, hunger: 80);
        other.World.AddResource(ResourceKind.Food, "pastvina", 0, 0);
        other.Decision.SelectIntent(0);
        other.Activities.StepActivity(0, Terrain);
        other.World.RemoveResource("pastvina");
        other.World.AddResource(ResourceKind.Food, "jina-pastvina", 0, 0);
        var lostOther = other.Activities.StepActivity(10, Terrain);
        T.Is(lostOther.Outcome == ActivityOutcome.Failed
            && Events(other).Any(e => e.EventId == DecisionEvents.TargetLost),
            "jine ResourceId behem Eating je ztrata cile, ne pokracovani");

        // Zdroj se stane nedostupnym po vyberu, pred dorazenim.
        var unavailable = Build(new[] { ActivityIds.Drink, ActivityIds.Idle },
            new[] { ActivityIds.Drink }, thirst: 90);
        unavailable.World.AddResource(ResourceKind.Water, "potok", 0, 0);
        unavailable.Decision.SelectIntent(0);
        unavailable.World.RemoveResource("potok");
        unavailable.World.AddResource(ResourceKind.Water, "potok", 0, 0, available: false);
        var lostUnavailable = unavailable.Activities.StepActivity(0, Terrain);
        T.Is(lostUnavailable.Outcome == ActivityOutcome.Failed
            && Events(unavailable).Any(e => e.EventId == DecisionEvents.TargetLost),
            "nedostupny zdroj pri dorazeni: Failed a TargetLost");
    }

    static void StateMidWorkflow()
    {
        T.Section("M06 rez 3B: ulozeni a obnoveni uprostred Eating a Escape");
        var eat = Build(new[] { ActivityIds.Eat, ActivityIds.Idle },
            new[] { ActivityIds.Eat }, hunger: 80);
        eat.World.AddResource(ResourceKind.Food, "pastvina", 0, 0);
        eat.Decision.SelectIntent(0);
        eat.Activities.StepActivity(0, Terrain);
        eat.Activities.StepActivity(600, Terrain);
        var eatState = eat.Activities.ExportState();
        var hungerBefore = eat.Needs.Hunger;
        eat.Activities.ImportState(eatState);
        var repeat = eat.Activities.StepActivity(600, Terrain);
        T.Is(repeat.Outcome == ActivityOutcome.InProgress
            && Math.Abs(eat.Needs.Hunger - hungerBefore) < 1e-12,
            "obnoveni uprostred Eating nezdvoji ucinek");
        var continued = eat.Activities.StepActivity(1200, Terrain);
        T.Is(continued.WorkflowStep == "ST.Eat.Eating" && eat.Needs.Hunger < hungerBefore - 18,
            "po obnoveni Eating pokracuje z arrived a elapsed");

        var flee = EscapeRig(threatX: 10);
        flee.Activities.StepActivity(0, Terrain);
        flee.Activities.StepActivity(10, Terrain);
        var fleeState = flee.Activities.ExportState();
        var xBefore = flee.Movement.PositionX;
        flee.Activities.ImportState(fleeState);
        var fleeRepeat = flee.Activities.StepActivity(10, Terrain);
        T.Is(fleeRepeat.Outcome == ActivityOutcome.InProgress
            && flee.Movement.PositionX == xBefore,
            "obnoveni uprostred Escape nezdvoji krok pohybu");
        flee.Activities.StepActivity(11, Terrain);
        T.Is(flee.Movement.PositionX < xBefore, "po obnoveni Escape pokracuje v uteku");
    }

    /// <summary>
    /// SCN.07 podle planu rezu 3 sekce 9.1: jelen s hladem, zizni a unavou projde
    /// Eat, Drink a Rest, hlad znovu vzroste a behem dalsiho Eat ho Detected
    /// hrozba prerusi do Escape, ktery drzi pres konec Detected az do bezpecne
    /// vzdalenosti 30 m. Krokuje se po tiku v poradi planu 5.1.
    /// </summary>
    static (Rig Rig, double EscapeDistance, double DistanceBeforeEscapeEnd) RunScenario07()
    {
        var rig = Build(new[] { ActivityIds.Eat, ActivityIds.Drink, ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Escape, ActivityIds.Eat, ActivityIds.Drink, ActivityIds.Rest },
            hunger: 70, thirst: 50, fatiguePoints: 20, withPerception: true,
            decisionParameters: new DecisionParameters { CommitmentTicks = 1000 },
            activitiesConfiguration: new ActivitiesConfiguration(
                new[] { ActivityIds.Escape, ActivityIds.Eat, ActivityIds.Drink, ActivityIds.Rest },
                eatEffectPointsPerGameHour: 200, drinkEffectPointsPerGameHour: 300));
        rig.World.AddResource(ResourceKind.Food, "pastvina", 4, 0);
        rig.World.AddResource(ResourceKind.Water, "potok", -4, 0);
        rig.Decision.SelectIntent(0);

        var tick = 0L;
        void Step()
        {
            tick++;
            rig.Decision.Update(tick);
            rig.Activities.StepActivity(tick, Terrain);
            rig.Needs.Update(tick);
        }

        // Eat, Drink a Rest po sobe podle potreb; kazde dokonceni spusti nove
        // rozhodnuti pres NotifyEvent. Konec faze je Idle s uspokojenymi potrebami.
        var guard = 0;
        while (rig.Decision.GetCurrentIntent(tick)?.ActivityId != ActivityIds.Idle && ++guard < 30000)
            Step();

        // Hlad znovu vzroste a jelen zacne jist; behem Eating se objevi hrozba.
        guard = 0;
        while (rig.Decision.GetCurrentIntent(tick)?.WorkflowStep != "ST.Eat.Eating" && ++guard < 60000)
            Step();
        var threatX = rig.Movement.PositionX + 8;
        rig.World.AddEntity("vlk-1", threatX, 0, WorldEntityKind.Threat);
        rig.Perception!.Phase = AwarenessPhase.Detected;
        rig.Perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Unlisted) };
        rig.Decision.NotifyEvent(tick, DecisionEventKind.Detected);
        Step();
        // Detected skonci, Escape drzi az do bezpecne vzdalenosti.
        rig.Perception.Phase = AwarenessPhase.Calm;
        rig.Perception.Perceived = Array.Empty<PerceivedEntity>();
        var distanceBeforeEnd = Math.Abs(rig.Movement.PositionX - threatX);
        guard = 0;
        while (rig.Decision.GetCurrentIntent(tick)?.ActivityId == ActivityIds.Escape && ++guard < 1000)
        {
            distanceBeforeEnd = Math.Abs(rig.Movement.PositionX - threatX);
            Step();
        }
        var escapeDistance = Math.Abs(rig.Movement.PositionX - threatX);
        return (rig, escapeDistance, distanceBeforeEnd);
    }

    static void Scenario07()
    {
        T.Section("SCN.07 jelen s potrebami a utek (rez 3B)");
        var (rig, escapeDistance, distanceBeforeEnd) = RunScenario07();
        var transitions = TransitionIds(rig);
        foreach (var tr in new[]
                 {
                     "TR.Eat.01", "TR.Eat.02", "TR.Eat.03", "TR.Eat.04",
                     "TR.Drink.01", "TR.Drink.02", "TR.Drink.03", "TR.Drink.04",
                     "TR.Rest.01", "TR.Rest.02", "TR.Rest.03", "TR.Rest.04",
                     "TR.Escape.01", "TR.Escape.02", "TR.Escape.03", "TR.Escape.04",
                 })
            T.Is(transitions.Contains(tr), $"SCN.07 log nese prechod {tr}");
        T.Is(transitions.IndexOf("TR.Eat.04") < transitions.IndexOf("TR.Drink.04")
            && transitions.IndexOf("TR.Drink.04") < transitions.IndexOf("TR.Rest.04")
            && transitions.IndexOf("TR.Rest.04") < transitions.IndexOf("TR.Escape.01"),
            "SCN.07 poradi workflow je Eat, Drink, Rest a nakonec Escape");
        var completed = Events(rig).Where(e => e.EventId == DecisionEvents.IntentCompleted)
            .Select(e => e.ActivityId).ToList();
        T.Is(completed.Count(a => a == ActivityIds.Eat) == 1
            && completed.Contains(ActivityIds.Drink)
            && completed.Contains(ActivityIds.Rest) && completed.Contains(ActivityIds.Escape),
            "SCN.07 Eat, Drink, Rest i Escape se dokonci; prerusene druhe Eat IntentCompleted nema");
        T.Is(Events(rig).Any(e => e.EventId == DecisionEvents.IntentInterrupted
                && e.ActivityId == ActivityIds.Eat),
            "SCN.07 Detected prerusi bezici Eat pres IntentInterrupted");
        T.Is(distanceBeforeEnd < 30 && escapeDistance >= 30,
            $"SCN.07 utek konci az na bezpecne vzdalenosti ({distanceBeforeEnd:F1} -> {escapeDistance:F1} m)");
        T.Is(rig.Decision.GetCurrentIntent(long.MaxValue)?.ActivityId != ActivityIds.Escape,
            "SCN.07 po uteku rozhoduje M06 znovu");

        // Determinismus: dva behy tehoz vstupu daji stejny hash celeho logu.
        var (rig2, _, _) = RunScenario07();
        T.Is(rig.Sink.Count == rig2.Sink.Count && rig.Sink.ComputeHash() == rig2.Sink.ComputeHash(),
            "SCN.07 hash logu ze dvou behu je stejny");
    }

    /// <summary>
    /// Jelen v trvalém útěku pro alokace a výkon: bezpečná vzdálenost je nedosažitelná
    /// (1e9 m) a hrozba zůstává vnímaná, takže krok opravdu běží v ST.Escape.Running
    /// s dotazem na svět a MoveAway. Hrozba za bezpečnou vzdáleností by Escape dokončila
    /// hned prvním krokem a měřil by se jen výběr a dokončení (nález auditu 3B).
    /// </summary>
    static Rig RunningEscapeRig(bool withSink, int sinkCapacity = 8192)
    {
        var rig = Build(new[] { ActivityIds.Rest, ActivityIds.Idle },
            new[] { ActivityIds.Escape, ActivityIds.Rest },
            withPerception: true, withSink: withSink, sinkCapacity: sinkCapacity,
            activitiesConfiguration: new ActivitiesConfiguration(
                new[] { ActivityIds.Escape, ActivityIds.Rest }, fleeSafeDistanceM: 1e9));
        rig.World.AddEntity("vlk-1", 10, 0, WorldEntityKind.Threat);
        rig.Perception!.Phase = AwarenessPhase.Detected;
        rig.Perception.Perceived = new[] { new PerceivedEntity("vlk-1", 0.9, RelationKind.Unlisted) };
        rig.Decision.SelectIntent(0);
        return rig;
    }

    static void Slice3BAllocationsAndPerformance()
    {
        T.Section("M06 rez 3B: alokace a vykon kroku Escape, Eat a Drink");
        foreach (var withSink in new[] { false, true })
        {
            var sinkLabel = withSink ? "zapnuty" : "vypnuty";
            // Escape v ustalenem stavu: utek opravdu bezi (Running, MoveAway, dotaz na svet).
            var flee = RunningEscapeRig(withSink);
            var fleeActivities = flee.Activities;
            var fleeSequence = flee.Decision.GetCurrentIntent(0)!.Value.Sequence;
            Action<long> escapeStep = tick => fleeActivities.StepActivity(tick, Terrain);
            var allocated = SteadyAllocatedBytes(escapeStep, 0, 1000, 10000);
            var fleeIntent = flee.Decision.GetCurrentIntent(11000);
            T.Is(fleeIntent?.Sequence == fleeSequence
                && fleeIntent?.WorkflowStep == "ST.Escape.Running"
                && flee.Movement.PositionX < -100
                && !Events(flee).Any(e => e.EventId == DecisionEvents.IntentCompleted),
                $"mereny krok Escape je trvaly utek v Running, ne opakovany vyber a dokonceni, sink {sinkLabel}");
            T.Is(allocated == 0,
                $"krok Escape vcetne WorldQuery nealokuje, sink {sinkLabel} ({allocated} B)");

            // Eat v ustalenem stavu: zdroj u jelena, hlad velky, ucinek bezi porad.
            var eat = Build(new[] { ActivityIds.Eat, ActivityIds.Idle },
                new[] { ActivityIds.Eat }, hunger: 100, withSink: withSink,
                activitiesConfiguration: new ActivitiesConfiguration(new[] { ActivityIds.Eat },
                    eatEffectPointsPerGameHour: 0.001));
            eat.World.AddResource(ResourceKind.Food, "pastvina", 0, 0);
            eat.Decision.SelectIntent(0);
            var eatActivities = eat.Activities;
            var eatSequence = eat.Decision.GetCurrentIntent(0)!.Value.Sequence;
            Action<long> eatStep = tick => eatActivities.StepActivity(tick, Terrain);
            allocated = SteadyAllocatedBytes(eatStep, 0, 1000, 10000);
            var eatIntent = eat.Decision.GetCurrentIntent(11000);
            T.Is(eatIntent?.Sequence == eatSequence && eatIntent?.WorkflowStep == "ST.Eat.Eating",
                $"mereny krok Eat je trvaly ucinek v Eating, sink {sinkLabel}");
            T.Is(allocated == 0,
                $"krok Eating vcetne prevalidovani zdroje nealokuje, sink {sinkLabel} ({allocated} B)");

            // Drink v ustalenem stavu.
            var drink = Build(new[] { ActivityIds.Drink, ActivityIds.Idle },
                new[] { ActivityIds.Drink }, thirst: 100, withSink: withSink,
                activitiesConfiguration: new ActivitiesConfiguration(new[] { ActivityIds.Drink },
                    drinkEffectPointsPerGameHour: 0.001));
            drink.World.AddResource(ResourceKind.Water, "potok", 0, 0);
            drink.Decision.SelectIntent(0);
            var drinkActivities = drink.Activities;
            var drinkSequence = drink.Decision.GetCurrentIntent(0)!.Value.Sequence;
            Action<long> drinkStep = tick => drinkActivities.StepActivity(tick, Terrain);
            allocated = SteadyAllocatedBytes(drinkStep, 0, 1000, 10000);
            var drinkIntent = drink.Decision.GetCurrentIntent(11000);
            T.Is(drinkIntent?.Sequence == drinkSequence && drinkIntent?.WorkflowStep == "ST.Drink.Drinking",
                $"mereny krok Drink je trvaly ucinek v Drinking, sink {sinkLabel}");
            T.Is(allocated == 0,
                $"krok Drinking vcetne prevalidovani zdroje nealokuje, sink {sinkLabel} ({allocated} B)");
        }

        // Tik 1 000 entit: rozhodovani v kadenci a krok workflow pro vsechny. Escape je
        // drzeny utek (Detected po prvnim kroku skonci, hrozba zustava vnimana, bezpecna
        // vzdalenost nedosazitelna), Eat trvaly ucinek u zdroje.
        foreach (var workflow in new[] { ActivityIds.Escape, ActivityIds.Eat })
        foreach (var (withSink, measure) in new[] { (false, false), (true, false), (false, true), (true, true) })
        {
            var rigs = new Rig[1000];
            for (var i = 0; i < rigs.Length; i++)
            {
                if (workflow == ActivityIds.Escape)
                {
                    rigs[i] = RunningEscapeRig(withSink, sinkCapacity: 256);
                    rigs[i].Activities.StepActivity(0, Terrain);
                    rigs[i].Perception!.Phase = AwarenessPhase.Calm;
                }
                else
                {
                    rigs[i] = Build(new[] { ActivityIds.Eat, ActivityIds.Idle },
                        new[] { ActivityIds.Eat }, hunger: 100, withSink: withSink, sinkCapacity: 256,
                        activitiesConfiguration: new ActivitiesConfiguration(new[] { ActivityIds.Eat },
                            eatEffectPointsPerGameHour: 0.001));
                    rigs[i].World.AddResource(ResourceKind.Food, "pastvina", 0, 0);
                    rigs[i].Decision.SelectIntent(0);
                    rigs[i].Activities.StepActivity(0, Terrain);
                }
            }
            for (long tick = 1; tick <= 100; tick++)
                for (var i = 0; i < rigs.Length; i++)
                {
                    rigs[i].Decision.Update(tick);
                    rigs[i].Activities.StepActivity(tick, Terrain);
                }
            var sequences = new long[rigs.Length];
            for (var i = 0; i < rigs.Length; i++)
                sequences[i] = rigs[i].Decision.GetCurrentIntent(100)!.Value.Sequence;
            const int ticks = 200;
            var watch = Stopwatch.StartNew();
            for (long tick = 101; tick <= 100 + ticks; tick++)
                for (var i = 0; i < rigs.Length; i++)
                {
                    rigs[i].Decision.Update(tick);
                    rigs[i].Activities.StepActivity(tick, Terrain);
                }
            watch.Stop();
            if (!measure) continue;
            var expectedStep = workflow == ActivityIds.Escape ? "ST.Escape.Running" : "ST.Eat.Eating";
            var steady = true;
            for (var i = 0; i < rigs.Length; i++)
            {
                var intent = rigs[i].Decision.GetCurrentIntent(100 + ticks);
                steady &= intent?.Sequence == sequences[i] && intent?.WorkflowStep == expectedStep;
            }
            var label = workflow == ActivityIds.Escape ? "Escape" : "Eat";
            var sinkLabel = withSink ? "zapnuty" : "vypnuty";
            T.Is(steady, $"mereny tik 1 000 entit drzi {label} v {expectedStep} bez noveho vyberu, sink {sinkLabel}");
            var msPerTick = watch.Elapsed.TotalMilliseconds / ticks;
            Console.WriteLine($"  M06 tik 1 000 entit s rozhodnutim a krokem {label}, sink {sinkLabel}: {msPerTick:F3} ms");
            T.Is(msPerTick < 2.5,
                $"tik 1 000 entit s {label} pod 2,5 ms, sink {sinkLabel} ({msPerTick:F3} ms)");
        }
    }
}
