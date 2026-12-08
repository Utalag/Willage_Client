namespace Willage.Organism.Psychology;

/// <summary>
/// Modul <c>presvedceni</c> (M10): přesvědčení jedince −100…+100 a dopočítané pásmo.
/// Pásmo je z docs M10 (hranice ze Spolecne Tvor, t1216); modul mění jen vlastní hodnotu.
/// </summary>
public sealed class ConvictionModule : IConviction
{
    /// <summary>Klíč vlastněné hodnoty „přesvědčení“.</summary>
    public const string ConvictionKey = "conviction";

    static readonly string[] Owned = { ConvictionKey };

    double _value;
    long _lastUpdateTick;

    /// <summary>Kadence <c>presvedceni</c>: jen na událost. PRACOVNÍ HODNOTA – nerozhodnuto Janem (docs M10 kadenci neuvádějí).</summary>
    public static ModuleCadence DefaultCadence => ModuleCadence.OnEvent;

    /// <summary>Deklarace modulu pro definici druhu.</summary>
    public static ModuleDescriptor Descriptor { get; } = new(ModuleIds.Conviction, DefaultCadence, null, null, Owned);

    /// <summary>Vytvoří modul přesvědčení jedince.</summary>
    /// <param name="species">Definice přesvědčení druhu.</param>
    /// <param name="initialTick">Tik vzniku jedince.</param>
    /// <param name="initialValue">Počáteční přesvědčení; null = výchozí z definice druhu.</param>
    public ConvictionModule(SpeciesConviction species, long initialTick = 0, double? initialValue = null)
    {
        ArgumentNullException.ThrowIfNull(species);
        if (initialTick < 0) throw new ArgumentOutOfRangeException(nameof(initialTick), initialTick, "Počáteční tik musí být ≥ 0.");
        if (initialValue is not null && !species.IsActive)
            throw new ArgumentException("Druh přesvědčení nezapojuje, počáteční hodnotu nelze zadat.", nameof(initialValue));
        Species = species;
        _lastUpdateTick = initialTick;
        _value = Math.Clamp(initialValue ?? species.DefaultConviction, -100.0, 100.0);
    }

    /// <inheritdoc />
    public string Id => ModuleIds.Conviction;
    /// <inheritdoc />
    public IReadOnlyCollection<string> RequiredDependencies => Array.Empty<string>();
    /// <inheritdoc />
    public IReadOnlyCollection<string> OptionalDependencies => Array.Empty<string>();
    /// <inheritdoc />
    public IReadOnlyCollection<string> OwnedValues => Owned;
    /// <inheritdoc />
    public ModuleCadence Cadence => DefaultCadence;
    /// <inheritdoc />
    public SpeciesConviction Species { get; }
    /// <inheritdoc />
    public double Value => _value;
    /// <inheritdoc />
    public ConvictionBand Band => GetBand(_value);
    /// <inheritdoc />
    public long LastUpdateTick => _lastUpdateTick;

    /// <inheritdoc />
    public void Shift(long tick, double delta)
    {
        EnsureActive();
        if (!double.IsFinite(delta)) throw new ArgumentOutOfRangeException(nameof(delta), delta, "Změna přesvědčení musí být konečné číslo.");
        EnsureTick(tick);
        _value = Math.Clamp(_value + delta, -100.0, 100.0);
    }

    /// <inheritdoc />
    public void SetValue(long tick, double value)
    {
        EnsureActive();
        if (!double.IsFinite(value)) throw new ArgumentOutOfRangeException(nameof(value), value, "Přesvědčení musí být konečné číslo.");
        EnsureTick(tick);
        _value = Math.Clamp(value, -100.0, 100.0);
    }

    /// <summary>Pásmo přesvědčení podle hranic z docs M10 (Spolecne Tvor, t1216).</summary>
    /// <param name="value">Přesvědčení −100…+100.</param>
    public static ConvictionBand GetBand(double value)
    {
        if (value <= -61.0) return ConvictionBand.LawfulEvil;
        if (value <= -21.0) return ConvictionBand.ChaoticEvil;
        if (value <= 20.0) return ConvictionBand.Neutral;
        if (value <= 60.0) return ConvictionBand.ChaoticGood;
        return ConvictionBand.LawfulGood;
    }

    void EnsureActive()
    {
        if (!Species.IsActive)
            throw new InvalidOperationException("Druh přesvědčení nezapojuje.");
    }

    void EnsureTick(long tick)
    {
        if (tick < _lastUpdateTick) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        _lastUpdateTick = tick;
    }
}
