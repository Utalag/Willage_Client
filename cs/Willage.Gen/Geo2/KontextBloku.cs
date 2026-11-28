namespace Willage.Gen.Geo2;

/// <summary>Obdélník bloku v rovině xy [m], hranice včetně.</summary>
public readonly record struct OblastBloku(double X0, double Y0, double X1, double Y1)
{
    public static OblastBloku Ctverec(double ox, double oy, double strana) => new(ox, oy, ox + strana, oy + strana);
    public OblastBloku Rozsir(double m) => new(X0 - m, Y0 - m, X1 + m, Y1 + m);
    public bool Obsahuje(double x, double y) => x >= X0 && x <= X1 && y >= Y0 && y <= Y1;
}

/// <summary>
/// Tvar, zásobník nebo plocha, která si před výpočtem bloku postaví neměnná data (index, předpočtené uzly) pro oblast s okrajem (3.5).
/// Po přípravě MUSÍ být vláknově bezpečná bez zámků (3.6).
/// </summary>
/// <summary>K7: líná příprava pro <see cref="KontextBloku.Liny"/> – index se staví po dlaždicích s okrajem až při dotazu.</summary>
public interface IPripravaLine
{
    void PripravLine(double okrajM);
}

public interface IPripravaBloku
{
    void Priprav(OblastBloku oblastSOkrajem, int vlaken);
}

/// <summary>
/// Kontext bloku (kap. 3.5, K3): neměnný, postavený celý předem pro blok + okraj. Drží jednu chronologii pro všechna vlákna
/// (náhrada <c>GeologieCs.Klon()</c> na vlákno); tvary a plochy kontaktu si v <see cref="IPripravaBloku.Priprav"/> postaví index
/// těles po dlaždicích a předpočtené uzly. Okraj = Σ (R_max + η) přes kontakty + 1 uzel mřížky hranic (bod q′ kontaktu a uzly
/// nejbližšího bodu plochy leží v něm). Výsledek je bitově stejný jako chronologie bez kontextu.
/// </summary>
public sealed class KontextBloku : IGeologieGeo2
{
    public ChronologieGeo2 Chronologie { get; }
    public OblastBloku Oblast { get; }
    public double OkrajM { get; }
    public OblastBloku OblastSOkrajem => Oblast.Rozsir(OkrajM);
    /// <summary>Počet připravených objektů (tvary, zásobníky, plochy).</summary>
    public int Pripravenych { get; }
    private readonly VzorkovacGeo2 _v;

    private KontextBloku(ChronologieGeo2 c, OblastBloku o, double okraj, int pripravenych)
    {
        Chronologie = c; Oblast = o; OkrajM = okraj; Pripravenych = pripravenych; _v = new VzorkovacGeo2(c);
    }

    /// <summary>Okraj kontextu [m]: Σ (R_max + η) přes kontaktní pásma (prefix může obsahovat starší kontakt) + krok mřížky hranic.</summary>
    public static double Okraj(ChronologieGeo2 c, double krokMrizkyM)
    {
        double o = krokMrizkyM, bunka = 0;
        foreach (var e in c.Udalosti)
            if (e.Kontakt is KontaktniPasmo k)
            {
                o += k.RMaxM + k.Parametry.HloubkaVzorkuM;
                foreach (var p in k.Plochy) if (p is IPlochaSUzly u) bunka = Math.Max(bunka, u.OkrajBunkyM);
            }
        return o + Math.Max(0, bunka - krokMrizkyM); // K5: adaptivní kořen 1 m
    }

    public static KontextBloku Sestav(ChronologieGeo2 c, OblastBloku oblast, double krokMrizkyM, int vlaken = 0)
    {
        if (vlaken <= 0) vlaken = Environment.ProcessorCount;
        double okraj = Okraj(c, krokMrizkyM);
        var os = oblast.Rozsir(okraj);
        var hotovo = new HashSet<object>(ReferenceEqualityComparer.Instance);
        void P(object? x) { if (x is IPripravaBloku p && hotovo.Add(p)) p.Priprav(os, vlaken); }
        foreach (var e in c.Udalosti)
        {
            P(e.Tvar); P(e.Zasobnik);
            if (e.Kontakt is KontaktniPasmo k) foreach (var pl in k.Plochy) P(pl);
        }
        return new KontextBloku(c, oblast, okraj, hotovo.Count);
    }

    /// <summary>
    /// K7: líný kontext bez přípravy a bez omezení oblasti – plochy, kořeny a uzly se dopočtou a uloží při prvním dotazu
    /// (stejné funkce jako příprava, jen bez předpočtu). Pro řídké dotazy po celém světě (náhledy, body); chronologie musí být
    /// zkompilovaná s indexem bloku (<c>TovarnaE84(g, indexBloku: true)</c>); index těles se staví líně po dlaždicích
    /// (<see cref="IPripravaLine"/>). Výsledek ≡ kontext bloku (index nezávisí na oblasti, jen na tom, že obsahuje okolí dotazu).
    /// Paměť roste s dotazovanou plochou.
    /// </summary>
    public static KontextBloku Liny(ChronologieGeo2 c)
    {
        double okraj = Okraj(c, 1.0) + 1.0;
        var hotovo = new HashSet<object>(ReferenceEqualityComparer.Instance);
        foreach (var e in c.Udalosti)
            if (e.Tvar is IPripravaLine l && hotovo.Add(l)) l.PripravLine(okraj);
        return new(c, new OblastBloku(double.NegativeInfinity, double.NegativeInfinity, double.PositiveInfinity, double.PositiveInfinity), okraj, hotovo.Count);
    }

    public double Povrch(double x, double y) => _v.Povrch(x, y);
    public Vzorek Vzorek(double x, double y, double z) => _v.Vzorek(x, y, z);
    /// <summary>K3 cesta: <see cref="Vzorek"/> (Bod) v každé buňce. Reference a srovnání; výchozí je <see cref="Sloupec"/> z běhů.</summary>
    public void SloupecPoBodech(double x, double y, double z0, double krokZ, Span<Vzorek> cil) => _v.Sloupec(x, y, z0, krokZ, cil);
    public StavBodu Bod(double x, double y, double z, double zPov) => Chronologie.Bod(x, y, z, zPov);

    [ThreadStatic] private static List<Beh>? t_behy;

    /// <summary>K4: běhy sloupce přes [0, zMax) (1.7, 3.3) – segmentace s body zlomu, vzorkování nejistých oblastí po t_det/2 a půlení na ε.</summary>
    public void Behy(double x, double y, double zMax, List<Beh> cil) => SloupecGeo2.Behy(Chronologie, x, y, Povrch(x, y), zMax, cil);

    /// <summary>
    /// Mřížka sloupce (výchozí od Jana t1043u = z běhů K4, 3.4): buňka = běh přes střed, u hranice (±ε) rozhodne Bod.
    /// Výsledek ≡ <see cref="SloupecPoBodech"/> mimo tětivy &lt; t_det.
    /// </summary>
    public void Sloupec(double x, double y, double z0, double krokZ, Span<Vzorek> cil)
    {
        double zPov = Povrch(x, y), zMax = z0 + cil.Length * krokZ;
        var b = t_behy ??= new();
        SloupecGeo2.Behy(Chronologie, x, y, zPov, Math.Max(zMax, 1e-9), b);
        if (b.Count == 0) { for (int k = 0; k < cil.Length; k++) cil[k] = Chronologie.Vzorek(x, y, z0 + (k + 0.5) * krokZ, zPov); return; }
        var c = Chronologie;
        Rasterizace.DoMrizky(b, z0, krokZ, cil, z => c.Vzorek(x, y, z, zPov));
    }
}
