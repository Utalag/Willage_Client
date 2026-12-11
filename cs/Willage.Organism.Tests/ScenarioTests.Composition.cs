using Willage.Organism.Activities;
using Willage.Organism.Decision;
using Willage.Organism.Needs;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

/// <summary>
/// Integrační test KEYFIX.01: reálné moduly potreby a vnimani se skládají dohromady
/// s rozhodováním, bez StubPerception. Dřív oba vlastnily klíč last_update_tick
/// a sestavení padalo na DuplicateOwnedValue.
/// </summary>
public static partial class ScenarioTests
{
    static void RealPerceptionComposition()
    {
        T.Section("KEYFIX.01: reálné potreby + vnimani + rozhodovani + cinnosti v jedné fasádě");
        T.Is(PerceptionModule.LastUpdateTickKey == "last_update_tick_vnimani"
            && PotrebyModule.LastUpdateTickKey == "last_update_tick"
            && PerceptionModule.LastUpdateTickKey != PotrebyModule.LastUpdateTickKey,
            "klíč vnímání je last_update_tick_vnimani, klíč potřeb zůstává last_update_tick");
        var sink = new BufferedDecisionLogSink(ScenarioLogCapacity);
        var attrs = ReferenceCreatures.WolfAttributesModule();
        var needs = new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0);
        var perception = ReferenceCreatures.WolfPerceptionModule();
        var decision = new DecisionModule(needs, perception, entityId: "vlk-1", logSink: sink);
        OrganismFacade? facade = null;
        try
        {
            facade = OrganismFacade.Compose(new IOrganismModule[]
            {
                ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAnatomyModule(), attrs, needs,
                perception, decision, new ActivitiesModule(decision),
            });
        }
        catch (ComposeException e)
        {
            T.Is(false, $"sestavení reálných modulů nesmí padnout: {e.Error} ({e.Message})");
        }
        if (facade is null) return;
        T.Is(facade.Modules.OwnerOf("last_update_tick") == ModuleIds.Needs
            && facade.Modules.OwnerOf("last_update_tick_vnimani") == ModuleIds.Perception,
            "oba klíče posledního tiku mají každý jediného vlastníka");
        T.Is(facade.Find<IPerception>() is not null && facade.Find<IDecision>() is not null
            && facade.Find<IActivities>() is not null,
            "ve fasádě jsou reálné vnímání, rozhodování i činnosti");
        for (long tick = 0; tick < 30; tick++)
        {
            perception.Update(tick);
            decision.Update(tick);
        }
        T.Is(perception.LastUpdateTick == 29, "reálné vnímání běží v sestavené fasádě");
        T.Is(decision.GetCurrentIntent(29)?.ActivityId == ActivityIds.Idle
            && decision.ExportState().LastDecisionTick == 20,
            "rozhodování nad reálným vnímáním běží, bez podnětů Idle v kadenci 1 s");
    }
}
