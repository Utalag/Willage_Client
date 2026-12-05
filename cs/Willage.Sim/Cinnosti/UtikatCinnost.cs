using Willage.Sim.Profily;
using Willage.Sim.Prostor;

namespace Willage.Sim.Cinnosti;

public sealed class UtikatCinnost : ICinnost
{
    public static readonly UtikatCinnost Instance = new();
    public string Id => "utikat";
    public string? ChybiVProvedeni(PravidloProvedeni? pravidlo, ProfilDruhu profil)
    {
        if (pravidlo is null) return "chybí pravidlo provedeni";
        if (pravidlo.BezpecnaVzdalenostM <= 0) return "bezpecnaVzdalenostM musí být > 0";
        if (profil.RychlostBehuMS <= 0) return "rychlostBehuMS musí být > 0";
        return null;
    }

    public void Proved(ref KontextCinnosti k)
    {
        if (!k.Zamer.Cil.JePlatne || !k.Svet.Entity.Existuje(k.Zamer.Cil))
        {
            k.Dokonci(VysledekCinnosti.NeplatnyCil);
            return;
        }
        if (!k.Svet.Entity.Sklad<PolohaKomponenta>().Zkus(k.Zamer.Cil, out var hrozba)) return;
        double vzd = KrokPoTerenu.Vzdalenost(k.Poloha.X, k.Poloha.Z, hrozba.X, hrozba.Z);
        if (vzd >= k.Pravidlo.BezpecnaVzdalenostM) return;
        KrokPoTerenu.KrokOd(ref k.Poloha.X, ref k.Poloha.Z, hrozba.X, hrozba.Z,
            k.Profil.RychlostBehuMS, k.Tick.RealnyKrok, k.Svet.Teren);
    }
}