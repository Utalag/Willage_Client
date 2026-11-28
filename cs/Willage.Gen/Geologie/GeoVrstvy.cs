using Willage.Gen.Data;
using Willage.Gen.Svet;

namespace Willage.Gen.Geologie;

/// <summary>Port scripts/v1/geo_vrstvy.gd (krok 3 + 3b): bod(x, y, z) a vypln_sloupec – vzduch / sopka / útvar / vrstva.</summary>
public sealed class GeoVrstvy
{
    public SvetFn Svet { get; }
    public KatalogHornin Katalog { get; }
    public SumHornin Sum { get; }
    public MinceE82 Mince { get; }
    public VrstvySloupce Vrstvy { get; }
    public NitroSopky Sopky { get; }
    public Utvary Utvary { get; }

    public GeoVrstvy(SvetFn s, DataSveta d)
    {
        Svet = s;
        Katalog = new KatalogHornin(d);
        Sum = new SumHornin(s.H, s.P.A10SumHornin, d);
        Mince = new MinceE82(s.P);
        Vrstvy = new VrstvySloupce(s, Katalog, Sum, Mince);
        Sopky = new NitroSopky(s);
        Utvary = new Utvary(s.Sd, new HostiteleUtvaru(s.P.A1Hostitele, d), new TvorbaUtvaru(s));
    }

    public List<Hranice> Hranice(double x, double y)
    {
        var w = Svet.Vahy(x, y);
        double zPov = Svet.VyskaPlnaATvar(x, y, w, out double zTvar); // jako VyskaTvar + VyskaW, jeden průchod
        return Vrstvy.Hranice(x, y, w, zTvar, zPov);
    }

    /// <summary>Referenční <see cref="Hranice(double, double)"/> přes dvě samostatná volání (test bitové shody).</summary>
    public List<Hranice> HraniceReference(double x, double y)
    {
        var w = Svet.Vahy(x, y);
        return Vrstvy.Hranice(x, y, w, Svet.VyskaTvar(x, y), Svet.VyskaW(x, y, w));
    }
}
