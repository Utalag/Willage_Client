using Willage.Organism;
using Willage.Organism.Activities;
using Willage.Organism.Attributes;
using Willage.Organism.Decision;
using Willage.Organism.Identity;
using Willage.Organism.Movement;
using Willage.Organism.Needs;
using Willage.Organism.Nutrition;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

public static class DecisionTests
{
  const double Tol = 1e-9;

  static SpeciesDecision HumanDecision() => new(
    halfDistanceM: 20,
    activities: new[]
    {
      new ActivityDefinition(BehaviorCatalog.Drink, "", NeedId.Thirst, 1.0, MovementMode.Walk, ActivityKind.Walk, 0.3, true, 0, false,
        new ActivityEffect(EffectKind.SatisfyNeed, 5)),
      new ActivityDefinition(BehaviorCatalog.Eat, "", NeedId.Hunger, 1.0, MovementMode.Walk, ActivityKind.Walk, 0.3, true, 0, false,
        new ActivityEffect(EffectKind.SatisfyNeed, 4)),
      new ActivityDefinition(BehaviorCatalog.Rest, "", NeedId.Fatigue, 0.8, MovementMode.Walk, ActivityKind.Rest, 0, true, 0, false,
        new ActivityEffect(EffectKind.Rest, 0.05)),
      new ActivityDefinition(BehaviorCatalog.Flee, InstinctCatalog.Hiding, NeedId.Safety, 2.0, MovementMode.Run, ActivityKind.Run, 0.9, true, 0, true,
        ActivityEffect.None),
      new ActivityDefinition(BehaviorCatalog.Idle, "", null, 0.05, MovementMode.Walk, ActivityKind.Rest, 0, true, 0, false, ActivityEffect.None),
      new ActivityDefinition("osvezeni", "", NeedId.Thirst, 1.0, MovementMode.Walk, ActivityKind.Walk, 0.3, true, 5, false,
        new ActivityEffect(EffectKind.SatisfyNeed, 5)),
      new ActivityDefinition("pastva", "", NeedId.Hunger, 0.5, MovementMode.Walk, ActivityKind.Walk, 0.2, false, 30, false,
        new ActivityEffect(EffectKind.SatisfyNeed, 2)),
    },
    instinctWeights: new Dictionary<string, double> { [InstinctCatalog.Hiding] = 1.0 },
    commitmentTicks: 20,
    threatUrgencyFloor: 0.5,
    defaultInstinctWeight: 1.0);

  static SpeciesActivities HumanActivities() => new(35, 0.5, 1.5, 120, 600, 100);

  static PotrebyModule Needs(double hunger = 0, double thirst = 0, double safety = 0)
    => new(ReferenceCreatures.HumanNeeds, ReferenceCreatures.VillagerAttributes(), 0, hunger, thirst, safety: safety);

  static MovementModule Movement(IPotreby needs, double x = 0, double z = 0)
    => new(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(), needs,
      ReferenceCreatures.VillagerAttributes(), positionX: x, positionZ: z, initialTick: 0);

  static PerceptionModule Perception() => new(ReferenceCreatures.HumanPerception, ReferenceCreatures.Villager(), "clovek", 0);

  public static void Run()
  {
    DefinitionValidation();
    UtilityFormula();
    PicksBestCandidate();
    HoldsWhileOwnScoreNotDropped();
    TieKeepsCurrent();
    ThreatNeedsPerception();
    ThreatInterrupts();
    NonInterruptibleHolds();
    CommitmentBlocksSwitch();
    DeferredIntentReturns();
    UpdateTargetKeepsType();
    ComposeAndDefinition();
    Determinism();
  }

  static void DefinitionValidation()
  {
    T.Section("M06 definice rozhodování");
    var drink = HumanDecision().Find(BehaviorCatalog.Drink)!;
    T.Is(drink.Need == NeedId.Thirst, "pití uspokojuje žízeň");
    T.Is(HumanDecision().Find("neznamo") is null, "neznámá činnost druhu není v seznamu");
    T.Is(ThrowsArg(() => new ActivityDefinition("Piti", "", NeedId.Thirst, 1, MovementMode.Walk, ActivityKind.Walk, 0, true, 0, false, ActivityEffect.None)), "neplatné id");
    T.Is(ThrowsArg(() => new ActivityDefinition(BehaviorCatalog.Drink, "", NeedId.Thirst, 0, MovementMode.Walk, ActivityKind.Walk, 0, true, 0, false, ActivityEffect.None)), "hodnota 0");
    T.Is(ThrowsArg(() => new ActivityDefinition(BehaviorCatalog.Drink, "", null, 1, MovementMode.Walk, ActivityKind.Walk, 0, true, 0, false, new ActivityEffect(EffectKind.SatisfyNeed, 1))), "SatisfyNeed bez potřeby");
    T.Is(ThrowsArg(() => new SpeciesDecision(0, new[] { drink })), "d½ = 0");
    T.Is(ThrowsArg(() => new SpeciesDecision(10, new[] { drink, drink })), "duplicitní činnost");
    T.Is(ThrowsArg(() => new SpeciesDecision(10, Array.Empty<ActivityDefinition>())), "prázdný seznam");
    T.Is(ThrowsArg(() => new SpeciesActivities(0, 0.5, 1.5, 120, 600, 100)), "bezpečná vzdálenost 0");
    T.Is(ThrowsArg(() => new SpeciesActivities(35, 0.5, 1.5, 120, 0, 100)), "doba honu 0");
  }

  static void UtilityFormula()
  {
    T.Section("M06 priorita = síla potřeby × hodnota × 1/(1+d/d½)");
    var needs = Needs(thirst: 40);
    var decision = new RozhodovaniModule(HumanDecision(), needs);
    var far = decision.Evaluate(0, new[] { new ActionOption(BehaviorCatalog.Drink, ActivityTarget.AtPoint(10, 0)) })[0];
    T.Is(Math.Abs(far.NeedStrength - 0.4) < Tol, $"síla potřeby lineární 0–1 ({far.NeedStrength})");
    T.Is(Math.Abs(far.DistanceFactor - 1) < Tol, "bez pohybu se vzdálenost nepočítá");
    T.Is(Math.Abs(far.Score - 0.4) < Tol, "skóre bez pohybu");

    var withMovement = new RozhodovaniModule(HumanDecision(), needs, movement: Movement(needs));
    var c = withMovement.Evaluate(0, new[] { new ActionOption(BehaviorCatalog.Drink, ActivityTarget.AtPoint(20, 0)) })[0];
    T.Is(Math.Abs(c.DistanceFactor - 0.5) < Tol, $"d = d½ → faktor 0,5 ({c.DistanceFactor})");
    T.Is(Math.Abs(c.Score - 0.2) < Tol, "skóre s pohybem");

    var noNeed = new RozhodovaniModule(HumanDecision(), needs);
    var idle = noNeed.Evaluate(0, new[] { new ActionOption(BehaviorCatalog.Idle, ActivityTarget.None) })[0];
    T.Is(Math.Abs(idle.Score - 0.05) < Tol, "činnost bez potřeby má sílu 1");
    var unknown = noNeed.Evaluate(0, new[] { new ActionOption("neznamo", ActivityTarget.None) });
    T.Is(unknown.Count == 0, "činnost mimo druh se zahodí");
  }

  static void PicksBestCandidate()
  {
    T.Section("M06 výběr nejlepšího kandidáta");
    var needs = Needs(hunger: 20, thirst: 60);
    var decision = new RozhodovaniModule(HumanDecision(), needs);
    decision.Decide(0, new[]
    {
      new ActionOption(BehaviorCatalog.Eat, ActivityTarget.AtPoint(5, 0)),
      new ActionOption(BehaviorCatalog.Drink, ActivityTarget.AtPoint(5, 0)),
    });
    T.Is(decision.CurrentAction?.ActivityId == BehaviorCatalog.Drink, "vyšší potřeba vyhrává");
    T.Is(Math.Abs(decision.CurrentAction!.ScoreAtSelection - 0.6) < Tol, "skóre při zvolení uloženo");
    T.Is(decision.CurrentAction.IsOpenEnded, "pití bez plánovaného konce");
  }

  static void HoldsWhileOwnScoreNotDropped()
  {
    T.Section("M06 závazek: vlastní skóre nekleslo");
    var needs = Needs(hunger: 90, thirst: 30);
    var decision = new RozhodovaniModule(HumanDecision(), needs, movement: Movement(needs));
    var drink = new ActionOption(BehaviorCatalog.Drink, ActivityTarget.AtPoint(20, 0));
    var eat = new ActionOption(BehaviorCatalog.Eat, ActivityTarget.AtPoint(2, 0));
    decision.Decide(0, new[] { drink });
    T.Is(decision.CurrentAction?.ActivityId == BehaviorCatalog.Drink, "napřed pití (0,3 × 0,5 = 0,15)");
    decision.Decide(30, new[] { drink, eat });
    T.Is(decision.CurrentAction?.ActivityId == BehaviorCatalog.Drink, "lepší kandidát nepřebije záměr, dokud vlastní skóre nekleslo");
    needs.SatisfyNeed(30, NeedId.Thirst, 25);
    decision.Decide(31, new[] { drink, eat });
    T.Is(decision.CurrentAction?.ActivityId == BehaviorCatalog.Eat, "po poklesu vlastního skóre se záměr změní");
  }

  static void TieKeepsCurrent()
  {
    T.Section("M06 aktuální cíl zůstává kandidátem");
    var needs = Needs(thirst: 50);
    var decision = new RozhodovaniModule(HumanDecision(), needs);
    var options = new[]
    {
      new ActionOption(BehaviorCatalog.Drink, ActivityTarget.AtPoint(5, 0)),
      new ActionOption(BehaviorCatalog.Drink, ActivityTarget.AtPoint(5, 0)),
    };
    decision.Decide(0, options);
    var first = decision.CurrentAction!;
    decision.Decide(30, options);
    T.Is(decision.CurrentAction!.StartedTick == first.StartedTick, "při stejném skóre se nepřeskakuje");
    var evaluated = decision.Evaluate(30, Array.Empty<ActionOption>());
    T.Is(evaluated.Count == 1 && evaluated[0].ActivityId == BehaviorCatalog.Drink, "aktuální záměr zůstává kandidátem i bez nabídky světa");
  }

  static void ThreatNeedsPerception()
  {
    T.Section("M06 hrozba jen s vnímáním");
    var needs = Needs();
    var flee = new ActionOption(BehaviorCatalog.Flee, ActivityTarget.Entity("vlk", 30, 0));
    var blind = new RozhodovaniModule(HumanDecision(), needs);
    T.Is(blind.Evaluate(0, new[] { flee }).Count == 0, "bez vnímání jedinec hrozbu nevidí");

    var perception = Perception();
    var seeing = new RozhodovaniModule(HumanDecision(), needs, perception);
    T.Is(seeing.Evaluate(0, new[] { flee }).Count == 0, "hrozba, kterou nikdo nevnímá, se nenabídne");

    perception.ReplacePerceived(new[] { new PerceivedEntity("vlk", 0.8, RelationKind.Threat) });
    var candidates = seeing.Evaluate(0, new[] { flee });
    T.Is(candidates.Count == 1 && candidates[0].IsThreatResponse, "vnímaná hrozba je kandidát");
    T.Is(Math.Abs(candidates[0].Score - 0.5 * 2.0 * 0.8) < Tol, $"skóre = hranice 0,5 × hodnota 2 × síla 0,8 ({candidates[0].Score})");

    perception.ReplacePerceived(new[] { new PerceivedEntity("vlk", 0.8, RelationKind.Safety) });
    T.Is(seeing.Evaluate(0, new[] { flee }).Count == 0, "whitelist hrozbou není");
  }

  static void ThreatInterrupts()
  {
    T.Section("M06 hrozba přeruší záměr");
    var needs = Needs(thirst: 50);
    var perception = Perception();
    var decision = new RozhodovaniModule(HumanDecision(), needs, perception);
    decision.Decide(0, new[] { new ActionOption(BehaviorCatalog.Drink, ActivityTarget.AtPoint(5, 0)) });
    perception.ReplacePerceived(new[] { new PerceivedEntity("vlk", 1.0, RelationKind.Threat) });
    decision.Decide(1, new[]
    {
      new ActionOption(BehaviorCatalog.Drink, ActivityTarget.AtPoint(5, 0)),
      new ActionOption(BehaviorCatalog.Flee, ActivityTarget.Entity("vlk", 30, 0)),
    });
    T.Is(decision.CurrentAction?.ActivityId == BehaviorCatalog.Flee, "útěk má přednost i bez poklesu vlastního skóre");
    T.Is(decision.DeferredAction is null, "po útěku se hlavní záměr neodkládá");
  }

  static void NonInterruptibleHolds()
  {
    T.Section("M06 nepřerušitelná činnost");
    var needs = Needs(hunger: 80, thirst: 0);
    var decision = new RozhodovaniModule(HumanDecision(), needs);
    decision.Decide(0, new[] { new ActionOption("pastva", ActivityTarget.AtPoint(5, 0)) });
    T.Is(decision.CurrentAction?.ActivityId == "pastva", "pastva zvolena");
    needs.SatisfyNeed(0, NeedId.Hunger, 10);
    decision.Decide(10, new[]
    {
      new ActionOption("pastva", ActivityTarget.AtPoint(5, 0)),
      new ActionOption(BehaviorCatalog.Eat, ActivityTarget.AtPoint(5, 0)),
    });
    T.Is(decision.CurrentAction?.ActivityId == "pastva", "nepřerušitelný záměr drží do plánovaného konce");
    decision.Decide(300, new[]
    {
      new ActionOption("pastva", ActivityTarget.AtPoint(5, 0)),
      new ActionOption(BehaviorCatalog.Eat, ActivityTarget.AtPoint(5, 0)),
    });
    T.Is(decision.CurrentAction?.ActivityId == BehaviorCatalog.Eat, "po plánovaném konci se záměr smí změnit");
  }

  static void CommitmentBlocksSwitch()
  {
    T.Section("M06 minimální doba závazku");
    var needs = Needs(hunger: 30, thirst: 60);
    var decision = new RozhodovaniModule(HumanDecision(), needs);
    decision.Decide(0, new[] { new ActionOption(BehaviorCatalog.Drink, ActivityTarget.AtPoint(5, 0)) });
    needs.SatisfyNeed(0, NeedId.Thirst, 50);
    var eat = new ActionOption(BehaviorCatalog.Eat, ActivityTarget.AtPoint(5, 0));
    decision.Decide(10, new[] { eat });
    T.Is(decision.CurrentAction?.ActivityId == BehaviorCatalog.Drink, "před uplynutím doby závazku se nepřepíná");
    decision.Decide(20, new[] { eat });
    T.Is(decision.CurrentAction?.ActivityId == BehaviorCatalog.Eat, "po době závazku a poklesu skóre se přepne");
  }

  static void DeferredIntentReturns()
  {
    T.Section("M06 odložený hlavní záměr");
    var needs = Needs(hunger: 80, thirst: 50);
    var decision = new RozhodovaniModule(HumanDecision(), needs);
    decision.Decide(0, new[] { new ActionOption(BehaviorCatalog.Eat, ActivityTarget.AtPoint(5, 0)) });
    T.Is(decision.CurrentAction?.ActivityId == BehaviorCatalog.Eat, "hlavní záměr: jídlo");
    needs.SatisfyNeed(0, NeedId.Hunger, 60);
    decision.Decide(30, new[] { new ActionOption("osvezeni", ActivityTarget.AtPoint(5, 0)) });
    T.Is(decision.CurrentAction?.ActivityId == "osvezeni", "krátká činnost vystřídá hlavní záměr");
    T.Is(decision.DeferredAction?.ActivityId == BehaviorCatalog.Eat, "hlavní záměr odložen");
    decision.CompleteCurrent(40);
    T.Is(decision.CurrentAction?.ActivityId == BehaviorCatalog.Eat, "po krátké činnosti se vrací hlavní záměr");
    T.Is(decision.DeferredAction is null, "odložený záměr se vyprázdní");
    decision.CancelCurrent(50);
    T.Is(decision.CurrentAction is null, "CancelCurrent zruší záměr");
  }

  static void UpdateTargetKeepsType()
  {
    T.Section("M06 pohyblivý cíl");
    var needs = Needs(hunger: 80);
    var decision = new RozhodovaniModule(HumanDecision(), needs);
    decision.Decide(0, new[] { new ActionOption(BehaviorCatalog.Eat, ActivityTarget.Entity("srna", 30, 0)) });
    decision.UpdateTarget(5, ActivityTarget.Entity("srna", 25, 0));
    T.Is(decision.CurrentAction!.Target.X == 25, "poloha cíle se aktualizuje");
    T.Is(ThrowsArg(() => decision.UpdateTarget(6, ActivityTarget.AtPoint(1, 1))), "typ cíle se nesmí změnit");
  }

  static void ComposeAndDefinition()
  {
    T.Section("M06 compose a definice druhu");
    // Pozn.: sada záměrně neobsahuje vnimani — moduly potreby a vnimani si oba nárokují hodnotu „last_update_tick“,
    // takže je nelze složit do jedné entity (otevřený bod, viz README M06).
    var speciesDecision = HumanDecision();
    var speciesActivities = HumanActivities();
    var modules = ReferenceCreatures.FullCreatureWithMovement(ReferenceCreatures.HumanNeeds, AttributeSet.Humanoid)
      .Concat(new[] { RozhodovaniModule.Descriptor, CinnostiModule.Descriptor }).ToArray();
    var def = OrganismDefinition.Load("clovek", ReferenceCreatures.Human, ReferenceCreatures.HumanAttributes, modules,
      anatomy: ReferenceCreatures.HumanAnatomy, needs: ReferenceCreatures.HumanNeeds, nutrition: ReferenceCreatures.HumanNutrition,
      movement: ReferenceCreatures.HumanMovement,
      decision: speciesDecision, activities: speciesActivities);

    var attrs = ReferenceCreatures.VillagerAttributes();
    var needs = new PotrebyModule(ReferenceCreatures.HumanNeeds, attrs, 0);
    var identity = ReferenceCreatures.Villager();
    var anatomy = ReferenceCreatures.VillagerAnatomy();
    var movement = new MovementModule(ReferenceCreatures.HumanMovement, identity, anatomy, needs, attrs);
    var decision = new RozhodovaniModule(speciesDecision, needs, perception: null, movement);
    var activities = new CinnostiModule(speciesActivities, decision, movement, needs);
    var facade = def.Compose(new IOrganismModule[] { identity, attrs, anatomy, needs, new VyzivaModule(ReferenceCreatures.HumanNutrition, needs), movement, decision, activities });
    T.Is(facade.Has(ModuleIds.Decision) && facade.Has(ModuleIds.Activities), "sada s M06 se sestaví");
    T.Is(ReferenceEquals(facade.Get<IRozhodovani>(), decision), "fasáda najde rozhodování");
    T.Is(ReferenceEquals(facade.Get<ICinnosti>(), activities), "fasáda najde činnosti");
    T.Is(facade.Modules.Modules.Select(m => m.Id).ToList().IndexOf(ModuleIds.Decision) > facade.Modules.Modules.Select(m => m.Id).ToList().IndexOf(ModuleIds.Needs), "rozhodování je v pořadí výpočtu až za potřebami");

    T.Throws(() => OrganismDefinition.Load("clovek", ReferenceCreatures.Human, ReferenceCreatures.HumanAttributes,
      ReferenceCreatures.IdentityAndAttributes(AttributeSet.Humanoid).Append(RozhodovaniModule.Descriptor),
      decision: speciesDecision), ComposeError.MissingRequiredDependency, "rozhodování bez potřeb");

    var withoutData = OrganismDefinition.Load("clovek", ReferenceCreatures.Human, ReferenceCreatures.HumanAttributes, modules,
      anatomy: ReferenceCreatures.HumanAnatomy, needs: ReferenceCreatures.HumanNeeds, nutrition: ReferenceCreatures.HumanNutrition,
      movement: ReferenceCreatures.HumanMovement);
    T.Is(withoutData.Decision is null && withoutData.Activities is null, "deklarace M06 bez dat druhu se načte");
    T.Throws(() => withoutData.Compose(new IOrganismModule[] { identity, attrs, anatomy, needs, new VyzivaModule(ReferenceCreatures.HumanNutrition, needs), movement, decision, activities }),
      ComposeError.InvalidModule, "jedinec s M06 u druhu bez dat M06");
    T.Throws(() => OrganismDefinition.Load("clovek", ReferenceCreatures.Human, ReferenceCreatures.HumanAttributes, modules,
      anatomy: ReferenceCreatures.HumanAnatomy, needs: ReferenceCreatures.HumanNeeds, nutrition: ReferenceCreatures.HumanNutrition,
      movement: ReferenceCreatures.HumanMovement,
      activities: speciesActivities), ComposeError.InvalidModule, "data cinnosti bez dat rozhodování");

    var otherDecision = new RozhodovaniModule(speciesDecision, needs, perception: null, movement);
    T.Throws(() => def.Compose(new IOrganismModule[] { identity, attrs, anatomy, needs, new VyzivaModule(ReferenceCreatures.HumanNutrition, needs), movement, otherDecision, activities }),
      ComposeError.ModuleMismatch, "cinnosti s jiným objektem rozhodování");

    var unlinked = new RozhodovaniModule(speciesDecision, needs, perception: null, movement: null);
    T.Throws(() => def.Compose(new IOrganismModule[] { identity, attrs, anatomy, needs, new VyzivaModule(ReferenceCreatures.HumanNutrition, needs), movement, unlinked, activities }),
      ComposeError.ModuleMismatch, "rozhodování bez propojení na pohyb");
  }

  static void Determinism()
  {
    T.Section("M06 determinismus");
    RunOnce(out var a1, out var s1);
    RunOnce(out var a2, out var s2);
    T.Is(a1 == a2 && Math.Abs(s1 - s2) < Tol, "stejné vstupy → stejný záměr");
  }

  static void RunOnce(out string? activity, out double score)
  {
    var needs = Needs(hunger: 35, thirst: 55);
    var decision = new RozhodovaniModule(HumanDecision(), needs);
    decision.Decide(0, new[]
    {
      new ActionOption(BehaviorCatalog.Eat, ActivityTarget.AtPoint(4, 3)),
      new ActionOption(BehaviorCatalog.Drink, ActivityTarget.AtPoint(6, 1)),
      new ActionOption(BehaviorCatalog.Idle, ActivityTarget.None),
    });
    activity = decision.CurrentAction?.ActivityId;
    score = decision.CurrentAction?.ScoreAtSelection ?? -1;
  }

  static bool ThrowsArg(Action a) { try { a(); return false; } catch (ArgumentException) { return true; } }
}
