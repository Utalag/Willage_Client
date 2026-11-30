namespace Willage.Koncepty;

/// <summary>Vrchol autotile sítě: UV dlaždice, UV2.x = id vrstvy (0–16), barva = odstín směru.</summary>
public readonly record struct VrcholAutotile(
    float X, float Y, float Z,
    float Nx, float Ny, float Nz,
    float U, float V,
    float Vrstva,
    float R, float G, float B);

/// <summary>Síť jen tří viditelných směrů + volitelné karty pod spodkem. Bez Godotu.</summary>
public sealed class AutotileSit
{
    public const float Epsilon = 0.0015f; // po normále, proti z-fight v iso
    public const float KartaVyskaNasobek = 1.7f;
    public const float KartaSirkaNasobek = 0.82f;

    public VrcholAutotile[] Vrcholy { get; init; } = [];
    public int[] Indexy { get; init; } = [];
    public int Sten { get; init; }
    public int Karet { get; init; }
    public IReadOnlyList<StenaAutotile> Steny { get; init; } = [];

    public static (float R, float G, float B) Odstin(SmerSteny s) => s switch
    {
        SmerSteny.PlusY => (1.00f, 0.96f, 0.82f), // teplé temeno
        SmerSteny.PlusX => (0.80f, 0.90f, 1.00f), // pravý bok, modrý
        SmerSteny.PlusZ => (1.00f, 0.84f, 0.86f), // levý bok, růžový
        _ => (1, 1, 1),
    };

    public static AutotileSit Sestav(bool[] bunky, float bunkaM = AutotileMask.BunkaM, bool karty = true)
    {
        var steny = AutotileMask.Vsechny(bunky, karty);
        var vr = new List<VrcholAutotile>(steny.Count * 4);
        var ix = new List<int>(steny.Count * 6);
        int nSten = 0, nKart = 0;
        foreach (var st in steny)
        {
            if (st.Karta) { PridatKartu(vr, ix, st, bunkaM); nKart++; }
            else { PridatStenu(vr, ix, st, bunkaM); nSten++; }
        }
        return new AutotileSit { Vrcholy = [.. vr], Indexy = [.. ix], Sten = nSten, Karet = nKart, Steny = steny };
    }

    static void PridatStenu(List<VrcholAutotile> vr, List<int> ix, StenaAutotile st, float m)
    {
        var n = AutotileMask.Normala(st.Smer);
        float ex = n.X * Epsilon, ey = n.Y * Epsilon, ez = n.Z * Epsilon;
        var (r, g, b) = Odstin(st.Smer);
        // 4 rohy v pořadí jako VoxelSit, UV 0–1 podle E0/E1
        var rohy = Rohy(st.Smer);
        var uv = UvRohy(st.Smer);
        int i0 = vr.Count;
        for (int i = 0; i < 4; i++)
        {
            var (cx, cy, cz) = rohy[i];
            var (u, v) = uv[i];
            float x = (st.X + cx) * m + ex;
            float y = (st.Y + cy) * m + ey;
            float z = (st.Z + cz) * m + ez;
            vr.Add(new VrcholAutotile(x, y, z, n.X, n.Y, n.Z, u, v, st.Maska, r, g, b));
        }
        ix.Add(i0); ix.Add(i0 + 1); ix.Add(i0 + 2);
        ix.Add(i0); ix.Add(i0 + 2); ix.Add(i0 + 3);
    }

    static void PridatKartu(List<VrcholAutotile> vr, List<int> ix, StenaAutotile st, float m)
    {
        // karta v rovině kolmé na iso pohled (1,1,1), visí pod buňkou
        float inv = 1f / MathF.Sqrt(3f);
        var n = (X: inv, Y: inv, Z: inv);
        // right ≈ (1,0,−1), up v rovině karty (směrem ke kamennému „nahoru“)
        float rx = 1f / MathF.Sqrt(2f), rz = -1f / MathF.Sqrt(2f);
        float ux = -1f / MathF.Sqrt(6f), uy = 2f / MathF.Sqrt(6f), uz = -1f / MathF.Sqrt(6f);
        float cx = (st.X + 0.5f) * m;
        float cz = (st.Z + 0.5f) * m;
        float y0 = st.Y * m;
        float hw = KartaSirkaNasobek * m * 0.5f;
        float hh = KartaVyskaNasobek * m * 0.5f;
        // střed karty pod podlahou buňky
        float px = cx - ux * hh * 0.15f;
        float py = y0 - hh;
        float pz = cz - uz * hh * 0.15f;
        // rohy: LB, RB, RT, LT v UV (0,0),(1,0),(1,1),(0,1) — winding ke kameře
        var rohy = new (float x, float y, float z, float u, float v)[]
        {
            (px - rx * hw - ux * hh, py - uy * hh, pz - rz * hw - uz * hh, 0, 0),
            (px + rx * hw - ux * hh, py - uy * hh, pz + rz * hw - uz * hh, 1, 0),
            (px + rx * hw + ux * hh, py + uy * hh, pz + rz * hw + uz * hh, 1, 1),
            (px - rx * hw + ux * hh, py + uy * hh, pz - rz * hw + uz * hh, 0, 1),
        };
        int i0 = vr.Count;
        foreach (var q in rohy)
            vr.Add(new VrcholAutotile(q.x, q.y, q.z, n.X, n.Y, n.Z, q.u, q.v, AutotileMask.VrstvaKarty, 1f, 1f, 1f));
        ix.Add(i0); ix.Add(i0 + 1); ix.Add(i0 + 2);
        ix.Add(i0); ix.Add(i0 + 2); ix.Add(i0 + 3);
    }

    static (int X, int Y, int Z)[] Rohy(SmerSteny s) => s switch
    {
        SmerSteny.PlusY => [(0, 1, 0), (1, 1, 0), (1, 1, 1), (0, 1, 1)],
        SmerSteny.PlusX => [(1, 0, 0), (1, 0, 1), (1, 1, 1), (1, 1, 0)],
        SmerSteny.PlusZ => [(0, 0, 1), (0, 1, 1), (1, 1, 1), (1, 0, 1)],
        _ => throw new ArgumentOutOfRangeException(nameof(s)),
    };

    static (float U, float V)[] UvRohy(SmerSteny s) => s switch
    {
        SmerSteny.PlusY => [(0, 0), (1, 0), (1, 1), (0, 1)], // U=+X, V=+Z
        SmerSteny.PlusX => [(0, 0), (1, 0), (1, 1), (0, 1)], // U=+Z, V=+Y
        SmerSteny.PlusZ => [(0, 0), (0, 1), (1, 1), (1, 0)], // U=+X, V=+Y (pořadí rohů VoxelSit)
        _ => throw new ArgumentOutOfRangeException(nameof(s)),
    };

    /// <summary>Průsečík paprsku s kvádrovými stěnami (karty ignoruju). T je vzdálenost v jednotkách dir.</summary>
    public static StenaAutotile? Paprsok(IReadOnlyList<StenaAutotile> steny, float ox, float oy, float oz, float dx, float dy, float dz, float bunkaM = AutotileMask.BunkaM)
    {
        StenaAutotile? best = null;
        float bestT = float.MaxValue;
        foreach (var st in steny)
        {
            if (st.Karta) continue;
            var n = AutotileMask.Normala(st.Smer);
            float denom = n.X * dx + n.Y * dy + n.Z * dz;
            if (denom > -1e-8f) continue; // odvrácená / rovnoběžná
            // rovina stěny (vnější plocha buňky)
            float px = (st.X + Math.Max(n.X, 0)) * bunkaM;
            float py = (st.Y + Math.Max(n.Y, 0)) * bunkaM;
            float pz = (st.Z + Math.Max(n.Z, 0)) * bunkaM;
            float t = ((px - ox) * n.X + (py - oy) * n.Y + (pz - oz) * n.Z) / denom;
            if (t < 1e-4f || t >= bestT) continue;
            float hx = ox + dx * t, hy = oy + dy * t, hz = oz + dz * t;
            // v rovině: uvnitř čtverce buňky s malou tolerancí
            float ax = hx / bunkaM - st.X, ay = hy / bunkaM - st.Y, az = hz / bunkaM - st.Z;
            const float tol = 0.02f;
            bool ok = st.Smer switch
            {
                SmerSteny.PlusY => ax is >= -tol and <= 1 + tol && az is >= -tol and <= 1 + tol,
                SmerSteny.PlusX => az is >= -tol and <= 1 + tol && ay is >= -tol and <= 1 + tol,
                SmerSteny.PlusZ => ax is >= -tol and <= 1 + tol && ay is >= -tol and <= 1 + tol,
                _ => false,
            };
            if (!ok) continue;
            bestT = t;
            best = st;
        }
        return best;
    }
}
