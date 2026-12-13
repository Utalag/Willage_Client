using System.Diagnostics;
using Willage.Organism.Activities;
using Willage.Organism.Decision;
using Willage.Organism.Movement;
using Willage.Organism.Needs;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

/// <summary>
/// Testy řezu 4B M06: integrace lovu dvou organismů (SCN.08 úlovek, SCN.09
/// vzdání a pauza), integrační test se skutečným vnímáním lovce, strop
/// celého přiblížení (A4-02), alokace a výkon tiku s krokem lovu.
/// Konfigurace vlka používá HalfDistanceM 100 m (rozhodnutí Jana A4-01),
/// jinak by skóre Hunt bylo na dálku záporné a vlk by lov nezvolil.
/// Hodnoty nastavení jsou pracovní, pokud nejsou rozhodnuté.
/// </summary>
public static partial class ActivitiesTests
{
    static void Slice4B()
    {
        HuntApproachCeiling();
    }

    /// <summary>
    /// A4-02: kořist odcházející v pásmu Walk rychlostí chůze lovce (1,4 m/s,
    /// pod prahem útěku 2,0 m/s) drží vzdálenost a bez stropu by hon běžel
    /// bez limitu. Pojistný strop celého přiblížení hon vzdá důvodem
    /// HuntGivenUpStalkTimeout a nasadí pauzu lovu.
    /// </summary>
    static void HuntApproachCeiling()
    {
        T.Section("M06 rez 4B: strop celeho priblizeni v pasmu Walk (A4-02)");
        T.Is(ReferenceCreatures.WolfDecision.HalfDistanceM == 100,
            "WolfDecision ma HalfDistanceM 100 m podle rozhodnuti A4-01");
        T.Is(Throws<ArgumentOutOfRangeException>(() => new ActivitiesConfiguration(
                new[] { ActivityIds.Hunt }, huntApproachMaxTicks: 0)),
            "strop priblizeni mimo rozsah se odmitne");

        var rig = BuildWolf(activitiesConfiguration: new ActivitiesConfiguration(
            new[] { ActivityIds.Hunt, ActivityIds.Escape, ActivityIds.Drink, ActivityIds.Rest },
            drinkEffectPointsPerGameHour: 30, huntApproachMaxTicks: 100));
        PerceivePrey(rig, 80, speedMS: 1.4);
        rig.Decision.SelectIntent(0);
        T.Is(rig.Decision.GetCurrentIntent(0)?.ActivityId == ActivityIds.Hunt,
            "vlk s HalfDistanceM 100 m lov na 80 m pri hladu 100 zvolí");
        ActivityStepResult result = default;
        for (long tick = 1; tick <= 200; tick++)
        {
            // Korist odchazi rychlosti chuze lovce: vzdalenost zustava v pasmu Walk.
            rig.World.MoveEntity("jelen-1", rig.Movement.PositionX + 80, 0, speedMS: 1.4);
            result = rig.Activities.StepActivity(tick, Terrain);
            if (result.Outcome != ActivityOutcome.InProgress) break;
        }
        T.Is(result.Outcome == ActivityOutcome.Failed
            && HuntEvents(rig).Any(e => e.EventId == DecisionEvents.IntentCompleted
                && e.ActivityId == ActivityIds.Hunt
                && e.CompletionReason == CompletionReason.HuntGivenUpStalkTimeout),
            "odchazejici korist v pasmu Walk hon po stropu priblizeni vzda s pauzou");
        var trace = TraceFor(rig, 150, ActivityIds.Hunt);
        rig.Decision.SelectIntent(150);
        trace = TraceFor(rig, 150, ActivityIds.Hunt);
        T.Is(trace is { Rejection: RejectionReason.HuntPaused },
            "po vzdani stropem priblizeni je Hunt v trace nepripustny s duvodem HuntPaused");
    }
}
