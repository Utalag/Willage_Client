using Willage.Organism.Activities;
using Willage.Organism.Decision;
using Willage.Organism.Movement;
using Willage.Organism.Needs;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

/// <summary>
/// Regresní testy auditu řezu 4A M06 (13. 12. 2026): validace rychlosti entity ve
/// světě, strop plížení po návratu kořisti do pásma Walk (bod A), konec sprintu
/// lovu při každém ukončení a přerušení a referenční vlk s člověkem v blacklistu
/// (O4-13, bod C).
/// </summary>
public static partial class ActivitiesTests
{
    static void Audit4A()
    {
        Audit4ASpeedValidation();
        Audit4AStalkClockNotReset();
        Audit4ASprintEnds();
        Audit4AWolfThreatBlacklist();
    }

    static void Audit4ASpeedValidation()
    {
        T.Section("M06 rez 4A audit: validace WorldEntityInfo.SpeedMS");
        var info = new WorldEntityInfo("jelen-1", 1, 2, WorldEntityKind.Prey) { SpeedMS = 3.08 };
        var (id, x, z, kind) = info;
        T.Is(id == "jelen-1" && x == 1 && z == 2 && kind == WorldEntityKind.Prey && info.SpeedMS == 3.08
            && new WorldEntityInfo("a", 0, 0, WorldEntityKind.Prey).SpeedMS == 0
            && info != (info with { SpeedMS = 0 }),
            "SpeedMS: ctyrprvkova dekonstrukce zustava, vychozi 0, rovnost rychlost zahrnuje");
        T.Is(Throws<ArgumentOutOfRangeException>(() => _ = new WorldEntityInfo("a", 0, 0, WorldEntityKind.Prey) { SpeedMS = double.NaN })
            && Throws<ArgumentOutOfRangeException>(() => _ = new WorldEntityInfo("a", 0, 0, WorldEntityKind.Prey) { SpeedMS = -0.1 })
            && Throws<ArgumentOutOfRangeException>(() => _ = new WorldEntityInfo("a", 0, 0, WorldEntityKind.Prey) { SpeedMS = double.PositiveInfinity })
            && Throws<ArgumentOutOfRangeException>(() => _ = info with { SpeedMS = double.NaN }),
            "SpeedMS NaN, zaporna a nekonecna se odmitne i pres with");
    }

    static void Audit4AStalkClockNotReset()
    {
        T.Section("M06 rez 4A audit: strop plizeni se navratem koristi do pasma Walk nenuluje (bod A)");
        var rig = BuildWolf(activitiesConfiguration: HuntActivities(stalkMaxTicks: 10));
        PerceivePrey(rig, 60);
        rig.Decision.SelectIntent(0);
        rig.Activities.StepActivity(0, Terrain);
        var beforeSneak = rig.Activities.ExportState().StalkStartedTick;
        rig.World.MoveEntity("jelen-1", rig.Movement.PositionX + 40, 0);
        rig.Activities.StepActivity(1, Terrain);
        var inSneak = rig.Activities.ExportState().StalkStartedTick;
        ActivityStepResult result = default;
        long stalkInWalk = 0;
        var modeInWalk = MovementMode.Sneak;
        var tick = 2L;
        for (; tick <= 30; tick++)
        {
            rig.World.MoveEntity("jelen-1", rig.Movement.PositionX + 60, 0);
            result = rig.Activities.StepActivity(tick, Terrain);
            if (tick == 2)
            {
                stalkInWalk = rig.Activities.ExportState().StalkStartedTick;
                modeInWalk = rig.Movement.MovementMode;
            }
            if (result.Outcome != ActivityOutcome.InProgress) break;
        }
        T.Is(beforeSneak == -1 && inSneak == 1 && stalkInWalk == 1 && modeInWalk == MovementMode.Walk,
            "stalk_started_tick se nastavi az v pasmu Sneak a navrat do pasma Walk ho nenuluje");
        T.Is(result.Outcome == ActivityOutcome.Failed && tick == 11
            && HuntEvents(rig).Any(e => e.CompletionReason == CompletionReason.HuntGivenUpStalkTimeout),
            "strop plizeni bezi od prvniho vstupu do pasma Sneak i po navratu do pasma Walk (vzdani v tiku 11)");
    }

    static HuntRig Audit4AChaseRig()
    {
        var rig = BuildWolf();
        PerceivePrey(rig, 30, speedMS: 5);
        rig.Decision.SelectIntent(0);
        rig.Activities.StepActivity(0, Terrain);
        return rig;
    }

    static void Audit4ASprintEnds()
    {
        T.Section("M06 rez 4A audit: sprint lovu konci pri kazdem ukonceni a preruseni");
        var sanity = Audit4AChaseRig();
        T.Is(sanity.Decision.GetCurrentIntent(0)?.WorkflowStep == "ST.Hunt.stihani"
            && sanity.Needs.IsSprinting && sanity.Movement.MovementMode == MovementMode.Sprint,
            "nastaveni testu: stihani se zapnutym sprintem");

        var givenUp = Audit4AChaseRig();
        givenUp.Perception.Perceived = Array.Empty<PerceivedEntity>();
        var givenUpResult = givenUp.Activities.StepActivity(1, Terrain);
        T.Is(givenUpResult.Outcome == ActivityOutcome.Failed && !givenUp.Needs.IsSprinting
            && givenUp.Movement.MovementMode != MovementMode.Sprint,
            "vzdani honu sprint ukonci");

        var caught = Audit4AChaseRig();
        caught.World.MoveEntity("jelen-1", caught.Movement.PositionX + 1, 0, speedMS: 5);
        var caughtResult = caught.Activities.StepActivity(1, Terrain);
        T.Is(caughtResult.Outcome == ActivityOutcome.Caught && !caught.Needs.IsSprinting
            && caught.Movement.MovementMode != MovementMode.Sprint,
            "ulovek sprint ukonci");

        var escape = Audit4AChaseRig();
        escape.World.AddEntity("clovek-1", escape.Movement.PositionX - 5, 0, WorldEntityKind.Threat);
        escape.Perception.Perceived = new[]
        {
            new PerceivedEntity("jelen-1", 0.9, RelationKind.Unlisted),
            new PerceivedEntity("clovek-1", 0.9, RelationKind.Threat),
        };
        escape.Perception.Phase = AwarenessPhase.Detected;
        escape.Decision.NotifyEvent(1, DecisionEventKind.Detected);
        escape.Activities.StepActivity(2, Terrain);
        escape.Activities.StepActivity(3, Terrain);
        T.Is(escape.Decision.GetCurrentIntent(3)?.ActivityId == ActivityIds.Escape
            && !escape.Needs.IsSprinting && escape.Movement.MovementMode != MovementMode.Sprint,
            "preruseni lovu L1 utekem sprint lovu ukonci");

        var rest = Audit4AChaseRig();
        rest.Needs.AddFatigue(1, 60);
        rest.Decision.Update(10);
        rest.Activities.StepActivity(11, Terrain);
        rest.Activities.StepActivity(12, Terrain);
        T.Is(rest.Decision.GetCurrentIntent(12)?.ActivityId == ActivityIds.Rest
            && !rest.Needs.IsSprinting && rest.Movement.MovementMode != MovementMode.Sprint,
            "preruseni lovu L2 vynucenym Restem sprint lovu ukonci");
    }

    static void Audit4AWolfThreatBlacklist()
    {
        T.Section("M06 rez 4A audit: referencni vlk utika pred clovekem z blacklistu (O4-13)");
        var perception = ReferenceCreatures.WolfPerceptionModule();
        var human = new PerceptionTargetInfo("clovek-1", "clovek", ReferenceCreatures.Human.OrganismTags);
        var deer = new PerceptionTargetInfo("jelen-1", "jelen_evropsky", ReferenceCreatures.Deer.OrganismTags);
        var humanRelation = perception.GetRelation(human);
        var deerRelation = perception.GetRelation(deer);
        T.Is(humanRelation == RelationKind.Threat && deerRelation == RelationKind.Unlisted,
            "skutecne vnimani vlka: clovek je Threat, jelen Unlisted");
        perception.ReplacePerceived(new[]
        {
            new PerceivedEntity("jelen-1", 0.9, deerRelation),
            new PerceivedEntity("clovek-1", 0.9, humanRelation),
        });
        perception.SetOngoingStimulus(0, "clovek-1", SenseKind.Vision, 1.0, human);
        var tick = 1L;
        for (; tick <= 2000 && perception.AwarenessPhase != AwarenessPhase.Detected; tick++)
            perception.Update(tick);
        var attrs = ReferenceCreatures.WolfAttributesModule();
        var needs = new PotrebyModule(ReferenceCreatures.WolfNeeds, attrs, 0, hunger: 80);
        var movement = new MovementModule(ReferenceCreatures.WolfMovement,
            ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAnatomyModule(), needs, attrs);
        var world = new WorldQueryStub();
        world.AddEntity("jelen-1", 20, 0, WorldEntityKind.Prey);
        world.AddEntity("clovek-1", 10, 0, WorldEntityKind.Threat);
        var decision = new DecisionModule(needs, perception, movement, entityId: "vlk-1",
            configuration: ReferenceCreatures.WolfDecision, worldQuery: world);
        var check = decision.CheckLayers(tick);
        T.Is(perception.AwarenessPhase == AwarenessPhase.Detected
            && check.Layer == DecisionLayer.Layer1Escape && check.Threat.Id == "clovek-1",
            "referencni vlk (WolfDecision) pri Detected spusti L1 pred clovekem, ne pred jelenem");
    }
}
