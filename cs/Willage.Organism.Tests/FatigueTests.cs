using Willage.Organism.Attributes;
using Willage.Organism.Needs;

namespace Willage.Organism.Tests;

public static class FatigueTests
{
  const double Eps = 1e-9;
  static long H(int hours) => hours * ModuleCadence.TicksPerGameHour;

  public static void Run()
  {
    StagesAndPenalties();
    TimeAndNight();
    CriticalHungerThirst();
    SprintAndSleep();
    FacadeFatigue();
  }

  static void StagesAndPenalties()
  {
    T.Section("M03 stupně únavy");
    CheckStageHind(13, FatigueStage.Rested);
    CheckStageHind(13.0000001, FatigueStage.Tired);
    CheckStageHind(26, FatigueStage.Tired);
    CheckStageHind(26.0000001, FatigueStage.Exhausted);
    CheckStageGrak(8, FatigueStage.Rested);
    CheckStageGrak(8.0000001, FatigueStage.Tired);
    var deer = ReferenceCreatures.HindNeeds();
    SetFatigue(deer, 13.5);
    T.Is(deer.GetFatiguePenalty(AttributeId.Strength) == 1 && deer.GetFatiguePenalty(AttributeId.Intelligence) == 0, "Tired postihy");
    SetFatigue(deer, 30);
    T.Is(deer.GetFatiguePenalty(AttributeId.Intelligence) == 2 && deer.GetFatiguePenalty(AttributeId.Charisma) == 0, "Exhausted");
    SetFatigue(deer, 45);
    T.Is(deer.GetFatiguePenalty(AttributeId.Charisma) == 0, "FullyExhausted bez charisma u zvířete");
    T.Is(Math.Abs(deer.GetUrgency(NeedId.Fatigue) - 45 / (4 * 13.0)) < Eps, "naléhavost");
    SetFatigue(deer, 1000);
    T.Is(deer.GetUrgency(NeedId.Fatigue) <= 1 + Eps, "naléhavost strop");
  }

  static void CheckStageHind(double points, FatigueStage expected)
  {
    var m = ReferenceCreatures.HindNeeds();
    if (points > 0) m.AddFatigue(0, points);
    T.Is(m.FatigueStage == expected, $"laň body {points} → {expected}");
  }

  static void CheckStageGrak(double points, FatigueStage expected)
  {
    var m = ReferenceCreatures.GrakNeeds();
    if (points > 0) m.AddFatigue(0, points);
    T.Is(m.FatigueStage == expected, $"skřet body {points} → {expected}");
  }

  static void SetFatigue(PotrebyModule m, double points)
  {
    var delta = points - m.FatiguePoints;
    if (delta > 1e-12) m.AddFatigue(m.LastUpdateTick, delta);
  }

  static void TimeAndNight()
  {
    T.Section("M03 čas a noc");
    var big = ReferenceCreatures.VillagerNeeds();
    big.ReportActivity(0, ActivityKind.Walk, 0);
    big.Update(H(1));
  var small = ReferenceCreatures.VillagerNeeds();
    small.ReportActivity(0, ActivityKind.Walk, 0);
    for (var i = 1; i <= H(1); i++) small.Update(i);
    T.Is(Math.Abs(big.FatiguePoints - small.FatiguePoints) < Eps, "mnoho malých = jeden krok");
    T.Is(ThrowsRange(() => ReferenceCreatures.VillagerNeeds().Update(-1)), "tik zpět");
    var heavy = ReferenceCreatures.VillagerNeeds();
    heavy.ReportActivity(0, ActivityKind.HeavyWork, 0);
    heavy.Update(H(1));
    T.Is(Math.Abs(heavy.FatiguePoints - 2) < Eps, "těžká práce 2/h");
    var night = ReferenceCreatures.VillagerNeeds();
    night.ReportActivity(0, ActivityKind.Walk, 0, isNight: true);
    night.Update(H(1));
    T.Is(Math.Abs(night.FatiguePoints - 1.5) < Eps, "noc + chůze 1,5/h");
    var wolfAttrs = ReferenceCreatures.WolfAttributesModule();
    var wolf = new PotrebyModule(ReferenceCreatures.WolfNeeds, wolfAttrs, 0);
    wolf.ReportActivity(0, ActivityKind.Walk, 0, isNight: true);
    wolf.Update(H(1));
    T.Is(Math.Abs(wolf.FatiguePoints - 1) < Eps, "vlk noc bez přídavku");
    var restNight = ReferenceCreatures.VillagerNeeds();
    restNight.ReportActivity(0, ActivityKind.Rest, 0, isNight: true);
    restNight.Update(H(1));
    T.Is(restNight.FatiguePoints < Eps, "klid v noci");
    T.Is(ThrowsRange(() => ReferenceCreatures.VillagerNeeds().ReportActivity(0, ActivityKind.Walk, 1.1)), "A mimo rozsah");
    var hunger = ReferenceCreatures.VillagerNeeds();
    hunger.Update(H(48));
    T.Is(hunger.Hunger <= 100 && hunger.Hunger >= 0, "ořez hlad");
  }

  static void CriticalHungerThirst()
  {
    T.Section("M03 Critical pásma");
    T.Is(ReferenceCreatures.VillagerNeeds().HungerLevel == HungerLevel.Satiated, "0 hlad");
    var m = ReferenceCreatures.VillagerNeeds();
    GrowHungerTo(m, 89);
    T.Is(m.HungerLevel == HungerLevel.Starving, "89 není critical");
    GrowHungerTo(m, 91);
    T.Is(m.HungerLevel == HungerLevel.Critical, "91 critical hlad");
    var thirst = ReferenceCreatures.VillagerNeeds();
    GrowThirstTo(thirst, 91);
    T.Is(thirst.ThirstLevel == ThirstLevel.Critical, "91 critical žízeň");
    thirst.Update(H(24));
    T.Is(thirst.FatiguePoints >= 10 - Eps, "žízeň critical den +10");
    SetFatigue(thirst, 15);
    var before = thirst.FatiguePoints;
    thirst.Sleep(thirst.LastUpdateTick, 8);
    T.Is(Math.Abs(thirst.FatiguePoints - before) < Eps, "žízeň critical blokuje sleep");
    var hunger = ReferenceCreatures.VillagerNeeds();
    GrowHungerTo(hunger, 95);
    SetFatigue(hunger, 22);
    hunger.Sleep(hunger.LastUpdateTick, 8);
    T.Is(hunger.FatiguePoints > 14, "hlad první týden poloviční účinek");
  }

  static void GrowHungerTo(PotrebyModule m, double target)
  {
    m.ReportActivity(m.LastUpdateTick, ActivityKind.Walk, 1);
    while (m.Hunger < target - 1e-6) m.Update(m.LastUpdateTick + ModuleCadence.TicksPerGameHour);
    m.ReportActivity(m.LastUpdateTick, ActivityKind.Rest, 0);
  }

  static void GrowThirstTo(PotrebyModule m, double target)
  {
    m.ReportActivity(m.LastUpdateTick, ActivityKind.Walk, 1);
    while (m.Thirst < target - 1e-6) m.Update(m.LastUpdateTick + ModuleCadence.TicksPerGameHour);
    m.ReportActivity(m.LastUpdateTick, ActivityKind.Rest, 0);
  }

  static void SprintAndSleep()
  {
    T.Section("M03 sprint a spánek");
    T.Is(Math.Abs(ReferenceCreatures.VillagerNeeds().SprintStaminaMax - 22) < Eps, "max stamina");
    var tired = ReferenceCreatures.VillagerNeeds();
    tired.AddFatigue(0, 12);
    T.Is(!tired.BeginSprint(0), "Tired nesprintuje");
    var sprint = ReferenceCreatures.VillagerNeeds();
    T.Is(sprint.BeginSprint(0), "Rested sprint");
    sprint.Update(10 * 22);
    T.Is(sprint.FatiguePoints >= 1 - Eps, "vyčerpání +1 únava");
    var recovery = ReferenceCreatures.VillagerNeeds();
    recovery.BeginSprint(0);
    recovery.EndSprint(0);
    recovery.ReportActivity(0, ActivityKind.Rest, 0);
    recovery.Update(120 * ModuleCadence.TickHz);
    T.Is(Math.Abs(recovery.SprintStamina - recovery.SprintStaminaMax) < 0.1, "obnova 120s");
    var bonus5Attrs = new AttributesModule(ReferenceCreatures.HumanAttributes, ReferenceCreatures.Humanoid(11, 11, 21, 12, 10, 10));
    var tough = new PotrebyModule(ReferenceCreatures.HumanNeeds, bonus5Attrs, 0);
    T.Is(Math.Abs(ComputeFullSleep(tough) - 5) < Eps, "plný spánek 5 h (odolnost 21, bonus +5)");
    tough.AddFatigue(0, 11);
    tough.Sleep(0, 5);
    T.Is(Math.Abs(tough.FatiguePoints) < Eps, "11 bodů → 0 po 5 h spánku (odečte 21 vytrvalosti)");
    var villagerAttrs = ReferenceCreatures.VillagerAttributes();
    var half = new PotrebyModule(ReferenceCreatures.HumanNeeds, villagerAttrs, 0);
    half.AddFatigue(0, 11);
    half.Sleep(0, 4);
    T.Is(Math.Abs(half.FatiguePoints - 5.5) < Eps, "4 h spánku z 8 h → zbývá přesně 5,5 bodu");
    var restEq = new PotrebyModule(ReferenceCreatures.HumanNeeds, villagerAttrs, 0);
    restEq.AddFatigue(0, 20);
    restEq.Rest(0, 4);
    var afterRest = restEq.FatiguePoints;
    var sleepEq = new PotrebyModule(ReferenceCreatures.HumanNeeds, villagerAttrs, 0);
    sleepEq.AddFatigue(0, 20);
    sleepEq.Sleep(0, 2);
    T.Is(Math.Abs(sleepEq.FatiguePoints - afterRest) < Eps, "Rest(h)=Sleep(h/2)");
  }

  static double ComputeFullSleep(PotrebyModule m)
  {
    var bonus = m.Attributes.GetBonus(AttributeId.Toughness);
    var adjust = bonus >= 0 ? (int)Math.Ceiling(bonus / 2.0) : (int)Math.Ceiling(-bonus / 2.0);
    return bonus >= 0 ? 8 - adjust : 8 + adjust;
  }

  static void FacadeFatigue()
  {
    T.Section("M03 fasáda únava");
    var vAttrs = ReferenceCreatures.VillagerAttributes();
    var needs = new PotrebyModule(ReferenceCreatures.HumanNeeds, vAttrs, 0);
    needs.AddFatigue(0, 12);
    var facade = OrganismFacade.Compose(new IOrganismModule[] { ReferenceCreatures.Villager(), vAttrs, needs });
    T.Is(facade.GetEffectiveAttributeBonus(AttributeId.Strength) == -1, "postih z potreby");
    T.Is(facade.GetEffectiveAttributeBonus(AttributeId.Strength, fatiguePenalty: 0) == 0, "explicitní 0");
    T.Is(ThrowsNeg(() => facade.GetEffectiveAttributeBonus(AttributeId.Strength, fatiguePenalty: -1)), "záporný postih");
    var noNeeds = OrganismFacade.Compose(new IOrganismModule[] { ReferenceCreatures.Villager(), ReferenceCreatures.VillagerAttributes() });
    T.Is(noNeeds.GetEffectiveAttributeBonus(AttributeId.Strength) == 0, "bez potreby");
    var hareAttrs = ReferenceCreatures.HareAttributesModule();
    var hare = OrganismFacade.Compose(new IOrganismModule[]
    {
      ReferenceCreatures.Hare1(), hareAttrs, new PotrebyModule(ReferenceCreatures.HareNeeds, hareAttrs, 0),
    });
    T.Is(hare.GetEffectiveAttributeBonus(AttributeId.Intelligence, fatiguePenalty: 5) == -5, "int 1");
    var hind = ReferenceCreatures.HindNeeds();
    hind.AddFatigue(0, 50);
    T.Is(hind.GetFatiguePenalty(AttributeId.Charisma) == 0, "zvíře bez charisma → postih 0");
  }

  static bool ThrowsRange(Action a) { try { a(); return false; } catch (ArgumentOutOfRangeException) { return true; } }
  static bool ThrowsNeg(Action a) { try { a(); return false; } catch (ArgumentOutOfRangeException) { return true; } }
  static bool ThrowsOut(Action a) { try { a(); return false; } catch (ArgumentOutOfRangeException) { return true; } }
}
