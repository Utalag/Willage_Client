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
        var minute = ModuleCadence.Periodic(CadenceKind.GameMinute, ModuleCadence.TicksPerGameMinute);
        T.Is(minute.ShouldRun(0) && !minute.ShouldRun(1) && minute.ShouldRun(10), "herní minuta běží po 10 ticích");

        var phased = ModuleCadence.Periodic(CadenceKind.GameMinute, ModuleCadence.TicksPerGameHour, phase: 7);
        T.Is(!phased.ShouldRun(0) && phased.ShouldRun(7) && phased.ShouldRun(607) && !phased.ShouldRun(600), "fáze posouvá spuštění");
        T.Is(phased.Kind == CadenceKind.GameMinute && phased.Phase == 7, "druh a fáze se uloží");

        // fáze rozkládají pomalé výpočty mezi tiky: dva moduly se stejným intervalem, jiná fáze → nikdy ve stejném tiku
        var a = ModuleCadence.Periodic(CadenceKind.GameHourToDay, 50, 0);
        var b = ModuleCadence.Periodic(CadenceKind.GameHourToDay, 50, 25);
        T.Is(!Enumerable.Range(0, 500).Any(t => a.ShouldRun(t) && b.ShouldRun(t)), "různé fáze se nepřekrývají");

        T.Is(ThrowsRange(() => ModuleCadence.Periodic(CadenceKind.Seconds, 0)), "interval 0 je chyba");
        T.Is(ThrowsRange(() => ModuleCadence.Periodic(CadenceKind.Seconds, 10, 10)), "fáze ≥ interval je chyba");
        T.Is(ThrowsRange(() => ModuleCadence.Periodic(CadenceKind.Seconds, 10, -1)), "záporná fáze je chyba");
        T.Is(ThrowsRange(() => ModuleCadence.Periodic(CadenceKind.None, 10)), "Periodic(None) je chyba");
        T.Is(ModuleCadence.Periodic(CadenceKind.Event, 0).Kind == CadenceKind.Event, "Periodic(Event) vrátí událost");

        var empty = default(ModuleCadence);
        T.Is(empty.Kind == CadenceKind.None && empty.IntervalTicks == 0, "default je None");
        T.Is(!empty.IsPeriodic && !empty.ShouldRun(0) && !empty.ShouldRun(10), "default kadence se nespouští a nedělí nulou");
    }

    static bool ThrowsRange(Action action) { try { action(); return false; } catch (ArgumentOutOfRangeException) { return true; } }
}
