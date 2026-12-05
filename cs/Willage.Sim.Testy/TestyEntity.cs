using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;

namespace Willage.Sim.Testy;

/// <summary>Testy registru entit, skladů komponent a komponent první vlny.</summary>
public static class TestyEntity
{
    public static void Spust()
    {
        Registr();
        Sklady();
        Moduly();
        Komponenty();
    }

    static void Registr()
    {
        T.Sekce("registr: založení, zrušení, id");
        var r = new RegistrEntit();
        T.Je(r.Pocet == 0 && r.Zive.Length == 0, "nový registr je prázdný");
        var a = r.Zaloz(); var b = r.Zaloz(); var c = r.Zaloz();
        T.Je(a.Hodnota == 1 && b.Hodnota == 2 && c.Hodnota == 3, "id od 1 vzestupně");
        T.Je(a.JePlatne && !EntitaId.Zadna.JePlatne && !default(EntitaId).JePlatne, "Zadna / default není platné");
        T.Je(r.Pocet == 3 && r.Existuje(b), "tři entity, existují");
        T.Je(r.Zive.ToArray().SequenceEqual(new[] { a, b, c }), "Zive v pořadí založení");
        T.Je(r.Zrus(b) && !r.Existuje(b) && r.Pocet == 2, "Zrus odstraní entitu");
        T.Je(!r.Zrus(b), "druhé Zrus téže entity → false");
        T.Je(!r.Zrus(new EntitaId(99)) && !r.Zrus(EntitaId.Zadna), "zrušení neexistující → false");
        T.Je(r.Zive.ToArray().SequenceEqual(new[] { a, c }), "Zive po zrušení prostřední: " + string.Join(",", r.Zive.ToArray()));
        var d = r.Zaloz();
        T.Je(d.Hodnota == 4 && d != b, "zrušené id se nepoužije znovu");
        T.Je(r.Zrus(a) && r.Zive.ToArray().SequenceEqual(new[] { d, c }), "swap-remove: poslední nahradí zrušenou (deterministicky)");
        T.Je(r.Existuje(c) && r.Existuje(d) && !r.Existuje(a), "ostatní zůstaly");

        T.Sekce("registr: komponenta jen pro existující entitu");
        T.Vyhodi<ArgumentException>(() => r.Pridej(new EntitaId(99), new PotrebyKomponenta()), "Pridej neexistující entitě");
        T.Vyhodi<ArgumentException>(() => r.Pridej(a, new PotrebyKomponenta()), "Pridej zrušené entitě");
    }

    static void Sklady()
    {
        T.Sekce("sklady: přidat, přečíst, odebrat");
        var r = new RegistrEntit();
        var a = r.Zaloz(); var b = r.Zaloz();
        r.Pridej(a, new PotrebyKomponenta { Hlad = 10 });
        T.Je(r.Ma<PotrebyKomponenta>(a) && !r.Ma<PotrebyKomponenta>(b), "Ma: a ano, b ne");
        T.Je(!r.Ma<IdentitaKomponenta>(a), "Ma pro sklad, který ještě nevznikl");
        T.Blizko(r.Vezmi<PotrebyKomponenta>(a).Hlad, 10, 0, "Vezmi vrací data");
        T.Vyhodi<InvalidOperationException>(() => r.Pridej(a, new PotrebyKomponenta()), "Pridej dvakrát");
        T.Vyhodi<KeyNotFoundException>(() => r.Vezmi<PotrebyKomponenta>(b), "Vezmi chybějící");
        T.Je(r.Odeber<PotrebyKomponenta>(a) && !r.Ma<PotrebyKomponenta>(a), "Odeber");
        T.Je(!r.Odeber<PotrebyKomponenta>(a) && !r.Odeber<IdentitaKomponenta>(a), "Odeber chybějící → false");

        T.Sekce("sklady: ref mění sklad, kopie ne");
        r.Pridej(a, new PotrebyKomponenta { Hlad = 10 });
        ref var p = ref r.Vezmi<PotrebyKomponenta>(a);
        p.Hlad = 40;
        T.Blizko(r.Vezmi<PotrebyKomponenta>(a).Hlad, 40, 0, "změna přes ref se propíše");
        var kopie = r.Vezmi<PotrebyKomponenta>(a);
        kopie.Hlad = 90;
        T.Blizko(r.Vezmi<PotrebyKomponenta>(a).Hlad, 40, 0, "změna kopie se nepropíše");
        var s = r.Sklad<PotrebyKomponenta>();
        T.Je(s.Zkus(a, out var z) && z.Hlad == 40 && !s.Zkus(b, out _), "Zkus");

        T.Sekce("sklady: Nastav, swap-remove, souběžné Entity a Data");
        var sk = new SkladKomponent<PotrebyKomponenta>();
        var ids = Enumerable.Range(1, 50).Select(i => new EntitaId(i)).ToArray();
        foreach (var id in ids) sk.Pridej(id, new PotrebyKomponenta { Hlad = id.Hodnota });
        T.Je(sk.Pocet == 50 && sk.Entity.Length == 50 && sk.Data.Length == 50, "50 komponent (přes růst pole)");
        sk.Nastav(ids[4], new PotrebyKomponenta { Hlad = 99 });
        sk.Nastav(new EntitaId(77), new PotrebyKomponenta { Hlad = 77 });
        T.Je(sk.Pocet == 51 && sk.Vezmi(ids[4]).Hlad == 99 && sk.Vezmi(new EntitaId(77)).Hlad == 77, "Nastav přepíše i přidá");
        T.Je(sk.Odeber(ids[0]) && sk.Odeber(ids[25]) && sk.Odeber(new EntitaId(77)), "odebrání z počátku, středu i konce");
        bool souhlasi = sk.Pocet == 48;
        for (int i = 0; i < sk.Pocet; i++)
        {
            var id = sk.Entity[i];
            float ocekavano = id == ids[4] ? 99 : id.Hodnota;
            if (sk.Data[i].Hlad != ocekavano || sk.Vezmi(id).Hlad != ocekavano) souhlasi = false;
        }
        T.Je(souhlasi, "po swap-remove sedí každé id se svými daty");
        T.Je(!sk.Ma(ids[0]) && !sk.Ma(ids[25]) && sk.Ma(ids[1]) && sk.Ma(ids[49]), "odebrané chybí, ostatní zůstaly");
        T.Vyhodi<ArgumentException>(() => sk.Pridej(EntitaId.Zadna, new PotrebyKomponenta()), "neplatné id do skladu");
    }

    static void Moduly()
    {
        T.Sekce("dvě entity se nepletou; entita = sada modulů");
        var r = new RegistrEntit();
        var lan = r.ZalozRucne(IdentitaKomponenta.Vytvor("jelen_evropsky", "lovne", "Laň 1"),
            new PotrebyKomponenta { Hlad = 20 }, PovahaKomponenta.Vytvor("plašší", new Dictionary<string, float> { ["plachost"] = 70 }));
        var vlk = r.ZalozRucne(IdentitaKomponenta.Vytvor("vlk_obecny", "dravec"), new PotrebyKomponenta { Hlad = 80 });
        var pocitac = r.ZalozRucne(IdentitaKomponenta.Vytvor("clovek", "hrac", "Hráč", jeHracovaPostava: true));
        T.Je(r.Vezmi<IdentitaKomponenta>(lan).Druh == "jelen_evropsky" && r.Vezmi<IdentitaKomponenta>(vlk).Druh == "vlk_obecny", "identity se nepletou");
        r.Vezmi<PotrebyKomponenta>(lan).Hlad += 5;
        T.Blizko(r.Vezmi<PotrebyKomponenta>(lan).Hlad, 25, 0, "změna laně");
        T.Blizko(r.Vezmi<PotrebyKomponenta>(vlk).Hlad, 80, 0, "vlk beze změny");
        T.Je(r.Komponenty(lan).SequenceEqual(new[] { typeof(IdentitaKomponenta), typeof(PotrebyKomponenta), typeof(PovahaKomponenta) }), "laň má identitu, potřeby, povahu");
        T.Je(r.Komponenty(vlk).SequenceEqual(new[] { typeof(IdentitaKomponenta), typeof(PotrebyKomponenta) }), "vlk bez povahy");
        T.Je(r.Komponenty(pocitac).SequenceEqual(new[] { typeof(IdentitaKomponenta) }), "postava jen s identitou");
        T.Je(!r.Ma<PotrebyKomponenta>(pocitac), "chybějící modul není nulová hodnota, ale žádná komponenta");
        T.Je(r.Vezmi<IdentitaKomponenta>(pocitac).JeHracovaPostava, "příznak hráčovy postavy");
        T.Je(r.Komponenty(new EntitaId(99)).Count == 0, "neexistující entita nemá moduly");

        T.Sekce("zrušení entity odstraní komponenty ve všech skladech");
        T.Je(r.Zrus(lan), "Zrus laň");
        T.Je(r.Komponenty(lan).Count == 0 && !r.Ma<PotrebyKomponenta>(lan) && !r.Ma<PovahaKomponenta>(lan), "laň nemá žádnou komponentu");
        T.Je(r.Sklad<IdentitaKomponenta>().Pocet == 2 && r.Sklad<PotrebyKomponenta>().Pocet == 1 && r.Sklad<PovahaKomponenta>().Pocet == 0, "sklady obsahují jen živé entity");
        T.Blizko(r.Vezmi<PotrebyKomponenta>(vlk).Hlad, 80, 0, "vlk přežil zrušení laně");
        T.Vyhodi<ArgumentNullException>(() => ((RegistrEntit)null!).ZalozRucne(IdentitaKomponenta.Vytvor("x")), "registr null");
    }

    static void Komponenty()
    {
        T.Sekce("potřeby: rozsah 0–100");
        var p = new PotrebyKomponenta();
        T.Je(p.Hlad == 0 && p.Zizen == 0 && p.Unava == 0 && p.Stres == 0, "výchozí všechno 0");
        p.Hlad = 150; p.Zizen = -20; p.Unava = 50; p.Stres = float.PositiveInfinity;
        T.Je(p.Hlad == 100 && p.Zizen == 0 && p.Unava == 50 && p.Stres == 100, "vlastnosti ořežou na 0–100 (i +∞)");
        p.Nastav(DruhPotreby.Zizen, 30); p.Zmen(DruhPotreby.Zizen, 80); p.Zmen(DruhPotreby.Unava, -70);
        T.Je(p.Zizen == 100 && p.Unava == 0, "Zmen ořízne nahoře i dole");
        T.Je(p.Hodnota(DruhPotreby.Hlad) == 100 && p.Hodnota(DruhPotreby.Stres) == 100, "Hodnota podle druhu");
        T.Vyhodi<ArgumentOutOfRangeException>(() => { var x = new PotrebyKomponenta(); x.Hlad = float.NaN; }, "NaN do vlastnosti");
        T.Vyhodi<ArgumentOutOfRangeException>(() => { var x = new PotrebyKomponenta(); x.Zmen(DruhPotreby.Stres, float.NaN); }, "NaN do Zmen");
        T.Vyhodi<ArgumentOutOfRangeException>(() => new PotrebyKomponenta().Hodnota((DruhPotreby)99), "neznámý druh potřeby");
        T.Je(PotrebyKomponenta.Orez(42) == 42 && PotrebyKomponenta.Orez(-1) == 0, "Orez");

        T.Sekce("identita a povaha");
        var i = IdentitaKomponenta.Vytvor("zajic_polni", "lovne");
        T.Je(i.Druh == "zajic_polni" && i.Role == "lovne" && i.Jmeno == "" && !i.JeHracovaPostava, "identita s výchozími hodnotami");
        T.Vyhodi<ArgumentException>(() => IdentitaKomponenta.Vytvor(""), "prázdný druh");
        T.Vyhodi<ArgumentException>(() => IdentitaKomponenta.Vytvor("  "), "druh jen z mezer");
        var v = PovahaKomponenta.Vytvor("agresivní", new Dictionary<string, float> { ["agresivita"] = 140, ["pracovitost"] = -5, ["svedomitost"] = 33 });
        T.Je(v.Povaha == "agresivní" && v.Rys("agresivita") == 100 && v.Rys("pracovitost") == 0 && v.Rys("svedomitost") == 33, "rysy ořezané na 0–100");
        T.Je(v.Rys("neexistuje") is null, "chybějící rys → null");
        T.Je(PovahaKomponenta.Vytvor("klidná").Rys("cokoli") is null && default(PovahaKomponenta).Rys("x") is null, "bez rysů i default");
        T.Vyhodi<ArgumentException>(() => PovahaKomponenta.Vytvor(""), "prázdná povaha");
        T.Vyhodi<ArgumentOutOfRangeException>(() => PovahaKomponenta.Vytvor("x", new Dictionary<string, float> { ["a"] = float.NaN }), "NaN v rysu");
        T.Vyhodi<ArgumentException>(() => PovahaKomponenta.Vytvor("x", new Dictionary<string, float> { [" "] = 1 }), "prázdný název rysu");
    }
}
