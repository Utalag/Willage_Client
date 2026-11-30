namespace Willage.Koncepty;

/// <summary>
/// Vzorkovaný blok sloupců (X,Z vodorovně, Y nahoru — Godot).
/// Každý sloupec má <see cref="VyskaBunek"/> buněk o výšce <see cref="BunkaVyskaM"/> (0,25 m).
/// Buňka 0 je vzduch; 250 je voda (doplňuje se po vzorkování, pokud je střed buňky ≤ hladina moře).
/// </summary>
public sealed class IsoSvetMrizka
{
    public const float BunkaVyskaM = 0.25f;
    public const int VyskaBunek = 512;

    public int Nx { get; }
    public int Nz { get; }
    public float KrokM { get; }
    public float X0 { get; }
    public float Z0 { get; }
    public double HladinaMoreM { get; }

    /// <summary>Sloupce v pořadí x + Nx·z, každý délky <see cref="VyskaBunek"/>.</summary>
    public byte[][] Sloupce { get; }

    public IsoSvetMrizka(int nx, int nz, float krokM, float x0, float z0, byte[][] sloupce, double hladinaMoreM = 0)
    {
        if (nx <= 0 || nz <= 0) throw new ArgumentOutOfRangeException(nameof(nx));
        if (sloupce.Length != nx * nz) throw new ArgumentException("počet sloupců musí být Nx·Nz");
        foreach (var s in sloupce)
            if (s is null || s.Length != VyskaBunek)
                throw new ArgumentException($"každý sloupec musí mít {VyskaBunek} buněk");
        Nx = nx;
        Nz = nz;
        KrokM = krokM;
        X0 = x0;
        Z0 = z0;
        Sloupce = sloupce;
        HladinaMoreM = hladinaMoreM;
    }

    public byte Id(int x, int y, int z)
    {
        if ((uint)x >= (uint)Nx || (uint)z >= (uint)Nz || (uint)y >= (uint)VyskaBunek) return 0;
        return Sloupce[x + Nx * z][y];
    }

    /// <summary>Vzduch (i mimo blok — řezné stěny se proto vykreslí).</summary>
    public bool JeVzduch(int x, int y, int z) =>
        (uint)x >= (uint)Nx || (uint)z >= (uint)Nz || (uint)y >= (uint)VyskaBunek || Sloupce[x + Nx * z][y] == 0;

    /// <summary>
    /// Id 0 pod hladinou moře nahradí vodou 250. Skála zůstává. Vzduch nad hladinou zůstává 0.
    /// </summary>
    public static byte[] DoplnVodu(byte[] sloupec, double hladinaM, float bunkaM = BunkaVyskaM, byte voda = BarvyVrstev.Voda)
    {
        var o = (byte[])sloupec.Clone();
        for (int k = 0; k < o.Length; k++)
        {
            double stred = (k + 0.5) * bunkaM;
            if (o[k] == 0 && stred <= hladinaM) o[k] = voda;
        }
        return o;
    }

    /// <summary>Unikátní nenulová id v mřížce, seřazená.</summary>
    public int[] Materialy()
    {
        var s = new HashSet<int>();
        foreach (var sl in Sloupce)
            foreach (var b in sl)
                if (b != 0) s.Add(b);
        var a = s.ToArray();
        Array.Sort(a);
        return a;
    }

    /// <summary>Syntetická mřížka pro testy (Y výška až <paramref name="ny"/>, zbytek vzduch).</summary>
    public static IsoSvetMrizka Synteticka(int nx, int ny, int nz, float krokM, Func<int, int, int, byte> id, double hladina = 0)
    {
        var sl = new byte[nx * nz][];
        for (int z = 0; z < nz; z++)
        for (int x = 0; x < nx; x++)
        {
            var c = new byte[VyskaBunek];
            int h = Math.Min(ny, VyskaBunek);
            for (int y = 0; y < h; y++) c[y] = id(x, y, z);
            sl[x + nx * z] = c;
        }
        return new IsoSvetMrizka(nx, nz, krokM, 0, 0, sl, hladina);
    }
}
