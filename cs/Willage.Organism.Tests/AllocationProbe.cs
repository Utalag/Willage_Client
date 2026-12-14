using System.Runtime.CompilerServices;

namespace Willage.Organism.Tests;

/// <summary>
/// Sdílené měření alokací v ustáleném stavu pro všechny alokační testy modulu.
/// Postup: zahřátí, pauza na dokončení kompilace JIT na pozadí, druhé zahřátí a pak
/// <see cref="Windows"/> po sobě jdoucích oken po stejném počtu kroků. Výsledek je
/// minimum oken: stálá alokace kódu je ve všech oknech, kdežto jednorázový šum
/// (rekompilace JIT, OSR) zasáhne jen některé. Při nenulovém výsledku, nebo když šum
/// v některém okně byl, se vypíšou všechna okna. Smyčka oken má
/// <see cref="MethodImplOptions.AggressiveOptimization"/>, aby se sama nepřekompilovala.
/// </summary>
internal static class AllocationProbe
{
    /// <summary>Počet měřicích oken; výsledek je minimum z nich.</summary>
    public const int Windows = 3;

    /// <summary>Počet měření, ve kterých některé okno hlásilo šum a minimum bylo přesto nižší.</summary>
    public static int NoisyMeasurements { get; private set; }

    /// <summary>Potlačí výpis oken; používá jen sebekontrola helperu, která alokaci vkládá záměrně.</summary>
    static bool _quiet;

    /// <summary>
    /// Změří alokace kroku v ustáleném stavu a vrátí minimum ze tří oken v bajtech.
    /// </summary>
    /// <param name="step">Měřený krok; parametr je průběžný tik od <paramref name="fromTick"/>.</param>
    /// <param name="fromTick">První tik zahřívání; měření pokračuje bez mezery.</param>
    /// <param name="warmup">Počet kroků jednoho zahřátí (provádí se dvakrát).</param>
    /// <param name="window">Počet kroků jednoho měřicího okna.</param>
    /// <param name="label">Popisek pro výpis oken.</param>
    /// <param name="beforeWindow">Volitelný zásah před každým oknem (například vyprázdnění sinku); provede se mimo měřené okno.</param>
    /// <param name="callerFile">Doplní překladač; do výpisu oken.</param>
    /// <param name="callerLine">Doplní překladač; do výpisu oken.</param>
    public static long Measure(Action<long> step, long fromTick, int warmup, int window,
        string label = "", Action? beforeWindow = null,
        [CallerFilePath] string callerFile = "", [CallerLineNumber] int callerLine = 0)
    {
        var windows = MeasureWindows(step, fromTick, warmup, window, beforeWindow);
        var minimum = windows.Min();
        var noisy = windows.Max() != minimum;
        if (noisy && minimum == 0) NoisyMeasurements++;
        if (!_quiet && (minimum != 0 || noisy))
            Console.WriteLine($"  měření alokací{(label.Length > 0 ? " " + label : "")} ({Path.GetFileName(callerFile)}:{callerLine}): okna {string.Join(", ", windows)} B, minimum {minimum} B");
        return minimum;
    }

    /// <summary>Totéž co <see cref="Measure"/>, ale vrátí bajty všech oken (pro sebekontrolu helperu).</summary>
    /// <param name="step">Měřený krok; parametr je průběžný tik.</param>
    /// <param name="fromTick">První tik zahřívání.</param>
    /// <param name="warmup">Počet kroků jednoho zahřátí.</param>
    /// <param name="window">Počet kroků jednoho okna.</param>
    /// <param name="beforeWindow">Volitelný zásah před každým oknem.</param>
    public static long[] MeasureWindows(Action<long> step, long fromTick, int warmup, int window,
        Action? beforeWindow = null)
    {
        ArgumentNullException.ThrowIfNull(step);
        var tick = fromTick;
        tick = Run(step, tick, warmup);
        Thread.Sleep(300);
        tick = Run(step, tick, warmup);
        long w0 = MeasureOne(step, ref tick, window, beforeWindow);
        long w1 = MeasureOne(step, ref tick, window, beforeWindow);
        long w2 = MeasureOne(step, ref tick, window, beforeWindow);
        return new[] { w0, w1, w2 };
    }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)]
    static long Run(Action<long> step, long tick, int count)
    {
        for (var i = 0; i < count; i++) step(tick++);
        return tick;
    }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)]
    static long MeasureOne(Action<long> step, ref long tick, int count, Action? beforeWindow)
    {
        beforeWindow?.Invoke();
        var current = tick;
        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < count; i++) step(current++);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        tick = current;
        return allocated;
    }

    /// <summary>
    /// Sebekontrola helperu: záměrně vložená stálá alokace se musí odhalit, krok bez alokace
    /// dá 0 B a jednorázová alokace jen v prvním okně neskryje nulové minimum.
    /// </summary>
    public static void SelfCheck()
    {
        T.Section("Měření alokací: sebekontrola AllocationProbe");
        _quiet = true;
        object? sink = null;
        var clean = 0L;
        var cleanBytes = Measure(tick => clean += tick, 0, 200, 1_000);
        T.Is(cleanBytes == 0 && clean > 0, $"krok bez alokace dá 0 B ({cleanBytes} B)");

        var steady = Measure(tick => sink = new byte[16], 0, 200, 1_000);
        T.Is(steady >= 1_000L * 16 && sink is not null,
            $"záměrně vložená stálá alokace (16 B na krok) se odhalí ({steady} B)");

        // Mutace: alokace jen v jednom kroku z deseti se musí také odhalit, je ve všech oknech.
        var periodic = Measure(tick => { if (tick % 10 == 0) sink = new byte[64]; }, 0, 200, 1_000);
        T.Is(periodic >= 100L * 64, $"pravidelná alokace v každém desátém kroku se odhalí ({periodic} B)");

        // Dokumentované chování minima: šum jen v prvním okně nezkazí výsledek.
        var windowIndex = -1;
        var noise = AllocationProbe.MeasureWindows(tick => { if (windowIndex == 0 && tick % 100 == 0) sink = new byte[128]; }, 0, 10, 1_000,
            beforeWindow: () => windowIndex++);
        T.Is(noise.Length == Windows && noise[0] > 0 && noise[1] == 0 && noise[2] == 0 && noise.Min() == 0,
            $"jednorázová alokace jen v prvním okně neskryje minimum ({string.Join(", ", noise)} B)");
        _quiet = false;
    }
}
