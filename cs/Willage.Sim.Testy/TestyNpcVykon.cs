using System.Diagnostics;
using Willage.Sim.Cinnosti;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Systemy;

namespace Willage.Sim.Testy;

public static partial class TestyNpc
{
    static void VykonNpc()
    {
        T.Sekce("výkon NPC");
        foreach (int n in new[] { 200, 1000 })
        {
            var s = ScenaVesniceVelka(n);
            for (int i = 0; i < (n >= 1000 ? 2500 : 2000); i++) s.Tik();
            const int tiku = 1000;
            const int davek = 3;
            double nej = double.MaxValue;
            long alok = 0;
            GC.Collect(2, GCCollectionMode.Forced, true, true);
            var sw = Stopwatch.StartNew();
            for (int d = 0; d < davek; d++)
            {
                sw.Restart();
                long pred = GC.GetAllocatedBytesForCurrentThread();
                for (int i = 0; i < tiku; i++) s.Tik();
                alok = Math.Max(alok, GC.GetAllocatedBytesForCurrentThread() - pred);
                nej = Math.Min(nej, sw.Elapsed.TotalMilliseconds / tiku);
            }
            Console.WriteLine($"    N={n,5}: {nej:0.0000} ms/tik, alokace {alok} B / {tiku} tiků (události a mřížka; chůze bez událostí viz níže)");
            T.Je(nej < (n == 200 ? 0.8 : 2.5), $"N={n} {nej:0.0000} ms");
        }

        var den = ScenaVesnice(22);
        for (int i = 0; i < 600; i++) den.Tik();
        var swDen = Stopwatch.StartNew();
        const int denTiku = 14_400;
        for (int i = 0; i < denTiku; i++) den.Tik();
        double msDen = swDen.Elapsed.TotalMilliseconds / denTiku;
        Console.WriteLine($"    herní den 3 NPC: {msDen:0.0000} ms/tik průměr");
        T.Je(msDen < 0.5, $"den {msDen:0.0000} ms < 0,5");

        BezAlokaciChuzeNpc();
    }

    static SvetSimulace ScenaVesniceVelka(int n)
    {
        var s = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: Katalog);
        s.Pridej(new PotrebySystem(new RustPotreb(18, 24, 14, 0)));
        s.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 10 }));
        s.Pridej(new CinnostiSystem(seed: 5));
        s.Pridej(new ProstorSystem());
        var rng = new Random(2);
        double strana = Math.Sqrt(n) * 6;
        for (int i = 0; i < Math.Max(6, n / 8); i++)
        {
            PridatZdroj(s, "zdroj_vody", rng.NextDouble() * strana, rng.NextDouble() * strana);
            PridatZdroj(s, "zdroj_jidla", rng.NextDouble() * strana, rng.NextDouble() * strana);
        }
        for (int i = 0; i < n; i++)
        {
            var pot = new PotrebyKomponenta
            {
                Hlad = (float)(rng.NextDouble() * 70),
                Zizen = (float)(rng.NextDouble() * 70),
                Unava = (float)(rng.NextDouble() * 70),
            };
            s.ZalozNpc("clovek", new ZadaniNpc($"n{i}", rng.NextDouble() * strana, rng.NextDouble() * strana, pot));
        }
        return s;
    }

    /// <summary>Chůze bez událostí — celý tik včetně rozhodování s rozvrhem.</summary>
    static void BezAlokaciChuzeNpc()
    {
        var s = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: Katalog);
        s.Pridej(new PotrebySystem(new RustPotreb()));
        var roz = new MericiObalCinnosti(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 10 }));
        var cin = new MericiObalCinnosti(new CinnostiSystem(seed: 1));
        s.Pridej(roz);
        s.Pridej(cin);
        s.Pridej(new ProstorSystem());
        for (int i = 0; i < 200; i++)
        {
            var id = s.ZalozNpc("clovek", new ZadaniNpc("", i % 50 * 3, i / 50 * 3, new PotrebyKomponenta()));
            ref var z = ref s.Entity.Vezmi<ZamerKomponenta>(id);
            z.Cinnost = "prochazet";
            z.Hotovo = false;
            z.JePrilezitost = false;
            z.ZacatekHerniS = s.Hodiny.HerniSekundy;
            ref var ck = ref s.Entity.Vezmi<CinnostKomponenta>(id);
            ck.RozpoznanaCinnost = "";
            ck.MaBodProchazky = true;
            ck.CilX = i % 50 * 3 + 5000;
            ck.CilZ = i / 50 * 3;
        }
        for (int i = 0; i < 400; i++) s.Tik();
        cin.Bytes = 0;
        roz.Bytes = 0;
        long pred = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 200; i++) s.Tik();
        long alok = GC.GetAllocatedBytesForCurrentThread() - pred;
        Console.WriteLine($"    chůze 200 vesničanů × 200 tiků: rozhodování {roz.Bytes} B, činnosti {cin.Bytes} B, celkem thread {alok} B");
        T.Je(cin.Bytes == 0, $"činnosti alokují {cin.Bytes} B");
        T.Je(roz.Bytes == 0, $"rozhodování s rozvrhem alokuje {roz.Bytes} B");
    }

    internal sealed class MericiObalCinnosti(ISystem vnitrni) : ISystem
    {
        public long Bytes;
        public string Id => vnitrni.Id;
        public void Priprav(SvetSimulace svet) => vnitrni.Priprav(svet);
        public void Tik(SvetSimulace svet, Tick tick)
        {
            long b = GC.GetAllocatedBytesForCurrentThread();
            vnitrni.Tik(svet, tick);
            Bytes += GC.GetAllocatedBytesForCurrentThread() - b;
        }
    }
}