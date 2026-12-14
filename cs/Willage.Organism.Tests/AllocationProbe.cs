using System.Runtime.CompilerServices;

namespace Willage.Organism.Tests;

/// <summary>
/// Sdílené měření alokací v ustáleném stavu pro všechny alokační testy modulu.
/// Postup: zahřátí, pauza na dokončení kompilace JIT na pozadí, druhé zahřátí a pak
/// jedno měřicí okno o zadaném počtu kroků. Okno je plné délky, jako dřív v jednotlivých
/// testech, takže stálá i pravidelná alokace (třeba jednou za několik set kroků) se
/// odhalí stejně dobře jako holým měřením. Jednorázový šum (rekompilace JIT, OSR) jen
/// v některém měření se toleruje: nenulové okno se zopakuje a výsledek je
/// <b>minimum</b> z nejvýše <see cref="Attempts"/> pokusů. Stálá nebo pravidelná alokace
/// je nenulová v každém pokusu, jednorázový šum jen v některém. Smyčka okna má
/// <see cref="MethodImplOptions.AggressiveOptimization"/>, aby se sama nepřekompilovala.
/// Původní řešení (minimum ze tří krátkých oken) nezachytilo alokaci s periodou delší než
/// jedno okno, proto se nepoužívá.
/// </summary>
internal static class AllocationProbe
{
    /// <summary>Nejvyšší počet pokusů (oken plné délky); další pokus se dělá jen po nenulovém výsledku.</summary>
    public const int Attempts = 3;

    /// <summary>Počet měření, ve kterých první pokus hlásil bajty a další pokus byl nulový (potlačený šum).</summary>
    public static int NoisyMeasurements { get; private set; }

    /// <summary>Potlačí výpis pokusů; používá jen sebekontrola helperu, která alokaci vkládá záměrně.</summary>
    static bool _quiet;

    /// <summary>
    /// Změří alokace kroku v ustáleném stavu a vrátí minimum z pokusů v bajtech.
    /// </summary>
    /// <param name="step">Měřený krok; parametr je průběžný tik od <paramref name="fromTick"/>.</param>
    /// <param name="fromTick">První tik zahřívání; měření pokračuje bez mezery.</param>
    /// <param name="warmup">Počet kroků jednoho zahřátí (provádí se dvakrát).</param>
    /// <param name="window">Počet kroků měřicího okna (stejný při každém pokusu).</param>
    /// <param name="label">Popisek pro výpis pokusů.</param>
    /// <param name="beforeWindow">Volitelný zásah před každým oknem (například vyprázdnění sinku); provede se mimo měřené okno.</param>
    /// <param name="callerFile">Doplní překladač; do výpisu pokusů.</param>
    /// <param name="callerLine">Doplní překladač; do výpisu pokusů.</param>
    public static long Measure(Action<long> step, long fromTick, int warmup, int window,
        string label = "", Action? beforeWindow = null,
        [CallerFilePath] string callerFile = "", [CallerLineNumber] int callerLine = 0)
    {
        var attempts = MeasureAttempts(step, fromTick, warmup, window, beforeWindow);
        var minimum = attempts.Min();
        var noisy = attempts.Length > 1;
        if (noisy && minimum == 0) NoisyMeasurements++;
        if (!_quiet && (minimum != 0 || noisy))
            Console.WriteLine($"  měření alokací{(label.Length > 0 ? " " + label : "")} ({Path.GetFileName(callerFile)}:{callerLine}): pokusy {string.Join(", ", attempts)} B, minimum {minimum} B");
        return minimum;
    }

    /// <summary>
    /// Totéž co <see cref="Measure"/>, ale vrátí bajty všech provedených pokusů (pro sebekontrolu helperu);
    /// po prvním nulovém pokusu se nepokračuje.
    /// </summary>
    /// <param name="step">Měřený krok; parametr je průběžný tik.</param>
    /// <param name="fromTick">První tik zahřívání.</param>
    /// <param name="warmup">Počet kroků jednoho zahřátí.</param>
    /// <param name="window">Počet kroků okna.</param>
    /// <param name="beforeWindow">Volitelný zásah před každým oknem.</param>
    public static long[] MeasureAttempts(Action<long> step, long fromTick, int warmup, int window,
        Action? beforeWindow = null)
    {
        ArgumentNullException.ThrowIfNull(step);
        var tick = fromTick;
        tick = Run(step, tick, warmup);
        Thread.Sleep(300);
        tick = Run(step, tick, warmup);
        var results = new List<long>(Attempts);
        for (var attempt = 0; attempt < Attempts; attempt++)
        {
            var bytes = MeasureOne(step, ref tick, window, beforeWindow);
            results.Add(bytes);
            if (bytes == 0) break;
        }
        return results.ToArray();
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
    /// Sebekontrola helperu: záměrně vložená stálá i pravidelná alokace (také s periodou
    /// delší než 300 kroků) se musí odhalit, krok bez alokace dá 0 B a jednorázová alokace
    /// jen v prvním pokusu výsledek nezkazí.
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

        // Mutace: alokace jen v jednom kroku z deseti se musí také odhalit.
        var periodic = Measure(tick => { if (tick % 10 == 0) sink = new byte[64]; }, 0, 200, 1_000);
        T.Is(periodic >= 100L * 64, $"pravidelná alokace v každém desátém kroku se odhalí ({periodic} B)");

        // Mutace: alokace jednou za 500 kroků je delší perioda než krátké okno (334 kroků);
        // okno 1 000 kroků ji musí zachytit v každém pokusu, takže minimum je nenulové.
        var rare = Measure(tick => { if (tick % 500 == 0) sink = new byte[64]; }, 0, 200, 1_000);
        T.Is(rare >= 2 * 64, $"pravidelná alokace jednou za 500 kroků se odhalí ({rare} B)");

        // Dokumentované chování minima: šum jen v prvním pokusu nezkazí výsledek.
        var attemptIndex = -1;
        var noise = MeasureAttempts(tick => { if (attemptIndex == 0 && tick % 100 == 0) sink = new byte[128]; }, 0, 10, 1_000,
            beforeWindow: () => attemptIndex++);
        T.Is(noise.Length == 2 && noise[0] > 0 && noise[1] == 0 && noise.Min() == 0,
            $"jednorázová alokace jen v prvním pokusu neskryje minimum ({string.Join(", ", noise)} B)");
        _quiet = false;
    }
}
