namespace Willage.Organism.Tests;

public static class CadenceTests
{
    public static void Run()
    {
        T.Section("ModuleCadence: události, tik, sekundy, fáze, časová škála");
        var ev = ModuleCadence.OnEvent;
        T.Is(!ev.IsPeriodic && ev.Kind == CadenceKind.Event && ev.IntervalTicks == 0, "událost není periodická");
        T.Is(!Enumerable.Range(0, 100).Any(t => ev.ShouldRun(t)), "událost se nikdy nespustí z tiku");

        var tick = ModuleCadence.EveryTick;
        T.Is(tick.IsPeriodic && tick.IntervalTicks == 1 && Enumerable.Range(0, 20).All(t => tick.ShouldRun(t)), "každý tik běží vždy");

        var sec = ModuleCadence.EverySeconds(1);
        T.Is(sec.Kind == CadenceKind.Seconds && sec.IntervalTicks == ModuleCadence.TickHz, "1 s = 10 tiků");
        T.Is(Enumerable.Range(0, 100).Count(t => sec.ShouldRun(t)) == 10, "při 10 Hz 10 spuštění za 100 tiků");
        T.Is(sec.ShouldRun(0) && !sec.ShouldRun(1) && sec.ShouldRun(10) && sec.ShouldRun(20), "spuštění v 0, 10, 20");

        T.Is(ModuleCadence.TicksPerGameMinute == 10 && ModuleCadence.TicksPerGameHour == 600, "TimeScale 60 při 10 Hz: minuta 10, hodina 600");
        T.Is(ModuleCadence.TicksPerGameHour == 60 * ModuleCadence.TicksPerGameMinute, "hodina = 60 herních minut");
        var hourly = ModuleCadence.Periodic(CadenceKind.GameHourToDay, ModuleCadence.TicksPerGameHour);
        T.Is(hourly.ShouldRun(0) && !hourly.ShouldRun(10) && hourly.ShouldRun(600), "herní hodina běží po 600 ticích");

        var phased = ModuleCadence.Periodic(CadenceKind.GameHourToDay, ModuleCadence.TicksPerGameHour, phase: 7);
        T.Is(!phased.ShouldRun(0) && phased.ShouldRun(7) && phased.ShouldRun(607) && !phased.ShouldRun(600), "fáze posouvá spuštění");
        T.Is(phased.Kind == CadenceKind.GameHourToDay && phased.Phase == 7, "druh a fáze se uloží");

        // fáze rozkládají pomalé výpočty mezi tiky: dva moduly se stejným intervalem, jiná fáze → nikdy ve stejném tiku
        var a = ModuleCadence.Periodic(CadenceKind.GameHourToDay, 50, 0);
        var b = ModuleCadence.Periodic(CadenceKind.GameHourToDay, 50, 25);
        T.Is(!Enumerable.Range(0, 500).Any(t => a.ShouldRun(t) && b.ShouldRun(t)), "různé fáze se nepřekrývají");

        T.Is(ThrowsRange(() => ModuleCadence.Periodic(CadenceKind.Seconds, 0)), "interval 0 je chyba");
        T.Is(ThrowsRange(() => ModuleCadence.Periodic(CadenceKind.Seconds, 10, 10)), "fáze ≥ interval je chyba");
        T.Is(ThrowsRange(() => ModuleCadence.Periodic(CadenceKind.Seconds, 10, -1)), "záporná fáze je chyba");
        T.Is(ThrowsRange(() => ModuleCadence.Periodic(CadenceKind.None, 10)), "Periodic(None) je chyba");
        T.Is(ModuleCadence.Periodic(CadenceKind.Event, 0).Kind == CadenceKind.Event, "Periodic(Event) vrátí událost");

        T.Section("ModuleCadence: pomalá úroveň (~10 herních minut)");
        T.Is(ModuleCadence.SlowIntervalTicks == 100 && ModuleCadence.SlowIntervalTicks == 10 * ModuleCadence.TicksPerGameMinute, "pomalá úroveň = 100 tiků = 10 herních minut");
        var slow = ModuleCadence.Slow();
        T.Is(slow.Kind == CadenceKind.Slow && slow.IntervalTicks == 100 && slow.Phase == 0 && slow.IsPeriodic, "Slow() je periodická s intervalem 100");
        T.Is(slow.ShouldRun(0) && !slow.ShouldRun(1) && !slow.ShouldRun(99) && slow.ShouldRun(100) && slow.ShouldRun(200), "pomalá běží v 0, 100, 200");
        T.Is(Enumerable.Range(0, 1000).Count(t => slow.ShouldRun(t)) == 10, "pomalá úroveň: 10 spuštění za 1000 tiků");
        var slowPhased = ModuleCadence.Slow(phase: 40);
        T.Is(!slowPhased.ShouldRun(0) && slowPhased.ShouldRun(40) && slowPhased.ShouldRun(140), "pomalá úroveň s fází");
        T.Is(ThrowsRange(() => ModuleCadence.Slow(100)), "fáze pomalé úrovně musí být < 100");
        T.Is(Enum.IsDefined(CadenceKind.Slow) && CadenceKind.Slow != CadenceKind.None, "Slow je samostatný druh");
        T.Is(!Enum.GetNames<CadenceKind>().Contains("GameMinute"), "úroveň GameMinute byla nahrazena úrovní Slow");

        var empty = default(ModuleCadence);
        T.Is(empty.Kind == CadenceKind.None && empty.IntervalTicks == 0, "default je None");
        T.Is(!empty.IsPeriodic && !empty.ShouldRun(0) && !empty.ShouldRun(10), "default kadence se nespouští a nedělí nulou");
    }

    static bool ThrowsRange(Action action) { try { action(); return false; } catch (ArgumentOutOfRangeException) { return true; } }
}
