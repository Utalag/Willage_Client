using Willage.Sim.Cinnosti;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Udalosti;

namespace Willage.Sim.Testy;

public static partial class TestyZver
{
    static void HerniDenZver()
    {
        T.Sekce("zvěř: herní den (24 herních minut = 1440 s)");
        const int tiku = 1440;

        (List<string> hotovo, List<string> vzorky, Dictionary<int, int> zmeny, Dictionary<int, int> rychle, Dictionary<int, string> druhZvirete) Beh(ulong seed)
        {
            var s = ScenaZver(seed);
            var hotovo = new List<string>();
            var vzorky = new List<string>();
            var zmeny = new Dictionary<int, int>();
            var rychle = new Dictionary<int, int>();
            var posledni = new Dictionary<int, int>();
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            var zverIds = new HashSet<int>();
            var druhZvirete = new Dictionary<int, string>();
            foreach (var id in s.Entity.Zive)
            {
                if (!s.Entity.Ma<IdentitaKomponenta>(id)) continue;
                var druh = s.Entity.Vezmi<IdentitaKomponenta>(id).Druh;
                if (druh is "jelen_evropsky" or "zajic_polni" or "vlk_obecny")
                {
                    zverIds.Add(id.Hodnota);
                    druhZvirete[id.Hodnota] = druh;
                }
            }
            for (int t = 0; t < tiku; t++)
            {
                s.Tik();
                double h = Rozvrh.HodinaDne(s.Hodiny.HerniSekundy);
                foreach (var z in s.Udalosti.ProTentoTik.OfType<UdalostZamerZmenen>())
                {
                    if (!zverIds.Contains(z.Entita.Hodnota)) continue;
                    int e = z.Entita.Hodnota;
                    zmeny[e] = zmeny.GetValueOrDefault(e) + 1;
                    if (posledni.TryGetValue(e, out int pt) && t - pt <= 3) rychle[e] = rychle.GetValueOrDefault(e) + 1;
                    posledni[e] = t;
                }
                foreach (var u in s.Udalosti.ProTentoTik.OfType<UdalostCinnostDokoncena>())
                {
                    if (u.Vysledek != VysledekCinnosti.Splneno || !zverIds.Contains(u.Entita.Hodnota)) continue;
                    hotovo.Add($"{u.Entita.Hodnota}|{u.Cinnost}|{h.ToString("0.00", ci)}");
                }
                foreach (var id in s.Entity.Zive)
                {
                    if (!zverIds.Contains(id.Hodnota)) continue;
                    var pot = s.Entity.Vezmi<PotrebyKomponenta>(id);
                    T.Je(pot.Hlad is >= 0 and <= 100 && pot.Zizen is >= 0 and <= 100 && pot.Unava is >= 0 and <= 100,
                        $"potřeby zvěř {id.Hodnota} tik {t}");
                    if (t % 10 == 0)
                        vzorky.Add($"{id.Hodnota}|{s.Entity.Vezmi<ZamerKomponenta>(id).Cinnost}|{h.ToString("0.00", ci)}");
                }
            }
            return (hotovo, vzorky, zmeny, rychle, druhZvirete);
        }

        var a = Beh(17);
        var b = Beh(17);
        T.Je(a.hotovo.SequenceEqual(b.hotovo) && a.vzorky.SequenceEqual(b.vzorky), "determinismus zvěře");

        var poZveri = a.hotovo.Select(l => l.Split('|')).GroupBy(p => p[0]).ToList();
        T.Je(poZveri.Count == 6, $"šest zvířat v logu (bylo {poZveri.Count})");
        foreach (var g in poZveri)
        {
            int eid = int.Parse(g.Key);
            int jidlo = g.Count(p => p[1] == "jist");
            int piti = g.Count(p => p[1] == "pit");
            a.druhZvirete.TryGetValue(eid, out var druh);
            if (druh is "jelen_evropsky" or "zajic_polni")
                T.Je(jidlo >= 1 && piti >= 1, $"kořist {g.Key}: jí i pije (j={jidlo} p={piti})");
            int zm = a.zmeny.GetValueOrDefault(eid);
            T.Je(zm <= 60, $"zvěř {g.Key}: změn záměru za den {zm} (≤ 60, naměřeno)");
            int ry = a.rychle.GetValueOrDefault(eid);
            T.Je(ry == 0, $"zvěř {g.Key}: žádné přepnutí do 3 tiků ({ry})");
        }
    }
}