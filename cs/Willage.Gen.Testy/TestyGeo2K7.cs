using System.Diagnostics;
using Willage.Gen.Data;
using Willage.Gen.Geo2;
using Willage.Gen.Geo2.E84;
using Willage.Gen.Geologie;
using Willage.Gen.Svet;

namespace Willage.Gen.Testy;

/// <summary>
/// K7 (větev geo2-k7-voda): líný kontext celého světa (<see cref="KontextBloku.Liny"/>, index těles po dlaždicích 128 m) ≡ kontext bloku
/// po buňkách (sloupce z běhů i body) na blocích s kontaktem, se sopkou a bez; a <see cref="SloupceGeo2"/> dává stejné sloupce před
/// i po sestavení bloku (práh <see cref="SloupceGeo2.PrahSloupcu"/>). <c>--jen=GEO2K7</c>.
/// </summary>
public static class TestyGeo2K7
{
    public static int Spust(string data)
    {
        var d = DataSveta.Najdi(AppContext.BaseDirectory);
        var kat = KatalogGeo2.ZeSouboru(Path.Combine(data, "materials-catalog-v1.json"));
        string json = SadaE84.Json(d);
        int chyb = 0;
        foreach (var (seed, bx, by, popis) in new[] { (7, 1664, 1728, "kontakt (pomalý blok)"), (7, 2048, 1920, "sopka"), (100, 1024, 1024, "běžný") })
        {
            var geo = new GeoVrstvy(new SvetFn(new ParametrySveta { Seed = seed }, d), d);
            var r = KompilatorChronologie.Kompiluj(UdalostiJson.Nacti(json), kat, new TovarnaE84(geo, indexBloku: true), MoznostiKompilace.Vychozi);
            var lk = KontextBloku.Liny(r.Chronologie!);
            var sw = Stopwatch.StartNew();
            var (kb, _) = KontextBlokuE84.Sestav(geo, kat, json, OblastBloku.Ctverec(bx, by, 128), null, 0);
            double tBlok = sw.Elapsed.TotalMilliseconds;
            var a = new Vzorek[512]; var b = new Vzorek[512]; long n = 0, ruz = 0;
            sw.Restart();
            for (int i = 0; i < 32; i++) for (int j = 0; j < 32; j++)
            {
                double x = bx + 4 * i + 1.37, y = by + 4 * j + 2.11;
                lk.Sloupec(x, y, 0, 0.25, a); kb.Sloupec(x, y, 0, 0.25, b);
                for (int k = 0; k < 512; k++) { n++; if (!a[k].Equals(b[k])) ruz++; }
            }
            double tSl = sw.Elapsed.TotalMilliseconds;
            var rnd = new Random(seed); long nb = 0, rb = 0;
            for (int i = 0; i < 20000; i++)
            {
                double x = bx + rnd.NextDouble() * 128, y = by + rnd.NextDouble() * 128, z = rnd.NextDouble() * 128;
                nb++; if (!lk.Vzorek(x, y, z).Equals(kb.Vzorek(x, y, z))) rb++;
            }
            Console.WriteLine($"  seed {seed} ({bx},{by}) {popis}: sloupce {n:N0} buněk, různých {ruz}; body {nb:N0}, různých {rb} (kontext bloku {tBlok:F0} ms, 1024 sloupců obojím {tSl:F0} ms)");
            if (ruz + rb > 0) chyb++;
        }
        {
            // SloupceGeo2: prvních PrahSloupcu sloupců bloku z líného kontextu, pak z bloku – výsledek stejný
            var p = new ParametrySveta { Seed = 7 };
            var s = new SloupceGeo2(new SvetFn(p, d), d);
            var prvni = new List<byte[]>(); var body = new List<(double, double)>();
            for (int i = 0; i < SloupceGeo2.PrahSloupcu + 64; i++) { double x = 1664 + (i % 64) * 2 + 0.5, y = 1728 + (i / 64) * 2 + 0.5; body.Add((x, y)); prvni.Add(s.Sloupec(x, y)); }
            int ruz = 0;
            for (int i = 0; i < body.Count; i++) if (!prvni[i].AsSpan().SequenceEqual(s.Sloupec(body[i].Item1, body[i].Item2))) ruz++;
            Console.WriteLine($"  SloupceGeo2 před/po sestavení bloku: {body.Count} sloupců, různých {ruz}, sestaveno bloků {s.Sestaveno}");
            if (ruz > 0 || s.Sestaveno != 1) chyb++;
        }
        {
            // informativně: o kolik se liší vstup vody (bajtový sloupec) GEO1 × GEO2 v bloku vody 14,14 (seed 49)
            var g1 = new GeologieCs(new ParametrySveta { Seed = 49, GeologieV2 = false }, d);
            var g2 = new GeologieCs(new ParametrySveta { Seed = 49, GeologieV2 = true }, d);
            long n = 0, ruz = 0, ruzVzduch = 0; var sw = Stopwatch.StartNew(); double t1 = 0, t2 = 0;
            for (int i = 0; i < 64; i++) for (int j = 0; j < 64; j++)
            {
                double x = 1792 + 2 * i + 1, y = 1792 + 2 * j + 1;
                sw.Restart(); var a = g1.Sloupec(x, y); t1 += sw.Elapsed.TotalMilliseconds;
                sw.Restart(); var b = g2.Sloupec(x, y); t2 += sw.Elapsed.TotalMilliseconds;
                for (int k = 0; k < a.Length; k++) { n++; if (a[k] != b[k]) { ruz++; if (a[k] == 0 || b[k] == 0) ruzVzduch++; } }
            }
            Console.WriteLine(FormattableString.Invariant($"  vstup vody blok 14,14 (seed 49, 64×64 sloupců po 2 m): buněk {n:N0}, jiný materiál {ruz:N0} ({100.0 * ruz / n:F2} %), z toho volno↔hornina {ruzVzduch:N0}; čas GEO1 {t1:F0} ms, GEO2 {t2:F0} ms (vč. sestavení bloku)"));
        }
        Console.WriteLine(chyb == 0 ? "GEO2K7: OK" : $"GEO2K7: CHYB {chyb}");
        return chyb == 0 ? 0 : 1;
    }
}
