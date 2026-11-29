namespace Willage.Gen.Api.Ilustrace;

/// <summary>Gen-UI 9: recepty výřezů pro M5 (teplota, biomy z teploty, srážky a vítr, oázy). Zjednodušený model: teplota klesá s výškou a směrem od rovníku (shora dolů).</summary>
public static class RecepryKlima
{
    const int N = 64;
    public static readonly uint[] PaletaBiomu = { 0xE8F0F2, 0x9FB8A8, 0x2F6B3A, 0x8FB04E, 0xD6A64B, 0x3C5F8C };   // led, tundra, tajga, mírný, tropy, moře

    static Vyrez Terén(double hladina)
    {
        var v = new Vyrez(N, N) { KrokM = 128, Hmin = 0, Hmax = 260, Hladina = (float)hladina, Stin = true };
        var z = ReferencniTeren.Zaklad(N, N, 31, 2.6f);
        for (int i = 0; i < z.Length; i++) v.H[i] = 20 + z[i] * 230;
        return v;
    }

    static float Teplota(Vyrez v, int x, int y, double gradient, double hladina)
        => (float)(28 - 33.0 * y / (v.M - 1) - gradient * Math.Max(0, v.H[v.Index(x, y)] - hladina));

    /// <summary>M5 Zeměpis a teplota: pole teploty (výškový gradient, hladina moře).</summary>
    public static Vyrez Teplota(HodnotyVyrezu h)
    {
        double hl = h.V("HladinaMoreM", 60), g = h.V("VyskovyGradientCNaM", 0.05);
        var v = Terén(hl); v.Rezim = RezimBarev.Teplota;
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) v.Q[y * N + x] = Teplota(v, x, y, g, hl);
        return v;
    }

    /// <summary>M5 Biomy: třídy podle prahů teploty (led, tundra, tajga, mírný, tropy).</summary>
    public static Vyrez Biomy(HodnotyVyrezu h)
    {
        double hl = h.V("HladinaMoreM", 60), g = 0.05;
        double led = h.V("TLedC", -8), tun = h.V("TTundraC", 0), taj = h.V("TTajgaC", 5), tro = h.V("TTropyC", 20);
        var v = Terén(hl); v.Rezim = RezimBarev.Trida; v.Paleta = PaletaBiomu;
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                int i = y * N + x; float t = Teplota(v, x, y, g, hl); v.Q[i] = t;
                v.T[i] = (byte)(v.JeMore(i) ? 5 : t < led ? 0 : t < tun ? 1 : t < taj ? 2 : t < tro ? 3 : 4);
            }
        return v;
    }

    /// <summary>M5 Vítr a vlhkost: vítr zleva, vlhkost padá srážkami na návětrných svazích (orografie), za hřebenem je srážkový stín.</summary>
    public static Vyrez Srazky(HodnotyVyrezu h)
    {
        var v = new Vyrez(N, N) { KrokM = 128, Hmin = 20, Hmax = 200, Rezim = RezimBarev.Srazky };
        double oro = h.V("OrografieZesileni", 60), vlMin = h.V("VlhkostMin", 0.1), dopln = h.V("DoplneniNadMoremM", 2000) / v.KrokM;
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                double hr = Math.Exp(-Math.Pow((x - N * 0.55) / (N * 0.12), 2)) * 150;
                v.H[y * N + x] = (float)(30 + hr + (ReferencniTeren.Fbm(x / 12f, y / 12f, 41) - 0.5) * 30);
            }
        for (int y = 0; y < N; y++)
        {
            double m = 1;
            for (int x = 0; x < N; x++)
            {
                double dh = x == 0 ? 0 : v.H[y * N + x] - v.H[y * N + x - 1];
                double zdvih = Math.Max(0, dh) * oro / 60 * 0.035;
                double d = Math.Min(m, m * (0.04 + zdvih)); m -= d;
                m = Math.Max(m + 0.5 / Math.Max(dopln * 6, 1), vlMin);
                v.Q[y * N + x] = (float)Math.Clamp(d * 9 + vlMin * 0.4, 0, 1);
            }
        }
        return v;
    }

    /// <summary>M5 Oázy: v poušti vznikají oázy v kandidátních buňkách s danou pravděpodobností a poloměrem.</summary>
    public static Vyrez Oazy(HodnotyVyrezu h)
    {
        var v = new Vyrez(N, N) { KrokM = 40, Rezim = RezimBarev.Trida, Paleta = new uint[] { 0xD1B25B, 0x3E8B4A, 0x4F9FC4 } };
        System.Array.Fill(v.T, (byte)0);
        if (!h.Ano("OazaZapnuta", true)) return v;
        double bunka = Math.Max(h.V("OazaBunkaM", 1000) / v.KrokM, 4), p = h.V("OazaPravdepodobnost", 0.3), r = Math.Max(h.V("OazaPolomerM", 96) / v.KrokM, 1);
        for (int j = 0; j * bunka < N; j++)
            for (int i = 0; i * bunka < N; i++)
            {
                if (ReferencniTeren.Hash(i, j, 77) >= p) continue;
                double cx = (i + 0.2 + 0.6 * ReferencniTeren.Hash(i, j, 78)) * bunka, cy = (j + 0.2 + 0.6 * ReferencniTeren.Hash(i, j, 79)) * bunka;
                for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { double d = ReferencniTeren.Dist(x - cx, y - cy); if (d < r * 0.45) v.T[y * N + x] = 2; else if (d < r) v.T[y * N + x] = 1; }
            }
        return v;
    }

    public static readonly uint[] PaletaPasem = { 0xD6603F, 0xE0B13F, 0x6FB04E, 0x3C8F8A, 0xE8F0F2, 0x1D2B26 };   // tropy, subtropy, mírné, chladné, polární, vypnuto

    /// <summary>M5 Pásma planet (tabulka Planety, typ „mírné“): zeměpisná pásma shora (rovník) dolů (pól); šířka = Podíl zapnutých pásem, vypnuté se přeskočí.</summary>
    public static Vyrez Pasma(HodnotyVyrezu h)
    {
        string[] nazvy = { "tropy", "subtropy", "mirne", "chladne", "polarni" }; double[] vychozi = { 0.15, 0.15, 0.6, 0.25, 0.15 }; bool[] zap = { false, true, true, true, false };
        var v = new Vyrez(N, N) { KrokM = 128, Rezim = RezimBarev.Trida, Paleta = PaletaPasem };
        var podil = new double[5]; double s = 0;
        for (int i = 0; i < 5; i++)
        {
            string k = $"Planety.mirne.Pasma.{nazvy[i]}.";
            podil[i] = h.Ano(k + "Zapnuto", zap[i]) ? Math.Max(h.V(k + "Podil", vychozi[i]), 0) : 0; s += podil[i];
        }
        if (s <= 0) { System.Array.Fill(v.T, (byte)5); return v; }
        for (int y = 0; y < N; y++)
        {
            double t = (y + 0.5) / N * s, akum = 0; int b = 4;
            for (int i = 0; i < 5; i++) { akum += podil[i]; if (t <= akum && podil[i] > 0) { b = i; break; } }
            for (int x = 0; x < N; x++) v.T[y * N + x] = (byte)b;
        }
        return v;
    }
}
