using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Profily;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Udalosti;

namespace Willage.Sim.Cinnosti;

public sealed class LovitCinnost : ICinnost
{
    public static readonly LovitCinnost Instance = new();
    public string Id => "lovit";
    public string? ChybiVProvedeni(PravidloProvedeni? pravidlo, ProfilDruhu profil)
    {
        if (pravidlo is null) return "chybí pravidlo provedeni";
        if (pravidlo.Potreba is null) return "chybí potreba";
        if (pravidlo.DosahM <= 0) return "dosahM musí být > 0";
        if (pravidlo.PolomerM <= pravidlo.DosahM) return "polomerM musí být > dosahM";
        if (profil.RychlostPlizeniMS <= 0 || profil.RychlostBehuMS <= 0) return "rychlosti plížení a běhu musí být > 0";
        return null;
    }

    public void Proved(ref KontextCinnosti k)
    {
        if (k.Tick.HerniSekundy < k.Cinnost.NelzeLovitDoS) return;
        if (!k.Zamer.Cil.JePlatne || !k.Svet.Entity.Existuje(k.Zamer.Cil))
        {
            k.Dokonci(VysledekCinnosti.NeplatnyCil);
            return;
        }
        if (!k.Svet.Entity.Sklad<PolohaKomponenta>().Zkus(k.Zamer.Cil, out var korist)) return;

        double vzd = KrokPoTerenu.Vzdalenost(k.Poloha.X, k.Poloha.Z, korist.X, korist.Z);
        if (vzd <= k.Pravidlo.DosahM)
        {
            Dostizeni(ref k);
            return;
        }

        double rychlost;
        if (vzd > k.Pravidlo.PolomerM)
        {
            k.Cinnost.Faze = FazeLovu.Plizeni;
            rychlost = k.Profil.RychlostPlizeniMS;
        }
        else
        {
            k.Cinnost.Faze = FazeLovu.Honicka;
            rychlost = k.Profil.RychlostBehuMS;
        }
        KrokPoTerenu.KrokK(ref k.Poloha.X, ref k.Poloha.Z, korist.X, korist.Z, rychlost, k.Tick.RealnyKrok, k.Svet.Teren);
    }

    static void Dostizeni(ref KontextCinnosti c)
    {
        var koristId = c.Zamer.Cil;
        double hash = Nahoda.Hodnota01(c.Seed, c.Tick, c.Entita, koristId);
        var potreba = c.Pravidlo.Potreba!.Value;
        if (hash < c.Pravidlo.PravdepodobnostUlovu)
        {
            c.Svet.Udalosti.Vydej(new UdalostLov(c.Tick, c.Entita, koristId, VysledekLovu.Smrt));
            if (c.Pravidlo.Jednorazova > 0)
                c.VydejObnovu(potreba, (float)c.Pravidlo.Jednorazova);
            c.KeZruseni.Add(koristId);
        }
        else
        {
            c.Svet.Udalosti.Vydej(new UdalostLov(c.Tick, c.Entita, koristId, VysledekLovu.Unik));
            if (c.Pravidlo.StresKoristiPoUniku > 0 && c.Svet.Entity.Sklad<PotrebyKomponenta>().Ma(koristId))
                c.Svet.Udalosti.Vydej(new UdalostPotrebaUspokojena(c.Tick, koristId, DruhPotreby.Stres, -(float)c.Pravidlo.StresKoristiPoUniku));
            c.Cinnost.NelzeLovitDoS = c.Tick.HerniSekundy + c.Pravidlo.PauzaPoNeuspechuS;
            if (c.Svet.Entity.Sklad<ZamerKomponenta>().Ma(koristId))
                c.Svet.Entity.Vezmi<ZamerKomponenta>(koristId).Naleha = true;
        }
        c.Cinnost.Faze = FazeLovu.Zadna;
        c.Zamer.Hotovo = true;
        c.Svet.Udalosti.Vydej(new UdalostCinnostDokoncena(c.Tick, c.Entita, c.Zamer.Cinnost, koristId, VysledekCinnosti.Splneno));
    }
}