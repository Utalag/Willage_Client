using Willage.Sim.Cinnosti;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Udalosti;

namespace Willage.Sim.Testy;

public static partial class TestyZver
{
    sealed class ZaznamDne
    {
        public readonly List<string> Hotovo = new(), Vzorky = new();
        public readonly Dictionary<int, int> Zmeny = new(), Rychle = new();
        public int Smrti, Uniku, KoristiNaKonci;
        public float NejvyssiHladVlka, NejnizsiHladVlka = 100;
        public int UtikuVzorku;
        public readonly List<string> Lovy = new();
    }

    /// <summary>Jeden herní den (14 400 tiků = 24 herních minut) celé scény zvěře + 3 vesničanů.</summary>
    static ZaznamDne BehDne(ulong seed, double vlkX, double vlkZ)
    {
        var s = ScenaZver(seed, true, vlkX, vlkZ);
        var z = new ZaznamDne();
        var ci = System.Globalization.CultureInfo.InvariantCulture;
        var zver = new HashSet<int>();
        int vlk = -1;
        foreach (var id in s.Entity.Zive)
        {
            var druh = s.Entity.Vezmi<IdentitaKomponenta>(id).Druh;
            if (druh is "jelen_evropsky" or "zajic_polni" or "vlk_obecny") zver.Add(id.Hodnota);
            if (druh == "vlk_obecny") vlk = id.Hodnota;
        }
        var posledni = new Dictionary<int, int>();
        for (int t = 0; t < 14_400; t++)
        {
            s.Tik();
            double h = Rozvrh.HodinaDne(s.Hodiny.HerniSekundy);
            foreach (var e in s.Udalosti.ProTentoTik)
            {
                if (e is UdalostZamerZmenen zm && zver.Contains(zm.Entita.Hodnota))
                {
                    int id = zm.Entita.Hodnota;
                    z.Zmeny[id] = z.Zmeny.GetValueOrDefault(id) + 1;
                    if (posledni.TryGetValue(id, out int pt) && t - pt <= 2) z.Rychle[id] = z.Rychle.GetValueOrDefault(id) + 1;
                    posledni[id] = t;
                }
                else if (e is UdalostCinnostDokoncena u && u.Vysledek == VysledekCinnosti.Splneno && zver.Contains(u.Entita.Hodnota))
                    z.Hotovo.Add($"{u.Entita.Hodnota}|{u.Cinnost}|{h.ToString("0.00", ci)}");
                else if (e is UdalostLov l)
                {
                    if (l.Vysledek == VysledekLovu.Smrt) z.Smrti++; else z.Uniku++;
                    z.Lovy.Add($"t{t} {l.Vysledek} hlad vlka {s.Entity.Vezmi<PotrebyKomponenta>(new EntitaId(vlk)).Hlad:0}");
                }
            }
            foreach (var id in s.Entity.Zive)
            {
                if (!zver.Contains(id.Hodnota)) continue;
                var pot = s.Entity.Vezmi<PotrebyKomponenta>(id);
                T.Je(pot.Hlad is >= 0 and <= 100 && pot.Zizen is >= 0 and <= 100 && pot.Unava is >= 0 and <= 100,
                    $"potřeby zvěř {id.Hodnota} tik {t}");
                if (id.Hodnota == vlk) { z.NejvyssiHladVlka = Math.Max(z.NejvyssiHladVlka, pot.Hlad); z.NejnizsiHladVlka = Math.Min(z.NejnizsiHladVlka, pot.Hlad); }
                if (t % 10 != 0) continue;
                string c = s.Entity.Vezmi<ZamerKomponenta>(id).Cinnost;
                if (c == "utikat") z.UtikuVzorku++;
                z.Vzorky.Add($"{id.Hodnota}|{c}|{h.ToString("0.00", ci)}");
            }
        }
        foreach (var id in s.Entity.Zive)
            if (zver.Contains(id.Hodnota) && id.Hodnota != vlk) z.KoristiNaKonci++;
        return z;
    }

    static void HerniDenZver()
    {
        T.Sekce("zvěř: celý herní den, vlk daleko (200, 200)");
        var a = BehDne(17, 200, 200);
        var b = BehDne(17, 200, 200);
        T.Je(a.Hotovo.SequenceEqual(b.Hotovo) && a.Vzorky.SequenceEqual(b.Vzorky), "determinismus zvěře");
        T.Je(a.Smrti == 0 && a.Uniku == 0 && a.KoristiNaKonci == 5, $"bez lovu: {a.KoristiNaKonci} živé kořisti, smrtí {a.Smrti}");
        T.Je(a.UtikuVzorku == 0, $"bez vlka v dosahu se neutíká ({a.UtikuVzorku} vzorků)");
        KontrolaZivotaKoristi(a, "vlk daleko");

        T.Sekce("zvěř: celý herní den, vlk v pastvině (30, 20), hladový");
        var c = BehDne(17, 30, 20);
        var d = BehDne(17, 30, 20);
        T.Je(c.Hotovo.SequenceEqual(d.Hotovo) && c.Vzorky.SequenceEqual(d.Vzorky) && c.Smrti == d.Smrti, "determinismus s vlkem");
        T.Je(c.Smrti + c.Uniku >= 1, $"vlk se pokusil o lov (smrtí {c.Smrti}, úniků {c.Uniku})");
        T.Je(c.KoristiNaKonci == 5 - c.Smrti, $"živé kořisti na konci {c.KoristiNaKonci} = 5 − smrtí {c.Smrti}");
        T.Je(c.UtikuVzorku > 0, $"zvěř před vlkem prchá ({c.UtikuVzorku} vzorků)");
        T.Je(c.Lovy.Where(l => l.Contains("Unik")).All(l => int.Parse(l.Split(' ')[^1]) >= 30), $"vlk loví jen hladový ({string.Join("; ", c.Lovy)})");
        T.Je(c.Zmeny.Values.Max() <= 70 && c.Rychle.Values.DefaultIfEmpty(0).Sum() == 0, $"změn záměru za den nejvýš {c.Zmeny.Values.Max()} (≤ 70, naměřeno 48), rychlých {c.Rychle.Values.DefaultIfEmpty(0).Sum()}");
        Console.WriteLine($"    vlk blízko: smrtí {c.Smrti}, úniků {c.Uniku}, hlad vlka {c.NejnizsiHladVlka:0}–{c.NejvyssiHladVlka:0}, změn max {c.Zmeny.Values.Max()}, rychlých {c.Rychle.Values.DefaultIfEmpty(0).Sum()}");
    }

    static void KontrolaZivotaKoristi(ZaznamDne z, string popis)
    {
        var poZveri = z.Hotovo.Select(l => l.Split('|')).GroupBy(p => p[0]).ToList();
        foreach (var g in poZveri.Where(g => g.Key != "11"))
        {
            int jidlo = g.Count(p => p[1] == "jist"), piti = g.Count(p => p[1] == "pit");
            // naměřeno: pět kořistí dohromady 71 jídel a 152 napití za den (jí a pije po malých dávkách zhruba každou herní hodinu)
            T.Je(jidlo >= 8 && piti >= 15, $"{popis}: zvíře {g.Key} jí {jidlo}× a pije {piti}×");
        }
        T.Je(poZveri.Count(g => g.Key != "11") == 5, $"{popis}: aspoň pět zvířat dokončilo činnost (bylo {poZveri.Count})");
        int max = z.Zmeny.Values.Max(), rychle = z.Rychle.Values.DefaultIfEmpty(0).Sum();
        Console.WriteLine($"    {popis}: změn záměru max {max}, rychlých {rychle}, jídel {z.Hotovo.Count(h => h.Contains("|jist|"))}, pití {z.Hotovo.Count(h => h.Contains("|pit|"))}");
        // naměřeno max 97 změn záměru za den (zvěř se pase a pije po malých dávkách); kmitání by dalo násobně víc
        T.Je(max <= 120, $"{popis}: změn záměru za den nejvýš {max} (≤ 120)");
        T.Je(rychle == 0, $"{popis}: žádné přepnutí do 2 tiků po předchozím ({rychle})");
        var noc = z.Vzorky.Select(l => l.Split('|')).Where(p => p[1] == "spat").Count();
        T.Je(noc > 0, $"{popis}: zvěř aspoň někdy odpočívá (vzorků spánku {noc})");
    }
}
