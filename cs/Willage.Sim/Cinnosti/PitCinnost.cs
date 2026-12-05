using Willage.Sim.Profily;

namespace Willage.Sim.Cinnosti;

public sealed class PitCinnost : ICinnost
{
    public static readonly PitCinnost Instance = new();
    public string Id => "pit";
    public string? ChybiVProvedeni(PravidloProvedeni? pravidlo, ProfilDruhu profil) => ObnovaZeZdroje.Validace(pravidlo);
    public void Proved(ref KontextCinnosti k) => ObnovaZeZdroje.Tik(ref k, potrebujeCil: true);
}