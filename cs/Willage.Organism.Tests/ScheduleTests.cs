using Willage.Organism;
using Willage.Organism.Attributes;
using Willage.Organism.Identity;
using Willage.Organism.Needs;
using Willage.Organism.Schedule;

namespace Willage.Organism.Tests;

/// <summary>Testy modulu M07 `rozvrh`: okna bdělosti, části dne a odložená pravidla spánku z M03.</summary>
public static class ScheduleTests
{
  const double Tol = 1e-9;

  static PotrebyModule Needs(double fatiguePoints = 0, IAttributes? attributes = null)
  {
    var needs = new PotrebyModule(ReferenceCreatures.HumanNeeds, attributes ?? ReferenceCreatures.VillagerAttributes(), 0);
    if (fatiguePoints > 0) needs.AddFatigue(0, fatiguePoints);
    return needs;
  }

  public static void Run()
  {
    DefinitionValidation();
    CircadianWindows();
    DefaultWindowsPerPeriod();
    DayParts();
    UpdateAndDayRollover();
    SleepLimitRule();
    IdleCountsAsWalkAfter24Hours();
    ComposeAndDefinition();
  }

  static void DefinitionValidation()
  {
    T.Section("M07 definice rozvrhu");
    T.Is(ThrowsArg(() => new SpeciesSchedule((ActivityPeriod)99)), "neznámý rytmus");
    T.Is(ThrowsArg(() => new SpeciesSchedule(ActivityPeriod.Diurnal, inactiveValueFactor: 1.5)), "násobič mimo 0–1");
    T.Is(ThrowsArg(() => new SpeciesSchedule(ActivityPeriod.Diurnal, sleepsPerDay: 0)), "nula spánků za den");
    T.Is(ThrowsArg(() => new SpeciesSchedule(ActivityPeriod.Diurnal, sleepsPerDay: 2, sleepsPerDayWhenTired: 1)), "unavený spí méně");
    T.Is(ThrowsArg(() => new SpeciesSchedule(ActivityPeriod.Diurnal, hoursWithoutSleepForWalk: 0)), "hodiny bez spánku 0");
    T.Is(ThrowsArg(() => new CircadianWindow(-1, 6)), "záporná hodina okna");
    T.Is(ThrowsArg(() => new CircadianWindow(6, 25)), "hodina nad 24");
    T.Is(ThrowsArg(() => new CircadianWindow(6, 20, activity: 2)), "bdělost nad 1");
    T.Is(ThrowsArg(() => new RozvrhModule(ReferenceCreatures.HumanSchedule, initialGameHour: -1)), "záporná herní hodina");
    var schedule = ReferenceCreatures.HumanSchedule;
    T.Is(schedule.Period == ActivityPeriod.Diurnal, "denní druh");
    T.Is(schedule.SleepsPerDay == 1 && schedule.SleepsPerDayWhenTired == 2, "pravidlo spánku 1 / 2 (odsouhlaseno Janem)");
    T.Is(Math.Abs(schedule.HoursWithoutSleepForWalk - 24) < Tol, "24 h bez spánku (odsouhlaseno Janem)");
  }

  static void CircadianWindows()
  {
    T.Section("M07 okna bdělosti");
    var day = new CircadianWindow(6, 20);
    T.Is(!day.Contains(5.9) && day.Contains(6) && day.Contains(19.9) && !day.Contains(20), "okno ve dne");
    var night = new CircadianWindow(20, 6);
    T.Is(night.Contains(22) && night.Contains(2) && !night.Contains(12), "okno přes půlnoc");
    var profile = new CircadianProfile(new[] { new CircadianWindow(6, 12, 0.8), new CircadianWindow(12, 20, 1.0) });
    T.Is(profile.IsAwakeAt(13) && !profile.IsAwakeAt(21), "bdělost podle oken");
    T.Is(Math.Abs(profile.GetActivityAt(7) - 0.8) < Tol, "úroveň bdělosti v okně");
    T.Is(Math.Abs(profile.GetActivityAt(22)) < Tol, "mimo okno je bdělost 0");
    T.Is(new CircadianProfile(Array.Empty<CircadianWindow>()).IsAwakeAt(3), "bez oken je jedinec vzhůru pořád");
  }

  static void DefaultWindowsPerPeriod()
  {
    T.Section("M07 výchozí okna podle rytmu druhu (pracovní hodnoty)");
    T.Is(CircadianProfile.ForPeriod(ActivityPeriod.Diurnal).IsAwakeAt(12) && !CircadianProfile.ForPeriod(ActivityPeriod.Diurnal).IsAwakeAt(2), "denní");
    T.Is(CircadianProfile.ForPeriod(ActivityPeriod.Nocturnal).IsAwakeAt(23) && !CircadianProfile.ForPeriod(ActivityPeriod.Nocturnal).IsAwakeAt(12), "noční");
    var crepuscular = CircadianProfile.ForPeriod(ActivityPeriod.Crepuscular);
    T.Is(crepuscular.IsAwakeAt(5) && crepuscular.IsAwakeAt(19) && !crepuscular.IsAwakeAt(12), "soumračný");
    T.Is(CircadianProfile.ForPeriod(ActivityPeriod.Cathemeral).IsAwakeAt(3), "celodenní");
    T.Is(ThrowsArg(() => CircadianProfile.ForPeriod((ActivityPeriod)42)), "neznámý rytmus");
  }

  static void DayParts()
  {
    T.Section("M07 části dne (pracovní hranice)");
    T.Is(RozvrhModule.DayPartOf(2) == DayPart.Night, "2:00 je noc");
    T.Is(RozvrhModule.DayPartOf(5) == DayPart.Dawn, "5:00 je svítání");
    T.Is(RozvrhModule.DayPartOf(12) == DayPart.Day, "12:00 je den");
    T.Is(RozvrhModule.DayPartOf(19) == DayPart.Dusk, "19:00 je soumrak");
    T.Is(RozvrhModule.DayPartOf(23) == DayPart.Night, "23:00 je noc");
  }

  static void UpdateAndDayRollover()
  {
    T.Section("M07 aktualizace času a nový den");
    var schedule = new RozvrhModule(ReferenceCreatures.HumanSchedule);
    T.Is(schedule.CurrentHour == 0 && schedule.DayPart == DayPart.Night && !schedule.IsAwake, "výchozí stav o půlnoci");
    schedule.Update(10, 12);
    T.Is(Math.Abs(schedule.CurrentHour - 12) < Tol && schedule.IsAwake && !schedule.IsNight, "12:00 ve dne");
    T.Is(Math.Abs(schedule.ActivityLevel - 1) < Tol, "úroveň bdělosti 1");
    T.Is(schedule.LastUpdateTick == 10, "poslední tik");
    T.Is(ThrowsArg(() => schedule.Update(9, 13)), "tik zpět");
    T.Is(ThrowsArg(() => schedule.Update(11, 11)), "hodina zpět");
    schedule.Update(20, 26);
    T.Is(Math.Abs(schedule.CurrentHour - 2) < Tol, "hodina se točí přes 24");
    schedule.RegisterSleep(21, 8);
    T.Is(schedule.SleepsToday == 1, "spánek započítán");
    schedule.Update(22, 49);
    T.Is(schedule.SleepsToday == 0, "nový den nuluje spánky");
  }

  static void SleepLimitRule()
  {
    T.Section("M07 pravidlo „jednou denně, je-li aspoň unavená, dvakrát“");
    var rested = new RozvrhModule(ReferenceCreatures.HumanSchedule, Needs());
    T.Is(rested.CanSleep(0), "odpočatý smí spát");
    rested.RegisterSleep(1, 8);
    T.Is(!rested.CanSleep(2), "odpočatý podruhé nesmí");

    var tired = new RozvrhModule(ReferenceCreatures.HumanSchedule, Needs(fatiguePoints: 1000));
    T.Is(tired.Needs!.FatigueStage >= FatigueStage.Tired, "jedinec je unavený");
    T.Is(tired.CanSleep(0), "unavený smí spát");
    tired.RegisterSleep(1, 4);
    T.Is(tired.CanSleep(2), "unavený smí spát podruhé");
    tired.RegisterSleep(3, 4);
    T.Is(!tired.CanSleep(4), "potřetí už ne");

    var blind = new RozvrhModule(ReferenceCreatures.HumanSchedule);
    T.Is(blind.CanSleep(0) && blind.Needs is null, "bez potřeb se řídí jen počtem spánků");
    blind.RegisterSleep(1, 8);
    T.Is(!blind.CanSleep(2), "bez potřeb jen jednou denně");
    T.Is(ThrowsArg(() => blind.RegisterSleep(3, 0)), "spánek 0 hodin");
  }

  static void IdleCountsAsWalkAfter24Hours()
  {
    T.Section("M07 pravidlo „po 24 h bez spánku je nicnedělání procházka“");
    var schedule = new RozvrhModule(ReferenceCreatures.HumanSchedule);
    schedule.Update(1, 10);
    T.Is(schedule.GetIdleActivityKind(1) == ActivityKind.Rest, "do 24 h je to klid");
    T.Is(Math.Abs(schedule.HoursSinceLastSleep - 10) < Tol, "hodiny od založení");
    schedule.Update(2, 24);
    T.Is(schedule.GetIdleActivityKind(2) == ActivityKind.Walk, "po 24 h je to procházka");
    schedule.RegisterSleep(3, 8);
    T.Is(schedule.GetIdleActivityKind(3) == ActivityKind.Rest, "po spánku zase klid");
    T.Is(Math.Abs(schedule.HoursSinceLastSleep) < Tol, "hodiny od spánku");
    T.Is(schedule.LastSleepGameHour is { } last && Math.Abs(last - 24) < Tol, "hodina posledního spánku");
  }

  static void ComposeAndDefinition()
  {
    T.Section("M07 rozvrh ve fasádě a definici druhu");
    var attributes = ReferenceCreatures.VillagerAttributes();
    var needs = Needs(attributes: attributes);
    var schedule = new RozvrhModule(ReferenceCreatures.HumanSchedule, needs);
    var facade = OrganismFacade.Compose(new IOrganismModule[]
    {
      ReferenceCreatures.Villager(), attributes, needs, schedule,
    });
    T.Is(facade.Has(ModuleIds.Schedule), "entita má modul rozvrh");
    T.Is(ReferenceEquals(facade.Find<IRozvrh>(), schedule), "fasáda najde rozvrh");
    T.Is(facade.Modules.OwnerOf(RozvrhModule.CurrentHourKey) == ModuleIds.Schedule, "vlastník hodnoty rozvrhu");

    var otherNeeds = Needs(attributes: attributes);
    T.Throws(() => OrganismFacade.Compose(new IOrganismModule[]
    {
      ReferenceCreatures.Villager(), attributes, needs, new RozvrhModule(ReferenceCreatures.HumanSchedule, otherNeeds),
    }), ComposeError.ModuleMismatch, "rozvrh s cizími potřebami");

    var modules = ReferenceCreatures.WithNeeds(ReferenceCreatures.HumanNeeds, AttributeSet.Humanoid)
      .Append(RozvrhModule.Descriptor).ToArray();
    var definition = OrganismDefinition.Load("clovek", ReferenceCreatures.Human, ReferenceCreatures.HumanAttributes, modules,
      needs: ReferenceCreatures.HumanNeeds, schedule: ReferenceCreatures.HumanSchedule);
    T.Is(definition.Schedule is not null, "druh má rozvrh");
    T.Throws(() => OrganismDefinition.Load("clovek", ReferenceCreatures.Human, ReferenceCreatures.HumanAttributes, modules,
      needs: ReferenceCreatures.HumanNeeds), ComposeError.InvalidModule, "deklarace rozvrhu bez dat druhu");
    T.Throws(() => OrganismDefinition.Load("clovek", ReferenceCreatures.Human, ReferenceCreatures.HumanAttributes,
      ReferenceCreatures.WithNeeds(ReferenceCreatures.HumanNeeds, AttributeSet.Humanoid),
      needs: ReferenceCreatures.HumanNeeds, schedule: ReferenceCreatures.HumanSchedule), ComposeError.InvalidModule, "data rozvrhu bez deklarace");
  }

  static bool ThrowsArg(Action action)
  {
    try { action(); T.Is(false, "neplatný vstup nespadl"); return false; }
    catch (ArgumentException) { T.Ok++; return true; }
  }
}
