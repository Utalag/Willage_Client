namespace Willage.Gen.Api.Ilustrace;

/// <summary>Gen-UI 9: zjednodušený odtok na výřezu (D8 nejstrmější spád, akumulace plochy) a krok „stream power“ eroze E = K · A^m · S · dt. Jen pro ilustraci.</summary>
public static class TokyVyrezu
{
    static readonly (int dx, int dy, double d)[] Sousede =
    {
        (-1, 0, 1), (1, 0, 1), (0, -1, 1), (0, 1, 1), (-1, -1, 1.41421356), (1, -1, 1.41421356), (-1, 1, 1.41421356), (1, 1, 1.41421356),
    };

    /// <summary>Příjemce odtoku pro každou buňku (-1 = výlev mimo výřez / prohlubeň) a sklon k němu.</summary>
    public static (int[] prijemce, double[] sklon) Spad(Vyrez v)
    {
        var rec = new int[v.H.Length]; var sk = new double[v.H.Length];
        for (int y = 0; y < v.M; y++)
            for (int x = 0; x < v.N; x++)
            {
                int i = v.Index(x, y); rec[i] = -1; double best = 0;
                foreach (var (dx, dy, d) in Sousede)
                {
                    int nx = x + dx, ny = y + dy;
                    if (!v.Uvnitr(nx, ny)) continue;
                    double s = (v.H[i] - v.H[v.Index(nx, ny)]) / (d * v.KrokM);
                    if (s > best) { best = s; rec[i] = v.Index(nx, ny); }
                }
                sk[i] = best;
            }
        return (rec, sk);
    }

    /// <summary>Plocha povodí v m² (každá buňka přispívá srážkami × plocha buňky).</summary>
    public static double[] Plocha(Vyrez v, int[] rec, double srazky = 1)
    {
        var a = new double[v.H.Length]; double bunka = v.KrokM * v.KrokM * srazky;
        var poradi = Enumerable.Range(0, v.H.Length).OrderByDescending(i => v.H[i]).ToArray();
        foreach (int i in poradi) a[i] += bunka;
        foreach (int i in poradi) if (rec[i] >= 0) a[rec[i]] += a[i];
        return a;
    }

    /// <summary>Jeden běh eroze: <paramref name="kroku"/> kroků po <paramref name="dtRoku"/>, celková ztráta v buňce nejvýš <paramref name="maxM"/>. Vrací eroze (m) po buňkách.</summary>
    public static float[] Erodu(Vyrez v, double k, double m, int kroku, double dtRoku, double maxM, double srazky = 1)
    {
        var celkem = new float[v.H.Length];
        for (int krok = 0; krok < kroku; krok++)
        {
            var (rec, sk) = Spad(v); var a = Plocha(v, rec, srazky);
            for (int i = 0; i < v.H.Length; i++)
            {
                if (rec[i] < 0) continue;
                double e = k * Math.Pow(a[i], m) * sk[i] * dtRoku;
                e = Math.Min(e, Math.Max(0, maxM - celkem[i]));
                e = Math.Min(e, (v.H[i] - v.H[rec[i]]) * 0.5);   // nepodříznout pod příjemce
                if (e <= 0) continue;
                v.H[i] -= (float)e; celkem[i] += (float)e;
            }
        }
        return celkem;
    }
}
