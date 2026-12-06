using Willage.Organism.Needs;

namespace Willage.Organism.Tests;

public static class ShadowFatigueTests
{
  const double Eps = 1e-9;
  static long H(int hours) => hours * ModuleCadence.TicksPerGameHour;
  static long Slow() => ModuleCadence.SlowIntervalTicks;

  static readonly IReadOnlyList<double> Bands = new[] { 10.0, 30.0, 50.0, 70.0, 90.0, 100.0 };
  static readonly NeedProfileEntry[] Profile =
  {
    new(NeedId.Hunger, 1, 1, true), new(NeedId.Thirst, 1, 1, true), new(NeedId.Fatigue, 1, 1, true),
  };

  static PotrebyModule VillagerLikeNeeds() =>
    new(ReferenceCreatures.HumanNeeds, ReferenceCreatures.VillagerAttributes(), 0);

  static PotrebyModule WithRates(FatigueRates rates)
  {
    var species = new SpeciesNeeds(Profile, ReferenceCreatures.ReferenceRates, 1, 1, rates,
      0.5, 1, 8, 0.5, 2, 120, Bands, Bands);
    return new PotrebyModule(species, ReferenceCreatures.VillagerAttributes(), 0);
  }

  public static void Run()
  {
    RunDecay();
    TrotAndMental();
    SprintShadow();
    NonShadowNoDecay();
    NightWalkNoShadowDecay();
    ChunkedUpdate();
  }

  static void RunDecay()
  {
    T.Section("M03 stínová: běh");
    var m = VillagerLikeNeeds();
    m.ReportActivity(0, ActivityKind.Run, 0);
    m.Update(H(1));
    T.Is(Math.Abs(m.FatiguePoints - 60) < Eps, "60 stínových");
    m.ReportActivity(m.LastUpdateTick, ActivityKind.Rest, 0);
    m.Update(m.LastUpdateTick + Slow());
    T.Is(Math.Abs(m.FatiguePoints - 15) < Eps, "čtvrtina po směně");
    var before = m.FatiguePoints;
    m.Update(m.LastUpdateTick + Slow());
    T.Is(Math.Abs(m.FatiguePoints - before) < Eps, "druhá směna nečtvrtí");
  }

  static void TrotAndMental()
  {
    T.Section("M03 stínová: poklus a psychika");
    var trot = VillagerLikeNeeds();
    trot.ReportActivity(0, ActivityKind.Trot, 0);
    trot.Update(H(1));
    T.Is(Math.Abs(trot.FatiguePoints - 18) < Eps, "poklus 18/h");
    trot.ReportActivity(trot.LastUpdateTick, ActivityKind.Rest, 0);
    trot.Update(trot.LastUpdateTick + Slow());
    T.Is(Math.Abs(trot.FatiguePoints - 4.5) < Eps, "čtvrtina poklusu");

    var rates = new FatigueRates(0, 1, 2, 60, trot: 18, mentalWork: 2);
    var mental = WithRates(rates);
    mental.ReportActivity(0, ActivityKind.MentalWork, 0);
    mental.Update(H(1));
    T.Is(Math.Abs(mental.FatiguePoints - 2) < Eps, "psychika 2/h v testu");
    mental.ReportActivity(mental.LastUpdateTick, ActivityKind.Rest, 0);
    mental.Update(mental.LastUpdateTick + Slow());
    T.Is(Math.Abs(mental.FatiguePoints - 0.5) < Eps, "čtvrtina psychiky");
  }

  static void SprintShadow()
  {
    T.Section("M03 stínová: sprint");
    var m = VillagerLikeNeeds();
    m.BeginSprint(0);
    m.Update(22 * ModuleCadence.TickHz);
    T.Is(Math.Abs(m.FatiguePoints - 1) < Eps, "+1 po vyčerpání");
    m.ReportActivity(m.LastUpdateTick, ActivityKind.Rest, 0);
    m.Update(m.LastUpdateTick + Slow());
    T.Is(Math.Abs(m.FatiguePoints - 0.25) < Eps, "čtvrtina bodu sprintu");
  }

  static void NonShadowNoDecay()
  {
    T.Section("M03 stínová: ne stínové činnosti");
    var walk = VillagerLikeNeeds();
    walk.ReportActivity(0, ActivityKind.Walk, 0);
    walk.Update(H(1));
    walk.ReportActivity(walk.LastUpdateTick, ActivityKind.Rest, 0);
    var before = walk.FatiguePoints;
    walk.Update(walk.LastUpdateTick + Slow());
    T.Is(Math.Abs(walk.FatiguePoints - before) < Eps, "chůze se nečtvrtí");

    var heavy = VillagerLikeNeeds();
    heavy.ReportActivity(0, ActivityKind.HeavyWork, 0);
    heavy.Update(H(1));
    heavy.ReportActivity(heavy.LastUpdateTick, ActivityKind.Rest, 0);
    var b2 = heavy.FatiguePoints;
    heavy.Update(heavy.LastUpdateTick + Slow());
    T.Is(Math.Abs(heavy.FatiguePoints - b2) < Eps, "heavy nečtvrtí");

    var add = VillagerLikeNeeds();
    add.AddFatigue(0, 10);
    add.ReportActivity(0, ActivityKind.Rest, 0);
    var b3 = add.FatiguePoints;
    add.Update(Slow());
    T.Is(Math.Abs(add.FatiguePoints - b3) < Eps, "AddFatigue nečtvrtí");
  }

  static void NightWalkNoShadowDecay()
  {
    T.Section("M03 stínová: noc");
    var m = VillagerLikeNeeds();
    m.ReportActivity(0, ActivityKind.Walk, 0, isNight: true);
    m.Update(H(1));
    T.Is(Math.Abs(m.FatiguePoints - 1.5) < Eps, "1,5 noc chůze");
    m.ReportActivity(m.LastUpdateTick, ActivityKind.Rest, 0, isNight: true);
    var before = m.FatiguePoints;
    m.Update(m.LastUpdateTick + Slow());
    T.Is(Math.Abs(m.FatiguePoints - before) < Eps, "noc nečtvrtí");
  }

  static void ChunkedUpdate()
  {
    T.Section("M03 stínová: determinismus");
    var a = VillagerLikeNeeds();
    a.ReportActivity(0, ActivityKind.Run, 0);
    a.Update(H(1));
    a.ReportActivity(a.LastUpdateTick, ActivityKind.Rest, 0);
    a.Update(a.LastUpdateTick + Slow());

    var b = VillagerLikeNeeds();
    b.ReportActivity(0, ActivityKind.Run, 0);
    const int chunks = 10;
    var chunk = H(1) / chunks;
    for (var c = 1; c <= chunks; c++) b.Update(c * chunk);
    b.ReportActivity(b.LastUpdateTick, ActivityKind.Rest, 0);
    var restEnd = b.LastUpdateTick + Slow();
    for (long t = b.LastUpdateTick + 1; t <= restEnd; t++) b.Update(t);

    T.Is(Math.Abs(a.FatiguePoints - b.FatiguePoints) < Eps, "úhrn stejný");
    T.Is(Math.Abs(a.FatiguePoints - 15) < Eps, "očekávaných 15");
  }
}
