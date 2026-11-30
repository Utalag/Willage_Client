namespace Willage.Gen.Eroze;

/// <summary>Zdroj eroze pro funkci světa: kolik metrů odebrat v bodě (≥ 0).</summary>
public interface IErozeSveta
{
    double Hloubka(double x, double y);
    /// <summary>Hrubá složka (E z mapy bez koryta) – podle ní klesá i hladina podzemní vody (krok 6b).</summary>
    double Hruba(double x, double y);
}

/// <summary>
/// Jemný detail jako funkce nad hrubou mapou (žádné dlaždice → žádné švy): E z uzlů (bilineárně / Catmull-Rom / B-spline, krok 6b) z periodických uzlů
/// ukotvených ve světě (i·krok) + zahloubení koryta podle vzdálenosti k úsekům uzel→příjemce. Šířka w = a·Q^0,5,
/// hloubka d = c·Q^0,4 (Leopold & Maddock 1953 [88]), profil d·(1 − t²)², t = vzdálenost/(w/2), přes úseky maximum.
/// </summary>
public sealed class ErozeSvetaFn : IErozeSveta
{
    private readonly MapaEroze _m; private readonly ParametryEroze _p;
    private readonly float[] _w, _d;    // polovina šířky a hloubka koryta v uzlu (0 = není koryto)
    private readonly double _px, _py;

    public ErozeSvetaFn(MapaEroze m, ParametryEroze p)
    {
        _m = m; _p = p; var t = m.T; _interp = Rozpoznej(p.InterpolaceE);
        _px = t.Nx * t.Krok; _py = t.Ny * t.Krok;
        _w = new float[t.N]; _d = new float[t.N];
        for (int k = 0; k < t.N; k++)
        {
            if ((m.Priznaky[k] & MapaEroze.Koryto) == 0 || m.Prijemce[k] < 0) continue;
            double q = Prutok(k) / 1000.0;   // m³/s
            var (sirka, hloubka) = Rozmer(p, q, t.Krok);
            _w[k] = (float)(0.5 * sirka); _d[k] = (float)hloubka;
        }
    }

    /// <summary>Šířka (celá, m) a hloubka (m) koryta pro průtok <paramref name="qM3s"/> (m³/s): w = min(krok, max(KorytoMinSirkaM, a·Q^0,5)), d = min(KorytoMaxHloubkaM, c·Q^0,4). Veřejné, aby ho znal i graf v UI (Gen-UI 10) – stejný vzorec, ne kopie.</summary>
    public static (double sirka, double hloubka) Rozmer(ParametryEroze p, double qM3s, double krok) =>
        (Math.Min(krok, Math.Max(p.KorytoMinSirkaM, p.KorytoA * Math.Sqrt(qM3s))), Math.Min(p.KorytoMaxHloubkaM, p.KorytoC * Math.Pow(qM3s, 0.4)));

    /// <summary>Průtok v uzlu (l/s).</summary>
    public double Prutok(int k) => _m.A[k] / 1e6 * _p.SpecifickyOdtokLsKm2;

    public double ErozeE(double x, double y)
    {
        var t = _m.T;
        double fx = PeriodickyPodklad.Zabal(x, _px) / t.Krok, fy = PeriodickyPodklad.Zabal(y, _py) / t.Krok;
        int i = (int)Math.Floor(fx), j = (int)Math.Floor(fy); double u = fx - i, v = fy - j;
        switch (_interp)
        {
            case Interpolace.Bilinearni:
            {
                double e00 = _m.E(t.K(i, j)), e10 = _m.E(t.K(i + 1, j)), e01 = _m.E(t.K(i, j + 1)), e11 = _m.E(t.K(i + 1, j + 1));
                return (e00 * (1 - u) + e10 * u) * (1 - v) + (e01 * (1 - u) + e11 * u) * v;
            }
            default:
            {
                Span<double> wu = stackalloc double[4], wv = stackalloc double[4];
                Vahy(_interp, u, wu); Vahy(_interp, v, wv);
                double e = 0;
                for (int b = 0; b < 4; b++)
                {
                    double r = 0;
                    for (int a = 0; a < 4; a++) r += wu[a] * _m.E(t.K(i - 1 + a, j - 1 + b));
                    e += wv[b] * r;
                }
                return e < 0 ? 0 : e;   // Catmull-Rom může překmitnout pod 0
            }
        }
    }

    public enum Interpolace { Bilinearni, CatmullRom, BSpline }
    private readonly Interpolace _interp;

    public static Interpolace Rozpoznej(string s) => s.ToLowerInvariant() switch
    {
        "catmullrom" => Interpolace.CatmullRom, "bspline" => Interpolace.BSpline, _ => Interpolace.Bilinearni,
    };

    /// <summary>Kubické váhy 4 uzlů (i − 1 … i + 2) pro t ∈ [0, 1).</summary>
    public static void Vahy(Interpolace m, double t, Span<double> w)
    {
        double t2 = t * t, t3 = t2 * t;
        if (m == Interpolace.CatmullRom)
        {
            w[0] = 0.5 * (-t3 + 2 * t2 - t); w[1] = 0.5 * (3 * t3 - 5 * t2 + 2);
            w[2] = 0.5 * (-3 * t3 + 4 * t2 + t); w[3] = 0.5 * (t3 - t2);
        }
        else
        {
            double s = 1 - t;
            w[0] = s * s * s / 6; w[1] = (3 * t3 - 6 * t2 + 4) / 6; w[2] = (-3 * t3 + 3 * t2 + 3 * t + 1) / 6; w[3] = t3 / 6;
        }
    }

    public double Koryto(double x, double y)
    {
        var t = _m.T; double s = t.Krok;
        double xs = PeriodickyPodklad.Zabal(x, _px), ys = PeriodickyPodklad.Zabal(y, _py);
        int i0 = (int)Math.Floor(xs / s), j0 = (int)Math.Floor(ys / s);
        double best = 0;
        for (int dj = -1; dj <= 2; dj++)
        for (int di = -1; di <= 2; di++)
        {
            int k = t.K(i0 + di, j0 + dj);
            if (_d[k] <= 0) continue;
            int dir = _m.Prijemce[k];
            double ax = (i0 + di) * s, ay = (j0 + dj) * s;            // nezabalené vůči bodu → bez švu
            double bx = ax + Torus.Dx[dir] * s, by = ay + Torus.Dy[dir] * s;
            int r = t.Soused(k, dir);
            double vx = bx - ax, vy = by - ay, l2 = vx * vx + vy * vy;
            double q = Math.Clamp(((xs - ax) * vx + (ys - ay) * vy) / l2, 0, 1);
            double dx = xs - (ax + q * vx), dy = ys - (ay + q * vy);
            // šířka a hloubka plynule mezi uzlem a příjemcem (příjemce mimo koryto → vlastní hodnoty)
            double hw = _w[k], hd = _d[k];
            if (_d[r] > 0) { hw += q * (_w[r] - hw); hd += q * (_d[r] - hd); }
            double tt = Math.Sqrt(dx * dx + dy * dy) / hw;
            if (tt >= 1) continue;
            double c = hd * (1 - tt * tt) * (1 - tt * tt);
            if (c > best) best = c;
        }
        return best;
    }

    public double Hloubka(double x, double y) => ErozeE(x, y) + Koryto(x, y);
    public double Hruba(double x, double y) => ErozeE(x, y);
}
