using Willage.Gen.Geologie;
using Willage.Gen.Sum;

namespace Willage.Gen.Api.Ilustrace;

/// <summary>
/// Gen-UI 10 (M6): pevná „referenční krajina“ pro náhledy vody, nezávislá na generovaném světě. Skutečné třídy vody (<c>PodzemniVodaFn</c>, <c>RegionalniHladina</c>, <c>Doplnovani</c>, <c>Prameny</c>, <c>ProfilSloupce</c>…)
/// berou geologii přes rozhraní <see cref="IGeologie"/>; tohle je jeho ručně popsaná verze (ne šum), aby šlo ukázat všechny jevy najednou:
/// moře vlevo (břeh v x = 100 m), pobřežní svah, hřbet (x ≈ 450 m), údolí s koryty a erozní roklí (x ≈ 600 m), vrstevnatá geologie (žula, pískovec pod jílem, štěrk, spraš; vrstvy se od hřbetu sklánějí do údolí, kde je pískovec pod tlakem), zvětralá žula, štěrková pláž, jílová čočka a vápencový výchoz v údolí
/// a sopečná zátka (x ≈ 530–560 m). Souřadnice y má jen jemné vlnění; řez se bere v y = 0.
/// </summary>
public sealed class ReferencniGeologie : IGeologie
{
    public const double BrehX = 100, HrebenX = 450, RokleX = 620, SopkaX0 = 530, SopkaX1 = 560, DoX = 820;
    public const int Zul = 6, Piskovec = 52, Jil = 12, Stenk = 3, Spras = 54;
    public const double CellM = 0.25;
    readonly double _more;
    public ReferencniGeologie(double hladinaMoreM) { _more = hladinaMoreM; }

    static double S(double a, double b, double x) => Gd.Smoothstep(a, b, x);

    /// <summary>Povrch před erozí (m): moře, pobřeží, hřbet, údolí se stupněm (sráz 8 m) a jemné vlnění.</summary>
    public double PovrchBezEroze(double x, double y)
    {
        double z = x < BrehX ? 60.0 - (BrehX - x) * 0.2 : 60.0 + 14.0 * S(BrehX, BrehX + 50, x) + 30.0 * S(BrehX, HrebenX, x) - 32.0 * S(HrebenX, 720.0, x) - 8.0 * S(690.0, 705.0, x);
        return z + (2.2 * Math.Sin(x / 13.0) + 1.2 * Math.Sin(x / 37.0 + 1.0) + 1.8 * Math.Sin(y / 23.0 + x / 90.0)) * S(BrehX - 20, BrehX + 20, x);
    }

    /// <summary>Hrubá eroze: úzká rokle v údolí (m).</summary>
    public double ErozeHruba(double x, double y) { double d = (x - RokleX) / 22.0; return 5.0 * Math.Exp(-d * d); }
    public double Povrch(double x, double y) => PovrchBezEroze(x, y) - ErozeHruba(x, y);
    public double VyskaTvar(double x, double y) => Povrch(x, y);

    /// <summary>Horní hranice vrstev (m) v x: žula, pískovec (vodonosná vrstva), jíl (těsnění), štěrk; nad nimi spraš. Vrstvy se od hřbetu sklánějí k údolí o 0,2 m na metr (a stoupají k moři).</summary>
    public static (double zula, double piskovec, double jil, double stenk) Vrstvy(double x)
    {
        double d = -0.2 * (x - HrebenX);
        return (94.0 + d, 106.0 + d, 112.0 + d, 120.0 + d);
    }

    public byte[] Sloupec(double x, double y)
    {
        var s = new byte[512]; double pov = Povrch(x, y); var v = Vrstvy(x);
        bool zvetrala = false;
        for (int k = 0; k < 512; k++)
        {
            double z = (k + 0.5) * CellM;
            if (z > pov) { s[k] = 0; continue; }
            int m = z < v.zula ? Zul : z < v.piskovec ? Piskovec : z < v.jil ? Jil : z < v.stenk ? Stenk : Spras;
            double hl = pov - z;                                                    // hloubka pod povrchem
            if (m == Zul && hl < 3.0 && x > BrehX + 60) m = 60;                     // zvětralá žula (plášť)
            if (x < BrehX + 60 && x >= BrehX - 40 && hl < 3.0) m = Stenk;           // štěrková pláž u moře
            if (x >= 640 && x < 720 && hl >= 3.5 && hl < 4.5) m = Jil;              // jílová čočka pod povrchem údolí (zavěšená voda)
            if (x >= 700 && x < 780 && hl < 3.0) m = 56;                            // vápencový výchoz (kras)
            s[k] = (byte)m;
        }
        return s;
    }

    public int MaterialPovrchu(double x, double y)
    {
        var s = Sloupec(x, y); for (int k = 511; k >= 0; k--) if (s[k] != 0) return s[k]; return 0;
    }

    public bool Mince82(double x, double y) => false;

    /// <summary>Sopečná zátka (těsnění) mezi SopkaX0 a SopkaX1 od 30 m výš.</summary>
    public bool[]? NitroSopky(double x, double y)
    {
        if (x < SopkaX0 || x >= SopkaX1) return null;
        var m = new bool[512]; for (int k = 0; k < 512; k++) m[k] = (k + 0.5) * CellM > 30.0; return m;
    }
    public bool VNitruSopky(double x, double y, double z) => x >= SopkaX0 && x < SopkaX1 && z > 30.0 && z <= Povrch(x, y);

    public double VzdalenostOdMore(double x, double y) => x <= BrehX ? 0.0 : x - BrehX;
    public (double d, double sx, double sy) BrehOdMore(double x, double y, double dosah) { double d = VzdalenostOdMore(x, y); return d > dosah ? (d, double.NaN, double.NaN) : (d, BrehX, y); }
    public bool JeMoreVyska(double x, double y, double vyska) => x < BrehX && vyska < _more;
    public double HladinaMore => _more;
}
