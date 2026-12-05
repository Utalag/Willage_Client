using Willage.Sim.Entity.Komponenty;

namespace Willage.Sim.Profily;

/// <summary>Úsek denního rozvrhu: bonus ke skóre činnosti v daném časovém okně.</summary>
public sealed record PravidloRozvrhu(
    string Cinnost,
    double OdHodina,
    double DoHodina,
    double Bonus,
    DruhPotreby? Potreba,
    double MinPotreba);