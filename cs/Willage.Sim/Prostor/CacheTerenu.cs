namespace Willage.Sim.Prostor;

/// <summary>
/// Mezipaměť terénu v uzlech mřížky (roh buňky, výchozí rozteč 8 m = segment GEO).
/// Výška mezi uzly je bilineárně interpolovaná; materiál a moře z nejbližšího uzlu (chyba do poloviny buňky).
/// Po zahřátí se zdroj v teplém dotazu neptá. Není vláknově bezpečný.
/// </summary>
public sealed class CacheTerenu : ITerenniPovrch
{
    public const double VychoziVelikostM = 8;
    public const double MaxSouradniceM = 1e12;

    readonly ITerenniPovrch _zdroj;
    readonly double _velikost;
    readonly Dictionary<long, BodPovrchu> _uzly = new(PorovnavacKlicu.Instance);
    long _pocetDotazuNaZdroj;

    public CacheTerenu(ITerenniPovrch zdroj, double velikostBunkyM = VychoziVelikostM)
    {
        ArgumentNullException.ThrowIfNull(zdroj);
        OverVelikost(velikostBunkyM);
        _zdroj = zdroj;
        _velikost = velikostBunkyM;
    }

    public double VelikostBunkyM => _velikost;
    public int PocetUzlu => _uzly.Count;
    public long PocetDotazuNaZdroj => _pocetDotazuNaZdroj;

    /// <summary>Načte uzly pokrývající obdélník včetně okrajových; vrací počet nově načtených.</summary>
    public int Predehrej(double x0, double z0, double x1, double z1)
    {
        OverSouradnice(x0, z0);
        OverSouradnice(x1, z1);
        if (x0 > x1) (x0, x1) = (x1, x0);
        if (z0 > z1) (z0, z1) = (z1, z0);

        int minIx = (int)Math.Floor(x0 / _velikost);
        int maxIx = (int)Math.Floor(x1 / _velikost) + 1;
        int minIz = (int)Math.Floor(z0 / _velikost);
        int maxIz = (int)Math.Floor(z1 / _velikost) + 1;

        int nove = 0;
        for (int iz = minIz; iz <= maxIz; iz++)
            for (int ix = minIx; ix <= maxIx; ix++)
                if (NactiUzel(ix, iz)) nove++;
        return nove;
    }

    public void Vymaz()
    {
        _uzly.Clear();
        _pocetDotazuNaZdroj = 0;
    }

    public BodPovrchu Bod(double x, double z)
    {
        OverSouradnice(x, z);
        int ix0 = (int)Math.Floor(x / _velikost);
        int iz0 = (int)Math.Floor(z / _velikost);
        var u00 = ZajistiUzel(ix0, iz0);
        var u10 = ZajistiUzel(ix0 + 1, iz0);
        var u01 = ZajistiUzel(ix0, iz0 + 1);
        var u11 = ZajistiUzel(ix0 + 1, iz0 + 1);
        double vyska = BilinearniVyska(x, z, ix0, iz0, u00, u10, u01, u11);
        var nejblizsi = NejblizsiUzel(x, z, ix0, iz0, u00, u10, u01, u11);
        return new BodPovrchu(vyska, nejblizsi.Material, nejblizsi.JeMore);
    }

    /// <summary>Bilineární výška bez výběru materiálu (rychlejší než plný <see cref="Bod"/>).</summary>
    double ITerenniPovrch.VyskaV(double x, double z) => VyskaV(x, z);

    public double VyskaV(double x, double z)
    {
        OverSouradnice(x, z);
        int ix0 = (int)Math.Floor(x / _velikost);
        int iz0 = (int)Math.Floor(z / _velikost);
        return BilinearniVyska(x, z, ix0, iz0,
            ZajistiUzel(ix0, iz0),
            ZajistiUzel(ix0 + 1, iz0),
            ZajistiUzel(ix0, iz0 + 1),
            ZajistiUzel(ix0 + 1, iz0 + 1));
    }

    double BilinearniVyska(double x, double z, int ix0, int iz0, BodPovrchu u00, BodPovrchu u10, BodPovrchu u01, BodPovrchu u11)
    {
        double lx = (x - ix0 * _velikost) / _velikost;
        double lz = (z - iz0 * _velikost) / _velikost;
        double h0 = u00.VyskaM + (u10.VyskaM - u00.VyskaM) * lx;
        double h1 = u01.VyskaM + (u11.VyskaM - u01.VyskaM) * lx;
        return h0 + (h1 - h0) * lz;
    }

    BodPovrchu ZajistiUzel(int ix, int iz)
    {
        long k = Klic(ix, iz);
        if (_uzly.TryGetValue(k, out var bod)) return bod;
        NactiUzel(ix, iz);
        return _uzly[k];
    }

    bool NactiUzel(int ix, int iz)
    {
        long k = Klic(ix, iz);
        if (_uzly.ContainsKey(k)) return false;
        _uzly[k] = _zdroj.Bod(ix * _velikost, iz * _velikost);
        _pocetDotazuNaZdroj++;
        return true;
    }

    BodPovrchu NejblizsiUzel(double x, double z, int ix0, int iz0, BodPovrchu u00, BodPovrchu u10, BodPovrchu u01, BodPovrchu u11)
    {
        var best = u00;
        double dMin = VzdalenostCtverec(x, z, ix0, iz0);
        double d = VzdalenostCtverec(x, z, ix0 + 1, iz0);
        if (d < dMin) { dMin = d; best = u10; }
        d = VzdalenostCtverec(x, z, ix0, iz0 + 1);
        if (d < dMin) { dMin = d; best = u01; }
        d = VzdalenostCtverec(x, z, ix0 + 1, iz0 + 1);
        if (d < dMin) best = u11;
        return best;
    }

    double VzdalenostCtverec(double x, double z, int ix, int iz)
    {
        double dx = x - ix * _velikost;
        double dz = z - iz * _velikost;
        return dx * dx + dz * dz;
    }

    static long Klic(int ix, int iz) => PorovnavacKlicu.Klic(ix, iz);

    static void OverVelikost(double velikostBunkyM)
    {
        if (velikostBunkyM is not (8 or 16 or 32))
            throw new ArgumentOutOfRangeException(nameof(velikostBunkyM), velikostBunkyM, "velikost buňky musí být 8, 16 nebo 32 m");
    }

    static void OverSouradnice(double x, double z)
    {
        if (!double.IsFinite(x)) throw new ArgumentOutOfRangeException(nameof(x), x, "souřadnice musí být konečné číslo");
        if (!double.IsFinite(z)) throw new ArgumentOutOfRangeException(nameof(z), z, "souřadnice musí být konečné číslo");
        if (!(Math.Abs(x) <= MaxSouradniceM)) throw new ArgumentOutOfRangeException(nameof(x), x, "souřadnice mimo rozsah ±" + MaxSouradniceM);
        if (!(Math.Abs(z) <= MaxSouradniceM)) throw new ArgumentOutOfRangeException(nameof(z), z, "souřadnice mimo rozsah ±" + MaxSouradniceM);
    }
}