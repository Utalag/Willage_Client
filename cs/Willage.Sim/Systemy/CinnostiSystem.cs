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
        var zamery = zamerSklad.Data;   // stejné pořadí jako entity: záměr se bere bez vyhledávání

        for (int i = 0; i < entity.Length; i++)
        {
            ref var zamer = ref zamery[i];
            if (zamer.Hotovo || string.IsNullOrEmpty(zamer.Cinnost)) continue;

            var id = entity[i];
            ref var cinnost = ref cinnostSklad.ZkusVezmi(id, out bool maCinnost);
            if (!maCinnost) continue;
            ref var poloha = ref polohaSklad.ZkusVezmi(id, out bool maPolohu);
            if (!maPolohu) continue;
            if (!identity.Zkus(id, out var ident) || ident.JeHracovaPostava) continue;
            cinnost.Profil ??= svet.Profily.Najdi(ident.Druh);
            if (cinnost.Profil is null) continue;

            // Činnost i její pravidlo se hledají jen při změně záměru, ne v každém tiku.
            if (zamer.Cinnost != cinnost.RozpoznanaCinnost) ZmenaZameru(svet, tick, id, zamer.Cinnost, ref cinnost);
            var profil = cinnost.Profil;
            var pravidlo = cinnost.Pravidlo;
            var provedeni = cinnost.Provedeni;
            if (profil is null || pravidlo is null || provedeni is null) continue;

            bool maPotreby = potrebySklad.Zkus(id, out var potreby);
            var kontext = new KontextCinnosti(
                svet, tick, id, _seed, profil, pravidlo,
                ref zamer, ref poloha, ref cinnost, ref potreby, maPotreby, _keZruseni);
            provedeni.Proved(ref kontext);
        }

        for (int i = 0; i < _keZruseni.Count; i++)
            svet.Entity.Zrus(_keZruseni[i]);
    }

    void ZmenaZameru(SvetSimulace svet, Tick tick, EntitaId id, string nova, ref CinnostKomponenta cinnost)
    {
        // Dosud nevydaná obnova staré činnosti se vydá jako poslední dávka, pracovní stav se vynuluje.
        if (cinnost.Pravidlo?.Potreba is { } druh && cinnost.NahromadenaObnova > 0)
            svet.Udalosti.Vydej(new UdalostPotrebaUspokojena(tick, id, druh, (float)cinnost.NahromadenaObnova));
        cinnost.MaBodProchazky = false;
        cinnost.Faze = FazeLovu.Zadna;
        cinnost.NahromadenaObnova = 0;

        cinnost.RozpoznanaCinnost = nova;
        cinnost.Provedeni = _katalog.Najdi(nova);
        cinnost.Pravidlo = NajdiPravidlo(cinnost.Profil!, nova);
    }

    static PravidloProvedeni? NajdiPravidlo(ProfilDruhu profil, string cinnost)
    {
        for (int i = 0; i < profil.Provedeni.Count; i++)
            if (profil.Provedeni[i].Cinnost == cinnost)
                return profil.Provedeni[i];
        return null;
    }
}
