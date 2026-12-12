using System.Diagnostics;
using Willage.Organism.Activities;
using Willage.Organism.Decision;
using Willage.Organism.Identity;
using Willage.Organism.Movement;
using Willage.Organism.Needs;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

/// <summary>
/// Jednotkové testy řezu 2 M06: katalog činností jako data konfigurace,
/// kontrakt WorldQuery, rozšíření IPotreby, pauza po honu, kapacita 16 a rezerva
/// Idle, sestavování kandidátů a přípustnost.
/// </summary>
public static class DecisionAssemblyTests
{
    public static void Run()
    {
        NeedsProfileAccess();
        WorldQueryContract();
        ActivityCatalogData();
        HuntPauseState();
        CandidateCapacity();
        AssemblyAndAdmissibility();
        IdleReserveRegression();
        MovingTargetRegression();
        NoMovementResourceRegression();
        ForcedEscapeAndSurfaceRegression();
        AssemblyAllocationsAndPerformance();
    }

    /// <summary>Profil potřeb s různou důležitostí, neaktivním Safety a bez sociálního kontaktu.</summary>
    internal static SpeciesNeeds CustomNeeds() => new(
        new[]
        {
            new NeedProfileEntry(NeedId.Hunger, 2, 1, true),
            new NeedProfileEntry(NeedId.Thirst, 0.5, 1, true),
            new NeedProfileEntry(NeedId.Fatigue, 1, 1, true),
            new NeedProfileEntry(NeedId.Safety, 3, 1, false),
        },
        ReferenceCreatures.ReferenceRates, 1, 1, FatigueRates.DefaultD3(),
        nightWakeRate: 0.5, nightWakeFatigueMult: 0, fullSleepBaseHours: 8,
        restEffectFactor: 0.5, sprintSecondsPerPoint: 2, sprintRecoverySeconds: 120,
        new[] { 10.0, 30.0, 50.0, 70.0, 90.0, 100.0 },
        new[] { 10.0, 30.0, 50.0, 70.0, 90.0, 100.0 });

    static void NeedsProfileAccess()
    {
        T.Section("M06 rez 2A: IPotreby.HasNeed a GetImportance");
        var needs = new PotrebyModule(CustomNeeds(), ReferenceCreatures.WolfAttributesModule(), 0);
        T.Is(needs.HasNeed(NeedId.Hunger) && needs.HasNeed(NeedId.Thirst) && needs.HasNeed(NeedId.Fatigue),
            "HasNeed aktivní potřeby profilu");
        T.Is(!needs.HasNeed(NeedId.Safety), "HasNeed neaktivní potřeby v profilu je false");
        T.Is(!needs.HasNeed(NeedId.SocialContact), "HasNeed potřeby mimo profil je false");
        T.Is(needs.GetImportance(NeedId.Hunger) == 2 && needs.GetImportance(NeedId.Thirst) == 0.5
            && needs.GetImportance(NeedId.Fatigue) == 1,
            "GetImportance vrací důležitost z profilu");
        T.Is(needs.GetImportance(NeedId.Safety) == 0 && needs.GetImportance(NeedId.SocialContact) == 0,
            "GetImportance neaktivní a chybějící potřeby je 0");
        T.Is(needs.GetUrgency(NeedId.Hunger) == 0 && needs.HasNeed(NeedId.Hunger),
            "nulová naléhavost aktivní potřeby se liší od chybějící potřeby");
        var before = GC.GetAllocatedBytesForCurrentThread();
        var sum = 0.0;
        for (var i = 0; i < 10_000; i++)
        {
            if (needs.HasNeed(NeedId.Hunger)) sum += needs.GetImportance(NeedId.Hunger);
            sum += needs.GetImportance(NeedId.SocialContact);
        }
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        T.Is(allocated == 0 && sum == 20_000, $"HasNeed a GetImportance nealokují ({allocated} B)");
    }

    static void WorldQueryContract()
    {
        T.Section("M06 rez 2A: kontrakt IWorldQuery a sdileny stub");
        var world = new WorldQueryStub();
        world.AddEntity("jelen-1", 30, 40, WorldEntityKind.Prey);
        world.AddResource(ResourceKind.Food, "pastvina-daleko", 100, 0);
        world.AddResource(ResourceKind.Food, "pastvina-blizko", 10, 0);
        world.AddResource(ResourceKind.Water, "potok", 0, 5, available: false);
        T.Is(world.TryGetEntity("jelen-1", out var entity)
            && entity.X == 30 && entity.Z == 40 && entity.Kind == WorldEntityKind.Prey,
            "TryGetEntity vrací polohu a druh entity");
        T.Is(!world.TryGetEntity("neexistuje", out _), "TryGetEntity neznámé entity vrací false");
        T.Is(world.TryGetNearestResource(ResourceKind.Food, 0, 0, out var food)
            && food.ResourceId == "pastvina-blizko" && food.Available,
            "TryGetNearestResource vrací nejbližší zdroj potravy");
        T.Is(world.TryGetNearestResource(ResourceKind.Water, 0, 0, out var water) && !water.Available,
            "nedostupný zdroj vody se vrátí s Available=false");
        var empty = new WorldQueryStub();
        T.Is(!empty.TryGetNearestResource(ResourceKind.Food, 0, 0, out _),
            "bez zdroje TryGetNearestResource vrací false");
        var before = GC.GetAllocatedBytesForCurrentThread();
        var hits = 0;
        for (var i = 0; i < 10_000; i++)
        {
            if (world.TryGetEntity("jelen-1", out _)) hits++;
            if (world.TryGetNearestResource(ResourceKind.Food, 0, 0, out _)) hits++;
        }
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        T.Is(allocated == 0 && hits == 20_000, $"dotazy stubu WorldQuery nealokují ({allocated} B)");
    }

    static void ActivityCatalogData()
    {
        T.Section("M06 rez 2A: katalog cinnosti jako data konfigurace");
        var hunt = ActivityCatalog.DefinitionFor(ActivityIds.Hunt);
        T.Is(hunt.Need == NeedId.Hunger && hunt.Trigger == TriggerKind.Need
            && hunt.TriggerSource == "NEED.Hunger" && hunt.WorkflowId == "WF.Hunt"
            && hunt.TargetKind == TargetKind.Entity && hunt.TargetEntityKind == WorldEntityKind.Prey
            && hunt.Resource is null,
            "definice ACT.Hunt nese potrebu, spoustec, workflow, cil a druh cile");
        var eat = ActivityCatalog.DefinitionFor(ActivityIds.Eat);
        var drink = ActivityCatalog.DefinitionFor(ActivityIds.Drink);
        T.Is(eat.Resource == ResourceKind.Food && eat.TargetKind == TargetKind.Point
            && drink.Resource == ResourceKind.Water && drink.Need == NeedId.Thirst,
            "ACT.Eat a ACT.Drink nesou druh prostredku a cil Bod");
        var rest = ActivityCatalog.DefinitionFor(ActivityIds.Rest);
        T.Is(rest.CostFatigue == 0 && rest.Need == NeedId.Fatigue,
            "ACT.Rest ma cost_fatigue 0 (rozhodnuti Jana)");
        var idle = ActivityCatalog.DefinitionFor(ActivityIds.Idle);
        T.Is(idle.Need is null && idle.Trigger == TriggerKind.Fallback && idle.TargetKind == TargetKind.None,
            "ACT.Idle je fallback bez potreby a bez cile");
        T.Is(ActivityCatalog.DefinitionFor(ActivityIds.Search).Trigger == TriggerKind.Parent
            && ActivityCatalog.DefinitionFor(ActivityIds.Pursue).Trigger == TriggerKind.Parent
            && ActivityCatalog.DefinitionFor(ActivityIds.Fight).Trigger == TriggerKind.Event
            && ActivityCatalog.DefinitionFor(ActivityIds.Feed).WorkflowId == "WF.Feed",
            "Search a Pursue maji trigger parent, Fight event, Feed definice existuje");
        var costsInRange = true;
        for (var i = 0; i < ActivityCatalog.Definitions.Count; i++)
        {
            var d = ActivityCatalog.Definitions[i];
            costsInRange &= d.CostTime is >= 0 and <= 1 && d.CostFatigue is >= 0 and <= 1
                && d.CostMaterial is >= 0 and <= 1;
        }
        T.Is(costsInRange && ActivityCatalog.Definitions.Count == 10,
            "slozky ceny vsech definic jsou normalizovane 0 az 1");
        T.Is(ActivityCatalog.IsKnown(ActivityIds.Hunt) && !ActivityCatalog.IsKnown("ACT.Neexistuje")
            && ActivityCatalog.WorkflowFor(ActivityIds.Eat) == "WF.Eat"
            && ActivityCatalog.WorkflowFor("ACT.Neexistuje") == ""
            && ActivityCatalog.StartStepFor("WF.Hunt") == "ST.Hunt.hlad",
            "mapovani cinnosti na workflow a pocatecni krok zustava");
        var badCost = false;
        try
        {
            _ = new ActivityDefinition("ACT.Test", NeedId.Hunger, TriggerKind.Need, "NEED.Hunger",
                "WF.Eat", TargetKind.Point, ResourceKind.Food, costTime: 1.5);
        }
        catch (ArgumentOutOfRangeException) { badCost = true; }
        T.Is(badCost, "slozka ceny mimo rozsah 0 az 1 se odmitne vyjimkou");
        var config = DecisionConfiguration.Default;
        T.Is(config.Activities.Count == 5
            && config.TryGetActivity(ActivityIds.Hunt, out _)
            && config.TryGetActivity(ActivityIds.Idle, out _)
            && !config.TryGetActivity(ActivityIds.Feed, out _)
            && !config.TryGetActivity(ActivityIds.Escape, out _),
            "vychozi konfigurace vybira Hunt, Eat, Drink, Rest a Idle");
        T.Is(config.CostWeightTime == 1 && config.CostWeightFatigue == 1 && config.CostWeightMaterial == 1
            && config.HalfDistanceM is >= 1 and <= 500,
            "prevodni vahy ceny a half_distance jsou data konfigurace");
        var duplicate = false;
        try { _ = new DecisionConfiguration(new[] { hunt, hunt }); }
        catch (ArgumentException) { duplicate = true; }
        T.Is(duplicate, "duplicitni cinnost v konfiguraci se odmitne");
        var badHalf = false;
        try { _ = new DecisionConfiguration(new[] { hunt }, halfDistanceM: 0); }
        catch (ArgumentOutOfRangeException) { badHalf = true; }
        T.Is(badHalf, "half_distance mimo rozsah 1 az 500 se odmitne");
    }

    static DecisionModule BuildDecision(IPotreby? needs = null)
        => new(needs ?? new PotrebyModule(ReferenceCreatures.WolfNeeds,
            ReferenceCreatures.WolfAttributesModule(), 0), entityId: "vlk-1");

    static void HuntPauseState()
    {
        T.Section("M06 rez 2A: hunt_pause_until_tick v DecisionModule");
        var decision = BuildDecision();
        T.Is(decision.ExportState().HuntPauseUntilTick == -1 && !decision.IsHuntPaused(0),
            "vychozi stav bez pauzy po honu");
        decision.SetHuntPauseUntil(6000);
        T.Is(decision.IsHuntPaused(0) && decision.IsHuntPaused(5999) && !decision.IsHuntPaused(6000)
            && !decision.IsHuntPaused(6001),
            "pauza plati, dokud je tik mensi nez hunt_pause_until_tick");
        var state = decision.ExportState();
        var restored = BuildDecision();
        restored.ImportState(state);
        T.Is(restored.ExportState().HuntPauseUntilTick == 6000 && restored.IsHuntPaused(100),
            "pauza se uklada a obnovuje pres ExportState a ImportState");
        T.Is(decision.OwnedValues.Contains(DecisionModule.HuntPauseUntilTickKey),
            "klic hunt_pause_until_tick je v OwnedValues modulu rozhodovani");
        T.Is(!decision.RequiredDependencies.Contains(ModuleIds.Activities)
            && !decision.OptionalDependencies.Contains(ModuleIds.Activities),
            "DecisionModule nezavisi na modulu cinnosti");
        var attrs = ReferenceCreatures.WolfAttributesModule();
        var needs = new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0);
        var decisionInSet = new DecisionModule(needs, entityId: "vlk-1");
        var facade = OrganismFacade.Compose(new IOrganismModule[]
        {
            ReferenceCreatures.Wolf1(), attrs, needs, decisionInSet, new ActivitiesModule(decisionInSet),
        });
        T.Is(facade.Find<IDecision>() is not null && facade.Find<IActivities>() is not null
            && facade.Get<IActivities>().OwnedValues.Count == 0,
            "slozeni realnych modulu s pauzou v rozhodovani nepadá na cyklus ani duplicitni klic");
    }

    static void CandidateCapacity()
    {
        T.Section("M06 rez 2B: kapacita kandidatu 16 a rezerva Idle pres SelectIntent");
        T.Is(DecisionTrace.MaxCandidates == 16, "DecisionTrace.MaxCandidates je 16");
        var movement = ReferenceCreatures.WolfMovementModule();
        movement.SetPosition(0, 0);
        var huntOnly = new DecisionConfiguration(new[]
        {
            ActivityCatalog.DefinitionFor(ActivityIds.Hunt),
            ActivityCatalog.DefinitionFor(ActivityIds.Idle),
        });
        // Presne 15 beznych kandidatu plus Idle: pauza po honu vyradi vsechny Hunt,
        // Idle ma vyhrazeny posledni slot a zvitezi.
        var (world15, perception15) = ManyPrey(15);
        var decision = new DecisionModule(WolfNeeds(hunger: 80), perception15, movement,
            entityId: "vlk-1", configuration: huntOnly, worldQuery: world15);
        decision.SetHuntPauseUntil(6000);
        decision.SelectIntent(0);
        var trace = decision.GetDecisionTrace(0)!.Value;
        T.Is(trace.CandidateCount == 16 && trace.DroppedCandidates == 0
            && trace.GetCandidate(15).ActivityId == ActivityIds.Idle
            && trace.GetCandidate(15).Selected
            && decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Idle,
            "15 beznych kandidatu plus Idle v poslednim slotu, vitez v trace");
        // 16 a vice sestavitelnych kandidatu: Idle nesmi zpusobit IndexOutOfRange.
        var (world20, perception20) = ManyPrey(20);
        var decision2 = new DecisionModule(WolfNeeds(hunger: 80), perception20, movement,
            entityId: "vlk-1", configuration: huntOnly, worldQuery: world20);
        decision2.SetHuntPauseUntil(6000);
        decision2.SelectIntent(0);
        var trace2 = decision2.GetDecisionTrace(0)!.Value;
        T.Is(trace2.CandidateCount == 16 && trace2.DroppedCandidates == 5
            && trace2.GetCandidate(15).ActivityId == ActivityIds.Idle
            && decision2.GetCurrentIntent(0)?.ActivityId == ActivityIds.Idle,
            "plny buffer bez pripustneho kandidata konci Idle bez IndexOutOfRange");
        // 15 pripustnych kandidatu s kladnym skore: vitez je v trace a Idle se nepridava.
        var worldClose = new WorldQueryStub();
        var perceivedClose = new PerceivedEntity[15];
        for (var i = 0; i < 15; i++)
        {
            var id = "jelen-" + i.ToString("D2");
            worldClose.AddEntity(id, i + 1, 0, WorldEntityKind.Prey);
            perceivedClose[i] = new PerceivedEntity(id, 0.9, RelationKind.Unlisted);
        }
        var cheapHunt = new DecisionConfiguration(new[]
        {
            ActivityCatalog.DefinitionFor(ActivityIds.Hunt),
            ActivityCatalog.DefinitionFor(ActivityIds.Idle),
        }, costWeightTime: 0.1, costWeightFatigue: 0.1, costWeightMaterial: 0.1);
        var decision3 = new DecisionModule(WolfNeeds(hunger: 100),
            new StubPerception { Perceived = perceivedClose }, movement,
            entityId: "vlk-1", configuration: cheapHunt, worldQuery: worldClose);
        decision3.SelectIntent(0);
        var trace3 = decision3.GetDecisionTrace(0)!.Value;
        var selectedInTrace = false;
        var idleInTrace = false;
        for (var i = 0; i < trace3.CandidateCount; i++)
        {
            selectedInTrace |= trace3.GetCandidate(i).Selected;
            idleInTrace |= trace3.GetCandidate(i).ActivityId == ActivityIds.Idle;
        }
        T.Is(trace3.CandidateCount == 15 && selectedInTrace && !idleInTrace
            && decision3.GetCurrentIntent(0)?.ActivityId == ActivityIds.Hunt,
            "15 pripustnych kandidatu s kladnym skore, vitez v trace, Idle se nepridava");
    }

    /// <summary>Stub vnímání pro testy sestavování: fáze a vnímané entity se nastavují přímo.</summary>
    sealed class StubPerception : IPerception
    {
        public PerceivedEntity[] Perceived = Array.Empty<PerceivedEntity>();
        public string Id => ModuleIds.Perception;
        public IReadOnlyCollection<string> RequiredDependencies => new[] { ModuleIds.Identity, ModuleIds.Anatomy };
        public IReadOnlyCollection<string> OptionalDependencies => Array.Empty<string>();
        public IReadOnlyCollection<string> OwnedValues => Array.Empty<string>();
        public ModuleCadence Cadence => ModuleCadence.EverySeconds(1);
        public SpeciesPerception Species => ReferenceCreatures.DeerPerception;
        public IIdentity Identity => ReferenceCreatures.Hind();
        public string SpeciesId => "vlk_obecny";
        public double Suspicion => 0;
        public AwarenessPhase AwarenessPhase => AwarenessPhase.Calm;
        public bool IsActiveSensing => false;
        public long LastUpdateTick => 0;
        public SuspicionSource? SuspicionSource => null;
        public PerceptionInputs GetEffectiveInputs() => throw new NotSupportedException();
        public PerceptionOutputs GetEffectiveOutputs(PerceptionActivity activity) => throw new NotSupportedException();
        public RelationKind GetRelation(PerceptionTargetInfo target) => RelationKind.Unlisted;
        public IReadOnlyList<PerceivedEntity> GetPerceived() => Perceived;
        public IReadOnlyList<InterestEntry> InterestList => Array.Empty<InterestEntry>();
        public void Update(long tick) { }
        public void AddSuspicion(long tick, string sourceId, SenseKind sense, double stimulusStrength, PerceptionTargetInfo? targetForRelation = null) { }
        public void SetOngoingStimulus(long tick, string sourceId, SenseKind sense, double stimulusStrength, PerceptionTargetInfo? targetForRelation = null) { }
        public void SetActiveSensing(long tick, bool active) { }
        public void AddToWhitelist(long tick, string targetId) { }
        public void AddToBlacklist(long tick, string targetId) { }
        public void RemoveFromLists(long tick, string targetId) { }
        public void SetInterest(long tick, InterestEntry entry) { }
        public void ReplacePerceived(IReadOnlyList<PerceivedEntity> perceived) => Perceived = perceived.ToArray();
    }

    static PotrebyModule WolfNeeds(double hunger = 0, double thirst = 0, double fatiguePoints = 0)
        => new(ReferenceCreatures.WolfNeeds, ReferenceCreatures.WolfAttributesModule(), 0,
            hunger: hunger, thirst: thirst, fatiguePoints: fatiguePoints);

    static IntentOption? Find(Span<IntentOption> options, int count, string activityId)
    {
        for (var i = 0; i < count; i++)
            if (options[i].Candidate.ActivityId == activityId) return options[i];
        return null;
    }

    static void AssemblyAndAdmissibility()
    {
        T.Section("M06 rez 2A: sestavovani kandidatu a pripustnost");
        var world = new WorldQueryStub();
        world.AddEntity("jelen-2", 50, 0, WorldEntityKind.Prey);
        world.AddEntity("jelen-1", 30, 0, WorldEntityKind.Prey);
        world.AddEntity("vlk-2", 10, 0, WorldEntityKind.Conspecific);
        world.AddEntity("jelen-whitelist", 5, 0, WorldEntityKind.Prey);
        world.AddResource(ResourceKind.Food, "pastvina", 10, 0);
        world.AddResource(ResourceKind.Water, "potok", 0, 10);
        var perception = new StubPerception
        {
            Perceived = new[]
            {
                new PerceivedEntity("jelen-2", 0.9, RelationKind.Unlisted),
                new PerceivedEntity("vlk-2", 0.9, RelationKind.Unlisted),
                new PerceivedEntity("jelen-1", 0.9, RelationKind.Unlisted),
                new PerceivedEntity("jelen-whitelist", 0.9, RelationKind.Safety),
                new PerceivedEntity("jelen-nula", 0, RelationKind.Unlisted),
                new PerceivedEntity("neznamy", 0.9, RelationKind.Unlisted),
            },
        };
        var movement = ReferenceCreatures.WolfMovementModule();
        movement.SetPosition(0, 0);
        var decision = new DecisionModule(WolfNeeds(hunger: 80, thirst: 50), perception, movement,
            entityId: "vlk-1", worldQuery: world);
        Span<IntentOption> buffer = new IntentOption[DecisionTrace.MaxCandidates];
        var count = decision.AssembleCandidates(0, buffer, out var dropped);
        T.Is(dropped == 0 && count == 5, $"sestaveno 5 kandidatu bez zahozeni ({count}, zahozeno {dropped})");
        T.Is(buffer[0].Candidate.ActivityId == ActivityIds.Hunt && buffer[0].Candidate.Target.Id == "jelen-1"
            && buffer[1].Candidate.ActivityId == ActivityIds.Hunt && buffer[1].Candidate.Target.Id == "jelen-2",
            "kandidati Hunt v deterministickem poradi podle id cile");
        T.Is(buffer[0].Admissible && buffer[0].Candidate.Trigger == TriggerKind.Need
            && buffer[0].Candidate.TriggerSource == "NEED.Hunger"
            && buffer[0].Candidate.Need == NeedId.Hunger
            && Math.Abs(buffer[0].Candidate.NeedStrength - 0.8) < 1e-9,
            "kandidat Hunt nese spoustec, zdroj a silu potreby");
        T.Is(Math.Abs(buffer[0].Candidate.DistanceFactor - 1 / (1 + 30.0 / 25)) < 1e-9,
            "faktor vzdalenosti ze skutecne vzdalenosti a half_distance konfigurace");
        var eat = Find(buffer, count, ActivityIds.Eat);
        var drink = Find(buffer, count, ActivityIds.Drink);
        var rest = Find(buffer, count, ActivityIds.Rest);
        T.Is(eat is { Admissible: true } && eat.Value.Candidate.Target.Equals(IntentTarget.Point(10, 0, "pastvina")),
            "kandidat Eat se zdrojem potravy a jeho id z WorldQuery");
        T.Is(drink is { Admissible: true } && drink.Value.Candidate.Target.Equals(IntentTarget.Point(0, 10, "potok")),
            "kandidat Drink se zdrojem vody a jeho id z WorldQuery");
        T.Is(rest is { Admissible: false, Rejection: RejectionReason.TriggerNotMet, Score: 0 },
            "Rest pri nulove unave vyrazen duvodem TriggerNotMet a skore 0");
        T.Is(Find(buffer, count, ActivityIds.Idle) is null,
            "Idle se nepridava, kdyz existuje pripustny kandidat");
        T.Is(world.ResourceQueries == 2, "dotaz na zdroj jen pro aktivni potreby (Eat a Drink)");

        // Pauza po honu: Hunt nepripustny s duvodem HuntPaused, ostatni kandidati zustavaji.
        decision.SetHuntPauseUntil(6000);
        count = decision.AssembleCandidates(100, buffer, out dropped);
        var huntPaused = Find(buffer, count, ActivityIds.Hunt);
        T.Is(huntPaused is { Admissible: false, Rejection: RejectionReason.HuntPaused, Score: 0 },
            "Hunt behem pauzy vyrazen duvodem HuntPaused");
        decision.SetHuntPauseUntil(-1);

        // Bez WorldQuery: Hunt nevznika, Eat a Drink vyradi MissingMeans, Idle fallback.
        var noWorld = new DecisionModule(WolfNeeds(hunger: 80, thirst: 50), perception, movement,
            entityId: "vlk-1");
        count = noWorld.AssembleCandidates(0, buffer, out dropped);
        T.Is(Find(buffer, count, ActivityIds.Hunt) is null
            && Find(buffer, count, ActivityIds.Eat) is { Admissible: false, Rejection: RejectionReason.MissingMeans }
            && Find(buffer, count, ActivityIds.Drink) is { Admissible: false, Rejection: RejectionReason.MissingMeans }
            && Find(buffer, count, ActivityIds.Idle) is { Admissible: true },
            "bez WorldQuery Hunt nevznika, Eat a Drink MissingMeans, fallback Idle");

        // Nedostupny zdroj: MissingMeans.
        var unavailableWorld = new WorldQueryStub();
        unavailableWorld.AddResource(ResourceKind.Food, "pastvina", 10, 0, available: false);
        var unavailable = new DecisionModule(WolfNeeds(hunger: 80), null, movement,
            entityId: "vlk-1", worldQuery: unavailableWorld);
        count = unavailable.AssembleCandidates(0, buffer, out dropped);
        T.Is(Find(buffer, count, ActivityIds.Eat) is { Admissible: false, Rejection: RejectionReason.MissingMeans },
            "nedostupny zdroj potravy vyrazen duvodem MissingMeans");

        // Potreba mimo profil a nulova nalehavost: TriggerNotMet, svet se nepta.
        var customNeeds = new PotrebyModule(CustomNeeds(), ReferenceCreatures.WolfAttributesModule(), 0,
            hunger: 50);
        var customConfig = new DecisionConfiguration(new[]
        {
            ActivityCatalog.DefinitionFor(ActivityIds.Eat),
            ActivityCatalog.DefinitionFor(ActivityIds.Drink),
            new ActivityDefinition("ACT.Social", NeedId.SocialContact, TriggerKind.Need,
                "NEED.SocialContact", "WF.Idle", TargetKind.None),
            ActivityCatalog.DefinitionFor(ActivityIds.Idle),
        });
        var customWorld = new WorldQueryStub();
        customWorld.AddResource(ResourceKind.Food, "pastvina", 10, 0);
        var custom = new DecisionModule(customNeeds, null, movement, entityId: "vlk-1",
            configuration: customConfig, worldQuery: customWorld);
        count = custom.AssembleCandidates(0, buffer, out dropped);
        var social = Find(buffer, count, "ACT.Social");
        var customEat = Find(buffer, count, ActivityIds.Eat);
        T.Is(social is { Admissible: false, Rejection: RejectionReason.TriggerNotMet }
            && Find(buffer, count, ActivityIds.Drink) is { Admissible: false, Rejection: RejectionReason.TriggerNotMet },
            "potreba mimo profil i nulova nalehavost vyrazuji duvodem TriggerNotMet");
        T.Is(customEat is { Admissible: true }
            && Math.Abs(customEat.Value.Candidate.NeedStrength - 0.5 * 2) < 1e-9,
            "sila kandidata je nalehavost upravena dulezitosti z profilu");
        T.Is(customWorld.ResourceQueries == 1,
            "dotaz na zdroj jen pro cinnost s aktivni potrebou");

        // Normalizace síly: důležitost 2 a naléhavost 0,8 dává 1,6, oříznuto na 1;
        // důležitost 0,5 a naléhavost 0,6 dává 0,3 beze změny.
        var strongNeeds = new PotrebyModule(CustomNeeds(), ReferenceCreatures.WolfAttributesModule(), 0,
            hunger: 80, thirst: 60);
        var strongWorld = new WorldQueryStub();
        strongWorld.AddResource(ResourceKind.Food, "pastvina", 10, 0);
        strongWorld.AddResource(ResourceKind.Water, "potok", 0, 10);
        var strong = new DecisionModule(strongNeeds, null, movement, entityId: "vlk-1",
            configuration: customConfig, worldQuery: strongWorld);
        count = strong.AssembleCandidates(0, buffer, out dropped);
        var strongEat = Find(buffer, count, ActivityIds.Eat);
        var weakDrink = Find(buffer, count, ActivityIds.Drink);
        T.Is(strongEat is { } se && se.Candidate.NeedStrength == 1
            && weakDrink is { } wd && Math.Abs(wd.Candidate.NeedStrength - 0.3) < 1e-9,
            "sila kandidata je oriznuta na 0 az 1 (1,6 -> 1; 0,3 beze zmeny)");

        // Neznama cinnost aktualniho zameru a neplatny cil odlozeneho zameru.
        var stateDecision = new DecisionModule(WolfNeeds(hunger: 80), perception, movement,
            entityId: "vlk-1", worldQuery: world);
        var state = stateDecision.ExportState() with
        {
            CurrentAction = "ACT.Neexistuje",
            CurrentTarget = IntentTarget.None,
            DeferredAction = ActivityIds.Hunt,
            DeferredTarget = IntentTarget.Entity("jelen-zmizel", 20, 0),
            DeferredScore = 0.7,
        };
        stateDecision.ImportState(state);
        count = stateDecision.AssembleCandidates(0, buffer, out dropped);
        var unknown = Find(buffer, count, "ACT.Neexistuje");
        IntentOption? deferred = null;
        for (var i = 0; i < count; i++)
            if (buffer[i].Candidate.Origin == CandidateOrigin.Deferred) deferred = buffer[i];
        T.Is(unknown is { Admissible: false, Rejection: RejectionReason.UnknownActivity, Score: 0 },
            "aktualni zamer mimo konfiguraci vyrazen duvodem UnknownActivity");
        T.Is(deferred is { Admissible: false, Rejection: RejectionReason.TargetInvalid },
            "odlozeny zamer se zmizelym cilem vyrazen duvodem TargetInvalid");

        // Limit: 20 koristi, 15 beznych kandidatu plus zahozeni, Idle se nepridava.
        var manyWorld = new WorldQueryStub();
        var manyPerceived = new PerceivedEntity[20];
        for (var i = 0; i < 20; i++)
        {
            var id = "jelen-" + i.ToString("D2");
            manyWorld.AddEntity(id, 10 + i, 0, WorldEntityKind.Prey);
            manyPerceived[i] = new PerceivedEntity(id, 0.9, RelationKind.Unlisted);
        }
        var manyPerception = new StubPerception { Perceived = manyPerceived };
        var huntOnly = new DecisionConfiguration(new[]
        {
            ActivityCatalog.DefinitionFor(ActivityIds.Hunt),
            ActivityCatalog.DefinitionFor(ActivityIds.Idle),
        });
        var many = new DecisionModule(WolfNeeds(hunger: 80), manyPerception, movement,
            entityId: "vlk-1", configuration: huntOnly, worldQuery: manyWorld);
        count = many.AssembleCandidates(0, buffer, out dropped);
        // Skóre všech Hunt je po odečtu ceny záporné, proto se přidá fallback Idle
        // do vyhrazeného slotu a Hunt prohrávají důvodem NonPositiveScore (2B).
        T.Is(count == 16 && dropped == 5
            && buffer[0].Candidate.Target.Id == "jelen-00"
            && buffer[14].Candidate.Target.Id == "jelen-14"
            && buffer[15].Candidate.ActivityId == ActivityIds.Idle && buffer[15].Selected
            && buffer[0].Rejection == RejectionReason.NonPositiveScore,
            $"limit 15 beznych kandidatu plus Idle pri nekladnem skore, zbytek zahozeni ({count} zapsano, {dropped} zahozeno)");
        // Determinismus sestaveni: dva behy davaji stejne poradi a duvody.
        Span<IntentOption> buffer2 = new IntentOption[DecisionTrace.MaxCandidates];
        var count2 = many.AssembleCandidates(0, buffer2, out var dropped2);
        var same = count == count2 && dropped == dropped2;
        for (var i = 0; i < count && same; i++)
            same = buffer[i].Candidate.ActivityId == buffer2[i].Candidate.ActivityId
                && buffer[i].Candidate.Target.Equals(buffer2[i].Candidate.Target)
                && buffer[i].Rejection == buffer2[i].Rejection;
        T.Is(same, "sestavovani je deterministicke ve dvou bezich");
    }

    static (WorldQueryStub World, StubPerception Perception) ManyPrey(int n, bool reverse = false)
    {
        var world = new WorldQueryStub();
        var perceived = new PerceivedEntity[n];
        for (var i = 0; i < n; i++)
        {
            var id = "jelen-" + i.ToString("D2");
            world.AddEntity(id, 10 + i, 0, WorldEntityKind.Prey);
            perceived[reverse ? n - 1 - i : i] = new PerceivedEntity(id, 0.9, RelationKind.Unlisted);
        }
        return (world, new StubPerception { Perceived = perceived });
    }

    static bool AnyAdmissibleExceptIdle(Span<IntentOption> options, int count)
    {
        for (var i = 0; i < count; i++)
            if (options[i].Admissible && options[i].Candidate.ActivityId != ActivityIds.Idle) return true;
        return false;
    }

    /// <summary>
    /// Regrese auditu 2A: rezerva Idle se řídí skutečným obsahem bufferu, ne příznakem
    /// nastaveným zahozeným kandidátem.
    /// </summary>
    static void IdleReserveRegression()
    {
        T.Section("M06 rez 2A: regrese rezervy Idle po zahozeni a vytlaceni");
        var movement = ReferenceCreatures.WolfMovementModule();
        movement.SetPosition(0, 0);

        // Případ ze sondy: pauza po honu, 20 kořistí, žíznivý vlk s vodou.
        var (world, perception) = ManyPrey(20);
        world.AddResource(ResourceKind.Water, "potok", 0, 10);
        var wolf = new DecisionModule(WolfNeeds(hunger: 80, thirst: 50), perception, movement,
            entityId: "vlk-1", worldQuery: world);
        wolf.SetHuntPauseUntil(6000);
        Span<IntentOption> buffer = new IntentOption[DecisionTrace.MaxCandidates];
        var count = wolf.AssembleCandidates(100, buffer, out var dropped);
        var huntPausedOnly = true;
        for (var i = 0; i < 15; i++)
            huntPausedOnly &= buffer[i].Candidate.ActivityId == ActivityIds.Hunt
                && buffer[i].Rejection == RejectionReason.HuntPaused;
        T.Is(count == 16 && huntPausedOnly && buffer[15].Candidate.ActivityId == ActivityIds.Idle
            && buffer[15].Admissible && !AnyAdmissibleExceptIdle(buffer, count),
            $"pauza po honu + 20 koristi + zizen: 15 Hunt HuntPaused a Idle v poslednim slotu ({count}, zahozeno {dropped})");
        T.Is(dropped == 8 && Find(buffer, count, ActivityIds.Drink) is null,
            $"zahozeny pripustny Drink se pocita jako zahozeni a Idle nenahrazuje ({dropped})");

        // Vytlačení posledního zapsaného kandidáta: kořist vnímaná v opačném pořadí,
        // buffer délky 3 (2 běžní kandidáti a místo pro Idle). Vytlačení probíhá jen
        // uvnitř bloku jedné činnosti.
        var huntOnly = new DecisionConfiguration(new[]
        {
            ActivityCatalog.DefinitionFor(ActivityIds.Hunt),
            ActivityCatalog.DefinitionFor(ActivityIds.Idle),
        });
        var (worldR, perceptionR) = ManyPrey(5, reverse: true);
        var displacing = new DecisionModule(WolfNeeds(hunger: 80), perceptionR, movement,
            entityId: "vlk-1", configuration: huntOnly, worldQuery: worldR);
        Span<IntentOption> small = new IntentOption[3];
        count = displacing.AssembleCandidates(0, small, out dropped);
        // Skóre Hunt je po odečtu ceny záporné, poslední slot patří fallbacku Idle (2B).
        T.Is(count == 3 && dropped == 3 && small[0].Candidate.Target.Id == "jelen-00"
            && small[1].Candidate.Target.Id == "jelen-01" && small[0].Admissible && small[1].Admissible
            && small[2].Candidate.ActivityId == ActivityIds.Idle && small[2].Selected,
            $"vytlaceni posledniho kandidata drzi poradi podle id a pocita zahozeni ({count}, {dropped})");
        displacing.SetHuntPauseUntil(6000);
        count = displacing.AssembleCandidates(100, small, out dropped);
        T.Is(count == 3 && dropped == 3 && small[2].Candidate.ActivityId == ActivityIds.Idle
            && !AnyAdmissibleExceptIdle(small, count),
            $"po vytlaceni bez pripustneho kandidata se prida Idle ({count}, {dropped})");

        // Délka bufferu 0 a 1.
        displacing.SetHuntPauseUntil(-1);
        count = displacing.AssembleCandidates(0, Span<IntentOption>.Empty, out dropped);
        T.Is(count == 0 && dropped == 6, $"buffer delky 0: nic se nezapise, vse vcetne Idle je zahozeni ({count}, {dropped})");
        Span<IntentOption> one = new IntentOption[1];
        count = displacing.AssembleCandidates(0, one, out dropped);
        T.Is(count == 1 && dropped == 5 && one[0].Candidate.ActivityId == ActivityIds.Idle && one[0].Admissible,
            $"buffer delky 1: jediny slot patri Idle, bezni kandidati jsou zahozeni ({count}, {dropped})");
    }

    /// <summary>Regrese auditu 2A: pohybující se cíl aktuálního záměru netvoří duplikát.</summary>
    static void MovingTargetRegression()
    {
        T.Section("M06 rez 2A: regrese pohybujiciho se cile aktualniho zameru");
        var movement = ReferenceCreatures.WolfMovementModule();
        movement.SetPosition(0, 0);
        var world = new WorldQueryStub();
        world.AddEntity("jelen-1", 30, 0, WorldEntityKind.Prey);
        var perception = new StubPerception
        {
            Perceived = new[] { new PerceivedEntity("jelen-1", 0.9, RelationKind.Unlisted) },
        };
        var decision = new DecisionModule(WolfNeeds(hunger: 80), perception, movement,
            entityId: "vlk-1", worldQuery: world);
        decision.ImportState(decision.ExportState() with
        {
            CurrentAction = ActivityIds.Hunt,
            CurrentTarget = IntentTarget.Entity("jelen-1", 30, 0),
        });
        world.MoveEntity("jelen-1", 40, 0);
        Span<IntentOption> buffer = new IntentOption[DecisionTrace.MaxCandidates];
        var count = decision.AssembleCandidates(0, buffer, out _);
        var hunts = 0;
        IntentOption hunt = default;
        for (var i = 0; i < count; i++)
            if (buffer[i].Candidate.ActivityId == ActivityIds.Hunt) { hunts++; hunt = buffer[i]; }
        var expected = 1 / (1 + 40.0 / 25);
        T.Is(hunts == 1 && hunt.Candidate.Target.X == 40
            && Math.Abs(hunt.Candidate.DistanceFactor - expected) < 1e-9,
            $"jelen 30 m -> 40 m: jediny kandidat Hunt s aktualnim faktorem vzdalenosti ({hunts})");

        // Cíl už není vnímaný: aktuální záměr přijde jako Current s aktuální polohou ze světa.
        perception.Perceived = Array.Empty<PerceivedEntity>();
        world.MoveEntity("jelen-1", 50, 0);
        count = decision.AssembleCandidates(0, buffer, out _);
        var current = Find(buffer, count, ActivityIds.Hunt);
        T.Is(current is { } c && c.Candidate.Origin == CandidateOrigin.Current && c.Candidate.Target.X == 50
            && Math.Abs(c.Candidate.DistanceFactor - 1 / (1 + 50.0 / 25)) < 1e-9,
            "aktualni zamer bez vnimani nese aktualni polohu cile a faktor vzdalenosti");
    }

    /// <summary>Regrese auditu 2A: bez modulu pohybu se svět na zdroj neptá od bodu (0, 0).</summary>
    static void NoMovementResourceRegression()
    {
        T.Section("M06 rez 2A: zdrojove cinnosti bez modulu pohybu");
        var world = new WorldQueryStub();
        world.AddResource(ResourceKind.Food, "pastvina", 1, 1);
        world.AddResource(ResourceKind.Water, "potok", 2, 2);
        var decision = new DecisionModule(WolfNeeds(hunger: 80, thirst: 50), null, null,
            entityId: "vlk-1", worldQuery: world);
        Span<IntentOption> buffer = new IntentOption[DecisionTrace.MaxCandidates];
        var count = decision.AssembleCandidates(0, buffer, out _);
        T.Is(Find(buffer, count, ActivityIds.Eat) is { Admissible: false, Rejection: RejectionReason.MissingMeans }
            && Find(buffer, count, ActivityIds.Drink) is { Admissible: false, Rejection: RejectionReason.MissingMeans }
            && world.ResourceQueries == 0,
            $"bez pohybu Eat a Drink vyrazeny MissingMeans a svet se nepta ({world.ResourceQueries} dotazu)");
        T.Is(Find(buffer, count, ActivityIds.Idle) is { Admissible: true },
            "bez pohybu a bez pripustneho kandidata zbyva fallback Idle");
    }

    /// <summary>
    /// Regrese auditu 2A: aktuální Escape netvoří kandidáta L3, konfigurace nejde
    /// měnit přetypováním a konfigurace se světem nejsou veřejné na třídě modulu.
    /// </summary>
    static void ForcedEscapeAndSurfaceRegression()
    {
        T.Section("M06 rez 2A: vynuceny Escape mimo L3 a verejny povrch konfigurace");
        var movement = ReferenceCreatures.WolfMovementModule();
        var world = new WorldQueryStub();
        var withEscape = new DecisionConfiguration(new[]
        {
            ActivityCatalog.DefinitionFor(ActivityIds.Escape),
            ActivityCatalog.DefinitionFor(ActivityIds.Rest),
            ActivityCatalog.DefinitionFor(ActivityIds.Idle),
        });
        Span<IntentOption> buffer = new IntentOption[DecisionTrace.MaxCandidates];
        var escaping = new DecisionModule(
            new PotrebyModule(ReferenceCreatures.WolfNeeds, ReferenceCreatures.WolfAttributesModule(), 0, safety: 80),
            null, movement, entityId: "vlk-1", configuration: withEscape, worldQuery: world);
        escaping.ImportState(escaping.ExportState() with
        {
            CurrentAction = ActivityIds.Escape,
            CurrentTarget = IntentTarget.Point(100, 0),
        });
        var count = escaping.AssembleCandidates(0, buffer, out _);
        T.Is(Find(buffer, count, ActivityIds.Escape) is null && Find(buffer, count, ActivityIds.Idle) is not null,
            "aktualni Escape s aktivni potrebou Safety netvori kandidata L3");
        var defaultConfig = new DecisionModule(WolfNeeds(hunger: 80), null, movement,
            entityId: "vlk-1", worldQuery: world);
        defaultConfig.ImportState(defaultConfig.ExportState() with
        {
            CurrentAction = ActivityIds.Escape,
            CurrentTarget = IntentTarget.Point(100, 0),
        });
        count = defaultConfig.AssembleCandidates(0, buffer, out _);
        var unknownEscape = false;
        for (var i = 0; i < count; i++)
            unknownEscape |= buffer[i].Rejection == RejectionReason.UnknownActivity;
        T.Is(Find(buffer, count, ActivityIds.Escape) is null && !unknownEscape,
            "aktualni Escape mimo konfiguraci nevznika jako UnknownActivity");

        var config = DecisionConfiguration.Default;
        T.Is(config.Activities is not ActivityDefinition[] && config.Activities.Count == 5
            && ReferenceEquals(config.Activities, config.Activities),
            "Activities je pohled jen pro cteni vytvoreny jednou, nejde pretypovat na pole");
        var before = GC.GetAllocatedBytesForCurrentThread();
        var n = 0;
        for (var i = 0; i < 10_000; i++) n += config.Activities[i % 5].ActivityId.Length;
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        T.Is(allocated == 0 && n > 0, $"cteni Activities nealokuje ({allocated} B)");
        var flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
        T.Is(typeof(DecisionModule).GetProperty("Configuration", flags) is null
            && typeof(DecisionModule).GetProperty("WorldQuery", flags) is null
            && ReferenceEquals(escaping.Configuration, withEscape) && ReferenceEquals(escaping.WorldQuery, world),
            "Configuration a WorldQuery jsou internal a testy k nim maji pristup pres InternalsVisibleTo");
    }

    static void AssemblyAllocationsAndPerformance()
    {
        T.Section("M06 rez 2A: alokace a vykon sestavovani kandidatu");
        var world = new WorldQueryStub();
        world.AddEntity("jelen-1", 30, 0, WorldEntityKind.Prey);
        world.AddResource(ResourceKind.Food, "pastvina", 10, 0);
        world.AddResource(ResourceKind.Water, "potok", 0, 10);
        var perception = new StubPerception
        {
            Perceived = new[] { new PerceivedEntity("jelen-1", 0.9, RelationKind.Unlisted) },
        };
        var movement = ReferenceCreatures.WolfMovementModule();
        var decision = new DecisionModule(WolfNeeds(hunger: 80, thirst: 50), perception, movement,
            entityId: "vlk-1", worldQuery: world);
        Span<IntentOption> buffer = new IntentOption[DecisionTrace.MaxCandidates];
        for (var i = 0; i < 1_000; i++) decision.AssembleCandidates(i, buffer, out _);
        var before = GC.GetAllocatedBytesForCurrentThread();
        var total = 0;
        for (var i = 0; i < 10_000; i++) total += decision.AssembleCandidates(i, buffer, out _);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        T.Is(allocated == 0 && total > 0, $"sestavovani a dotazy WorldQuery nealokuji ({allocated} B)");
        var entities = new DecisionModule[1000];
        for (var i = 0; i < entities.Length; i++)
            entities[i] = new DecisionModule(WolfNeeds(hunger: 80, thirst: 50), perception, movement,
                entityId: "vlk-" + i, worldQuery: world);
        for (var round = 0; round < 10; round++)
            for (var i = 0; i < entities.Length; i++) entities[i].AssembleCandidates(round, buffer, out _);
        var watch = Stopwatch.StartNew();
        const int rounds = 100;
        for (var round = 0; round < rounds; round++)
            for (var i = 0; i < entities.Length; i++) entities[i].AssembleCandidates(round, buffer, out _);
        watch.Stop();
        var msPerRound = watch.Elapsed.TotalMilliseconds / rounds;
        Console.WriteLine($"  M06 sestavovani 1 000 entit: {msPerRound:F3} ms na kolo rozhodnuti vsech entit");
        T.Is(msPerRound < 2.5, $"sestavovani 1 000 entit pod 2,5 ms ({msPerRound:F3} ms)");
    }
}
