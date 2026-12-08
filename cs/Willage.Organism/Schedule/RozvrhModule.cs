using Willage.Organism.Needs;

namespace Willage.Organism.Schedule;

/// <summary>
/// Modul <c>rozvrh</c> (M07): denní rytmus jedince, okna bdělosti a pravidla spánku.
/// Čas dne dodává volající simulace přes <see cref="Update"/>; modul si ho nevymýšlí.
/// </summary>
public sealed class RozvrhModule : IRozvrh
{
    /// <summary>Klíč vlastněné hodnoty „aktuální herní hodina“.</summary>
    public const string CurrentHourKey = "schedule_hour";
    /// <summary>Klíč vlastněné hodnoty „část dne“.</summary>
    public const string DayPartKey = "schedule_day_part";
    /// <summary>Klíč vlastněné hodnoty „je vzhůru“.</summary>
    public const string IsAwakeKey = "schedule_is_awake";
    /// <summary>Klíč vlastněné hodnoty „spánků v aktuální den“.</summary>
    public const string SleepsTodayKey = "sleeps_today";
    /// <summary>Klíč vlastněné hodnoty „herní hodina posledního spánku“.</summary>
    public const string LastSleepGameHourKey = "last_sleep_game_hour";

    // PRACOVNÍ HODNOTA – nerozhodnuto Janem: docs M07 uvádějí závislosti „M3 (jídlo), M8 (získané)“ bez rozdělení
    // na povinné a volitelné. Zde má rozvrh potřeby jen jako volitelnou (stupeň únavy pro pravidlo spánku).
    static readonly string[] RequiredDeps = Array.Empty<string>();
    static readonly string[] OptionalDeps = { ModuleIds.Needs };
    static readonly string[] Owned =
    {
        CurrentHourKey, DayPartKey, IsAwakeKey, SleepsTodayKey, LastSleepGameHourKey,
    };

    double _gameHour;
    long _lastTick;
    int _dayIndex;
    int _sleepsToday;
    double? _lastSleepGameHour;
    readonly double _startGameHour;

    /// <summary>Kadence <c>rozvrh</c>: pomalá úroveň (10 herních minut). PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public static ModuleCadence DefaultCadence => ModuleCadence.Slow();

    /// <summary>Deklarace modulu pro definici druhu.</summary>
    public static ModuleDescriptor Descriptor { get; } = new(ModuleIds.Schedule, DefaultCadence, RequiredDeps, OptionalDeps, Owned);

    /// <summary>Vytvoří modul rozvrhu jedince.</summary>
    /// <param name="species">Definice rozvrhu druhu.</param>
    /// <param name="needs">Potřeby téhož jedince, pokud je v sadě.</param>
    /// <param name="initialGameHour">Absolutní herní hodina na začátku (≥ 0).</param>
    /// <param name="initialTick">Tik založení modulu (≥ 0).</param>
    public RozvrhModule(SpeciesSchedule species, IPotreby? needs = null, double initialGameHour = 0, long initialTick = 0)
    {
        ArgumentNullException.ThrowIfNull(species);
        if (!double.IsFinite(initialGameHour) || initialGameHour < 0)
            throw new ArgumentOutOfRangeException(nameof(initialGameHour), initialGameHour, "Herní hodina musí být ≥ 0.");
        if (initialTick < 0) throw new ArgumentOutOfRangeException(nameof(initialTick), initialTick, "Počáteční tik musí být ≥ 0.");
        Species = species;
        Needs = needs;
        _gameHour = initialGameHour;
        _startGameHour = initialGameHour;
        _lastTick = initialTick;
        _dayIndex = (int)Math.Floor(initialGameHour / 24.0);
    }

    /// <inheritdoc />
    public string Id => ModuleIds.Schedule;
    /// <inheritdoc />
    public IReadOnlyCollection<string> RequiredDependencies => RequiredDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OptionalDependencies => OptionalDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OwnedValues => Owned;
    /// <inheritdoc />
    public ModuleCadence Cadence => DefaultCadence;
    /// <inheritdoc />
    public SpeciesSchedule Species { get; }
    /// <inheritdoc />
    public IPotreby? Needs { get; }
    /// <inheritdoc />
    public double CurrentHour => _gameHour % 24.0;
    /// <inheritdoc />
    public DayPart DayPart => DayPartOf(CurrentHour);
    /// <inheritdoc />
    public bool IsAwake => Species.Circadian.IsAwakeAt(CurrentHour);
    /// <inheritdoc />
    public bool IsNight => DayPart == DayPart.Night;
    /// <inheritdoc />
    public double ActivityLevel => Species.Circadian.GetActivityAt(CurrentHour);
    /// <inheritdoc />
    public long LastUpdateTick => _lastTick;
    /// <inheritdoc />
    public int SleepsToday => _sleepsToday;
    /// <inheritdoc />
    public double? LastSleepGameHour => _lastSleepGameHour;
    /// <inheritdoc />
    public double HoursSinceLastSleep => _gameHour - (_lastSleepGameHour ?? _startGameHour);

    /// <inheritdoc />
    public bool IsAwakeAt(double hour) => Species.Circadian.IsAwakeAt(hour);

    /// <inheritdoc />
    public void Update(long tick, double gameHour)
    {
        if (tick < _lastTick) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        if (!double.IsFinite(gameHour) || gameHour < _gameHour)
            throw new ArgumentOutOfRangeException(nameof(gameHour), gameHour, "Herní hodina nesmí běžet zpět v čase.");
        _lastTick = tick;
        _gameHour = gameHour;
        var dayIndex = (int)Math.Floor(gameHour / 24.0);
        if (dayIndex > _dayIndex)
        {
            _dayIndex = dayIndex;
            _sleepsToday = 0;
        }
    }

    /// <inheritdoc />
    public bool CanSleep(long tick)
    {
        if (tick < _lastTick) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        var limit = Needs is not null && Needs.FatigueStage >= FatigueStage.Tired
            ? Species.SleepsPerDayWhenTired
            : Species.SleepsPerDay;
        return _sleepsToday < limit;
    }

    /// <inheritdoc />
    public void RegisterSleep(long tick, double hours)
    {
        if (tick < _lastTick) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        if (!double.IsFinite(hours) || hours <= 0)
            throw new ArgumentOutOfRangeException(nameof(hours), hours, "Délka spánku musí být kladné číslo.");
        _lastTick = tick;
        _sleepsToday++;
        _lastSleepGameHour = _gameHour;
    }

    /// <inheritdoc />
    public ActivityKind GetIdleActivityKind(long tick)
    {
        if (tick < _lastTick) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        return HoursSinceLastSleep >= Species.HoursWithoutSleepForWalk ? ActivityKind.Walk : ActivityKind.Rest;
    }

    /// <summary>
    /// Část dne pro danou herní hodinu. Hranice 4 / 6 / 18 / 20 jsou PRACOVNÍ HODNOTA – nerozhodnuto Janem.
    /// </summary>
    /// <param name="hour">Herní hodina 0–24.</param>
    public static DayPart DayPartOf(double hour)
    {
        var h = hour % 24.0;
        if (h < 4) return DayPart.Night;
        if (h < 6) return DayPart.Dawn;
        if (h < 18) return DayPart.Day;
        if (h < 20) return DayPart.Dusk;
        return DayPart.Night;
    }
}
