namespace Willage.Sim.Jadro;

/// <summary>Statistika času tiků v milisekundách. <c>PodilNadPrahem</c> je podíl tiků nad prahem (0–1).</summary>
public readonly record struct SouhrnMereni(int Pocet, double PrumerMs, double MedianMs, double P95Ms, double MaxMs, double PrahMs, double PodilNadPrahem)
{
    public static SouhrnMereni Prazdny(double prahMs) => new(0, 0, 0, 0, 0, prahMs, 0);

    public override string ToString() =>
        Pocet == 0 ? "bez měření" :
        FormattableString.Invariant($"{Pocet} tiků: průměr {PrumerMs:0.0000} ms, medián {MedianMs:0.0000} ms, p95 {P95Ms:0.0000} ms, max {MaxMs:0.0000} ms, nad {PrahMs:0.#} ms {PodilNadPrahem * 100:0.0} %");
}
