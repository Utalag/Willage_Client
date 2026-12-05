using System.Diagnostics;
using Willage.Sim.Cinnosti;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Profily;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Systemy;

namespace Willage.Sim.Testy;

public static partial class TestyCinnosti
{
    static void VykonCinnosti()
    {
        T.Sekce("výkon CinnostiSystem");
        foreach (int n in new[] { 200, 1000 })
        {
            double msCinnosti = MerPouzeCinnosti(n);
            MerCelyTik(n, out double msCelkem, out long alok);
            Console.WriteLine($"    CinnostiSystem N={n,5}: {msCinnosti:0.0000} ms/tik");
            Console.WriteLine($"    celý tik N={n,5}: {msCelkem:0.0000} ms/tik, alokace v tik u {alok} B");
            if (n == 200)
            {
                T.Je(msCinnosti < 0.25, $"Cinnosti N=200 {msCinnosti:0.0000} ms < 0,25 ms");
                T.Je(msCelkem < 0.8, $"celý tik N=200 {msCelkem:0.0000} ms < 0,8 ms");
            }
            else
            {
                T.Je(msCinnosti < 1.0, $"Cinnosti N=1000 {msCinnosti:0.0000} ms < 1 ms");
                T.Je(msCelkem < 2.5, $"celý tik N=1000 {msCelkem:0.0000} ms < 2,5 ms");
            }
            T.Je(alok <= 0, $"N={n} alokace v tik {alok} B");
        }

        long naUdalost = MericAlokaceUdalost();
        Console.WriteLine($"    alokace na jednu událost (odhad): ~{naUdalost} B");
    }

    static double MerPouzeCinnosti(int n)
    {
        var s = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: Katalog);
        var cin = new CinnostiSystem();
        s.Pridej(cin);
        NaplnChuzi(s, n, prochazka: true);
        int warm = n >= 1000 ? 2500 : 600;
        for (int i = 0; i < warm; i++)
        {
            var tick = s.Hodiny.Dalsi();
            cin.Tik(s, tick);
        }
        var sw = Stopwatch.StartNew();
        double nejlepsi = double.MaxValue;
        const int tiku = 1000;
        for (int d = 0; d < 3; d++)
        {
            sw.Restart();
            for (int i = 0; i < tiku; i++)
            {
                var tick = s.Hodiny.Dalsi();
                cin.Tik(s, tick);
            }
            nejlepsi = Math.Min(nejlepsi, sw.Elapsed.TotalMilliseconds / tiku);
        }
        return nejlepsi;
    }

    static readonly KatalogProfilu KatalogVykon = KatalogProfilu.ZeJson("""
        {"druh":"perf_npc","polovicniVzdalenostM":1,"rychlostChuzeMS":1.4,"rychlostBehuMS":4,"rychlostPlizeniMS":0.7,
         "cinnosti":[{"cinnost":"zastupna_prace","zaklad":0,"vaha":0,"kratka":false}],
         "provedeni":[{"cinnost":"zastupna_prace","trvaniS":0},{"cinnost":"utikat","bezpecnaVzdalenostM":5}]}
        """);

    static void MerCelyTik(int n, out double msCelkem, out long alok)
    {
        var merici = new MericiCasuTiku();
        var s = new SvetSimulace(new KonfiguraceHodin(), merici: merici, teren: new JednoduchyTeren(), profily: KatalogVykon);
        s.Pridej(new PotrebySystem(new RustPotreb()));
        s.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 10 }));
        s.Pridej(new CinnostiSystem());
        s.Pridej(new ProstorSystem());
        NaplnChuzi(s, n, prochazka: false);
        int warm = n >= 1000 ? 2500 : 600;
        for (int i = 0; i < warm; i++) s.Tik();
        merici.UkladaVzorky = false;

        GC.Collect(2, GCCollectionMode.Forced, true, true);
        GC.WaitForPendingFinalizers();
        long baz = GC.GetAllocatedBytesForCurrentThread();
        s.Tik();
        long bazTik = GC.GetAllocatedBytesForCurrentThread() - baz;
        var sw = Stopwatch.StartNew();
        const int tiku = 1000;
        double nejlepsi = double.MaxValue;
        alok = 0;
        for (int d = 0; d < 3; d++)
        {
            sw.Restart();
            long pred = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < tiku; i++) s.Tik();
            alok = Math.Max(alok, Math.Max(0, GC.GetAllocatedBytesForCurrentThread() - pred - bazTik * tiku));
            nejlepsi = Math.Min(nejlepsi, sw.Elapsed.TotalMilliseconds / tiku);
        }
        msCelkem = nejlepsi;
    }

    static void NaplnChuzi(SvetSimulace s, int n, bool prochazka = false)
    {
        var rng = new Random(1);
        for (int i = 0; i < n; i++)
        {
            var id = s.Entity.Zaloz();
            string druh = s.Profily.Najdi("perf_npc") is not null ? "perf_npc" : "test_bydlozere";
            s.Entity.Pridej(id, IdentitaKomponenta.Vytvor(druh));
            double x = (i % 40) * 2 + rng.NextDouble();
            double z = (i / 40) * 2 + rng.NextDouble();
            s.Entity.Pridej(id, new PolohaKomponenta(x, z));
            var ck = CinnostKomponenta.Pro(x, z);
            string cin = prochazka ? "prochazet" : "zastupna_prace";
            if (prochazka)
            {
                ck.MaBodProchazky = true;
                ck.CilX = x + 80;
                ck.CilZ = z;
            }
            ck.RozpoznanaCinnost = cin;
            s.Entity.Pridej(id, ck);
            s.Entity.Pridej(id, new ZamerKomponenta { Cinnost = cin, ZacatekHerniS = 0 });
            s.Entity.Pridej(id, new PotrebyKomponenta());
            s.Mrizka.Aktualizuj(id, x, z);
        }
        for (int i = 0; i < 50; i++) s.Tik();
    }

    static long MericAlokaceUdalost()
    {
        var s = ScenaCinnosti();
        var voda = PridatNpc(s, "test_zdroj_vody", 3, 0);
        var byd = PridatNpc(s, "test_bydlozere", 0, 0, new PotrebyKomponenta { Zizen = 95 });
        s.Tik();
        NastavZamer(s, byd, "pit", voda);
        GC.Collect(2, GCCollectionMode.Forced, true, true);
        long pred = GC.GetAllocatedBytesForCurrentThread();
        s.Tik();
        long po = GC.GetAllocatedBytesForCurrentThread() - pred;
        int pocet = s.Udalosti.Cekajici;
        return pocet > 0 ? po / pocet : po;
    }
}