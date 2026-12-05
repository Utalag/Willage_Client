using Willage.Sim.Profily;

namespace Willage.Sim.Cinnosti;

public sealed class SpatCinnost : ICinnost
{
    public static readonly SpatCinnost Instance = new();
    public string Id => "spat";
    public string? ChybiVProvedeni(PravidloProvedeni? pravidlo, ProfilDruhu profil)
    {
        if (pravidlo is null) return "chybí pravidlo provedeni";
        if (pravidlo.Potreba is null) return "chybí potreba";
        if (pravidlo.ObnovaZaHodinu <= 0) return "obnovaZaHodinu musí být > 0";
        if (pravidlo.DavkaBodu <= 0) return "davkaBodu musí být > 0";
        return null;
    }

    public void Proved(ref KontextCinnosti k)
    {
        var potreba = k.Pravidlo.Potreba;
        if (potreba is null) return;
        double body = k.Pravidlo.ObnovaZaHodinu * k.Tick.HerniKrok / 3600.0;
        k.PridatObnovu(potreba.Value, body);
        if (k.EfektivniPotreba(potreba.Value) <= k.Pravidlo.HotovoKdyzPod)
        {
            k.VyprazdniZasobnikObnovy(potreba);
            k.Dokonci(VysledekCinnosti.Splneno);
        }
    }
}