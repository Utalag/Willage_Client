using Willage.Organism.Attributes;
using Willage.Organism.Needs;
using Willage.Organism.Nutrition;

namespace Willage.Organism.Tests;

public static class NeedsTests
{
  const double Eps = 1e-9;

  public static void Run()
  {
    Endurance();
    FiveCreaturesRates();
    FormulaInData();
    ModuleGraphAndOwnership();
    DefinitionCompose();
  }

  static void Endurance()
  {
    T.Section("M03 vytrvalost (M02 Endurance)");
    T.Is(ReferenceCreatures.DeerAttributes.Endurance == 13, "laň 13");
    T.Is(ReferenceCreatures.WolfAttributes.Endurance == 18, "vlk 18");
    T.Is(ReferenceCreatures.HareAttributesModule().GetEndurance() == 6, "zajíc odolnost");
    T.Is(ReferenceCreatures.VillagerAttributes().GetEndurance() == 11, "člověk");
    T.Is(ReferenceCreatures.GrakAttributes().GetEndurance() == 8, "skřet");
    T.Is(ThrowsRange(() => new SpeciesAttributes(AttributeSet.Animal, ReferenceCreatures.Animal(10, 10, 10, 1), endurance: 0)), "0");
    T.Is(ThrowsRange(() => new SpeciesAttributes(AttributeSet.Animal, ReferenceCreatures.Animal(10, 10, 10, 1), endurance: 33)), "33");
    T.Is(ThrowsRange(() => new SpeciesAttributes(AttributeSet.Animal, ReferenceCreatures.Animal(10, 10, 10, 1), endurance: 40)), "40");
    T.Is(AttributeSet.Animal.Attributes.Count() == 4, "sada atributů beze změny");
  }

  static void FiveCreaturesRates()
  {
    T.Section("M03 pět tvorů: sazby a sprint");
    CheckRates(ReferenceCreatures.HumanNeeds, 2.083333333333333, 4.166666666666667, 50, 100);
    CheckRates(ReferenceCreatures.GoblinNeeds, 2.083333333333333, 4.166666666666667, 50, 100);
    CheckRates(ReferenceCreatures.DeerNeeds, 4.166666666666667, 4.166666666666667, 100, 100);
    CheckRates(ReferenceCreatures.HareNeeds, 6.25, 4.166666666666667, 150, 100);
    CheckRates(ReferenceCreatures.WolfNeeds, 1.0416666666666667, 4.166666666666667, 25, 100);
    T.Is(Math.Abs(ReferenceCreatures.VillagerNeeds().SprintStaminaMax - 22) < Eps, "Tomáš sprint 22");
    T.Is(Math.Abs(ReferenceCreatures.GrakNeeds().SprintStaminaMax - 16) < Eps, "Grak sprint 16");
    T.Is(Math.Abs(ReferenceCreatures.HindNeeds().SprintStaminaMax - 30) < Eps, "laň sprint 30");
    T.Is(Math.Abs(ReferenceCreatures.HareNeedsModule().SprintStaminaMax - 18) < Eps, "zajíc sprint 18");
    T.Is(Math.Abs(ReferenceCreatures.WolfNeedsModule().SprintStaminaMax - 40) < Eps, "vlk sprint 40");
    T.Is(!ThrowsInv(() => { var _ = ReferenceCreatures.HindNeeds().SocialContact; }), "laň social");
    T.Is(ThrowsInv(() => { var _ = ReferenceCreatures.VillagerNeeds().SocialContact; }), "člověk bez slotu");
  }

  static void CheckRates(SpeciesNeeds n, double hungerRate, double thirstRate, double dailyH, double dailyT)
  {
    T.Is(Math.Abs(n.BaseHungerRate - hungerRate) < Eps, "hlad/h " + hungerRate);
    T.Is(Math.Abs(n.BaseThirstRate - thirstRate) < Eps, "žízeň/h");
    T.Is(Math.Abs(n.GetDailyGrowthAtAverageActivity(NeedId.Hunger) - dailyH) < Eps, "denní hlad");
    T.Is(Math.Abs(n.GetDailyGrowthAtAverageActivity(NeedId.Thirst) - dailyT) < Eps, "denní žízeň");
  }

  static void FormulaInData()
  {
    T.Section("M03 vzorec v datech");
    var custom = new SpeciesNeeds(
      new[] { new NeedProfileEntry(NeedId.Hunger, 1, 1, true), new(NeedId.Thirst, 1, 1, true), new(NeedId.Fatigue, 1, 1, true) },
      new ReferenceNeedRates(24, 12), 1, 1, FatigueRates.DefaultD3(), 0.5, 1, 8, 0.5, sprintSecondsPerPoint: 4, sprintRecoverySeconds: 60,
      new[] { 10.0, 30.0, 50.0, 70.0, 90.0, 100.0 }, new[] { 10.0, 30.0, 50.0, 70.0, 90.0, 100.0 });
    T.Is(Math.Abs(custom.BaseHungerRate - 100.0 / 24) < Eps, "jiné referenční hodiny");
    var attrs = ReferenceCreatures.VillagerAttributes();
    var m = new PotrebyModule(custom, attrs, 0);
    T.Is(Math.Abs(m.SprintStaminaMax - 4 * attrs.GetEndurance()) < Eps, "jiný sprintSecondsPerPoint");
    var doubled = new SpeciesNeeds(
      new[] { new NeedProfileEntry(NeedId.Hunger, 1, 1, true), new(NeedId.Thirst, 1, 1, true), new(NeedId.Fatigue, 1, 1, true) },
      ReferenceCreatures.ReferenceRates, 2, 2, FatigueRates.DefaultD3(), 0.5, 1, 8, 0.5, 2, 120,
      new[] { 10.0, 30.0, 50.0, 70.0, 90.0, 100.0 }, new[] { 10.0, 30.0, 50.0, 70.0, 90.0, 100.0 });
    T.Is(Math.Abs(doubled.BaseHungerRate - ReferenceCreatures.HumanNeeds.BaseHungerRate / 2) < Eps, "násobek času");
  }

  static void ModuleGraphAndOwnership()
  {
    T.Section("M03 graf modulů");
    T.Throws(() => OrganismFacade.Compose(new IOrganismModule[] { ReferenceCreatures.Wolf1(), new PotrebyModule(ReferenceCreatures.WolfNeeds, ReferenceCreatures.WolfAttributesModule(), 0) }),
      ComposeError.MissingAttributes, "potreby bez atributů");
    var attrs = ReferenceCreatures.WolfAttributesModule();
    var needsRef = new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0);
    T.Throws(() => OrganismFacade.Compose(new IOrganismModule[]
    {
      ReferenceCreatures.Wolf1(), attrs, new VyzivaModule(ReferenceCreatures.WolfNutrition, needsRef),
    }), ComposeError.MissingRequiredDependency, "vyziva bez potreby v sadě");
    T.Is(OrganismFacade.Compose(new IOrganismModule[] { ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAttributesModule() }).Has("potreby") == false, "bez potreb");
    var wolfAttrs = ReferenceCreatures.WolfAttributesModule();
    var needs = new PotrebyModule(ReferenceCreatures.WolfNeeds, wolfAttrs, 0);
    T.Is(needs.Cadence.Kind == CadenceKind.Seconds && needs.Cadence.IntervalTicks == 10, "kadence potreby");
    var nut = new VyzivaModule(ReferenceCreatures.WolfNutrition, needs);
    T.Is(nut.Cadence.Kind == CadenceKind.Event, "kadence vyziva");
    var facade = OrganismFacade.Compose(new IOrganismModule[] { ReferenceCreatures.Wolf1(), wolfAttrs, needs, nut });
    T.Is(facade.Modules.OwnerOf(PotrebyModule.HungerKey) == ModuleIds.Needs, "vlastník hunger");
    T.Is(!facade.Modules.CanWrite(ModuleIds.Identity, PotrebyModule.HungerKey), "cizí zápis");
  }

  static void DefinitionCompose()
  {
    T.Section("M03 OrganismDefinition potreby/vyziva");
    var def = OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes,
      ReferenceCreatures.WithNeedsAndNutrition(ReferenceCreatures.WolfNeeds, AttributeSet.Animal),
      needs: ReferenceCreatures.WolfNeeds, nutrition: ReferenceCreatures.WolfNutrition);
    var wAttrs = ReferenceCreatures.WolfAttributesModule();
    var needs = new PotrebyModule(ReferenceCreatures.WolfNeeds, wAttrs, 0);
    var nut = new VyzivaModule(ReferenceCreatures.WolfNutrition, needs);
    T.Is(def.Compose(new IOrganismModule[] { ReferenceCreatures.Wolf1(), wAttrs, needs, nut }).Has(ModuleIds.Nutrition), "compose ok");
    T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes,
      ReferenceCreatures.IdentityAndAttributes(AttributeSet.Animal), needs: ReferenceCreatures.WolfNeeds),
      ComposeError.InvalidModule, "needs bez deklarace");
    T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes,
      ReferenceCreatures.WithNeeds(ReferenceCreatures.WolfNeeds, AttributeSet.Animal)),
      ComposeError.InvalidModule, "deklarace bez needs");
    var wrongSpeciesNeeds = new PotrebyModule(ReferenceCreatures.DeerNeeds, wAttrs, 0);
    var wrongNut = new VyzivaModule(ReferenceCreatures.WolfNutrition, wrongSpeciesNeeds);
    T.Throws(() => def.Compose(new IOrganismModule[] { ReferenceCreatures.Wolf1(), wAttrs, wrongSpeciesNeeds, wrongNut }),
      ComposeError.SpeciesMismatch, "jiný objekt species needs");
    var mismatch = new PotrebyModule(ReferenceCreatures.WolfNeeds, ReferenceCreatures.HindAttributes(), 0);
    T.Throws(() => OrganismFacade.Compose(new IOrganismModule[] { ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAttributesModule(), mismatch }),
      ComposeError.ModuleMismatch, "IPotreby.Attributes jiný jedinec");
  }

  static bool ThrowsRange(Action a) { try { a(); return false; } catch (ArgumentOutOfRangeException) { return true; } }
  static bool ThrowsInv(Action a) { try { a(); return false; } catch (InvalidOperationException) { return true; } }
}
