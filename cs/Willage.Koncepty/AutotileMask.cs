namespace Willage.Koncepty;

/// <summary>Tři stěny přivrácené k pevné iso kameře v kvadrantu +X+Z (Y nahoru).</summary>
public enum SmerSteny
{
    PlusY = 0, // temeno
    PlusX = 1, // pravý bok
    PlusZ = 2, // levý bok
}

/// <summary>Jedna obnažená viditelná stěna s 4bitovou maskou sousedů (0–15), nebo karta pod spodkem.</summary>
public readonly record struct StenaAutotile(
    int X, int Y, int Z,
    SmerSteny Smer,
    int Maska,
    bool Karta);

/// <summary>
/// Autotile 4bit bez Godotu. Maska počítá in-plane ortogonální sousedy,
/// kteří mají taky obnaženou stěnu stejného směru. Bity v UV rámu:
/// 0 = +U, 1 = +V, 2 = −U, 3 = −V.
/// </summary>
public static class AutotileMask
{
    public const int N = VoxelSit.N;
    public const float BunkaM = VoxelSit.BunkaM;
    public const int Smeru = 3;
    public const int Masek = 16;
    public const int VrstvaKarty = 16;

    public static int Idx(int x, int y, int z) => VoxelSit.Idx(x, y, z);
    public static bool Vevnitr(int x, int y, int z) => VoxelSit.Vevnitr(x, y, z);

    public static bool Plna(bool[] b, int x, int y, int z) =>
        Vevnitr(x, y, z) && b[Idx(x, y, z)];

    public static (int X, int Y, int Z) Normala(SmerSteny s) => s switch
    {
        SmerSteny.PlusY => (0, 1, 0),
        SmerSteny.PlusX => (1, 0, 0),
        SmerSteny.PlusZ => (0, 0, 1),
        _ => throw new ArgumentOutOfRangeException(nameof(s)),
    };

    /// <summary>Osa +U stěny (bit 0 / 2).</summary>
    public static (int X, int Y, int Z) E0(SmerSteny s) => s switch
    {
        SmerSteny.PlusY => (1, 0, 0),
        SmerSteny.PlusX => (0, 0, 1),
        SmerSteny.PlusZ => (1, 0, 0),
        _ => throw new ArgumentOutOfRangeException(nameof(s)),
    };

    /// <summary>Osa +V stěny (bit 1 / 3), u boků nahoru.</summary>
    public static (int X, int Y, int Z) E1(SmerSteny s) => s switch
    {
        SmerSteny.PlusY => (0, 0, 1),
        SmerSteny.PlusX => (0, 1, 0),
        SmerSteny.PlusZ => (0, 1, 0),
        _ => throw new ArgumentOutOfRangeException(nameof(s)),
    };

    public static bool JeObnazena(bool[] b, int x, int y, int z, SmerSteny s)
    {
        if (!Plna(b, x, y, z)) return false;
        var n = Normala(s);
        return !Plna(b, x + n.X, y + n.Y, z + n.Z);
    }

    public static bool JeSpodekVolny(bool[] b, int x, int y, int z) =>
        Plna(b, x, y, z) && !Plna(b, x, y - 1, z);

    /// <returns>0–15, nebo −1 když stěna není obnažená / buňka je vzduch.</returns>
    public static int Maska4(bool[] b, int x, int y, int z, SmerSteny s)
    {
        if (!JeObnazena(b, x, y, z, s)) return -1;
        var e0 = E0(s);
        var e1 = E1(s);
        int m = 0;
        if (JeObnazena(b, x + e0.X, y + e0.Y, z + e0.Z, s)) m |= 1;
        if (JeObnazena(b, x + e1.X, y + e1.Y, z + e1.Z, s)) m |= 2;
        if (JeObnazena(b, x - e0.X, y - e0.Y, z - e0.Z, s)) m |= 4;
        if (JeObnazena(b, x - e1.X, y - e1.Y, z - e1.Z, s)) m |= 8;
        return m;
    }

    public static IEnumerable<SmerSteny> SmerVse =>
        [SmerSteny.PlusY, SmerSteny.PlusX, SmerSteny.PlusZ];

    /// <summary>
    /// Buňka, 6 stěnových a 12 hranových sousedů. (Rohy stačí vynechat — 4bit
    /// nepoužívá úhlopříčky. Hranový soused je nutný: odebrání (x,y,z) obnaží
    /// stěnu (x,y−1,z) a tím změní in-plane masku (x±1,y−1,z).)
    /// </summary>
    public static IEnumerable<(int X, int Y, int Z)> DotceneBunky(int x, int y, int z)
    {
        yield return (x, y, z);
        yield return (x + 1, y, z);
        yield return (x - 1, y, z);
        yield return (x, y + 1, z);
        yield return (x, y - 1, z);
        yield return (x, y, z + 1);
        yield return (x, y, z - 1);
        yield return (x + 1, y + 1, z);
        yield return (x + 1, y - 1, z);
        yield return (x - 1, y + 1, z);
        yield return (x - 1, y - 1, z);
        yield return (x + 1, y, z + 1);
        yield return (x + 1, y, z - 1);
        yield return (x - 1, y, z + 1);
        yield return (x - 1, y, z - 1);
        yield return (x, y + 1, z + 1);
        yield return (x, y + 1, z - 1);
        yield return (x, y - 1, z + 1);
        yield return (x, y - 1, z - 1);
    }

    public static int IdxMasky(int x, int y, int z, SmerSteny s) =>
        Idx(x, y, z) * Smeru + (int)s;

    /// <summary>Pole masek (−1 = žádná stěna), délka 8·8·8·3.</summary>
    public static int[] PoleMasky(bool[] b)
    {
        var p = new int[N * N * N * Smeru];
        Array.Fill(p, -1);
        for (int z = 0; z < N; z++)
        for (int y = 0; y < N; y++)
        for (int x = 0; x < N; x++)
        foreach (var s in SmerVse)
            p[IdxMasky(x, y, z, s)] = Maska4(b, x, y, z, s);
        return p;
    }

    /// <summary>Přepočet masek jen u <see cref="DotceneBunky"/>.</summary>
    public static void PrepoctiOkoli(bool[] b, int[] masky, int x, int y, int z)
    {
        if (masky.Length != N * N * N * Smeru) throw new ArgumentException("Očekávám pole 8×8×8×3.", nameof(masky));
        foreach (var (ix, iy, iz) in DotceneBunky(x, y, z))
        {
            if (!Vevnitr(ix, iy, iz)) continue;
            foreach (var s in SmerVse)
                masky[IdxMasky(ix, iy, iz, s)] = Maska4(b, ix, iy, iz, s);
        }
    }

    public static List<StenaAutotile> Vsechny(bool[] b, bool karty = true)
    {
        if (b.Length != N * N * N) throw new ArgumentException("Očekávám 8×8×8 buněk.", nameof(b));
        var s = new List<StenaAutotile>(128);
        for (int z = 0; z < N; z++)
        for (int y = 0; y < N; y++)
        for (int x = 0; x < N; x++)
        {
            foreach (var sm in SmerVse)
            {
                int m = Maska4(b, x, y, z, sm);
                if (m >= 0) s.Add(new StenaAutotile(x, y, z, sm, m, false));
            }
            if (karty && JeSpodekVolny(b, x, y, z))
                s.Add(new StenaAutotile(x, y, z, SmerSteny.PlusY, VrstvaKarty, true));
        }
        return s;
    }

    /// <summary>
    /// Umělá konfigurace: střed (cx,cy,cz) má obnaženou stěnu <paramref name="smer"/>
    /// s přesně zadanou maskou (sousedé taky obnažení stejným směrem).
    /// </summary>
    public static bool[] KonfigMaska(int maska, SmerSteny smer, int cx = 3, int cy = 3, int cz = 3)
    {
        if ((uint)maska >= Masek) throw new ArgumentOutOfRangeException(nameof(maska));
        var b = new bool[N * N * N];
        b[Idx(cx, cy, cz)] = true;
        var e0 = E0(smer);
        var e1 = E1(smer);
        var smery = new[] { e0, e1, (X: -e0.X, Y: -e0.Y, Z: -e0.Z), (X: -e1.X, Y: -e1.Y, Z: -e1.Z) };
        for (int i = 0; i < 4; i++)
        {
            if ((maska & (1 << i)) == 0) continue;
            var d = smery[i];
            int x = cx + d.X, y = cy + d.Y, z = cz + d.Z;
            if (!Vevnitr(x, y, z)) throw new InvalidOperationException("Konfigurace masky vyšla z 8×8×8.");
            b[Idx(x, y, z)] = true;
        }
        return b;
    }

    /// <summary>Ostrov + schody a díry, aby bylo víc různých masek.</summary>
    public static bool[] OstrovSDirami(int seed = 1)
    {
        var b = KamenRozlozeni.Ostrov(seed);
        // díra 2×2 z temene dolů
        for (int y = 4; y < N; y++)
        for (int z = 2; z <= 3; z++)
        for (int x = 2; x <= 3; x++)
            b[Idx(x, y, z)] = false;
        // schody na +X: seříznout roh
        for (int z = 0; z < N; z++)
        for (int y = 0; y < N; y++)
        for (int x = 5; x < N; x++)
            if (y > (7 - x) + 2) b[Idx(x, y, z)] = false;
        // výkus na +Z boku
        for (int x = 3; x <= 5; x++)
        for (int y = 3; y <= 5; y++)
            if (Vevnitr(x, y, 6)) b[Idx(x, y, 6)] = false;
        return b;
    }

    public static bool Pridej(bool[] b, int x, int y, int z)
    {
        if (!Vevnitr(x, y, z) || b[Idx(x, y, z)]) return false;
        b[Idx(x, y, z)] = true;
        return true;
    }

    public static bool Odeber(bool[] b, int x, int y, int z)
    {
        if (!Vevnitr(x, y, z) || !b[Idx(x, y, z)]) return false;
        b[Idx(x, y, z)] = false;
        return true;
    }

    /// <summary>Buňka na vnější straně stěny (pro přidání klikem).</summary>
    public static (int X, int Y, int Z) BunkaPredStenou(int x, int y, int z, SmerSteny s)
    {
        var n = Normala(s);
        return (x + n.X, y + n.Y, z + n.Z);
    }
}
