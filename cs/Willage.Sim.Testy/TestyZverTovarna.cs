using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Systemy;

namespace Willage.Sim.Testy;

public static partial class TestyZver
{
    static void ZalozeniTovarna()
    {
        T.Sekce("ZalozZver");
        var s = new SvetSimulace(new KonfiguraceHodin(), profily: Katalog);
        s.Pridej(new ProstorSystem());
        var lan = s.ZalozZver("jelen_evropsky", "lan", new ZadaniNpc("Laňka", 2, 4, new PotrebyKomponenta { Hlad = 20 }));
        ref var ident = ref s.Entity.Vezmi<IdentitaKomponenta>(lan);
        T.Je(ident.Druh == "jelen_evropsky" && ident.Role == "lan" && ident.Jmeno == "Laňka", "identita zvěře");
        T.Je(s.Entity.Ma<ZamerKomponenta>(lan) && s.Entity.Ma<SeznamyKomponenta>(lan) && s.Entity.Ma<PovahaKomponenta>(lan),
            "komponenty jako u NPC");
        var vMrizce = new List<EntitaId>();
        s.Mrizka.Vyhledej(2, 4, 1, vMrizce);
        T.Je(vMrizce.Count == 1 && vMrizce[0] == lan, "mřížka");

        T.Sekce("ZalozNpc beze změny");
        var npc = s.ZalozNpc("clovek", new ZadaniNpc("X", 0, 0, new PotrebyKomponenta(), "plašší"));
        T.Je(s.Entity.Vezmi<IdentitaKomponenta>(npc).Role == "vesnican", "role vesničana");
        T.Je(s.Entity.Vezmi<PovahaKomponenta>(npc).Povaha == "plašší", "povaha ze zadání");
    }
}