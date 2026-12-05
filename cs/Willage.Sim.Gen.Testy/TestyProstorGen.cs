using System.Diagnostics;
using Willage.Gen.Api;
using Willage.Sim.Entity;
using Willage.Sim.Gen;
using Willage.Sim.Jadro;
using Willage.Sim.Prostor;
using Willage.Sim.Systemy;

namespace Willage.Sim.Gen.Testy;

/// <summary>Výkon mezipaměti terénu a mřížky nad opravdovým generátorem (PROP sim-prostor, řádek Sim.Gen.Testy).</summary>
public static class TestyProstorGen
{
    public static void Spust()
    {
        T.Sekce("výkon prostoru nad opravdovým generátorem (přeskočí, pokud chybí data)");
        GeneratorSveta gen;
        try { gen = GeneratorSveta.Otevri(AppContext.BaseDirectory); }
        catch (DirectoryNotFoundException ex)
        {
            Console.WriteLine("    PŘESKOČENO: " + ex.Message);
            return;
        }

        gen.Sluzba.Generuj();
        var zdroj = new TerenZGeneratoru(gen.Dotazy);
        var cache = new CacheTerenu(zdroj, 8);

        var sw = Stopwatch.StartNew();
        int nove = cache.Predehrej(1792, 1792, 1792 + 450, 1792 + 450);
        sw.Stop();
        double ms = sw.Elapsed.TotalMilliseconds;
        double usNaUzel = nove > 0 ? sw.Elapsed.TotalMicroseconds / nove : 0;
        Console.WriteLine($"    studené Predehrej 450×450: {ms:0.0} ms, {nove} uzlů, {usNaUzel:0.0} µs/uzel, dotazů na generátor {cache.PocetDotazuNaZdroj}");

        long dotazyPoPredehre = cache.PocetDotazuNaZdroj;
        var rng = new Random(99);
        double maxOdch = 0, sumOdch = 0;
        for (int i = 0; i < 200; i++)
        {
            double x = rng.NextDouble() * 400 + 1800;
            double z = rng.NextDouble() * 400 + 1800;
            double primy = zdroj.Bod(x, z).VyskaM;
            double aprox = cache.Bod(x, z).VyskaM;
            double od = Math.Abs(primy - aprox);
            maxOdch = Math.Max(maxOdch, od);
            sumOdch += od;
        }
        Console.WriteLine($"    odchylka bilineární výšky (200 bodů): průměr {sumOdch / 200:0.0000} m, max {maxOdch:0.0000} m");

        foreach (int n in new[] { 200, 1000 })
        {
            var svet = NaplnSvet(n, cache, 1792, 1792);
            for (int i = 0; i < 50; i++) svet.Tik();
            sw.Restart();
            const int tiku = 500;
            for (int i = 0; i < tiku; i++) svet.Tik();
            sw.Stop();
            double msTik = sw.Elapsed.TotalMilliseconds / tiku;
            Console.WriteLine($"    tik N = {n,5}: {msTik:0.0000} ms/tik, dotazů na generátor celkem {cache.PocetDotazuNaZdroj}");
            T.Je(cache.PocetDotazuNaZdroj <= cache.PocetUzlu + 50, $"N={n}: dotazů na generátor ≤ počet uzlů (+ líné dočtení)");
        }

        long poTicich = cache.PocetDotazuNaZdroj;
        for (int i = 0; i < 100; i++) _ = cache.Bod(1900, 1900);
        T.Je(cache.PocetDotazuNaZdroj == poTicich, "teplých tiků neroste počet dotazů na generátor v předehřáté oblasti");
        T.Je(cache.PocetDotazuNaZdroj == dotazyPoPredehre || cache.PocetDotazuNaZdroj <= cache.PocetUzlu + 50,
            "počet dotazů na generátor nezávisí na počtu tiků");
    }

    static SvetSimulace NaplnSvet(int n, CacheTerenu cache, double x0, double z0)
    {
        var svet = new SvetSimulace(new KonfiguraceHodin(), teren: cache);
        svet.Pridej(new PohybGenSystem(x0, z0));
        svet.Pridej(new ProstorSystem());
        svet.Pridej(new VyhledavaniGenSystem());
        for (int i = 0; i < n; i++)
        {
            var id = svet.Entity.Zaloz();
            double x = x0 + (i % 40) * 10 + (i * 0.11 % 5);
            double z = z0 + (i / 40) * 10 + (i * 0.19 % 5);
            svet.Entity.Pridej(id, new PolohaKomponenta(x, z));
        }
        return svet;
    }

    sealed class PohybGenSystem(double x0, double z0) : ISystem
    {
        public string Id => "test_pohyb_gen";

        public void Tik(SvetSimulace svet, Tick tick)
        {
            var data = svet.Entity.Sklad<PolohaKomponenta>().Data;
            double krok = 0.4 + tick.Poradi * 0.002;
            for (int i = 0; i < data.Length; i++)
            {
                ref var p = ref data[i];
                p.X += krok;
                p.Z += krok * 0.75;
                if (p.X > x0 + 440) p.X -= 432;
                if (p.Z > z0 + 440) p.Z -= 432;
            }
        }
    }

    sealed class VyhledavaniGenSystem : ISystem
    {
        public string Id => "test_vyhledavani_gen";
        readonly List<EntitaId> _list = new();

        public void Tik(SvetSimulace svet, Tick tick)
        {
            var data = svet.Entity.Sklad<PolohaKomponenta>().Data;
            for (int i = 0; i < data.Length; i++)
                svet.Mrizka.Vyhledej(data[i].X, data[i].Z, 30, _list);
        }
    }
}