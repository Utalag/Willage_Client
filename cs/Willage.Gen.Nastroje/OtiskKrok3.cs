using System.Diagnostics;
using System.Security.Cryptography;
using Willage.Gen.Data;
using Willage.Gen.Geologie;
using Willage.Gen.Svet;

namespace Willage.Gen.Nastroje;

/// <summary>
/// Otisk geologie „krok 3“: svět 3 × 3 bloky od start_m, sloupce po <paramref name="krokXy"/> (2 m) v XY, 0,25 m v Z (512 buněk), SHA-256 bajtů (prvních 16 hex).
/// Od <c>geo2-bez-geo1</c> čte GEO2 přes <see cref="GeologieCs.Sloupec"/> (dřív GEO1 po 1 m, hodnota 9f32311e046f8b6a – historie v dokumentech).
/// </summary>
public static class OtiskKrok3
{
    public static (string otisk, long bunek, double ms) Spocti(ParametrySveta p, DataSveta d, double krokXy = 2.0, double strana = 384.0, Action<GeologieCs>? uprav = null)
    {
        var sw = Stopwatch.StartNew();
        var g = new GeologieCs(p, d);
        uprav?.Invoke(g);
        double ox = p.StartBlok[0] * p.BlokM, oy = p.StartBlok[1] * p.BlokM;
        int n = (int)(strana / krokXy);
        var sloupce = new byte[n * n][];
        Parallel.For(0, n, () => g.Klon(), (ix, _, gl) =>
        {
            for (int iy = 0; iy < n; iy++) sloupce[ix * n + iy] = gl.Sloupec(ox + (ix + 0.5) * krokXy, oy + (iy + 0.5) * krokXy);
            return gl;
        }, _ => { });
        using var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256); long bunek = 0;
        foreach (var s in sloupce) { sha.AppendData(s); bunek += s.Length; }
        var hx = Convert.ToHexString(sha.GetHashAndReset()).ToLowerInvariant();
        return (hx[..16], bunek, sw.Elapsed.TotalMilliseconds);
    }
}
