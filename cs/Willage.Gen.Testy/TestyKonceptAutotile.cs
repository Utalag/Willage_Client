using Willage.Koncepty;

namespace Willage.Gen.Testy;

/// <summary>Masky 0–15, přepočet sousedů po přidání/odebrání, determinismus (bez Godotu).</summary>
public static class TestyKonceptAutotile
{
    public static void Spust()
    {
        T.Sekce("koncept voxel-autotile: masky a přepočet");

        foreach (var smer in AutotileMask.SmerVse)
        {
            for (int maska = 0; maska < AutotileMask.Masek; maska++)
            {
                var b = AutotileMask.KonfigMaska(maska, smer);
                T.Je(AutotileMask.Maska4(b, 3, 3, 3, smer) == maska,
                    $"{smer} maska {maska} (vyšlo {AutotileMask.Maska4(b, 3, 3, 3, smer)})");
            }
        }

        // soused existuje, ale stěna není obnažená → bit se nepočítá
        var zakryt = AutotileMask.KonfigMaska(1, SmerSteny.PlusY); // soused +X
        AutotileMask.Pridej(zakryt, 4, 4, 3); // nad +X sousedem
        T.Je(AutotileMask.Maska4(zakryt, 3, 3, 3, SmerSteny.PlusY) == 0,
            "soused se zakrytou +Y stěnou nepočítá do masky");

        var plna = VoxelSit.PlnaKostka();
        T.Je(AutotileMask.Maska4(plna, 3, 3, 3, SmerSteny.PlusY) < 0, "uvnitř plné kostky není +Y");
        T.Je(AutotileMask.Maska4(plna, 3, 7, 3, SmerSteny.PlusY) == 15, "střed temene plné kostky: maska 15");
        // roh (0,7,0): sousedé +X a +Z jsou obnažení → bity 0 a 1 → maska 3
        T.Je(AutotileMask.Maska4(plna, 0, 7, 0, SmerSteny.PlusY) == 3, "roh temene (0,7,0): jen +U a +V → maska 3");
        T.Je(AutotileMask.Maska4(plna, 0, 3, 3, SmerSteny.PlusX) < 0, "−X strana plné kostky nemá +X stěnu");
        T.Je(AutotileMask.Maska4(plna, 7, 3, 3, SmerSteny.PlusX) == 15, "střed +X stěny plné kostky: maska 15");

        // skryté směry nejsou ve Vsechny
        var vs = AutotileMask.Vsechny(plna, karty: false);
        T.Je(vs.All(s => s.Smer is SmerSteny.PlusY or SmerSteny.PlusX or SmerSteny.PlusZ) && vs.Count > 0,
            "Vsechny vrací jen +X/+Y/+Z");
        T.Je(vs.All(s => s.Maska is >= 0 and <= 15), "masky 0–15");

        // determinismus
        var ostrov = AutotileMask.OstrovSDirami(1);
        var a = AutotileMask.Vsechny(ostrov);
        var b2 = AutotileMask.Vsechny(ostrov);
        T.Je(a.SequenceEqual(b2), $"Vsechny ostrov seed 1 je deterministický ({a.Count} stěn/karet)");
        var sit = AutotileSit.Sestav(ostrov);
        var sit2 = AutotileSit.Sestav(ostrov);
        T.Je(StejnaSit(sit, sit2), "síť ostrova je deterministická");
        T.Je(sit.Sten > 0 && sit.Vrcholy.All(v => v.Nx >= -1e-5f && v.Ny >= -1e-5f && v.Nz >= -1e-5f),
            "síť má jen normály +X/+Y/+Z (karty mají +1+1+1)");
        T.Je(sit.Karet == ostrov.Select((_, i) => i).Count(i =>
        {
            int x = i % 8, y = (i / 8) % 8, z = i / 64;
            return ostrov[i] && AutotileMask.JeSpodekVolny(ostrov, x, y, z);
        }), $"karet {sit.Karet} = volných spodek");
        T.Je(AutotileMask.Vsechny(AutotileMask.OstrovSDirami(1), false)
                .Select(s => s.Maska).Distinct().Count() >= 8,
            "ostrov s dírami pokrývá aspoň 8 různých masek (všech 16 je v KonfigMaska)");

        // regrese: odebrání horní buňky změní +Y masku hranového souseda dole vedle
        var hrana = new bool[8 * 8 * 8];
        hrana[AutotileMask.Idx(3, 3, 3)] = true;
        hrana[AutotileMask.Idx(3, 4, 3)] = true; // zakrývá +Y u (3,3,3)
        hrana[AutotileMask.Idx(4, 3, 3)] = true; // vedle, +Y obnažená
        T.Je(AutotileMask.Maska4(hrana, 4, 3, 3, SmerSteny.PlusY) == 0, "před odebráním: (4,3,3) bez in-plane +Y souseda");
        var ph = AutotileMask.PoleMasky(hrana);
        AutotileMask.Odeber(hrana, 3, 4, 3);
        AutotileMask.PrepoctiOkoli(hrana, ph, 3, 4, 3);
        T.Je(ph.SequenceEqual(AutotileMask.PoleMasky(hrana)), "hrana: PrepoctiOkoli = plný přepočet");
        T.Je(ph[AutotileMask.IdxMasky(4, 3, 3, SmerSteny.PlusY)] == 4,
            "po odebrání (3,4,3) má (4,3,3) bit −U (soused (3,3,3) je teď obnažený)");

        // přepočet po odebrání: změní se jen okolí, souhlasí s plným přepočtem
        var grid = AutotileMask.OstrovSDirami(1);
        var pole = AutotileMask.PoleMasky(grid);
        // najdi plnou buňku, která není úplně na okraji bloku (má sousedy)
        int vzdX = 0, vzdY = 7, vzdZ = 0;
        int tx = -1, ty = -1, tz = -1;
        for (int z = 0; z < 8 && tx < 0; z++)
        for (int y = 0; y < 8 && tx < 0; y++)
        for (int x = 0; x < 8 && tx < 0; x++)
            if (AutotileMask.Plna(grid, x, y, z)
                && !AutotileMask.DotceneBunky(x, y, z).Contains((vzdX, vzdY, vzdZ)))
            { tx = x; ty = y; tz = z; }
        T.Je(tx >= 0 && AutotileMask.Plna(grid, tx, ty, tz), $"testovací buňka ostrova je plná ({tx},{ty},{tz})");
        T.Je(!AutotileMask.DotceneBunky(tx, ty, tz).Contains((vzdX, vzdY, vzdZ)),
            "vzdálená buňka není v DotceneBunky");
        int predVzd = pole[AutotileMask.IdxMasky(vzdX, vzdY, vzdZ, SmerSteny.PlusY)];
        var predOkoli = SnapshotOkoli(pole, tx, ty, tz);

        T.Je(AutotileMask.Odeber(grid, tx, ty, tz), "odeber buňku");
        AutotileMask.PrepoctiOkoli(grid, pole, tx, ty, tz);
        var plne = AutotileMask.PoleMasky(grid);
        T.Je(pole.SequenceEqual(plne), "po odebrání: PrepoctiOkoli = plný přepočet");
        T.Je(pole[AutotileMask.IdxMasky(vzdX, vzdY, vzdZ, SmerSteny.PlusY)] == predVzd,
            "vzdálená maska se odebráním nezměnila");
        T.Je(pole[AutotileMask.IdxMasky(tx, ty, tz, SmerSteny.PlusY)] < 0,
            "odebraná buňka už nemá stěny");
        T.Je(predOkoli.Length > 0, "okolí má uložené masky k porovnání");
        T.Je(pole[AutotileMask.IdxMasky(tx, ty, tz, SmerSteny.PlusX)] < 0
            && pole[AutotileMask.IdxMasky(tx, ty, tz, SmerSteny.PlusZ)] < 0,
            "odebraná buňka nemá ani +X ani +Z stěnu");

        // přidání zpět
        T.Je(AutotileMask.Pridej(grid, tx, ty, tz), "přidej buňku zpět");
        AutotileMask.PrepoctiOkoli(grid, pole, tx, ty, tz);
        T.Je(pole.SequenceEqual(AutotileMask.PoleMasky(grid)), "po přidání: PrepoctiOkoli = plný přepočet");
        T.Je(AutotileMask.Vsechny(grid).SequenceEqual(AutotileMask.Vsechny(AutotileMask.OstrovSDirami(1))),
            "po přidání zpět je ostrov stejný jako na začátku");

        // paprsek shora na temeno plné kostky
        var plnaSit = AutotileSit.Sestav(plna, karty: false);
        // paprsek proti +Y stěně buňky (3,7,3): z (3.5, 10, 3.5)*0.25 směrem (0,-1,0)
        float m = AutotileMask.BunkaM;
        var hit = AutotileSit.Paprsok(plnaSit.Steny, 3.5f * m, 10 * m, 3.5f * m, 0, -1, 0, m);
        T.Je(hit is { X: 3, Y: 7, Z: 3, Smer: SmerSteny.PlusY },
            $"paprsek shora trefil temeno (3,7,3) (vyšlo {hit})");
        var hitAdd = AutotileMask.BunkaPredStenou(hit!.Value.X, hit.Value.Y, hit.Value.Z, hit.Value.Smer);
        T.Je(hitAdd == (3, 8, 3), "přidání nad temenem je mimo blok (8 je mimo)");
    }

    static int[] SnapshotOkoli(int[] pole, int x, int y, int z)
    {
        var s = new List<int>();
        foreach (var c in AutotileMask.DotceneBunky(x, y, z))
        {
            if (!AutotileMask.Vevnitr(c.X, c.Y, c.Z)) continue;
            foreach (var sm in AutotileMask.SmerVse)
                s.Add(pole[AutotileMask.IdxMasky(c.X, c.Y, c.Z, sm)]);
        }
        return [.. s];
    }

    static bool StejnaSit(AutotileSit a, AutotileSit b)
    {
        if (a.Vrcholy.Length != b.Vrcholy.Length || a.Indexy.Length != b.Indexy.Length) return false;
        if (a.Sten != b.Sten || a.Karet != b.Karet) return false;
        for (int i = 0; i < a.Vrcholy.Length; i++)
            if (a.Vrcholy[i] != b.Vrcholy[i]) return false;
        return a.Indexy.SequenceEqual(b.Indexy);
    }
}
