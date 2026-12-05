using System.Diagnostics;
using Willage.Sim.Cinnosti;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Systemy;

namespace Willage.Sim.Testy;

public static partial class TestyCinnosti
{
    /// <summary>Obalí systém a sčítá čas jeho <c>Tik</c>, aby šel změřit zvlášť i uvnitř plného světa.</summary>
    sealed class MericiObal(ISystem vnitrni) : ISystem
    {
        public long Ticks;
        public long Bytes; public long Ev;
        public string Id => vnitrni.Id;
        public void Priprav(SvetSimulace svet) => vnitrni.Priprav(svet);
        public void Tik(SvetSimulace svet, Tick tick)
        {
            long z = Stopwatch.GetTimestamp();
            long b = GC.GetAllocatedBytesForCurrentThread();
            int e0 = svet.Udalosti.Cekajici;
            vnitrni.Tik(svet, tick);
            Ev += svet.Udalosti.Cekajici - e0;
            Bytes += GC.GetAllocatedBytesForCurrentThread() - b;
            Ticks += Stopwatch.GetTimestamp() - z;
        }
    }

    /// <summary>
    /// Reprezentativní vesnice: N obyvatel (test_bydlozere) s náhodnými potřebami, zdroje vody a rostliny kolem, plný řetěz systémů.
    /// Po zahřátí (600 tiků = 1 herní hodina) se obyvatelé střídají v pití, jídle, spánku, procházce a práci.
    /// </summary>
    static SvetSimulace ScenaVesnice(int n, out MericiObal cinnosti)
    {
        var s = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: Katalog);
        // Potřeby rostou rychle (za herní hodinu 20/30/15 bodů), aby se činnosti stále střídaly; s nulovým růstem by vesnice po prvním nasycení jen „pracovala“.
        s.Pridej(new PotrebySystem(new RustPotreb(20, 30, 15, 0)));
        s.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 10 }));
        cinnosti = new MericiObal(new CinnostiSystem(seed: 7));
        s.Pridej(cinnosti);
        s.Pridej(new ProstorSystem());

        var rng = new Random(1);
        double strana = Math.Sqrt(n) * 8;    // hustota vesnice: ve vyhledávacím okruhu 30 m je desítky obyvatel a jednotky zdrojů
        for (int i = 0; i < Math.Max(8, n / 4); i++)
        {
            PridatNpc(s, "test_zdroj_vody", rng.NextDouble() * strana, rng.NextDouble() * strana);
            PridatNpc(s, "test_rostlina", rng.NextDouble() * strana, rng.NextDouble() * strana);
        }
        for (int i = 0; i < n; i++)
        {
            var pot = new PotrebyKomponenta { Hlad = (float)(rng.NextDouble() * 70), Zizen = (float)(rng.NextDouble() * 70), Unava = (float)(rng.NextDouble() * 70) };
            PridatNpc(s, "test_bydlozere", rng.NextDouble() * strana, rng.NextDouble() * strana, pot);
        }
        for (int i = 0; i < 600; i++) s.Tik();
        return s;
    }

    static void VykonCinnosti()
    {
        T.Sekce("výkon CinnostiSystem (reprezentativní vesnice)");
        foreach (int n in new[] { 200, 1000 })
        {
            var s = ScenaVesnice(n, out var cin);

            // Důkaz, že scéna něco dělá: činnosti se střídají, část obyvatel se právě hýbe a nejsou všichni v jednom stavu.
            var pocty = new Dictionary<string, int>();
            int pohyb = 0;
            var poloha = s.Entity.Sklad<PolohaKomponenta>();
            var zamer = s.Entity.Sklad<ZamerKomponenta>();
            var druhy = new HashSet<string>();
            for (int d = 0; d < 400; d++)
            {
                s.Tik();
                foreach (var z in zamer.Data) druhy.Add(z.Cinnost ?? "");
            }
            foreach (var z in zamer.Data) pocty[z.Cinnost ?? ""] = pocty.GetValueOrDefault(z.Cinnost ?? "") + 1;
            Console.WriteLine($"    N={n}: činnosti právě: {string.Join(", ", pocty.OrderBy(p => p.Key).Select(p => p.Key + "=" + p.Value))}");
            T.Je(druhy.Count(c => c is "pit" or "jist" or "spat" or "zastupna_prace") == 4, $"N={n}: scéna používá pití, jídlo, spánek i práci, bylo: {string.Join(",", druhy)}");

            const int tiku = 1000;
            double nejCelkem = double.MaxValue, nejCin = double.MaxValue;
            long alok = 0;
            for (int rep = 0; rep < 3; rep++)
            {
                cin.Ticks = 0; cin.Bytes = 0; cin.Ev = 0;
                var polohaPred = poloha.Data.ToArray();
                GC.Collect(2, GCCollectionMode.Forced, true, true);
                long pred = GC.GetAllocatedBytesForCurrentThread();
                long t0 = Stopwatch.GetTimestamp();
                for (int i = 0; i < tiku; i++) s.Tik();
                double msCelkem = Stopwatch.GetElapsedTime(t0).TotalMilliseconds / tiku;
                alok = Math.Max(alok, GC.GetAllocatedBytesForCurrentThread() - pred);
                double msCin = cin.Ticks * 1000.0 / Stopwatch.Frequency / tiku;
                nejCelkem = Math.Min(nejCelkem, msCelkem);
                nejCin = Math.Min(nejCin, msCin);
                if (rep == 0)
                {
                    pohyb = 0;
                    for (int i = 0; i < Math.Min(polohaPred.Length, poloha.Data.Length); i++)
                        if (polohaPred[i].X != poloha.Data[i].X || polohaPred[i].Z != poloha.Data[i].Z) pohyb++;
                }
            }
            Console.WriteLine($"    N={n,5}: CinnostiSystem {nejCin:0.0000} ms/tik, celý tik {nejCelkem:0.0000} ms/tik, alokace {alok} B / 1000 tiků, hýbalo se {pohyb} z {poloha.Data.Length}; činnosti vydaly {cin.Ev / (double)tiku:0.0} událostí/tik, {cin.Bytes / (double)Math.Max(1, cin.Ev):0} B/událost");
            T.Je(pohyb > 0, $"N={n}: během měření se někdo hýbal ({pohyb})");
            T.Je(nejCin < (n == 200 ? 0.25 : 1.0), $"Cinnosti N={n} {nejCin:0.0000} ms < {(n == 200 ? "0,25" : "1")} ms");
            T.Je(nejCelkem < (n == 200 ? 0.8 : 2.5), $"celý tik N={n} {nejCelkem:0.0000} ms < {(n == 200 ? "0,8" : "2,5")} ms");
        }

        BezAlokaciBezUdalosti();
        long naUdalost = MericAlokaceUdalost();
        Console.WriteLine($"    alokace na jednu událost (odhad): ~{naUdalost} B");
    }

    /// <summary>Chůze k vzdálenému bodu (bez dokončení = bez události) nesmí v tiku alokovat vůbec – 0 B.</summary>
    static void BezAlokaciBezUdalosti()
    {
        var s = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: Katalog);
        var o1 = new MericiObal(new PotrebySystem(new RustPotreb())); var o2 = new MericiObal(new CinnostiSystem(seed: 1)); var o3 = new MericiObal(new ProstorSystem());
        s.Pridej(o1); s.Pridej(o2); s.Pridej(o3);
        for (int i = 0; i < 500; i++)
        {
            var id = PridatNpc(s, "test_bydlozere", i % 50 * 3, i / 50 * 3, new PotrebyKomponenta());
            NastavZamer(s, id, "prochazet");
            ref var ck = ref s.Entity.Vezmi<CinnostKomponenta>(id);
            ck.MaBodProchazky = true;
            ck.CilX = i % 50 * 3 + 5000;   // daleko: po dobu měření nikdo nedojde, takže žádná událost
            ck.CilZ = i / 50 * 3;
        }
        for (int i = 0; i < 400; i++) s.Tik();   // zahřátí (JIT, růst vyrovnávacích pamětí)
        o1.Bytes = o2.Bytes = o3.Bytes = 0;
        for (int i = 0; i < 200; i++) s.Tik();
        // Měří se vlastní systémy (potřeby + činnosti); alokace mřížky při přechodu buněk patří modulu prostoru.
        T.Je(o1.Bytes + o2.Bytes == 0, $"chůze 500 entit × 200 tiků: potřeby+činnosti alokují {o1.Bytes + o2.Bytes} B (musí být 0)");
        Console.WriteLine($"    chůze 500 entit × 200 tiků: činnosti {o2.Bytes} B, potřeby {o1.Bytes} B, prostor {o3.Bytes} B");
    }

    /// <summary>Alokace na jednu vydanou událost: entita je už u zdroje a pije (měří se jen CinnostiSystem po zahřátí).</summary>
    static long MericAlokaceUdalost()
    {
        var s = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: Katalog);
        s.Pridej(new PotrebySystem(new RustPotreb()));
        var cin = new MericiObal(new CinnostiSystem(seed: 1));
        s.Pridej(cin);
        s.Pridej(new ProstorSystem());
        var voda = PridatNpc(s, "test_zdroj_vody", 0, 0);
        var byd = PridatNpc(s, "test_bydlozere", 0.4, 0, new PotrebyKomponenta { Zizen = 95 });
        s.Tik();
        NastavZamer(s, byd, "pit", voda);
        for (int i = 0; i < 30; i++) s.Tik();
        cin.Bytes = 0;
        cin.Ev = 0;
        for (int i = 0; i < 80; i++) s.Tik();
        T.Je(cin.Ev > 0, $"během měření alokace vyšla alespoň jedna událost (bylo {cin.Ev})");
        return cin.Bytes / cin.Ev;
    }
}