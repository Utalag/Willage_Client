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
        var vMrizce = new List<EntitaId>();
        s.Mrizka.Vyhledej(4.5, -1.2, 1, vMrizce);
        T.Je(vMrizce.Count == 1 && vMrizce[0] == id, "zapsaná do mřížky na své poloze");
        T.Je(s.Entity.Vezmi<PovahaKomponenta>(id).Povaha == "plašší" && s.Entity.Vezmi<PotrebyKomponenta>(id).Hlad == 10, "povaha a potřeby ze zadání");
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
        for (int i = 0; i < 500 && d1 < 35; i++)
        {
            s2.Tik();
            ref var pol = ref s2.Entity.Vezmi<PolohaKomponenta>(utec);
            d1 = KrokPoTerenu.Vzdalenost(pol.X, pol.Z, 1.5, 0);
        }
        T.Je(d1 >= 35, $"bezpečná vzdálenost (d0={d0:0.0} d1={d1:0.0})");
        for (int i = 0; i < 5; i++) s2.Tik();
        d1 = KrokPoTerenu.Vzdalenost(s2.Entity.Vezmi<PolohaKomponenta>(utec).X, s2.Entity.Vezmi<PolohaKomponenta>(utec).Z, 1.5, 0);
        T.Je(d1 >= 35, "v bezpečí setrvává");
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
        (List<string> hotovo, List<string> vzorky, Dictionary<int, int> zmeny, Dictionary<int, int> rychle) Beh(ulong seed)
        {
            var s = ScenaVesnice(seed);
            var hotovo = new List<string>();
            var vzorky = new List<string>();
            var zmeny = new Dictionary<int, int>();
            var rychle = new Dictionary<int, int>();
            var posledni = new Dictionary<int, int>();
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            const int tiku = 14_400;
            for (int t = 0; t < tiku; t++)
            {
                s.Tik();
                double h = Rozvrh.HodinaDne(s.Hodiny.HerniSekundy);
                foreach (var z in s.Udalosti.ProTentoTik.OfType<UdalostZamerZmenen>())
                {
                    int e = z.Entita.Hodnota;
                    zmeny[e] = zmeny.GetValueOrDefault(e) + 1;
                    if (posledni.TryGetValue(e, out int pt) && t - pt <= 3) rychle[e] = rychle.GetValueOrDefault(e) + 1;
                    posledni[e] = t;
                }
                foreach (var u in s.Udalosti.ProTentoTik.OfType<UdalostCinnostDokoncena>())
                    if (u.Vysledek == VysledekCinnosti.Splneno)
                        hotovo.Add($"{u.Entita.Hodnota}|{u.Cinnost}|{h.ToString("0.00", ci)}");
                foreach (var id in s.Entity.Zive)
                {
                    if (!s.Entity.Ma<PotrebyKomponenta>(id)) continue;
                    var pot = s.Entity.Vezmi<PotrebyKomponenta>(id);
                    T.Je(pot.Hlad is >= 0 and <= 100 && pot.Zizen is >= 0 and <= 100 && pot.Unava is >= 0 and <= 100,
                        $"potřeby v rozsahu tik {t} entita {id.Hodnota}");
                    if (t % 10 == 0)
                        vzorky.Add($"{id.Hodnota}|{s.Entity.Vezmi<ZamerKomponenta>(id).Cinnost}|{h.ToString("0.00", ci)}");
                }
            }
            return (hotovo, vzorky, zmeny, rychle);
        }

        var a = Beh(11);
        var b = Beh(11);
        T.Je(a.hotovo.SequenceEqual(b.hotovo) && a.vzorky.SequenceEqual(b.vzorky), "determinismus událostí i stavu");

        double H(string[] p) => double.Parse(p[2], System.Globalization.CultureInfo.InvariantCulture);
        var poNpc = a.vzorky.Select(l => l.Split('|')).GroupBy(p => p[0]).ToList();
        T.Je(poNpc.Count == 3, $"vzorky od všech 3 vesničanů (bylo {poNpc.Count})");
        foreach (var g in poNpc)
        {
            var noc = g.Where(p => H(p) >= 22 || H(p) < 6).ToList();
            var den = g.Where(p => H(p) >= 8.5 && H(p) < 16.5).ToList();
            double spiVNoci = noc.Count(p => p[1] == "spat") / (double)noc.Count;
            T.Je(spiVNoci >= 0.5, $"NPC {g.Key}: v noci spí aspoň polovinu času ({spiVNoci:0.00})");
            T.Je(den.All(p => p[1] != "spat"), $"NPC {g.Key}: ve dne (8:30–16:30) nespí");
            double praceVeDne = den.Count(p => p[1] == "zastupna_prace") / (double)den.Count;
            T.Je(praceVeDne >= 0.5, $"NPC {g.Key}: ve dne pracuje aspoň polovinu času ({praceVeDne:0.00})");
            var hot = a.hotovo.Select(l => l.Split('|')).Where(p => p[0] == g.Key).ToList();
            T.Je(hot.Count(p => p[1] == "jist") >= 2, $"NPC {g.Key}: aspoň dvě jídla");
            T.Je(hot.Count(p => p[1] == "pit") >= 3, $"NPC {g.Key}: aspoň tři napití");
            T.Je(hot.Count(p => p[1] == "zastupna_prace") >= 3, $"NPC {g.Key}: aspoň tři dokončené práce");
            // Regrese proti kmitání: dřív se záměr přepínal v po sobě jdoucích tikách.
            int zm = a.zmeny[int.Parse(g.Key)];
            T.Je(zm <= 45, $"NPC {g.Key}: změn záměru za herní den {zm} (≤ 45)");
            int ry = a.rychle.GetValueOrDefault(int.Parse(g.Key));
            T.Je(ry == 0, $"NPC {g.Key}: přepnutí do 3 tiků po předchozím přepnutí: {ry}");
        }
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