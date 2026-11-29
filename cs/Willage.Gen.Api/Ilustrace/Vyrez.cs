namespace Willage.Gen.Api.Ilustrace;

/// <summary>Jak se výřez obarví: Vyska = hypsometrie se stínováním (voda pod Hladinou), Trida = paleta podle tříd T, Voda = tok (Q 0..1), Srazky / Teplota = pole Q, Znacka = výška + oranžová značka Q (míra eroze, začáteční oblast).</summary>
public enum RezimBarev { Vyska, Trida, Voda, Srazky, Teplota, Znacka }

/// <summary>
/// Gen-UI 9: malý referenční výřez mapy (N × M buněk po KrokM metrech), čistá logika bez Godotu. Slouží jen k ilustraci účinku skupiny parametrů:
/// výška H [m], třída T (index do Paleta, 255 = žádná/moře), pomocné pole Q (tok, srážky, teplota, míra eroze podle režimu).
/// </summary>
public sealed class Vyrez
{
    public int N { get; }
    public int M { get; }
    public double KrokM { get; set; } = 32;
    public float[] H { get; }
    public byte[] T { get; }
    public float[] Q { get; }
    public RezimBarev Rezim { get; set; } = RezimBarev.Vyska;
    /// <summary>Rozsah výšek pro barvy a hladina moře (NaN = bez moře).</summary>
    public float Hmin { get; set; } = 0;
    public float Hmax { get; set; } = 128;
    public float Hladina { get; set; } = float.NaN;
    /// <summary>Paleta tříd 0xRRGGBB (režim Trida).</summary>
    public uint[] Paleta { get; set; } = System.Array.Empty<uint>();
    /// <summary>Stínování podle sklonu i v režimu Trida (pro terénní třídy, ne pro řez).</summary>
    public bool Stin { get; set; }

    public Vyrez(int n, int m)
    {
        N = n; M = m; H = new float[n * m]; T = new byte[n * m]; Q = new float[n * m];
        System.Array.Fill(T, (byte)255);
    }

    /// <summary>Stejná mřížka i data (výška, třída, pomocné pole).</summary>
    public bool Shoduje(Vyrez o) => N == o.N && M == o.M && H.AsSpan().SequenceEqual(o.H) && T.AsSpan().SequenceEqual(o.T) && Q.AsSpan().SequenceEqual(o.Q);

    public int Index(int x, int y) => y * N + x;
    public bool Uvnitr(int x, int y) => x >= 0 && y >= 0 && x < N && y < M;
    public bool JeMore(int i) => !float.IsNaN(Hladina) && H[i] < Hladina;
    public int PocetMore() { int c = 0; for (int i = 0; i < H.Length; i++) if (JeMore(i)) c++; return c; }
    public double PrumerVysky() { double s = 0; foreach (var v in H) s += v; return s / H.Length; }
}
