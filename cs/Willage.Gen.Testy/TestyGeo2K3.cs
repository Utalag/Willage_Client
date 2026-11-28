using System.Diagnostics;
using System.Runtime.InteropServices;
using Willage.Gen.Data;
using Willage.Gen.Geo2;
using Willage.Gen.Geo2.E84;
using Willage.Gen.Geologie;
using Willage.Gen.Svet;

namespace Willage.Gen.Testy;

/// <summary>
/// GEO2 K3: index těles proti <c>Features</c>, přesné obálky (fuzz, ořez čočky v GEO1), rozdíl GEO2 před/po K3 jen v čočce (všechna pole vzorku),
/// V7 determinismus (1 / N vláken, opačné pořadí), V6 odstraněná práce. Celý blok 128 m je zvlášť (<c>--jen=GEO2K3B</c>, <see cref="Blok"/>).
/// </summary>
public static class TestyGeo2K3
{
    private static readonly DruhUtvaru[] Druhy = { DruhUtvaru.Zila, DruhUtvaru.Cocka, DruhUtvaru.Kras, DruhUtvaru.Dome, DruhUtvaru.Pipe };

    public static void Spust(string data)
    {
        var kat = KatalogGeo2.ZeSouboru(Path.Combine(data, "materials-catalog-v1.json"));
        var d = DataSveta.Najdi(AppContext.BaseDirectory);
        var g = new GeologieCs(new ParametrySveta(), d);
        var o = OblastBloku.Ctverec(1024, 512, 64);
        IndexProtiFeatures(g, o);
        Obalky(g, o);
        Shoda(kat, d, g, o);
    }

    /// <summary>Kandidáti indexu ⊆ Features (stejné pořadí; čočka navíc mimo obálku staré cesty) a žádný zásah (SDF &lt; 0) nechybí; počet SDF před × po.</summary>
    private static void IndexProtiFeatures(GeologieCs g, OblastBloku o)
    {
        T.Sekce("GEO2 K3: index těles po dlaždicích 8 m proti Features staré cesty");
        var rnd = new Random(31); var u = g.Geo.Utvary; var tv = u.Tvorba;
        var pole = new int[4096];
        foreach (var druh in Druhy)
        {
            var ix = IndexUtvaruE84.Sestav(g.Svet, druh, o.Rozsir(4));
            long stare = 0, nove = 0, zasahu = 0, chybi = 0, poradi = 0, navic = 0;
            for (int k = 0; k < 20000; k++)
            {
                double x = o.X0 + rnd.NextDouble() * 64, y = o.Y0 + rnd.NextDouble() * 64, z = rnd.NextDouble() * 70;
                var st = tv.Features(x, y).Where(f => f.K == druh && z >= f.Box[2] && z <= f.Box[5]).ToList();
                int n = ix.Kandidati(x, y, z, pole);
                var nv = Enumerable.Range(0, n).Select(i => ix.Polozky[pole[i]].F).ToList();
                stare += st.Count; nove += n;
                int j = 0;
                foreach (var f in nv)
                {
                    if (druh == DruhUtvaru.Cocka && !st.Any(h => ReferenceEqualsP(h, f))) { navic++; continue; } // čočka mimo obálku staré cesty
                    while (j < st.Count && !ReferenceEqualsP(st[j], f)) j++;
                    if (j == st.Count) poradi++;
                }
                foreach (var f in st)
                    if (u.Sdf(f, x, y, z) < 0) { zasahu++; if (!nv.Any(h => ReferenceEqualsP(h, f))) chybi++; }
            }
            Console.WriteLine($"  {druh,-6} instancí {ix.Polozky.Count,4}, max v dlaždici {ix.MaxVDlazdici,3}; vyhodnocení SDF na 20 000 bodů: Features {stare,6:N0} → index {nove,6:N0} ({100.0 * (stare - nove) / Math.Max(stare, 1),5:F1} % ušetřeno), zásahů {zasahu:N0}{(druh == DruhUtvaru.Cocka ? $", kandidátů mimo obálku staré cesty {navic:N0}" : "")}");
            T.Je(chybi == 0, $"{druh}: žádný zásah (SDF < 0) mimo kandidáty indexu ({chybi})");
            T.Je(poradi == 0, $"{druh}: kandidáti indexu (u čočky ty v obálce staré cesty) jsou podposloupnost Features ({poradi})");
        }
        static bool ReferenceEqualsP(Utvar a, Utvar b) => a.Seed == b.Seed && a.K == b.K && a.P.AsSpan().SequenceEqual(b.P);
    }

    /// <summary>Fuzz přesné obálky: bod s SDF &lt; 0 v obálce staré cesty leží v přesné obálce.</summary>
    private static void Obalky(GeologieCs g, OblastBloku o)
    {
        T.Sekce("GEO2 K3: přesné obálky (fuzz proti SDF)");
        var rnd = new Random(7); var u = g.Geo.Utvary;
        foreach (var druh in Druhy)
        {
            var ix = IndexUtvaruE84.Sestav(g.Svet, druh, o);
            long bodu = 0, uvnitr = 0, mimo = 0, mimoStare = 0; double objS = 0, objN = 0;
            foreach (var p in ix.Polozky)
            {
                var b = p.F.Box;
                objS += (b[3] - b[0]) * (b[4] - b[1]) * (b[5] - b[2]); objN += (p.X1 - p.X0) * (p.Y1 - p.Y0) * (p.Z1 - p.Z0);
                // vzorkuje se v obalu obou obálek (stará i přesná), aby byl vidět i ořez staré cesty
                double a0 = Math.Min(b[0], p.X0), a1 = Math.Min(b[1], p.Y0), a2 = Math.Min(b[2], p.Z0), c0 = Math.Max(b[3], p.X1), c1 = Math.Max(b[4], p.Y1), c2 = Math.Max(b[5], p.Z1);
                for (int k = 0; k < 4000; k++)
                {
                    double x = a0 + rnd.NextDouble() * (c0 - a0), y = a1 + rnd.NextDouble() * (c1 - a1), z = a2 + rnd.NextDouble() * (c2 - a2);
                    bodu++;
                    if (u.Sdf(p.F, x, y, z) >= 0) continue;
                    uvnitr++;
                    if (x < p.X0 || x > p.X1 || y < p.Y0 || y > p.Y1 || z < p.Z0 || z > p.Z1) mimo++;
                    if (x < b[0] || x > b[3] || y < b[1] || y > b[4] || z < b[2] || z > b[5]) mimoStare++;
                }
            }
            Console.WriteLine($"  {druh,-6} bodů {bodu:N0}, uvnitř tělesa {uvnitr:N0}, mimo obálku staré cesty {mimoStare:N0} ({100.0 * mimoStare / Math.Max(uvnitr, 1):F1} %), objem obálky staré cesty → přesné {100.0 * objN / Math.Max(objS, 1e-9):F1} %");
            T.Je(mimo == 0, $"{druh}: žádný bod tělesa mimo přesnou obálku ({mimo})");
            if (druh != DruhUtvaru.Cocka) T.Je(mimoStare == 0, $"{druh}: těleso leží v obálce staré cesty (GEO1 ho neořezává)");
            else T.Je(mimoStare > 0, "čočka: GEO1 ořezává těleso obálkou ±ra, GEO2 ho bere celé");
        }
    }

    /// <summary>Otisk vzorků sloupce (FNV-1a 64 přes 20 B vzorku).</summary>
    internal static ulong Otisk(ReadOnlySpan<Vzorek> s)
    {
        ulong h = 14695981039346656037UL;
        foreach (byte b in MemoryMarshal.AsBytes(s)) { h ^= b; h *= 1099511628211UL; }
        return h;
    }

    /// <summary>Sloupce bloku (x, y středů po krokXy, z po 0,25 m do 128 m) přes kontext: otisky sloupců, materiály.</summary>
    internal static void SloupceK3(KontextBloku k, double ox, double oy, int n, double krokXy, int vlaken, ulong[] otisky, byte[]? mat, bool obracene = false, Vzorek[]? vz = null)
    {
        const int nz = 512;
        Parallel.For(0, n, new ParallelOptions { MaxDegreeOfParallelism = vlaken }, ii =>
        {
            int ix = obracene ? n - 1 - ii : ii;
            Span<Vzorek> s = stackalloc Vzorek[nz];
            for (int jj = 0; jj < n; jj++)
            {
                int iy = obracene ? n - 1 - jj : jj;
                k.SloupecPoBodech(ox + (ix + 0.5) * krokXy, oy + (iy + 0.5) * krokXy, 0, 0.25, s); // K3 cesta (srovnání s cestou před K3)
                otisky[ix * n + iy] = Otisk(s);
                if (mat is not null) { long o = ((long)ix * n + iy) * nz; for (int z = 0; z < nz; z++) mat[o + z] = (byte)s[z].Material; }
                if (vz is not null) s.CopyTo(vz.AsSpan(((ix * n) + iy) * nz, nz));
            }
        });
    }

    private static void Shoda(KatalogGeo2 kat, DataSveta d, GeologieCs g, OblastBloku o)
    {
        T.Sekce("GEO2 K3: V7 determinismus a V6 uzly plochy kontaktu (blok 64 m po 1 m; srovnání „před K3“ smazáno s GEO1)");
        const int n = 64; const double kr = 1.0; int vl = Environment.ProcessorCount;
        var (k, r) = KontextBlokuE84.Sestav(g.Geo, kat, SadaE84.Json(d), o, new MoznostiKompilace(0.5)); // K3: parita s pevnou mřížkou 0,5 m
        T.Je(r.Ok, $"kontext E84 se sestaví ({r.Zprava})");
        if (!r.Ok) return;
        Console.WriteLine($"  okraj {k.OkrajM:F3} m, připravených objektů {k.Pripravenych}");
        var b = new ulong[n * n]; var c1 = new ulong[n * n]; var c2 = new ulong[n * n];
        var vb = new Vzorek[n * n * 512];
        SloupceK3(k, o.X0, o.Y0, n, kr, vl, b, null, vz: vb);
        var hist = new long[256]; foreach (var v in vb) hist[v.Material]++;
        T.Je(hist[42] > 0 && hist[21] + hist[47] + hist[38] > 0, "blok obsahuje skarn i tělesa (test není prázdný)");
        SloupceK3(k, o.X0, o.Y0, n, kr, 1, c1, null);
        SloupceK3(k, o.X0, o.Y0, n, kr, vl, c2, null, obracene: true);
        T.Je(b.AsSpan().SequenceEqual(c1) && b.AsSpan().SequenceEqual(c2), $"V7: stejný otisk při 1 a {vl} vláknech a v opačném pořadí sloupců");
        var pl = (PlochaVrstev)((KontaktniPasmo)k.Chronologie.Udalosti[k.Chronologie.IndexUdalosti("skarn_kontakt")].Kontakt!).Plochy[0];
        Console.WriteLine($"  V6 uzly plochy kontaktu: předpočteno {pl.PredpocitanychUzlu:N0}, dopočteno mimo oblast {pl.DopocitanychUzlu:N0}");
        T.Je(pl.DopocitanychUzlu == 0, "okraj kontextu stačí: žádný uzel mimo předpočtenou oblast");
    }
}
