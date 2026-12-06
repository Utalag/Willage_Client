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
      new MovementModule(ReferenceCreatures.WolfMovement, ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAnatomyModule(), needs),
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
      ReferenceCreatures.WolfAnatomyModule(), needsB);
    T.Throws(() => def.Compose(new IOrganismModule[]
    {
      ReferenceCreatures.Wolf1(),
      attrs,
      ReferenceCreatures.WolfAnatomyModule(),
      needs,
      new VyzivaModule(ReferenceCreatures.WolfNutrition, needs),
      movementMismatch,
    }), ComposeError.ModuleMismatch, "jiný objekt IPotreby");
    var movementNoNeeds = new MovementModule(ReferenceCreatures.WolfMovement, ReferenceCreatures.Wolf1(),
      ReferenceCreatures.WolfAnatomyModule(), needs: null);
    T.Throws(() => def.Compose(new IOrganismModule[]
    {
      ReferenceCreatures.Wolf1(),
      attrs,
      ReferenceCreatures.WolfAnatomyModule(),
      needs,
      new VyzivaModule(ReferenceCreatures.WolfNutrition, needs),
      movementNoNeeds,
    }), ComposeError.ModuleMismatch, "pohyb bez propojení na potreby v sadě");
  }

  static void SpeciesMovementValidation()
  {
    T.Section("M05 SpeciesMovement validace");
    var modes = ReferenceCreatures.AllMovementModes;
    T.Is(ThrowsArg(() => new SpeciesMovement("x", 1.5, 1.4, 6, 1.6, 2, 0.5, modes)), "Sneak > Walk");
    T.Is(ThrowsArg(() => new SpeciesMovement("x", 0.5, 1.4, 6, 1.6, 2, 0.5, new[] { MovementMode.Walk, (MovementMode)99 })), "neplatný enum");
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
    var deer = new MovementModule(ReferenceCreatures.DeerMovement, ReferenceCreatures.Hind(), ReferenceCreatures.HindAnatomy(), deerNeeds,
      positionX: 40, positionZ: 0, initialTick: 0);
    deer.SetMode(0, MovementMode.Run);
    deer.MoveToward(new MoveTarget(200, 0));
    var wolfAttrs = ReferenceCreatures.WolfAttributesModule();
    var wolfNeeds = new PotrebyModule(ReferenceCreatures.WolfNeeds, wolfAttrs, 0);
    var wolf = new MovementModule(ReferenceCreatures.WolfMovement, ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAnatomyModule(), wolfNeeds,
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