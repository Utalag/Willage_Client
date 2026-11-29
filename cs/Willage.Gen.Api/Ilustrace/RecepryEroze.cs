namespace Willage.Gen.Api.Ilustrace;

/// <summary>Gen-UI 9: recepty výřezů pro M4 (Stream power, Odtok a srážky, Toky a vodníci). Terén klesá k dolnímu okraji, aby měla voda kam téct.</summary>
public static class RecepryEroze
{
    const int N = 64;

    static Vyrez Zaklad()
    {
        var v = new Vyrez(N, N) { KrokM = 64, Hmin = 20, Hmax = 340, Stin = true };
        var z = ReferencniTeren.Zaklad(N, N, 23, 3.2f);
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) v.H[y * N + x] = 40 + z[y * N + x] * 120 + (1 - y / (float)N) * 160;
        return v;
    }

    /// <summary>M4 Stream power: po N krocích eroze podle K, m, dt a stropu eroze; oranžově, kde terén ubyl.</summary>
    public static Vyrez Eroze(HodnotyVyrezu h)
    {
        var v = Zaklad(); v.Rezim = RezimBarev.Znacka;
        double max = h.V("MaxEroseM", 20);
        var e = TokyVyrezu.Erodu(v, h.V("K", 1e-5), h.V("M", 0.5), (int)Math.Clamp(Math.Round(h.V("KrokuCasu", 20)), 0, 200), h.V("DtRoku", 1000), max, h.V("Srazky", 1));
        for (int i = 0; i < e.Length; i++) v.Q[i] = (float)Math.Clamp(e[i] / Math.Max(1, max), 0, 1);
        return v;
    }

    /// <summary>M4 Toky a vodníci: koryta tam, kde plocha povodí přesáhne práh AKritM2.</summary>
    public static Vyrez Toky(HodnotyVyrezu h)
    {
        var v = Zaklad(); v.Rezim = RezimBarev.Vyska;
        var (rec, _) = TokyVyrezu.Spad(v); var a = TokyVyrezu.Plocha(v, rec);
        double prah = Math.Max(h.V("AKritM2", 250000), 1);
        for (int i = 0; i < a.Length; i++) v.Q[i] = a[i] >= prah ? (float)Math.Clamp(0.45 + 0.55 * Math.Log10(a[i] / prah) / 2, 0.45, 1) : 0;
        return v;
    }

    /// <summary>M4 Odtok a srážky: modrá intenzita = průtok (plocha povodí × srážky × podíl odtoku).</summary>
    public static Vyrez Odtok(HodnotyVyrezu h)
    {
        var v = Zaklad(); v.Rezim = RezimBarev.Voda;
        var (rec, _) = TokyVyrezu.Spad(v); var a = TokyVyrezu.Plocha(v, rec, h.V("Srazky", 1));
        double podil = h.V("OdtokPodil", 0.02);
        for (int i = 0; i < a.Length; i++) v.Q[i] = (float)Math.Clamp(Math.Log10(1 + a[i] * podil / 1000) / 2.2, 0, 1);
        return v;
    }
}
