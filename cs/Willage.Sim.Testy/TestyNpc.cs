using Willage.Sim.Cinnosti;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Profily;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Systemy;

namespace Willage.Sim.Testy;

/// <summary>Testy NPC z profilu a denního rozvrhu (PROP sim-npc).</summary>
public static partial class TestyNpc
{
    static KatalogProfilu? _katalog;
    static ProfilDruhu? _clovek;

    internal static KatalogProfilu Katalog =>
        _katalog ??= KatalogProfilu.ZeSlozky(Path.Combine(AppContext.BaseDirectory, "Data", "profily"));

    internal static ProfilDruhu Clovek =>
        _clovek ??= Katalog.Vezmi("clovek");

    internal static string SlozkaProfilu() =>
        Path.Combine(AppContext.BaseDirectory, "Data", "profily");

    public static void Spust()
    {
        ProfilRozvrhNacteni();
        RozvrhFunkce();
        KandidatiRozvrh();
        ZalozeniTovarna();
        SeznamyVesnican();
        PredatorUtik();
        RozhodnutiVCase();
        HerniDen();
        HracNeovlivnen();
        VykonNpc();
        KatalogNpcOver();
    }

    internal static SvetSimulace ScenaVesnice(ulong seed = 11)
    {
        var hodiny = new KonfiguraceHodin { PocatecniHerniSekundy = 6 * 3600 };
        var s = new SvetSimulace(hodiny, teren: new JednoduchyTeren(), profily: Katalog);
        // Provizorní sazby za herní hodinu: hlad 5, žízeň 7, únava 4 (jídlo zhruba po 5 h, pití po 3–4 h, spánek po dni bdění).
        s.Pridej(new PotrebySystem(new RustPotreb(5, 7, 4, 0)));
        s.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 10 }));
        s.Pridej(new CinnostiSystem(seed: seed));
        s.Pridej(new ProstorSystem());
        PridatZdroj(s, "zdroj_vody", 6, 0);
        PridatZdroj(s, "zdroj_jidla", 0, 7);
        s.ZalozNpc("clovek", new ZadaniNpc("Anežka", 1, 0, new PotrebyKomponenta { Hlad = 30, Zizen = 34, Unava = 12 }));
        s.ZalozNpc("clovek", new ZadaniNpc("Blažej", 0, 2, new PotrebyKomponenta { Hlad = 33, Zizen = 30, Unava = 14 }));
        s.ZalozNpc("clovek", new ZadaniNpc("Ctibor", 2, 1, new PotrebyKomponenta { Hlad = 28, Zizen = 36, Unava = 10 }));
        s.PredehrejTerenKolemEntit(50);
        s.Tik();
        return s;
    }

    internal static string CinnostPoPrepocetu(ProfilDruhu profil, PotrebyKomponenta potreby, List<Soused> okoli, double herniS)
    {
        var zamer = new ZamerKomponenta { Naleha = true };
        var kandidati = new List<KandidatZameru>();
        var registry = new RegistrEntit();
        HodnoceniZameru.Prepocitej(EntitaId.Zadna, profil, potreby, okoli, ref zamer, kandidati, registry, herniS, 0);
        return zamer.Cinnost;
    }

    internal static EntitaId PridatZdroj(SvetSimulace s, string druh, double x, double z)
    {
        var id = s.Entity.Zaloz();
        s.Entity.Pridej(id, IdentitaKomponenta.Vytvor(druh));
        s.Entity.Pridej(id, new PolohaKomponenta(x, z));
        s.Mrizka.Aktualizuj(id, x, z);
        return id;
    }

    internal static EntitaId PridatJednoduche(SvetSimulace s, string druh, string role, double x, double z)
    {
        var id = s.Entity.Zaloz();
        s.Entity.Pridej(id, IdentitaKomponenta.Vytvor(druh, role));
        s.Entity.Pridej(id, new PolohaKomponenta(x, z));
        s.Mrizka.Aktualizuj(id, x, z);
        return id;
    }
}