using Willage.Organism;
using Willage.Organism.Attributes;
using Willage.Organism.Decision;
using Willage.Organism.Identity;
using Willage.Organism.Movement;
using Willage.Organism.Needs;
using Willage.Organism.Nutrition;
using Willage.Organism.Preferences;
using Willage.Organism.Schedule;

namespace Willage.Organism.Tests;

/// <summary>Testy modulu M07 `preference`: vrstvy druh / genetika / zkušenost, přednost biologie, návyky a domovské místo.</summary>
public static class PreferencesTests
{
  const double Tol = 1e-9;

  static PotrebyModule Needs(double hunger = 0, IAttributes? attributes = null)
    => new(ReferenceCreatures.HumanNeeds, attributes ?? ReferenceCreatures.VillagerAttributes(), 0, hunger);

  static VyzivaModule Nutrition(IPotreby needs) => new(ReferenceCreatures.HumanNutrition, needs);

  public static void Run()
  {
    EntryValidation();
    Layers();
    ContextFiltering();
    BiologyPrecedence();
    HungerOverridesTaste();
    ActivityWeight();
    HabitsAndHomeSite();
    DecisionReadsPreferences();
    ComposeAndDefinition();
  }

  static void EntryValidation()
  {
    T.Section("M07 položka preference");
    var entry = new PreferenceEntry("jidlo_jablko", PreferenceDomainCatalog.Food, 40, 1.0, PreferenceSource.Innate, targetId: "jablko");
    T.Is(entry.PreferenceValue == 40 && entry.Weight == 1 && entry.Source == PreferenceSource.Innate, "vrozená položka");
    T.Is(ThrowsArg(() => new PreferenceEntry("Jablko", PreferenceDomainCatalog.Food, 10)), "neplatné id");
    T.Is(ThrowsArg(() => new PreferenceEntry("jidlo", "Potrava", 10)), "neplatná doména");
    T.Is(ThrowsArg(() => new PreferenceEntry("jidlo", PreferenceDomainCatalog.Food, 101)), "hodnota nad 100");
    T.Is(ThrowsArg(() => new PreferenceEntry("jidlo", PreferenceDomainCatalog.Food, -101)), "hodnota pod −100");
    T.Is(ThrowsArg(() => new PreferenceEntry("jidlo", PreferenceDomainCatalog.Food, 10, weight: -1)), "záporná váha");
    T.Is(ThrowsArg(() => new PreferenceEntry("jidlo", PreferenceDomainCatalog.Food, 10, confidence: 2)), "síla naučení nad 1");
    T.Is(ThrowsArg(() => new PreferenceEntry("jidlo", PreferenceDomainCatalog.Food, 10, targetId: "Jablko")), "neplatný cíl");
    T.Is(ThrowsArg(() => new SpeciesPreferences(new[] { new PreferenceEntry("x", PreferenceDomainCatalog.Food, 10, source: PreferenceSource.Acquired) })), "druh nesmí mít získanou položku");
    T.Is(ThrowsArg(() => new GeneticPreferences(new[] { entry })), "genetika nesmí mít vrozenou položku");
    T.Is(ThrowsArg(() => new SpeciesPreferences(toxicityLimit: 2)), "limit toxicity nad 1");
    T.Is(ThrowsArg(() => new ShelterPreference("Staj")), "neplatný typ úkrytu");
    T.Is(ThrowsArg(() => new SleepPreferences(10, 4)), "horní mez menší než dolní");
    T.Is(ThrowsArg(() => new EliminationPreferences("Trava")), "neplatný podklad");
    T.Is(ThrowsArg(() => new FoodCandidate("Jablko", FoodKind.Plant)), "neplatné id jídla");
    T.Is(ThrowsArg(() => new FoodCandidate("jablko", FoodKind.Plant, toxicity: 2)), "toxicita nad 1");
    T.Is(ThrowsArg(() => new HomeSite("Nora", 0, 0, "nora")), "neplatné id místa");
  }

  static void Layers()
  {
    T.Section("M07 vrstvy druh / genetika / zkušenost");
    var species = new SpeciesPreferences(new[]
    {
      new PreferenceEntry("jidlo_jablko", PreferenceDomainCatalog.Food, 40, 1.0, PreferenceSource.Innate, targetId: "jablko"),
    });
    var module = new PreferenceModule(species);
    T.Is(Math.Abs(module.GetPreferenceValue(PreferenceDomainCatalog.Food, "jablko") - 40) < Tol, "vrozená hodnota");
    T.Is(module.GetPreferenceValue(PreferenceDomainCatalog.Food, "hruska") == 0, "neznámé jídlo nemá preferenci");

    var genetics = new GeneticPreferences(new[]
    {
      new PreferenceEntry("jidlo_jablko", PreferenceDomainCatalog.Food, 10, 1.0, PreferenceSource.Genetic, targetId: "jablko"),
    });
    var withGenetics = new PreferenceModule(species, genetics);
    T.Is(Math.Abs(withGenetics.GetPreferenceValue(PreferenceDomainCatalog.Food, "jablko") - 50) < Tol, "vrstvy se sčítají");

    // získaná položka přepíše váhu druhu a její hodnota se násobí silou naučení
    withGenetics.Learn(new PreferenceEntry("jidlo_jablko", PreferenceDomainCatalog.Food, -100, 2.0, PreferenceSource.Acquired, targetId: "jablko", confidence: 0.5));
    var expected = (40 + 10 - 100 * 0.5) * 2.0;
    T.Is(Math.Abs(withGenetics.GetPreferenceValue(PreferenceDomainCatalog.Food, "jablko") - expected) < Tol, $"získaná přepíše váhu ({expected})");

    withGenetics.Learn(new PreferenceEntry("jidlo_jablko", PreferenceDomainCatalog.Food, -60, 2.0, PreferenceSource.Acquired, targetId: "jablko", confidence: 1.0));
    T.Is(Math.Abs(withGenetics.GetPreferenceValue(PreferenceDomainCatalog.Food, "jablko") - ((40 + 10 - 60) * 2.0)) < Tol, "stejný klíč se nahradí");
    T.Is(withGenetics.Acquired.Entries.Count == 1, "jedna získaná položka");
    T.Is(withGenetics.Acquired.Forget("jidlo_jablko"), "zapomenutí položky");
    T.Is(Math.Abs(withGenetics.GetPreferenceValue(PreferenceDomainCatalog.Food, "jablko") - 50) < Tol, "po zapomenutí zůstanou nižší vrstvy");
    T.Is(ThrowsArg(() => withGenetics.Learn(new PreferenceEntry("x", PreferenceDomainCatalog.Food, 10, source: PreferenceSource.Innate))), "učit lze jen získanou položku");
  }

  static void ContextFiltering()
  {
    T.Section("M07 kontext preference");
    var species = new SpeciesPreferences(new[]
    {
      new PreferenceEntry("jidlo_jablko", PreferenceDomainCatalog.Food, 40, 1.0, PreferenceSource.Innate, targetId: "jablko",
        context: new PreferenceContext(Schedule.DayPart.Day, HungerLevel.Hungry)),
    });
    var module = new PreferenceModule(species);
    T.Is(Math.Abs(module.GetPreferenceValue(PreferenceDomainCatalog.Food, "jablko", context: new PreferenceContext(Schedule.DayPart.Day, HungerLevel.Hungry)) - 40) < Tol, "kontext sedí");
    T.Is(module.GetPreferenceValue(PreferenceDomainCatalog.Food, "jablko", context: new PreferenceContext(Schedule.DayPart.Night, HungerLevel.Hungry)) == 0, "jiná denní doba");
    T.Is(module.GetPreferenceValue(PreferenceDomainCatalog.Food, "jablko", context: new PreferenceContext(Schedule.DayPart.Day, HungerLevel.Satiated)) == 0, "jiný hlad");
    T.Is(Math.Abs(module.GetPreferenceValue(PreferenceDomainCatalog.Food, "jablko") - 40) < Tol, "dotaz bez kontextu nechá položku platit");
    var general = new PreferenceEntry("jidlo", PreferenceDomainCatalog.Food, 10);
    T.Is(general.Matches(PreferenceDomainCatalog.Food, "cokoli", null, default), "položka bez cíle platí pro vše");
    T.Is(!general.Matches(PreferenceDomainCatalog.Shelter, "cokoli", null, default), "jiná doména neplatí");
  }

  static void BiologyPrecedence()
  {
    T.Section("M07 biologie má přednost před chutí");
    var needs = Needs();
    var module = new PreferenceModule(ReferenceCreatures.HumanPreferences, null, needs, Nutrition(needs));
    T.Is(module.EvaluateFood(new FoodCandidate("jablko", FoodKind.Plant)).Acceptable, "všežravec sní rostlinu");
    T.Is(module.EvaluateFood(new FoodCandidate("srnec", FoodKind.Meat)).Acceptable, "všežravec sní maso");
    var poison = module.EvaluateFood(new FoodCandidate("jablko", FoodKind.Plant, toxicity: 0.5));
    T.Is(!poison.Acceptable && poison.Reason == "toxicita", "oblíbené jedovaté jídlo se nebere");

    var deerNeeds = ReferenceCreatures.HindNeeds();
    var deer = new PreferenceModule(ReferenceCreatures.DeerPreferences, null, deerNeeds,
      new VyzivaModule(ReferenceCreatures.DeerNutrition, deerNeeds));
    var meat = deer.EvaluateFood(new FoodCandidate("srnec", FoodKind.Meat));
    T.Is(!meat.Acceptable && meat.Reason == "strava druhu", "býložravec maso nebere");
    T.Is(deer.EvaluateFood(new FoodCandidate("trava", FoodKind.Plant)).Acceptable, "býložravec sní trávu");
    T.Is(PreferenceModule.IsDietCompatible(DietType.Carnivore, FoodKind.Meat), "masožravec sní maso");
    T.Is(!PreferenceModule.IsDietCompatible(DietType.Carnivore, FoodKind.Plant), "masožravec nesní rostlinu");
    T.Is(!PreferenceModule.IsDietCompatible(DietType.Omnivore, FoodKind.Other), "ostatní jídlo zatím nikdo");

    var withoutNutrition = new PreferenceModule(ReferenceCreatures.DeerPreferences);
    T.Is(withoutNutrition.EvaluateFood(new FoodCandidate("srnec", FoodKind.Meat)).Acceptable, "bez modulu vyziva se strava nekontroluje");

    var score = module.EvaluateFood(new FoodCandidate("jablko", FoodKind.Plant));
    T.Is(Math.Abs(score.Score - 40) < Tol, "skóre oblíbeného jídla");
    var unknown = module.EvaluateFood(new FoodCandidate("hruska", FoodKind.Plant, knowledge: FoodKnowledge.Unknown));
    T.Is(unknown.Acceptable && Math.Abs(unknown.Score) < Tol, "neznámé jídlo je neutrální");
  }

  static void HungerOverridesTaste()
  {
    T.Section("M07 hlad přebíjí chuť");
    var fed = new PreferenceModule(ReferenceCreatures.HumanPreferences, null, Needs(hunger: 10));
    var rejected = new FoodCandidate("jablko", FoodKind.Plant, knowledge: FoodKnowledge.PreviouslyRejected);
    T.Is(!fed.EvaluateFood(rejected).Acceptable, "dříve odmítnuté jídlo se nebere");
    var starving = new PreferenceModule(ReferenceCreatures.HumanPreferences, null, Needs(hunger: 95));
    var accepted = starving.EvaluateFood(rejected);
    T.Is(accepted.Acceptable, "při velkém hladu se přijme i dříve odmítnuté");
    var disliked = new PreferenceModule(ReferenceCreatures.HumanPreferences, null, Needs(hunger: 95));
    disliked.Learn(new PreferenceEntry("jidlo_jablko", PreferenceDomainCatalog.Food, -80, 1.0, PreferenceSource.Acquired, targetId: "jablko"));
    T.Is(Math.Abs(disliked.EvaluateFood(new FoodCandidate("jablko", FoodKind.Plant)).Score) < Tol, "záporná chuť se při hladu zvedne na 0");
    var poisoned = new PreferenceModule(ReferenceCreatures.HumanPreferences, null, Needs(hunger: 95));
    T.Is(!poisoned.EvaluateFood(new FoodCandidate("jablko", FoodKind.Plant, toxicity: 0.9)).Acceptable, "jed se nebere ani při hladu");
  }

  static void ActivityWeight()
  {
    T.Section("M07 váha činnosti pro rozhodování");
    var module = new PreferenceModule(ReferenceCreatures.HumanPreferences);
    T.Is(Math.Abs(module.GetActivityWeight("pastva") - 1.2) < Tol, "oblíbená činnost má vyšší váhu");
    T.Is(Math.Abs(module.GetActivityWeight(BehaviorCatalog.Drink) - 1.0) < Tol, "neutrální činnost má váhu 1");
    var strong = new PreferenceModule(new SpeciesPreferences(new[]
    {
      new PreferenceEntry("cinnost_x", PreferenceDomainCatalog.Activity, 100, 1.0, PreferenceSource.Innate, targetId: "x"),
      new PreferenceEntry("cinnost_y", PreferenceDomainCatalog.Activity, -100, 1.0, PreferenceSource.Innate, targetId: "y"),
    }));
    T.Is(Math.Abs(strong.GetActivityWeight("x") - 2.0) < Tol, "strop váhy 2");
    T.Is(Math.Abs(strong.GetActivityWeight("y")) < Tol, "podlaha váhy 0");
    T.Is(ThrowsArg(() => module.GetActivityWeight("Pastva")), "neplatné id činnosti");
  }

  static void HabitsAndHomeSite()
  {
    T.Section("M07 návyky a domovské místo");
    var module = new PreferenceModule(ReferenceCreatures.HumanPreferences);
    T.Is(module.HomeSite is null, "jedinec zatím nemá domovské místo");
    var site = new HomeSite("staj_1", 10, 20, "staj");
    module.SetHomeSite(site);
    T.Is(module.HomeSite is { } home && home.Id == "staj_1" && Math.Abs(home.X - 10) < Tol, "domovské místo nastaveno");

    var first = module.RecordHabit(HabitCatalog.Sleeping, "staj_1", 22, 6);
    T.Is(first.Repetitions == 1 && Math.Abs(first.Strength - 0.2) < Tol, "první opakování");
    var second = module.RecordHabit(HabitCatalog.Sleeping, "staj_1", 22, 6);
    T.Is(second.Repetitions == 2 && Math.Abs(second.Strength - 0.4) < Tol, "stejný návyk se posílí");
    var other = module.RecordHabit(HabitCatalog.Sleeping, "staj_1", 13, 15);
    T.Is(other.Repetitions == 1 && module.Habits.Entries.Count == 2, "jiné okno je jiný návyk");
    var strongest = module.GetHabit(HabitCatalog.Sleeping);
    T.Is(strongest is { } best && best.Repetitions == 2, "nejsilnější návyk");
    T.Is(module.GetHabit(HabitCatalog.Feeding) is null, "neznámý návyk");
    for (var i = 0; i < 10; i++) module.RecordHabit(HabitCatalog.Sleeping, "staj_1", 22, 6);
    T.Is(Math.Abs(module.GetHabit(HabitCatalog.Sleeping)!.Strength - 1.0) < Tol, "síla návyku je ořezaná na 1");
    T.Is(ThrowsArg(() => module.RecordHabit("Spánek")), "neplatný druh návyku");
    T.Is(ThrowsArg(() => module.RecordHabit(HabitCatalog.Feeding, startHour: 25)), "hodina mimo 0–24");
  }

  static void DecisionReadsPreferences()
  {
    T.Section("M07 rozhodování preference jen čte");
    var species = new SpeciesDecision(20, new[]
    {
      new ActivityDefinition(BehaviorCatalog.Eat, "", NeedId.Hunger, 1.0, MovementMode.Walk, ActivityKind.Walk, 0.3, true, 0, false,
        new ActivityEffect(EffectKind.SatisfyNeed, 4)),
      new ActivityDefinition(BehaviorCatalog.Rest, "", null, 0.8, MovementMode.Walk, ActivityKind.Rest, 0, true, 0, false,
        new ActivityEffect(EffectKind.Rest, 0.05)),
    });
    var needs = Needs(hunger: 50);
    var option = new[] { new ActionOption(BehaviorCatalog.Eat, ActivityTarget.None) };
    var plain = new RozhodovaniModule(species, needs).Evaluate(0, option)[0];
    T.Is(Math.Abs(plain.Score - 0.5) < Tol, "bez preferencí se skóre nemění");

    var liked = new SpeciesPreferences(new[]
    {
      new PreferenceEntry("cinnost_jidlo", PreferenceDomainCatalog.Activity, 50, 1.0, PreferenceSource.Innate, targetId: BehaviorCatalog.Eat),
    });
    var withPreferences = new RozhodovaniModule(species, needs, preferences: new PreferenceModule(liked, null, needs));
    T.Is(Math.Abs(withPreferences.Evaluate(0, option)[0].Score - 0.75) < Tol, "oblíbená činnost má vyšší skóre");

    var schedule = new RozvrhModule(ReferenceCreatures.HumanSchedule, needs);
    var night = new RozhodovaniModule(species, needs, schedule: schedule);
    T.Is(Math.Abs(night.Evaluate(0, option)[0].Score - 0.25) < Tol, "v noci je činnost méně lákavá");
    schedule.Update(0, 12);
    T.Is(Math.Abs(night.Evaluate(0, option)[0].Score - 0.5) < Tol, "ve dne se nic nesnižuje");
    var resting = new RozhodovaniModule(species, needs, schedule: new RozvrhModule(ReferenceCreatures.HumanSchedule, needs));
    var rest = resting.Evaluate(0, new[] { new ActionOption(BehaviorCatalog.Rest, ActivityTarget.None) })[0];
    T.Is(rest.Score > 0, "odpočinek a spánek se v noci nesnižují");
  }

  static void ComposeAndDefinition()
  {
    T.Section("M07 preference ve fasádě a definici druhu");
    var attributes = ReferenceCreatures.VillagerAttributes();
    var needs = Needs(attributes: attributes);
    var nutrition = Nutrition(needs);
    var preferences = new PreferenceModule(ReferenceCreatures.HumanPreferences, null, needs, nutrition);
    var facade = OrganismFacade.Compose(new IOrganismModule[]
    {
      ReferenceCreatures.Villager(), attributes, needs, nutrition, preferences,
    });
    T.Is(facade.Has(ModuleIds.Preferences), "entita má modul preference");
    T.Is(ReferenceEquals(facade.Find<IPreference>(), preferences), "fasáda najde preference");
    T.Is(facade.Modules.OwnerOf(PreferenceModule.HabitStateKey) == ModuleIds.Preferences, "vlastník návyků");

    T.Throws(() => OrganismFacade.Compose(new IOrganismModule[]
    {
      ReferenceCreatures.Villager(), attributes, needs, nutrition,
      new PreferenceModule(ReferenceCreatures.HumanPreferences, null, Needs(attributes: attributes)),
    }), ComposeError.ModuleMismatch, "preference s cizími potřebami");

    T.Throws(() => OrganismFacade.Compose(new IOrganismModule[]
    {
      ReferenceCreatures.Villager(), attributes, needs, nutrition,
      new PreferenceModule(ReferenceCreatures.HumanPreferences, null, needs, new VyzivaModule(ReferenceCreatures.HumanNutrition, Needs(attributes: attributes))),
    }), ComposeError.ModuleMismatch, "preference s cizí výživou");

    var modules = ReferenceCreatures.WithNeedsAndNutrition(ReferenceCreatures.HumanNeeds, AttributeSet.Humanoid)
      .Append(PreferenceModule.Descriptor).ToArray();
    var definition = OrganismDefinition.Load("clovek", ReferenceCreatures.Human, ReferenceCreatures.HumanAttributes, modules,
      needs: ReferenceCreatures.HumanNeeds, nutrition: ReferenceCreatures.HumanNutrition, preferences: ReferenceCreatures.HumanPreferences);
    T.Is(definition.Preferences is not null, "druh má preference");
    T.Throws(() => OrganismDefinition.Load("clovek", ReferenceCreatures.Human, ReferenceCreatures.HumanAttributes, modules,
      needs: ReferenceCreatures.HumanNeeds, nutrition: ReferenceCreatures.HumanNutrition), ComposeError.InvalidModule, "deklarace preferencí bez dat druhu");
    T.Throws(() => OrganismDefinition.Load("clovek", ReferenceCreatures.Human, ReferenceCreatures.HumanAttributes,
      ReferenceCreatures.WithNeedsAndNutrition(ReferenceCreatures.HumanNeeds, AttributeSet.Humanoid),
      needs: ReferenceCreatures.HumanNeeds, nutrition: ReferenceCreatures.HumanNutrition, preferences: ReferenceCreatures.HumanPreferences),
      ComposeError.InvalidModule, "data preferencí bez deklarace");
  }

  static bool ThrowsArg(Action action)
  {
    try { action(); T.Is(false, "neplatný vstup nespadl"); return false; }
    catch (ArgumentException) { T.Ok++; return true; }
  }
}
