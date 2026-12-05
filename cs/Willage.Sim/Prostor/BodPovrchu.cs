namespace Willage.Sim.Prostor;

/// <summary>Povrch v jednom bodě (jednotky simulace: metry).</summary>
public readonly record struct BodPovrchu(double VyskaM, byte Material, bool JeMore);
