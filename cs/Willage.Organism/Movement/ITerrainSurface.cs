namespace Willage.Organism.Movement;

/// <summary>Úzké rozhraní terénu pro krok M05: binární průchodnost bez závislosti na modulu světa.</summary>
public interface ITerrainSurface
{
    /// <summary>Je v bodě (<paramref name="x"/>, <paramref name="z"/>) možné stát / projít středem těla?</summary>
    bool IsPassable(double x, double z);
}