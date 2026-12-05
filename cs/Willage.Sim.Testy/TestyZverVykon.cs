using System.Diagnostics;
using Willage.Sim.Cinnosti;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Systemy;

namespace Willage.Sim.Testy;

public static partial class TestyZver
{
    static void VykonZver()
    {
        T.Sekce("výkon zvěře");
        foreach (int n in new[] { 200, 1000 })
        {
            var s = ScenaZverVelka(n);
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
            Console.WriteLine($"    zvěř N={n,5}: {nej:0.0000} ms/tik, alokace {alok} B / {tiku} tiků");
            T.Je(nej < (n == 200 ? 0.8 : 2.5), $"N={n} {nej:0.0000} ms");
        }

        var den = ScenaZver(33);
        for (int i = 0; i < 400; i++) den.Tik();
        var swDen = Stopwatch.StartNew();
        const int denTiku = 14_400;
        for (int i = 0; i < denTiku; i++) den.Tik();
        double msDen = swDen.Elapsed.TotalMilliseconds / denTiku;
        Console.WriteLine($"    prototyp 3 NPC + zvěř: {msDen:0.0000} ms/tik průměr");
        T.Je(msDen < 0.5, $"prototyp {msDen:0.0000} ms < 0,5");

        BezAlokaciUtikAHonicka();
    }

    static SvetSimulace ScenaZverVelka(int n)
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
            var pot = new PotrebyKomponenta { Hlad = (float)(rng.NextDouble() * 70), Zizen = (float)(rng.NextDouble() * 70), Unava = (float)(rng.NextDouble() * 70) };
            switch (i % 5)
            {
                case 0: s.ZalozNpc("clovek", new ZadaniNpc($"n{i}", rng.NextDouble() * strana, rng.NextDouble() * strana, pot)); break;
                case 1: s.ZalozZver("jelen_evropsky", "lan", new ZadaniNpc($"l{i}", rng.NextDouble() * strana, rng.NextDouble() * strana, pot)); break;
                case 2: s.ZalozZver("zajic_polni", "zver", new ZadaniNpc($"z{i}", rng.NextDouble() * strana, rng.NextDouble() * strana, pot)); break;
                case 3: s.ZalozZver("vlk_obecny", "dravec", new ZadaniNpc($"v{i}", rng.NextDouble() * strana, rng.NextDouble() * strana, pot)); break;
                default: s.ZalozNpc("clovek", new ZadaniNpc($"n{i}", rng.NextDouble() * strana, rng.NextDouble() * strana, pot)); break;
            }
        }
        return s;
    }

    static void BezAlokaciUtikAHonicka()
    {
        var s = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: Katalog);
        var cin = new MericiObal(new CinnostiSystem(seed: 1));
        s.Pridej(cin);
        s.Pridej(new ProstorSystem());
        var lan = s.ZalozZver("jelen_evropsky", "lan", new ZadaniNpc("", 0, 0, new PotrebyKomponenta()));
        var vlk = s.ZalozZver("vlk_obecny", "dravec", new ZadaniNpc("", 0, 0, new PotrebyKomponenta { Hlad = 80 }));
        var korist = s.ZalozZver("zajic_polni", "zver", new ZadaniNpc("", 12, 0, new PotrebyKomponenta()));
        NastavUtikat(s, lan, vlk);
        NastavLov(s, vlk, korist);
        for (int i = 0; i < 300; i++) s.Tik();
        cin.Bytes = 0;
        long pred = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 200; i++) s.Tik();
        long alok = GC.GetAllocatedBytesForCurrentThread() - pred;
        Console.WriteLine($"    útěk+honička ustáleně: činnosti {cin.Bytes} B, thread {alok} B");
        T.Je(cin.Bytes == 0, $"činnosti alokují {cin.Bytes} B");
    }

    sealed class MericiObal(ISystem vnitrni) : ISystem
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