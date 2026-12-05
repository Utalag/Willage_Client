using Willage.Sim.Profily;
using Willage.Sim.Prostor;

namespace Willage.Sim.Cinnosti;

/// <summary>Společná logika pití a jídla u zdroje.</summary>
public static class ObnovaZeZdroje
{
    public static void Tik(ref KontextCinnosti k, bool potrebujeCil)
    {
        if (potrebujeCil && (!k.Zamer.Cil.JePlatne || !k.Svet.Entity.Existuje(k.Zamer.Cil)))
        {
            k.VyprazdniZasobnikObnovy(k.Pravidlo.Potreba);
            k.Dokonci(VysledekCinnosti.NeplatnyCil);
            return;
        }

        double cx = k.Poloha.X, cz = k.Poloha.Z;
        if (potrebujeCil && k.Svet.Entity.Sklad<PolohaKomponenta>().Zkus(k.Zamer.Cil, out var pol))
        {
            cx = pol.X;
            cz = pol.Z;
        }

        if (!k.JeVPDosahu(cx, cz, k.Pravidlo.DosahM))
        {
            KrokPoTerenu.KrokK(ref k.Poloha.X, ref k.Poloha.Z, cx, cz, k.Profil.RychlostChuzeMS, k.Tick.RealnyKrok, k.Svet.Teren);
            return;
        }

        var potreba = k.Pravidlo.Potreba;
        if (potreba is null || k.Pravidlo.ObnovaZaHodinu <= 0) return;
        double body = k.Pravidlo.ObnovaZaHodinu * k.Tick.HerniKrok / 3600.0;
        k.PridatObnovu(potreba.Value, body);
        if (k.EfektivniPotreba(potreba.Value) <= k.Pravidlo.HotovoKdyzPod)
        {
            k.VyprazdniZasobnikObnovy(potreba);
            k.Dokonci(VysledekCinnosti.Splneno);
        }
    }

    public static string? Validace(PravidloProvedeni? pravidlo)
    {
        if (pravidlo is null) return "chybí pravidlo provedeni";
        if (pravidlo.Potreba is null) return "chybí potreba";
        if (pravidlo.ObnovaZaHodinu <= 0) return "obnovaZaHodinu musí být > 0";
        if (pravidlo.DosahM <= 0) return "dosahM musí být > 0";
        if (pravidlo.DavkaBodu <= 0) return "davkaBodu musí být > 0";
        return null;
    }
}