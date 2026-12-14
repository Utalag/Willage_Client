using Willage.Organism.Needs;
using Willage.Organism.Nutrition;

namespace Willage.Organism.Tests;

public static class NutritionTests
{
  const double Eps = 1e-6;

  public static void Run()
  {
    EatDrink();
    Labels();
    Validation();
  }

  static void EatDrink()
  {
    T.Section("M03 příjem jídla a pití");
    var attrs = ReferenceCreatures.VillagerAttributes();
    var needs = new PotrebyModule(ReferenceCreatures.HumanNeeds, attrs, 0);
    var vyziva = new VyzivaModule(ReferenceCreatures.HumanNutrition, needs);
    GrowHunger(needs, 80);
    var tick = needs.LastUpdateTick;
    var humanHungerBefore = needs.Hunger;
    vyziva.Eat(tick, energyKJPer100g: 1315, massKg: 1);
    T.Is(humanHungerBefore - needs.Hunger > 40 && needs.Hunger < 5,
        "člověk 1 kg (13150 kJ) naplní žaludek, hlad klesne téměř na 0 (řez 5B)");
    var wolfAttrs = ReferenceCreatures.WolfAttributesModule();
    var wolfNeeds = new PotrebyModule(ReferenceCreatures.WolfNeeds, wolfAttrs, 0);
    var wolfV = new VyzivaModule(ReferenceCreatures.WolfNutrition, wolfNeeds);
    GrowHunger(wolfNeeds, 50);
    wolfV.Eat(wolfNeeds.LastUpdateTick, 1630, 1);
    T.Is(Math.Abs(wolfNeeds.Hunger - 31.5) < 0.5, "vlk 16300 kJ do prázdného žaludku → hlad ~31,5 (násobicí model)");
    GrowHunger(wolfNeeds, 45);
    var before = wolfNeeds.Hunger;
    wolfV.Eat(wolfNeeds.LastUpdateTick, 502, 1);
    T.Is(before - wolfNeeds.Hunger > 5, "502 kJ/100g × 1kg sníží hlad");
    GrowThirst(needs, 50);
    var drinkTick = needs.LastUpdateTick;
    vyziva.Drink(drinkTick, 2500);
    T.Is(Math.Abs(needs.Thirst) < Eps, "pití 2500 ml");
    var hareAttrs = ReferenceCreatures.HareAttributesModule();
    var hareNeeds = new PotrebyModule(ReferenceCreatures.HareNeeds, hareAttrs, 0);
    var hareV = new VyzivaModule(ReferenceCreatures.HareNutrition, hareNeeds);
    GrowThirst(hareNeeds, 80);
    hareV.Eat(hareNeeds.LastUpdateTick, 0, massKg: 1, waterFraction: 1);
    T.Is(Math.Abs(hareNeeds.Thirst) < Eps, "zajíc 1 000 ml denně (odsouhlaseno 2026-12-06) → 1 kg voda v potravě vynuluje žízeň");
    GrowThirst(needs, 80);
    var foodTick = needs.LastUpdateTick;
    var thirstBefore = needs.Thirst;
    vyziva.Eat(foodTick, 0, 0.1, waterFraction: 1);
    T.Is(needs.Thirst < thirstBefore - 2, "člověk voda v potravě sníží žízeň");
    vyziva.Eat(foodTick, 1000, 0.001);
    T.Is(needs.Hunger >= 0, "hlad neklesne pod 0");
  }

  static void Labels()
  {
    T.Section("M03 štítky pásem");
    CheckHunger(9.5, HungerLevel.Satiated);
    CheckHunger(11, HungerLevel.SlightlyHungry);
    CheckHunger(89, HungerLevel.Starving);
    CheckHunger(91, HungerLevel.Critical);
    var m = ReferenceCreatures.VillagerNeeds();
    GrowHunger(m, 100);
    T.Is(m.Hunger <= 100, "100 není smrt");
  }

  static void CheckHunger(double target, HungerLevel level)
  {
    var m = ReferenceCreatures.VillagerNeeds();
    m.ReportActivity(0, ActivityKind.Walk, 0);
    while (m.Hunger < target) m.Update(m.LastUpdateTick + 1);
    m.ReportActivity(m.LastUpdateTick, ActivityKind.Rest, 0);
    T.Is(m.HungerLevel == level, $"hlad ~{target} → {level}");
  }

  static void GrowHunger(PotrebyModule m, double target)
  {
    m.ReportActivity(m.LastUpdateTick, ActivityKind.Walk, 1);
    while (m.Hunger < target - 1e-6) m.Update(m.LastUpdateTick + ModuleCadence.TicksPerGameHour);
    m.ReportActivity(m.LastUpdateTick, ActivityKind.Rest, 0);
  }

  static void GrowThirst(PotrebyModule m, double target)
  {
    m.ReportActivity(m.LastUpdateTick, ActivityKind.Walk, 1);
    while (m.Thirst < target - 1e-6) m.Update(m.LastUpdateTick + ModuleCadence.TicksPerGameHour);
    m.ReportActivity(m.LastUpdateTick, ActivityKind.Rest, 0);
  }

  static void Force(PotrebyModule m, double hunger) => GrowHunger(m, hunger);

  static void Validation()
  {
    T.Section("M03 validace výživy");
    T.Is(Throws(() => new SpeciesNutrition(DietType.Omnivore, 1000, 0, 100)), "voda 0");
    T.Is(Throws(() => new PotrebyModule(ReferenceCreatures.HumanNeeds, ReferenceCreatures.VillagerAttributes(), 0).SatisfyNeed(0, NeedId.Fatigue, 1)), "fatigue SatisfyNeed");
  }

  static bool Throws(Action a) { try { a(); return false; } catch (Exception) { return true; } }
}
