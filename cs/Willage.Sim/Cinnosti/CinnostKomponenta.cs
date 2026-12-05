using Willage.Sim.Entity;

namespace Willage.Sim.Cinnosti;

/// <summary>Stav vykonání činností u entity; entita bez této komponenty se v <c>CinnostiSystem</c> přeskočí.</summary>
public struct CinnostKomponenta : IKomponenta
{
    public double DomovX, DomovZ;
    public double CilX, CilZ;
    public bool MaBodProchazky;
    public FazeLovu Faze;
    public double NelzeLovitDoS;
    public double NahromadenaObnova;
    /// <summary>Činnost, pro kterou je rozpoznané <see cref="Provedeni"/> a <see cref="Pravidlo"/> (porovnává se odkaz na text, ne obsah).</summary>
    public string RozpoznanaCinnost;
    public Profily.ProfilDruhu? Profil;
    public Profily.PravidloProvedeni? Pravidlo;
    public ICinnost? Provedeni;

    public static CinnostKomponenta Pro(double domovX, double domovZ) => new()
    {
        DomovX = domovX,
        DomovZ = domovZ,
        RozpoznanaCinnost = "",
    };
}