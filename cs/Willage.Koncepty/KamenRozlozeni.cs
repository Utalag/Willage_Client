namespace Willage.Koncepty;

/// <summary>Jedno umístění kamene ve světě (buňka 0,25 m, Y nahoru).</summary>
public readonly record struct UmisteniKamen(
    int X, int Y, int Z,
    int Tvar,
    int Textura,          // 0 masivní, 1 vrstvený, 2 lavicový
    float Px, float Py, float Pz,
    float Rx, float Ry, float Rz,
    float Sx, float Sy, float Sz,
    bool Spicaty,
    int SirkaBunek);

/// <summary>Tvar ostrova 8×8×8 a deterministické rozložení kamenů na obnažených buňkách.</summary>
public static class KamenRozlozeni
{
    public const int N = VoxelSit.N;
    public const float BunkaM = VoxelSit.BunkaM;

    public static int Idx(int x, int y, int z) => VoxelSit.Idx(x, y, z);
    public static bool Vevnitr(int x, int y, int z) => VoxelSit.Vevnitr(x, y, z);

    public static bool Plna(bool[] b, int x, int y, int z) =>
        Vevnitr(x, y, z) && b[Idx(x, y, z)];

    public static bool Obnazena(bool[] b, int x, int y, int z)
    {
        if (!Plna(b, x, y, z)) return false;
        return !Plna(b, x + 1, y, z) || !Plna(b, x - 1, y, z)
            || !Plna(b, x, y + 1, z) || !Plna(b, x, y - 1, z)
            || !Plna(b, x, y, z + 1) || !Plna(b, x, y, z - 1);
    }

    /// <summary>Ostrov: horní vrstvy skoro plné, dolů se zužuje. Okraj je nepravidelný ze seedu.</summary>
    public static bool[] Ostrov(int seed = 1)
    {
        var b = new bool[N * N * N];
        // poloměr v buňkách od středu (3,5; 3,5), y = 0 dole … 7 nahoře
        float[] r = [0.85f, 1.15f, 1.55f, 2.05f, 2.55f, 3.05f, 3.40f, 3.55f];
        for (int z = 0; z < N; z++)
        for (int y = 0; y < N; y++)
        for (int x = 0; x < N; x++)
        {
            float dx = x + 0.5f - 3.5f, dz = z + 0.5f - 3.5f;
            float d = MathF.Sqrt(dx * dx + dz * dz);
            float n = ((HashI(x, y, z, seed) & 0xFFFF) / 65535f - 0.35f) * 0.7f;
            b[Idx(x, y, z)] = d <= r[y] + n;
        }
        return b;
    }

    public static int PocetPlnych(bool[] b) => b.Count(v => v);
    public static int PocetObnazenych(bool[] b)
    {
        int n = 0;
        for (int z = 0; z < N; z++)
        for (int y = 0; y < N; y++)
        for (int x = 0; x < N; x++)
            if (Obnazena(b, x, y, z)) n++;
        return n;
    }

    public static int PocetVeVrstve(bool[] b, int y)
    {
        int n = 0;
        for (int z = 0; z < N; z++)
        for (int x = 0; x < N; x++)
            if (Plna(b, x, y, z)) n++;
        return n;
    }

    /// <param name="slucovat">Když true, část vodorovných sousedů se spojí do kvádru 2×1 (lavice).</param>
    public static List<UmisteniKamen> Rozloz(bool[] bunky, int seed = 1, float bunkaM = BunkaM, bool slucovat = true)
    {
        if (bunky.Length != N * N * N) throw new ArgumentException("Očekávám 8×8×8 buněk.", nameof(bunky));
        var pouzito = new bool[N * N * N];
        var seznam = new List<UmisteniKamen>(128);
        for (int z = 0; z < N; z++)
        for (int y = 0; y < N; y++)
        for (int x = 0; x < N; x++)
        {
            if (pouzito[Idx(x, y, z)] || !Obnazena(bunky, x, y, z)) continue;
            bool pod = Plna(bunky, x, y - 1, z);
            // špička jen na spodku ostrova (pár krápníků), ne na každé římse boku
            bool spicaty = !pod && y <= 2;
            int h = HashI(x, y, z, seed);
            int sirka = 1, sx = 0, sz = 0;
            if (slucovat && !spicaty && (h & 3) == 0)
            {
                // zkusit sloučit s +X nebo +Z, když je soused taky obnažený a má pod sebou zemi
                if (ZkousetSlouc(bunky, pouzito, x + 1, y, z)) { sirka = 2; sx = 1; }
                else if (ZkousetSlouc(bunky, pouzito, x, y, z + 1)) { sirka = 2; sz = 1; }
            }
            pouzito[Idx(x, y, z)] = true;
            if (sirka == 2) pouzito[Idx(x + sx, y, z + sz)] = true;

            int tvar = spicaty ? KamenTvar.Kvadru + (h >> 2) % KamenTvar.Spicatych : (h >> 2) % KamenTvar.Kvadru;
            bool nad = Plna(bunky, x, y + 1, z);
            int textura = spicaty ? (h >> 5) % 2
                : !nad ? ((h >> 5) % 3 == 0 ? 0 : 1)
                : 1 + ((h >> 5) & 1);

            float cx = (x + sx * 0.5f + 0.5f) * bunkaM;
            float cy = (y + 0.5f) * bunkaM;
            float cz = (z + sz * 0.5f + 0.5f) * bunkaM;
            float off = 0.03f * bunkaM;
            cx += ((h >> 8 & 255) / 255f - 0.5f) * 2 * off;
            cz += ((h >> 16 & 255) / 255f - 0.5f) * 2 * off;
            if (spicaty) cy -= 0.02f * bunkaM;

            float ry = ((h >> 6 & 255) / 255f - 0.5f) * 0.42f;          // ±12°
            float rx = spicaty ? 0 : ((h >> 10 & 255) / 255f - 0.5f) * 0.16f; // ±4,5°
            float rz = spicaty ? 0 : ((h >> 14 & 255) / 255f - 0.5f) * 0.16f;

            float mer = bunkaM * (0.94f + 0.08f * ((h >> 18 & 255) / 255f));
            float mx = mer * (sirka == 2 && sx == 1 ? 1.92f : 1f);
            float mz = mer * (sirka == 2 && sz == 1 ? 1.92f : 1f);
            float my = mer * (spicaty ? 1f : 0.96f + 0.06f * ((h >> 20 & 127) / 127f));

            seznam.Add(new UmisteniKamen(x, y, z, tvar, textura, cx, cy, cz, rx, ry, rz, mx, my, mz, spicaty, sirka));
        }
        return seznam;
    }

    static bool ZkousetSlouc(bool[] b, bool[] pouzito, int x, int y, int z) =>
        Obnazena(b, x, y, z) && !pouzito[Idx(x, y, z)] && Plna(b, x, y - 1, z);

    internal static int HashI(int a, int b, int c, int s)
    {
        unchecked
        {
            int v = (a * 73856093) ^ (b * 19349663) ^ (c * 83492791) ^ (s * (int)2654435761u);
            v = (v ^ (v >> 13)) * 1274126177;
            return (v ^ (v >> 16)) & 0x7FFFFFFF;
        }
    }
}
