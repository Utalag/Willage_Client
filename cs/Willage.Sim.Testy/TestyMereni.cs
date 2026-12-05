using System.Diagnostics;
using Willage.Sim.Jadro;
using Willage.Sim.Systemy;

namespace Willage.Sim.Testy;

/// <summary>Testy měřiče času tiku, světa simulace, akumulátoru a výkonu prázdného tiku.</summary>
public static class TestyMereni
{
    public static void Spust()
    {
        Merici();
        Svet();
        Akumulator();
    }

    static void Merici()
    {
        T.Sekce("měřič: statistika na známých datech");
        var m0 = new MericiCasuTiku();
        T.Je(m0.Souhrn().Pocet == 0 && m0.Souhrn().MaxMs == 0, "prázdný měřič: nuly");
        T.Blizko(m0.PrahMs, 4.0, 0, "výchozí práh 4 ms");

        var m = new MericiCasuTiku();
        foreach (var v in new[] { 1.0, 2.0, 3.0, 4.0, 10.0 }) m.Zapis(v);
        var s = m.Souhrn();
        T.Je(s.Pocet == 5, "pět vzorků");
        T.Blizko(s.PrumerMs, 4.0, 1e-12, "průměr 4");
        T.Blizko(s.MedianMs, 3.0, 1e-12, "medián lichého počtu = 3");
        T.Blizko(s.MaxMs, 10.0, 1e-12, "maximum 10");
        T.Blizko(s.P95Ms, 10.0, 1e-12, "p95 z pěti = největší");
        T.Blizko(s.PodilNadPrahem, 0.2, 1e-12, "nad 4 ms jen 10 → 20 % (4,0 není nad prahem)");

        var me = new MericiCasuTiku(prahMs: 2.5);
        foreach (var v in new[] { 4.0, 1.0, 3.0, 2.0 }) me.Zapis(v);   // neseřazeno
        var se = me.Souhrn();
        T.Blizko(se.MedianMs, 2.5, 1e-12, "medián sudého počtu = průměr prostředních");
        T.Blizko(se.PodilNadPrahem, 0.5, 1e-12, "práh 2,5 ms: 3 a 4 jsou nad → 50 %");

        var m100 = new MericiCasuTiku();
        for (int i = 1; i <= 100; i++) m100.Zapis(i);
        T.Blizko(m100.Souhrn().P95Ms, 95.0, 1e-12, "p95 ze 100 vzorků 1..100 = 95");
        T.Blizko(m100.Souhrn().MedianMs, 50.5, 1e-12, "medián 1..100 = 50,5");

        m100.Vymaz();
        T.Je(m100.Pocet == 0 && m100.Souhrn().Pocet == 0, "vymazání");
        T.Vyhodi<ArgumentOutOfRangeException>(() => new MericiCasuTiku(0), "práh 0");
        T.Vyhodi<ArgumentOutOfRangeException>(() => m.Zapis(-1), "záporný vzorek");
        T.Vyhodi<ArgumentOutOfRangeException>(() => m.Zapis(double.NaN), "vzorek NaN");

        T.Sekce("měřič: skutečné měření");
        var mr = new MericiCasuTiku();
        long z = MericiCasuTiku.Zacni();
        double ms = mr.Skonci(z);
        T.Je(ms >= 0 && mr.Pocet == 1, "Zacni/Skonci zapíše jeden vzorek");
    }

    static void Svet()
    {
        T.Sekce("svět: tik, systémy, měření");
        var svet = new SvetSimulace();
        T.Je(svet.Systemy.Count == 0 && svet.Merici.Pocet == 0, "nový svět je prázdný");
        var zaznam = new List<string>();
        svet.Pridej(new ZaznamSystem("A", zaznam));
        svet.Pridej(new ZaznamSystem("B", zaznam));
        var t = svet.Tik();
        svet.Tik();
        T.Je(zaznam.SequenceEqual(new[] { "A1", "B1", "A2", "B2" }), "systémy v pořadí registrace, s pořadím tiku: " + string.Join(",", zaznam));
        T.Je(t.Poradi == 1 && svet.Hodiny.Poradi == 2, "Tik vrací tik a posouvá hodiny");
        T.Je(svet.Merici.Pocet == 2, "každý tik se změří");
        T.Vyhodi<ArgumentNullException>(() => svet.Pridej(null!), "systém null");

        T.Sekce("svět: měření zachytí pomalý systém");
        var pomaly = new SvetSimulace();
        pomaly.Pridej(new CekaciSystem(2.0));
        for (int i = 0; i < 20; i++) pomaly.Tik();
        var sp = pomaly.Merici.Souhrn();
        T.Je(sp.Pocet == 20, "20 vzorků");
        T.Je(sp.PrumerMs >= 2.0 && sp.MedianMs >= 2.0 && sp.MaxMs >= 2.0, "systém čekající ≥ 2 ms se změří na ≥ 2 ms: " + sp);

        T.Sekce("svět: vlastní konfigurace a měřič");
        var merici = new MericiCasuTiku(1.0);
        var vlastni = new SvetSimulace(KonfiguraceHodin.ZDelkyDneVMinutach(48, 20), merici);
        T.Je(ReferenceEquals(vlastni.Merici, merici), "použije předaný měřič");
        T.Blizko(vlastni.Tik().HerniKrok, 1.5, 1e-12, "den 48 min, 20 Hz: herní krok 1,5 s");

        T.Sekce("výkon: prázdný tik (měřeno, jen volný strop)");
        var prazdny = new SvetSimulace();
        for (int i = 0; i < 1000; i++) prazdny.Tik();   // zahřátí JIT
        prazdny.Merici.Vymaz();
        const int N = 100_000;
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < N; i++) prazdny.Tik();
        sw.Stop();
        var sv = prazdny.Merici.Souhrn();
        Console.WriteLine($"    prázdný svět, {sv}");
        Console.WriteLine($"    celkem {sw.Elapsed.TotalMilliseconds:0.0} ms za {N} tiků = {sw.Elapsed.TotalMilliseconds * 1000.0 / N:0.000} µs na tik včetně měření");
        T.Je(sv.Pocet == N, "100 000 vzorků");
        T.Je(sv.PrumerMs < 0.5, "průměr prázdného tiku hluboko pod 4 ms (volný strop 0,5 ms)");
        T.Je(sv.PodilNadPrahem < 0.001, "méně než 0,1 % tiků nad 4 ms");
    }

    static void Akumulator()
    {
        T.Sekce("akumulátor: reálný čas → tiky");
        var a = new AkumulatorTiku(10);
        T.Je(a.Pridej(0.05) == 0, "0,05 s při 10 Hz: zatím žádný tik");
        T.Je(a.Pridej(0.05) == 1, "dalších 0,05 s: jeden tik (zbytek se přenáší)");
        T.Je(a.Pridej(0.25) == 2, "0,25 s: dva tiky");
        T.Je(a.Pridej(0.05) == 1, "zbytek 0,05 + 0,05 = jeden tik (bez chyby zaokrouhlení)");
        T.Je(a.Pridej(0) == 0, "nulový čas: nic");
        T.Blizko(a.ZbyvaDoTiku, 0.1, 1e-9, "po vyčerpání zbývá celý krok");

        T.Sekce("akumulátor: limit proti spirále zpoždění");
        var l = new AkumulatorTiku(10, maxTikuNaVolani: 5);
        T.Je(l.Pridej(10.0) == 5, "10 s při limitu 5 → 5 tiků");
        T.Je(l.Pridej(0) == 0, "zpoždění nad limit se zahodilo");
        var bezLimitu = new AkumulatorTiku(10, maxTikuNaVolani: 5);
        T.Je(bezLimitu.Pridej(0.5) == 5, "přesně limit");

        T.Sekce("akumulátor: 60 Hz hostitel a 10 Hz tik dávají stejný počet tiků");
        var h = new AkumulatorTiku(10);
        int soucet = 0;
        for (int i = 0; i < 600; i++) soucet += h.Pridej(1.0 / 60.0);   // 10 reálných sekund po snímcích 60 fps
        T.Je(soucet == 100, $"600 snímků po 1/60 s = 100 tiků při 10 Hz (je {soucet})");
        h.Vynuluj();
        T.Je(h.Pridej(0.09) == 0, "Vynuluj zahodí zbytek");

        T.Sekce("akumulátor: validace");
        T.Vyhodi<ArgumentOutOfRangeException>(() => new AkumulatorTiku(0), "frekvence 0");
        T.Vyhodi<ArgumentOutOfRangeException>(() => new AkumulatorTiku(10, 0), "limit 0");
        T.Vyhodi<ArgumentOutOfRangeException>(() => new AkumulatorTiku(10).Pridej(-0.1), "záporný čas");
        T.Vyhodi<ArgumentOutOfRangeException>(() => new AkumulatorTiku(10).Pridej(double.NaN), "čas NaN");
    }

    sealed class ZaznamSystem(string id, List<string> zaznam) : ISystem
    {
        public string Id { get; } = id;
        public void Tik(SvetSimulace svet, Tick tick) => zaznam.Add(Id + tick.Poradi);
    }

    /// <summary>Systém, který aktivně čeká aspoň zadanou dobu (ms), aby měření mělo zaručenou dolní mez.</summary>
    sealed class CekaciSystem(double ms) : ISystem
    {
        public string Id => "ceka";
        public void Tik(SvetSimulace svet, Tick tick)
        {
            long z = Stopwatch.GetTimestamp();
            while (Stopwatch.GetElapsedTime(z).TotalMilliseconds < ms) { }
        }
    }
}
