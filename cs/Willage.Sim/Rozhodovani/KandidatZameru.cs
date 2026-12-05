using Willage.Sim.Entity;

namespace Willage.Sim.Rozhodovani;

/// <summary>Kandidát záměru pro výběr a porovnání (činnost, cíl, skóre, příznak krátké věci a pořadí pro deterministický výběr).</summary>
public struct KandidatZameru
{
    public string Cinnost;
    public EntitaId Cil;
    public double Skore;
    public bool Kratka;
    public int Poradi;
}
