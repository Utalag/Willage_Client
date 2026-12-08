using Willage.Organism;
using Willage.Organism.Activities;
using Willage.Organism.Decision;
using Willage.Organism.Movement;
using Willage.Organism.Needs;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

public static class ActivitiesTests
{
  static SpeciesDecision Decision() => new(
    halfDistanceM: 20,
    activities: new[]
    {
      new ActivityDefinition(BehaviorCatalog.Drink, "", NeedId.Thirst, 1.0, MovementMode.Walk, ActivityKind.Walk, 0.3, true, 0, false,
        new ActivityEffect(EffectKind.SatisfyNeed, 5)),
      new ActivityDefinition(BehaviorCatalog.Rest, "", NeedId.Fatigue, 0.8, MovementMode.Walk, ActivityKind.Rest, 0, true, 0, false,
        new ActivityEffect(EffectKind.Rest, 0.5)),
      new ActivityDefinition(BehaviorCatalog.Flee, InstinctCatalog.Hiding, NeedId.Safety, 2.0, MovementMode.Run, ActivityKind.Run, 0.9, true, 0, true,
        ActivityEffect.None),
      new ActivityDefinition(BehaviorCatalog.Hunt, InstinctCatalog.Hunting, NeedId.Hunger, 1.2, MovementMode.Sprint, ActivityKind.Run, 1.0, true, 0, false,
        ActivityEffect.None),
    },
    instinctWeights: new Dictionary<string, double> { [InstinctCatalog.Hiding] = 1.0, [InstinctCatalog.Hunting] = 1.0 },
    commitmentTicks: 0);

  static SpeciesActivities Activities() => new(35, 0.5, 1.5, 120, 600, 100);

  public static void Run()
  {
    WalkToWaterAndDrink();
    FleeToSafeDistance();
    RestReducesFatigue();
    WithoutMovementEffectApplies();
    ChaseVerdicts();
    HuntPauseCancelsHunt();
    SafeDistanceMustBeInsidePerception();
    StepWithoutActionStops();
  }

  static (PotrebyModule needs, MovementModule movement, PerceptionModule perception, RozhodovaniModule decision, CinnostiModule cinnosti) Build(
    double hunger = 0, double thirst = 0, double safety = 0, double x = 0, double z = 0, SpeciesActivities? activities = null, bool withMovement = true)
  {
    var attrs = ReferenceCreatures.VillagerAttributes();
    var needs = new PotrebyModule(ReferenceCreatures.HumanNeeds, attrs, 0, hunger, thirst, safety: safety);
    var movement = withMovement
      ? new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(), needs, attrs,
        positionX: x, positionZ: z, initialTick: 0)
      : null;
    var perception = new PerceptionModule(ReferenceCreatures.HumanPerception, ReferenceCreatures.Villager(), "clovek", 0);
    var decision = new RozhodovaniModule(Decision(), needs, perception, movement);
    var cinnosti = new CinnostiModule(activities ?? Activities(), decision, movement, needs, perception);
    return (needs, movement!, perception, decision, cinnosti);
  }

  static void WalkToWaterAndDrink()
  {
    T.Section("M06 činnosti: dojít k vodě a napít se");
    var (needs, movement, _, decision, cinnosti) = Build(thirst: 50);
    decision.Decide(0, new[] { new ActionOption(BehaviorCatalog.Drink, ActivityTarget.AtPoint(10, 0)) });
    var terrain = new OpenTerrain();
    var completed = false;
    for (var t = 1; t <= 400 && !completed; t++)
    {
      needs.Update(t);
      cinnosti.Step(t, terrain);
      completed = cinnosti.Outcome == ActionOutcome.Completed;
    }

    T.Is(completed, "pití doběhne do konce");
    T.Is(decision.CurrentAction is null, "záměr je ukončen");
    T.Is(needs.Thirst < 5, $"žízeň klesla ({needs.Thirst})");
    T.Is(Math.Abs(movement.PositionX - 10) <= 0.6, $"došel k vodě ({movement.PositionX})");
    T.Is(needs.FatiguePoints > 0, "činnost se hlásí modulu potřeb");
  }

  static void FleeToSafeDistance()
  {
    T.Section("M06 činnosti: útěk do bezpečné vzdálenosti");
    var (needs, movement, perception, decision, cinnosti) = Build(x: 10, z: 0);
    perception.ReplacePerceived(new[] { new PerceivedEntity("vlk", 1.0, RelationKind.Threat) });
    decision.Decide(0, new[] { new ActionOption(BehaviorCatalog.Flee, ActivityTarget.Entity("vlk", 0, 0)) });
    T.Is(decision.CurrentAction?.ActivityId == BehaviorCatalog.Flee, "útěk zvolen");
    var terrain = new OpenTerrain();
    var completed = false;
    for (var t = 1; t <= 600 && !completed; t++)
    {
      needs.Update(t);
      cinnosti.Step(t, terrain);
      completed = cinnosti.Outcome == ActionOutcome.Completed;
    }

    T.Is(completed, "útěk skončí v bezpečné vzdálenosti");
    var distance = Math.Sqrt(movement.PositionX * movement.PositionX + movement.PositionZ * movement.PositionZ);
    T.Is(distance >= 35 - 1e-6 && distance < 36, $"vzdálenost od hrozby {distance}");
  }

  static void RestReducesFatigue()
  {
    T.Section("M06 činnosti: odpočinek");
    var (needs, _, _, decision, cinnosti) = Build();
    needs.AddFatigue(0, 5);
    var before = needs.FatiguePoints;
    decision.Decide(0, new[] { new ActionOption(BehaviorCatalog.Rest, ActivityTarget.None) });
    for (var t = 1; t <= 50; t++)
    {
      needs.Update(t);
      cinnosti.Step(t);
    }

    T.Is(needs.FatiguePoints < before, $"odpočinek snížil únavu ({before} → {needs.FatiguePoints})");
    T.Is(decision.CurrentAction?.ActivityId == BehaviorCatalog.Rest, "odpočinek bez plánovaného konce trvá");
  }

  static void WithoutMovementEffectApplies()
  {
    T.Section("M06 činnosti: bez pohybu");
    var (needs, _, _, decision, cinnosti) = Build(thirst: 30, withMovement: false);
    decision.Decide(0, new[] { new ActionOption(BehaviorCatalog.Drink, ActivityTarget.AtPoint(10, 0)) });
    for (var t = 1; t <= 20; t++) cinnosti.Step(t);
    T.Is(needs.Thirst < 30, "účinek se aplikuje i bez modulu pohyb");
    T.Is(cinnosti.Progress?.Arrived == true, "bez pohybu je jedinec hned na místě");
  }

  static void ChaseVerdicts()
  {
    T.Section("M06 činnosti: vyhodnocení honu");
    var (_, _, _, decision, cinnosti) = Build(hunger: 80);
    decision.Decide(0, new[] { new ActionOption(BehaviorCatalog.Hunt, ActivityTarget.Entity("srna", 40, 0)) });
    cinnosti.Step(1);
    T.Is(cinnosti.EvaluateChase(1, 1.0, 10, 6, 5) == ChaseVerdict.Caught, "na dosah → dostiženo");
    T.Is(cinnosti.EvaluateChase(1, 40, 10, 6, 5) == ChaseVerdict.Continue, "rychlejší lovec se sprintem → pokračuje");
    T.Is(cinnosti.EvaluateChase(1, 40, 6, 6, 0) == ChaseVerdict.GiveUp, "bez sprintu a bez náskoku → vzdání");
    T.Is(cinnosti.EvaluateChase(1, 200, 10, 6, 5) == ChaseVerdict.GiveUp, "mimo poloměr vzdání");
    T.Is(cinnosti.EvaluateChase(700, 40, 10, 6, 5) == ChaseVerdict.GiveUp, "po vypršení doby honu");
    cinnosti.ReportChaseFailed(2);
    T.Is(cinnosti.Outcome == ActionOutcome.Failed, "neúspěch honu");
    T.Is(decision.CurrentAction is null, "záměr lovu zrušen");
    T.Is(cinnosti.IsHuntPaused(50) && !cinnosti.IsHuntPaused(102), $"pauza 100 tiků (do {cinnosti.HuntPauseUntilTick})");
  }

  static void HuntPauseCancelsHunt()
  {
    T.Section("M06 činnosti: lov v pauze");
    var (_, _, _, decision, cinnosti) = Build(hunger: 80);
    decision.Decide(0, new[] { new ActionOption(BehaviorCatalog.Hunt, ActivityTarget.Entity("srna", 40, 0)) });
    cinnosti.ReportChaseFailed(1);
    decision.Decide(2, new[] { new ActionOption(BehaviorCatalog.Hunt, ActivityTarget.Entity("srna", 40, 0)) });
    T.Is(decision.CurrentAction?.ActivityId == BehaviorCatalog.Hunt, "lov zvolen znovu");
    cinnosti.Step(3);
    T.Is(cinnosti.Outcome == ActionOutcome.Interrupted, "lov v pauze se přeruší");
    T.Is(decision.CurrentAction is null, "záměr zrušen");
    cinnosti.ReportChaseCaught(200);
    T.Is(cinnosti.Outcome == ActionOutcome.Caught, "dostižení kořisti");
  }

  static void SafeDistanceMustBeInsidePerception()
  {
    T.Section("M06 činnosti: bezpečná vzdálenost uvnitř vnímání");
    var attrs = ReferenceCreatures.VillagerAttributes();
    var needs = new PotrebyModule(ReferenceCreatures.HumanNeeds, attrs, 0);
    var perception = new PerceptionModule(ReferenceCreatures.HumanPerception, ReferenceCreatures.Villager(), "clovek", 0);
    var decision = new RozhodovaniModule(Decision(), needs, perception);
    var tooFar = new SpeciesActivities(500, 0.5, 1.5, 120, 600, 100);
    T.Is(ThrowsArg(() => new CinnostiModule(tooFar, decision, null, needs, perception)), "bezpečná vzdálenost nad poloměrem vnímání");
  }

  static void StepWithoutActionStops()
  {
    T.Section("M06 činnosti: bez záměru");
    var (_, movement, _, _, cinnosti) = Build();
    movement.MoveToward(new MoveTarget(10, 0));
    cinnosti.Step(1, new OpenTerrain());
    T.Is(!movement.HasMoveTarget, "bez záměru se pohyb zastaví");
    T.Is(cinnosti.Outcome == ActionOutcome.None && cinnosti.Progress is null, "žádná akce neprobíhá");
  }

  static bool ThrowsArg(Action a) { try { a(); return false; } catch (ArgumentException) { return true; } }

  sealed class OpenTerrain : ITerrainSurface
  {
    public bool IsPassable(double x, double z) => true;
  }
}
