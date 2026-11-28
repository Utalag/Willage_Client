using Willage.Gen.Data;
using Willage.Gen.Geo2;
using Willage.Gen.Geologie;
using Willage.Gen.Svet;

namespace Willage.Gen.Testy;

/// <summary>Regresní testy GEO2 nalezené při V8 (srovnání GEO2 × GEO1 smazáno s GEO1; výsledky V8 zůstávají v docs/sjednoceni/reporty/geo2-v8-prop.md). Nepotřebují GEO1.</summary>
public static class TestyGeo2Regrese
{
    /// <summary>Regrese nalezená V8: sopka – běhy + raster == Bod ve všech buňkách sloupců přes povrch kuželu (pruh [zPovKuz − 0,5; zPovKuz + 0,5], vč. proužku 0,05 m nad kuželem).</summary>
    public static void RegreseSopka(string data)
    {
        T.Sekce("GEO2 V8: sopka – raster z běhů == Bod u povrchu kuželu (regrese zlomu zPovKuz)");
        var d = DataSveta.Najdi(AppContext.BaseDirectory); var kat = KatalogGeo2.ZeSouboru(Path.Combine(data, "materials-catalog-v1.json"));
        var g = new GeologieCs(new ParametrySveta(), d); var q = g.Svet.Sopky.Seznam[0];
        double ox = Math.Floor(q.X + 0.4 * q.R - 64), oy = Math.Floor(q.Y - 64);
        var (k, r) = Willage.Gen.Geo2.E84.KontextBlokuE84.Sestav(g.Geo, kat, Willage.Gen.Geo2.E84.SadaE84.Json(d), OblastBloku.Ctverec(ox, oy, 128), null, 1);
        T.Je(r.Ok, "kontext s volcano");
        if (!r.Ok) return;
        var rnd = new Random(88); long bunek = 0, ruzne = 0; var v = new Vzorek[512];
        for (int i = 0; i < 4000; i++)
        {
            double x = ox + rnd.NextDouble() * 128, y = oy + rnd.NextDouble() * 128;
            var (bi, br2) = g.Geo.Sopky.Nejblizsi(x, y); if (bi < 0) continue;
            double zk = q.VyskaOkoli + g.Svet.Sopky.Kuzel(bi, Math.Sqrt(br2)), zp = k.Povrch(x, y);
            // výška buňky 0,0625 m kolem zPovKuz: proužek 0,05 m nad kuželem pokryje aspoň jeden střed
            double z0 = Math.Max(0, Math.Floor((zk - 0.5) * 16) / 16);
            k.Sloupec(x, y, z0, 0.0625, v.AsSpan(0, 16));
            for (int j = 0; j < 16; j++)
            {
                double z = z0 + (j + 0.5) * 0.0625; if (z > zp) continue;
                bunek++; if (v[j].Material != k.Chronologie.Vzorek(x, y, z, zp).Material) ruzne++;
            }
        }
        Console.WriteLine($"  buněk {bunek:N0}, raster ≠ Bod {ruzne:N0}");
        T.Je(bunek > 10_000 && ruzne == 0, "sopka: raster z běhů == Bod u povrchu kuželu");
    }

    /// <summary>
    /// Regrese `SkarnJine` (blok 3904, 1344): 2 buňky, kde GEO1 dávalo skarn, GEO2 karbonát (GEO1 smazáno, srovnání v `geo2-v8-prop.md`). Příčina není chyba GEO2: v q′ = π + η·u (kontrakt 2.5, R5) je za bočním okrajem granitové plochy
    /// ortorula, `hostitel_okoli` selže. Test: obě buňky nejsou skarn, D < 0,625 m bez odhadu, pásmo neplatí, raster == Bod.
    /// </summary>
    public static void RegreseSkarnJine(string data)
    {
        T.Sekce("GEO2 V8: SkarnJine – okraj plochy cíle, hostitel_okoli v q′ (regrese)");
        var d = DataSveta.Najdi(AppContext.BaseDirectory); var kat = KatalogGeo2.ZeSouboru(Path.Combine(data, "materials-catalog-v1.json"));
        var g = new GeologieCs(new ParametrySveta(), d);
        double ox = 3904, oy = 1344;
        var bunky = new[] { (X: 3942.625, Y: 1378.875, Z: 37.125), (X: 3944.125, Y: 1382.125, Z: 37.375) };
        var (k, r) = Willage.Gen.Geo2.E84.KontextBlokuE84.Sestav(g.Geo, kat, Willage.Gen.Geo2.E84.SadaE84.Json(d), OblastBloku.Ctverec(ox, oy, 128), null, Environment.ProcessorCount);
        T.Je(r.Ok, "kontext bloku (3904, 1344)");
        if (!r.Ok) return;
        var c = k.Chronologie; int iu = c.IndexUdalosti("skarn_kontakt"); var kp = (KontaktniPasmo)c.Udalosti[iu].Kontakt!; int skarn = kat.PodleKlice("skarn")!.Id;
        var v = new Vzorek[512];
        foreach (var b in bunky)
        {
            k.Sloupec(b.X, b.Y, 0, 0.25, v);
            int iz = (int)Math.Floor(b.Z / 0.25);
            double zp = k.Povrch(b.X, b.Y); var st = c.BodPred(iu, b.X, b.Y, b.Z, zp);
            bool je = kp.Nejblizsi(b.X, b.Y, b.Z, out var bp);
            bool plati = kp.Plati(b.X, b.Y, b.Z, st, c, iu, zp, out bool odhad);
            Console.WriteLine($"  ({b.X}, {b.Y}, {b.Z}): GEO2 {kat.PodleId(v[iz].Material)?.Klic}, D {bp.D:F3}, odhad {odhad}, pásmo platí {plati}");
            T.Je(v[iz].Material != skarn, $"buňka ({b.X}, {b.Y}, {b.Z}): GEO2 není skarn (GEO1 tu dávalo skarn)");
            T.Je(je && !odhad && bp.D < 0.625 && !plati, $"buňka ({b.X}, {b.Y}, {b.Z}): D < 0,625 m bez odhadu, pásmo neplatí (selhává hostitel_okoli)");
            T.Je(v[iz].Material == c.Vzorek(b.X, b.Y, b.Z, zp).Material, $"buňka ({b.X}, {b.Y}, {b.Z}): raster == Bod");
        }
    }
}
