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
    WalkStep();
    MoveAway();
    TerrainDetour();
    HeadingSnap();
    FatigueLimits();
    SprintIntegration();
    ChasePhysics();
    StopAndSetPosition();
    Determinism();
    MovementGroupNoEffect();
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
  }

  static void FiveCreatureSpeeds()
  {
    T.Section("M05 rychlosti pěti tvorů");
    CheckCreature(ReferenceCreatures.DeerMovement, 9.3, 3.1, 0.7);
    CheckCreature(ReferenceCreatures.HareMovement, 12.0, 1.8, 0.4);
    CheckCreature(ReferenceCreatures.WolfMovement, 10.4, 2.4, 0.7);
    CheckCreature(ReferenceCreatures.HumanMovement, 4.6, 2.0, 0.7);
    CheckCreature(ReferenceCreatures.GoblinMovement, 4.3, 1.8, 0.65);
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

  static void TerrainDetour()
  {
    T.Section("M05 terén");
    var terrain = new BlockAheadTerrain(blockX: 0.08, halfWidth: 0.03);
    var m = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(),
      positionX: 0, positionZ: 0, initialTick: 0);
    m.SetMode(0, MovementMode.Walk);
    m.MoveToward(new MoveTarget(5, 0));
    var xBefore = m.PositionX;
    m.Step(1, terrain);
    T.Is(m.PositionX > xBefore || m.PositionZ != 0, "odchylka když přímá cesta blokována");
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
    var needs = ReferenceCreatures.VillagerNeeds();
    var m = new MovementModule(ReferenceCreatures.HumanMovement, ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAnatomy(), needs);
    m.SetMode(0, MovementMode.Sprint);
    T.Is(needs.SprintStamina > 0, "BeginSprint");
    m.MoveToward(new MoveTarget(200, 0));
    for (var t = 1; t <= 220; t++) m.Step(t, terrain);
    T.Is(m.PositionX > 90 && m.PositionX < 115, "člověk ~101 m za zásobník");
    T.Is(m.MovementMode == MovementMode.Run, "po zásobníku běh");
  }

  static void ChasePhysics()
  {
    T.Section("M05 dostižení");
    var terrain = new OpenTerrain();
    var deerNeeds = ReferenceCreatures.HindNeeds();
    var deer = new MovementModule(ReferenceCreatures.DeerMovement, ReferenceCreatures.Hind(), ReferenceCreatures.HindAnatomy(), deerNeeds,
      positionX: 40, positionZ: 0, initialTick: 0);
    deer.SetMode(0, MovementMode.Run);
    deer.MoveToward(new MoveTarget(200, 0));
    var wolfNeeds = ReferenceCreatures.WolfNeedsModule();
    var wolf = new MovementModule(ReferenceCreatures.WolfMovement, ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAnatomyModule(), wolfNeeds,
      positionX: 0, positionZ: 0, initialTick: 0);
    wolf.SetMode(0, MovementMode.Sprint);
    wolf.MoveToward(new MoveTarget(deer.PositionX, deer.PositionZ));
    var dist0 = DistPoints(wolf, deer);
    var distAfterSprint = dist0;
    for (var t = 1; t <= 500; t++)
    {
      deer.Step(t, terrain);
      wolf.MoveToward(new MoveTarget(deer.PositionX, deer.PositionZ));
      wolf.Step(t, terrain);
      var d = DistPoints(wolf, deer);
      if (t == 50) T.Is(d < dist0, "vzdálenost po 5 s klesá");
      if (t == 400 && wolf.MovementMode == MovementMode.Run) distAfterSprint = d;
    }

    T.Is(DistPoints(wolf, deer) <= distAfterSprint + 1, "po vyčerpání sprintu rozdíl podle zbývajících způsobů");
  }

  static void StopAndSetPosition()
  {
    T.Section("M05 Stop a SetPosition");
    var m = ReferenceCreatures.VillagerMovement();
    m.SetPosition(3, 4);
    T.Is(Math.Abs(m.PositionX - 3) < PosTol && Math.Abs(m.PositionZ - 4) < PosTol, "SetPosition");
    m.MoveToward(new MoveTarget(10, 0));
    m.Stop();
    T.Is(!m.HasMoveTarget, "Stop zruší cíl");
  }

  static void Determinism()
  {
    T.Section("M05 determinismus");
    var terrain = new OpenTerrain();
    MoveOnce(terrain, out var x1, out var z1);
    MoveOnce(terrain, out var x2, out var z2);
    T.Is(Math.Abs(x1 - x2) < PosTol && Math.Abs(z1 - z2) < PosTol, "stejný výsledek");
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

  sealed class OpenTerrain : ITerrainSurface
  {
    public bool IsPassable(double x, double z) => true;
  }

  sealed class BlockAheadTerrain(double blockX, double halfWidth) : ITerrainSurface
  {
    public bool IsPassable(double x, double z)
      => Math.Abs(x - blockX) > halfWidth || Math.Abs(z) > halfWidth;
  }

  sealed class SeaRingTerrain : ITerrainSurface
  {
    public bool IsPassable(double x, double z) => Math.Abs(x) < 1e-9 && Math.Abs(z) < 1e-9;
  }
}