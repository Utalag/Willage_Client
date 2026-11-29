using Willage.Gen.Data;
using Willage.Gen.Sum;

namespace Willage.Gen.Svet;

/// <summary>Sloupec rozhraní 2.2 (bez hranic a hladiny – ty má geologie a voda).</summary>
public sealed record SloupecSveta(double PovrchM, int Biom, double[] BiomVahy, List<(int id, double podil)> Horniny, double Masiv, int Sopka);

/// <summary>
/// Port scripts/v1/svet_fn.gd (krok 2): funkce světa I – povrch, biomy, horniny, sopky. Čistá funkce v metrech (double).
/// Pořadí stavby jako v GDScriptu: klima → mapa biomů → reliéf → masiv → sopky → mapa hornin.
/// </summary>
public sealed class SvetFn
{
    public const int Hornatina = 3, Sopecna = 4, Vzduch = 0;
    public ParametrySveta P { get; }
    public long Sd { get; }
    public double SloupecM, NeutralM, SvetM, StropPovrchuM, Hladkost;
    public HashSveta H { get; }
    public Sumy Sumy { get; } = new();
    public MapaBiomu Biomy { get; }
    public Relief Relief { get; }
    public Masiv Masiv { get; }
    public Sopky Sopky { get; }
    public MapaHornin Horniny { get; }
    public string KlimaId { get; } = "mirne";
    /// <summary>Krok 6: eroze světa (hrubá mapa + koryta). null = vypnuto (výchozí); uplatní se jen v povrchu s detaily, tvar (VyskaTvar) nemění.</summary>
    public Willage.Gen.Eroze.IErozeSveta? Eroze { get; set; }
    /// <summary>Krok 6b/6c: moře a sklon kontinentu (p.More nebo p.VseKrok06 – od 6d výchozí), jinak null.</summary>
    public MoreSklon? More { get; }
    /// <summary>Krok 6b: velké pánve (p.Panve), jinak null.</summary>
    public Panve? Panve { get; }

    public SvetFn(ParametrySveta p, DataSveta data)
    {
        P = p; Sd = p.Seed; H = new HashSveta(Sd);
        SloupecM = p.SloupecM; NeutralM = SloupecM * 0.5; SvetM = p.SvetMaxM;
        StropPovrchuM = SloupecM - p.SopkaRezervaM; Hladkost = p.StropPovrchuHladkostM;
        if (p.Klima == "ze_seedu") throw new NotSupportedException("klima=ze_seedu není přeneseno do C# (výchozí svět ho nepoužívá)");
        var (podle, _) = KlimaPresety.Nacti(data.KlimaPresety);
        if (podle.TryGetValue(p.Klima, out var pr)) KlimaId = p.Klima; else pr = podle["mirne"];
        KlimaPresety.Uplatni(p, pr);
        Biomy = new MapaBiomu(p, H, SvetM);
        Relief = new Relief(p, Sd);
        Masiv = new Masiv(p, Sd, Sumy);
        Sopky = new Sopky(p, H, Biomy, (x, y, w) => VyskaBezSopek(x, y, w, true), Relief, SvetM, StropPovrchuM);
        Horniny = new MapaHornin(p, H, SvetM);
        if (p.More || p.VseKrok06) More = new MoreSklon(p, Sd, H);
        if (p.Panve || p.VseKrok06) Panve = new Panve(p, H, More);
    }

    public double[] Vahy(double x, double y) => Biomy.Vahy(x, y);

    public double VyskaBezSopek(double x, double y, double[] w, bool detaily) => VyskaBezSopek(NeutralM, Relief, Masiv, x, y, w, detaily);

    /// <summary>Povrch bez sopek z vah biomů: neutrální výška + vážený reliéf biomů + masiv a podhůří. Statická, aby ji referenční řez masivem v UI (Gen-UI 10) volal bez stavby celého světa – stejný vzorec, ne kopie.</summary>
    public static double VyskaBezSopek(double neutralM, Relief relief, Masiv masiv, double x, double y, double[] w, bool detaily)
    {
        double h = neutralM;
        for (int t = 0; t < 5; t++) if (w[t] > 0.0) h += w[t] * relief.Rel(t, x, y);
        double wm = masiv.Vaha(w[Hornatina]);
        if (wm > 0.0)
        {
            h += wm * masiv.H(x, y, detaily);
            h += 4.0 * wm * (1.0 - wm) * masiv.PodAmp * masiv.PodNoise.Noise2D(x, y);
        }
        return h;
    }

    private double Smin(double h) => Smin(h, StropPovrchuM, Hladkost);

    /// <summary>Měkký strop povrchu: min(h, c) − k·ln(1 + e^(−|h − c|/k)). Veřejné, aby ho znal i referenční řez sopky v UI (Gen-UI 10) – stejný vzorec, ne kopie.</summary>
    public static double Smin(double h, double c, double k)
    {
        double m = Gd.Minf(h, c);
        return m - k * Math.Log(1.0 + Math.Exp(-Math.Abs(h - c) / k));
    }

    public double Vyska(double x, double y) => VyskaW(x, y, Vahy(x, y), true);
    public double VyskaTvar(double x, double y) => VyskaW(x, y, Vahy(x, y), false);
    /// <summary>Krok 6b: povrch s detaily bez eroze světa (stejné jako Vyska, když je eroze vypnutá).</summary>
    public double VyskaBezEroze(double x, double y) => VyskaW(x, y, Vahy(x, y), true, false);

    public double VyskaW(double x, double y, double[] w, bool detaily = true, bool eroze = true)
    {
        double h = VyskaBezSopek(x, y, w, detaily);
        var s = Sopky.Seznam;
        for (int i = 0; i < s.Count; i++)
        {
            double dx = x - s[i].X, dy = y - s[i].Y, r2 = dx * dx + dy * dy;
            if (r2 < s[i].R * s[i].R) h += Sopky.Kuzel(i, Math.Sqrt(r2));
        }
        if (More != null) h = More.Aplikuj(x, y, h, NeutralM);
        if (Panve != null) h += Panve.Posun(x, y);
        h = Smin(h);
        if (detaily && eroze && Eroze != null) h -= Eroze.Hloubka(x, y);
        return h;
    }

    /// <summary>
    /// <c>VyskaW(x, y, w, true)</c> (návrat) a <c>VyskaW(x, y, w, false)</c> (<paramref name="tvar"/> = <see cref="VyskaTvar"/>) v jednom průchodu:
    /// reliéf, šum masivu, podhůří, sopky, moře a pánve se počítají jednou. Pro každou z obou cest stejné pořadí operací jako <see cref="VyskaW"/>, výsledek bitově stejný.
    /// </summary>
    public double VyskaPlnaATvar(double x, double y, double[] w, out double tvar)
    {
        double hs = NeutralM;
        for (int t = 0; t < 5; t++) if (w[t] > 0.0) hs += w[t] * Relief.Rel(t, x, y);
        double hT = hs, hP = hs;
        double wm = Masiv.Vaha(w[Hornatina]);
        if (wm > 0.0)
        {
            double mP = Masiv.HObe(x, y, out double mT);
            hT += wm * mT; hP += wm * mP;
            double pod = 4.0 * wm * (1.0 - wm) * Masiv.PodAmp * Masiv.PodNoise.Noise2D(x, y);
            hT += pod; hP += pod;
        }
        var s = Sopky.Seznam;
        for (int i = 0; i < s.Count; i++)
        {
            double dx = x - s[i].X, dy = y - s[i].Y, r2 = dx * dx + dy * dy;
            if (r2 < s[i].R * s[i].R) { double kz = Sopky.Kuzel(i, Math.Sqrt(r2)); hT += kz; hP += kz; }
        }
        if (More != null) More.Aplikuj2(x, y, hT, hP, NeutralM, out hT, out hP);
        if (Panve != null) { double pp = Panve.Posun(x, y); hT += pp; hP += pp; }
        hT = Smin(hT); hP = Smin(hP);
        if (Eroze != null) hP -= Eroze.Hloubka(x, y);
        tvar = hT;
        return hP;
    }

    /// <summary>Index sopky, v jejímž úpatí bod leží (poslední vyhrává), jinak −1.</summary>
    public int SopkaV(double x, double y)
    {
        int r = -1; var s = Sopky.Seznam;
        for (int i = 0; i < s.Count; i++)
            if ((x - s[i].X) * (x - s[i].X) + (y - s[i].Y) * (y - s[i].Y) < s[i].R * s[i].R) r = i;
        return r;
    }

    public SloupecSveta Sloupec(double x, double y)
    {
        var w = Vahy(x, y);
        int biom = 0; for (int t = 0; t < 5; t++) if (w[t] > w[biom]) biom = t;
        var hr = Horniny.Horniny(x, y, w);
        if (hr.Count > P.Zastupcu)
        {
            hr = hr.GetRange(0, P.Zastupcu);
            double sm = 0.0; foreach (var e in hr) sm += e.podil;
            hr = hr.Select(e => (e.id, e.podil / sm)).ToList();
        }
        return new SloupecSveta(VyskaW(x, y, w), biom, w, hr, Masiv.Vaha(w[Hornatina]), SopkaV(x, y));
    }
}
