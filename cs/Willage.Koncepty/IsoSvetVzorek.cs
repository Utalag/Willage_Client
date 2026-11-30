namespace Willage.Koncepty;

/// <summary>Vzorkování bloku ze sloupce generátoru (nebo syntetického zdroje) včetně doplnění vody.</summary>
public static class IsoSvetVzorek
{
    public static IsoSvetMrizka Vzorkuj(
        int nx, int nz, float krokM, float x0, float z0, double hladinaMoreM,
        Func<double, double, byte[]> sloupec)
    {
        var sl = new byte[nx * nz][];
        for (int z = 0; z < nz; z++)
        for (int x = 0; x < nx; x++)
        {
            double wx = x0 + (x + 0.5) * krokM;
            double wz = z0 + (z + 0.5) * krokM;
            sl[x + nx * z] = IsoSvetMrizka.DoplnVodu(sloupec(wx, wz), hladinaMoreM);
        }
        return new IsoSvetMrizka(nx, nz, krokM, x0, z0, sl, hladinaMoreM);
    }

    /// <summary>
    /// Paralelní vzorek. <paramref name="novySloupec"/> musí vrátit vláknově nezávislý zdroj
    /// (u <c>GeologieCs</c> je to <c>Klon</c>).
    /// </summary>
    public static IsoSvetMrizka VzorkujParalelne(
        int nx, int nz, float krokM, float x0, float z0, double hladinaMoreM,
        Func<Func<double, double, byte[]>> novySloupec)
    {
        var sl = new byte[nx * nz][];
        Parallel.For(0, nz, z =>
        {
            var sloupec = novySloupec();
            for (int x = 0; x < nx; x++)
            {
                double wx = x0 + (x + 0.5) * krokM;
                double wz = z0 + (z + 0.5) * krokM;
                sl[x + nx * z] = IsoSvetMrizka.DoplnVodu(sloupec(wx, wz), hladinaMoreM);
            }
        });
        return new IsoSvetMrizka(nx, nz, krokM, x0, z0, sl, hladinaMoreM);
    }
}
