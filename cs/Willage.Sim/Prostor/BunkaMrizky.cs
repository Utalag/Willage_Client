namespace Willage.Sim.Prostor;

/// <summary>
/// Index buňky prostorové mřížky. <see cref="Ix"/> a <see cref="Iz"/> jsou <c>floor(souřadnice / velikost buňky)</c>, platí i pro záporné souřadnice.
/// </summary>
public readonly record struct BunkaMrizky(int Ix, int Iz);