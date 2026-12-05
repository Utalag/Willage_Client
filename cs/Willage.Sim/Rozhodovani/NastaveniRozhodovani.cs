namespace Willage.Sim.Rozhodovani;

/// <summary>Parametry střídaného přepočtu záměrů.</summary>
public sealed record NastaveniRozhodovani
{
    public int PeriodaTiku { get; init; } = 10;
    public int MaxPrepoctuNaTik { get; init; }
}