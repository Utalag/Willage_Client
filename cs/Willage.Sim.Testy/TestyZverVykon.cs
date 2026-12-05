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
            long alok = 0, udalosti = 0;
            GC.Collect(2, GCCollectionMode.Forced, true, true);
            var sw = Stopwatch.StartNew();
            for (int d = 0; d < davek; d++)
            {
                sw.Restart();
                long pred = GC.GetAllocatedBytesForCurrentThread();
                long ud = 0;
                for (int i = 0; i < tiku; i++) { s.Tik(); ud += s.Udalosti.ProTentoTik.Count; }
                udalosti = Math.Max(udalosti, ud);
                alok = Math.Max(alok, GC.GetAllocatedBytesForCurrentThread() - pred);
                nej = Math.Min(nej, sw.Elapsed.TotalMilliseconds / tiku);
            }
            Console.WriteLine($"    zvěř N={n,5}: {nej:0.0000} ms/tik, alokace {alok} B / {tiku} tiků, událostí {udalosti} (≈ {(udalosti > 0 ? alok / (double)udalosti : 0):0} B na událost)");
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
        uint stav = 2463534242;   // xorshift32, pevný seed scény (bez System.Random)
        double Rnd() { stav ^= stav << 13; stav ^= stav >> 17; stav ^= stav << 5; return stav / 4294967296.0; }
        double strana = Math.Sqrt(n) * 6;
        for (int i = 0; i < Math.Max(6, n / 8); i++)
        {
            PridatZdroj(s, "zdroj_vody", Rnd() * strana, Rnd() * strana);
            PridatZdroj(s, "zdroj_jidla", Rnd() * strana, Rnd() * strana);
        }
        for (int i = 0; i < n; i++)
        {
            var pot = new PotrebyKomponenta { Hlad = (float)(Rnd() * 70), Zizen = (float)(Rnd() * 70), Unava = (float)(Rnd() * 70) };
            switch (i % 5)
            {
                case 0: s.ZalozNpc("clovek", new ZadaniNpc($"n{i}", Rnd() * strana, Rnd() * strana, pot)); break;
                case 1: s.ZalozZver("jelen_evropsky", "lan", new ZadaniNpc($"l{i}", Rnd() * strana, Rnd() * strana, pot)); break;
                case 2: s.ZalozZver("zajic_polni", "zver", new ZadaniNpc($"z{i}", Rnd() * strana, Rnd() * strana, pot)); break;
                case 3: s.ZalozZver("vlk_obecny", "dravec", new ZadaniNpc($"v{i}", Rnd() * strana, Rnd() * strana, pot)); break;
                default: s.ZalozNpc("clovek", new ZadaniNpc($"n{i}", Rnd() * strana, Rnd() * strana, pot)); break;
            }
        }
        return s;
    }

    /// <summary>Honička od začátku do konce přes skutečné rozhodování i činnosti: v tiku bez události nesmí nic alokovat.</summary>
    static void BezAlokaciUtikAHonicka()
    {
        var s = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: Katalog);
        var roz = new TestyNpc.MericiObalCinnosti(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 10 }));
        var cin = new TestyNpc.MericiObalCinnosti(new CinnostiSystem(seed: 1));
        s.Pridej(roz);
        s.Pridej(cin);
        s.Pridej(new ProstorSystem());
        var vlk = s.ZalozZver("vlk_obecny", "dravec", new ZadaniNpc("", 0, 0, new PotrebyKomponenta { Hlad = 85 }));
        var lan = s.ZalozZver("jelen_evropsky", "lan", new ZadaniNpc("", 20, 0, new PotrebyKomponenta()));
        s.PredehrejTerenKolemEntit(60);
        for (int i = 0; i < 20; i++) s.Tik();   // záměry zvoleny, honička běží (naměřeno: smrt až v tiku 96)
        roz.Bytes = 0; cin.Bytes = 0;
        for (int i = 20; i < 85; i++) s.Tik();
        T.Je(s.Entity.Existuje(lan) && s.Entity.Vezmi<ZamerKomponenta>(vlk).Cinnost == "lovit"
            && s.Entity.Vezmi<ZamerKomponenta>(lan).Cinnost == "utikat", "měřené okno je opravdu honička a útěk");
        Console.WriteLine($"    honička a útěk ustáleně (65 tiků): rozhodování {roz.Bytes} B, činnosti {cin.Bytes} B");
        T.Je(roz.Bytes == 0 && cin.Bytes == 0, $"alokace: rozhodování {roz.Bytes} B, činnosti {cin.Bytes} B (musí být 0)");
    }
}
