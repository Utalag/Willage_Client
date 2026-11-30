namespace Willage.Koncepty;

/// <summary>UV stěny: na každé kostičce zvlášť, nebo ze světové polohy.</summary>
public enum RezimUv { PerVoxel, Svet }

/// <summary>Jeden vrchol culled-face sítě (pozice v místním prostoru bloku, Y nahoru).</summary>
public readonly record struct VrcholSit(
    float X, float Y, float Z,
    float Nx, float Ny, float Nz,
    float U, float V);

/// <summary>
/// Síť 8×8×8 buněk, jen viditelné stěny. Bez závislosti na Godotu.
/// Index buňky: x + 8·y + 64·z. Datová buňka je 0,25 m (docs/sjednoceni 1.1).
/// Pořadí rohů stěn je stejné jako v <c>skala-studie/scripts/cube_mesher.gd</c>.
/// </summary>
public sealed class VoxelSit
{
    public const float BunkaM = 0.25f;
    public const int N = 8;

    public VrcholSit[] Vrcholy { get; init; } = [];
    public int[] Indexy { get; init; } = [];
    public int Sten { get; init; }

    public static int Idx(int x, int y, int z) => x + N * (y + N * z);

    public static bool Vevnitr(int x, int y, int z) =>
        (uint)x < N && (uint)y < N && (uint)z < N;

    public static bool[] PlnaKostka()
    {
        var b = new bool[N * N * N];
        Array.Fill(b, true);
        return b;
    }

    /// <summary>Schody podél +X v lokálních indexech: buňka existuje, když y ≤ x.</summary>
    public static bool[] Schody()
    {
        var b = new bool[N * N * N];
        for (int z = 0; z < N; z++)
        for (int y = 0; y < N; y++)
        for (int x = 0; x < N; x++)
            b[Idx(x, y, z)] = y <= x;
        return b;
    }

    /// <summary>
    /// Plná kostka s vykousnutým rohem 4×4×4 (x,y,z ≥ 4) — vidět vnitřní stěny.
    /// </summary>
    public static bool[] Vykus()
    {
        var b = PlnaKostka();
        for (int z = 4; z < N; z++)
        for (int y = 4; y < N; y++)
        for (int x = 4; x < N; x++)
            b[Idx(x, y, z)] = false;
        return b;
    }

    /// <summary>
    /// Schody přes dva sousední bloky: solid, když y ≤ (světové x) / 2.
    /// <paramref name="pocatekXBunek"/> je 0 pro levý blok a 8 pro pravý.
    /// </summary>
    public static bool[] SchodySvet(int pocatekXBunek)
    {
        var b = new bool[N * N * N];
        for (int z = 0; z < N; z++)
        for (int y = 0; y < N; y++)
        for (int x = 0; x < N; x++)
            b[Idx(x, y, z)] = y <= (x + pocatekXBunek) / 2;
        return b;
    }

    /// <summary>
    /// Je buňka plná? Souřadnice můžou být mimo 0..7 (sousední blok na +X / −X / …).
    /// Mimo známé bloky je vzduch.
    /// </summary>
    public static Func<int, int, int, bool> Obsazeni(bool[] bunky, bool[]? plusX = null, bool[]? minusX = null)
    {
        return (x, y, z) =>
        {
            if (Vevnitr(x, y, z)) return bunky[Idx(x, y, z)];
            if (plusX is not null && x >= N && x < 2 * N && Vevnitr(x - N, y, z)) return plusX[Idx(x - N, y, z)];
            if (minusX is not null && x < 0 && x >= -N && Vevnitr(x + N, y, z)) return minusX[Idx(x + N, y, z)];
            return false;
        };
    }

    /// <summary>Světové UV z polohy a normály osově zarovnané stěny.</summary>
    public static (float U, float V) UvSvet(float wx, float wy, float wz, int nx, int ny, int nz, float mereni, float ox, float oy, float oz)
    {
        float s = mereni <= 0 ? 1e-5f : mereni;
        if (nx != 0) return ((wz + oz) / s, (wy + oy) / s);
        if (ny != 0) return ((wx + ox) / s, (wz + oz) / s);
        return ((wx + ox) / s, (wy + oy) / s);
    }

    public static (float U, float V) UvPerVoxel(float cx, float cy, float cz, int nx, int ny, int nz)
    {
        if (nx != 0) return (cz, cy);
        if (ny != 0) return (cx, cz);
        return (cx, cy);
    }

    // Pořadí jako cube_mesher.gd: (nx,ny,nz) a 4 rohy v jednotkové buňce.
    static readonly (int Nx, int Ny, int Nz, (int Cx, int Cy, int Cz)[] Rohy)[] Steny =
    [
        (0, 1, 0, [(0, 1, 0), (1, 1, 0), (1, 1, 1), (0, 1, 1)]),
        (0, -1, 0, [(0, 0, 0), (0, 0, 1), (1, 0, 1), (1, 0, 0)]),
        (1, 0, 0, [(1, 0, 0), (1, 0, 1), (1, 1, 1), (1, 1, 0)]),
        (-1, 0, 0, [(0, 0, 0), (0, 1, 0), (0, 1, 1), (0, 0, 1)]),
        (0, 0, 1, [(0, 0, 1), (0, 1, 1), (1, 1, 1), (1, 0, 1)]),
        (0, 0, -1, [(0, 0, 0), (1, 0, 0), (1, 1, 0), (0, 1, 0)]),
    ];

    /// <param name="pocatek">Světová poloha rohu buňky (0,0,0) — jen pro výpočet world UV, vrcholy zůstanou místní.</param>
    public static VoxelSit Sestav(
        bool[] bunky,
        RezimUv rezim,
        float bunkaM = BunkaM,
        float metryNaOpakovani = 1f,
        (float X, float Y, float Z) offset = default,
        (float X, float Y, float Z) pocatek = default,
        Func<int, int, int, bool>? jePlna = null)
    {
        if (bunky.Length != N * N * N) throw new ArgumentException("Očekávám 8×8×8 buněk.", nameof(bunky));
        jePlna ??= Obsazeni(bunky);

        var vrcholy = new List<VrcholSit>(512);
        var indexy = new List<int>(768);
        int sten = 0;

        for (int z = 0; z < N; z++)
        for (int y = 0; y < N; y++)
        for (int x = 0; x < N; x++)
        {
            if (!jePlna(x, y, z)) continue;
            foreach (var s in Steny)
            {
                if (jePlna(x + s.Nx, y + s.Ny, z + s.Nz)) continue;
                int i0 = vrcholy.Count;
                foreach (var (cx, cy, cz) in s.Rohy)
                {
                    float lx = (x + cx) * bunkaM, ly = (y + cy) * bunkaM, lz = (z + cz) * bunkaM;
                    float wx = pocatek.X + lx, wy = pocatek.Y + ly, wz = pocatek.Z + lz;
                    var (u, v) = rezim == RezimUv.Svet
                        ? UvSvet(wx, wy, wz, s.Nx, s.Ny, s.Nz, metryNaOpakovani, offset.X, offset.Y, offset.Z)
                        : UvPerVoxel(cx, cy, cz, s.Nx, s.Ny, s.Nz);
                    vrcholy.Add(new VrcholSit(lx, ly, lz, s.Nx, s.Ny, s.Nz, u, v));
                }
                indexy.Add(i0); indexy.Add(i0 + 1); indexy.Add(i0 + 2);
                indexy.Add(i0); indexy.Add(i0 + 2); indexy.Add(i0 + 3);
                sten++;
            }
        }

        return new VoxelSit { Vrcholy = [.. vrcholy], Indexy = [.. indexy], Sten = sten };
    }
}
