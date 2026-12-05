using System.Diagnostics;
using System.Reflection;
using Willage.Sim.Entity;
using Willage.Sim.Jadro;
using Willage.Sim.Prostor;
using Willage.Sim.Systemy;

namespace Willage.Sim.Testy;

/// <summary>Testy polohy, mezipaměti terénu, mřížky entit a systému prostoru (PROP sim-prostor).</summary>
public static class TestyProstor
{
    public static void Spust()
    {
        MrizkaBunka();
        MrizkaIndex();
        MrizkaDotaz();
        MrizkaDeterminismus();
        MrizkaNeplatne();
        CacheSpravnost();
        CachePocetDotazu();
        CachePredehrej();
        SvetPredehrej();
        CacheVelikost();
        SystemProstor();
        SvetMrizka();
        Zavislosti();
        Vykon();
    }

    static void MrizkaBunka()
    {
        T.Sekce("mřížka: buňka");
        var m8 = new MrizkaEntit(8);
        T.Je(m8.BunkaV(0, 0) == new BunkaMrizky(0, 0), "nula");
        T.Je(m8.BunkaV(7.9, 7.9) == new BunkaMrizky(0, 0), "uvnitř buňky");
        T.Je(m8.BunkaV(8, 0) == new BunkaMrizky(1, 0), "hranice patří vyšší buňce");
        T.Je(m8.BunkaV(-0.1, -0.1) == new BunkaMrizky(-1, -1), "záporné");
        T.Je(m8.BunkaV(-8, -8) == new BunkaMrizky(-1, -1), "záporná hranice");
        foreach (double v in new[] { 8.0, 16.0, 32.0 })
            T.Je(new MrizkaEntit(v).VelikostBunkyM == v, $"velikost {v} OK");
        foreach (double v in new[] { 0.0, 24.0, 100.0, 128.0 })
            T.Vyhodi<ArgumentOutOfRangeException>(() => new MrizkaEntit(v), $"zakázaná velikost {v}");
        T.Vyhodi<ArgumentOutOfRangeException>(() => new MrizkaEntit(double.NaN), "NaN velikost");
    }

    static void MrizkaIndex()
    {
        T.Sekce("mřížka: index");
        var m = new MrizkaEntit(8);
        var a = new EntitaId(1);
        var b = new EntitaId(2);
        m.Aktualizuj(a, 1, 2);
        T.Je(m.Ma(a) && m.Pocet == 1 && m.PocetBunek == 1, "přidání");
        m.Aktualizuj(a, 3, 4);
        T.Je(m.Ma(a) && m.Pocet == 1 && m.PocetBunek == 1, "přesun v buňce");
        m.Aktualizuj(b, 20, 2);
        T.Je(m.Pocet == 2 && m.PocetBunek == 2, "druhá buňka");
        m.Aktualizuj(a, 21, 2);
        T.Je(m.Ma(a) && m.PocetBunek == 1, "přesun do jiné buňky");
        T.Je(m.Odeber(b) && !m.Ma(b) && m.Pocet == 1, "Odeber");
        T.Je(!m.Odeber(b), "druhé Odeber → false");
        m.Aktualizuj(b, 100, 0);
        int odstr = m.Odstran(id => id == a);
        T.Je(odstr == 1 && !m.Ma(a) && m.Ma(b), "Odstran s predikátem");
    }

    static void MrizkaDotaz()
    {
        T.Sekce("mřížka: dotaz");
        foreach (double vel in new[] { 8.0, 16.0, 32.0 })
            BruteForceMrizka(vel, useNegative: vel == 8);
        BruteForceMrizka(8, useNegative: true, seedOffset: 7);
        var m = new MrizkaEntit(8);
        var list = new List<EntitaId>();
        T.Je(m.Vyhledej(0, 0, 5, list) == 0, "prázdná mřížka");
        var e = new EntitaId(5);
        m.Aktualizuj(e, 10, 10);
        var exc = new EntitaId(6);
        m.Aktualizuj(exc, 30, 30);
        m.Vyhledej(10, 10, 30, list, exc);
        T.Je(!list.Contains(exc) && list.Contains(e), "vynech");
        m.Vyhledej(10, 10, 0, list);
        T.Je(list.Count == 1 && list[0] == e, "poloměr 0 jen na místě");
        m.Aktualizuj(new EntitaId(7), 10.5, 10);
        m.Vyhledej(10.5, 10, 0, list);
        T.Je(list.Count == 1, "poloměr 0 přesná shoda");
        m.Aktualizuj(new EntitaId(8), 11, 10);
        m.Vyhledej(10, 10, 1, list);
        T.Je(list.Contains(new EntitaId(8)), "hranice poloměru včetně");
    }

    static void BruteForceMrizka(double vel, bool useNegative, int seedOffset = 0)
    {
        var m = new MrizkaEntit(vel);
        var rng = new Random(42 + seedOffset);
        var ids = new EntitaId[500];
        var px = new double[500];
        var pz = new double[500];
        double rozsah = useNegative ? 400 : 800;
        double posun = useNegative ? -200 : 0;
        for (int i = 0; i < 500; i++)
        {
            ids[i] = new EntitaId(i + 1);
            px[i] = rng.NextDouble() * rozsah + posun;
            pz[i] = rng.NextDouble() * rozsah + posun;
            m.Aktualizuj(ids[i], px[i], pz[i]);
        }
        var list = new List<EntitaId>();
        var ocek = new List<EntitaId>();
        for (int q = 0; q < 200; q++)
        {
            double x = rng.NextDouble() * rozsah + posun;
            double z = rng.NextDouble() * rozsah + posun;
            double r = rng.NextDouble() * 50 + 1;
            m.Vyhledej(x, z, r, list);
            ocek.Clear();
            double r2 = r * r;
            int minIx = (int)Math.Floor((x - r) / vel);
            int maxIx = (int)Math.Floor((x + r) / vel);
            int minIz = (int)Math.Floor((z - r) / vel);
            int maxIz = (int)Math.Floor((z + r) / vel);
            for (int ix = minIx; ix <= maxIx; ix++)
                for (int iz = minIz; iz <= maxIz; iz++)
                    for (int i = 0; i < 500; i++)
                    {
                        if ((int)Math.Floor(px[i] / vel) != ix || (int)Math.Floor(pz[i] / vel) != iz) continue;
                        if (VzdalenostCtverec(x, z, px[i], pz[i]) <= r2) ocek.Add(ids[i]);
                    }
            T.Je(list.Count == ocek.Count, $"brute [{vel}] dotaz {q}: počet");
            for (int i = 0; i < list.Count; i++)
                T.Je(list[i] == ocek[i], $"brute [{vel}] dotaz {q}: pořadí {i}");
        }
    }

    static void MrizkaDeterminismus()
    {
        T.Sekce("mřížka: determinismus");
        var listA = new List<EntitaId>();
        var listB = new List<EntitaId>();
        void Beh(List<EntitaId> vysledek)
        {
            var m = new MrizkaEntit(8);
            for (int i = 1; i <= 20; i++) m.Aktualizuj(new EntitaId(i), i * 3, i * 2);
            m.Aktualizuj(new EntitaId(3), 50, 50);
            m.Odeber(new EntitaId(7));
            m.Vyhledej(25, 25, 40, vysledek);
        }
        Beh(listA);
        Beh(listB);
        T.Je(listA.Count == listB.Count, "stejný počet");
        for (int i = 0; i < listA.Count; i++) T.Je(listA[i] == listB[i], $"pořadí {i}");
    }

    static void MrizkaNeplatne()
    {
        T.Sekce("klíče buněk a uzlů: hash se nesráží (regrese: výchozí hash long = ix ^ iz zpomalil slovníky o řády)");
        var hashe = new HashSet<int>();
        for (int ix = -50; ix < 50; ix++)
            for (int iz = -50; iz < 50; iz++)
                hashe.Add(PorovnavacKlicu.Instance.GetHashCode(PorovnavacKlicu.Klic(ix, iz)));
        T.Je(hashe.Count > 9_900, $"10 000 sousedních klíčů dá {hashe.Count} různých hashů (aspoň 9 900)");
        T.Je(PorovnavacKlicu.Klic(-1, -1) != PorovnavacKlicu.Klic(0, -1) && PorovnavacKlicu.Klic(1, 2) != PorovnavacKlicu.Klic(2, 1), "klíč je jednoznačný pro záporné indexy i záměnu os");

        T.Sekce("mřížka: neplatné vstupy");
        var m = new MrizkaEntit(8);
        T.Vyhodi<ArgumentException>(() => m.Aktualizuj(default, 0, 0), "neplatné id");
        T.Vyhodi<ArgumentOutOfRangeException>(() => m.Aktualizuj(new EntitaId(1), double.NaN, 0), "NaN");
        T.Vyhodi<ArgumentOutOfRangeException>(() => m.Aktualizuj(new EntitaId(1), 0, double.PositiveInfinity), "∞");
        T.Vyhodi<ArgumentOutOfRangeException>(() => m.Vyhledej(0, 0, -1, new List<EntitaId>()), "záporný poloměr");
        T.Vyhodi<ArgumentOutOfRangeException>(() => m.Vyhledej(0, 0, double.NaN, new List<EntitaId>()), "NaN poloměr");
    }

    static void CacheSpravnost()
    {
        T.Sekce("cache: správnost");
        var zdroj = new FunkcniTeren((x, z) => new BodPovrchu(x * 2 + z, (byte)(Math.Abs((int)x) % 7 + 1), z < -10));
        var cache = new CacheTerenu(zdroj, 8);
        T.Blizko(cache.Bod(0, 0).VyskaM, 0, 0, "uzel 0,0");
        T.Blizko(cache.Bod(8, 0).VyskaM, 16, 0, "uzel 8,0");
        var linearni = new FunkcniTeren((x, z) => new BodPovrchu(0.3 * x - 0.7 * z + 5, 4, false));
        var cacheL = new CacheTerenu(linearni, 8);
        var rng = new Random(17);
        for (int i = 0; i < 50; i++)
        {
            double x = rng.NextDouble() * 200 - 100;
            double z = rng.NextDouble() * 200 - 100;
            T.Blizko(cacheL.Bod(x, z).VyskaM, linearni.Bod(x, z).VyskaM, 1e-9, $"lineární [{i}]");
        }
        T.Je(cache.Bod(3, 5).Material == zdroj.Bod(0, 0).Material || cache.Bod(3, 5).Material == zdroj.Bod(8, 0).Material,
            "materiál z některého uzlu");
    }

    static void CachePocetDotazu()
    {
        T.Sekce("cache: počet dotazů");
        long volani = 0;
        var zdroj = new FunkcniTeren((x, z) => { volani++; return new BodPovrchu(x + z, 1, false); });
        var cache = new CacheTerenu(zdroj, 8);
        long pred = volani;
        for (int i = 0; i < 100; i++) _ = cache.Bod(3.1, 4.2);
        T.Je(volani - pred <= 4, "N dotazů v buňce → nejvýš 4 volání zdroje");
        T.Je(cache.PocetDotazuNaZdroj == cache.PocetUzlu, "PocetDotazuNaZdroj = PocetUzlu");
        long pred2 = volani;
        _ = cache.Bod(3.2, 4.3);
        T.Je(volani == pred2, "opakování nic nového");
        cache.Vymaz();
        T.Je(cache.PocetUzlu == 0, "Vymaz vynuluje uzly");
        pred = volani;
        _ = cache.Bod(10, 10);
        T.Je(volani > pred, "po Vymaz znovu čte zdroj");
    }

    static void CachePredehrej()
    {
        T.Sekce("cache: Predehrej");
        long volani = 0;
        var zdroj = new FunkcniTeren((x, z) => { volani++; return new BodPovrchu(0, 1, false); });
        var cache = new CacheTerenu(zdroj, 8);
        int minIx = (int)Math.Floor(0 / 8.0);
        int maxIx = (int)Math.Floor(16 / 8.0) + 1;
        int ocek = (maxIx - minIx + 1) * (maxIx - minIx + 1);
        int nove = cache.Predehrej(0, 0, 16, 16);
        T.Je(nove == ocek, $"načteno {ocek} uzlů pro 0–16 m");
        T.Je(cache.Predehrej(0, 0, 16, 16) == 0, "druhé volání vrátí 0");
    }

    static void SvetPredehrej()
    {
        T.Sekce("svět: jednorázové předehřátí terénu při načtení scény (t1269u)");
        long volani = 0;
        var zdroj = new FunkcniTeren((x, z) => { volani++; return new BodPovrchu(0, 1, false); });
        var cache = new CacheTerenu(zdroj, 8);
        var svet = new SvetSimulace(new KonfiguraceHodin(), teren: cache);
        T.Je(svet.PredehrejTerenKolemEntit(10) == 0 && volani == 0, "prázdný svět: nic se nenačte");
        var a = svet.Entity.Zaloz();
        var b = svet.Entity.Zaloz();
        svet.Entity.Pridej(a, new PolohaKomponenta(20, 20));
        svet.Entity.Pridej(b, new PolohaKomponenta(60, 44));
        int nove = svet.PredehrejTerenKolemEntit(8);
        // obdélník 12–68 × 12–52 → ix 1..9, iz 1..7 včetně okrajových uzlů
        T.Je(nove == 9 * 7 && cache.PocetUzlu == nove, $"načteno {9 * 7} uzlů kolem entit (bylo {nove})");
        long pred = volani;
        T.Je(svet.PredehrejTerenKolemEntit(8) == 0 && volani == pred, "opakování nic nenačte");
        svet.Pridej(new ProstorSystem());
        for (int i = 0; i < 50; i++) svet.Tik();
        T.Je(volani == pred, "tiky v předehřáté oblasti nečtou zdroj");
        T.Je(svet.PredehrejTeren(0, 0, 8, 8) > 0, "ruční obdélník dočte chybějící uzly");
        T.Vyhodi<ArgumentOutOfRangeException>(() => svet.PredehrejTerenKolemEntit(-1), "záporný okraj");
        T.Vyhodi<ArgumentOutOfRangeException>(() => svet.PredehrejTerenKolemEntit(double.NaN), "NaN okraj");
        var bezCache = new SvetSimulace();
        bezCache.Entity.Pridej(bezCache.Entity.Zaloz(), new PolohaKomponenta(5, 5));
        T.Je(bezCache.PredehrejTeren(0, 0, 100, 100) == 0 && bezCache.PredehrejTerenKolemEntit(10) == 0, "terén bez cache: vrací 0");
    }

    static void CacheVelikost()
    {
        T.Sekce("cache: nezávislost na velikosti");
        foreach (double v in new[] { 8.0, 16.0, 32.0 })
            T.Je(new CacheTerenu(new JednoduchyTeren(), v).VelikostBunkyM == v, $"velikost {v}");
        T.Vyhodi<ArgumentOutOfRangeException>(() => new CacheTerenu(new JednoduchyTeren(), 24), "24 m");
        T.Vyhodi<ArgumentNullException>(() => new CacheTerenu(null!), "null zdroj");
        var c = new CacheTerenu(new JednoduchyTeren());
        T.Vyhodi<ArgumentOutOfRangeException>(() => c.Bod(double.NaN, 0), "NaN");
        T.Vyhodi<ArgumentOutOfRangeException>(() => c.Bod(0, double.PositiveInfinity), "∞");
        T.Vyhodi<ArgumentOutOfRangeException>(() => c.Bod(2e12, 0), "mimo ±1e12");
    }

    static void SystemProstor()
    {
        T.Sekce("systém prostoru");
        var teren = new FunkcniTeren((x, z) => new BodPovrchu(x + z, 1, false));
        var svet = new SvetSimulace(new KonfiguraceHodin(), teren: teren);
        svet.Pridej(new ProstorSystem());
        var id = svet.Entity.Zaloz();
        svet.Entity.Pridej(id, new PolohaKomponenta(10, 20));
        svet.Tik();
        T.Blizko(svet.Entity.Vezmi<PolohaKomponenta>(id).VyskaM, 30, 1e-9, "VyskaM dopočtena");
        T.Je(svet.Mrizka.Ma(id), "entita v mřížce");
        svet.Entity.Zrus(id);
        svet.Tik();
        T.Je(!svet.Mrizka.Ma(id), "po Zrus zmizí z mřížky");
        var id2 = svet.Entity.Zaloz();
        svet.Entity.Pridej(id2, new PolohaKomponenta(1, 1));
        svet.Tik();
        T.Je(svet.Mrizka.Ma(id2), "druhá entita");
        svet.Entity.Odeber<PolohaKomponenta>(id2);
        svet.Tik();
        T.Je(!svet.Mrizka.Ma(id2), "po Odeber polohy zmizí");
        var id3 = svet.Entity.Zaloz();
        svet.Entity.Pridej(id3, new PolohaKomponenta(5, 5));
        svet.Tik();
        ref var pol = ref svet.Entity.Vezmi<PolohaKomponenta>(id3);
        pol.X = 100;
        pol.Z = 5;
        svet.Tik();
        var list = new List<EntitaId>();
        svet.Mrizka.Vyhledej(100, 5, 0, list);
        T.Je(list.Count == 1 && list[0] == id3, "změna polohy přemístí");
    }

    static void SvetMrizka()
    {
        T.Sekce("svět: Mrizka");
        T.Je(new SvetSimulace().Mrizka.VelikostBunkyM == 8, "výchozí 8 m");
        T.Je(new SvetSimulace(new KonfiguraceHodin(), velikostBunkyM: 16).Mrizka.VelikostBunkyM == 16, "parametr 16 m");
        var svet = new SvetSimulace(new KonfiguraceHodin(), merici: null, teren: null);
        T.Je(svet.Mrizka.VelikostBunkyM == 8, "stávající volání s terénem");
    }

    static void Zavislosti()
    {
        T.Sekce("závislosti: Willage.Sim bez Willage.Gen*");
        var refs = typeof(SvetSimulace).Assembly.GetReferencedAssemblies();
        T.Je(!refs.Any(a => a.Name?.StartsWith("Willage.Gen", StringComparison.Ordinal) == true), "bez Willage.Gen*");
    }

    static void Vykon()
    {
        T.Sekce("výkon: studené naplnění cache 450×450 m");
        long volani = 0;
        var zdroj = new FunkcniTeren((x, z) => { volani++; return new BodPovrchu(x * 0.01 + z * 0.02, 1, false); });
        var cache = new CacheTerenu(zdroj, 8);
        var sw = Stopwatch.StartNew();
        int nove = cache.Predehrej(0, 0, 450, 450);
        sw.Stop();
        double ms = sw.Elapsed.TotalMilliseconds;
        double uzlyZaS = nove / (ms / 1000.0);
        Console.WriteLine($"    Predehrej 450×450: {ms:0.0} ms, {nove} uzlů, {uzlyZaS:0} uzlů/s, dotazů na zdroj {cache.PocetDotazuNaZdroj}");

        T.Sekce("výkon: teplý dotaz Bod (ns)");
        for (int i = 0; i < 5000; i++) _ = cache.Bod(100 + i * 0.001, 200);
        sw.Restart();
        const int op = 200_000;
        for (int i = 0; i < op; i++) _ = cache.Bod(123.45, 234.56);
        Console.WriteLine($"    teplý Bod: {sw.Elapsed.TotalNanoseconds / op:0} ns/dotaz");

        T.Sekce("výkon: tik N entit (ProstorSystem + Vyhledej 30 m)");
        foreach (int n in new[] { 200, 1000 })
        {
            var svet = NaplnSvetProstor(n, cache);
            long dotazyPred = cache.PocetDotazuNaZdroj;
            int warm = n >= 1000 ? 2500 : 600;
            for (int i = 0; i < warm; i++) svet.Tik();
            svet.Merici.Vymaz();
            const int tiku = 1000;
            const int davek = 3;
            double nejlepsi = double.MaxValue;
            for (int d = 0; d < davek; d++)
            {
                sw.Restart();
                for (int i = 0; i < tiku; i++) svet.Tik();
                nejlepsi = Math.Min(nejlepsi, sw.Elapsed.TotalMilliseconds / tiku);
            }
            double msTik = nejlepsi;
            Console.WriteLine($"    N = {n,5}: {msTik:0.0000} ms/tik (nejlepší z {davek}×{tiku}), dotazů na zdroj navíc {cache.PocetDotazuNaZdroj - dotazyPred}");
            T.Je(cache.PocetDotazuNaZdroj <= cache.PocetUzlu + 4, "dotazů na zdroj ≤ počet uzlů (+ okraj nových buněk)");
            if (n == 200) T.Je(msTik < 1.0, $"N=200 průměr {msTik:0.0000} ms < 1 ms");
            if (n == 1000) T.Je(msTik < 2.0, $"N=1000 průměr {msTik:0.0000} ms < 2 ms (volný strop PROP)");
        }
    }

    static SvetSimulace NaplnSvetProstor(int n, CacheTerenu cache)
    {
        var svet = new SvetSimulace(new KonfiguraceHodin(), teren: cache);
        svet.Pridej(new PohybTestSystem());
        svet.Pridej(new ProstorSystem());
        svet.Pridej(new VyhledavaniTestSystem());
        for (int i = 0; i < n; i++)
        {
            var id = svet.Entity.Zaloz();
            double x = (i % 50) * 8 + (i * 0.13 % 4);
            double z = (i / 50) * 8 + (i * 0.17 % 4);
            svet.Entity.Pridej(id, new PolohaKomponenta(x, z));
        }
        cache.Predehrej(0, 0, 450, 450);
        return svet;
    }

    sealed class PohybTestSystem : ISystem
    {
        public string Id => "test_pohyb";

        public void Tik(SvetSimulace svet, Tick tick)
        {
            var data = svet.Entity.Sklad<PolohaKomponenta>().Data;
            double t = tick.Poradi * 0.1;
            for (int i = 0; i < data.Length; i++)
            {
                ref var p = ref data[i];
                p.X += Math.Sin(t + i) * 0.5;
                p.Z += Math.Cos(t + i * 0.7) * 0.5;
                if (p.X < 0) p.X += 8;
                if (p.Z < 0) p.Z += 8;
                if (p.X > 440) p.X -= 8;
                if (p.Z > 440) p.Z -= 8;
            }
        }
    }

    sealed class VyhledavaniTestSystem : ISystem
    {
        public string Id => "test_vyhledavani";
        readonly List<EntitaId> _list = new();

        public void Tik(SvetSimulace svet, Tick tick)
        {
            var sklad = svet.Entity.Sklad<PolohaKomponenta>();
            var data = sklad.Data;
            for (int i = 0; i < data.Length; i++)
                svet.Mrizka.Vyhledej(data[i].X, data[i].Z, 30, _list);
        }
    }

    static double VzdalenostCtverec(double x, double z, double px, double pz)
    {
        double dx = x - px;
        double dz = z - pz;
        return dx * dx + dz * dz;
    }
}