using Willage.Koncepty;

namespace Willage.Gen.Testy;

/// <summary>Meshing a world/per-voxel UV konceptu 8×8×8 (bez Godotu).</summary>
public static class TestyKonceptVoxel
{
    public static void Spust()
    {
        T.Sekce("koncept voxel-textura: meshing a UV");
        const float c = VoxelSit.BunkaM;
        T.Blizko(c, 0.25, 0, "datová buňka 0,25 m");
        T.Je(VoxelSit.N * c == 2f, "blok 8 buněk = 2 m");

        var plna = VoxelSit.Sestav(VoxelSit.PlnaKostka(), RezimUv.PerVoxel);
        T.Je(plna.Sten == 6 * 8 * 8, $"plná kostka 384 stěn ({plna.Sten})");
        T.Je(plna.Vrcholy.Length == 384 * 4 && plna.Indexy.Length == 384 * 6, "4 vrcholy a 6 indexů na stěnu");

        var dva = new bool[8 * 8 * 8];
        dva[VoxelSit.Idx(0, 0, 0)] = dva[VoxelSit.Idx(1, 0, 0)] = true;
        T.Je(VoxelSit.Sestav(dva, RezimUv.PerVoxel).Sten == 10, "dva sousední voxely = 10 stěn");

        var jeden = new bool[8 * 8 * 8];
        jeden[VoxelSit.Idx(3, 3, 3)] = true;
        T.Je(VoxelSit.Sestav(jeden, RezimUv.PerVoxel).Sten == 6, "jeden voxel = 6 stěn");

        T.Je(VoxelSit.Sestav(new bool[8 * 8 * 8], RezimUv.Svet).Sten == 0, "prázdný blok = 0 stěn");

        var a = VoxelSit.PlnaKostka();
        var b = VoxelSit.PlnaKostka();
        var sA = VoxelSit.Sestav(a, RezimUv.Svet, jePlna: VoxelSit.Obsazeni(a, plusX: b));
        var sB = VoxelSit.Sestav(b, RezimUv.Svet, pocatek: (2, 0, 0), jePlna: VoxelSit.Obsazeni(b, minusX: a));
        T.Je(sA.Sten == 384 - 64 && sB.Sten == 384 - 64, $"šev dvou plných bloků: 320 stěn každý ({sA.Sten}, {sB.Sten})");

        // per-voxel: UV v [0,1], nezávislé na světové poloze
        var p0 = VoxelSit.Sestav(VoxelSit.PlnaKostka(), RezimUv.PerVoxel, pocatek: (10, 4, 7));
        T.Je(p0.Vrcholy.All(v => v.U is >= 0 and <= 1 && v.V is >= 0 and <= 1), "per-voxel: UV v [0, 1]");
        var roh = p0.Vrcholy.First(v => v.Nx == 0 && v.Ny == 1 && v.Nz == 0 && v.X == 0 && v.Z == 0);
        T.Je(roh.U == 0 && roh.V == 0, "per-voxel +Y roh (0,1,0) → UV (0, 0)");

        // world UV: +Y stěna, wx,wz / měřítko
        float mer = 2f;
        var w = VoxelSit.Sestav(VoxelSit.PlnaKostka(), RezimUv.Svet, metryNaOpakovani: mer, pocatek: (0, 0, 0));
        var yRoh = w.Vrcholy.First(v => v.Ny == 1 && v.X == 0 && v.Z == 0 && v.Y == 8 * c);
        T.Blizko(yRoh.U, 0, 1e-6, "world +Y roh (0,2,0) U");
        T.Blizko(yRoh.V, 0, 1e-6, "world +Y roh (0,2,0) V");
        var yRoh2 = w.Vrcholy.First(v => v.Ny == 1 && Math.Abs(v.X - 2) < 1e-5 && Math.Abs(v.Z - 2) < 1e-5);
        T.Blizko(yRoh2.U, 1, 1e-6, "world +Y roh (2,2,2) U = 2/2");
        T.Blizko(yRoh2.V, 1, 1e-6, "world +Y roh (2,2,2) V = 2/2");

        // posun počátku změní world UV, ne místní polohu vrcholu
        var w2 = VoxelSit.Sestav(VoxelSit.PlnaKostka(), RezimUv.Svet, metryNaOpakovani: mer, pocatek: (2, 0, 0));
        var y0 = w.Vrcholy.First(v => v.Ny == 1 && v.X == 0 && v.Z == 0);
        var yPosun = w2.Vrcholy.First(v => v.Ny == 1 && v.X == 0 && v.Z == 0);
        T.Blizko(y0.X, yPosun.X, 1e-6, "místní X se posunem bloku nemění");
        T.Blizko(yPosun.U - y0.U, 1, 1e-6, "posun bloku o 2 m / měřítko 2 m → ΔU = 1");

        // návaznost na švu x = 2 m: +X stěna levého a −X stěna pravého, stejné YZ
        var levy = VoxelSit.Sestav(a, RezimUv.Svet, metryNaOpakovani: mer, pocatek: (0, 0, 0));
        var pravy = VoxelSit.Sestav(b, RezimUv.Svet, metryNaOpakovani: mer, pocatek: (2, 0, 0));
        bool navazuje = true;
        foreach (var lv in levy.Vrcholy.Where(v => v.Nx == 1 && Math.Abs(v.X - 2) < 1e-5))
        {
            var pv = pravy.Vrcholy.FirstOrDefault(v => v.Nx == -1 && Math.Abs(v.X) < 1e-5
                && Math.Abs(v.Y - lv.Y) < 1e-5 && Math.Abs(v.Z - lv.Z) < 1e-5);
            if (pv == default || Math.Abs(pv.U - lv.U) > 1e-5 || Math.Abs(pv.V - lv.V) > 1e-5) navazuje = false;
        }
        T.Je(navazuje && levy.Vrcholy.Count(v => v.Nx == 1 && Math.Abs(v.X - 2) < 1e-5) == 8 * 8 * 4,
            "world UV na švu x = 2 m je stejné z obou bloků (64 stěn × 4 rohy)");

        // offset
        var wo = VoxelSit.Sestav(VoxelSit.PlnaKostka(), RezimUv.Svet, metryNaOpakovani: mer, offset: (1, 0, 0));
        var yOff = wo.Vrcholy.First(v => v.Ny == 1 && v.X == 0 && v.Z == 0);
        T.Blizko(yOff.U - y0.U, 0.5, 1e-6, "offset X 1 m / měřítko 2 m → ΔU = 0,5");

        // schody a výkus mají vnitřní stěny (víc než plný plášť by neměly, ale méně vnějších + nové vnitřní)
        var schody = VoxelSit.Sestav(VoxelSit.Schody(), RezimUv.Svet);
        T.Je(schody.Sten > 0 && schody.Sten != 384, $"schody mají {schody.Sten} stěn (ne plný plášť)");
        var vykus = VoxelSit.Sestav(VoxelSit.Vykus(), RezimUv.Svet);
        T.Je(vykus.Sten == 384, $"výkus 4×4×4: 3×16 vnějších pryč, 3×16 vnitřních přibude → 384 ({vykus.Sten})");
        T.Je(vykus.Vrcholy.Any(v => v.Nx == 1 && Math.Abs(v.X - 1) < 1e-5) && vykus.Vrcholy.Any(v => v.Ny == 1 && Math.Abs(v.Y - 1) < 1e-5),
            "výkus má vnitřní stěny (normála do výřezu v x=1 m a y=1 m)");

        var schA = VoxelSit.SchodySvet(0);
        var schB = VoxelSit.SchodySvet(8);
        T.Je(schA[VoxelSit.Idx(7, 3, 0)] && !schA[VoxelSit.Idx(7, 4, 0)], "levý blok: na x=7 je y≤3");
        T.Je(schB[VoxelSit.Idx(0, 4, 0)] && !schB[VoxelSit.Idx(0, 5, 0)], "pravý blok: na světovém x=8 je y≤4 — schody navazují");
    }
}
