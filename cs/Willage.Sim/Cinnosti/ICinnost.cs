using Willage.Sim.Profily;

namespace Willage.Sim.Cinnosti;

/// <summary>Jedna činnost katalogu; jeden tik jedné entity bez alokací.</summary>
public interface ICinnost
{
    string Id { get; }
    string? ChybiVProvedeni(PravidloProvedeni? pravidlo, ProfilDruhu profil);
    void Proved(ref KontextCinnosti k);
}