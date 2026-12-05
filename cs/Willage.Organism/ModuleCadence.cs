namespace Willage.Organism;

/// <summary>Druh frekvence modulu (Organismus.md, „Časování modulů“, Jan t1321u).</summary>
public enum CadenceKind
{
    /// <summary>Jen na událost (vnímání hrozby, zásah v boji, úlek); periodicky se nespouští.</summary>
    Event,
    /// <summary>Každý tik (pohyb, provádění činnosti).</summary>
    EveryTick,
    /// <summary>Zhruba po sekundě (potřeby, rozhodování, emoce).</summary>
    Seconds,
    /// <summary>Zhruba po herní minutě (fyziologie, únava, nálada, vztahy, zapomínání).</summary>
    GameMinute,
    /// <summary>Po herní hodině až dni (růst, stárnutí, rozmnožování, populace).</summary>
    GameHourToDay,
}

/// <summary>
/// Vlastní frekvence modulu nad pevným deterministickým tikem 10 Hz. Interval je v ticích, a protože
/// intervaly jsou „pracovní čísla k ladění“, drží se jako data, ne jako konstanty v modulech.
/// <see cref="Phase"/> posouvá spuštění, aby se pomalé výpočty rozkládaly mezi tiky.
/// </summary>
public readonly record struct ModuleCadence
{
    /// <summary>Pevná frekvence simulačního tiku (Hz).</summary>
    public const int TickHz = 10;

    public CadenceKind Kind { get; }
    /// <summary>Počet tiků mezi spuštěními; 0 pro <see cref="CadenceKind.Event"/>, 1 pro <see cref="CadenceKind.EveryTick"/>.</summary>
    public int IntervalTicks { get; }
    /// <summary>Posun fáze v ticích, 0 ≤ Phase &lt; IntervalTicks (u periodických).</summary>
    public int Phase { get; }

    ModuleCadence(CadenceKind kind, int intervalTicks, int phase) { Kind = kind; IntervalTicks = intervalTicks; Phase = phase; }

    public static ModuleCadence OnEvent => new(CadenceKind.Event, 0, 0);
    public static ModuleCadence EveryTick => new(CadenceKind.EveryTick, 1, 0);

    /// <summary>Po zadaném počtu sekund (10 tiků na sekundu).</summary>
    public static ModuleCadence EverySeconds(int seconds, int phase = 0)
        => Periodic(CadenceKind.Seconds, checked(seconds * TickHz), phase);

    /// <summary>Periodicky po <paramref name="intervalTicks"/> tících; délku herní minuty / hodiny dodá volající (poměr herního času zatím není rozhodnutý).</summary>
    public static ModuleCadence Periodic(CadenceKind kind, int intervalTicks, int phase = 0)
    {
        if (kind == CadenceKind.Event) return OnEvent;
        if (kind == CadenceKind.EveryTick) return EveryTick;
        if (intervalTicks < 1) throw new ArgumentOutOfRangeException(nameof(intervalTicks), intervalTicks, "Interval musí být alespoň 1 tik.");
        if (phase < 0 || phase >= intervalTicks) throw new ArgumentOutOfRangeException(nameof(phase), phase, "Fáze musí být v rozsahu 0 až interval−1.");
        return new ModuleCadence(kind, intervalTicks, phase);
    }

    /// <summary>Je periodický (ne jen na událost).</summary>
    public bool IsPeriodic => Kind != CadenceKind.Event;

    /// <summary>Má modul běžet v daném tiku (deterministicky z čísla tiku; na událost nikdy).</summary>
    public bool ShouldRun(long tick) => IsPeriodic && tick >= Phase && (tick - Phase) % IntervalTicks == 0;
}
