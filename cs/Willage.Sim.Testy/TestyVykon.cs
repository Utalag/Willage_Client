using System.Diagnostics;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Systemy;
using Willage.Sim.Udalosti;

namespace Willage.Sim.Testy;

/// <summary>Měření času tiku s N entitami (systém potřeb) a režie registru. Tvrdí se jen volný strop, čísla se vypisují.</summary>
public static class TestyVykon
{
    public static void Spust()
    {
        T.Sekce("výkon: PotrebySystem nad N entitami (ms na tik, Release)");
        foreach (int n in new[] { 100, 200, 1000, 5000 })
        {
            var svet = NaplnSvet(n);
            for (int i = 0; i < 200; i++) svet.Tik();   // zahřátí
            svet.Merici.Vymaz();
            int tiku = n <= 1000 ? 5000 : 1000;
            for (int i = 0; i < tiku; i++)
            {
                // část událostí: každý tik jedno uspokojení potřeby (zátěž sběrnice)
                svet.Udalosti.Vydej(new UdalostPotrebaUspokojena(default, svet.Entity.Zive[i % n], DruhPotreby.Hlad, 1f));
                svet.Tik();
            }
            var s = svet.Merici.Souhrn();
            Console.WriteLine($"    N = {n,5}: {s}");
            T.Je(s.Pocet == tiku, $"N={n}: změřeno {tiku} tiků");
            if (n == 200) T.Je(s.PrumerMs < 1.0, $"N=200: průměr {s.PrumerMs:0.0000} ms pod volným stropem 1 ms (cíl PROP je 2–4 ms za celou scénu)");
            if (n == 1000) T.Je(s.PrumerMs < 4.0, $"N=1000: průměr {s.PrumerMs:0.0000} ms pod 4 ms");
        }

        T.Sekce("výkon: založení a zrušení 10 000 entit s komponentami");
        var r = new RegistrEntit();
        var sw = Stopwatch.StartNew();
        var ids = new EntitaId[10_000];
        for (int i = 0; i < ids.Length; i++)
            ids[i] = r.ZalozRucne(IdentitaKomponenta.Vytvor("x"), new PotrebyKomponenta { Hlad = i % 100 }, PovahaKomponenta.Vytvor("klidná"));
        double zalozeni = sw.Elapsed.TotalMilliseconds;
        T.Je(r.Pocet == 10_000 && r.Sklad<PotrebyKomponenta>().Pocet == 10_000, "10 000 entit s komponentami");
        sw.Restart();
        double soucet = 0;
        for (int k = 0; k < 100; k++) for (int i = 0; i < ids.Length; i++) soucet += r.Vezmi<PotrebyKomponenta>(ids[i]).Hlad;
        double cteni = sw.Elapsed.TotalMilliseconds;
        sw.Restart();
        for (int i = 0; i < ids.Length; i += 2) r.Zrus(ids[i]);
        for (int i = 1; i < ids.Length; i += 2) r.Zrus(ids[i]);
        double zruseni = sw.Elapsed.TotalMilliseconds;
        Console.WriteLine($"    založení 10 000 entit × 3 komponenty {zalozeni:0.0} ms; 1 000 000 čtení Vezmi {cteni:0.0} ms; zrušení 10 000 entit {zruseni:0.0} ms");
        T.Je(r.Pocet == 0 && r.Sklad<PotrebyKomponenta>().Pocet == 0 && r.Sklad<IdentitaKomponenta>().Pocet == 0 && soucet > 0, "po zrušení jsou registr i sklady prázdné");
    }

    static SvetSimulace NaplnSvet(int n)
    {
        var svet = new SvetSimulace();
        svet.Pridej(new PotrebySystem(new RustPotreb(Hlad: 4, Zizen: 6, Unava: 3, Stres: 1)));
        for (int i = 0; i < n; i++)
            svet.Entity.ZalozRucne(IdentitaKomponenta.Vytvor(i % 3 == 0 ? "vlk_obecny" : "jelen_evropsky"),
                new PotrebyKomponenta { Hlad = i % 50 }, PovahaKomponenta.Vytvor("plašší"));
        return svet;
    }
}
