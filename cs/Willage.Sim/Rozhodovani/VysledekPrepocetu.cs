namespace Willage.Sim.Rozhodovani;

/// <summary>Výsledek přepočtu jedné entity: zda se změnila činnost nebo cíl a proč.</summary>
public readonly struct VysledekPrepocetu
{
    public bool ZmenaCinnostiNeboCile { get; init; }
    public ZduvodZmeny? Zduvod { get; init; }
}
