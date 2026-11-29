using Willage.Gen.Data;
using Willage.Gen.Geologie;
using Willage.Gen.Jadro;
using Willage.Gen.Pipeline;
using Willage.Gen.Pipeline.Moduly;
using Willage.Gen.Svet;

namespace Willage.Gen.Testy;

/// <summary>
/// G-6 dluhy (větev gen-g6-dluhy): (1) <c>GeologieCs.MaterialPovrchu</c> musí vrátit materiál nejvyšší pevné buňky sloupce (střed buňky ≤ povrch),
/// ne vzduch, když povrch leží v dolní polovině buňky; (2) M7 nesmí měnit výstup M3 (eroze se do geologie napojuje na kopii, ne na instanci M3).
/// </summary>
public static class TestyG6Dluhy
{
    const double C = 0.25;

    /// <summary>Srovnání MaterialPovrchu se sloupcem GEO2 na mřížce n × n přes svět. Vrací (bodů, v dolní polovině buňky, rozdílů, vzduch místo horniny).</summary>
    public static (int n, int dolni, int rozdilu, int vzduch) Srovnej(GeologieCs g, int n, double okraj = 64)
    {
        int poc = 0, dolni = 0, rozd = 0, vzd = 0;
        double krok = (g.Svet.SvetM - 2 * okraj) / n;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                double x = okraj + (i + 0.5) * krok, y = okraj + (j + 0.5) * krok;
                double p = g.Povrch(x, y);
                int k = (int)Math.Floor(p / C - 0.5);                    // nejvyšší buňka se středem ≤ povrch
                if (k < 0 || k >= GeologyGridConstants.CellsPerColumnHeight) continue;
                var s = g.Sloupec(x, y);
                int ocek = s[k], mp = g.MaterialPovrchu(x, y);
                poc++;
                if (p - Math.Floor(p / C) * C < C / 2) dolni++;
                if (mp != ocek) { rozd++; if (mp == 0 && ocek != 0) vzd++; }
            }
        return (poc, dolni, rozd, vzd);
    }

    public static void Spust()
    {
        var data = DataSveta.Najdi(AppContext.BaseDirectory);
        var kes = Path.Combine(Path.GetTempPath(), "willage-test-kes-6d");

        T.Sekce("G-6 dluh 1: MaterialPovrchu = materiál nejvyšší pevné buňky");
        var g = new GeologieCs(new ParametrySveta(), data);
        var (n, dolni, rozd, vzd) = Srovnej(g, 48);
        Console.WriteLine($"  {n} bodů přes svět (seed 49, bez eroze), povrch v dolní polovině buňky {dolni} ({100.0 * dolni / n:F1} %), MaterialPovrchu ≠ sloupec {rozd}, z toho vzduch místo horniny {vzd}");
        T.Je(n > 1500 && dolni > 0.3 * n, $"vzorek: {n} bodů, z nich {dolni} má povrch v dolní polovině buňky (dřív vzduch)");
        T.Je(vzd == 0, $"MaterialPovrchu nevrací vzduch tam, kde sloupec má pevnou horninu pod povrchem ({vzd} z {n})");
        T.Je(rozd == 0, $"MaterialPovrchu = materiál nejvyšší pevné buňky sloupce ({rozd} rozdílů z {n})");

        T.Sekce("G-6 dluh 2: M7 nemění výstup M3");
        var vb = new PipelineSveta(data).Spust(new ParametrySveta(), kes);
        var m3 = vb.Vystup<GeologieCs>("M3"); var m7 = vb.Vystup<VystupPlanety>("M7");
        T.Je(m3.Svet.Eroze is null, "M3 po běhu celé pipeline nemá napojenou erozi");
        T.Je(m7.Svet.Geologie.Svet.Eroze is not null && !ReferenceEquals(m7.Svet.Geologie, m3), "M7: SvetKrok06.Geologie je kopie s erozí (jiná instance než M3)");
        double x0 = 2000.3, y0 = 1900.7;
        T.Je(m3.Povrch(x0, y0) == m3.PovrchBezEroze(x0, y0) && m7.Svet.Geologie.Povrch(x0, y0) == m7.Svet.Geologie.Svet.Vyska(x0, y0), "povrch M3 bez eroze; povrch M7 s erozí");
        T.Je(m7.Svet.Geologie.Svet.VyskaTvar(x0, y0) == m3.Svet.VyskaTvar(x0, y0), "tvar (bez detailů) je stejný");
        Console.WriteLine($"  výchozí sada: otisk mapy {m7.Souhrn.OtiskMapy}, klimatu {m7.Souhrn.OtiskKlimatu}, vodníků {m7.Souhrn.Vodniku}, oáz {m7.Souhrn.Oaz}");
    }
}
