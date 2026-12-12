using Willage.Organism.Activities;
using Willage.Organism.Decision;
using Willage.Organism.Needs;

namespace Willage.Organism.Tests;

/// <summary>
/// Jednotkové testy větve 2A řezu 2 M06: katalog činností jako data konfigurace,
/// kontrakt WorldQuery, rozšíření IPotreby, pauza po honu, kapacita 16 a rezerva
/// Idle, sestavování kandidátů a přípustnost. Testovací šev řezu 1 v 2A zůstává
/// a scénáře SCN.01 až SCN.04 se nemění.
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

    static IntentCandidate UnknownCandidate(int i) => new("ACT.Neexistuje" + i, IntentTarget.None,
        CandidateOrigin.Need, TriggerKind.Need, "NEED.Hunger", NeedId.Hunger, 0.5);

    static void CandidateCapacity()
    {
        T.Section("M06 rez 2A: kapacita kandidatu 16 a rezerva Idle");
        T.Is(DecisionTrace.MaxCandidates == 16, "DecisionTrace.MaxCandidates je 16");
        // Presne 15 beznych kandidatu plus Idle: Idle ma vyhrazeny posledni slot.
        var decision = BuildDecision();
        var fifteen = new IntentCandidate[15];
        for (var i = 0; i < fifteen.Length; i++) fifteen[i] = UnknownCandidate(i);
        decision.SetTestCandidates(fifteen);
        decision.SelectIntent(0);
        var trace = decision.GetDecisionTrace(0)!.Value;
        T.Is(trace.CandidateCount == 16 && trace.DroppedCandidates == 0
            && trace.GetCandidate(15).ActivityId == ActivityIds.Idle
            && trace.GetCandidate(15).Selected
            && decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Idle,
            "15 beznych kandidatu plus Idle v poslednim slotu, vitez v trace");
        // 16 a vice sestavitelnych kandidatu: Idle nesmi zpusobit IndexOutOfRange.
        var decision2 = BuildDecision();
        var twenty = new IntentCandidate[20];
        for (var i = 0; i < twenty.Length; i++) twenty[i] = UnknownCandidate(i);
        decision2.SetTestCandidates(twenty);
        decision2.SelectIntent(0);
        var trace2 = decision2.GetDecisionTrace(0)!.Value;
        T.Is(trace2.CandidateCount == 16
            && trace2.GetCandidate(15).ActivityId == ActivityIds.Idle
            && decision2.GetCurrentIntent(0)?.ActivityId == ActivityIds.Idle,
            "plny buffer bez pripustneho kandidata konci Idle bez IndexOutOfRange");
        // 15 pripustnych kandidatu: vitez je v trace a Idle se nepridava.
        var decision3 = BuildDecision();
        var admissible = new IntentCandidate[15];
        for (var i = 0; i < admissible.Length; i++)
            admissible[i] = new IntentCandidate(ActivityIds.Eat, IntentTarget.Point(i, 0),
                CandidateOrigin.Need, TriggerKind.Need, "NEED.Hunger", NeedId.Hunger, 0.1 * (i + 1));
        decision3.SetTestCandidates(admissible);
        decision3.SelectIntent(0);
        var trace3 = decision3.GetDecisionTrace(0)!.Value;
        var selectedInTrace = false;
        for (var i = 0; i < trace3.CandidateCount; i++) selectedInTrace |= trace3.GetCandidate(i).Selected;
        T.Is(trace3.CandidateCount == 15 && selectedInTrace
            && decision3.GetCurrentIntent(0)?.ActivityId == ActivityIds.Eat,
            "15 pripustnych kandidatu, vitez v trace, Idle se nepridava");
    }
}
