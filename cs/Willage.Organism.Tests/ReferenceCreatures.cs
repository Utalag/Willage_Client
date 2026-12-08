using Willage.Organism.Anatomy;
using Willage.Organism.Attributes;
using Willage.Organism.Identity;
using Willage.Organism.Needs;
using Willage.Organism.Memory;
using Willage.Organism.Movement;
using Willage.Organism.Nutrition;
using Willage.Organism.Perception;
using Willage.Organism.Preferences;
using Willage.Organism.Schedule;

namespace Willage.Organism.Tests;

/// <summary>
/// <b>Pracovní testovací data</b> referenčních tvorů (laň, zajíc, vlk, vesničan, skřet).
/// Identita z M01; anatomie a atributy z M02 docs (905221b); potřeby a výživa z M03 zadání — nejsou to závazné herní hodnoty.
/// </summary>
public static class ReferenceCreatures
{
  /// <summary>Referenční časy 0→100 u člověka (hodiny); jen testovací data.</summary>
  public static ReferenceNeedRates ReferenceRates { get; } = new(48, 24);

  public static readonly MovementMode[] AllMovementModes =
  {
    MovementMode.Sneak, MovementMode.Walk, MovementMode.Trot, MovementMode.Run, MovementMode.Sprint, MovementMode.Crawl,
  };

  static readonly IReadOnlyList<double> LevelThresholds = new[] { 10.0, 30.0, 50.0, 70.0, 90.0, 100.0 };

  /// <summary>Jelen evropský (laň je jeho samice, instance).</summary>
  public static SpeciesIdentity Deer { get; } = new("jelen evropský", new[] { "lovna_zver" }, DangerLevel.Low, 3833, SpeciesRarity.Common, 2);
  /// <summary>Zajíc polní.</summary>
  public static SpeciesIdentity Hare { get; } = new("zajíc polní", new[] { "lovna_zver", "samotar" }, DangerLevel.VeryLow, 913, SpeciesRarity.Common, 2);
  /// <summary>Vlk obecný.</summary>
  public static SpeciesIdentity Wolf { get; } = new("vlk obecný", new[] { "dravec", "hrozba" }, DangerLevel.High, 2008, SpeciesRarity.Rare, 3);
  /// <summary>Člověk (vesničan je instance, role pro pozdější modul).</summary>
  public static SpeciesIdentity Human { get; } = new("člověk", new[] { "humanoid" }, DangerLevel.Low, 26645, SpeciesRarity.Common, 3);
  /// <summary>Skřet (herní návrh bez zdroje).</summary>
  public static SpeciesIdentity Goblin { get; } = new("skřet", new[] { "humanoid", "hrozba" }, DangerLevel.Medium, 10950, SpeciesRarity.Uncommon, 3);

  public static SpeciesAnatomy DeerAnatomy { get; } = new(1.1, 1.4, massKgMin: 63, massKgMax: 240);
  public static SpeciesAnatomy HareAnatomy { get; } = new(0.35, 0.5, massKgMin: 2, massKgMax: 5);
  public static SpeciesAnatomy WolfAnatomy { get; } = new(0.8, 1.1, massKgMin: 12, massKgMax: 80);
  public static SpeciesAnatomy HumanAnatomy { get; } = new(1.75, 0.5);
  public static SpeciesAnatomy GoblinAnatomy { get; } = new(1.25, 0.4);

  public static SpeciesAttributes DeerAttributes { get; } = new(AttributeSet.Animal, Animal(14, 15, 12, 1), endurance: 13);
  public static SpeciesAttributes HareAttributes { get; } = new(AttributeSet.Animal, Animal(3, 17, 6, 1));
  public static SpeciesAttributes WolfAttributes { get; } = new(AttributeSet.Animal, Animal(12, 15, 10, 1), endurance: 18);
  public static SpeciesAttributes HumanAttributes { get; } = new(AttributeSet.Humanoid, Humanoid(11, 11, 11, 12, 10, 10));
  public static SpeciesAttributes GoblinAttributes { get; } = new(AttributeSet.Humanoid, Humanoid(9, 11, 8, 4, 3, 3));

  public static SpeciesNeeds HumanNeeds { get; } = BuildNeeds(1, 1, nightMult: 1, withSocial: false);
  public static SpeciesNeeds GoblinNeeds { get; } = BuildNeeds(1, 1, nightMult: 1, withSocial: false);
  public static SpeciesNeeds DeerNeeds { get; } = BuildNeeds(0.5, 1, nightMult: 0, withSocial: true);
  public static SpeciesNeeds HareNeeds { get; } = BuildNeeds(1.0 / 3.0, 1, nightMult: 0, withSocial: false);
  public static SpeciesNeeds WolfNeeds { get; } = BuildNeeds(2, 1, nightMult: 0, withSocial: true);

  public static SpeciesNutrition HumanNutrition { get; } = new(DietType.Omnivore, 13150, 2500, 6000);
  public static SpeciesNutrition GoblinNutrition { get; } = new(DietType.Omnivore, 11400, 2200, 5000);
  /// <summary>Celková denní voda odsouhlasena Janem 2026-12-06 (laň 12 000 ml).</summary>
  public static SpeciesNutrition DeerNutrition { get; } = new(DietType.Herbivore, 27000, 12000, 4500);
  /// <summary>Celková denní voda odsouhlasena Janem 2026-12-06 (zajíc 1 000 ml).</summary>
  public static SpeciesNutrition HareNutrition { get; } = new(DietType.Herbivore, 3200, 1000, 800);
  /// <summary>Celková denní voda odsouhlasena Janem 2026-12-06 (vlk 2 400 ml).</summary>
  public static SpeciesNutrition WolfNutrition { get; } = new(DietType.Carnivore, 16300, 2400, 27600);

  static SpeciesPerception CommonPerception(
      double visionAngleDeg, double visionRangeM, double hearingIn, double smellIn, double soundOut, double smellOut,
      double visibilityBase, double passiveAwareness, IEnumerable<PerceptionListRule>? white = null, IEnumerable<PerceptionListRule>? black = null) =>
    new(visionAngleDeg, visionRangeM, hearingIn, smellIn, soundOut, smellOut, visibilityBase, passiveAwareness, 20,
        30, 70, 50, 20, 100, 5, 2, 1, 0, white, black);

  public static SpeciesPerception DeerPerception { get; } = CommonPerception(310, 40, 15, 40, 6, 10, 1.0, 25,
    white: new[] { new PerceptionListRule("jelen_evropsky") },
    black: new[] { new PerceptionListRule("vlk_obecny"), new PerceptionListRule("dravec") });

  public static SpeciesPerception HarePerception { get; } = CommonPerception(340, 35, 20, 18, 2, 3, 0.3, 45,
    black: new[] { new PerceptionListRule("vlk_obecny"), new PerceptionListRule("dravec") });

  public static SpeciesPerception WolfPerception { get; } = CommonPerception(250, 150, 25, 120, 3, 10, 0.8, 30);

  public static SpeciesPerception HumanPerception { get; } = CommonPerception(200, 125, 8, 3, 8, 8, 1.0, 15,
    white: new[] { new PerceptionListRule("clovek") },
    black: new[] { new PerceptionListRule("vlk_obecny"), new PerceptionListRule("dravec") });

  public static SpeciesPerception GoblinPerception { get; } = CommonPerception(200, 100, 10, 4, 6, 9, 0.9, 12);

  /// <summary>Pracovní rozvrhy pěti tvorů (okna bdělosti jsou návrh, ne rozhodnutá data).</summary>
  public static SpeciesSchedule DeerSchedule { get; } = new(ActivityPeriod.Crepuscular);
  public static SpeciesSchedule HareSchedule { get; } = new(ActivityPeriod.Nocturnal);
  public static SpeciesSchedule WolfSchedule { get; } = new(ActivityPeriod.Nocturnal);
  public static SpeciesSchedule HumanSchedule { get; } = new(ActivityPeriod.Diurnal);
  public static SpeciesSchedule GoblinSchedule { get; } = new(ActivityPeriod.Cathemeral);

  /// <summary>Pracovní preference člověka: oblíbené jídlo, úkryt, spánek a vyměšování.</summary>
  public static SpeciesPreferences HumanPreferences { get; } = new(
    entries: new[]
    {
      new PreferenceEntry("jidlo_jablko", PreferenceDomainCatalog.Food, 40, 1.0, PreferenceSource.Innate, targetId: "jablko"),
      new PreferenceEntry("cinnost_pastva", PreferenceDomainCatalog.Activity, 20, 1.0, PreferenceSource.Innate, targetId: "pastva"),
    },
    shelter: new ShelterPreference("staj", cover: 0.8, view: 0.4, escape: 0.6, group: true),
    sleep: new SleepPreferences(6, 9, continuous: true, noiseSensitivity: 0.6, lightSensitivity: 0.5, group: true),
    elimination: new EliminationPreferences("trava", preferredCover: 0.6, preferredDistanceFromHomeM: 15, scentMarking: false));

  /// <summary>Pracovní preference vlka: maso.</summary>
  public static SpeciesPreferences WolfPreferences { get; } = new(
    entries: new[]
    {
      new PreferenceEntry("jidlo_maso", PreferenceDomainCatalog.Food, 60, 1.0, PreferenceSource.Innate, targetId: "srnec"),
    },
    shelter: new ShelterPreference("jeskyne", cover: 0.9, view: 0.3, escape: 0.7, group: true),
    sleep: new SleepPreferences(4, 8, continuous: false, noiseSensitivity: 0.4, lightSensitivity: 0.3, group: true),
    elimination: new EliminationPreferences("trava", preferredDistanceFromHomeM: 30, scentMarking: true));

  /// <summary>Pracovní preference laně: býložravec s úkrytem na louce.</summary>
  public static SpeciesPreferences DeerPreferences { get; } = new(
    entries: new[]
    {
      new PreferenceEntry("jidlo_trava", PreferenceDomainCatalog.Food, 30, 1.0, PreferenceSource.Innate, targetId: "trava"),
    },
    shelter: new ShelterPreference("louka", cover: 0.2, view: 0.9, escape: 0.9, group: true),
    sleep: new SleepPreferences(2, 5, continuous: false, noiseSensitivity: 0.8, lightSensitivity: 0.4, group: true),
    elimination: new EliminationPreferences("trava", preferredDistanceFromHomeM: 20));

  /// <summary>Pracovní paměť člověka (čísla kapacit a zapomínání jsou návrh, ne rozhodnutá data).</summary>
  public static SpeciesMemory HumanMemory { get; } = new(shortTermCapacity: 8, longTermCapacity: 24);

  /// <summary>Pracovní paměť vlka (menší kapacita než u člověka).</summary>
  public static SpeciesMemory WolfMemory { get; } = new(shortTermCapacity: 6, longTermCapacity: 16);

  /// <summary>Pracovní paměť laně.</summary>
  public static SpeciesMemory DeerMemory { get; } = new(shortTermCapacity: 6, longTermCapacity: 12);

  public static SpeciesMovement DeerMovement { get; } = new("zver", 12, 0.6, 1.4, 6.0, 1.55, 2.2, 0.5, AllMovementModes);
  public static SpeciesMovement HareMovement { get; } = new("zver", 13, 0.5, 0.8, 8.4, 1.43, 2.25, 0.5, AllMovementModes);
  public static SpeciesMovement WolfMovement { get; } = new("zver", 15, 0.6, 1.4, 6.5, 1.6, 1.7, 0.5, AllMovementModes);
  public static SpeciesMovement HumanMovement { get; } = new("humanoid", 11, 0.6, 1.4, 2.7, 1.7, 1.45, 0.5, AllMovementModes);
  public static SpeciesMovement GoblinMovement { get; } = new("humanoid", 9, 0.6, 1.3, 2.5, 1.7, 1.4, 0.5, AllMovementModes);

  /// <summary>Minimální atributy zvířete pro obecné testy (ne konkrétní druh).</summary>
  public static SpeciesAttributes MinimalAnimalAttributes { get; } = new(AttributeSet.Animal, Animal(10, 10, 10, 10));

  public static IdentityModule Hind() => new(Deer, "", Sex.Female, 1825);
  public static AnatomyModule HindAnatomy() => new(DeerAnatomy, 1.1, 1.4, 120);
  public static AttributesModule HindAttributes() => new(DeerAttributes, Animal(14, 15, 12, 1));
  public static PotrebyModule HindNeeds() => new(DeerNeeds, HindAttributes(), 0);
  public static VyzivaModule HindNutrition() => new(DeerNutrition, HindNeeds());
  public static MovementModule HindMovement() => new(DeerMovement, Hind(), HindAnatomy(), HindNeeds(), HindAttributes());

  public static IdentityModule Hare1() => new(Hare, "", Sex.Male, 365);
  public static AnatomyModule HareAnatomyModule() => new(HareAnatomy, 0.35, 0.5, 4.0);
  public static AttributesModule HareAttributesModule() => new(HareAttributes, Animal(3, 17, 6, 1));
  public static PotrebyModule HareNeedsModule() => new(HareNeeds, HareAttributesModule(), 0);
  public static VyzivaModule HareNutritionModule() => new(HareNutrition, HareNeedsModule());
  public static MovementModule HareMovementModule() => new(HareMovement, Hare1(), HareAnatomyModule(), HareNeedsModule(), HareAttributesModule());

  public static IdentityModule Wolf1() => new(Wolf, "", Sex.Female, 1460);
  public static AnatomyModule WolfAnatomyModule() => new(WolfAnatomy, 0.8, 1.1, 30);
  public static AttributesModule WolfAttributesModule() => new(WolfAttributes, Animal(12, 15, 10, 1));
  public static PotrebyModule WolfNeedsModule() => new(WolfNeeds, WolfAttributesModule(), 0);
  public static VyzivaModule WolfNutritionModule() => new(WolfNutrition, WolfNeedsModule());
  public static MovementModule WolfMovementModule() => new(WolfMovement, Wolf1(), WolfAnatomyModule(), WolfNeedsModule(), WolfAttributesModule());

  public static IdentityModule Villager() => new(Human, "Tomáš", Sex.Male, 10950);
  public static AnatomyModule VillagerAnatomy() => new(HumanAnatomy, 1.75, 0.5, 81);
  public static AttributesModule VillagerAttributes() => new(HumanAttributes, Humanoid(11, 11, 11, 12, 10, 10));
  public static PotrebyModule VillagerNeeds() => new(HumanNeeds, VillagerAttributes(), 0);
  public static VyzivaModule VillagerNutrition() => new(HumanNutrition, VillagerNeeds());
  public static MovementModule VillagerMovement() => new(HumanMovement, Villager(), VillagerAnatomy(), VillagerNeeds(), VillagerAttributes());

  public static IdentityModule Grak() => new(Goblin, "Grak", Sex.Male, 5475);
  public static AnatomyModule GrakAnatomy() => new(GoblinAnatomy, 1.25, 0.4, 70);
  public static AttributesModule GrakAttributes() => new(GoblinAttributes, Humanoid(9, 11, 8, 4, 3, 3));
  public static PotrebyModule GrakNeeds() => new(GoblinNeeds, GrakAttributes(), 0);
  public static VyzivaModule GrakNutrition() => new(GoblinNutrition, GrakNeeds());
  public static MovementModule GrakMovement() => new(GoblinMovement, Grak(), GrakAnatomy(), GrakNeeds(), GrakAttributes());

  public static PerceptionModule HindPerception() => new(DeerPerception, Hind(), "jelen_evropsky", 0);
  public static PerceptionModule HarePerceptionModule() => new(HarePerception, Hare1(), "zajic_polni", 0);
  public static PerceptionModule WolfPerceptionModule() => new(WolfPerception, Wolf1(), "vlk_obecny", 0);
  public static PerceptionModule VillagerPerception() => new(HumanPerception, Villager(), "clovek", 0);
  public static PerceptionModule GrakPerception() => new(GoblinPerception, Grak(), "skret", 0);

  public static AttributesModule MinimalAttributesModule() => new(MinimalAnimalAttributes, Animal(10, 10, 10, 10));

  public static ModuleDescriptor[] IdentityAndAttributes(AttributeSet set) => new[]
  {
    IdentityModule.Descriptor,
    AttributesModule.DescriptorFor(set),
  };

  public static ModuleDescriptor[] WithAnatomy(AttributeSet set) => new[]
  {
    IdentityModule.Descriptor,
    AttributesModule.DescriptorFor(set),
    AnatomyModule.Descriptor,
  };

  public static ModuleDescriptor[] WithNeeds(SpeciesNeeds needs, AttributeSet set) => new[]
  {
    IdentityModule.Descriptor,
    AttributesModule.DescriptorFor(set),
    PotrebyModule.DescriptorFor(needs),
  };

  public static ModuleDescriptor[] WithNeedsAndNutrition(SpeciesNeeds needs, AttributeSet set) => new[]
  {
    IdentityModule.Descriptor,
    AttributesModule.DescriptorFor(set),
    PotrebyModule.DescriptorFor(needs),
    VyzivaModule.Descriptor,
  };

  public static ModuleDescriptor[] FullCreature(SpeciesNeeds needs, AttributeSet set) => WithAnatomy(set)
    .Concat(new[] { PotrebyModule.DescriptorFor(needs), VyzivaModule.Descriptor }).ToArray();

  public static ModuleDescriptor[] WithPerception(AttributeSet set) => WithAnatomy(set)
    .Concat(new[] { PerceptionModule.Descriptor }).ToArray();

  public static ModuleDescriptor[] FullCreatureWithMovement(SpeciesNeeds needs, AttributeSet set) => FullCreature(needs, set)
    .Append(MovementModule.Descriptor).ToArray();

  static SpeciesNeeds BuildNeeds(double hungerMult, double thirstMult, double nightMult, bool withSocial)
  {
    var profile = new List<NeedProfileEntry>
    {
      new(NeedId.Hunger, 1, 1, true),
      new(NeedId.Thirst, 1, 1, true),
      new(NeedId.Fatigue, 1, 1, true),
      new(NeedId.Safety, 1, 1, true),
    };
    if (withSocial) profile.Add(new NeedProfileEntry(NeedId.SocialContact, 1, 1, true));
    return new SpeciesNeeds(profile, ReferenceRates, hungerMult, thirstMult, FatigueRates.DefaultD3(),
      nightWakeRate: 0.5, nightWakeFatigueMult: nightMult, fullSleepBaseHours: 8, restEffectFactor: 0.5,
      sprintSecondsPerPoint: 2, sprintRecoverySeconds: 120, LevelThresholds, LevelThresholds);
  }

  internal static IReadOnlyDictionary<AttributeId, int> Animal(int str, int dex, int tou, int intel) => new Dictionary<AttributeId, int>
  {
    [AttributeId.Strength] = str,
    [AttributeId.Dexterity] = dex,
    [AttributeId.Toughness] = tou,
    [AttributeId.Intelligence] = intel,
  };

  internal static IReadOnlyDictionary<AttributeId, int> Humanoid(int str, int dex, int tou, int intel, int cha, int app) => new Dictionary<AttributeId, int>
  {
    [AttributeId.Strength] = str,
    [AttributeId.Dexterity] = dex,
    [AttributeId.Toughness] = tou,
    [AttributeId.Intelligence] = intel,
    [AttributeId.Charisma] = cha,
    [AttributeId.Appearance] = app,
  };
}
