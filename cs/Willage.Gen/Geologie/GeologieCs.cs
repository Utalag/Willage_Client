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
    private const double C = GeologyGridConstants.CellM, Zmax = GeologyGridConstants.ColumnM;

    private readonly DataSveta _d;

    /// <summary>K7: zdroj sloupců GEO2 (sdílený klony), null = GEO1 (<see cref="ParametrySveta.GeologieV2"/> = false).</summary>
    public SloupceGeo2? Geo2 { get; }

    public GeologieCs(ParametrySveta p, DataSveta d)
    {
        _d = d;
        Svet = new SvetFn(p, d);
        Geo = new GeoVrstvy(Svet, d);
        Geo2 = p.GeologieV2 ? new SloupceGeo2(Svet, d) : null;
    }

    private GeologieCs(SvetFn s, DataSveta d, SloupceGeo2? g2) { _d = d; Svet = s; Geo = new GeoVrstvy(s, d); Geo2 = g2; }

    /// <summary>Instance pro další vlákno: sdílí neměnnou funkci světa (SvetFn) a zdroj GEO2, vlastní keše útvarů.</summary>
    public GeologieCs Klon() => new(Svet, _d, Geo2);

    public double Povrch(double x, double y) => Svet.Vyska(x, y);
    public byte[] Sloupec(double x, double y) => Geo2 is not null ? Geo2.Sloupec(x, y) : Geo.VyplnSloupec(x, y, C, Zmax);

    /// <summary>G-6: sloupec s izolací pro náhled M3 (GEO2: filtr podle události, GEO1: <c>VyplnSloupecRezim</c>). Hra ani klíče to nečtou.</summary>
    public byte[] SloupecRezim(double x, double y, RezimIzolace rezim) =>
        rezim == RezimIzolace.Vse ? Sloupec(x, y)
        : Geo2 is not null ? Geo2.SloupecRezim(x, y, rezim)
        : Geo.VyplnSloupecRezim(x, y, C, Zmax, (GeoVrstvy.RezimSloupce)(int)rezim);

    public int MaterialPovrchu(double x, double y)
    {
        double p = Svet.Vyska(x, y);
        double z = Math.Floor((p - 1e-9) / C) * C + 0.125;
        return Geo2 is not null ? Geo2.Material(x, y, z) : Geo.Bod(x, y, z);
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

    public bool VNitruSopky(double x, double y, double z) => Geo2 is not null ? Geo2.VNitruSopky(x, y, z) : Geo.Sopky.Mat(x, y, z) >= 0;

    public bool[]? NitroSopky(double x, double y)
    {
        if (Geo.Sopky.Nejblizsi(x, y).i < 0) return null;
        if (Geo2 is not null) return Geo2.NitroSopky(x, y) ?? new bool[GeologyGridConstants.CellsPerColumnHeight];
        var m = new bool[GeologyGridConstants.CellsPerColumnHeight];
        Geo.VyplnSloupec(x, y, C, Zmax, m);
        return m;
    }
}
