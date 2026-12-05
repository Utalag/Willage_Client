using Willage.Sim.Cinnosti;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Profily;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Systemy;

namespace Willage.Sim.Testy;

public static partial class TestyCinnosti
{
    static KatalogProfilu? _katalog;

    static KatalogProfilu Katalog =>
        _katalog ??= KatalogProfilu.ZeSlozky(Path.Combine(AppContext.BaseDirectory, "Data", "profily_test"));

    static SvetSimulace ScenaCinnosti(KatalogProfilu? profily = null, ITerenniPovrch? teren = null, ulong seed = 1, bool plneRozhodovani = false)
    {
        var s = new SvetSimulace(new KonfiguraceHodin(), teren: teren ?? new JednoduchyTeren(), profily: profily ?? Katalog);
        s.Pridej(new PotrebySystem(new RustPotreb()));
        if (plneRozhodovani)
            s.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 10 }));
        s.Pridej(new CinnostiSystem(seed: seed));
        s.Pridej(new ProstorSystem());
        return s;
    }

    static EntitaId PridatNpc(SvetSimulace s, string druh, double x, double z, PotrebyKomponenta? pot = null, bool hrac = false)
    {
        var id = s.Entity.Zaloz();
        s.Entity.Pridej(id, IdentitaKomponenta.Vytvor(druh, jeHracovaPostava: hrac));
        s.Entity.Pridej(id, new PolohaKomponenta(x, z));
        s.Entity.Pridej(id, CinnostKomponenta.Pro(x, z));
        s.Entity.Pridej(id, new ZamerKomponenta());
        if (pot is { } p) s.Entity.Pridej(id, p);
        s.Mrizka.Aktualizuj(id, x, z);
        return id;
    }

    static void NastavZamer(SvetSimulace s, EntitaId id, string cinnost, EntitaId cil = default)
    {
        ref var z = ref s.Entity.Vezmi<ZamerKomponenta>(id);
        z.Cinnost = cinnost;
        z.Cil = cil;
        z.Hotovo = false;
        z.Naleha = false;
        z.ZacatekHerniS = s.Hodiny.HerniSekundy;
        s.Entity.Vezmi<CinnostKomponenta>(id).RozpoznanaCinnost = "";
    }
}
