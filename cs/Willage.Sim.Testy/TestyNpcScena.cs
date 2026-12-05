using Willage.Sim.Cinnosti;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Systemy;
using Willage.Sim.Udalosti;

namespace Willage.Sim.Testy;

public static partial class TestyNpc
{
    static void ZalozeniTovarna()
    {
        T.Sekce("ZalozNpc");
        var s = new SvetSimulace(new KonfiguraceHodin(), profily: Katalog);
        s.Pridej(new ProstorSystem());
        var id = s.ZalozNpc("clovek", new ZadaniNpc("Věra", 4.5, -1.2, new PotrebyKomponenta { Hlad = 10 }, "plašší"));
        T.Je(s.Entity.Existuje(id), "id platné");
        ref var ident = ref s.Entity.Vezmi<IdentitaKomponenta>(id);
        T.Je(ident.Druh == "clovek" && ident.Role == "vesnican" && ident.Jmeno == "Věra", "identita");
        var cin = s.Entity.Vezmi<CinnostKomponenta>(id);
        T.Je(cin.DomovX == 4.5 && cin.DomovZ == -1.2, "domov");
        T.Je(s.Entity.Ma<ZamerKomponenta>(id) && s.Entity.Ma<PovahaKomponenta>(id) && s.Entity.Ma<SeznamyKomponenta>(id), "komponenty");
        T.Je(s.Entity.Pocet >= 1, "entita v registru");
    }

    static void SeznamyVesnican()
    {
        T.Sekce("seznamy vesničan");
        var profil = Clovek;
        var a = IdentitaKomponenta.Vytvor("clovek", "vesnican");
        var b = IdentitaKomponenta.Vytvor("clovek", "vesnican");
        var vlk = IdentitaKomponenta.Vytvor("vlk_obecny");
        var dravec = IdentitaKomponenta.Vytvor("jiny", "dravec");
        var cizi = IdentitaKomponenta.Vytvor("zajic_polni");
        T.Je(Seznamy.VztahK(profil, null, new EntitaId(1), a) == Vztah.Bezpeci, "vesnican–vesnican");
        T.Je(Seznamy.VztahK(profil, null, new EntitaId(2), b) == Vztah.Bezpeci, "druhý vesničan");
        T.Je(Seznamy.VztahK(profil, null, new EntitaId(3), vlk) == Vztah.Ohrozeni, "vlk");
        T.Je(Seznamy.VztahK(profil, null, new EntitaId(4), dravec) == Vztah.Ohrozeni, "role dravec");
        T.Je(Seznamy.VztahK(profil, null, new EntitaId(5), cizi) == Vztah.Nezarazeny, "cizí druh");

        var okoli = new List<Soused>
        {
            new(new EntitaId(10), Vztah.Bezpeci, "clovek", "vesnican", 5),
            new(new EntitaId(11), Vztah.Bezpeci, "clovek", "vesnican", 4),
        };
        var pot = new PotrebyKomponenta();
        var z = new ZamerKomponenta { Naleha = true };
        var k = new List<KandidatZameru>();
        HodnoceniZameru.Prepocitej(EntitaId.Zadna, profil, pot, okoli, ref z, k, new RegistrEntit(), 36_000, 0);
        T.Je(z.Cinnost != "utikat", "vesničan neutíká od vesničana");
    }

    static void PredatorUtik()
    {
        T.Sekce("predátor: volba záměru");
        var s = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: Katalog);
        s.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 1 }));
        s.Pridej(new CinnostiSystem(seed: 3));
        s.Pridej(new ProstorSystem());
        var vesnican = s.ZalozNpc("clovek", new ZadaniNpc("Otest", 0, 0, new PotrebyKomponenta { Unava = 30 }));
        var vlk = PridatJednoduche(s, "vlk_obecny", "", 1.5, 0);
        s.Tik();
        ref var z = ref s.Entity.Vezmi<ZamerKomponenta>(vesnican);
        T.Je(z.Cinnost == "utikat" && z.Cil == vlk, $"záměr utíkat (bylo {z.Cinnost} cil {z.Cil.Hodnota})");

        T.Sekce("predátor: útěk");
        var s2 = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: Katalog);
        s2.Pridej(new CinnostiSystem(seed: 3));
        s2.Pridej(new ProstorSystem());
        var utec = s2.ZalozNpc("clovek", new ZadaniNpc("Otest", 0, 0, new PotrebyKomponenta()));
        var vlk2 = PridatJednoduche(s2, "vlk_obecny", "", 1.5, 0);
        NastavUtikat(s2, utec, vlk2);
        double d0 = KrokPoTerenu.Vzdalenost(0, 0, 1.5, 0);
        double d1 = d0;
        for (int i = 0; i < 500 && d1 < 40; i++)
        {
            s2.Tik();
            ref var pol = ref s2.Entity.Vezmi<PolohaKomponenta>(utec);
            d1 = KrokPoTerenu.Vzdalenost(pol.X, pol.Z, 1.5, 0);
        }
        T.Je(d1 >= 40, $"bezpečná vzdálenost (d0={d0:0.0} d1={d1:0.0})");
        for (int i = 0; i < 5; i++) s2.Tik();
        d1 = KrokPoTerenu.Vzdalenost(s2.Entity.Vezmi<PolohaKomponenta>(utec).X, s2.Entity.Vezmi<PolohaKomponenta>(utec).Z, 1.5, 0);
        T.Je(d1 >= 40, "v bezpečí setrvává");
    }

    static void NastavUtikat(SvetSimulace s, EntitaId id, EntitaId hrozba)
    {
        ref var z = ref s.Entity.Vezmi<ZamerKomponenta>(id);
        z.Cinnost = "utikat";
        z.Cil = hrozba;
        z.Hotovo = false;
        z.ZacatekHerniS = s.Hodiny.HerniSekundy;
        s.Entity.Vezmi<CinnostKomponenta>(id).RozpoznanaCinnost = "";
    }

    static void RozhodnutiVCase()
    {
        T.Sekce("rozhodnutí v čase");
        var profil = Clovek;
        var pole = new EntitaId(2);
        var okoli = new List<Soused>
        {
            new(pole, Vztah.Nezarazeny, "zdroj_jidla", "", 8),
        };
        T.Je(CinnostPoPrepocetu(profil, new PotrebyKomponenta { Unava = 50 }, okoli, 3 * 3600) == "spat", "3:00 únava 50 → spát");
        T.Je(CinnostPoPrepocetu(profil, new PotrebyKomponenta { Unava = 50 }, okoli, 10 * 3600) == "zastupna_prace", "10:00 → práce");
        T.Je(CinnostPoPrepocetu(profil, new PotrebyKomponenta { Hlad = 40, Unava = 10 }, okoli, 12.25 * 3600) == "jist", "12:15 → jíst");
        T.Je(CinnostPoPrepocetu(profil, new PotrebyKomponenta { Hlad = 40, Unava = 10 }, okoli, 15 * 3600) == "zastupna_prace", "15:00 bez oběda");
        T.Je(CinnostPoPrepocetu(profil, new PotrebyKomponenta { Unava = 5 }, okoli, 3 * 3600) != "spat", "nízká únava v noci");
        var voda = new List<Soused> { new(new EntitaId(3), Vztah.Nezarazeny, "zdroj_vody", "", 5) };
        T.Je(CinnostPoPrepocetu(profil, new PotrebyKomponenta { Zizen = 60, Hlad = 20, Unava = 10 }, voda, 10 * 3600) == "pit", "žízeň ve dne → pit");
    }

    static void HerniDen()
    {
        T.Sekce("herní den");
        List<string> Beh(ulong seed)
        {
            var s = ScenaVesnice(seed);
            var log = new List<string>();
            const int tiku = 14_400;
            for (int t = 0; t < tiku; t++)
            {
                s.Tik();
                foreach (var u in s.Udalosti.ProTentoTik.OfType<UdalostCinnostDokoncena>())
                {
                    if (u.Vysledek != VysledekCinnosti.Splneno) continue;
                    double h = Rozvrh.HodinaDne(s.Hodiny.HerniSekundy);
                    log.Add($"{u.Entita.Hodnota}|{u.Cinnost}|{h.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}");
                }
                foreach (var id in s.Entity.Zive)
                {
                    if (!s.Entity.Ma<PotrebyKomponenta>(id)) continue;
                    var pot = s.Entity.Vezmi<PotrebyKomponenta>(id);
                    T.Je(pot.Hlad is >= 0 and <= 100 && pot.Zizen is >= 0 and <= 100 && pot.Unava is >= 0 and <= 100,
                        $"potřeby v rozsahu tik {t} entita {id.Hodnota}");
                }
            }
            return log;
        }

        var a = Beh(11);
        var b = Beh(11);
        T.Je(a.Count == b.Count && a.SequenceEqual(b), "determinismus událostí");

        var spl = a.Select(x => x.Split('|')[1]).ToHashSet();
        foreach (var c in new[] { "spat", "jist", "pit", "zastupna_prace" })
            T.Je(spl.Contains(c), $"aspoň jednou {c}");

        static bool JeVNoci(double h) => h >= 22 || h < 6;
        bool spatVNoci = a.Any(l =>
        {
            var p = l.Split('|');
            if (p.Length < 3 || p[1] != "spat") return false;
            return JeVNoci(double.Parse(p[2], System.Globalization.CultureInfo.InvariantCulture));
        });
        T.Je(spatVNoci, "spánek v noci");
        var praceHodiny = a.Where(l => l.Contains("|zastupna_prace|", StringComparison.Ordinal))
            .Select(l => double.Parse(l.Split('|')[2], System.Globalization.CultureInfo.InvariantCulture)).ToList();
        bool praceVeDne = praceHodiny.Any(h => h >= 7.5 && h < 17.5);
        T.Je(praceVeDne, $"práce ve dne (vzorek hodina {(praceHodiny.Count > 0 ? praceHodiny[0] : -1):0.00} z {praceHodiny.Count})");
    }

    static void HracNeovlivnen()
    {
        T.Sekce("hráč a rozvrh");
        var s = ScenaVesnice();
        var id = s.Entity.Zaloz();
        s.Entity.Pridej(id, IdentitaKomponenta.Vytvor("clovek", "vesnican", "Hráč", jeHracovaPostava: true));
        s.Entity.Pridej(id, new PolohaKomponenta(0, 0));
        s.Entity.Pridej(id, CinnostKomponenta.Pro(0, 0));
        s.Entity.Pridej(id, new ZamerKomponenta { Cinnost = "rucni_vstup", Naleha = true });
        s.Entity.Pridej(id, new PotrebyKomponenta { Unava = 90 });
        s.Mrizka.Aktualizuj(id, 0, 0);
        for (int i = 0; i < 50; i++) s.Tik();
        T.Je(s.Entity.Vezmi<ZamerKomponenta>(id).Cinnost == "rucni_vstup", "hráč se nepřepočte");
    }
}