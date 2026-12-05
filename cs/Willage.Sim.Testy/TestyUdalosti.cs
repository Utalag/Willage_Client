using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Systemy;
using Willage.Sim.Udalosti;

namespace Willage.Sim.Testy;

/// <summary>Testy sběrnice událostí, systému potřeb a jejich spolupráce ve světě.</summary>
public static class TestyUdalosti
{
    sealed record UdalostZkusebni(Tick Kdy, EntitaId? Zdroj, EntitaId? Cil, string Text) : Udalost(Kdy, Zdroj, Cil);

    public static void Spust()
    {
        Sberni();
        Potreby();
        Svet();
    }

    static Tick T0(long n = 1) => new(n, n * 6.0, 6.0, 0.1);

    static void Sberni()
    {
        T.Sekce("sběrnice: doručení až v příštím tiku");
        var s = new SberniceUdalosti();
        T.Je(s.ProTentoTik.Count == 0 && s.Cekajici == 0, "nová sběrnice je prázdná");
        var e1 = new UdalostZkusebni(T0(), null, null, "1");
        var e2 = new UdalostPotrebaUspokojena(T0(), new EntitaId(5), DruhPotreby.Hlad, 10);
        var e3 = new UdalostZkusebni(T0(), new EntitaId(1), new EntitaId(2), "3");
        s.Vydej(e1); s.Vydej(e2); s.Vydej(e3);
        T.Je(s.Cekajici == 3 && s.ProTentoTik.Count == 0, "vydané události čekají, zatím nejsou vidět");
        s.Posun();
        T.Je(s.Cekajici == 0 && s.ProTentoTik.Count == 3, "po Posun jsou vidět");
        T.Je(s.ProTentoTik[0] == e1 && s.ProTentoTik[1] == e2 && s.ProTentoTik[2] == e3, "pořadí vydání se zachová");
        T.Je(s.Vyber<UdalostZkusebni>().Count() == 2 && s.Vyber<UdalostPotrebaUspokojena>().Count() == 1, "Vyber<T> filtruje typ");
        T.Je(s.Vyber<Udalost>().Count() == 3, "Vyber<Udalost> vrátí vše");
        var e4 = new UdalostZkusebni(T0(2), null, null, "4");
        s.Vydej(e4);
        T.Je(s.ProTentoTik.Count == 3, "událost vydaná během tiku nezmění ProTentoTik");
        s.Posun();
        T.Je(s.ProTentoTik.Count == 1 && s.ProTentoTik[0] == e4, "další Posun zahodí předchozí");
        s.Posun();
        T.Je(s.ProTentoTik.Count == 0, "bez nových událostí je ProTentoTik prázdné");
        T.Vyhodi<ArgumentNullException>(() => s.Vydej(null!), "událost null");
        var u = new UdalostPotrebaUspokojena(T0(), new EntitaId(7), DruhPotreby.Zizen, 3);
        T.Je(u.Cil == new EntitaId(7) && u.Prijemce == new EntitaId(7) && u.Zdroj is null, "UdalostPotrebaUspokojena: příjemce je Cil základu");
    }

    static void Potreby()
    {
        T.Sekce("systém potřeb: růst v čase");
        var svet = new SvetSimulace();   // 10 Hz, poměr 60 → herní krok 6 s
        svet.Pridej(new PotrebySystem(new RustPotreb(Hlad: 10, Zizen: 20, Unava: 0, Stres: 3600)));
        var a = svet.Entity.ZalozRucne(IdentitaKomponenta.Vytvor("vlk_obecny"), new PotrebyKomponenta());
        var bezPotreb = svet.Entity.ZalozRucne(IdentitaKomponenta.Vytvor("clovek", jeHracovaPostava: true));
        svet.Tik();
        // krok 6 s = 1/600 hodiny: hlad 10/600, žízeň 20/600, stres 3600/600 = 6
        var p = svet.Entity.Vezmi<PotrebyKomponenta>(a);
        T.Blizko(p.Hlad, 10f / 600f, 1e-6, "hlad po jednom tiku");
        T.Blizko(p.Zizen, 20f / 600f, 1e-6, "žízeň po jednom tiku");
        T.Blizko(p.Unava, 0, 0, "únava s nulovou sazbou");
        T.Blizko(p.Stres, 6, 1e-4, "stres po jednom tiku");
        for (int i = 1; i < 600; i++) svet.Tik();   // celkem 1 reálná minuta = 1 herní hodina
        p = svet.Entity.Vezmi<PotrebyKomponenta>(a);
        T.Blizko(p.Hlad, 10, 0.01, "za herní hodinu hlad +10");
        T.Blizko(p.Zizen, 20, 0.01, "za herní hodinu žízeň +20");
        T.Blizko(p.Stres, 100, 0, "stres ořezán na 100");
        for (int i = 0; i < 6000; i++) svet.Tik();
        T.Blizko(svet.Entity.Vezmi<PotrebyKomponenta>(a).Hlad, 100, 0, "hlad se drží v rozsahu (max 100)");
        T.Je(!svet.Entity.Ma<PotrebyKomponenta>(bezPotreb), "entita bez modulu potřeby se nezakládá ani nemění");

        T.Sekce("systém potřeb: změna poměru dne mění tempo");
        var rychly = new SvetSimulace();
        rychly.Pridej(new PotrebySystem(new RustPotreb(Hlad: 1, Zizen: 0, Unava: 0, Stres: 0)));
        var b = rychly.Entity.ZalozRucne(IdentitaKomponenta.Vytvor("x"), new PotrebyKomponenta());
        rychly.Hodiny.PomerDne = 120;
        for (int i = 0; i < 300; i++) rychly.Tik();   // 30 reálných s × 120 = 3600 herních s = 1 hodina
        T.Blizko(rychly.Entity.Vezmi<PotrebyKomponenta>(b).Hlad, 1, 0.001, "poměr 120: hodina za 30 reálných s");

        T.Sekce("systém potřeb: událost sníží potřebu v dalším tiku");
        var sv = new SvetSimulace();
        sv.Pridej(new PotrebySystem(default));   // sazby 0, jen události
        var c = sv.Entity.ZalozRucne(IdentitaKomponenta.Vytvor("jelen_evropsky"), new PotrebyKomponenta { Hlad = 50, Zizen = 5 });
        sv.Udalosti.Vydej(new UdalostPotrebaUspokojena(T0(0), c, DruhPotreby.Hlad, 20));
        T.Blizko(sv.Entity.Vezmi<PotrebyKomponenta>(c).Hlad, 50, 0, "před tikem se nic nestane");
        sv.Tik();
        T.Blizko(sv.Entity.Vezmi<PotrebyKomponenta>(c).Hlad, 30, 1e-6, "události vydané před tikem se zpracují v prvním tiku");
        sv.Udalosti.Vydej(new UdalostPotrebaUspokojena(T0(1), c, DruhPotreby.Zizen, 50));
        T.Blizko(sv.Entity.Vezmi<PotrebyKomponenta>(c).Zizen, 5, 0, "událost čeká na další tik");
        sv.Tik();
        T.Blizko(sv.Entity.Vezmi<PotrebyKomponenta>(c).Zizen, 0, 0, "příští tik sníží žízeň, ořez na 0");
        sv.Tik();
        T.Blizko(sv.Entity.Vezmi<PotrebyKomponenta>(c).Hlad, 30, 1e-6, "událost se nezpracuje dvakrát");

        T.Sekce("systém potřeb: událost pro zrušenou nebo bezpotřebnou entitu se přeskočí");
        var d = sv.Entity.ZalozRucne(IdentitaKomponenta.Vytvor("x"), new PotrebyKomponenta { Hlad = 10 });
        var bez = sv.Entity.ZalozRucne(IdentitaKomponenta.Vytvor("y"));
        sv.Udalosti.Vydej(new UdalostPotrebaUspokojena(T0(), d, DruhPotreby.Hlad, 5));
        sv.Udalosti.Vydej(new UdalostPotrebaUspokojena(T0(), bez, DruhPotreby.Hlad, 5));
        sv.Udalosti.Vydej(new UdalostPotrebaUspokojena(T0(), new EntitaId(999), DruhPotreby.Hlad, 5));
        sv.Entity.Zrus(d);
        sv.Tik();
        T.Je(!sv.Entity.Existuje(d) && sv.Entity.Existuje(bez), "zrušená entita zůstává zrušená, bez výjimky");
        T.Blizko(sv.Entity.Vezmi<PotrebyKomponenta>(c).Hlad, 30, 1e-6, "ostatní beze změny");
    }

    static void Svet()
    {
        T.Sekce("svět: sběrnice se posouvá v Tik(), entity ve světě");
        var svet = new SvetSimulace();
        T.Je(svet.Entity.Pocet == 0 && svet.Udalosti.Cekajici == 0, "nový svět: žádné entity ani události");
        var vidim = new List<int>();
        svet.Pridej(new LambdaSystem("sleduj", (sv, t) => vidim.Add(sv.Udalosti.ProTentoTik.Count)));
        svet.Pridej(new LambdaSystem("vydavej", (sv, t) => { if (t.Poradi == 1) sv.Udalosti.Vydej(new UdalostZkusebni(t, null, null, "x")); }));
        svet.Tik(); svet.Tik(); svet.Tik();
        T.Je(vidim.SequenceEqual(new[] { 0, 1, 0 }), "událost vydaná v tiku 1 se ukáže v tiku 2 (i systému před vydavatelem), v tiku 3 už ne: " + string.Join(",", vidim));

        T.Sekce("determinismus: dva světy se stejným vstupem");
        double[] vysledek(int pocet)
        {
            var w = new SvetSimulace();
            w.Pridej(new PotrebySystem(new RustPotreb(7, 3, 1, 11)));
            var ids = new List<EntitaId>();
            for (int i = 0; i < pocet; i++) ids.Add(w.Entity.ZalozRucne(IdentitaKomponenta.Vytvor("x"), new PotrebyKomponenta { Hlad = i % 100 }));
            for (int t = 0; t < 2000; t++)
            {
                if (t % 50 == 0) w.Udalosti.Vydej(new UdalostPotrebaUspokojena(T0(t), ids[t % pocet], DruhPotreby.Hlad, 12.5f));
                if (t == 700) w.Entity.Zrus(ids[3]);
                w.Tik();
            }
            return w.Entity.Zive.ToArray().Select(id => (double)w.Entity.Vezmi<PotrebyKomponenta>(id).Hlad + w.Entity.Vezmi<PotrebyKomponenta>(id).Stres).ToArray();
        }
        var x = vysledek(40); var y = vysledek(40);
        T.Je(x.Length == 39 && x.SequenceEqual(y), "stejné potřeby bit po bitu");
    }

    sealed class LambdaSystem(string id, Action<SvetSimulace, Tick> akce) : ISystem
    {
        public string Id { get; } = id;
        public void Tik(SvetSimulace svet, Tick tick) => akce(svet, tick);
    }
}
