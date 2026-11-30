namespace Willage.Koncepty;

/// <summary>Vrchol culled-face sítě s barvou materiálu (po stínování stěny).</summary>
public readonly record struct VrcholIso(
    float X, float Y, float Z,
    float Nx, float Ny, float Nz,
    float R, float G, float B, float A);

/// <summary>
/// Síť viditelných stěn bloku: jen +Y (vrch), +X a +Z (boky přivrácené k pevné iso kameře).
/// Stejný materiál se slučuje (greedy). Vrch je světlejší, boky tmavší (různý stín +X/+Z).
/// </summary>
public sealed class IsoSvetSit
{
    public const float StinVrch = 1.00f;
    public const float StinPlusX = 0.70f;
    public const float StinPlusZ = 0.84f;

    public VrcholIso[] Vrcholy { get; init; } = [];
    public int[] Indexy { get; init; } = [];
    public int Sten { get; init; }
    public int[] Materialy { get; init; } = [];

    public static IsoSvetSit Sestav(IsoSvetMrizka m, bool greedy = true)
    {
        var vrch = new List<VrcholIso>(4096);
        var idx = new List<int>(4096);
        int sten = 0;
        var mat = new HashSet<int>();

        sten += StenyPlusY(m, greedy, vrch, idx, mat);
        sten += StenyPlusX(m, greedy, vrch, idx, mat);
        sten += StenyPlusZ(m, greedy, vrch, idx, mat);

        var mid = mat.ToArray();
        Array.Sort(mid);
        return new IsoSvetSit { Vrcholy = vrch.ToArray(), Indexy = idx.ToArray(), Sten = sten, Materialy = mid };
    }

    static int StenyPlusY(IsoSvetMrizka m, bool greedy, List<VrcholIso> vrch, List<int> idx, HashSet<int> mat)
    {
        int n = 0;
        var used = new bool[m.Nx * m.Nz * IsoSvetMrizka.VyskaBunek];
        for (int z = 0; z < m.Nz; z++)
        for (int x = 0; x < m.Nx; x++)
        for (int y = 0; y < IsoSvetMrizka.VyskaBunek; y++)
        {
            if (used[U(m, x, y, z)]) continue;
            byte id = m.Id(x, y, z);
            if (id == 0 || !m.JeVzduch(x, y + 1, z)) continue;
            int w = 1, d = 1;
            if (greedy)
            {
                while (x + w < m.Nx && !used[U(m, x + w, y, z)] && m.Id(x + w, y, z) == id && m.JeVzduch(x + w, y + 1, z))
                    w++;
                bool ok = true;
                while (ok && z + d < m.Nz)
                {
                    for (int i = 0; i < w; i++)
                        if (used[U(m, x + i, y, z + d)] || m.Id(x + i, y, z + d) != id || !m.JeVzduch(x + i, y + 1, z + d))
                        { ok = false; break; }
                    if (ok) d++;
                }
            }
            for (int j = 0; j < d; j++)
            for (int i = 0; i < w; i++)
                used[U(m, x + i, y, z + j)] = true;
            float x0 = x * m.KrokM, z0 = z * m.KrokM, y1 = (y + 1) * IsoSvetMrizka.BunkaVyskaM;
            float x1 = (x + w) * m.KrokM, z1 = (z + d) * m.KrokM;
            Pridej(vrch, idx, id, StinVrch, 0, 1, 0,
                x0, y1, z0,  x1, y1, z0,  x1, y1, z1,  x0, y1, z1);
            mat.Add(id);
            n++;
        }
        return n;
    }

    static int StenyPlusX(IsoSvetMrizka m, bool greedy, List<VrcholIso> vrch, List<int> idx, HashSet<int> mat)
    {
        int n = 0;
        var used = new bool[m.Nx * m.Nz * IsoSvetMrizka.VyskaBunek];
        for (int x = 0; x < m.Nx; x++)
        for (int z = 0; z < m.Nz; z++)
        for (int y = 0; y < IsoSvetMrizka.VyskaBunek; y++)
        {
            if (used[U(m, x, y, z)]) continue;
            byte id = m.Id(x, y, z);
            if (id == 0 || !m.JeVzduch(x + 1, y, z)) continue;
            int dz = 1, dy = 1;
            if (greedy)
            {
                while (z + dz < m.Nz && !used[U(m, x, y, z + dz)] && m.Id(x, y, z + dz) == id && m.JeVzduch(x + 1, y, z + dz))
                    dz++;
                bool ok = true;
                while (ok && y + dy < IsoSvetMrizka.VyskaBunek)
                {
                    for (int i = 0; i < dz; i++)
                        if (used[U(m, x, y + dy, z + i)] || m.Id(x, y + dy, z + i) != id || !m.JeVzduch(x + 1, y + dy, z + i))
                        { ok = false; break; }
                    if (ok) dy++;
                }
            }
            for (int j = 0; j < dy; j++)
            for (int i = 0; i < dz; i++)
                used[U(m, x, y + j, z + i)] = true;
            float x1 = (x + 1) * m.KrokM, z0 = z * m.KrokM, y0 = y * IsoSvetMrizka.BunkaVyskaM;
            float z1 = (z + dz) * m.KrokM, y1 = (y + dy) * IsoSvetMrizka.BunkaVyskaM;
            Pridej(vrch, idx, id, StinPlusX, 1, 0, 0,
                x1, y0, z0,  x1, y0, z1,  x1, y1, z1,  x1, y1, z0);
            mat.Add(id);
            n++;
        }
        return n;
    }

    static int StenyPlusZ(IsoSvetMrizka m, bool greedy, List<VrcholIso> vrch, List<int> idx, HashSet<int> mat)
    {
        int n = 0;
        var used = new bool[m.Nx * m.Nz * IsoSvetMrizka.VyskaBunek];
        for (int z = 0; z < m.Nz; z++)
        for (int x = 0; x < m.Nx; x++)
        for (int y = 0; y < IsoSvetMrizka.VyskaBunek; y++)
        {
            if (used[U(m, x, y, z)]) continue;
            byte id = m.Id(x, y, z);
            if (id == 0 || !m.JeVzduch(x, y, z + 1)) continue;
            int dx = 1, dy = 1;
            if (greedy)
            {
                while (x + dx < m.Nx && !used[U(m, x + dx, y, z)] && m.Id(x + dx, y, z) == id && m.JeVzduch(x + dx, y, z + 1))
                    dx++;
                bool ok = true;
                while (ok && y + dy < IsoSvetMrizka.VyskaBunek)
                {
                    for (int i = 0; i < dx; i++)
                        if (used[U(m, x + i, y + dy, z)] || m.Id(x + i, y + dy, z) != id || !m.JeVzduch(x + i, y + dy, z + 1))
                        { ok = false; break; }
                    if (ok) dy++;
                }
            }
            for (int j = 0; j < dy; j++)
            for (int i = 0; i < dx; i++)
                used[U(m, x + i, y + j, z)] = true;
            float z1 = (z + 1) * m.KrokM, x0 = x * m.KrokM, y0 = y * IsoSvetMrizka.BunkaVyskaM;
            float x1 = (x + dx) * m.KrokM, y1 = (y + dy) * IsoSvetMrizka.BunkaVyskaM;
            Pridej(vrch, idx, id, StinPlusZ, 0, 0, 1,
                x0, y0, z1,  x0, y1, z1,  x1, y1, z1,  x1, y0, z1);
            mat.Add(id);
            n++;
        }
        return n;
    }

    static int U(IsoSvetMrizka m, int x, int y, int z) => x + m.Nx * (z + m.Nz * y);

    static void Pridej(List<VrcholIso> vrch, List<int> idx, byte id, float stin, float nx, float ny, float nz,
        float x0, float y0, float z0, float x1, float y1, float z1, float x2, float y2, float z2, float x3, float y3, float z3)
    {
        var (r, g, b, a) = BarvyVrstev.Barva(id);
        float R = (r / 255f) * stin, G = (g / 255f) * stin, B = (b / 255f) * stin, A = a / 255f;
        int i = vrch.Count;
        vrch.Add(new VrcholIso(x0, y0, z0, nx, ny, nz, R, G, B, A));
        vrch.Add(new VrcholIso(x1, y1, z1, nx, ny, nz, R, G, B, A));
        vrch.Add(new VrcholIso(x2, y2, z2, nx, ny, nz, R, G, B, A));
        vrch.Add(new VrcholIso(x3, y3, z3, nx, ny, nz, R, G, B, A));
        idx.Add(i); idx.Add(i + 1); idx.Add(i + 2);
        idx.Add(i); idx.Add(i + 2); idx.Add(i + 3);
    }
}
