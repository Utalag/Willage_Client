using Willage.Sim.Entity;

namespace Willage.Sim.Rozhodovani;

/// <summary>Aktuální záměr entity (co chce dělat a proč); měnit přes <c>ref</c>.</summary>
public struct ZamerKomponenta : IKomponenta
{
    public string Cinnost;
    public EntitaId Cil;
    public double Skore;
    public double ZacatekHerniS;
    public bool JePrilezitost;
    public bool Hotovo;
    public bool Naleha;
    public string OdlozenaCinnost;
    public EntitaId OdlozenyCil;
    public double OdlozeneSkore;
    public long PosledniPrepocetTik;
}