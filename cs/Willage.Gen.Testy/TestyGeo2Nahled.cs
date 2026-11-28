using System.Diagnostics;
using Willage.Gen.Data;
using Willage.Gen.Geologie;
using Willage.Gen.Svet;

namespace Willage.Gen.Testy;

/// <summary>
/// Náhled M3 přes celý svět (větev geo2-k7-nahledy): čas a otisk mapy <c>MaterialPovrchu</c> jako v <c>NahledyModuluApi.Mapa</c>
/// (řádky paralelně, klon na vlákno). <c>--jen=GEO2NAHLED [--rozliseni=64] [--vlaken=0]</c>. Otisk musí zůstat stejný (bitová shoda zrychlení).
/// </summary>
public static class TestyGeo2Nahled
{
    public static (ulong otisk, double ms) Mapa(DataSveta d, long seed, int n, int vlaken)
    {
        var g = new GeologieCs(new ParametrySveta { Seed = seed }, d);
        double svet = g.Svet.SvetM, krok = svet / n;
        var h = new int[n * n];
        var sw = Stopwatch.StartNew();
        Parallel.For(0, n, new ParallelOptions { MaxDegreeOfParallelism = vlaken <= 0 ? Environment.ProcessorCount : vlaken }, () => g.Klon(), (j, _, gk) =>
        {
            double y = (j + 0.5) * krok;
            for (int i = 0; i < n; i++) h[j * n + i] = gk.MaterialPovrchu((i + 0.5) * krok, y);
            return gk;
        }, _ => { });
        double ms = sw.Elapsed.TotalMilliseconds;
        ulong o = 1469598103934665603UL;
        foreach (int v in h) { o ^= (uint)v; o *= 1099511628211UL; }
        return (o, ms);
    }

    public static int Spust(string[] args)
    {
        var d = DataSveta.Najdi(AppContext.BaseDirectory);
        int n = 64, vl = 0;
        foreach (var a in args)
        {
            if (a.StartsWith("--rozliseni=")) n = int.Parse(a[12..]);
            if (a.StartsWith("--vlaken=")) vl = int.Parse(a[9..]);
        }
        foreach (long seed in new long[] { 49, 7 })
        {
            var (o, ms) = Mapa(d, seed, n, vl);
            Console.WriteLine($"  seed {seed}: MaterialPovrchu {n}×{n} přes svět, vláken {(vl <= 0 ? Environment.ProcessorCount : vl)}: {ms:F0} ms, otisk {o:x16}");
        }
        return 0;
    }
}
