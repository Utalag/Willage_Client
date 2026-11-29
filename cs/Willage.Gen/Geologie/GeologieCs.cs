using Willage.Gen.Data;
using Willage.Gen.Jadro;
using Willage.Gen.Svet;

namespace Willage.Gen.Geologie;

/// <summary>
/// IGeologie nativně v C# (krok 5): funkce světa kroků 1–3 bez Godotu. Nahrazuje most GeologieGd (ten zůstává jako reference).
/// Instance není vláknově bezpečná (cache útvarů); pro paralelní běh jedna instance na vlákno.
/// </summary>
public sealed class GeologieCs : IGeologie
{
    public SvetFn Svet { get; }
    public GeoVrstvy Geo { get; }
    private const double C = GeologyGridConstants.CellM;

    private readonly DataSveta _d;

    /// <summary>Zdroj sloupců GEO2 (běhy sloupce), sdílený klony.</summary>
    public SloupceGeo2 Geo2 { get; }

    public GeologieCs(ParametrySveta p, DataSveta d)
    {
        _d = d;
        Svet = new SvetFn(p, d);
        Geo = new GeoVrstvy(Svet, d);
        Geo2 = new SloupceGeo2(Svet, d);
    }

    private GeologieCs(SvetFn s, DataSveta d, SloupceGeo2 g2) { _d = d; Svet = s; Geo = new GeoVrstvy(s, d); Geo2 = g2; }
    private GeologieCs(SvetFn s, DataSveta d) { _d = d; Svet = s; Geo = new GeoVrstvy(s, d); Geo2 = new SloupceGeo2(s, d); }

    /// <summary>Instance pro další vlákno: sdílí neměnnou funkci světa (SvetFn) a zdroj GEO2, vlastní keše útvarů.</summary>
    public GeologieCs Klon() => new(Svet, _d, Geo2);

    /// <summary>
    /// G-6 dluh: geologie nad kopií funkce světa s erozí (SvetFn.SErozi); vrstvy a útvary se staví znovu nad eroduvaným povrchem (prázdné keše),
    /// instance, na které se volá, se nemění (výstup M3 zůstává bez eroze).
    /// </summary>
    public GeologieCs SErozi(Willage.Gen.Eroze.IErozeSveta? eroze) => new(Svet.SErozi(eroze), _d);

    public double Povrch(double x, double y) => Svet.Vyska(x, y);
    public byte[] Sloupec(double x, double y) => Geo2.Sloupec(x, y);

    /// <summary>G-6: sloupec s izolací pro náhled M3 (filtr podle události GEO2). Hra ani klíče to nečtou.</summary>
    public byte[] SloupecRezim(double x, double y, RezimIzolace rezim) => Geo2.SloupecRezim(x, y, rezim);

    /// <summary>
    /// Materiál nejvyšší pevné buňky sloupce. Buňka k je pevná, když její střed (k + 0,5)·C leží nejvýš na povrchu (jako ve sloupci GEO2), takže
    /// nejvyšší pevná je k = ⌊p / C − 0,5⌋. Dřív se bral střed buňky, ve které povrch leží: v dolní polovině buňky je střed nad povrchem = vzduch
    /// (G-6 dluh: ~23 % bodů světa vracelo 0 místo horniny).
    /// </summary>
    public int MaterialPovrchu(double x, double y)
    {
        double p = Svet.Vyska(x, y);
        int k = (int)Math.Floor(p / C - 0.5);
        if (k < 0) return 0;                                  // povrch pod středem první buňky: žádná pevná buňka
        return Geo2.Material(x, y, (k + 0.5) * C);
    }

    public double VyskaTvar(double x, double y) => Svet.VyskaTvar(x, y);
    public bool Mince82(double x, double y) => Geo.Mince.Sila(x, y) >= 0.5;
    public double Mince82Sila(double x, double y) => Geo.Mince.Sila(x, y);

    public double PovrchBezEroze(double x, double y) => Svet.VyskaBezEroze(x, y);
    public double ErozeHruba(double x, double y) => Svet.Eroze?.Hruba(x, y) ?? 0.0;
    public double VzdalenostOdMore(double x, double y) => Svet.More?.VzdalenostOdMoreJemna(x, y, Povrch) ?? double.PositiveInfinity;
    public (double d, double sx, double sy) BrehOdMore(double x, double y, double dosah)
    {
        if (Svet.More is null) return (double.PositiveInfinity, double.NaN, double.NaN);
        double d = Svet.More.BrehJemny(x, y, Povrch, dosah, out double sx, out double sy);
        return (d, sx, sy);
    }
    public bool JeMoreVyska(double x, double y, double vyska) => Svet.More?.JeMore(x, y, vyska) ?? false;
    public double HladinaMore => Svet.More is null ? double.NaN : Svet.P.HladinaMoreM;

    public bool VNitruSopky(double x, double y, double z) => Geo2.VNitruSopky(x, y, z);

    public bool[]? NitroSopky(double x, double y)
    {
        if (Geo.Sopky.Nejblizsi(x, y).i < 0) return null;
        return Geo2.NitroSopky(x, y) ?? new bool[GeologyGridConstants.CellsPerColumnHeight];
    }
}
