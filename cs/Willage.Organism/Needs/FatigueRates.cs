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
    /// <summary>Běh: 30 bodů za herní hodinu (0,5 bodu za reálnou s) ve výchozích sazbách.</summary>
    public double Run { get; }
    /// <summary>Sprint: 60 bodů za herní hodinu (1,0 bod za reálnou s) ve výchozích sazbách.</summary>
    public double Sprint { get; }
    /// <summary>Poklus: body za hodinu (krok 2 stínové únavy).</summary>
    public double Trot { get; }
    /// <summary>Psychická práce: body za hodinu (krok 2).</summary>
    public double MentalWork { get; }

    /// <summary>
    /// Vytvoří sazby únavy; každá sazba musí být konečná a ≥ 0.
    /// Nepředaná sazba sprintu (<c>null</c>) se rovná sazbě běhu (zpětně kompatibilní chování, sprint se nikdy nehlásí levněji než běh bez vědomého nastavení).
    /// </summary>
    public FatigueRates(double rest, double walk, double heavyWork, double run, double trot = 0, double mentalWork = 0, double? sprint = null)
    {
        Rest = Validate(rest, nameof(rest));
        Walk = Validate(walk, nameof(walk));
        HeavyWork = Validate(heavyWork, nameof(heavyWork));
        Run = Validate(run, nameof(run));
        Trot = Validate(trot, nameof(trot));
        MentalWork = Validate(mentalWork, nameof(mentalWork));
        Sprint = Validate(sprint ?? run, nameof(sprint));
    }

    /// <summary>Výchozí sazby pro všechny druhy: chůze 1 [D3, s. 77], poklus 18, běh 30 a sprint 60 bodů za herní hodinu (rozhodnutí Jana 2026-12-13).</summary>
    public static FatigueRates DefaultD3() => new(0, 1, 2, run: 30, trot: 18, mentalWork: 0, sprint: 60);

    /// <summary>Sazba pro danou činnost.</summary>
    public double RateFor(ActivityKind kind) => kind switch
    {
        ActivityKind.Rest => Rest,
        ActivityKind.Walk => Walk,
        ActivityKind.HeavyWork => HeavyWork,
        ActivityKind.Run => Run,
        ActivityKind.Trot => Trot,
        ActivityKind.MentalWork => MentalWork,
        ActivityKind.Sprint => Sprint,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Neznámá činnost."),
    };

    static double Validate(double value, string name)
    {
        if (!double.IsFinite(value) || value < 0) throw new ArgumentOutOfRangeException(name, value, "Sazba únavy musí být konečné číslo ≥ 0.");
        return value;
    }
}
