namespace Willage.Gen.Api.Ilustrace;

/// <summary>Gen-UI 9: recepty „oblastí“ (M1 Mapa klimatu / Biomy / Mapa hornin = rozteč zdrojových bodů a přechod mezi oblastmi) a M0 Rozměry (mřížka bloků).</summary>
public static class RecepryOblasti
{
    static readonly uint[] PaletaKlima = { 0x3D7A4E, 0x6BA368, 0xC8B45A, 0x4F8FA8, 0x8A6FB0 };
    static readonly uint[] PaletaBiomy = { 0x2F6B3A, 0x8FB04E, 0xD1B25B, 0x5E7F8F, 0xA4566A };
    static readonly uint[] PaletaHorniny = { 0x7A7466, 0xB09A6B, 0x5C6E7A, 0x9A5E4E, 0xC9C2AE };

    /// <summary>Voronoiho oblasti: <paramref name="roztec"/> = vzdálenost zdrojových bodů, <paramref name="prechod"/> = rozpití hranic (zkreslení souřadnic šumem).</summary>
    public static Vyrez Oblasti(HodnotyVyrezu h, string roztec, double roztecVych, string prechod, double prechodVych, uint[] paleta, int tridy)
    {
        var v = new Vyrez(64, 64) { KrokM = 32, Paleta = paleta, Rezim = RezimBarev.Trida };
        double r = Math.Max(h.V(roztec, roztecVych) / v.KrokM, 2), p = h.V(prechod, prechodVych) / v.KrokM;
        for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++)
            {
                double wx = x + (ReferencniTeren.Fbm(x / 7f, y / 7f, 51) - 0.5) * p * 1.6, wy = y + (ReferencniTeren.Fbm(x / 7f, y / 7f, 52) - 0.5) * p * 1.6;
                int gx = (int)Math.Floor(wx / r), gy = (int)Math.Floor(wy / r); double best = double.MaxValue; int cls = 0;
                for (int j = gy - 1; j <= gy + 1; j++)
                    for (int i = gx - 1; i <= gx + 1; i++)
                    {
                        double sx = (i + ReferencniTeren.Hash(i, j, 61)) * r, sy = (j + ReferencniTeren.Hash(i, j, 62)) * r, d = (wx - sx) * (wx - sx) + (wy - sy) * (wy - sy);
                        if (d < best) { best = d; cls = (int)(ReferencniTeren.Hash(i, j, 63) * tridy); }
                    }
                v.T[y * 64 + x] = (byte)Math.Min(cls, tridy - 1);
            }
        return v;
    }

    public static Vyrez MapaKlimatu(HodnotyVyrezu h) => Oblasti(h, "KlimaMapaRoztecM", 2048, "KlimaMapaPrechodM", 768, PaletaKlima, 4);
    public static Vyrez Biomy(HodnotyVyrezu h) => Oblasti(h, "BiomRoztecM", 256, "BiomPrechodM", 320, PaletaBiomy, 5);
    public static Vyrez Horniny(HodnotyVyrezu h) => Oblasti(h, "HorninyRoztecM", 192, "HorninyPrechodM", 160, PaletaHorniny, 5);

    /// <summary>M0 Rozměry: mřížka bloků světa (SvetMaxM / BlokM na stranu), šachovnice a začáteční blok (žlutě).</summary>
    public static Vyrez Rozmery(HodnotyVyrezu h)
    {
        int n = (int)Math.Clamp(Math.Round(h.V("SvetMaxM", 4096) / Math.Max(h.V("BlokM", 128), 1)), 4, 64);
        var v = new Vyrez(n, n) { KrokM = h.V("BlokM", 128), Rezim = RezimBarev.Trida, Paleta = new uint[] { 0x2E5B3C, 0x3F7A52, 0xE3C25A } };
        int sx = (int)h.V("StartBlok.0", 14), sy = (int)h.V("StartBlok.1", 14);
        for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) v.T[y * n + x] = (byte)(x == sx && y == sy ? 2 : (x + y) & 1);
        return v;
    }
}
