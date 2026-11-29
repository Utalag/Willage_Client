namespace Willage.Gen.Api.Ilustrace;

/// <summary>Gen-UI 10: bod torusu v obrazovce (sx, sy v jednotkách „největší poloměr = 1“, hloubka a zda je plocha otočená k pozorovateli).</summary>
public readonly record struct BodTorusu(double Sx, double Sy, double Hloubka, bool Predni);

/// <summary>Jedno políčko povrchu torusu k vykreslení: 4 rohy, stínování 0–1 (podle normály) a hloubka pro řazení.</summary>
public sealed record PolickoTorusu(BodTorusu A, BodTorusu B, BodTorusu C, BodTorusu D, double Stin, double Hloubka);

/// <summary>Úsek čáry mřížky bloků po povrchu (a, b) – jen přední strana se kreslí plně. <paramref name="Osa"/>: 0 = čára bloků podél X, 1 = podél Y.</summary>
public sealed record UsekMrizky(BodTorusu A, BodTorusu B, int Osa);

/// <summary>
/// Gen-UI 10 (M0 Rozměry): čistá geometrie pevného referenčního torusu natáhnutého podle rozměru planety X × Y a mřížky bloků po <c>BlokM</c>.
/// Nezávisí na generovaném světě ani na Godotu. Torus je v ose Z, otočený o <see cref="Naklon"/> kolem X; velký poloměr R ∝ X, malý r ∝ Y
/// (poměr R : r = X : Y, aby nešel torus do sebe, je r nejvýš 0,85·R). Souřadnice u (kolem velkého kruhu) odpovídá ose X planety, v (kolem trubice) ose Y.
/// </summary>
public static class TorusSchema
{
    public const double Naklon = 1.0;   // rad ≈ 57°
    public const int MaxCarMrizky = 64;

    /// <summary>Kolik celých bloků se vejde do rozměru (zbytek se neukazuje).</summary>
    public static int Bloku(double rozmerM, double blokM) => blokM > 0 && rozmerM > 0 ? (int)Math.Floor(rozmerM / blokM + 1e-9) : 0;

    /// <summary>Po kolika blocích se kreslí čára mřížky tak, aby jich nebylo víc než <paramref name="maxCar"/> (1 = každá hranice bloku).</summary>
    public static int KrokCar(int bloku, int maxCar = MaxCarMrizky) => bloku <= maxCar ? 1 : (int)Math.Ceiling(bloku / (double)maxCar);

    /// <summary>Poloměry (R, r) torusu v jednotkách, aby největší poloměr R + r = 1.</summary>
    public static (double R, double r) Polomery(double xM, double yM)
    {
        xM = Math.Max(xM, 1); yM = Math.Max(yM, 1);
        double r = Math.Min(yM / xM, 0.85); // poměr r / R
        return (1 / (1 + r), r / (1 + r));
    }

    // Pozorovatel je nad torusem a trochu před ním: směr k pozorovateli (0, -sin, cos), nahoru na obrazovce (0, cos, sin).
    static (double sx, double sy, double hloubka) Promitni(double x, double y, double z) =>
        (x, -(y * Math.Cos(Naklon) + z * Math.Sin(Naklon)), -y * Math.Sin(Naklon) + z * Math.Cos(Naklon));

    // u = 0 je uprostřed přední strany (osa X planety jde doprava), v = 0 je mírně pod vnějším rovníkem trubice (osa Y jde přes horní stranu).
    static (double a, double b) Uhly(double u, double v) => (2 * Math.PI * (u - 0.25), 2 * Math.PI * v - Math.PI / 6);

    /// <summary>Bod povrchu: u, v ∈ [0, 1] (část obvodu), polomery z <see cref="Polomery"/>.</summary>
    public static BodTorusu Bod(double u, double v, double R, double r)
    {
        var (a, b) = Uhly(u, v);
        double rr = R + r * Math.Cos(b);
        var (sx, sy, h) = Promitni(rr * Math.Cos(a), rr * Math.Sin(a), r * Math.Sin(b));
        var (_, _, nh) = Promitni(Math.Cos(b) * Math.Cos(a), Math.Cos(b) * Math.Sin(a), Math.Sin(b));
        return new BodTorusu(sx, sy, h, nh > 0);
    }

    static double Stin(double u, double v)
    {
        var (a, b) = Uhly(u, v);
        var (nx, ny, nh) = Promitni(Math.Cos(b) * Math.Cos(a), Math.Cos(b) * Math.Sin(a), Math.Sin(b));
        double d = nx * -0.35 + -ny * 0.5 + nh * 0.8;   // světlo zleva shora
        return Math.Clamp(0.5 + 0.5 * d, 0, 1);
    }

    /// <summary>Povrch jako políčka <paramref name="nu"/> × <paramref name="nv"/> (jen přední strana), seřazená od zadní k přední.</summary>
    public static List<PolickoTorusu> Povrch(double xM, double yM, int nu = 72, int nv = 28) => Oblast(xM, yM, 0, 1, 0, 1, nu, nv, jenPredni: true);

    /// <summary>Oblast povrchu u ∈ [u0, u1], v ∈ [v0, v1] (např. počítaný svět nebo začáteční blok) jako políčka; hodnoty se ořežou na 0–1.</summary>
    public static List<PolickoTorusu> Oblast(double xM, double yM, double u0, double u1, double v0, double v1, int nu, int nv, bool jenPredni = true)
    {
        var (R, r) = Polomery(xM, yM);
        u0 = Math.Clamp(u0, 0, 1); u1 = Math.Clamp(u1, u0, 1); v0 = Math.Clamp(v0, 0, 1); v1 = Math.Clamp(v1, v0, 1);
        var res = new List<PolickoTorusu>();
        for (int i = 0; i < nu; i++)
            for (int j = 0; j < nv; j++)
            {
                double a0 = u0 + (u1 - u0) * i / nu, a1 = u0 + (u1 - u0) * (i + 1) / nu, b0 = v0 + (v1 - v0) * j / nv, b1 = v0 + (v1 - v0) * (j + 1) / nv;
                var p = new PolickoTorusu(Bod(a0, b0, R, r), Bod(a1, b0, R, r), Bod(a1, b1, R, r), Bod(a0, b1, R, r), Stin((a0 + a1) / 2, (b0 + b1) / 2), 0);
                double h = (p.A.Hloubka + p.B.Hloubka + p.C.Hloubka + p.D.Hloubka) / 4;
                bool predni = (p.A.Predni ? 1 : 0) + (p.B.Predni ? 1 : 0) + (p.C.Predni ? 1 : 0) + (p.D.Predni ? 1 : 0) >= 3;
                if (jenPredni && !predni) continue;
                res.Add(p with { Hloubka = h });
            }
        res.Sort((a, b) => a.Hloubka.CompareTo(b.Hloubka));
        return res;
    }

    /// <summary>Čáry mřížky bloků: podél obou os, každá <paramref name="krokX"/>-tá / <paramref name="krokY"/>-tá hranice bloku, hustě navzorkované po povrchu.</summary>
    public static List<UsekMrizky> Mrizka(double xM, double yM, double blokM, int krokX = 0, int krokY = 0, int vzorku = 48)
    {
        var (R, r) = Polomery(xM, yM);
        int bx = Bloku(xM, blokM), by = Bloku(yM, blokM);
        if (krokX <= 0) krokX = KrokCar(bx); if (krokY <= 0) krokY = KrokCar(by);
        var res = new List<UsekMrizky>();
        double sirkaX = bx * blokM / xM, sirkaY = by * blokM / yM;   // zbytek (neceločíselný) na konci osy zůstane bez mřížky
        for (int i = 0; i <= bx; i += krokX)          // čáry u = konst (probíhá v)
            for (int k = 0; k < vzorku; k++)
                res.Add(new UsekMrizky(Bod(i * blokM / xM, (double)k / vzorku * sirkaY, R, r), Bod(i * blokM / xM, (double)(k + 1) / vzorku * sirkaY, R, r), 0));
        for (int j = 0; j <= by; j += krokY)          // čáry v = konst (probíhá u)
            for (int k = 0; k < vzorku * 2; k++)
                res.Add(new UsekMrizky(Bod((double)k / (vzorku * 2) * sirkaX, j * blokM / yM, R, r), Bod((double)(k + 1) / (vzorku * 2) * sirkaX, j * blokM / yM, R, r), 1));
        return res;
    }

    /// <summary>Podíl obvodu torusu (u, v), který zabírá počítaný svět <paramref name="svetM"/> (nejvýš celý obvod).</summary>
    public static (double u, double v) PodilSveta(double xM, double yM, double svetM) => (Math.Clamp(svetM / Math.Max(xM, 1), 0, 1), Math.Clamp(svetM / Math.Max(yM, 1), 0, 1));

    /// <summary>Texty pod náhledem: kolik bloků se vejde na planetu, hustota mřížky, výška sloupce, počítaný svět a začáteční blok.</summary>
    public static string[] Souhrn(double xM, double yM, double blokM, double sloupecM, double svetM, double startX, double startY)
    {
        string C(double v) => Konfigurator.FormatyUi.Cislo(v);
        int bx = Bloku(xM, blokM), by = Bloku(yM, blokM), kx = KrokCar(bx), ky = KrokCar(by);
        var radky = new List<string>
        {
            $"Planeta {C(xM)} × {C(yM)} m = {C(bx)} × {C(by)} bloků po {C(blokM)} m ({C((double)bx * by)} bloků)",
            kx == 1 && ky == 1 ? "Mřížka: každá hranice bloku" : $"Mřížka je zhuštěná: jedna čára = {kx} × {ky} bloků",
            $"Sloupec: výška {C(sloupecM)} m ({(blokM > 0 ? C(sloupecM / blokM * 100) : "–")} % šířky bloku)",
            $"Počítaný svět nejvýš {C(svetM)} m = {C(Bloku(svetM, blokM))} × {C(Bloku(svetM, blokM))} bloků (žlutě)",
            $"Začáteční blok [{C(startX)}, {C(startY)}] (červeně)",
        };
        return radky.ToArray();
    }
}
