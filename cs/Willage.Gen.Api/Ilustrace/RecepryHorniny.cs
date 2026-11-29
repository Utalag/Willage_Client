namespace Willage.Gen.Api.Ilustrace;

/// <summary>Gen-UI 9: recept pro M3 „Vrstvy a mince E82“ – svislý řez (64 × 48 buněk): tloušťky pásem hornin podle parametrů a vložka vápence.</summary>
public static class RecepryHorniny
{
    public static readonly uint[] PaletaVrstev = { 0x3A4A5A, 0x6E5F8A, 0xC9B26B, 0x6A8F5A, 0xE6EEF0, 0x1D2B26 };   // spodek, krystalinikum, sedimenty, svrchní, vápenec, vzduch

    public static Vyrez Vrstvy(HodnotyVyrezu h)
    {
        const int N = 64, M = 48;
        var v = new Vyrez(N, M) { KrokM = 32, Rezim = RezimBarev.Trida, Paleta = PaletaVrstev };
        double[] t = { h.V("PasmoSpodek", 0.32), h.V("PasmoKrystalinikum", 0.35), h.V("PasmoSedimenty", 0.25), h.V("PasmoSvrchni", 0.08) };
        double soucet = Math.Max(t.Sum(), 1e-6); bool vap = h.Ano("P82Vapenec", true); double podil = h.V("P82Podil", 0.5), prechod = h.V("P82PrechodM", 32) / v.KrokM;
        for (int x = 0; x < N; x++)
        {
            double povrch = 8 + (ReferencniTeren.Fbm(x / 20f, 3, 14) - 0.5) * 8;
            double z = povrch;   // hloubka shora dolů: svrchní, sedimenty, krystalinikum, spodek
            double[] meze = new double[4]; double hr = 38 - povrch;
            double a = z + hr * t[3] / soucet; meze[3] = a; a += hr * t[2] / soucet; meze[2] = a; a += hr * t[1] / soucet; meze[1] = a; meze[0] = 99;
            for (int y = 0; y < M; y++)
            {
                byte c = y < povrch ? (byte)5 : y < meze[3] ? (byte)3 : y < meze[2] ? (byte)2 : y < meze[1] ? (byte)1 : (byte)0;
                if (c == 2 && vap)
                {
                    double stred = (meze[3] + meze[2]) / 2, pul = (meze[2] - meze[3]) * podil / 2, sirka = N * (0.25 + 0.5 * podil) / 2;
                    double hrana = prechod * 0.5 + 0.5;
                    if (Math.Abs(y - stred) < pul * (1 - Math.Pow(Math.Abs(x - N / 2.0) / sirka, 2) / hrana)) c = 4;
                }
                v.T[y * N + x] = c;
            }
        }
        return v;
    }
}
