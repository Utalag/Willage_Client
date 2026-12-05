using System.Diagnostics;

namespace Willage.Sim.Jadro;

/// <summary>
/// Měřič času tiku (ms na tik). Ukládá jednotlivé vzorky, ze kterých <see cref="Souhrn"/> spočítá průměr, medián, p95, maximum
/// a podíl tiků nad prahem (výchozí 4 ms = strop z PROP simulace vesnice). Není vláknově bezpečný.
/// </summary>
public sealed class MericiCasuTiku
{
    public const double VychoziPrahMs = 4.0;

    readonly List<double> _vzorky = new();

    public MericiCasuTiku(double prahMs = VychoziPrahMs)
    {
        KonfiguraceHodin.OverKladne(prahMs, nameof(prahMs));
        PrahMs = prahMs;
    }

    public double PrahMs { get; }
    public int Pocet => _vzorky.Count;

    /// <summary>Ukládání vzorků (vypnout při měření alokací v tik u, aby <see cref="Skonci"/> nealokovalo).</summary>
    public bool UkladaVzorky { get; set; } = true;

    /// <summary>Začátek měření (časová značka <see cref="Stopwatch"/>).</summary>
    public static long Zacni() => Stopwatch.GetTimestamp();

    /// <summary>Konec měření: zapíše a vrátí ms od <paramref name="zacatek"/>.</summary>
    public double Skonci(long zacatek)
    {
        double ms = Stopwatch.GetElapsedTime(zacatek).TotalMilliseconds;
        if (UkladaVzorky) _vzorky.Add(ms);
        return ms;
    }

    /// <summary>Zapíše hotový vzorek (ms), například pro testy nebo import.</summary>
    public void Zapis(double ms)
    {
        if (!double.IsFinite(ms) || ms < 0) throw new ArgumentOutOfRangeException(nameof(ms), ms, "čas musí být konečný a nezáporný");
        _vzorky.Add(ms);
    }

    public void Vymaz() => _vzorky.Clear();

    public SouhrnMereni Souhrn()
    {
        int n = _vzorky.Count;
        if (n == 0) return SouhrnMereni.Prazdny(PrahMs);
        var s = _vzorky.ToArray();
        Array.Sort(s);
        double soucet = 0; int nad = 0;
        foreach (var v in s) { soucet += v; if (v > PrahMs) nad++; }
        double median = n % 2 == 1 ? s[n / 2] : (s[n / 2 - 1] + s[n / 2]) / 2.0;
        // p95 metodou nejbližší pozice: nejmenší vzorek, pod kterým je aspoň 95 % tiků
        int i95 = Math.Min(n - 1, (int)Math.Ceiling(0.95 * n) - 1);
        return new SouhrnMereni(n, soucet / n, median, s[i95], s[n - 1], PrahMs, nad / (double)n);
    }
}
