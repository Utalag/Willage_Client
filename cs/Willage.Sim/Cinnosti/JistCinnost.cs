using Willage.Sim.Profily;

namespace Willage.Sim.Cinnosti;

public sealed class JistCinnost : ICinnost
{
    public static readonly JistCinnost Instance = new();
    public string Id => "jist";
    public string? ChybiVProvedeni(PravidloProvedeni? pravidlo, ProfilDruhu profil) => ObnovaZeZdroje.Validace(pravidlo);
    public void Proved(ref KontextCinnosti k) => ObnovaZeZdroje.Tik(ref k, potrebujeCil: true);
}