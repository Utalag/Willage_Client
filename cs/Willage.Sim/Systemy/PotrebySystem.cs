using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Udalosti;

namespace Willage.Sim.Systemy;

/// <summary>
/// Systém modulu <c>potreby</c>. V tiku nejdřív zpracuje <see cref="UdalostPotrebaUspokojena"/> předchozího tiku (cíl bez potřeb nebo zrušený
/// se přeskočí), pak všem entitám s <see cref="PotrebyKomponenta"/> přičte <c>sazba × HerniKrok / 3600</c> (sazby jsou za herní hodinu).
/// </summary>
public sealed class PotrebySystem(RustPotreb rust) : ISystem
{
    public string Id => "potreby";

    public void Tik(SvetSimulace svet, Tick tick)
    {
        var sklad = svet.Entity.Sklad<PotrebyKomponenta>();

        foreach (var u in svet.Udalosti.ProTentoTik)
        {
            if (u is not UdalostPotrebaUspokojena s || !sklad.Ma(s.Prijemce)) continue;
            sklad.Vezmi(s.Prijemce).Zmen(s.Druh, -s.Mnozstvi);
        }

        float k = (float)(tick.HerniKrok / 3600.0);
        float dHlad = rust.Hlad * k, dZizen = rust.Zizen * k, dUnava = rust.Unava * k, dStres = rust.Stres * k;
        foreach (ref var p in sklad.Data)
        {
            p.Hlad += dHlad;
            p.Zizen += dZizen;
            p.Unava += dUnava;
            p.Stres += dStres;
        }
    }
}
