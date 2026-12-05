using Willage.Sim.Entity.Komponenty;

namespace Willage.Sim.Profily;

/// <summary>Parametry vykonání jedné činnosti druhu (načteno z pole <c>provedeni</c> v JSON profilu).</summary>
public sealed record PravidloProvedeni
{
    public required string Cinnost { get; init; }
    public DruhPotreby? Potreba { get; init; }
    public double ObnovaZaHodinu { get; init; }
    public double Jednorazova { get; init; }
    public double DavkaBodu { get; init; } = 1;
    public double DosahM { get; init; }
    public double HotovoKdyzPod { get; init; }
    public double TrvaniS { get; init; }
    public double PolomerM { get; init; }
    public double BezpecnaVzdalenostM { get; init; }
    public double PravdepodobnostUlovu { get; init; }
    public double PauzaPoNeuspechuS { get; init; }
    public double StresKoristiPoUniku { get; init; }
}