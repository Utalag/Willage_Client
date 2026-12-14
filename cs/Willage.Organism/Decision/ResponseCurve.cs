namespace Willage.Organism.Decision;

/// <summary>
/// Křivka odezvy 0 až 1 pro normovanou naléhavost potřeby (řez 5, fáze 5K).
/// Výchozí struktura je lineární identita; vyhodnocení ořezává vstup na 0 až 1.
/// </summary>
public readonly struct ResponseCurve
{
    /// <summary>Druh křivky; výchozí <see cref="ResponseCurveKind.Linear"/>.</summary>
    public ResponseCurveKind Kind { get; init; } = ResponseCurveKind.Linear;

    /// <summary>Exponent mocniny pro <see cref="ResponseCurveKind.Power"/>; musí být konečné číslo &gt; 0; výchozí 1.</summary>
    public double Exponent { get; init; } = 1;

    /// <summary>Střed logistiky v rozsahu 0 až 1 pro <see cref="ResponseCurveKind.Logistic"/>; výchozí 0,5.</summary>
    public double Midpoint { get; init; } = 0.5;

    /// <summary>Strmost logistiky; musí být konečné číslo &gt; 0; výchozí 10.</summary>
    public double Steepness { get; init; } = 10;

    /// <summary>Konstruktor pro výchozí lineární křivku a vlastní parametry.</summary>
    public ResponseCurve() { }

    /// <summary>Lineární křivka (identita).</summary>
    public static ResponseCurve Linear => new();

    /// <summary>Vytvoří mocninnou křivku; neplatný exponent odmítne výjimkou.</summary>
    /// <param name="exponent">Exponent větší než 0.</param>
    public static ResponseCurve PowerCurve(double exponent)
    {
        ValidatePowerExponent(exponent);
        return new ResponseCurve { Kind = ResponseCurveKind.Power, Exponent = exponent };
    }

    /// <summary>Vytvoří logistickou křivku normalizovanou na 0 a 1 v okrajích; neplatné parametry odmítne.</summary>
    /// <param name="midpoint">Střed v rozsahu 0 až 1.</param>
    /// <param name="steepness">Strmost větší než 0.</param>
    public static ResponseCurve LogisticCurve(double midpoint, double steepness)
    {
        ValidateLogistic(midpoint, steepness);
        return new ResponseCurve
        {
            Kind = ResponseCurveKind.Logistic,
            Midpoint = midpoint,
            Steepness = steepness,
        };
    }

    /// <summary>
    /// Projde vstup křivkou. Vstup se ořízne na 0 až 1; výstup je v tomto rozsahu.
    /// </summary>
    /// <param name="x">Normovaná naléhavost 0 až 1 (mimo rozsah se ořízne).</param>
    public double Evaluate(double x)
    {
        if (!double.IsFinite(x)) throw new ArgumentOutOfRangeException(nameof(x), x, "Vstup křivky odezvy musí být konečné číslo.");
        x = Math.Clamp(x, 0, 1);
        return Kind switch
        {
            ResponseCurveKind.Linear => x,
            ResponseCurveKind.Power => EvaluatePower(x),
            ResponseCurveKind.Logistic => EvaluateLogistic(x),
            _ => x,
        };
    }

    /// <summary>Ověří parametry křivky podle druhu; lineární křivka vždy projde.</summary>
    public void Validate()
    {
        switch (Kind)
        {
            case ResponseCurveKind.Linear:
                return;
            case ResponseCurveKind.Power:
                ValidatePowerExponent(Exponent);
                return;
            case ResponseCurveKind.Logistic:
                ValidateLogistic(Midpoint, Steepness);
                return;
            default:
                throw new ArgumentOutOfRangeException(nameof(Kind), Kind, "Neznámý druh křivky odezvy.");
        }
    }

    double EvaluatePower(double x)
    {
        ValidatePowerExponent(Exponent);
        return Math.Pow(x, Exponent);
    }

    double EvaluateLogistic(double x)
    {
        ValidateLogistic(Midpoint, Steepness);
        var m = Midpoint;
        var k = Steepness;
        static double Sigmoid(double t) => 1 / (1 + Math.Exp(-t));
        var denom = Sigmoid(k * (1 - m)) - Sigmoid(-k * m);
        if (!(denom > 0)) return x;
        var y = (Sigmoid(k * (x - m)) - Sigmoid(-k * m)) / denom;
        return Math.Clamp(y, 0, 1);
    }

    static void ValidatePowerExponent(double exponent)
    {
        if (!double.IsFinite(exponent) || exponent <= 0)
            throw new ArgumentOutOfRangeException(nameof(Exponent), exponent,
                "Exponent mocninné křivky musí být konečné číslo > 0.");
    }

    static void ValidateLogistic(double midpoint, double steepness)
    {
        if (!double.IsFinite(midpoint) || midpoint < 0 || midpoint > 1)
            throw new ArgumentOutOfRangeException(nameof(Midpoint), midpoint,
                "Střed logistické křivky musí být konečné číslo v rozsahu 0 až 1.");
        if (!double.IsFinite(steepness) || steepness <= 0)
            throw new ArgumentOutOfRangeException(nameof(Steepness), steepness,
                "Strmost logistické křivky musí být konečné číslo > 0.");
    }
}