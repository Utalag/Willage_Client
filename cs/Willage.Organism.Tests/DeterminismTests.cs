using Willage.Organism.Needs;

namespace Willage.Organism.Tests;

public static class DeterminismTests
{
  const double Eps = 1e-6;
  static long H(int hours) => hours * ModuleCadence.TicksPerGameHour;

  public static void Run()
  {
    CriticalCrossingMidStep();
    SprintThenWalkShadowBulk();
    CriticalDayBoundaryTick();
  }

  static void CriticalCrossingMidStep()
  {
    T.Section("M03 determinismus: Critical uprostřed kroku");
    var big = ReferenceCreatures.VillagerNeeds();
    big.ReportActivity(0, ActivityKind.Rest, 0);
    big.Update(H(48));

    var small = ReferenceCreatures.VillagerNeeds();
    small.ReportActivity(0, ActivityKind.Rest, 0);
    for (var h = 1; h <= 48; h++) small.Update(H(h));

    T.Is(Math.Abs(big.FatiguePoints - small.FatiguePoints) < Eps, "48 h jeden krok = hodinové kroky");
    T.Is(Math.Abs(big.FatiguePoints - 10) < Eps, "člověk Rest 48 h: jeden den žízně Critical → 10 únavy");
  }

  static void SprintThenWalkShadowBulk()
  {
    T.Section("M03 determinismus: sprint a stínová únava po velkém kroku");
    const int afterSprintTicks = 3000;

    void RunScenario(bool chunked, out double fatigue)
    {
      var m = ReferenceCreatures.VillagerNeeds();
      m.BeginSprint(0);
      m.Update(22 * ModuleCadence.TickHz);
      m.ReportActivity(m.LastUpdateTick, ActivityKind.Walk, 0);
      var endTick = m.LastUpdateTick + afterSprintTicks;
      if (chunked)
      {
        for (var t = m.LastUpdateTick; t < endTick;)
        {
          var next = Math.Min(t + 100, endTick);
          m.Update(next);
          t = next;
        }
      }
      else m.Update(endTick);
      fatigue = m.FatiguePoints;
    }

    RunScenario(chunked: false, out var oneStep);
    RunScenario(chunked: true, out var many);
    T.Is(Math.Abs(oneStep - many) < Eps, $"3000 tiků Walk po sprintu: jeden={oneStep} vs mnoho={many}");
    T.Is(Math.Abs(oneStep - 5.25) < Eps, "sprint +1 stínový, 5 h chůze, čtvrtina stínu → 5,25 bodu");
  }

  static void CriticalDayBoundaryTick()
  {
    T.Section("M03 determinismus: konec dne v Critical (tik 41760)");
    const long tick = 41760;
    var big = ReferenceCreatures.VillagerNeeds();
    big.ReportActivity(0, ActivityKind.Rest, 0);
    big.Update(tick);

    var small = ReferenceCreatures.VillagerNeeds();
    small.ReportActivity(0, ActivityKind.Rest, 0);
    for (var t = ModuleCadence.TicksPerGameHour; t < tick; t += ModuleCadence.TicksPerGameHour)
      small.Update(t);
    small.Update(tick);

    T.Is(Math.Abs(big.FatiguePoints - small.FatiguePoints) < Eps,
      $"tik 41760: jeden krok ({big.FatiguePoints}) = mnoho kroků ({small.FatiguePoints})");
    T.Is(Math.Abs(big.FatiguePoints - 20) < Eps, "dva celé dny žízně v Critical → 20 bodů únavy");
  }
}
