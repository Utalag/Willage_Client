using Willage.Organism;
using Willage.Organism.Anatomy;
using Willage.Organism.Attributes;
using Willage.Organism.Identity;
using Willage.Organism.Movement;
using Willage.Organism.Needs;
using Willage.Organism.Nutrition;

namespace Willage.Organism.Tests;

public static class MovementTests
{
  const double SpeedTol = 0.05;
  const double PosTol = 1e-6;

  public static void Run()
  {
    DefinitionAndCompose();
    FiveCreatureSpeeds();
    CrawlSlowerThanSneakAllSpecies();
    SpeciesMovementValidation();
    WalkStep();
    MoveAway();
    TargetValidation();
    TerrainDetour();
    HeadingSnap();
    HeadingTieBreak112_5();
    GetAllowedModesReadOnly();
    FatigueLimits();
    SprintIntegration();
    ChasePhysics();
    StopAndSetPosition();
    Determinism();
    BigStepEqualsManyTicks();
    HumanSprintStep300EqualsManyTicks();
    MovementGroupNoEffect();
    IsSprintingFlag();
    MobilityAverageIndividualAllSpecies();
    MobilityWeakAndStrong();
    MobilityClampEnds();
    MobilityLiteralExpectedK();
    MobilitySpeedOrder();
    MobilityDeterminismWithAttributes();
    MobilityMultiplierWithoutAttributes();
    MobilityComposeAttributesMismatch();
    MobilityClampDegreeBoundaries();
    MobilityExtremeCreaturesNoThrow();
  }

  static void DefinitionAndCompose()
  {
    T.Section("M05 definice a compose");
    var def = OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes,
      ReferenceCreatures.FullCreatureWithMovement(ReferenceCreatures.WolfNeeds, AttributeSet.Animal),
      anatomy: ReferenceCreatures.WolfAnatomy, needs: ReferenceCreatures.WolfNeeds, nutrition: ReferenceCreatures.WolfNutrition,
      movement: ReferenceCreatures.WolfMovement);
    var attrs = ReferenceCreatures.WolfAttributesModule();
    var needs = new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0);
    var facade = def.Compose(new IOrganismModule[]
    {
      ReferenceCreatures.Wolf1(),
      attrs,
      ReferenceCreatures.WolfAnatomyModule(),
      needs,
      new VyzivaModule(ReferenceCreatures.WolfNutrition, needs),
      new MovementModule(ReferenceCreatures.WolfMovement, ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAnatomyModule(), needs, attrs),
    });
    T.Is(facade.Has(ModuleIds.Movement), "compose s pohybem");
    T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes,
      ReferenceCreatures.WithNeeds(ReferenceCreatures.WolfNeeds, AttributeSet.Animal).Append(MovementModule.Descriptor),
      movement: ReferenceCreatures.WolfMovement), ComposeError.MissingRequiredDependency, "pohyb bez anatomie v sadě");
    T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes,
      ReferenceCreatures.FullCreatureWithMovement(ReferenceCreatures.WolfNeeds, AttributeSet.Animal),
      anatomy: ReferenceCreatures.WolfAnatomy, needs: ReferenceCreatures.WolfNeeds, nutrition: ReferenceCreatures.WolfNutrition),
      ComposeError.InvalidModule, "deklarace bez SpeciesMovement");
    var needsB = new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0);
    var movementMismatch = new MovementModule(ReferenceCreatures.WolfMovement, ReferenceCreatures.Wolf1(),
      ReferenceCreatures.WolfAnatomyModule(), needsB, attrs);
    var needsForMismatch = new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0);
    T.Throws(() => def.Compose(new IOrganismModule[]
    {
      ReferenceCreatures.Wolf1(),
      attrs,
      ReferenceCreatures.WolfAnatomyModule(),
      needsForMismatch,
      new VyzivaModule(ReferenceCreatures.WolfNutrition, needsForMismatch),
      movementMismatch,
    }), ComposeError.ModuleMismatch, "jiný objekt IPotreby");
    var movementNoNeeds = new MovementModule(ReferenceCreatures.WolfMovement, ReferenceCreatures.Wolf1(),
      ReferenceCreatures.WolfAnatomyModule(), needs: null);
    var needsNoMovementNeeds = new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0);
    T.Throws(() => def.Compose(new IOrganismModule[]
    {
      ReferenceCreatures.Wolf1(),
      attrs,
      ReferenceCreatures.WolfAnatomyModule(),
      needsNoMovementNeeds,
      new VyzivaModule(ReferenceCreatures.WolfNutrition, needsNoMovementNeeds),
      movementNoNeeds,
    }), ComposeError.ModuleMismatch, "pohyb bez propojení na potreby v sadě");
    var needsNoAttrs = new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0);
    var movementNoAttrs = new MovementModule(ReferenceCreatures.WolfMovement, ReferenceCreatures.Wolf1(),
      ReferenceCreatures.WolfAnatomyModule(), needsNoAttrs, attributes: null);
    T.Throws(() => def.Compose(new IOrganismModule[]
    {
      ReferenceCreatures.Wolf1(),
      attrs,
      ReferenceCreatures.WolfAnatomyModule(),
      needsNoAttrs,
      new VyzivaModule(ReferenceCreatures.WolfNutrition, needsNoAttrs),
      movementNoAttrs,
    }), ComposeError.ModuleMismatch, "pohyb bez propojení na atributy v sadě");
  }

  static void SpeciesMovementValidation()
  {
    T.Section("M05 SpeciesMovement validace");
    var modes = ReferenceCreatures.AllMovementModes;
    T.Is(ThrowsArg(() => new SpeciesMovement("x", 12, 1.5, 1.4, 6, 1.6, 2, 0.5, modes)), "Sneak > Walk");
    T.Is(ThrowsArg(() => new SpeciesMovement("x", 12, 0.5, 1.4, 6, 1.6, 2, 0.5, new[] { MovementMode.Walk, (MovementMode)99 })), "neplatný enum");
  }

  static void FiveCreatureSpeeds()
  {
    T.Section("M05 rychlosti pěti tvorů");
    CheckCreature(ReferenceCreatures.DeerMovement, 9.3, 3.1, 0.3);
    CheckCreature(ReferenceCreatures.HareMovement, 12.0, 1.8, 0.25);
    CheckCreature(ReferenceCreatures.WolfMovement, 10.4, 2.4, 0.3);
    CheckCreature(ReferenceCreatures.HumanMovement, 4.6, 2.0, 0.3);
    CheckCreature(ReferenceCreatures.GoblinMovement, 4.3, 1.8, 0.3);
  }

  static void CrawlSlowerThanSneakAllSpecies()
  {
    T.Section("M05 plazení pod plížením");
    foreach (var sp in new[]
             {
               ReferenceCreatures.DeerMovement, ReferenceCreatures.HareMovement, ReferenceCreatures.WolfMovement,
               ReferenceCreatures.HumanMovement, ReferenceCreatures.GoblinMovement,
             })
    {
      var m = new MovementModule(sp, ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAnatomyModule());
      var crawl = m.GetEffectiveSpeed(MovementMode.Crawl);
      var sneak = m.GetEffectiveSpeed(MovementMode.Sneak);
      T.Is(crawl < sneak - 1e-9, $"{sp.MovementGroup}: crawl {crawl} < sneak {sneak}");
      T.Is(Math.Abs(crawl - sneak * sp.CrawlSpeedMult) < PosTol, "crawl = sneak × CrawlSpeedMult");
    }
  }

  static void CheckCreature(SpeciesMovement sp, double sprint, double trot, double crawl)
  {
    var m = new MovementModule(sp, ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAnatomyModule());
    T.Is(Math.Abs(m.GetEffectiveSpeed(MovementMode.Sprint) - sprint) < SpeedTol, sp.MovementGroup + " sprint");
    T.Is(Math.Abs(m.GetEffectiveSpeed(MovementMode.Trot) - trot) < SpeedTol, sp.MovementGroup + " trot");
    T.Is(Math.Abs(m.GetEffectiveSpeed(MovementMode.Crawl) - crawl) < SpeedTol, sp.MovementGroup + " crawl");
  }

  static void WalkStep()
  {
    T.Section("M05 krok chůzí");
    var terrain = new OpenTerrain();
    var m = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(),
      positionX: 0, positionZ: 0, initialTick: 0);
    m.SetMode(0, MovementMode.Walk);
    m.MoveToward(new MoveTarget(100, 0));
    m.Step(10, terrain);
    T.Is(Math.Abs(m.PositionX - 1.4) < PosTol, "1 s chůze = WalkSpeedMS");
    m.SetPosition(0, 0);
    m.MoveToward(new MoveTarget(0.5, 0));
    for (var t = 11; t <= 20; t++) m.Step(t, terrain);
    T.Is(m.PositionX <= 0.5 + PosTol, "nepřekročí cíl");
    T.Is(m.PositionX >= 0.5 - 0.02, "dojde těsně k cíli");
  }

  static void MoveAway()
  {
    T.Section("M05 MoveAway");
    var terrain = new OpenTerrain();
    var m = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(),
      positionX: 5, positionZ: 0, initialTick: 0);
    m.SetMode(0, MovementMode.Walk);
    var from = new MoveTarget(0, 0);
    var d0 = Dist(m, from);
    m.MoveAway(from);
    m.Step(10, terrain);
    T.Is(Dist(m, from) > d0 + 1.4 - 0.02, "vzdaluje se rychlostí chůze");
  }

  static void TargetValidation()
  {
    T.Section("M05 validace cíle");
    var m = ReferenceCreatures.VillagerMovement();
    T.Is(ThrowsRange(() => m.MoveToward(new MoveTarget(double.NaN, 0))), "MoveToward NaN");
    T.Is(ThrowsRange(() => m.MoveAway(new MoveTarget(0, double.PositiveInfinity))), "MoveAway ∞");
  }

  static void TerrainDetour()
  {
    T.Section("M05 terén");
    const double cell = 0.1;
    var terrain = new CellTerrain(cell, blocked: new HashSet<(int, int)> { (1, 0) });
    var m = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(),
      positionX: 0.05, positionZ: 0.05, initialTick: 0);
    m.SetMode(0, MovementMode.Walk);
    m.MoveToward(new MoveTarget(5, 0.05));
    var x0 = m.PositionX;
    var z0 = m.PositionZ;
    var heading0 = m.Heading;
    m.Step(1, terrain);
    T.Is(terrain.IsPassable(m.PositionX, m.PositionZ), "končí na průchozí buňce");
    T.Is(Math.Floor(m.PositionX / cell) != 1 || Math.Abs(m.PositionZ - z0) > 0.02, "buňka (1,0) blokovaná — odchylka");
    var moved = Math.Sqrt((m.PositionX - x0) * (m.PositionX - x0) + (m.PositionZ - z0) * (m.PositionZ - z0));
    T.Is(moved > 0.01, "entita se pohnula (odchylka, ne zůstat na místě)");
    T.Is(m.Heading != heading0, "směr se změnil (odchylka od přímého směru)");
    var sea = new SeaRingTerrain();
    var stuck = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(),
      positionX: 0, positionZ: 0, initialTick: 0);
    stuck.SetMode(0, MovementMode.Walk);
    stuck.MoveToward(new MoveTarget(2, 0));
    stuck.Step(1, sea);
    T.Is(Math.Abs(stuck.PositionX) < PosTol && Math.Abs(stuck.PositionZ) < PosTol, "moře všude — žádný posun");
  }

  static void HeadingSnap()
  {
    T.Section("M05 Heading");
    var terrain = new OpenTerrain();
    var m = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(),
      positionX: 0, positionZ: 0, initialTick: 0);
    m.SetMode(0, MovementMode.Walk);
    m.MoveToward(new MoveTarget(1, 1));
    m.Step(10, terrain);
    T.Is(Enum.IsDefined(m.Heading), "heading je jedna z 8");
    T.Is((int)m.Heading is >= 0 and <= 7, "index výseče");
  }

  static void HeadingTieBreak112_5()
  {
    T.Section("M05 Heading 112,5°");
    const double deg = 112.5 * Math.PI / 180;
    var h = MovementModule.SnapHeading(Math.Sin(deg), Math.Cos(deg));
    T.Is(h == Heading8.East, "112,5° → výseč 2 (ToEven), ne 3");
  }

  static void GetAllowedModesReadOnly()
  {
    T.Section("M05 GetAllowedModes bez vedlejších efektů");
    var attrs = ReferenceCreatures.VillagerAttributes();
    var needs = new PotrebyModule(ReferenceCreatures.HumanNeeds, attrs, 0);
    var m = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(), needs);
    m.SetMode(0, MovementMode.Sprint);
    needs.AddFatigue(0, 12);
    var modeBefore = m.MovementMode;
    _ = m.GetAllowedModes();
    T.Is(m.MovementMode == modeBefore, "GetAllowedModes nemění MovementMode");
    T.Is(m.MovementMode == MovementMode.Sprint, "režim zůstane až do SetMode/Step");
  }

  static void FatigueLimits()
  {
    T.Section("M05 únava");
    var attrs = ReferenceCreatures.VillagerAttributes();
    var needs = new PotrebyModule(ReferenceCreatures.HumanNeeds, attrs, 0);
    var m = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(), needs);
    needs.AddFatigue(0, 12);
    m.SetMode(0, MovementMode.Sprint);
    T.Is(m.MovementMode != MovementMode.Sprint, "Tired nesprintuje");
    needs.AddFatigue(0, 20);
    m.SetMode(needs.LastUpdateTick, MovementMode.Run);
    T.Is(m.MovementMode != MovementMode.Run, "Exhausted neběží");
    m.SetMode(needs.LastUpdateTick, MovementMode.Trot);
    T.Is(m.MovementMode == MovementMode.Trot, "Exhausted poklus");
    SetFatigue(needs, 40);
    m.SetMode(needs.LastUpdateTick, MovementMode.Walk);
    T.Is(m.MovementMode == MovementMode.Crawl, "FullyExhausted jen plazení");
    SetFatigue(needs, 200);
    var terrain = new OpenTerrain();
    m.MoveToward(new MoveTarget(10, 0));
    var x = m.PositionX;
    m.Step(needs.LastUpdateTick + 1, terrain);
    T.Is(Math.Abs(m.PositionX - x) < PosTol, "Collapsed se nehne");
    var free = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy());
    free.SetMode(0, MovementMode.Sprint);
    T.Is(free.MovementMode == MovementMode.Sprint, "bez potreby sprint volný");
  }

  static void SprintIntegration()
  {
    T.Section("M05 sprint integrace");
    var terrain = new OpenTerrain();
    var attrs = ReferenceCreatures.VillagerAttributes();
    var needs = new PotrebyModule(ReferenceCreatures.HumanNeeds, attrs, 0);
    var m = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(), needs);
    m.SetMode(0, MovementMode.Sprint);
    T.Is(needs.IsSprinting, "BeginSprint → IsSprinting");
    m.MoveToward(new MoveTarget(500, 0));
    for (var t = 1; t <= 220; t++)
    {
      needs.Update(t);
      m.Step(t, terrain);
    }

    T.Is(Math.Abs(m.PositionX - 101.2) < 2.5, "člověk ~101 m za zásobník (22 s × 4,6 m/s)");
    T.Is(!needs.IsSprinting, "zásobník vyčerpán");
    T.Is(m.MovementMode == MovementMode.Run, "po zásobníku běh");
  }

  static void ChasePhysics()
  {
    T.Section("M05 dostižení");
    var terrain = new OpenTerrain();
    var deerAttrs = ReferenceCreatures.HindAttributes();
    var deerNeeds = new PotrebyModule(ReferenceCreatures.DeerNeeds, deerAttrs, 0);
    var deer = new MovementModule(ReferenceCreatures.DeerMovement, ReferenceCreatures.Hind(), ReferenceCreatures.HindAnatomy(), deerNeeds, deerAttrs,
      positionX: 40, positionZ: 0, initialTick: 0);
    deer.SetMode(0, MovementMode.Run);
    deer.MoveToward(new MoveTarget(200, 0));
    var wolfAttrs = ReferenceCreatures.WolfAttributesModule();
    var wolfNeeds = new PotrebyModule(ReferenceCreatures.WolfNeeds, wolfAttrs, 0);
    var wolf = new MovementModule(ReferenceCreatures.WolfMovement, ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAnatomyModule(), wolfNeeds, wolfAttrs,
      positionX: 0, positionZ: 0, initialTick: 0);
    wolf.SetMode(0, MovementMode.Sprint);
    wolf.MoveToward(new MoveTarget(deer.PositionX, deer.PositionZ));
    var dist0 = DistPoints(wolf, deer);
    var closedDuringSprint = false;
    double? distAfterSprint = null;
    for (var t = 1; t <= 500; t++)
    {
      deerNeeds.Update(t);
      deer.Step(t, terrain);
      wolfNeeds.Update(t);
      wolf.MoveToward(new MoveTarget(deer.PositionX, deer.PositionZ));
      wolf.Step(t, terrain);
      var d = DistPoints(wolf, deer);
      if (t <= 400) closedDuringSprint = closedDuringSprint || d < dist0 - 0.5;
      if (wolf.MovementMode == MovementMode.Run && distAfterSprint is null && t > 50) distAfterSprint = d;
    }

    T.Is(closedDuringSprint, "vzdálenost při honu klesá");
    T.Is(distAfterSprint is not null, "vlk přešel na běh po sprintu");
    T.Is(DistPoints(wolf, deer) <= distAfterSprint!.Value + 2, "po sprintu dohánění podle běhu");
  }

  static void StopAndSetPosition()
  {
    T.Section("M05 Stop a SetPosition");
    var attrs = ReferenceCreatures.VillagerAttributes();
    var needs = new PotrebyModule(ReferenceCreatures.HumanNeeds, attrs, 0);
    var m = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(), needs);
    m.SetPosition(3, 4);
    T.Is(Math.Abs(m.PositionX - 3) < PosTol && Math.Abs(m.PositionZ - 4) < PosTol, "SetPosition");
    m.MoveToward(new MoveTarget(10, 0));
    m.Stop();
    T.Is(!m.HasMoveTarget, "Stop zruší cíl");
    var terrain = new OpenTerrain();
    var x = m.PositionX;
    m.Step(1, terrain);
    T.Is(Math.Abs(m.PositionX - x) < PosTol, "po Stop žádný posun");
  }

  static void Determinism()
  {
    T.Section("M05 determinismus");
    var terrain = new OpenTerrain();
    MoveOnce(terrain, out var x1, out var z1);
    MoveOnce(terrain, out var x2, out var z2);
    T.Is(Math.Abs(x1 - x2) < PosTol && Math.Abs(z1 - z2) < PosTol, "stejný výsledek");
  }

  static void BigStepEqualsManyTicks()
  {
    T.Section("M05 jeden velký Step = mnoho malých");
    WalkManyVsBig(out var xWalkMany, out var xWalkBig);
    T.Is(Math.Abs(xWalkMany - xWalkBig) < PosTol, "chůze: Step(300) = 300× Step(1)");
    SprintNoNeedsManyVsBig(out var xSprintMany, out var xSprintBig);
    T.Is(Math.Abs(xSprintMany - xSprintBig) < PosTol, "sprint bez potřeb: Step(300) = 300× Step(1)");
    var xInterleaved = SprintWithNeedsInterleaved();
    var xBulkThenBig = SprintBulkUpdateThenSingleStep();
    T.Is(xInterleaved > 115 && xInterleaved < 130, "interleaved sprint+běh ~122 m za 30 s");
    T.Is(xBulkThenBig > 75 && xBulkThenBig < 90, "bulk Update(300)+Step(300) ~81 m (běh celých 30 s)");
    T.Is(Math.Abs(xInterleaved - xBulkThenBig) > 20, "regrese 81 vs 122: hromadný Update před Step není ekvivalent");
  }

  static void HumanSprintStep300EqualsManyTicks()
  {
    T.Section("M05 lidský sprint: Step(300) = 300× Step(1)");
    var terrain = new OpenTerrain();
    var attrsMany = ReferenceCreatures.VillagerAttributes();
    var needsMany = new PotrebyModule(ReferenceCreatures.HumanNeeds, attrsMany, 0);
    var mMany = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(), needsMany,
      positionX: 0, positionZ: 0, initialTick: 0);
    mMany.SetMode(0, MovementMode.Sprint);
    mMany.MoveToward(new MoveTarget(500, 0));
    for (var t = 1; t <= 300; t++) mMany.Step(t, terrain);

    var attrsBig = ReferenceCreatures.VillagerAttributes();
    var needsBig = new PotrebyModule(ReferenceCreatures.HumanNeeds, attrsBig, 0);
    var mBig = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(), needsBig,
      positionX: 0, positionZ: 0, initialTick: 0);
    mBig.SetMode(0, MovementMode.Sprint);
    mBig.MoveToward(new MoveTarget(500, 0));
    mBig.Step(300, terrain);

    // Volající řídí needs.Update; Step ho nevolá. Bez Update v intervalu obě cesty zůstanou ve sprintu
    // a urazí stejnou vzdálenost (300 tiků × 4,6 m/s / 10 Hz).
    T.Is(Math.Abs(mMany.PositionX - mBig.PositionX) < PosTol && Math.Abs(mMany.PositionZ - mBig.PositionZ) < PosTol,
      "pozice: Step(300) = 300× Step(1)");
    T.Is(mMany.MovementMode == mBig.MovementMode, "stejný MovementMode");
    T.Is(needsMany.IsSprinting == needsBig.IsSprinting, "stejný IsSprinting");
    T.Is(Math.Abs(needsMany.SprintStamina - needsBig.SprintStamina) < PosTol, "stejný SprintStamina");
  }

  static void WalkManyVsBig(out double many, out double big)
  {
    var terrain = new OpenTerrain();
    var mMany = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(),
      positionX: 0, positionZ: 0, initialTick: 0);
    mMany.SetMode(0, MovementMode.Walk);
    mMany.MoveToward(new MoveTarget(500, 0));
    for (var t = 1; t <= 300; t++) mMany.Step(t, terrain);
    many = mMany.PositionX;

    var mBig = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(),
      positionX: 0, positionZ: 0, initialTick: 0);
    mBig.SetMode(0, MovementMode.Walk);
    mBig.MoveToward(new MoveTarget(500, 0));
    mBig.Step(300, terrain);
    big = mBig.PositionX;
  }

  static void SprintNoNeedsManyVsBig(out double many, out double big)
  {
    var terrain = new OpenTerrain();
    var mMany = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(),
      positionX: 0, positionZ: 0, initialTick: 0);
    mMany.SetMode(0, MovementMode.Sprint);
    mMany.MoveToward(new MoveTarget(500, 0));
    for (var t = 1; t <= 300; t++) mMany.Step(t, terrain);
    many = mMany.PositionX;

    var mBig = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(),
      positionX: 0, positionZ: 0, initialTick: 0);
    mBig.SetMode(0, MovementMode.Sprint);
    mBig.MoveToward(new MoveTarget(500, 0));
    mBig.Step(300, terrain);
    big = mBig.PositionX;
  }

  static double SprintWithNeedsInterleaved()
  {
    var attrs = ReferenceCreatures.VillagerAttributes();
    var needs = new PotrebyModule(ReferenceCreatures.HumanNeeds, attrs, 0);
    var m = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(), needs);
    m.SetMode(0, MovementMode.Sprint);
    m.MoveToward(new MoveTarget(500, 0));
    var terrain = new OpenTerrain();
    for (var t = 1; t <= 300; t++)
    {
      needs.Update(t);
      m.Step(t, terrain);
    }

    return m.PositionX;
  }

  static double SprintBulkUpdateThenSingleStep()
  {
    var attrs = ReferenceCreatures.VillagerAttributes();
    var needs = new PotrebyModule(ReferenceCreatures.HumanNeeds, attrs, 0);
    var m = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(), needs);
    m.SetMode(0, MovementMode.Sprint);
    m.MoveToward(new MoveTarget(500, 0));
    var terrain = new OpenTerrain();
    for (var t = 1; t <= 300; t++) needs.Update(t);
    m.Step(300, terrain);
    return m.PositionX;
  }

  static void MovementGroupNoEffect()
  {
    T.Section("M05 MovementGroup");
    T.Is(ReferenceCreatures.DeerMovement.MovementGroup == ReferenceCreatures.WolfMovement.MovementGroup, "stejný štítek zver");
    T.Is(ReferenceCreatures.DeerMovement.RunSpeedMS != ReferenceCreatures.WolfMovement.RunSpeedMS, "rychlost není ze štítku");
    var deer = new MovementModule(ReferenceCreatures.DeerMovement, ReferenceCreatures.Hind(), ReferenceCreatures.HindAnatomy());
    var wolf = new MovementModule(ReferenceCreatures.WolfMovement, ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAnatomyModule());
    T.Is(deer.GetEffectiveSpeed(MovementMode.Run) == ReferenceCreatures.DeerMovement.RunSpeedMS, "běh z dat druhu");
    T.Is(wolf.GetEffectiveSpeed(MovementMode.Run) == ReferenceCreatures.WolfMovement.RunSpeedMS, "běh vlka z dat");
  }

  static void IsSprintingFlag()
  {
    T.Section("M05 IPotreby.IsSprinting");
    var needs = ReferenceCreatures.VillagerNeeds();
    T.Is(!needs.IsSprinting, "výchozí ne");
    T.Is(needs.BeginSprint(0), "BeginSprint");
    T.Is(needs.IsSprinting, "běží sprint");
    needs.EndSprint(0);
    T.Is(!needs.IsSprinting, "EndSprint");
    needs.BeginSprint(0);
    for (var t = 1; t <= 220; t++) needs.Update(t);
    T.Is(!needs.IsSprinting, "vyčerpání ukončí sprint");
  }

  static void MobilityAverageIndividualAllSpecies()
  {
    T.Section("M05 pohyblivost: průměrný jedinec k=1");
    CheckAverageSpecies(ReferenceCreatures.DeerMovement, ReferenceCreatures.DeerAttributes, ReferenceCreatures.Animal(14, 15, 12, 1),
      ReferenceCreatures.Hind(), ReferenceCreatures.HindAnatomy(), ReferenceCreatures.DeerNeeds);
    CheckAverageSpecies(ReferenceCreatures.HareMovement, ReferenceCreatures.HareAttributes, ReferenceCreatures.Animal(3, 17, 6, 1),
      ReferenceCreatures.Hare1(), ReferenceCreatures.HareAnatomyModule(), ReferenceCreatures.HareNeeds);
    CheckAverageSpecies(ReferenceCreatures.WolfMovement, ReferenceCreatures.WolfAttributes, ReferenceCreatures.Animal(12, 15, 10, 1),
      ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAnatomyModule(), ReferenceCreatures.WolfNeeds);
    CheckAverageSpecies(ReferenceCreatures.HumanMovement, ReferenceCreatures.HumanAttributes, ReferenceCreatures.Humanoid(11, 11, 11, 12, 10, 10),
      ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(), ReferenceCreatures.HumanNeeds);
    CheckAverageSpecies(ReferenceCreatures.GoblinMovement, ReferenceCreatures.GoblinAttributes, ReferenceCreatures.Humanoid(9, 11, 8, 4, 3, 3),
      ReferenceCreatures.Grak(), ReferenceCreatures.GrakAnatomy(), ReferenceCreatures.GoblinNeeds);
  }

  static void CheckAverageSpecies(
    SpeciesMovement species,
    SpeciesAttributes speciesAttrs,
    IReadOnlyDictionary<AttributeId, int> typical,
    IIdentity identity,
    IAnatomy anatomy,
    SpeciesNeeds needsDef)
  {
    var attrs = new AttributesModule(speciesAttrs, typical);
    T.Is(Math.Abs(MobilityRules.ComputeMultiplier(attrs, species) - 1) < 1e-9, species.MovementGroup + " k=1");
  var m = new MovementModule(species, identity, anatomy, new PotrebyModule(needsDef, attrs, 0), attrs);
    foreach (var mode in species.AvailableModes)
    {
      var table = TableSpeed(species, mode);
      T.Is(Math.Abs(m.GetEffectiveSpeed(mode) - table) < SpeedTol, $"{species.MovementGroup} {mode}");
    }

    var needs = new PotrebyModule(needsDef, attrs, 0);
    var facade = OrganismFacade.Compose(new IOrganismModule[]
    {
      identity, attrs, anatomy, needs,
      new MovementModule(species, identity, anatomy, needs, attrs),
    });
    var composed = facade.Get<IMovement>();
    foreach (var mode in species.AvailableModes)
      T.Is(Math.Abs(composed.GetEffectiveSpeed(mode) - TableSpeed(species, mode)) < SpeedTol, $"compose {species.MovementGroup} {mode}");
  }

  static void MobilityWeakAndStrong()
  {
    T.Section("M05 pohyblivost: slabý a silný jedinec");
    CheckWeakStrong(ReferenceCreatures.DeerMovement, ReferenceCreatures.DeerAttributes, ReferenceCreatures.Animal(8, 8, 12, 1),
      ReferenceCreatures.Animal(20, 20, 12, 1), ReferenceCreatures.Hind(), ReferenceCreatures.HindAnatomy());
    CheckWeakStrong(ReferenceCreatures.HareMovement, ReferenceCreatures.HareAttributes, ReferenceCreatures.Animal(1, 1, 6, 1),
      ReferenceCreatures.Animal(15, 18, 6, 1), ReferenceCreatures.Hare1(), ReferenceCreatures.HareAnatomyModule());
    CheckWeakStrong(ReferenceCreatures.WolfMovement, ReferenceCreatures.WolfAttributes, ReferenceCreatures.Animal(6, 6, 10, 1),
      ReferenceCreatures.Animal(22, 22, 10, 1), ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAnatomyModule());
    CheckWeakStrong(ReferenceCreatures.HumanMovement, ReferenceCreatures.HumanAttributes, ReferenceCreatures.Humanoid(6, 6, 11, 12, 10, 10),
      ReferenceCreatures.Humanoid(16, 16, 11, 12, 10, 10), ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy());
    CheckWeakStrong(ReferenceCreatures.GoblinMovement, ReferenceCreatures.GoblinAttributes, ReferenceCreatures.Humanoid(6, 6, 8, 4, 3, 3),
      ReferenceCreatures.Humanoid(14, 14, 8, 4, 3, 3), ReferenceCreatures.Grak(), ReferenceCreatures.GrakAnatomy());

    var humanTypical = new AttributesModule(ReferenceCreatures.HumanAttributes, ReferenceCreatures.Humanoid(11, 11, 11, 12, 10, 10));
    var humanWeakStr = new AttributesModule(ReferenceCreatures.HumanAttributes, ReferenceCreatures.Humanoid(6, 11, 11, 12, 10, 10));
    var sprintTypical = humanTypical.GetBonus(AttributeId.Dexterity);
    var sprintWeak = humanWeakStr.GetBonus(AttributeId.Dexterity);
    T.Is(sprintTypical == sprintWeak, "jen síla: bonus obratnosti a zásobník M03 beze změny");
    T.Is(MobilityRules.ComputeMultiplier(humanWeakStr, ReferenceCreatures.HumanMovement)
        < MobilityRules.ComputeMultiplier(humanTypical, ReferenceCreatures.HumanMovement),
      "slabší síla → menší k");
  }

  static void CheckWeakStrong(
    SpeciesMovement species,
    SpeciesAttributes speciesAttrs,
    IReadOnlyDictionary<AttributeId, int> weak,
    IReadOnlyDictionary<AttributeId, int> strong,
    IIdentity identity,
    IAnatomy anatomy)
  {
    var weakAttrs = new AttributesModule(speciesAttrs, weak);
    var strongAttrs = new AttributesModule(speciesAttrs, strong);
    var kWeak = MobilityRules.ComputeMultiplier(weakAttrs, species);
    var kStrong = MobilityRules.ComputeMultiplier(strongAttrs, species);
    T.Is(kWeak < 1 && kStrong > 1, species.MovementGroup + " k pod/nad 1");
    var mWeak = new MovementModule(species, identity, anatomy, attributes: weakAttrs);
    var mStrong = new MovementModule(species, identity, anatomy, attributes: strongAttrs);
    T.Is(mWeak.GetEffectiveSpeed(MovementMode.Run) < mStrong.GetEffectiveSpeed(MovementMode.Run), species.MovementGroup + " běh slabý < silný");
    T.Is(Math.Abs(kWeak - ExpectedK(weakAttrs, species)) < 1e-9, species.MovementGroup + " k slabý");
    T.Is(Math.Abs(kStrong - ExpectedK(strongAttrs, species)) < 1e-9, species.MovementGroup + " k silný");
  }

  static void MobilityClampEnds()
  {
    T.Section("M05 pohyblivost: clamp k");
    var humanAttrs = ReferenceCreatures.HumanAttributes;
    var low = new AttributesModule(humanAttrs, ReferenceCreatures.Humanoid(1, 10, 11, 12, 10, 10));
    T.Is(Math.Abs(MobilityRules.ComputeMultiplier(low, ReferenceCreatures.HumanMovement) - MobilityRules.MinMultiplier) < 1e-9, "člověk dolní clamp 0,5");
    var high = new AttributesModule(humanAttrs, ReferenceCreatures.Humanoid(17, 21, 11, 12, 10, 10));
    T.Is(Math.Abs(MobilityRules.ComputeMultiplier(high, ReferenceCreatures.HumanMovement) - MobilityRules.MaxMultiplier) < 1e-9, "člověk horní clamp 1,5");
    var hareHigh = new AttributesModule(ReferenceCreatures.HareAttributes, ReferenceCreatures.Animal(15, 18, 6, 1));
    T.Is(Math.Abs(MobilityRules.ComputeMultiplier(hareHigh, ReferenceCreatures.HareMovement) - MobilityRules.MaxMultiplier) < 1e-9, "zajíc horní clamp");
    var hareLow = new AttributesModule(ReferenceCreatures.HareAttributes, ReferenceCreatures.Animal(2, 2, 6, 1));
    T.Is(MobilityRules.ComputeP(ReferenceCreatures.HareMovement.BaseMobility,
        hareLow.GetBonus(AttributeId.Strength), hareLow.GetBonus(AttributeId.Dexterity)) == 1, "zajíc P=1 v 1–32");
    T.Is(MobilityRules.ComputeMultiplier(hareLow, ReferenceCreatures.HareMovement) > MobilityRules.MinMultiplier + 1e-9, "zajíc bez dolního clampu v 1–32");
    var mLow = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(), attributes: low);
    T.Is(Math.Abs(mLow.GetEffectiveSpeed(MovementMode.Walk) - ReferenceCreatures.HumanMovement.WalkSpeedMS * 0.5) < SpeedTol, "rychlost × 0,5");
  }

  static void MobilitySpeedOrder()
  {
    T.Section("M05 pohyblivost: pořadí způsobů");
    var cases = new (SpeciesMovement sp, SpeciesAttributes sa, IReadOnlyDictionary<AttributeId, int> vals)[]
    {
      (ReferenceCreatures.DeerMovement, ReferenceCreatures.DeerAttributes, ReferenceCreatures.Animal(14, 15, 12, 1)),
      (ReferenceCreatures.DeerMovement, ReferenceCreatures.DeerAttributes, ReferenceCreatures.Animal(8, 8, 12, 1)),
      (ReferenceCreatures.DeerMovement, ReferenceCreatures.DeerAttributes, ReferenceCreatures.Animal(20, 20, 12, 1)),
      (ReferenceCreatures.HareMovement, ReferenceCreatures.HareAttributes, ReferenceCreatures.Animal(3, 17, 6, 1)),
      (ReferenceCreatures.HareMovement, ReferenceCreatures.HareAttributes, ReferenceCreatures.Animal(15, 18, 6, 1)),
      (ReferenceCreatures.WolfMovement, ReferenceCreatures.WolfAttributes, ReferenceCreatures.Animal(12, 15, 10, 1)),
      (ReferenceCreatures.WolfMovement, ReferenceCreatures.WolfAttributes, ReferenceCreatures.Animal(6, 6, 10, 1)),
      (ReferenceCreatures.HumanMovement, ReferenceCreatures.HumanAttributes, ReferenceCreatures.Humanoid(11, 11, 11, 12, 10, 10)),
      (ReferenceCreatures.HumanMovement, ReferenceCreatures.HumanAttributes, ReferenceCreatures.Humanoid(1, 10, 11, 12, 10, 10)),
      (ReferenceCreatures.HumanMovement, ReferenceCreatures.HumanAttributes, ReferenceCreatures.Humanoid(17, 21, 11, 12, 10, 10)),
      (ReferenceCreatures.GoblinMovement, ReferenceCreatures.GoblinAttributes, ReferenceCreatures.Humanoid(9, 11, 8, 4, 3, 3)),
      (ReferenceCreatures.GoblinMovement, ReferenceCreatures.GoblinAttributes, ReferenceCreatures.Humanoid(6, 6, 8, 4, 3, 3)),
      (ReferenceCreatures.GoblinMovement, ReferenceCreatures.GoblinAttributes, ReferenceCreatures.Humanoid(14, 14, 8, 4, 3, 3)),
    };
    foreach (var (sp, sa, vals) in cases)
    {
      var attrs = new AttributesModule(sa, vals);
      var m = new MovementModule(sp, ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAnatomyModule(), attributes: attrs);
      AssertSpeedOrder(m, sp.MovementGroup);
    }
  }

  static void AssertSpeedOrder(MovementModule m, string label)
  {
    var modes = m.Species.AvailableModes.OrderBy(ModeRank).ToList();
    for (var i = 1; i < modes.Count; i++)
    {
      var prev = m.GetEffectiveSpeed(modes[i - 1]);
      var next = m.GetEffectiveSpeed(modes[i]);
      T.Is(prev < next - 1e-9, $"{label}: {modes[i - 1]} {prev} < {modes[i]} {next}");
    }
  }

  static int ModeRank(MovementMode mode) => mode switch
  {
    MovementMode.Crawl => 0,
    MovementMode.Sneak => 1,
    MovementMode.Walk => 2,
    MovementMode.Trot => 3,
    MovementMode.Run => 4,
    MovementMode.Sprint => 5,
    _ => 99,
  };

  static void MobilityDeterminismWithAttributes()
  {
    T.Section("M05 pohyblivost: determinismus s k");
    var terrain = new OpenTerrain();
    var attrs = ReferenceCreatures.VillagerAttributes();
    WalkManyVsBigWithAttrs(out var xWalkMany, out var xWalkBig, attrs);
    T.Is(Math.Abs(xWalkMany - xWalkBig) < PosTol, "chůze s atributy: Step(300) = 300× Step(1)");
    var mMany = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(),
      attributes: attrs, positionX: 0, positionZ: 0, initialTick: 0);
    mMany.SetMode(0, MovementMode.Sprint);
    mMany.MoveToward(new MoveTarget(500, 0));
    for (var t = 1; t <= 300; t++) mMany.Step(t, terrain);
    var mBig = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(),
      attributes: attrs, positionX: 0, positionZ: 0, initialTick: 0);
    mBig.SetMode(0, MovementMode.Sprint);
    mBig.MoveToward(new MoveTarget(500, 0));
    mBig.Step(300, terrain);
    T.Is(Math.Abs(mMany.PositionX - mBig.PositionX) < PosTol, "sprint s atributy: Step(300) = 300× Step(1)");
  }

  static void WalkManyVsBigWithAttrs(out double many, out double big, AttributesModule attrs)
  {
    var terrain = new OpenTerrain();
    var mMany = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(),
      attributes: attrs, positionX: 0, positionZ: 0, initialTick: 0);
    mMany.SetMode(0, MovementMode.Walk);
    mMany.MoveToward(new MoveTarget(500, 0));
    for (var t = 1; t <= 300; t++) mMany.Step(t, terrain);
    many = mMany.PositionX;
    var mBig = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(),
      attributes: attrs, positionX: 0, positionZ: 0, initialTick: 0);
    mBig.SetMode(0, MovementMode.Walk);
    mBig.MoveToward(new MoveTarget(500, 0));
    mBig.Step(300, terrain);
    big = mBig.PositionX;
  }

  static void MobilityMultiplierWithoutAttributes()
  {
    T.Section("M05 pohyblivost: bez atributů k=1");
    var m = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy());
    T.Is(Math.Abs(MobilityRules.ComputeMultiplier(null, ReferenceCreatures.HumanMovement) - 1) < 1e-9, "MobilityRules null");
    T.Is(Math.Abs(m.GetEffectiveSpeed(MovementMode.Walk) - ReferenceCreatures.HumanMovement.WalkSpeedMS) < SpeedTol, "tabulková chůze");
  }

  static void MobilityComposeAttributesMismatch()
  {
    T.Section("M05 pohyblivost: compose atributy");
    var attrs = ReferenceCreatures.WolfAttributesModule();
    var attrsB = ReferenceCreatures.WolfAttributesModule();
    var movement = new MovementModule(ReferenceCreatures.WolfMovement, ReferenceCreatures.Wolf1(),
      ReferenceCreatures.WolfAnatomyModule(), attributes: attrsB);
    T.Throws(() => OrganismFacade.Compose(new IOrganismModule[]
    {
      ReferenceCreatures.Wolf1(), attrs, ReferenceCreatures.WolfAnatomyModule(), movement,
    }), ComposeError.ModuleMismatch, "jiný objekt IAttributes");
  }

  static double TableSpeed(SpeciesMovement species, MovementMode mode) => mode switch
  {
    MovementMode.Sneak => species.SneakSpeedMS,
    MovementMode.Walk => species.WalkSpeedMS,
    MovementMode.Trot => species.WalkSpeedMS * species.TrotSpeedMult,
    MovementMode.Crawl => species.SneakSpeedMS * species.CrawlSpeedMult,
    MovementMode.Run => species.RunSpeedMS,
    MovementMode.Sprint => species.RunSpeedMS * species.SprintSpeedMult,
    _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, null),
  };

  static void MobilityClampDegreeBoundaries()
  {
    T.Section("M05 pohyblivost: ořez P na 1–32");
    var b1 = AttributeBonusTable.BonusFor(1, AttributeId.Strength);
    var b32 = AttributeBonusTable.BonusFor(32, AttributeId.Strength);
    T.Is(b1 == -5, "bonus stupně 1");
    T.Is(b32 == 10, "bonus stupně 32");
    foreach (var p in new[] { -6, 0 })
      T.Is(AttributeBonusTable.BonusForMobilityDegree(p) == b1, $"P={p} → bonus 1");
    T.Is(AttributeBonusTable.BonusForMobilityDegree(1) == b1, "P=1");
    T.Is(AttributeBonusTable.BonusForMobilityDegree(32) == b32, "P=32");
    foreach (var p in new[] { 33, 55 })
      T.Is(AttributeBonusTable.BonusForMobilityDegree(p) == b32, $"P={p} → bonus 32");
    T.Is(MobilityRules.ClampMobilityDegree(-6) == 1 && MobilityRules.ClampMobilityDegree(55) == 32, "ClampMobilityDegree");
  }

  static void MobilityExtremeCreaturesNoThrow()
  {
    T.Section("M05 pohyblivost: extrémní P bez výjimky");
    var terrain = new OpenTerrain();
    // Základ zajíce 13 už není nejvyšší; laň se Sílou 32 a Obratností 32 má P = 42 (> 32).
    var deerHigh = new AttributesModule(ReferenceCreatures.DeerAttributes, ReferenceCreatures.Animal(32, 32, 12, 1));
    T.Is(MobilityRules.ComputeP(ReferenceCreatures.DeerMovement.BaseMobility,
        deerHigh.GetBonus(AttributeId.Strength), deerHigh.GetBonus(AttributeId.Dexterity)) > 32, "laň P>32");
    var deerM = new MovementModule(ReferenceCreatures.DeerMovement, ReferenceCreatures.Hind(),
      ReferenceCreatures.HindAnatomy(), attributes: deerHigh);
    _ = deerM.GetEffectiveSpeed(MovementMode.Sprint);
    AssertSpeedOrder(deerM, "laň vysoké atributy");
    var deerBig = new MovementModule(ReferenceCreatures.DeerMovement, ReferenceCreatures.Hind(),
      ReferenceCreatures.HindAnatomy(), attributes: deerHigh, positionX: 0, positionZ: 0, initialTick: 0);
    deerBig.SetMode(0, MovementMode.Walk);
    deerBig.MoveToward(new MoveTarget(500, 0));
    deerBig.Step(100, terrain);
    var deerMany = new MovementModule(ReferenceCreatures.DeerMovement, ReferenceCreatures.Hind(),
      ReferenceCreatures.HindAnatomy(), attributes: deerHigh, positionX: 0, positionZ: 0, initialTick: 0);
    deerMany.SetMode(0, MovementMode.Walk);
    deerMany.MoveToward(new MoveTarget(500, 0));
    for (var t = 1; t <= 100; t++) deerMany.Step(t, terrain);
    T.Is(Math.Abs(deerMany.PositionX - deerBig.PositionX) < PosTol, "laň determinismus při P>32");

    var goblinLow = new AttributesModule(ReferenceCreatures.GoblinAttributes, ReferenceCreatures.Humanoid(1, 1, 8, 4, 3, 3));
    T.Is(MobilityRules.ComputeP(ReferenceCreatures.GoblinMovement.BaseMobility,
        goblinLow.GetBonus(AttributeId.Strength), goblinLow.GetBonus(AttributeId.Dexterity)) < 1, "skřet P<1");
    var goblinM = new MovementModule(ReferenceCreatures.GoblinMovement, ReferenceCreatures.Grak(),
      ReferenceCreatures.GrakAnatomy(), attributes: goblinLow);
    _ = goblinM.GetEffectiveSpeed(MovementMode.Walk);
    AssertSpeedOrder(goblinM, "skřet nízké atributy");
    var goblinBig = new MovementModule(ReferenceCreatures.GoblinMovement, ReferenceCreatures.Grak(),
      ReferenceCreatures.GrakAnatomy(), attributes: goblinLow, positionX: 0, positionZ: 0, initialTick: 0);
    goblinBig.SetMode(0, MovementMode.Walk);
    goblinBig.MoveToward(new MoveTarget(500, 0));
    goblinBig.Step(50, terrain);
    var goblinMany = new MovementModule(ReferenceCreatures.GoblinMovement, ReferenceCreatures.Grak(),
      ReferenceCreatures.GrakAnatomy(), attributes: goblinLow, positionX: 0, positionZ: 0, initialTick: 0);
    goblinMany.SetMode(0, MovementMode.Walk);
    goblinMany.MoveToward(new MoveTarget(500, 0));
    for (var t = 1; t <= 50; t++) goblinMany.Step(t, terrain);
    T.Is(Math.Abs(goblinMany.PositionX - goblinBig.PositionX) < PosTol, "skřet determinismus při P<1");
  }

  static void MobilityLiteralExpectedK()
  {
    T.Section("M05 pohyblivost: k z dosazeného vzorce (literal, ne SlopeDivisor)");
    // Člověk: BaseMobility 11, Síla 17 (bonus +3), Obratnost 11 (bonus 0).
    // P = 11 + 2×3 + 0 = 17, b = BonusFor(17) = +3.
    // Průměrný člověk: P_ref = 11, b_ref = 0.
    // k = 1 + (3 − 0)/9 = 4/3 (přesně 1,333…).
    var attrs = new AttributesModule(ReferenceCreatures.HumanAttributes, ReferenceCreatures.Humanoid(17, 11, 11, 12, 10, 10));
    var k = MobilityRules.ComputeMultiplier(attrs, ReferenceCreatures.HumanMovement);
    const double expected = 1.0 + 3.0 / 9.0;
    T.Is(Math.Abs(k - expected) < 1e-12, $"člověk Síla 17 Obratnost 11: k={k}, očekáváno {expected}");
  }

  static double ExpectedK(AttributesModule attrs, SpeciesMovement species)
  {
    var p = MobilityRules.ComputeP(species.BaseMobility, attrs.GetBonus(AttributeId.Strength), attrs.GetBonus(AttributeId.Dexterity));
    var b = AttributeBonusTable.BonusForMobilityDegree(p);
    var pRef = MobilityRules.ComputeSpeciesReferenceP(species, attrs.Species);
    var bRef = AttributeBonusTable.BonusForMobilityDegree(pRef);
    var raw = 1.0 + (b - bRef) / MobilityRules.SlopeDivisor;
    return Math.Clamp(raw, MobilityRules.MinMultiplier, MobilityRules.MaxMultiplier);
  }

  static void MoveOnce(ITerrainSurface terrain, out double x, out double z)
  {
    var m = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(),
      positionX: 0, positionZ: 0, initialTick: 0);
    m.SetMode(0, MovementMode.Walk);
    m.MoveToward(new MoveTarget(3, 2));
    for (var t = 1; t <= 30; t++) m.Step(t, terrain);
    x = m.PositionX;
    z = m.PositionZ;
  }

  static void SetFatigue(PotrebyModule m, double points)
  {
    var delta = points - m.FatiguePoints;
    if (delta > 1e-12) m.AddFatigue(m.LastUpdateTick, delta);
  }

  static double Dist(MovementModule m, MoveTarget from)
    => Math.Sqrt(Math.Pow(m.PositionX - from.X, 2) + Math.Pow(m.PositionZ - from.Z, 2));

  static double DistPoints(MovementModule a, MovementModule b)
    => Math.Sqrt(Math.Pow(a.PositionX - b.PositionX, 2) + Math.Pow(a.PositionZ - b.PositionZ, 2));

  static bool ThrowsRange(Action a) { try { a(); return false; } catch (ArgumentOutOfRangeException) { return true; } }
  static bool ThrowsArg(Action a) { try { a(); return false; } catch (ArgumentException) { return true; } }

  sealed class OpenTerrain : ITerrainSurface
  {
    public bool IsPassable(double x, double z) => true;
  }

  sealed class CellTerrain(double cellSize, HashSet<(int cx, int cz)> blocked) : ITerrainSurface
  {
    public bool IsPassable(double x, double z)
    {
      var cx = (int)Math.Floor(x / cellSize);
      var cz = (int)Math.Floor(z / cellSize);
      return !blocked.Contains((cx, cz));
    }
  }

  sealed class SeaRingTerrain : ITerrainSurface
  {
    public bool IsPassable(double x, double z) => Math.Abs(x) < 1e-9 && Math.Abs(z) < 1e-9;
  }
}