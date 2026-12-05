using Willage.Sim.Cinnosti;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Profily;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Udalosti;

namespace Willage.Sim.Systemy;

/// <summary>Vykonání záměrů entit (pohyb, obnova potřeb přes události, lov).</summary>
public sealed class CinnostiSystem : ISystem
{
    readonly KatalogCinnosti _katalog;
    readonly ulong _seed;
    readonly List<EntitaId> _keZruseni = new(8);

    public CinnostiSystem(KatalogCinnosti? katalog = null, ulong seed = 1)
    {
        _katalog = katalog ?? KatalogCinnosti.Vychozi();
        _seed = seed;
    }

    public string Id => "cinnosti";
    public KatalogCinnosti Katalog => _katalog;

    public void Priprav(SvetSimulace svet) => _katalog.Over(svet.Profily);

    public void Tik(SvetSimulace svet, Tick tick)
    {
        _keZruseni.Clear();
        var zamerSklad = svet.Entity.Sklad<ZamerKomponenta>();
        var polohaSklad = svet.Entity.Sklad<PolohaKomponenta>();
        var cinnostSklad = svet.Entity.Sklad<CinnostKomponenta>();
        var potrebySklad = svet.Entity.Sklad<PotrebyKomponenta>();
        var identity = svet.Entity.Sklad<IdentitaKomponenta>();
        var entity = zamerSklad.Entity;

        for (int i = 0; i < entity.Length; i++)
        {
            var id = entity[i];
            if (!cinnostSklad.Ma(id) || !polohaSklad.Ma(id)) continue;
            if (!identity.Zkus(id, out var ident) || ident.JeHracovaPostava) continue;
            if (svet.Profily.Najdi(ident.Druh) is not { } profil) continue;

            ref var zamer = ref zamerSklad.Vezmi(id);
            if (string.IsNullOrEmpty(zamer.Cinnost) || zamer.Hotovo) continue;

            ref var poloha = ref polohaSklad.Vezmi(id);
            ref var cinnost = ref cinnostSklad.Vezmi(id);
            bool maPotreby = potrebySklad.Zkus(id, out var potreby);

            SyncZamer(svet, tick, id, profil, ref zamer, ref cinnost, maPotreby, ref potreby);

            if (zamer.Cil.JePlatne && !svet.Entity.Existuje(zamer.Cil))
            {
                UkonciNeplatnyCil(svet, tick, id, ref zamer, ref cinnost, profil);
                continue;
            }

            if (!_katalog.ZkusIndex(zamer.Cinnost, out byte idx)) continue;
            var pravidlo = NajdiPravidlo(profil, zamer.Cinnost);
            if (pravidlo is null) continue;

            cinnost.IndexCinnosti = idx;
            var kontext = new KontextCinnosti(
                svet, tick, id, _seed, profil, pravidlo,
                ref zamer, ref poloha, ref cinnost, ref potreby, maPotreby, _keZruseni);
            ProvedCinnosti.Tik(idx, ref kontext);
        }

        for (int i = 0; i < _keZruseni.Count; i++)
            svet.Entity.Zrus(_keZruseni[i]);
    }

    static PravidloProvedeni? NajdiPravidlo(ProfilDruhu profil, string cinnost)
    {
        for (int i = 0; i < profil.Provedeni.Count; i++)
            if (profil.Provedeni[i].Cinnost == cinnost)
                return profil.Provedeni[i];
        return null;
    }

    static void SyncZamer(SvetSimulace svet, Tick tick, EntitaId id, ProfilDruhu profil,
        ref ZamerKomponenta zamer, ref CinnostKomponenta cinnost, bool maPotreby, ref PotrebyKomponenta potreby)
    {
        if (zamer.Cinnost == cinnost.RozpoznanaCinnost) return;
        VycistiStav(svet, tick, id, profil, ref cinnost);
        cinnost.RozpoznanaCinnost = zamer.Cinnost;
    }

    static void VycistiStav(SvetSimulace svet, Tick tick, EntitaId id, ProfilDruhu profil,
        ref CinnostKomponenta cinnost)
    {
        if (!string.IsNullOrEmpty(cinnost.RozpoznanaCinnost))
        {
            var stare = NajdiPravidlo(profil, cinnost.RozpoznanaCinnost);
            if (stare?.Potreba is { } druh && cinnost.NahromadenaObnova > 0)
                svet.Udalosti.Vydej(new UdalostPotrebaUspokojena(tick, id, druh, (float)cinnost.NahromadenaObnova));
        }
        cinnost.MaBodProchazky = false;
        cinnost.Faze = FazeLovu.Zadna;
        cinnost.NahromadenaObnova = 0;
        cinnost.IndexCinnosti = byte.MaxValue;
    }

    static void UkonciNeplatnyCil(SvetSimulace svet, Tick tick, EntitaId id, ref ZamerKomponenta zamer,
        ref CinnostKomponenta cinnost, ProfilDruhu profil)
    {
        VycistiStav(svet, tick, id, profil, ref cinnost);
        zamer.Hotovo = true;
        svet.Udalosti.Vydej(new UdalostCinnostDokoncena(tick, id, zamer.Cinnost, zamer.Cil, VysledekCinnosti.NeplatnyCil));
    }
}