using System.Diagnostics;
using Willage.Gen.Data;
using Willage.Gen.Geo2;
using Willage.Gen.Geo2.E84;
using Willage.Gen.Geologie;
using Willage.Gen.Svet;

namespace Willage.Gen.Testy;

/// <summary>
/// Diagnostika pomalých bloků GEO2 (<c>--jen=GEO2POMALY --seed=7 --blok=ox,oy[,krokXy[,vlaken]] [--csv=soubor]</c>):
/// čas <c>KontextBloku.Sloupec</c>, počet volání <c>Bod</c>, kroků chůze kontaktu, alokací a běhů na sloupec; rozdělení nákladů.
/// Jen měření, geologii nemění.
/// </summary>
public static class TestyGeo2Pomaly
{
    public static void Spust(string data, long seed, double ox, double oy, double krokXy, int vlaken, string? csv)
    {
        var d = DataSveta.Najdi(AppContext.BaseDirectory);
        var kat = KatalogGeo2.ZeSouboru(Path.Combine(data, "materials-catalog-v1.json"));
        var g0 = new GeologieCs(new ParametrySveta { Seed = seed }, d);
        var sw = Stopwatch.StartNew();
        var (k, r) = KontextBlokuE84.Sestav(g0.Geo, kat, SadaE84.Json(d), OblastBloku.Ctverec(ox, oy, 128), null, vlaken);
        if (!r.Ok) throw new InvalidOperationException(r.Zprava.ToString());
        double tKontext = sw.Elapsed.TotalSeconds;
        int n = (int)Math.Round(128 / krokXy), N = n * n;
        var cas = new double[N]; var bod = new int[N]; var chuze = new int[N]; var alok = new long[N]; var behy = new int[N]; var plati = new int[N]; var nejbl = new int[N]; var pred = new int[N]; var dot = new int[N]; var hran = new int[N]; var hranMs = new float[N]; var zp = new float[N];
        var cpuVlakno = new List<double>(); var otisky = new ulong[N];
        ZasobnikVrstvySloupce.DiagCas = true;
        sw.Restart();
        Parallel.For(0, n, new ParallelOptions { MaxDegreeOfParallelism = vlaken }, () => (new Vzorek[512], new List<Beh>(), 0.0, Environment.CurrentManagedThreadId), (ix, _, st) =>
        {
            var (v2, bl, t, id) = st; var s2 = new Stopwatch();
            for (int iy = 0; iy < n; iy++)
            {
                double x = ox + (ix + 0.5) * krokXy, y = oy + (iy + 0.5) * krokXy; int i = ix * n + iy;
                long b0 = SloupecGeo2.VolaniBod, c0 = KontaktniPasmo.KrokuChuze, a0 = GC.GetAllocatedBytesForCurrentThread(), p0 = KontaktniPasmo.DiagPlati, n0 = KontaktniPasmo.DiagNejblizsi, r0 = KontaktniPasmo.DiagPred, d0 = ZasobnikVrstvySloupce.DiagDotazy, h0 = ZasobnikVrstvySloupce.DiagHranic, t0 = ZasobnikVrstvySloupce.DiagTiku;
                s2.Restart(); k.Sloupec(x, y, 0, 0.25, v2); s2.Stop();
                alok[i] = GC.GetAllocatedBytesForCurrentThread() - a0; bod[i] = (int)(SloupecGeo2.VolaniBod - b0); chuze[i] = (int)(KontaktniPasmo.KrokuChuze - c0);
                cas[i] = s2.Elapsed.TotalSeconds; plati[i] = (int)(KontaktniPasmo.DiagPlati - p0); nejbl[i] = (int)(KontaktniPasmo.DiagNejblizsi - n0); pred[i] = (int)(KontaktniPasmo.DiagPred - r0); dot[i] = (int)(ZasobnikVrstvySloupce.DiagDotazy - d0); hran[i] = (int)(ZasobnikVrstvySloupce.DiagHranic - h0); hranMs[i] = (float)((ZasobnikVrstvySloupce.DiagTiku - t0) * 1e3 / Stopwatch.Frequency); t += cas[i]; zp[i] = (float)k.Povrch(x, y);
                k.Behy(x, y, 128, bl); behy[i] = bl.Count;
                ulong h = 0xCBF29CE484222325; foreach (var bt in System.Runtime.InteropServices.MemoryMarshal.AsBytes<Vzorek>(v2)) h = (h ^ bt) * 0x100000001B3; otisky[i] = h;
            }
            return (v2, bl, t, id);
        }, st => { lock (cpuVlakno) cpuVlakno.Add(st.Item3); });
        double wall = sw.Elapsed.TotalSeconds;
        ulong otisek = 0; for (int i = 0; i < N; i++) otisek ^= (otisky[i] + (ulong)i * 0x9E3779B97F4A7C15UL) * 0xBF58476D1CE4E5B9UL;
        Console.WriteLine($"  OTISK bloku (výstup GEO2 po sloupcích, FNV-1a, XOR přes sloupce): {otisek:X16}");
        Console.WriteLine($"- seed {seed}, blok ({ox}, {oy}), {n}×{n} sloupců, {vlaken} vláken: kontext {tKontext:F2} s, sloupce stěna {wall:F2} s, součet času sloupců {cas.Sum():F2} s");
        Console.WriteLine($"  součet času po vláknech: max {cpuVlakno.Max():F2} s, min {cpuVlakno.Min():F2} s");
        var idx = Enumerable.Range(0, N).OrderByDescending(i => cas[i]).ToArray(); double tot = cas.Sum();
        foreach (var p in new[] { 0.001, 0.01, 0.1, 0.5 })
        {
            int m = Math.Max(1, (int)(N * p)); double s = 0; for (int j = 0; j < m; j++) s += cas[idx[j]];
            Console.WriteLine($"  nejdražších {p * 100:F1} % sloupců ({m}) = {100 * s / tot:F1} % času");
        }
        var sorted = cas.OrderBy(v => v).ToArray();
        Console.WriteLine($"  čas sloupce: medián {sorted[N / 2] * 1e3:F3} ms, p90 {sorted[(int)(N * 0.9)] * 1e3:F3} ms, p99 {sorted[(int)(N * 0.99)] * 1e3:F3} ms, max {sorted[^1] * 1e3:F1} ms")
            ;
        Console.WriteLine($"  Bod na sloupec: součet {bod.Sum(v => (long)v):N0}, medián {bod.OrderBy(v => v).ElementAt(N / 2)}, max {bod.Max()}; chůze kontaktu součet {chuze.Sum(v => (long)v):N0}, max {chuze.Max()}; alokace {alok.Sum() / 1e6:F0} MB, max na sloupec {alok.Max() / 1e3:F0} kB; běhů součet {behy.Sum(v => (long)v):N0}, max {behy.Max()}");
        int nch = chuze.Count(v => v > 0);
        Console.WriteLine($"  sloupců s chůzí kontaktu: {nch:N0} z {N:N0} ({100.0 * nch / N:F1} %), jejich podíl času {100 * Enumerable.Range(0, N).Where(i => chuze[i] > 0).Sum(i => cas[i]) / tot:F1} %");
        Console.WriteLine($"  Plati {plati.Sum(v => (long)v):N0}, Nejblizsi {nejbl.Sum(v => (long)v):N0}, Pred {pred.Sum(v => (long)v):N0}, dotazů na hranice {dot.Sum(v => (long)v):N0}, volání Hranice {hran.Sum(v => (long)v):N0} (čas v Hranice {hranMs.Sum() / 1e3:F2} s z {tot:F2} s = {100 * hranMs.Sum() / 1e3 / tot:F1} %)");
        double cB = Korel(cas, bod.Select(v => (double)v).ToArray()), cC = Korel(cas, chuze.Select(v => (double)v).ToArray()), cA = Korel(cas, alok.Select(v => (double)v).ToArray()), cR = Korel(cas, behy.Select(v => (double)v).ToArray());
        Console.WriteLine($"  korelace času s: Bod {cB:F2}, chůze {cC:F2}, alokace {cA:F2}, běhy {cR:F2}");
        Console.WriteLine("  top 10 sloupců (x, y, ms, Bod, chůze, běhů, kB, zPov):");
        for (int j = 0; j < 10; j++) { int i = idx[j]; Console.WriteLine($"    ({ox + (i / n + 0.5) * krokXy:F2}, {oy + (i % n + 0.5) * krokXy:F2}) {cas[i] * 1e3:F1} ms, {bod[i]}, {chuze[i]}, {behy[i]}, {alok[i] / 1e3:F0}, {zp[i]:F1}");}
        // prostorové rozložení: 8×8 dlaždic, podíl času
        var dl = new double[64]; for (int i = 0; i < N; i++) dl[(i / n) * 8 / n * 8 + (i % n) * 8 / n] += cas[i];
        Console.WriteLine("  podíl času po dlaždicích 16 m (řádky = x, sloupce = y), %:");
        for (int a = 0; a < 8; a++) Console.WriteLine("    " + string.Join(' ', Enumerable.Range(0, 8).Select(b => (100 * dl[a * 8 + b] / tot).ToString("F1").PadLeft(5))));
        if (!string.IsNullOrWhiteSpace(csv))
        {
            var f = Path.GetFullPath(csv); Directory.CreateDirectory(Path.GetDirectoryName(f)!);
            using var w = new StreamWriter(f);
            w.WriteLine("x;y;cas_ms;bod;chuze;behy;alok_kb;zpov;plati;nejblizsi;pred;dotazy;hranic;hranice_ms");
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            for (int i = 0; i < N; i++) w.WriteLine(string.Join(';', (ox + (i / n + 0.5) * krokXy).ToString("F3", ci), (oy + (i % n + 0.5) * krokXy).ToString("F3", ci), (cas[i] * 1e3).ToString("F4", ci), bod[i], chuze[i], behy[i], alok[i] / 1000, zp[i].ToString("F2", ci), plati[i], nejbl[i], pred[i], dot[i], hran[i], hranMs[i].ToString("F4", ci)));
        }
    }

    /// <summary>Mikro-měření <c>GeoVrstvy.Hranice</c> na n bodech z oblasti 128 × 128 m (jedno vlákno, po zahřátí).</summary>
    public static void HraniceBench(long seed, double ox, double oy, int pocet)
    {
        var g = new GeologieCs(new ParametrySveta { Seed = seed }, DataSveta.Najdi(AppContext.BaseDirectory));
        var rnd = new Random(1); var xs = new double[pocet]; var ys = new double[pocet];
        for (int i = 0; i < pocet; i++) { xs[i] = ox + rnd.NextDouble() * 128; ys[i] = oy + rnd.NextDouble() * 128; }
        for (int i = 0; i < 2000; i++) g.Geo.Hranice(xs[i], ys[i]);
        long a0 = GC.GetAllocatedBytesForCurrentThread(); var sw = Stopwatch.StartNew(); long vrs = 0;
        for (int i = 0; i < pocet; i++) vrs += g.Geo.Hranice(xs[i], ys[i]).Count;
        double s = sw.Elapsed.TotalSeconds;
        Console.WriteLine($"- Hranice seed {seed}, oblast ({ox}, {oy}): {pocet} volání, {s * 1e6 / pocet:F2} µs/volání, {(GC.GetAllocatedBytesForCurrentThread() - a0) / (double)pocet / 1e3:F1} kB/volání, vrstev v průměru {vrs / (double)pocet:F1}");
        if (Environment.GetEnvironmentVariable("HRBENCH_ROZKLAD") is not null)
        {
                        { var swy = Stopwatch.StartNew(); double ac = 0; for (int i = 0; i < pocet; i++) { var ww = g.Svet.Vahy(xs[i], ys[i]); ac += g.Svet.VyskaPlnaATvar(xs[i], ys[i], ww, out double tt) + tt; }
              double a1 = swy.Elapsed.TotalSeconds * 1e6 / pocet; swy.Restart(); for (int i = 0; i < pocet; i++) ac += g.Geo.Mince.Sila(xs[i], ys[i]); double a2 = swy.Elapsed.TotalSeconds * 1e6 / pocet;
              swy.Restart(); for (int i = 0; i < pocet; i++) ac += g.Svet.Sopky.Kuzel(0, 100.0 + i % 7) ; double a3 = swy.Elapsed.TotalSeconds * 1e6 / pocet;
              swy.Restart(); for (int i = 0; i < pocet; i++) ac += g.Svet.Vahy(xs[i], ys[i])[0]; double b1 = swy.Elapsed.TotalSeconds * 1e6 / pocet;
              swy.Restart(); for (int i = 0; i < pocet; i++) { var ww = g.Svet.Vahy(xs[i], ys[i]); for (int tt = 0; tt < 5; tt++) if (ww[tt] > 0) ac += g.Svet.Relief.Rel(tt, xs[i], ys[i]); } double b2 = swy.Elapsed.TotalSeconds * 1e6 / pocet - b1;
              swy.Restart(); for (int i = 0; i < pocet; i++) ac += g.Svet.Panve is null ? 0 : g.Svet.Panve.Posun(xs[i], ys[i]); double b3 = swy.Elapsed.TotalSeconds * 1e6 / pocet;
              swy.Restart(); for (int i = 0; i < pocet; i++) { double h = 900 + (i % 977); ac += h - 3.0 * Math.Log(1.0 + Math.Exp(-Math.Abs(h - 1000.0) / 3.0)); } double b4 = swy.Elapsed.TotalSeconds * 1e6 / pocet;
              Console.WriteLine($"  [rozklad Hranice] Vahy {b1:F2}; Relief.Rel(vše) {b2:F2}; Panve {b3:F2}; Smin~ {b4:F3} µs; Eroze {(g.Svet.Eroze is null ? "null" : "ano")}");
              Console.WriteLine($"  [rozklad Hranice] Vahy+VyskaPlnaATvar {a1:F2} µs; Mince.Sila {a2:F2} µs; Kuzel {a3:F3} µs ({ac:F0})"); }
            return;
        }
        if (Environment.GetEnvironmentVariable("HRBENCH_JENCAS") is not null) { for (int rep = 0; rep < 3; rep++) for (int i = 0; i < pocet; i++) g.Geo.Hranice(xs[i], ys[i]); return; }
        // bitová shoda s referenční implementací (původní zástupci se slovníky)
        long rozdilu = 0, kontrol = 0;
        for (int i = 0; i < pocet; i++)
        {
            var w0 = g.Svet.Vahy(xs[i], ys[i]); double zt = g.Svet.VyskaTvar(xs[i], ys[i]), zp = g.Svet.VyskaW(xs[i], ys[i], w0);
            var a = g.Geo.Vrstvy.Hranice(xs[i], ys[i], w0, zt, zp); var b = g.Geo.Vrstvy.HraniceReference(xs[i], ys[i], w0, zt, zp);
            kontrol++; if (!a.SequenceEqual(b)) rozdilu++;
        }
        Console.WriteLine($"  shoda s referencí: {kontrol:N0} sloupců, různých {rozdilu}");
        // povrch ve společném průchodu × dvě samostatná volání, po celém světě i v oblasti; Hranice(x, y) × referenční
        long pk = 0, pr = 0, hk = 0, hr2 = 0; var r3 = new Random(11); var sv = g.Svet;
        for (int i = 0; i < pocet; i++)
        {
            double x = i % 2 == 0 ? xs[i] : r3.NextDouble() * sv.P.PlanetaXM, y = i % 2 == 0 ? ys[i] : r3.NextDouble() * sv.P.PlanetaYM;
            var w0 = sv.Vahy(x, y); double p1 = sv.VyskaPlnaATvar(x, y, w0, out double t1); double p0 = sv.VyskaW(x, y, w0), t0 = sv.VyskaTvar(x, y);
            pk++; if (BitConverter.DoubleToInt64Bits(p1) != BitConverter.DoubleToInt64Bits(p0) || BitConverter.DoubleToInt64Bits(t1) != BitConverter.DoubleToInt64Bits(t0)) pr++;
            if (i % 4 == 0) { hk++; if (!g.Geo.Hranice(x, y).SequenceEqual(g.Geo.HraniceReference(x, y))) hr2++; }
        }
        long mk = 0, mr = 0;
        for (int i = 0; i < pocet; i++)
        {
            double x = i % 2 == 0 ? xs[i] : r3.NextDouble() * sv.P.PlanetaXM, y = i % 2 == 0 ? ys[i] : r3.NextDouble() * sv.P.PlanetaYM; var w0 = sv.Vahy(x, y);
            var a = sv.Horniny.Horniny(x, y, w0); var b = sv.Horniny.HorninyReference(x, y, w0); mk++;
            bool same = a.Count == b.Count; for (int qi = 0; same && qi < a.Count; qi++) same = a[qi].id == b[qi].id && BitConverter.DoubleToInt64Bits(a[qi].podil) == BitConverter.DoubleToInt64Bits(b[qi].podil);
            if (!same) mr++;
        }
        {
            var ww = new double[pocet][]; for (int i = 0; i < pocet; i++) ww[i] = sv.Vahy(xs[i], ys[i]);
            double acc = 0; var sw2 = Stopwatch.StartNew();
            for (int i = 0; i < pocet; i++) { for (int t = 0; t < 5; t++) if (ww[i][t] > 0.0) acc += ww[i][t] * sv.Relief.Rel(t, xs[i], ys[i]); }
            Console.WriteLine($"  [rozklad povrchu] Relief.Rel (jen biomy s w>0) {sw2.Elapsed.TotalSeconds * 1e6 / pocet:F2} µs"); sw2.Restart();
            for (int i = 0; i < pocet; i++) { acc += sv.Masiv.HObe(xs[i], ys[i], out double tt) + tt + sv.Masiv.PodNoise.Noise2D(xs[i], ys[i]); }
            Console.WriteLine($"  [rozklad povrchu] Masiv.HObe + PodNoise {sw2.Elapsed.TotalSeconds * 1e6 / pocet:F2} µs"); sw2.Restart();
            if (sv.More != null) { for (int i = 0; i < pocet; i++) { sv.More.Aplikuj2(xs[i], ys[i], 100, 100, 50, out double ra, out double rb); acc += ra + rb; }
              Console.WriteLine($"  [rozklad povrchu] More.Aplikuj2 {sw2.Elapsed.TotalSeconds * 1e6 / pocet:F2} µs"); sw2.Restart();
              for (int i = 0; i < pocet; i++) acc += sv.More.Maska.K(xs[i], ys[i]); Console.WriteLine($"  [rozklad povrchu]   z toho Maska.K {sw2.Elapsed.TotalSeconds * 1e6 / pocet:F2} µs"); sw2.Restart(); }
            for (int i = 0; i < pocet; i++) { var sp = sv.Sopky.Seznam; for (int k = 0; k < sp.Count; k++) { double dx = xs[i] - sp[k].X, dy = ys[i] - sp[k].Y; acc += dx * dx + dy * dy; } }
            Console.WriteLine($"  [rozklad povrchu] smyčka sopek ({sv.Sopky.Seznam.Count}) {sw2.Elapsed.TotalSeconds * 1e6 / pocet:F2} µs; Panve {(sv.Panve != null ? "ano" : "ne")}; Oktav {sv.P.Oktav}; acc {acc:F0}");
        }
        Console.WriteLine($"  shoda MapaHornin.Horniny × referenční: {mk:N0} bodů, různých {mr}");
        Console.WriteLine($"  shoda povrchu (VyskaPlnaATvar × VyskaW + VyskaTvar): {pk:N0} bodů, různých {pr}; GeoVrstvy.Hranice × referenční: {hk:N0}, různých {hr2}");
        // šum: nové cesty (předpočtená předpona, FNV bez alokace) × původní (řetězce)
        var d0 = DataSveta.Najdi(AppContext.BaseDirectory); var hs = new Willage.Gen.Svet.HashSveta(seed); var sh = new Willage.Gen.Geologie.SumHornin(hs, true, d0);
        long sk = 0, sr = 0; var rr = new Random(7);
        for (int i = 0; i < 20000; i++)
        {
            double x = ox + rr.NextDouble() * 5000 - 2500, y = oy + rr.NextDouble() * 5000 - 2500; int id = rr.Next(0, 60); long k = rr.Next(0, 60);
            sk += 2; if (sh.Pritomnost(k, x, y) != sh.Oktava("V1_PRES", k, x, y, 180.0)) sr++;
            var pp = sh.Parametry(id); double n = sh.Fbm("V1_THICK", k, x, y, pp.MeritkoM, pp.Oktavy, pp.Persistence); if (pp.Amplituda < 1.0) n = 0.5 + (n - 0.5) * pp.Amplituda;
            if (sh.MocnostN01(id, k, x, y) != n) sr++;
        }
        long fk = 0, fr = 0; foreach (var sx in new[] { "V1_PRES", "V1_THICK", "V1_THICK_O3", "", "č", "V1_ŘEŠ", "a😀b" }) { fk++; if (Willage.Gen.Sum.StableHash.Fnv1a64(sx) != Willage.Gen.Sum.StableHash.Fnv1a64Utf8(sx)) fr++; }
        for (int i = 0; i < 20000; i++) { var sy = $"V1_{rr.Next()}_O{i}"; fk++; if (Willage.Gen.Sum.StableHash.Fnv1a64(sy) != Willage.Gen.Sum.StableHash.Fnv1a64Utf8(sy)) fr++; }
        Console.WriteLine($"  shoda šumu (Pritomnost, MocnostN01 × původní řetězcová cesta): {sk + 20000:N0} porovnání, různých {sr}; FNV bez alokace × UTF8: {fk:N0}, různých {fr}");
        var w = g.Svet.Vahy(xs[0], ys[0]); sw.Restart();
        for (int i = 0; i < pocet; i++) { g.Svet.Vahy(xs[i], ys[i]); } Console.WriteLine($"  Svet.Vahy {sw.Elapsed.TotalSeconds * 1e6 / pocet:F2} µs"); sw.Restart();
        double q = 0; for (int i = 0; i < pocet; i++) q += g.Svet.VyskaW(xs[i], ys[i], g.Svet.Vahy(xs[i], ys[i])); Console.WriteLine($"  Vahy+VyskaW {sw.Elapsed.TotalSeconds * 1e6 / pocet:F2} µs"); sw.Restart();
        { long al = GC.GetAllocatedBytesForCurrentThread(); sw.Restart(); int nn = 0;
          for (int i = 0; i < pocet; i++) { var ww = g.Svet.Vahy(xs[i], ys[i]); nn += g.Svet.Horniny.Horniny(xs[i], ys[i], ww).Count; }
          Console.WriteLine($"  Vahy+Horniny (MapaHornin) {sw.Elapsed.TotalSeconds * 1e6 / pocet:F2} µs, {(GC.GetAllocatedBytesForCurrentThread() - al) / (double)pocet / 1e3:F1} kB"); }
        sw.Restart();
        for (int i = 0; i < pocet; i++) q += g.Svet.VyskaTvar(xs[i], ys[i]); Console.WriteLine($"  VyskaTvar {sw.Elapsed.TotalSeconds * 1e6 / pocet:F2} µs ({q:F0})");
    }

    private static double Korel(double[] a, double[] b)
    {
        double ma = a.Average(), mb = b.Average(), sab = 0, saa = 0, sbb = 0;
        for (int i = 0; i < a.Length; i++) { double x = a[i] - ma, y = b[i] - mb; sab += x * y; saa += x * x; sbb += y * y; }
        return saa > 0 && sbb > 0 ? sab / Math.Sqrt(saa * sbb) : double.NaN;
    }
}
