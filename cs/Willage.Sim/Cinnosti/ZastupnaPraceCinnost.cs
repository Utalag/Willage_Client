using Willage.Sim.Profily;

namespace Willage.Sim.Cinnosti;

public sealed class ZastupnaPraceCinnost : ICinnost
{
    public static readonly ZastupnaPraceCinnost Instance = new();
    public string Id => "zastupna_prace";
    public string? ChybiVProvedeni(PravidloProvedeni? pravidlo, ProfilDruhu profil)
    {
        if (pravidlo is null) return "chybí pravidlo provedeni";
        return null;
    }

    public void Proved(ref KontextCinnosti k)
    {
        double trvani = k.Pravidlo.TrvaniS;
        if (trvani <= 0) return;
        if (k.Tick.HerniSekundy - k.Zamer.ZacatekHerniS >= trvani)
            k.Dokonci(VysledekCinnosti.Splneno);
    }
}