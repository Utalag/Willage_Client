namespace Willage.Gen.Api.Ilustrace;

/// <summary>Gen-UI 9: recepty výřezů pro tvar planety a reliéf (M1 Masiv/Sopky, M2 Kontinenty/Moře/Ostrovy/Pánve/Šev). Zjednodušený model efektu skupiny, ne jádro generátoru.</summary>
public static class RecepryTvar
{
    const int N = 64;

    static (float x, float y) Misto(int i, int seed) => (0.12f + 0.76f * ReferencniTeren.Hash(i, 1, seed), 0.12f + 0.76f * ReferencniTeren.Hash(i, 2, seed));

    /// <summary>M2 Moře: hladina, hloubka pánve, podíl moře (posun terénu dolů).</summary>
    public static Vyrez More(HodnotyVyrezu h)
    {
        var v = new Vyrez(N, N) { KrokM = 128, Hmin = 0, Hmax = 128 };
        var z = ReferencniTeren.Zaklad(N, N, 11, 2.4f);
        double hl = h.V("HladinaMoreM", 60), hloubka = h.V("HloubkaMoreM", 25), podil = h.V("PodilMore", 0.35);
        for (int i = 0; i < z.Length; i++)
        {
            double vyska = 15 + z[i] * 95 - (podil - 0.35) * 90;
            if (vyska < hl) vyska = hl - hloubka * Math.Clamp((hl - vyska) / 40, 0, 1);
            v.H[i] = (float)vyska;
        }
        v.Hladina = (float)hl; return v;
    }

    /// <summary>M2 Kontinenty: počet, velikost a členitost pobřeží.</summary>
    public static Vyrez Kontinenty(HodnotyVyrezu h)
    {
        var v = new Vyrez(N, N) { KrokM = 256, Hmin = 20, Hmax = 130, Hladina = 60 };
        int c = (int)Math.Clamp(Math.Round(h.V("KontinentuMax", 4)), 1, 8);
        double vel = h.V("KontinentVelikost", 1), clen = h.V("ClenitostSila", 0.12);
        double r = 0.30 / Math.Sqrt(c) * vel;
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                float fx = x / (float)N, fy = y / (float)N, najit = -9;
                for (int k = 0; k < c; k++) { var (cx, cy) = Misto(k, 5); najit = MathF.Max(najit, (float)(1 - Math.Sqrt((fx - cx) * (fx - cx) + (fy - cy) * (fy - cy)) / r)); }
                najit += (float)((ReferencniTeren.Fbm(fx * 9, fy * 9, 3) - 0.5) * clen * 4);
                v.H[y * N + x] = najit > 0 ? 62 + najit * 60 : 60 + najit * 35;
            }
        return v;
    }

    /// <summary>M2 Ostrovy a start: počet a poloměr ostrovů, začáteční oblast (žlutě) s přechodem.</summary>
    public static Vyrez Ostrovy(HodnotyVyrezu h)
    {
        var v = new Vyrez(N, N) { KrokM = 64, Hmin = 30, Hmax = 100, Hladina = 60, Stin = true, Rezim = RezimBarev.Znacka };
        int c = (int)Math.Clamp(Math.Round(h.V("OstrovuPocet", 5)), 0, 20);
        double rO = h.V("OstrovPolomerM", 700) / v.KrokM * 0.5, vys = h.V("OstrovVyska", 0.3), rS = h.V("StartPolomerM", 400) / v.KrokM * 0.5, pS = h.V("StartPrechodM", 1200) / v.KrokM * 0.5;
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                double hh = 40 + (ReferencniTeren.Fbm(x / 22f, y / 22f, 8) - 0.5) * 8;
                for (int k = 0; k < c; k++)
                {
                    var (cx, cy) = Misto(k, 21); double d = ReferencniTeren.Dist(x - cx * N, y - cy * N);
                    if (d < rO) hh = Math.Max(hh, 56 + vys * 100 * (1 - d / rO) * (1 - d / rO * 0.2));
                }
                double ds = ReferencniTeren.Dist(x - N * 0.5, y - N * 0.5);
                if (ds < rS) { hh = Math.Max(hh, 64); v.Q[y * N + x] = 1; }
                else if (ds < rS + pS) { double t = 1 - (ds - rS) / pS; hh = Math.Max(hh, 58 + 6 * t); v.Q[y * N + x] = (float)(0.35 * t); }
                v.H[y * N + x] = (float)hh;
            }
        return v;
    }

    /// <summary>M2 Pánve: počet, poloměr a hloubka pánví.</summary>
    public static Vyrez Panve(HodnotyVyrezu h)
    {
        var v = new Vyrez(N, N) { KrokM = 128, Hmin = 40, Hmax = 100, Stin = true };
        int c = (int)Math.Clamp(Math.Round(h.V("PanviPocet", 4)), 0, 12);
        double r = h.V("PanevPolomerM", 1500) / v.KrokM, hl = h.V("PanevHloubkaM", 15);
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                double hh = 80 + (ReferencniTeren.Fbm(x / 20f, y / 20f, 4) - 0.5) * 14;
                for (int k = 0; k < c; k++) { var (cx, cy) = Misto(k, 33); double d = ReferencniTeren.Dist(x - cx * N, y - cy * N) / r; if (d < 1) hh -= hl * (1 - d * d); }
                v.H[y * N + x] = (float)hh;
            }
        return v;
    }

    /// <summary>M1 Masiv E87: amplituda a frekvence velkého vlnění, zdvih a detail.</summary>
    public static Vyrez Masiv(HodnotyVyrezu h)
    {
        var v = new Vyrez(N, N) { KrokM = 32, Hmin = 40, Hmax = 110, Stin = true };
        double amp = h.V("P87AmpM", 12), frek = h.V("P87Freq", 0.008), zdvih = h.V("MasivZdvihM", 8), det = h.V("P87DetailM", 0.75) * 6;
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                double s = (ReferencniTeren.Sum((float)(x * frek * 32 / 8), (float)(y * frek * 32 / 8), 7) - 0.5) * 2 * amp * 2.5;
                double d = (ReferencniTeren.Fbm(x / 6f, y / 6f, 9) - 0.5) * 2 * det;
                v.H[y * N + x] = (float)(60 + zdvih * ReferencniTeren.Smoothstep(0, N, x) + s + d);
            }
        return v;
    }

    /// <summary>M1 Sopky: počet, výška, sklon svahu a kráter kuželů.</summary>
    public static Vyrez Sopky(HodnotyVyrezu h)
    {
        var v = new Vyrez(N, N) { KrokM = 32, Hmin = 30, Hmax = 110, Stin = true };
        int c = (int)Math.Clamp(Math.Round(h.V("Sopek", 2)), 0, 8);
        double vyska = h.V("SopkaVyskaMaxM", 40) * 1.5, skl = Math.Tan(h.V("SopkaSklonDeg", 17) * Math.PI / 180), gam = h.V("SopkaGamma", 1.5);
        double kr = h.V("KraterRPodil", 0.12), kh = h.V("KraterHloubkaPodil", 0.25);
        double r = Math.Min(vyska / Math.Max(skl, 0.05) / v.KrokM * 2.5, 28);
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                double hh = 50 + (ReferencniTeren.Fbm(x / 20f, y / 20f, 12) - 0.5) * 8;
                for (int k = 0; k < c; k++)
                {
                    var (cx, cy) = Misto(k, 41); double d = ReferencniTeren.Dist(x - cx * N, y - cy * N) / r;
                    if (d >= 1) continue;
                    double kuzel = vyska * Math.Pow(1 - d, gam);
                    if (d < kr) kuzel -= kh * vyska * (1 - d / kr);
                    hh += kuzel;
                }
                v.H[y * N + x] = (float)hh;
            }
        return v;
    }

    /// <summary>M2 Šev torusu: okraje mapy se potkávají ve středu výřezu; pás měkkého spádu zahladí skok, zvlnění ohýbá linii švu.</summary>
    public static Vyrez Sev(HodnotyVyrezu h)
    {
        var v = new Vyrez(N, N) { KrokM = 64, Hmin = 30, Hmax = 110, Stin = true };
        double pas = h.V("SevMekkyPasM", 1500) / v.KrokM, zvl = h.V("SevZvlneniM", 400) / v.KrokM;
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                double sev = N / 2.0 + (ReferencniTeren.Sum(y / 9f, 0, 2) - 0.5) * 2 * zvl;
                double s = ReferencniTeren.Smoothstep((float)(-pas / 2), (float)(pas / 2), (float)(x - sev));
                double zaklad = 70 + (ReferencniTeren.Fbm(x / 18f, y / 18f, 6) - 0.5) * 16;
                v.H[y * N + x] = (float)(zaklad + 28 * (s - 0.5));
            }
        return v;
    }
}
