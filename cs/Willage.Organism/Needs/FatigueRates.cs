namespace Willage.Organism.Needs;

/// <summary>Body únavy za herní hodinu podle druhu činnosti (data druhu).</summary>
public sealed class FatigueRates
{
    /// <summary>Klid: 0.</summary>
    public double Rest { get; }
    /// <summary>Chůze / běžná činnost: 1 bod za hodinu [D3, s. 77].</summary>
    public double Walk { get; }
    /// <summary>Těžká práce: 2 body za hodinu (odsouhlaseno 2026-12-06).</summary>
    public double HeavyWork { get; }
    /// <summary>Běh: 60 bodů za hodinu.</summary>
    public double Run { get; }
    /// <summary>Poklus: body za hodinu (krok 2 stínové únavy).</summary>
    public double Trot { get; }
    /// <summary>Psychická práce: body za hodinu (krok 2).</summary>
    public double MentalWork { get; }

    /// <summary>Vytvoří sazby únavy; každá sazba musí být konečná a ≥ 0.</summary>
    public FatigueRates(double rest, double walk, double heavyWork, double run, double trot = 0, double mentalWork = 0)
    {
        Rest = Validate(rest, nameof(rest));
        Walk = Validate(walk, nameof(walk));
        HeavyWork = Validate(heavyWork, nameof(heavyWork));
        Run = Validate(run, nameof(run));
        Trot = Validate(trot, nameof(trot));
        MentalWork = Validate(mentalWork, nameof(mentalWork));
    }

    /// <summary>Výchozí sazby z [D3, s. 77] pro všechny druhy (t16u).</summary>
    public static FatigueRates DefaultD3() => new(0, 1, 2, 60, trot: 18);

    /// <summary>Sazba pro danou činnost.</summary>
    public double RateFor(ActivityKind kind) => kind switch
    {
        ActivityKind.Rest => Rest,
        ActivityKind.Walk => Walk,
        ActivityKind.HeavyWork => HeavyWork,
        ActivityKind.Run => Run,
        ActivityKind.Trot => Trot,
        ActivityKind.MentalWork => MentalWork,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Neznámá činnost."),
    };

    static double Validate(double value, string name)
    {
        if (!double.IsFinite(value) || value < 0) throw new ArgumentOutOfRangeException(name, value, "Sazba únavy musí být konečné číslo ≥ 0.");
        return value;
    }
}
