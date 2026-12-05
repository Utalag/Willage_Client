using Willage.Sim.Cinnosti;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Systemy;

namespace Willage.Sim.Testy;

public static partial class TestyZver
{
    static void UtikPredeatori()
    {
        T.Sekce("laň: útěk před vlkem v poloměru (zástupné vnímání)");
        var s = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: Katalog);
        s.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 1 }));
        s.Pridej(new CinnostiSystem(seed: 41));
        s.Pridej(new ProstorSystem());
        var lan = s.ZalozZver("jelen_evropsky", "lan", new ZadaniNpc("", 0, 0, new PotrebyKomponenta()));
        var vlk = TestyNpc.PridatJednoduche(s, "vlk_obecny", "dravec", 8, 0);
        s.Tik();
        ref var z = ref s.Entity.Vezmi<ZamerKomponenta>(lan);
        T.Je(z.Cinnost == "utikat" && z.Cil == vlk, $"záměr utíkat (bylo {z.Cinnost})");

        T.Sekce("laň: vlk mimo poloměr 30 m");
        var s2 = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: Katalog);
        s2.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 1 }));
        s2.Pridej(new CinnostiSystem(seed: 41));
        s2.Pridej(new ProstorSystem());
        var lan2 = s2.ZalozZver("jelen_evropsky", "lan", new ZadaniNpc("", 0, 0, new PotrebyKomponenta { Hlad = 50 }));
        PridatZdroj(s2, "zdroj_jidla", 5, 0);
        TestyNpc.PridatJednoduche(s2, "vlk_obecny", "dravec", 35, 0);
        for (int i = 0; i < 5; i++) s2.Tik();
        var cin = s2.Entity.Vezmi<ZamerKomponenta>(lan2).Cinnost;
        T.Je(cin != "utikat", $"bez útěku daleko (bylo {cin})");

        T.Sekce("laň: po odchodu vlka zpět k pastvě");
        var pastva = new EntitaId(90);
        var okoli = new List<Soused>
        {
            new(pastva, Vztah.Nezarazeny, "zdroj_jidla", "", 6),
        };
        var lanProfil = Katalog.Vezmi("jelen_evropsky");
        var poUtoku = CinnostPoPrepocetu(lanProfil, new PotrebyKomponenta { Hlad = 60, Zizen = 15 }, okoli, 10 * 3600);
        T.Je(poUtoku == "jist", $"bez predátora v okolí → pastva (bylo {poUtoku})");
    }
}