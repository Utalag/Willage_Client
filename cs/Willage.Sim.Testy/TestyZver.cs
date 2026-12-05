using Willage.Sim.Cinnosti;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Profily;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Systemy;

namespace Willage.Sim.Testy;

/// <summary>Testy zvěře z produkčních profilů (PROP sim-zver).</summary>
public static partial class TestyZver
{
    static KatalogProfilu? _katalog;

    internal static KatalogProfilu Katalog =>
        _katalog ??= KatalogProfilu.ZeSlozky(Path.Combine(AppContext.BaseDirectory, "Data", "profily"));

    public static void Spust()
    {
        ProfilyAKatalog();
        ZalozeniTovarna();
        UtikPredeatori();
        VyberKoristi();
        LovVlka();
        HerniDenZver();
        VykonZver();
        LovZaplne();
        UtikASNavratem();
        RegreseCilZustane();
    }

    internal static SvetSimulace ScenaZver(ulong seed = 17, bool celyDenRust = true, double vlkX = 200, double vlkZ = 200)
    {
        var hodiny = new KonfiguraceHodin { PocatecniHerniSekundy = 8 * 3600 };
        var s = new SvetSimulace(hodiny, teren: new JednoduchyTeren(), profily: Katalog);
        s.Pridej(new PotrebySystem(new RustPotreb(celyDenRust ? 5 : 2, celyDenRust ? 7 : 3, celyDenRust ? 4 : 2, 0)));
        s.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 10 }));
        s.Pridej(new CinnostiSystem(seed: seed));
        s.Pridej(new ProstorSystem());
        PridatZdroj(s, "zdroj_vody", 8, 0);
        PridatZdroj(s, "zdroj_jidla", 0, 6);
        for (int i = 0; i < 3; i++)
            s.ZalozNpc("clovek", new ZadaniNpc($"V{i}", i * 2, 0, new PotrebyKomponenta { Hlad = 35, Zizen = 40, Unava = 15 }));
        for (int i = 0; i < 4; i++)
            s.ZalozZver("jelen_evropsky", "lan", new ZadaniNpc($"L{i}", 4 + i, 3, new PotrebyKomponenta { Hlad = 45, Zizen = 38, Unava = 12 }));
        s.ZalozZver("zajic_polni", "zver", new ZadaniNpc("Zaj", 12, 2, new PotrebyKomponenta { Hlad = 42, Zizen = 35, Unava = 10 }));
        s.ZalozZver("vlk_obecny", "dravec", new ZadaniNpc("Vlk", vlkX, vlkZ, new PotrebyKomponenta { Hlad = 75, Zizen = 20, Unava = 8 }));
        s.PredehrejTerenKolemEntit(60);
        s.Tik();
        return s;
    }

    internal static EntitaId PridatZdroj(SvetSimulace s, string druh, double x, double z) =>
        TestyNpc.PridatZdroj(s, druh, x, z);

    internal static string CinnostPoPrepocetu(ProfilDruhu profil, PotrebyKomponenta potreby, List<Soused> okoli, double herniS)
    {
        var zamer = new ZamerKomponenta { Naleha = true };
        var kandidati = new List<KandidatZameru>();
        HodnoceniZameru.Prepocitej(EntitaId.Zadna, profil, potreby, okoli, ref zamer, kandidati, new RegistrEntit(), herniS, 0);
        return zamer.Cinnost;
    }

    internal static List<KandidatZameru> Kandidati(ProfilDruhu profil, PotrebyKomponenta potreby, List<Soused> okoli, double herniS = 10 * 3600)
    {
        var zamer = new ZamerKomponenta { Naleha = true };
        var k = new List<KandidatZameru>();
        HodnoceniZameru.Prepocitej(EntitaId.Zadna, profil, potreby, okoli, ref zamer, k, new RegistrEntit(), herniS, 0);
        return k;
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
}