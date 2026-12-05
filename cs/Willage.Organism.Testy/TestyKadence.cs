namespace Willage.Organism.Testy;

public static class TestyKadence
{
    public static void Spust()
    {
        T.Sekce("ModuleCadence: události, tik, sekundy, fáze");
        var ud = ModuleCadence.OnEvent;
        T.Je(!ud.IsPeriodic && ud.Kind == CadenceKind.Event && ud.IntervalTicks == 0, "událost není periodická");
        T.Je(!Enumerable.Range(0, 100).Any(t => ud.ShouldRun(t)), "událost se nikdy nespustí z tiku");

        var tik = ModuleCadence.EveryTick;
        T.Je(tik.IsPeriodic && tik.IntervalTicks == 1 && Enumerable.Range(0, 20).All(t => tik.ShouldRun(t)), "každý tik běží vždy");

        var s = ModuleCadence.EverySeconds(1);
        T.Je(s.Kind == CadenceKind.Seconds && s.IntervalTicks == ModuleCadence.TickHz, "1 s = 10 tiků");
        T.Je(Enumerable.Range(0, 100).Count(t => s.ShouldRun(t)) == 10, "při 10 Hz 10 spuštění za 100 tiků");
        T.Je(s.ShouldRun(0) && !s.ShouldRun(1) && s.ShouldRun(10) && s.ShouldRun(20), "spuštění v 0, 10, 20");

        var f = ModuleCadence.Periodic(CadenceKind.GameMinute, 600, phase: 7);
        T.Je(!f.ShouldRun(0) && f.ShouldRun(7) && f.ShouldRun(607) && !f.ShouldRun(600), "fáze posouvá spuštění");
        T.Je(f.Kind == CadenceKind.GameMinute && f.Phase == 7, "druh a fáze se uloží");

        // fáze rozkládají pomalé výpočty mezi tiky: dva moduly se stejným intervalem, jiná fáze → nikdy ve stejném tiku
        var a = ModuleCadence.Periodic(CadenceKind.GameHourToDay, 50, 0);
        var b = ModuleCadence.Periodic(CadenceKind.GameHourToDay, 50, 25);
        T.Je(!Enumerable.Range(0, 500).Any(t => a.ShouldRun(t) && b.ShouldRun(t)), "různé fáze se nepřekrývají");

        T.Je(Vyhodi(() => ModuleCadence.Periodic(CadenceKind.Seconds, 0)), "interval 0 je chyba");
        T.Je(Vyhodi(() => ModuleCadence.Periodic(CadenceKind.Seconds, 10, 10)), "fáze ≥ interval je chyba");
        T.Je(Vyhodi(() => ModuleCadence.Periodic(CadenceKind.Seconds, 10, -1)), "záporná fáze je chyba");
        T.Je(ModuleCadence.Periodic(CadenceKind.Event, 0).Kind == CadenceKind.Event, "Periodic(Event) vrátí událost");
    }

    static bool Vyhodi(Action a) { try { a(); return false; } catch (ArgumentOutOfRangeException) { return true; } }
}
