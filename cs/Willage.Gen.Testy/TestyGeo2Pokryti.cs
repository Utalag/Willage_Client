using System.Diagnostics;
using Willage.Gen.Data;
using Willage.Gen.Geo2;
using Willage.Gen.Geologie;
using Willage.Gen.Svet;

namespace Willage.Gen.Testy;

/// <summary>
/// Výběr bloků s velkým kontaktem (krok 2, geo2-pomer): <c>--jen=GEO2POKRYTI --seed=S [--vzorek=8] [--top=10]</c>.
/// Pro bloky 128 m celého světa vzorek n×n sloupců GEO1 → podíl sloupců se skarnem; příznak sopky (blok protíná úpatí)
/// a švu mince (blok posunutý o 64 m v x přes šev bloků s různou mincí). Jen měření.
/// </summary>
public static class TestyGeo2Pokryti
{
    public static void Spust(string data, long seed, int vz, int top)
    {
        var d = DataSveta.Najdi(AppContext.BaseDirectory);
        var kat = KatalogGeo2.ZeSouboru(Path.Combine(data, "materials-catalog-v1.json"));
        int skarn = kat.PodleKlice("skarn")!.Id;
        // proxy kontaktu GEO2 (skarn_kontakt): ve vrstvách sloupce leží karbonát (náhrada) přímo nad granitoidem (cíl kontaktu) pod povrchem
        var granit = new bool[kat.MaxId + 1]; var karb = new bool[kat.MaxId + 1];
        foreach (var k in new[] { "granite", "granodiorite", "leucogranite", "granite_massif" }) { var m = kat.PodleKlice(k); if (m is not null) granit[m.Id] = true; }
        foreach (var k in new[] { "deep_limestone", "cave_limestone", "dolomite" }) { var m = kat.PodleKlice(k); if (m is not null) karb[m.Id] = true; }
        var p = new ParametrySveta { Seed = seed };
        var g0 = new GeologieCs(p, d);
        double B = 128.0; int nbx = (int)Math.Floor(p.PlanetaXM / B), nby = (int)Math.Floor(p.PlanetaYM / B);
        var sw = Stopwatch.StartNew();
        // řádky: (ox, oy, druh, podíl skarnu, podíl sloupců nad mořem)
        var vys = new List<(double ox, double oy, string druh, double skarn, double souse, double kontakt)>(); object zamek = new();
        var sopky = g0.Svet.Sopky.Seznam;
        Parallel.For(0, nbx, () => g0.Klon(), (bx, _, g) =>
        {
            var lok = new List<(double, double, string, double, double, double)>();
            for (int by = 0; by < nby; by++)
            {
                foreach (var posun in new[] { 0.0, 64.0 })
                {
                    double ox = bx * B + posun, oy = by * B;
                    string druh = "blok";
                    if (posun > 0)
                    {
                        // šev mince x = (bx + 1)·128 uprostřed bloku: jen když se mince bloků liší
                        if (g.Geo.Mince.Blok(bx, by) == g.Geo.Mince.Blok(bx + 1, by)) continue;
                        druh = "šev mince";
                    }
                    else
                        for (int i = 0; i < sopky.Count; i++)
                        {
                            double cx = Math.Clamp(sopky[i].X, ox, ox + B), cy = Math.Clamp(sopky[i].Y, oy, oy + B);
                            if ((cx - sopky[i].X) * (cx - sopky[i].X) + (cy - sopky[i].Y) * (cy - sopky[i].Y) < sopky[i].R * sopky[i].R) { druh = "sopka"; break; }
                        }
                    int sk = 0, nad = 0, kon = 0;
                    for (int i = 0; i < vz; i++)
                    for (int j = 0; j < vz; j++)
                    {
                        double x = ox + (i + 0.5) * B / vz, y = oy + (j + 0.5) * B / vz;
                        var s = g.Geo.VyplnSloupec(x, y, 0.25, 128.0);
                        bool ma = false; foreach (var m in s) if (m == skarn) { ma = true; break; }
                        if (ma) sk++;
                        if (g.Svet.Vyska(x, y) > p.HladinaMoreM) nad++;
                        var h = g.Geo.Hranice(x, y);
                        for (int q = 1; q < h.Count; q++)
                            if (h[q - 1].Id < granit.Length && granit[h[q - 1].Id] && h[q].Id < karb.Length && karb[h[q].Id]) { kon++; break; }
                    }
                    lok.Add((ox, oy, druh, sk / (double)(vz * vz), nad / (double)(vz * vz), kon / (double)(vz * vz)));
                }
            }
            lock (zamek) vys.AddRange(lok);
            return g;
        }, _ => { });
        Console.WriteLine($"- GEO2POKRYTI seed {seed}: {vys.Count:N0} bloků ({nbx}×{nby} + švy), vzorek {vz}×{vz}, {sw.Elapsed.TotalSeconds:F1} s");
        foreach (var druh in new[] { "blok", "sopka", "šev mince" })
        {
            var l = vys.Where(v => v.druh == druh).OrderByDescending(v => v.kontakt).ThenByDescending(v => v.skarn).ThenBy(v => v.ox).ThenBy(v => v.oy).ToList();
            int sNenul = l.Count(v => v.kontakt > 0);
            Console.WriteLine($"  {druh}: {l.Count:N0} bloků, s kontaktem granitoid–karbonát {sNenul:N0}, medián podílu u nich {(sNenul > 0 ? l.Where(v => v.kontakt > 0).Select(v => v.kontakt).OrderBy(v => v).ElementAt(sNenul / 2) : 0):P1}");
            foreach (var v in l.Take(top)) Console.WriteLine(FormattableString.Invariant($"    ({v.ox}, {v.oy}) kontakt {v.kontakt:P1}, skarn GEO1 {v.skarn:P1}, nad mořem {v.souse:P0}"));
            Console.WriteLine("    -- na souši (nad mořem ≥ 75 %):");
            foreach (var v in l.Where(v => v.souse >= 0.75).Take(top)) Console.WriteLine(FormattableString.Invariant($"    ({v.ox}, {v.oy}) kontakt {v.kontakt:P1}, skarn GEO1 {v.skarn:P1}, nad mořem {v.souse:P0}"));
        }
        foreach (var (x, y) in new[] { (1664.0, 1728.0), (3904.0, 1344.0), (1984.0, 2560.0), (1856.0, 1024.0), (2048.0, 1024.0), (3000.0, 2000.0) })
        {
            var v = vys.FirstOrDefault(q => q.ox == x && q.oy == y);
            if (v.druh is not null) Console.WriteLine(FormattableString.Invariant($"  kontrolní ({x}, {y}) [{v.druh}]: kontakt {v.kontakt:P1}, skarn GEO1 {v.skarn:P1}"));
        }
    }
}
