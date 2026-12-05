namespace Willage.Organism;

/// <summary>Druh frekvence modulu (Organismus.md, „Časování modulů“, Jan t1321u).</summary>
public enum CadenceKind
{
    /// <summary>Neplatná / nesestavená hodnota (<c>default</c>). <see cref="OrganismFacade.Compose"/> takový modul odmítne.</summary>
    None = 0,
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
/// Časová škála: TimeScale 60 při 10 Hz; 1 herní minuta = <see cref="TicksPerGameMinute"/> tiků,
/// 1 herní hodina = <see cref="TicksPerGameHour"/> tiků. Úrovně kadence (který modul běží jak často) rozhoduje Jan.
/// </summary>
public readonly record struct ModuleCadence
{
    /// <summary>Pevná frekvence simulačního tiku (Hz).</summary>
    public const int TickHz = 10;
    /// <summary>Tiků na jednu herní minutu (TimeScale 60 při 10 Hz).</summary>
    public const int TicksPerGameMinute = 10;
    /// <summary>Tiků na jednu herní hodinu (60 herních minut).</summary>
    public const int TicksPerGameHour = 600;

    /// <summary>Druh frekvence.</summary>
    public CadenceKind Kind { get; }
    /// <summary>Počet tiků mezi spuštěními; 0 pro <see cref="CadenceKind.Event"/>, 1 pro <see cref="CadenceKind.EveryTick"/>.</summary>
    public int IntervalTicks { get; }
    /// <summary>Posun fáze v ticích, 0 ≤ Phase &lt; IntervalTicks (u periodických).</summary>
    public int Phase { get; }

    internal ModuleCadence(CadenceKind kind, int intervalTicks, int phase) { Kind = kind; IntervalTicks = intervalTicks; Phase = phase; }

    /// <summary>Kadence jen na událost (periodicky se nespouští).</summary>
    public static ModuleCadence OnEvent => new(CadenceKind.Event, 0, 0);
    /// <summary>Kadence na každý simulační tik.</summary>
    public static ModuleCadence EveryTick => new(CadenceKind.EveryTick, 1, 0);

    /// <summary>Po zadaném počtu sekund (10 tiků na sekundu).</summary>
    /// <param name="seconds">Počet sekund mezi spuštěními (kladný).</param>
    /// <param name="phase">Posun fáze v ticích.</param>
    public static ModuleCadence EverySeconds(int seconds, int phase = 0)
        => Periodic(CadenceKind.Seconds, checked(seconds * TickHz), phase);

    /// <summary>Periodicky po <paramref name="intervalTicks"/> tících. Pro herní minutu / hodinu použij <see cref="TicksPerGameMinute"/> / <see cref="TicksPerGameHour"/>.</summary>
    /// <param name="kind">Druh frekvence; <see cref="CadenceKind.None"/> není dovolené.</param>
    /// <param name="intervalTicks">Počet tiků mezi spuštěními (u periodických alespoň 1).</param>
    /// <param name="phase">Posun fáze v ticích, v rozsahu 0 až interval−1.</param>
    public static ModuleCadence Periodic(CadenceKind kind, int intervalTicks, int phase = 0)
    {
        if (kind == CadenceKind.None) throw new ArgumentOutOfRangeException(nameof(kind), kind, "Kadence None je neplatná.");
        if (kind == CadenceKind.Event) return OnEvent;
        if (kind == CadenceKind.EveryTick) return EveryTick;
        if (intervalTicks < 1) throw new ArgumentOutOfRangeException(nameof(intervalTicks), intervalTicks, "Interval musí být alespoň 1 tik.");
        if (phase < 0 || phase >= intervalTicks) throw new ArgumentOutOfRangeException(nameof(phase), phase, "Fáze musí být v rozsahu 0 až interval−1.");
        return new ModuleCadence(kind, intervalTicks, phase);
    }

    /// <summary>Je periodický (ne <see cref="CadenceKind.None"/> a ne jen na událost) a má kladný interval.</summary>
    public bool IsPeriodic => (Kind is CadenceKind.EveryTick or CadenceKind.Seconds or CadenceKind.GameMinute or CadenceKind.GameHourToDay) && IntervalTicks > 0;

    /// <summary>Má modul běžet v daném tiku (deterministicky z čísla tiku; na událost a neplatnou kadenci nikdy).</summary>
    /// <param name="tick">Pořadové číslo simulačního tiku (0, 1, 2…).</param>
    public bool ShouldRun(long tick) => IsPeriodic && tick >= Phase && (tick - Phase) % IntervalTicks == 0;
}
