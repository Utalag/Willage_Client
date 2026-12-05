using Willage.Sim.Cinnosti;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Profily;
using Willage.Sim.Rozhodovani;

namespace Willage.Sim.Testy;

public static partial class TestyZver
{
    static void ProfilyAKatalog()
    {
        T.Sekce("zvěř: profily z Data/profily");
        var k = Katalog;
        T.Je(k.Najdi("jelen_evropsky") is not null && k.Najdi("zajic_polni") is not null && k.Najdi("vlk_obecny") is not null,
            "tři druhy načteny");
        var lan = k.Vezmi("jelen_evropsky");
        var zaj = k.Vezmi("zajic_polni");
        var vlk = k.Vezmi("vlk_obecny");
        // ZÁSTUPNÉ do sim-vsimavost: polomerHledaniM bez skutečného vnímání
        T.Je(lan.PolomerHledaniM == 40 && zaj.PolomerHledaniM == 35 && vlk.PolomerHledaniM == 40,
            "zástupné poloměry vnímání (naměřeno z JSON)");

        T.Je(lan.Blacklist.Contains("vlk_obecny") && lan.Blacklist.Contains("dravec"), "laň: blacklist predátorů");
        T.Je(zaj.Blacklist.Contains("vlk_obecny") && zaj.Blacklist.Contains("dravec"), "zajíc: blacklist predátorů");

        foreach (var pr in vlk.Zajmy)
            T.Je(pr.Cinnost != "lovit" || (pr.Cil != "vlk_obecny" && pr.Cil != vlk.Druh),
                "vlk neloví vlastní druh v zajmech");

        // Útěk musí končit uvnitř poloměru vnímání, jinak by zvíře po ukončení útěku šlo zpět do dosahu hrozby a kmitalo na hranici.
        foreach (var pr in new[] { lan, zaj, vlk })
        {
            double bezpecna = pr.Provedeni.First(x => x.Cinnost == "utikat").BezpecnaVzdalenostM;
            T.Je(bezpecna > 0 && bezpecna < pr.PolomerHledaniM, $"{pr.Druh}: bezpečná vzdálenost {bezpecna} < vnímání {pr.PolomerHledaniM}");
        }

        KatalogCinnosti.Vychozi().Over(k);
        T.Je(vlk.Zajmy.Count(z => z.Cinnost == "lovit") == 2, "vlk: dva zájmy lovit po Over");

        var dravec = IdentitaKomponenta.Vytvor("vlk_obecny", "dravec");
        T.Je(Seznamy.VztahK(lan, null, new EntitaId(1), dravec) == Vztah.Ohrozeni, "laň vnímá vlka jako ohrožení");
        T.Je(Seznamy.VztahK(zaj, null, new EntitaId(2), dravec) == Vztah.Ohrozeni, "zajíc vnímá vlka");
        T.Je(Seznamy.VztahK(lan, null, new EntitaId(3), IdentitaKomponenta.Vytvor("jelen_evropsky", "lan")) == Vztah.Bezpeci, "laně se navzájem neplaší");
        T.Je(Seznamy.VztahK(vlk, null, new EntitaId(4), IdentitaKomponenta.Vytvor("jelen_evropsky", "lan")) == Vztah.Nezarazeny, "vlk bere laň jako nezařazenou (kořist)");
    }
}