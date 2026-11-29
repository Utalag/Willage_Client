namespace Willage.Gen.Api.Ilustrace;

/// <summary>
/// Gen-UI 10 (M0 Rozměry): čistá geometrie rozvinuté plochy planety. Mapa se chová jako torus (levý ↔ pravý a horní ↔ dolní okraj na sebe navazují),
/// ale zobrazuje se jako obdélník v poměru X : Y s mřížkou bloků po <c>BlokM</c>. Všechny polohy jsou zlomky 0–1 obdélníku (počátek vlevo nahoře),
/// takže nezávisí na Godotu ani na generovaném světě.
/// </summary>
public static class PlochaSchema
{
    public const int MaxCarMrizky = 64;

    /// <summary>Kolik celých bloků se vejde do rozměru (zbytek se neukazuje).</summary>
    public static int Bloku(double rozmerM, double blokM) => blokM > 0 && rozmerM > 0 ? (int)Math.Floor(rozmerM / blokM + 1e-9) : 0;

    /// <summary>Po kolika blocích se kreslí čára mřížky tak, aby jich nebylo víc než <paramref name="maxCar"/> (1 = každá hranice bloku).</summary>
    public static int KrokCar(int bloku, int maxCar = MaxCarMrizky) => bloku <= maxCar ? 1 : (int)Math.Ceiling(bloku / (double)maxCar);

    /// <summary>Největší obdélník v poměru X : Y vložený na střed do plochy <paramref name="sirka"/> × <paramref name="vyska"/>.</summary>
    public static (double X, double Y, double W, double H) Vloz(double xM, double yM, double sirka, double vyska)
    {
        xM = Math.Max(xM, 1); yM = Math.Max(yM, 1);
        double k = Math.Min(sirka / xM, vyska / yM), w = xM * k, h = yM * k;
        return ((sirka - w) / 2, (vyska - h) / 2, w, h);
    }

    /// <summary>Polohy čar mřížky podél osy jako zlomky 0–1 (každá <paramref name="krok"/>-tá hranice bloku; krok 0 = automaticky podle <see cref="KrokCar"/>).</summary>
    public static List<double> Cary(double rozmerM, double blokM, int krok = 0)
    {
        int n = Bloku(rozmerM, blokM); if (krok <= 0) krok = KrokCar(n);
        var r = new List<double>();
        for (int i = 0; i <= n; i += krok) r.Add(i * blokM / rozmerM);
        return r;
    }

    /// <summary>Podíl rozměru, který zabírá počítaný svět <paramref name="svetM"/> (od levého horního rohu; nejvýš celý rozměr).</summary>
    public static (double u, double v) PodilSveta(double xM, double yM, double svetM) => (Math.Clamp(svetM / Math.Max(xM, 1), 0, 1), Math.Clamp(svetM / Math.Max(yM, 1), 0, 1));

    /// <summary>Začáteční blok jako zlomky obdélníku (x, y, šířka, výška); mimo plochu se ořízne.</summary>
    public static (double X, double Y, double W, double H) StartBlok(double xM, double yM, double blokM, double startX, double startY)
    {
        double w = blokM / Math.Max(xM, 1), h = blokM / Math.Max(yM, 1), x = Math.Clamp(startX * w, 0, 1), y = Math.Clamp(startY * h, 0, 1);
        return (x, y, Math.Min(w, 1 - x), Math.Min(h, 1 - y));
    }

    /// <summary>Polohy značek navazování okrajů (zlomky 0–1): stejné pro levý a pravý okraj (svisle) i horní a dolní (vodorovně).</summary>
    public static readonly double[] ZnackyOkraju = { 0.25, 0.5, 0.75 };

    /// <summary>Texty pod plochou: kolik bloků se vejde na planetu, hustota mřížky, výška sloupce, počítaný svět, začáteční blok a navazování okrajů.</summary>
    public static string[] Souhrn(double xM, double yM, double blokM, double sloupecM, double svetM, double startX, double startY)
    {
        string C(double v) => Konfigurator.FormatyUi.Cislo(v);
        int bx = Bloku(xM, blokM), by = Bloku(yM, blokM), kx = KrokCar(bx), ky = KrokCar(by);
        return new[]
        {
            $"Planeta {C(xM)} × {C(yM)} m = {C(bx)} × {C(by)} bloků po {C(blokM)} m ({C((double)bx * by)} bloků)",
            kx == 1 && ky == 1 ? "Mřížka: každá hranice bloku" : $"Mřížka je zhuštěná: jedna čára = {kx} × {ky} bloků",
            $"Sloupec: výška {C(sloupecM)} m ({(blokM > 0 ? C(sloupecM / blokM * 100) : "–")} % šířky bloku)",
            $"Počítaný svět nejvýš {C(svetM)} m = {C(Bloku(svetM, blokM))} × {C(Bloku(svetM, blokM))} bloků (žlutě)",
            $"Začáteční blok [{C(startX)}, {C(startY)}] (červeně)",
            "Šipky na okrajích: levý ↔ pravý a horní ↔ dolní okraj na sebe navazují (planeta je torus, zobrazená rozvinutě)",
        };
    }
}
