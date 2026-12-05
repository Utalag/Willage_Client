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
    public string RozpoznanaCinnost;
    public byte IndexCinnosti;

    public static CinnostKomponenta Pro(double domovX, double domovZ) => new()
    {
        DomovX = domovX,
        DomovZ = domovZ,
        RozpoznanaCinnost = "",
        IndexCinnosti = byte.MaxValue,
    };
}