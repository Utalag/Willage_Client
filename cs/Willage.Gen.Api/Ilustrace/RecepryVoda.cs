namespace Willage.Gen.Api.Ilustrace;

/// <summary>Gen-UI 9: recepty svislých řezů vody: M4 Koryto (příčný řez korytem) a M6 Regionální hladina (hladina podzemní vody pod terénem).</summary>
public static class RecepryVoda
{
    public static readonly uint[] PaletaKoryta = { 0x1D2B26, 0x6B5A3E, 0x3FA9F5, 0xB59C5E, 0x4A3F2E };   // vzduch, zemina, voda, štěrk (dno), hlubina
    public static readonly uint[] PaletaHladiny = { 0x1D2B26, 0x8A6F45, 0x3E6F8F, 0x6FD0FF, 0x3FA9F5 };  // vzduch, suchá zemina, nasycená zemina, hladina, voda na povrchu

    /// <summary>M4 Koryto (vzorce z ErozeSvetaFn): šířka = max(MinSirka, A · Q^0,5), hloubka = min(MaxHloubka, C · Q^0,4); vlevo malý tok (Q 0,05 m³/s), vpravo velký (Q 10 m³/s). 1 buňka = 1 m vodorovně, 0,25 m svisle.</summary>
    public static Vyrez Koryto(HodnotyVyrezu h)
    {
        const int N = 64, M = 44; const double Svisle = 0.25;
        var v = new Vyrez(N, M) { KrokM = 1, Rezim = RezimBarev.Trida, Paleta = PaletaKoryta };
        double a = h.V("KorytoA", 3), c = h.V("KorytoC", 0.6), min = h.V("KorytoMinSirkaM", 1), maxH = h.V("KorytoMaxHloubkaM", 3);
        (double cx, double q)[] toky = { (13, 0.05), (42, 10) };
        for (int x = 0; x < N; x++)
        {
            double zem = 10 + (ReferencniTeren.Sum(x / 9f, 2, 3) - 0.5) * 1.5, hloubka = 0, voda = 0;
            foreach (var (cx, q) in toky)
            {
                double w = Math.Max(min, a * Math.Sqrt(q)), d = Math.Min(maxH, c * Math.Pow(q, 0.4)), t = Math.Abs(x + 0.5 - cx) / (w / 2);
                if (t < 1) { double p = d / Svisle * (1 - t * t); if (p > hloubka) { hloubka = p; voda = p * 0.7; } }
            }
            for (int y = 0; y < M; y++)
            {
                double dno = zem + hloubka;
                byte k = y < zem ? (byte)0 : y < dno ? (y >= zem + (hloubka - voda) ? (byte)2 : (byte)0) : y < dno + 1.5 && hloubka > 0 ? (byte)3 : y < zem + 22 ? (byte)1 : (byte)4;
                v.T[y * N + x] = k;
            }
        }
        return v;
    }

    /// <summary>M6 Regionální hladina: hladina podzemní vody = vyhlazený terén (poloměr) minus hloubka D0 · (1 + β · výška nad údolím); v údolích vystupuje na povrch (modře).</summary>
    public static Vyrez Regionalni(HodnotyVyrezu h)
    {
        const int N = 64, M = 48; const double Rad = 1.5;
        var v = new Vyrez(N, M) { KrokM = Math.Max(h.V("MrizkaHladinyM", 8), 1), Rezim = RezimBarev.Trida, Paleta = PaletaHladiny };
        double r = Math.Max(h.V("PolomerHladinyM", 48) / v.KrokM, 0.5), d0 = h.V("HloubkaD0M", 1.5), beta = h.V("ZesileniUdoliBeta", 1);
        var e = new double[N];
        for (int x = 0; x < N; x++) e[x] = 18 + 42 * (0.5 + 0.5 * Math.Cos(2 * Math.PI * x / N * 1.5 + 1.2)) + (ReferencniTeren.Sum(x / 6f, 4, 9) - 0.5) * 10;
        double emin = e.Min(), emax = e.Max();
        for (int x = 0; x < N; x++)
        {
            double s = 0; int n = 0;
            for (int j = (int)Math.Floor(x - r); j <= (int)Math.Ceiling(x + r); j++) { int jj = Math.Clamp(j, 0, N - 1); s += e[jj]; n++; }
            double rel = (e[x] - emin) / Math.Max(emax - emin, 1e-6);
            double hladina = Math.Min(s / n - d0 * (1 + beta * rel * 6), e[x]);
            double ys = M - 3 - e[x] / Rad, yh = M - 3 - hladina / Rad; bool naPovrchu = hladina >= e[x] - 1e-9;
            for (int y = 0; y < M; y++)
                v.T[y * N + x] = y < ys ? (byte)0 : naPovrchu && y < ys + 2 ? (byte)4 : y < yh ? (byte)1 : y < yh + 1 ? (byte)3 : (byte)2;
        }
        return v;
    }
}
