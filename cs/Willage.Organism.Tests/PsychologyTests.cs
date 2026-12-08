using Willage.Organism;
using Willage.Organism.Attributes;
using Willage.Organism.Identity;
using Willage.Organism.Psychology;

namespace Willage.Organism.Tests;

/// <summary>Testy modulů M10: `povaha_rysy` (rysy), `emoce_nalada` (emoce, nálada, stres) a `presvedceni`.</summary>
public static class PsychologyTests
{
  const double Tol = 1e-9;
  const int GameHourTicks = ModuleCadence.TicksPerGameHour;   // 600 tiků

  static SpeciesPersonality DeerPersonality() => new(new Dictionary<string, double>
  {
    [PersonalityTraitCatalog.Fearfulness] = 70,
    [PersonalityTraitCatalog.Courage] = 30,
    [PersonalityTraitCatalog.Sociability] = 60,
  }, "placha");

  static SpeciesEmotions CalmSpecies(
      double emotionDecay = 20, double moodRate = 0.5, double stressRate = 1.0,
      double stressFromMood = 1.0, double stressFromFear = 0.5,
      IEnumerable<EmotionCategory>? emotions = null, IEnumerable<MoodFactorProfile>? factors = null) =>
    new(emotions, factors, emotionDecay, moodRate, stressRate, stressFromMood, stressFromFear);

  static SpeciesEmotions DeerEmotions() => CalmSpecies(emotions: new[] { EmotionCategory.Fear, EmotionCategory.Joy, EmotionCategory.Calmness, EmotionCategory.Surprise });

  public static void Run()
  {
    Validation();
    PersonalityEffective();
    Emotions();
    Mood();
    StressAndMoodType();
    Conviction();
    ComposeAndDefinition();
  }

  static void Validation()
  {
    T.Section("M10 platnost vstupů");
    T.Is(ThrowsArg(() => new SpeciesPersonality(new Dictionary<string, double> { ["Bazlivost"] = 10 })), "neplatný rys v definici");
    T.Is(ThrowsArg(() => new SpeciesPersonality(new Dictionary<string, double> { ["fearfulness"] = 101 })), "skóre rysu nad 100");
    T.Is(ThrowsArg(() => new SpeciesPersonality(new Dictionary<string, double> { ["fearfulness"] = -1 })), "skóre rysu pod 0");
    T.Is(ThrowsArg(() => new SpeciesPersonality(new Dictionary<string, double> { ["fearfulness"] = double.NaN })), "skóre rysu není číslo");
    T.Is(ThrowsArg(() => new SpeciesPersonality(new[] { new KeyValuePair<string, double>("fearfulness", 10), new KeyValuePair<string, double>("fearfulness", 20) })), "rys dvakrát");
    T.Is(ThrowsArg(() => new SpeciesPersonality(Array.Empty<KeyValuePair<string, double>>(), "Plachá")), "neplatný štítek temperamentu");
    T.Is(SpeciesPersonality.Empty.Traits.Count == 0 && SpeciesPersonality.Empty.Temperament is null, "prázdná definice povahy");
    T.Is(ThrowsArg(() => new PersonalityGenes(new Dictionary<string, double> { ["fearfulness"] = 101 })), "korekce genetiky nad 100");
    T.Is(ThrowsArg(() => new PersonalityGenes(new Dictionary<string, double> { ["Fearfulness"] = 5 })), "neplatný rys v genetice");
    T.Is(PersonalityGenes.Empty.InnateDeltas.Count == 0, "prázdný slot genetiky");

    var personality = new PersonalityModule(DeerPersonality());
    T.Is(ThrowsArg(() => personality.GetInnate("neznamy")), "druh nezná rys");
    T.Is(ThrowsArg(() => personality.GetEffective("Bazlivost")), "neplatný rys v dotazu");
    T.Is(ThrowsArg(() => personality.AddAcquired(0, "neznamy", 5)), "získaná změna neznámého rysu");
    T.Is(ThrowsArg(() => personality.AddAcquired(0, "fearfulness", 101)), "získaná změna nad 100");
    T.Is(ThrowsArg(() => personality.SetTemperament("Plachá")), "neplatný štítek jedince");

    T.Is(ThrowsArg(() => new SpeciesEmotions(emotions: new[] { EmotionCategory.Fear, EmotionCategory.Fear })), "kategorie emoce dvakrát");
    T.Is(ThrowsArg(() => new SpeciesEmotions(emotions: new[] { (EmotionCategory)99 })), "neznámá kategorie emoce");
    T.Is(ThrowsArg(() => new SpeciesEmotions(emotionIntensityDecayPerGameHour: -1)), "záporný úbytek emoce");
    T.Is(ThrowsArg(() => new SpeciesEmotions(moodRatePerGameHour: double.NaN)), "náladová konstanta není číslo");
    T.Is(ThrowsArg(() => new SpeciesEmotions(stressFromFear: 2)), "podíl strachu nad 1");
    T.Is(ThrowsArg(() => new MoodFactorProfile("Hlad", 1, 1)), "neplatný faktor");
    T.Is(ThrowsArg(() => new MoodFactorProfile("hunger", -1, 1)), "záporná váha faktoru");
    T.Is(ThrowsArg(() => new MoodFactorProfile("hunger", 1, -1)), "záporná citlivost");
    T.Is(ThrowsArg(() => new SpeciesEmotions(factors: new[] { new MoodFactorProfile("hunger", 1, 1), new MoodFactorProfile("hunger", 2, 1) })), "faktor dvakrát");
    T.Is(SpeciesEmotions.Default.Emotions.Count == 8 && SpeciesEmotions.Default.FactorProfiles.Count == MoodFactorCatalog.All.Count, "výchozí definice: osm kategorií a katalog faktorů");
    T.Is(SpeciesEmotions.Default.UsesEmotion(EmotionCategory.Fear) && !DeerEmotions().UsesEmotion(EmotionCategory.Anger), "profil emocí druhu");

    var emotions = new EmotionsModule(DeerEmotions());
    T.Is(ThrowsArg(() => emotions.AddEmotion(0, EmotionCategory.Anger, 50, 1, "konflikt")), "druh emoci nesimuluje");
    T.Is(ThrowsArg(() => emotions.AddEmotion(0, EmotionCategory.Fear, 101, 1, "vlk")), "síla emoce nad 100");
    T.Is(ThrowsArg(() => emotions.AddEmotion(0, EmotionCategory.Fear, 50, 0, "vlk")), "nulová doba trvání");
    T.Is(ThrowsArg(() => emotions.AddEmotion(0, EmotionCategory.Fear, 50, 1, "Vlk")), "neplatný spouštěč");
    T.Is(ThrowsArg(() => emotions.AddEmotion(0, EmotionCategory.Fear, 50, 1, "vlk", "Vlk")), "neplatný původce");
    T.Is(ThrowsArg(() => emotions.AddEmotion(0, EmotionCategory.Joy, 50, 1, "jidlo", emotionId: EmotionCatalog.Grief)), "emoce z katalogu patří do jiné kategorie");
    T.Is(ThrowsArg(() => emotions.SetMoodFactor(0, "neznamy_faktor", 10)), "faktor mimo profil druhu");
    T.Is(ThrowsArg(() => emotions.SetMoodFactor(0, MoodFactorCatalog.Hunger, 101)), "vliv faktoru nad 100");
    T.Is(ThrowsArg(() => emotions.RemoveMoodFactor(0, "Hlad")), "neplatný faktor při odstranění");
    emotions.Update(100);
    T.Is(ThrowsArg(() => emotions.Update(50)), "tik nesmí běžet zpět v čase");

    T.Is(ThrowsArg(() => new SpeciesConviction(101)), "výchozí přesvědčení nad 100");
    T.Is(ThrowsArg(() => new ConvictionModule(SpeciesConviction.Default).Shift(0, double.NaN)), "změna přesvědčení není číslo");
    var conviction = new ConvictionModule(SpeciesConviction.Default, 10);
    T.Is(ThrowsArg(() => conviction.Shift(5, 1)), "tik přesvědčení nesmí běžet zpět");
    var inactive = new ConvictionModule(new SpeciesConviction(0, isActive: false));
    T.Is(ThrowsInvalid(() => inactive.Shift(0, 10)), "neaktivní přesvědčení nelze měnit");
    T.Is(inactive.Value == 0 && inactive.Band == ConvictionBand.Neutral, "neaktivní přesvědčení drží výchozí hodnotu");
    T.Is(ThrowsArg(() => new ConvictionModule(new SpeciesConviction(0, isActive: false), 0, 30)), "neaktivní přesvědčení nepřijme počáteční hodnotu");
  }

  static void PersonalityEffective()
  {
    T.Section("M10 rysy: Effective = clamp(Innate + Acquired)");
    var species = DeerPersonality();
    var plain = new PersonalityModule(species);
    T.Is(Math.Abs(plain.GetInnate(PersonalityTraitCatalog.Fearfulness) - 70) < Tol, "vrozený rys bez genetiky = definice druhu");
    T.Is(Math.Abs(plain.GetEffective(PersonalityTraitCatalog.Fearfulness) - 70) < Tol, "výsledný rys bez získané části");
    T.Is(plain.Temperament == "placha", "štítek temperamentu druhu");
    T.Is(plain.TraitIds.Count == 3 && plain.TraitIds.Contains(PersonalityTraitCatalog.Courage), "rysy druhu");

    var genes = new PersonalityGenes(new Dictionary<string, double>
    {
      [PersonalityTraitCatalog.Fearfulness] = 10,
      [PersonalityTraitCatalog.Courage] = -50,
      [PersonalityTraitCatalog.Curiosity] = 40,
    });
    var module = new PersonalityModule(species, genes);
    T.Is(Math.Abs(module.GetInnate(PersonalityTraitCatalog.Fearfulness) - 80) < Tol, "genetika posune vrozený rys");
    T.Is(Math.Abs(module.GetInnate(PersonalityTraitCatalog.Courage)) < Tol, "vrozený rys se ořízne na 0");
    T.Is(Math.Abs(module.GetInnate(PersonalityTraitCatalog.Curiosity) - 40) < Tol, "rys jen z genetiky");
    T.Is(module.TraitIds.Count == 4, "rysy z definice i genetiky");

    module.AddAcquired(0, PersonalityTraitCatalog.Fearfulness, -15, "attack");
    module.AddAcquired(1, PersonalityTraitCatalog.Fearfulness, -5);
    module.AddAcquired(2, PersonalityTraitCatalog.Sociability, 60);
    T.Is(Math.Abs(module.GetAcquired(PersonalityTraitCatalog.Fearfulness) + 20) < Tol, "získaná část je součet změn");
    T.Is(Math.Abs(module.GetEffective(PersonalityTraitCatalog.Fearfulness) - 60) < Tol, "výsledný rys 80 − 20");
    T.Is(Math.Abs(module.GetAcquired(PersonalityTraitCatalog.Sociability) - 60) < Tol, "získaná část se neořezává");
    T.Is(Math.Abs(module.GetEffective(PersonalityTraitCatalog.Sociability) - 100) < Tol, "výsledný rys se ořízne na 100");
    T.Is(module.Acquired.Count == 3 && module.Acquired[0].SourceKind == "attack", "evidence získaných změn");
    T.Is(Math.Abs(PersonalityRules.GetEffective(30, -90)) < Tol && Math.Abs(PersonalityRules.GetEffective(70, 60) - 100) < Tol, "vzorec ořezu");

    module.SetTemperament("klidna");
    T.Is(module.Temperament == "klidna", "štítek jedince přebije druh");
    module.SetTemperament(null);
    T.Is(module.Temperament is null, "bez štítku");
  }

  static void Emotions()
  {
    T.Section("M10 emoce: vznik z události, sčítání, úbytek");
    var module = new EmotionsModule(DeerEmotions());
    var first = module.AddEmotion(0, EmotionCategory.Fear, 60, 2, "predator_detected", "vlk-1");
    T.Is(module.Emotions.Count == 1 && Math.Abs(first.Intensity - 60) < Tol, "nová emoce");
    var merged = module.AddEmotion(0, EmotionCategory.Fear, 30, 1, "predator_attack", "vlk-1");
    T.Is(module.Emotions.Count == 1 && Math.Abs(merged.Intensity - 90) < Tol, "stejná emoce vůči stejnému původci se sčítá");
    T.Is(Math.Abs(merged.DurationGameHours - 2) < Tol && merged.Trigger == "predator_attack", "trvání se prodlužuje na maximum, spouštěč je poslední");
    module.AddEmotion(2, EmotionCategory.Fear, 40, 1, "predator_detected", "vlk-2");
    module.AddEmotion(3, EmotionCategory.Surprise, 50, 1, "nezname_prostredi", emotionId: EmotionCatalog.Curiosity);
    T.Is(module.Emotions.Count == 3, "jiný původce a jiná emoce jsou zvlášť");

    // úbytek: síla 20 bodů za herní hodinu, trvání ubývá 1:1
    var calm = new EmotionsModule(CalmSpecies(emotionDecay: 20, emotions: new[] { EmotionCategory.Fear, EmotionCategory.Joy }));
    calm.AddEmotion(0, EmotionCategory.Fear, 60, 2, "vlk");
    calm.AddEmotion(0, EmotionCategory.Joy, 10, 5, "jidlo");
    calm.Update(GameHourTicks);
    T.Is(calm.Emotions.Count == 1 && Math.Abs(calm.Emotions[0].Intensity - 40) < Tol, "síla emoce klesá s časem");
    T.Is(Math.Abs(calm.Emotions[0].DurationGameHours - 1) < Tol, "trvání emoce klesá s časem");
    calm.Update(2 * GameHourTicks);
    T.Is(calm.Emotions.Count == 0, "emoce zmizí, jakmile doběhne trvání");

    var fading = new EmotionsModule(CalmSpecies(emotionDecay: 20, emotions: new[] { EmotionCategory.Fear }));
    fading.AddEmotion(0, EmotionCategory.Fear, 10, 5, "vlk");
    fading.Update(GameHourTicks);
    T.Is(fading.Emotions.Count == 0, "emoce zmizí, jakmile síla klesne na nulu");

    var capped = new EmotionsModule(CalmSpecies(emotions: new[] { EmotionCategory.Fear }));
    capped.AddEmotion(0, EmotionCategory.Fear, 80, 1, "vlk");
    var strong = capped.AddEmotion(1, EmotionCategory.Fear, 80, 1, "vlk");
    T.Is(Math.Abs(strong.Intensity - 100) < Tol, "součet síly se ořízne na 100");
  }

  static void Mood()
  {
    T.Section("M10 nálada: faktory, cílová nálada, dynamika");
    var module = new EmotionsModule(SpeciesEmotions.Default);
    T.Is(Math.Abs(module.GetMoodTarget()) < Tol, "bez faktorů je cílová nálada 0");

    // ilustrace z docs M10 (stejné váhy): jídlo +80, práce +65, únava −45, počasí +35, přátelé +75, nízký status −40
    module.SetMoodFactor(0, MoodFactorCatalog.Food, 80);
    module.SetMoodFactor(0, MoodFactorCatalog.Workload, 65);
    module.SetMoodFactor(0, MoodFactorCatalog.Fatigue, -45);
    module.SetMoodFactor(0, MoodFactorCatalog.Weather, 35);
    module.SetMoodFactor(0, MoodFactorCatalog.Friendship, 75);
    module.SetMoodFactor(0, MoodFactorCatalog.Status, -40);
    T.Is(Math.Abs(module.GetMoodTarget() - 170.0 / 6.0) < Tol, "vážený průměr se stejnými váhami");
    T.Is(module.MoodFactors.Count == 6 && module.MoodFactors.All(f => f.Trend == MoodTrend.Improving || f.Trend == MoodTrend.Worsening), "trend faktoru");
    T.Is(module.MoodFactors.Single(f => f.FactorId == MoodFactorCatalog.Fatigue).Trend == MoodTrend.Worsening, "zhoršující se faktor");
    module.SetMoodFactor(1, MoodFactorCatalog.Food, 20);
    T.Is(module.MoodFactors.Single(f => f.FactorId == MoodFactorCatalog.Food).Trend == MoodTrend.Worsening, "trend po změně");
    T.Is(module.RemoveMoodFactor(2, MoodFactorCatalog.Status) && !module.RemoveMoodFactor(3, MoodFactorCatalog.Status), "odstranění faktoru");
    T.Is(module.MoodFactors.Count == 5 && Math.Abs(module.GetMoodTarget() - 150.0 / 5.0) < Tol, "cílová nálada bez odebraného faktoru");

    // váhy a citlivosti: hlad má váhu 3, přátelství 1
    var weighted = new EmotionsModule(CalmSpecies(factors: new[]
    {
      new MoodFactorProfile(MoodFactorCatalog.Hunger, 3, 1),
      new MoodFactorProfile(MoodFactorCatalog.Friendship, 1, 1),
      new MoodFactorProfile(MoodFactorCatalog.Weather, 5, 0),
    }));
    weighted.SetMoodFactor(0, MoodFactorCatalog.Hunger, -60);
    weighted.SetMoodFactor(0, MoodFactorCatalog.Friendship, 40);
    weighted.SetMoodFactor(0, MoodFactorCatalog.Weather, 100);
    T.Is(Math.Abs(weighted.GetMoodTarget() + 35) < Tol, "váha a citlivost vstupují do průměru");

    // dynamika: M = M_t + (M_target − M_t)·(1 − e^{−k·Δt})
    var dynamic = new EmotionsModule(CalmSpecies(moodRate: 0.5, emotions: Array.Empty<EmotionCategory>(), factors: new[] { new MoodFactorProfile(MoodFactorCatalog.Food, 1, 1) }));
    dynamic.SetMoodFactor(0, MoodFactorCatalog.Food, 80);
    dynamic.Update(2 * GameHourTicks);
    T.Is(Math.Abs(dynamic.Happiness - 80.0 * (1 - Math.Exp(-1.0))) < Tol, "exponenciální přiblížení k cíli");

    var big = new EmotionsModule(CalmSpecies(moodRate: 0.5, emotions: Array.Empty<EmotionCategory>(), factors: new[] { new MoodFactorProfile(MoodFactorCatalog.Food, 1, 1) }));
    var small = new EmotionsModule(CalmSpecies(moodRate: 0.5, emotions: Array.Empty<EmotionCategory>(), factors: new[] { new MoodFactorProfile(MoodFactorCatalog.Food, 1, 1) }));
    foreach (var m in new[] { big, small }) m.SetMoodFactor(0, MoodFactorCatalog.Food, 80);
    big.Update(4 * GameHourTicks);
    for (var i = 1; i <= 40; i++) small.Update(i * (4 * GameHourTicks / 40));
    T.Is(Math.Abs(big.Happiness - small.Happiness) < 1e-9 && big.LastUpdateTick == small.LastUpdateTick, "jeden velký krok = mnoho malých");
  }

  static void StressAndMoodType()
  {
    T.Section("M10 stres a dopočítaný štítek nálady");
    var module = new EmotionsModule(CalmSpecies(emotionDecay: 0, moodRate: 0.5, stressRate: 1.0, stressFromMood: 1.0, stressFromFear: 0.5,
      emotions: new[] { EmotionCategory.Fear }, factors: new[] { new MoodFactorProfile(MoodFactorCatalog.Safety, 1, 1) }));
    module.SetMoodFactor(0, MoodFactorCatalog.Safety, -60);
    module.AddEmotion(0, EmotionCategory.Fear, 60, 1000, "vlk");
    module.Update(100 * GameHourTicks);
    T.Is(Math.Abs(module.Happiness + 60) < 1e-6, "nálada dojde k zápornému cíli");
    T.Is(Math.Abs(module.Stress - 90) < 1e-6, "stres = záporná nálada + polovina síly strachu");
    T.Is(module.MoodType == MoodType.Stressed, "vysoký stres má přednost před štítkem nálady");

    // strach vyprchá (úbytek 20 bodů za herní hodinu) a stres klesne na složku ze záporné nálady
    var fading = new EmotionsModule(CalmSpecies(emotionDecay: 20, moodRate: 0.5, stressRate: 1.0, stressFromMood: 1.0, stressFromFear: 0.5,
      emotions: new[] { EmotionCategory.Fear }, factors: new[] { new MoodFactorProfile(MoodFactorCatalog.Safety, 1, 1) }));
    fading.SetMoodFactor(0, MoodFactorCatalog.Safety, -60);
    fading.AddEmotion(0, EmotionCategory.Fear, 60, 1, "vlk");
    fading.Update(100 * GameHourTicks);
    T.Is(fading.Emotions.Count == 0 && Math.Abs(fading.Stress - 60) < 1e-6, "po vyprchání strachu zůstane stres ze záporné nálady");
    T.Is(fading.MoodType == MoodType.Tense, "štítek podle prahu stresu");

    T.Is(MoodRules.GetMoodType(0, 0) == MoodType.Neutral, "neutrální");
    T.Is(MoodRules.GetMoodType(10, 0) == MoodType.Calm, "klidný");
    T.Is(MoodRules.GetMoodType(30, 0) == MoodType.Happy, "šťastný");
    T.Is(MoodRules.GetMoodType(70, 0) == MoodType.Excited, "nadšený");
    T.Is(MoodRules.GetMoodType(-15, 0) == MoodType.Apathetic, "apatický");
    T.Is(MoodRules.GetMoodType(-30, 0) == MoodType.Sad, "smutný");
    T.Is(MoodRules.GetMoodType(-70, 0) == MoodType.Depressed, "depresivní");
    T.Is(MoodRules.GetMoodType(0, 55) == MoodType.Tense, "napjatý");
    T.Is(MoodRules.GetMoodType(0, 85) == MoodType.Stressed, "ve stresu");
    T.Is(Math.Abs(MoodRules.GetStressTarget(SpeciesEmotions.Default, 40, 0)) < Tol, "kladná nálada bez strachu stres nezvyšuje");
    T.Is(Math.Abs(MoodRules.GetStressTarget(SpeciesEmotions.Default, 40, 100) - 50) < Tol, "strach zvyšuje stres i při kladné náladě");
  }

  static void Conviction()
  {
    T.Section("M10 přesvědčení a pásma");
    var module = new ConvictionModule(SpeciesConviction.Default);
    T.Is(module.Value == 0 && module.Band == ConvictionBand.Neutral, "výchozí přesvědčení zvěře je 0");
    T.Is(ConvictionModule.GetBand(-100) == ConvictionBand.LawfulEvil && ConvictionModule.GetBand(-61) == ConvictionBand.LawfulEvil, "zákonně zlý");
    T.Is(ConvictionModule.GetBand(-60) == ConvictionBand.ChaoticEvil && ConvictionModule.GetBand(-21) == ConvictionBand.ChaoticEvil, "zmateně zlý");
    T.Is(ConvictionModule.GetBand(-20) == ConvictionBand.Neutral && ConvictionModule.GetBand(20) == ConvictionBand.Neutral, "neutrální");
    T.Is(ConvictionModule.GetBand(21) == ConvictionBand.ChaoticGood && ConvictionModule.GetBand(60) == ConvictionBand.ChaoticGood, "zmateně dobrý");
    T.Is(ConvictionModule.GetBand(61) == ConvictionBand.LawfulGood && ConvictionModule.GetBand(100) == ConvictionBand.LawfulGood, "zákonně dobrý");

    module.Shift(5, 30);
    T.Is(module.Value == 30 && module.Band == ConvictionBand.ChaoticGood && module.LastUpdateTick == 5, "posun přesvědčení");
    module.Shift(6, 90);
    T.Is(module.Value == 100 && module.Band == ConvictionBand.LawfulGood, "posun se ořízne na 100");
    module.SetValue(7, -150);
    T.Is(module.Value == -100 && module.Band == ConvictionBand.LawfulEvil, "nastavení se ořízne na −100");
    T.Is(new ConvictionModule(SpeciesConviction.Default, 0, 40).Value == 40, "počáteční hodnota jedince");
  }

  static void ComposeAndDefinition()
  {
    T.Section("M10 psychika ve fasádě a definici druhu");
    T.Is(PersonalityModule.DefaultCadence.Kind == CadenceKind.Slow && EmotionsModule.DefaultCadence.Kind == CadenceKind.Seconds
      && ConvictionModule.DefaultCadence.Kind == CadenceKind.Event, "kadence modulů psychiky");

    var attributes = ReferenceCreatures.VillagerAttributes();
    var deerPersonality = DeerPersonality();
    var defaultEmotions = SpeciesEmotions.Default;
    var defaultConviction = SpeciesConviction.Default;
    var personality = new PersonalityModule(deerPersonality);
    var emotions = new EmotionsModule(defaultEmotions);
    var conviction = new ConvictionModule(defaultConviction);
    var modules = new IOrganismModule[] { ReferenceCreatures.Villager(), attributes, personality, emotions, conviction };
    var facade = OrganismFacade.Compose(modules);
    T.Is(facade.Has(ModuleIds.Personality) && facade.Has(ModuleIds.Emotions) && facade.Has(ModuleIds.Conviction), "entita má moduly psychiky");
    T.Is(ReferenceEquals(facade.Find<IPersonality>(), personality) && ReferenceEquals(facade.Find<IEmotions>(), emotions) && ReferenceEquals(facade.Find<IConviction>(), conviction), "fasáda najde moduly");
    T.Is(facade.Modules.OwnerOf(PersonalityModule.AcquiredKey) == ModuleIds.Personality, "vlastník získaných rysů");
    T.Is(facade.Modules.OwnerOf(EmotionsModule.MoodStateKey) == ModuleIds.Emotions, "vlastník nálady");
    T.Is(facade.Modules.OwnerOf(ConvictionModule.ConvictionKey) == ModuleIds.Conviction, "vlastník přesvědčení");
    T.Is(personality.RequiredDependencies.Count == 0 && personality.OptionalDependencies.Contains(ModuleIds.Perception), "deklarované závislosti");
    T.Is(PersonalityModule.Descriptor.Id == personality.Id && EmotionsModule.Descriptor.Cadence == emotions.Cadence
      && ConvictionModule.Descriptor.OwnedValues.SequenceEqual(conviction.OwnedValues), "Descriptor odpovídá modulu");

    var declarations = ReferenceCreatures.IdentityAndAttributes(AttributeSet.Humanoid)
      .Concat(new[] { PersonalityModule.Descriptor, EmotionsModule.Descriptor, ConvictionModule.Descriptor }).ToArray();
    var definition = OrganismDefinition.Load("clovek", ReferenceCreatures.Human, ReferenceCreatures.HumanAttributes, declarations,
      personality: deerPersonality, emotions: defaultEmotions, conviction: defaultConviction);
    T.Is(definition.Personality is not null && definition.Emotions is not null && definition.Conviction is not null, "druh má psychiku");
    T.Is(ReferenceEquals(definition.Compose(modules).Find<IPersonality>(), personality), "jedinec se složí podle druhu");

    var declaredOnly = OrganismDefinition.Load("clovek", ReferenceCreatures.Human, ReferenceCreatures.HumanAttributes, declarations);
    T.Is(declaredOnly.Personality is null && declaredOnly.Emotions is null && declaredOnly.Conviction is null, "druh bez dat psychiky");
    T.Throws(() => declaredOnly.Compose(modules), ComposeError.InvalidModule, "deklarace psychiky bez dat druhu");
    T.Throws(() => OrganismDefinition.Load("clovek", ReferenceCreatures.Human, ReferenceCreatures.HumanAttributes,
      ReferenceCreatures.IdentityAndAttributes(AttributeSet.Humanoid), personality: DeerPersonality()),
      ComposeError.InvalidModule, "data psychiky bez deklarace");
    T.Throws(() => definition.Compose(new IOrganismModule[]
    {
      ReferenceCreatures.Villager(), attributes, new PersonalityModule(SpeciesPersonality.Empty), emotions, conviction,
    }), ComposeError.SpeciesMismatch, "povaha jedince nepatří k druhu");

    var withoutPsychology = OrganismDefinition.Load("clovek", ReferenceCreatures.Human, ReferenceCreatures.HumanAttributes,
      ReferenceCreatures.IdentityAndAttributes(AttributeSet.Humanoid));
    T.Throws(() => withoutPsychology.Compose(modules), ComposeError.InvalidModule, "jedinec má psychiku, druh ne");
  }

  static bool ThrowsArg(Action action)
  {
    try { action(); T.Is(false, "neplatný vstup nespadl"); return false; }
    catch (ArgumentException) { T.Ok++; return true; }
  }

  static bool ThrowsInvalid(Action action)
  {
    try { action(); T.Is(false, "neplatná operace nespadla"); return false; }
    catch (InvalidOperationException) { T.Ok++; return true; }
  }
}
