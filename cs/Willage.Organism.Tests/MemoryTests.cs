using Willage.Organism;
using Willage.Organism.Attributes;
using Willage.Organism.Identity;
using Willage.Organism.Memory;
using Willage.Organism.Movement;

namespace Willage.Organism.Tests;

/// <summary>Testy modulu M08 `pamet`: krátkodobá a dlouhodobá paměť, kapacita, zapomínání, naučené reakce a získané rysy.</summary>
public static class MemoryTests
{
  const double Tol = 1e-9;
  const int GameHourTicks = ModuleCadence.TicksPerGameHour;   // 600 tiků

  static SpeciesMemory Species(
      int shortTermCapacity = 2, int longTermCapacity = 2,
      double shortTermDecay = 20, double longTermDecay = 2,
      double strongFactor = 0.25, double threshold = 5, double promotion = 80, int perPoint = 1) =>
    new(shortTermCapacity, longTermCapacity, shortTermDecay, longTermDecay, strongFactor, threshold, promotion, perPoint);

  /// <summary>Paměť bez zapomínání: testuje tvar úložiště, ne čas.</summary>
  static SpeciesMemory NoDecay(int shortTermCapacity = 2, int longTermCapacity = 2, double promotion = 80) =>
    new(shortTermCapacity, longTermCapacity, shortTermDecayPerGameHour: 0, longTermDecayPerGameHour: 0,
      strongMemoryDecayFactor: 0.25, forgettingThreshold: 0, longTermPromotionStrength: promotion);

  static MemoryModule Module(SpeciesMemory? species = null, IAttributes? attributes = null, GeneticMemory? genetics = null, long tick = 0)
    => new(species ?? Species(), attributes ?? ReferenceCreatures.VillagerAttributes(), genetics, tick);

  static MemoryRecord Water(string placeId, double strength, long tick = 0, bool isStrong = false) =>
    new(MemoryKindCatalog.PlaceWater, tick, strength, subjectId: placeId, position: new MoveTarget(1, 2), isStrong: isStrong);

  public static void Run()
  {
    Validation();
    Capacity();
    ShortAndLongTerm();
    Overflow();
    Decay();
    Determinism();
    RecallAndPlaces();
    LearnedResponsesAndTraits();
    ComposeAndDefinition();
  }

  static void Validation()
  {
    T.Section("M08 platnost vstupů");
    T.Is(ThrowsArg(() => new MemoryRecord("Voda", 0, 10)), "neplatný druh vzpomínky");
    T.Is(ThrowsArg(() => new MemoryRecord(MemoryKindCatalog.PlaceWater, -1, 10)), "záporný tik");
    T.Is(ThrowsArg(() => new MemoryRecord(MemoryKindCatalog.PlaceWater, 0, 101)), "síla nad 100");
    T.Is(ThrowsArg(() => new MemoryRecord(MemoryKindCatalog.PlaceWater, 0, -1)), "síla pod 0");
    T.Is(ThrowsArg(() => new MemoryRecord(MemoryKindCatalog.PlaceWater, 0, double.NaN)), "síla není číslo");
    T.Is(ThrowsArg(() => new MemoryRecord(MemoryKindCatalog.PlaceWater, 0, 10, subjectId: "Rybník")), "neplatný předmět");
    T.Is(ThrowsArg(() => new MemoryRecord(MemoryKindCatalog.Attack, 0, 10, sourceEntityId: "Vlk")), "neplatný původce");
    T.Is(ThrowsArg(() => new MemoryRecord(MemoryKindCatalog.Attack, 0, 10, position: new MoveTarget(double.NaN, 0))), "neplatná poloha");
    T.Is(ThrowsArg(() => new SpeciesMemory(shortTermCapacity: 0)), "kapacita krátkodobé paměti pod 1");
    T.Is(ThrowsArg(() => new SpeciesMemory(longTermCapacity: 0)), "kapacita dlouhodobé paměti pod 1");
    T.Is(ThrowsArg(() => new SpeciesMemory(shortTermDecayPerGameHour: -1)), "záporná sazba zapomínání");
    T.Is(ThrowsArg(() => new SpeciesMemory(strongMemoryDecayFactor: 2)), "násobič silného zážitku nad 1");
    T.Is(ThrowsArg(() => new SpeciesMemory(forgettingThreshold: 101)), "práh zapomenutí nad 100");
    T.Is(ThrowsArg(() => new SpeciesMemory(longTermPromotionStrength: -1)), "záporná síla pro dlouhodobou paměť");
    T.Is(ThrowsArg(() => new SpeciesMemory(capacityPerIntelligenceBonusPoint: -1)), "záporný počet záznamů za bod");
    T.Is(ThrowsArg(() => new LearnedResponse("Vlk", "utect", 1, 5, 0)), "neplatný podnět");
    T.Is(ThrowsArg(() => new LearnedResponse("vlk", "Utect", 1, 5, 0)), "neplatná aktivita");
    T.Is(ThrowsArg(() => new LearnedResponse("vlk", "utect", 0, 5, 0)), "nula opakování");
    T.Is(ThrowsArg(() => new AcquiredTraitDelta("Bazlivost", 5, 0)), "neplatný rys");
    T.Is(ThrowsArg(() => new AcquiredTraitDelta("bazlivost", 101, 0)), "změna rysu nad 100");
    T.Is(ThrowsArg(() => new AcquiredTraitDelta("bazlivost", 5, 0, "Utok")), "neplatný druh zdroje");
    T.Is(MemoryKindCatalog.IsPlaceKind(MemoryKindCatalog.PlaceShelter) && !MemoryKindCatalog.IsPlaceKind(MemoryKindCatalog.Attack), "druhy paměti míst");
    T.Is(MemoryKindCatalog.IsValidId("vlastni_druh"), "katalog druhů je otevřený");

    var module = Module();
    T.Is(ThrowsArg(() => module.Update(-1)), "záporný tik");
    T.Is(ThrowsArg(() => module.Recall("Voda")), "dotaz na neplatný druh");
    T.Is(ThrowsArg(() => module.FindPlace(MemoryKindCatalog.Attack, "rybnik")), "paměť místa jen pro druhy míst");
    T.Is(ThrowsArg(() => module.FindPlace(MemoryKindCatalog.PlaceWater, "")), "prázdné id místa");
    T.Is(ThrowsArg(() => module.GetTraitDelta("Bazlivost")), "neplatný rys v dotazu");
    module.Update(100);
    T.Is(ThrowsArg(() => module.Update(50)), "tik nesmí běžet zpět v čase");
  }

  static void Capacity()
  {
    T.Section("M08 kapacita z druhu upravená inteligencí a genetikou");
    var species = Species(shortTermCapacity: 8, longTermCapacity: 24);
    var villager = Module(species, ReferenceCreatures.VillagerAttributes());          // inteligence 12 → bonus 0
    T.Is(villager.ShortTermCapacity == 8 && villager.LongTermCapacity == 24, "bez korekce je kapacita druhu");

    var wolf = Module(species, ReferenceCreatures.WolfAttributesModule());          // inteligence 1 → bonus −5
    T.Is(wolf.ShortTermCapacity == 3 && wolf.LongTermCapacity == 19, "nižší inteligence kapacitu sníží");

    var withGenetics = Module(species, ReferenceCreatures.VillagerAttributes(), new GeneticMemory(2));
    T.Is(withGenetics.ShortTermCapacity == 10 && withGenetics.LongTermCapacity == 26, "genetika kapacitu zvýší");

    var tiny = Module(Species(shortTermCapacity: 1, longTermCapacity: 1), ReferenceCreatures.WolfAttributesModule());
    T.Is(tiny.ShortTermCapacity == 1 && tiny.LongTermCapacity == 1, "kapacita neklesne pod 1");
    T.Is(new GeneticMemory().CapacityBonus == 0 && GeneticMemory.Empty.CapacityBonus == 0, "prázdný slot genetiky");
  }

  static void ShortAndLongTerm()
  {
    T.Section("M08 krátkodobá a dlouhodobá paměť");
    var module = Module(NoDecay());
    module.Remember(0, Water("rybnik", 40, 0));
    T.Is(module.ShortTerm.Count == 1 && module.LongTerm.Count == 0, "slabý záznam jde do krátkodobé paměti");

    module.Remember(10, Water("studna", 90, 10));
    T.Is(module.LongTerm.Count == 1 && module.LongTerm[0].SubjectId == "studna", "silný záznam jde rovnou do dlouhodobé paměti");

    module.Remember(20, Water("rybnik", 30, 20));
    T.Is(module.ShortTerm.Count == 0 && module.LongTerm.Count == 2, "opakování přesune záznam do dlouhodobé paměti");
    var promoted = module.LongTerm.First(r => r.SubjectId == "rybnik");
    T.Is(Math.Abs(promoted.Strength - 50) < Tol, "opakování záznam posílí (40 → 50)");
    T.Is(promoted.Tick == 20, "tik posledního výskytu");

    module.Remember(30, Water("rybnik", 60, 30));
    var again = module.LongTerm.First(r => r.SubjectId == "rybnik");
    T.Is(module.LongTerm.Count == 2 && Math.Abs(again.Strength - 70) < Tol, "opakování v dlouhodobé paměti posílí (50 → 70)");

    // silný zážitek se při opakování neztratí
    module.Remember(40, new MemoryRecord(MemoryKindCatalog.Attack, 40, 50, sourceEntityId: "vlk-1", isStrong: true));
    module.Remember(50, new MemoryRecord(MemoryKindCatalog.Attack, 50, 20, sourceEntityId: "vlk-1"));
    var attack = module.LongTerm.First(r => r.Kind == MemoryKindCatalog.Attack);
    T.Is(attack.IsStrong && Math.Abs(attack.Strength - 60) < Tol, "příznak silného zážitku zůstane");
    T.Is(module.LongTerm.All(r => r.SubjectId != "rybnik"), "přetečení dlouhodobé paměti vyhodí nejslabší záznam");
  }

  static void Overflow()
  {
    T.Section("M08 přetečení kapacity");
    var module = Module(NoDecay());
    module.Remember(0, Water("a", 10, 0));
    module.Remember(1, Water("b", 20, 1));
    module.Remember(2, Water("c", 30, 2));
    T.Is(module.ShortTerm.Count == 2 && module.ShortTerm[0].SubjectId == "b", "krátkodobá paměť vyhodí nejstarší záznam");

    module.Remember(3, Water("d", 90, 3));
    module.Remember(4, Water("e", 85, 4));
    module.Remember(5, Water("f", 95, 5));
    T.Is(module.LongTerm.Count == 2, "dlouhodobá paměť drží kapacitu");
    T.Is(module.LongTerm.All(r => r.SubjectId != "e"), "dlouhodobá paměť vyhodí nejslabší záznam");
  }

  static void Decay()
  {
    T.Section("M08 zapomínání");
    var module = Module(Species(shortTermDecay: 20, longTermDecay: 2, strongFactor: 0.25, threshold: 5));
    module.Remember(0, Water("rybnik", 50));
    module.Remember(0, new MemoryRecord(MemoryKindCatalog.PlaceDanger, 0, 50, subjectId: "les", isStrong: true));
    module.Remember(0, Water("studna", 90));   // dlouhodobá paměť

    module.Update(GameHourTicks);
    T.Is(Math.Abs(module.ShortTerm[0].Strength - 30) < Tol, "krátkodobý záznam ztratí 20 bodů za herní hodinu");
    T.Is(Math.Abs(module.ShortTerm[1].Strength - 45) < Tol, "silný zážitek mizí pomaleji (20 × 0,25)");
    T.Is(Math.Abs(module.LongTerm[0].Strength - 88) < Tol, "dlouhodobý záznam ztratí 2 body za herní hodinu");

    module.Update(3 * GameHourTicks);
    T.Is(module.ShortTerm.Count == 1 && module.ShortTerm[0].Kind == MemoryKindCatalog.PlaceDanger, "záznam pod prahem se zapomene");
    T.Is(Math.Abs(module.ShortTerm[0].Strength - 35) < Tol, "silný zážitek zbývá po třech hodinách");
    T.Is(Math.Abs(module.LongTerm[0].Strength - 84) < Tol, "dlouhodobý záznam po třech hodinách");

    module.Update(20 * GameHourTicks);
    T.Is(module.ShortTerm.Count == 0, "i silný zážitek časem zmizí");
    T.Is(module.LongTerm.Count == 1, "dlouhodobá vzpomínka vydrží nejdéle");
  }

  static void Determinism()
  {
    T.Section("M08 determinismus zapomínání");
    var big = Module();
    var small = Module();
    foreach (var m in new[] { big, small })
    {
      m.Remember(0, Water("rybnik", 50));
      m.Remember(0, Water("studna", 90));
      m.Remember(0, new MemoryRecord(MemoryKindCatalog.PlaceDanger, 0, 40, subjectId: "les", isStrong: true));
    }
    big.Update(3 * GameHourTicks);
    for (var i = 1; i <= 30; i++) small.Update(i * (3 * GameHourTicks / 30));
    T.Is(big.ShortTerm.Count == small.ShortTerm.Count && big.LongTerm.Count == small.LongTerm.Count, "jeden velký krok = mnoho malých (počet)");
    T.Is(big.ShortTerm.Select(r => r.Strength).SequenceEqual(small.ShortTerm.Select(r => r.Strength)), "jeden velký krok = mnoho malých (síla)");
    T.Is(big.LastUpdateTick == small.LastUpdateTick, "poslední tik");
  }

  static void RecallAndPlaces()
  {
    T.Section("M08 dotazy na vzpomínky a paměť míst");
    var module = Module(NoDecay(4, 4));
    module.Remember(0, Water("rybnik", 40, 0));
    module.Remember(1, Water("studna", 60, 1));
    module.Remember(2, new MemoryRecord(MemoryKindCatalog.Attack, 2, 70, sourceEntityId: "vlk-1"));
    module.Remember(3, new MemoryRecord(MemoryKindCatalog.Attack, 3, 90, sourceEntityId: "vlk-2"));

    T.Is(module.Recall(MemoryKindCatalog.PlaceWater).Count == 2, "dotaz podle druhu");
    T.Is(module.Recall(MemoryKindCatalog.PlaceWater, "rybnik").Count == 1, "dotaz podle předmětu");
    T.Is(module.Recall(MemoryKindCatalog.Attack, sourceEntityId: "vlk-2").Count == 1, "dotaz podle původce");
    T.Is(module.Recall(MemoryKindCatalog.Ally).Count == 0, "neznámý druh vrací prázdno");

    var strongest = module.GetStrongest(MemoryKindCatalog.Attack);
    T.Is(strongest is { } s && s.SourceEntityId == "vlk-2", "nejsilnější záznam");
    T.Is(module.GetStrongest(MemoryKindCatalog.Ally) is null, "žádný záznam nenajde");
    T.Is(module.Recall(MemoryKindCatalog.PlaceWater).All(r => r.Position is { X: 1, Z: 2 }), "paměť míst drží polohu");

    var place = module.FindPlace(MemoryKindCatalog.PlaceWater, "studna");
    T.Is(place is { } p && Math.Abs(p.Strength - 60) < Tol, "paměť místa");
    T.Is(module.FindPlace(MemoryKindCatalog.PlaceWater, "nezname") is null, "neznámé místo");
  }

  static void LearnedResponsesAndTraits()
  {
    T.Section("M08 naučené reakce a získané rysy");
    var module = Module();
    var first = module.LearnResponse(0, "vlk", "utect");
    T.Is(first.Repetitions == 1 && Math.Abs(first.Strength - 0.2) < Tol, "první opakování");
    for (var i = 1; i < 4; i++) module.LearnResponse(i, "vlk", "utect");
    T.Is(Math.Abs(module.GetLearnedResponse("vlk")!.Strength - 0.8) < Tol, "síla roste s opakováním");
    for (var i = 4; i < 8; i++) module.LearnResponse(i, "vlk", "utect");
    T.Is(Math.Abs(module.GetLearnedResponse("vlk")!.Strength - 1.0) < Tol && module.GetLearnedResponse("vlk")!.Repetitions == 8, "síla je ořezaná na 1");

    var replaced = module.LearnResponse(9, "vlk", "bojovat");
    T.Is(replaced.Repetitions == 1 && replaced.ActivityId == "bojovat" && module.LearnedResponses.Count == 1, "jiná aktivita reakci nahradí");
    T.Is(module.GetLearnedResponse("voda") is null, "neznámý podnět");
    T.Is(ThrowsArg(() => module.LearnResponse(10, "Vlk", "utect")), "neplatný podnět");

    module.AddTraitDelta(20, "bazlivost", -10, MemoryKindCatalog.Attack);
    module.AddTraitDelta(21, "bazlivost", -5);
    module.AddTraitDelta(22, "smelost", 7);
    T.Is(module.TraitDeltas.Count == 3, "získané změny rysů");
    T.Is(Math.Abs(module.GetTraitDelta("bazlivost") + 15) < Tol, "součet změn rysu");
    T.Is(Math.Abs(module.GetTraitDelta("smelost") - 7) < Tol, "jiný rys");
    T.Is(module.GetTraitDelta("neznamy") == 0, "rys bez změn");
    T.Is(ThrowsArg(() => module.AddTraitDelta(23, "bazlivost", 101)), "změna rysu nad 100");
  }

  static void ComposeAndDefinition()
  {
    T.Section("M08 pamet ve fasádě a definici druhu");
    T.Is(MemoryModule.DefaultCadence.Kind == CadenceKind.Slow && MemoryModule.DefaultCadence.IntervalTicks == ModuleCadence.SlowIntervalTicks, "kadence paměti: pomalá úroveň");

    var attributes = ReferenceCreatures.VillagerAttributes();
    var memory = new MemoryModule(ReferenceCreatures.HumanMemory, attributes);
    var modules = new IOrganismModule[] { ReferenceCreatures.Villager(), attributes, memory };
    var facade = OrganismFacade.Compose(modules);
    T.Is(facade.Has(ModuleIds.Memory), "entita má modul pamet");
    T.Is(ReferenceEquals(facade.Find<IMemory>(), memory), "fasáda najde paměť");
    T.Is(facade.Modules.OwnerOf(MemoryModule.LongTermKey) == ModuleIds.Memory, "vlastník dlouhodobé paměti");
    T.Is(facade.Modules.OwnerOf(MemoryModule.ShortTermKey) == ModuleIds.Memory, "vlastník krátkodobé paměti");
    T.Is(facade.Modules.OwnerOf(MemoryModule.LearnedResponsesKey) == ModuleIds.Memory, "vlastník naučených reakcí");
    T.Is(facade.Modules.OwnerOf(MemoryModule.TraitDeltasKey) == ModuleIds.Memory, "vlastník získaných rysů");
    T.Is(MemoryModule.Descriptor.Id == memory.Id && MemoryModule.Descriptor.Cadence == memory.Cadence
      && MemoryModule.Descriptor.RequiredDependencies.SequenceEqual(memory.RequiredDependencies)
      && MemoryModule.Descriptor.OptionalDependencies.SequenceEqual(memory.OptionalDependencies)
      && MemoryModule.Descriptor.OwnedValues.SequenceEqual(memory.OwnedValues), "Descriptor odpovídá modulu");
    T.Is(memory.RequiredDependencies.Contains(ModuleIds.Attributes) && memory.OptionalDependencies.Contains(ModuleIds.Perception), "deklarované závislosti");

    T.Throws(() => OrganismFacade.Compose(new IOrganismModule[]
    {
      ReferenceCreatures.Villager(), attributes, new MemoryModule(ReferenceCreatures.HumanMemory, ReferenceCreatures.MinimalAttributesModule()),
    }), ComposeError.ModuleMismatch, "paměť s cizími atributy");

    var declarations = ReferenceCreatures.IdentityAndAttributes(AttributeSet.Humanoid).Append(MemoryModule.Descriptor).ToArray();
    var definition = OrganismDefinition.Load("clovek", ReferenceCreatures.Human, ReferenceCreatures.HumanAttributes, declarations,
      memory: ReferenceCreatures.HumanMemory);
    T.Is(definition.Memory is not null, "druh má paměť");
    T.Is(ReferenceEquals(definition.Compose(modules).Find<IMemory>(), memory), "jedinec se složí podle druhu");

    // deklarace bez dat druhu se při načtení druhu nechá projít (jako u M06); chybu dá až sestavení jedince
    var declaredOnly = OrganismDefinition.Load("clovek", ReferenceCreatures.Human, ReferenceCreatures.HumanAttributes, declarations);
    T.Is(declaredOnly.Memory is null, "druh bez dat paměti");
    T.Throws(() => declaredOnly.Compose(modules), ComposeError.InvalidModule, "deklarace paměti bez dat druhu");
    T.Throws(() => OrganismDefinition.Load("clovek", ReferenceCreatures.Human, ReferenceCreatures.HumanAttributes,
      ReferenceCreatures.IdentityAndAttributes(AttributeSet.Humanoid), memory: ReferenceCreatures.HumanMemory),
      ComposeError.InvalidModule, "data paměti bez deklarace");

    var otherMemory = new MemoryModule(ReferenceCreatures.WolfMemory, attributes);
    T.Throws(() => definition.Compose(new IOrganismModule[] { ReferenceCreatures.Villager(), attributes, otherMemory }),
      ComposeError.SpeciesMismatch, "paměť jedince nepatří k druhu");

    var withoutMemory = OrganismDefinition.Load("clovek", ReferenceCreatures.Human, ReferenceCreatures.HumanAttributes,
      ReferenceCreatures.IdentityAndAttributes(AttributeSet.Humanoid));
    T.Throws(() => withoutMemory.Compose(modules), ComposeError.InvalidModule, "jedinec má paměť, druh ne");
  }

  static bool ThrowsArg(Action action)
  {
    try { action(); T.Is(false, "neplatný vstup nespadl"); return false; }
    catch (ArgumentException) { T.Ok++; return true; }
  }
}
