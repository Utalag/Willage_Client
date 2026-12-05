using Willage.Sim.Entity;
using Willage.Sim.Jadro;
using Willage.Sim.Prostor;

namespace Willage.Sim.Systemy;

/// <summary>
/// Modul <c>prostor</c>: doplní <see cref="PolohaKomponenta.VyskaM"/> z terénu a synchronizuje prostorovou mřížku.
/// Entity neposouvá (pohyb přijde později).
/// </summary>
public sealed class ProstorSystem : ISystem
{
    public string Id => "prostor";

    public void Tik(SvetSimulace svet, Tick tick)
    {
        var polohy = svet.Entity.Sklad<PolohaKomponenta>();
        var entity = polohy.Entity;
        var data = polohy.Data;
        for (int i = 0; i < entity.Length; i++)
        {
            ref var p = ref data[i];
            p.VyskaM = svet.Teren.VyskaV(p.X, p.Z);
            svet.Mrizka.Aktualizuj(entity[i], p.X, p.Z);
        }

        if (svet.Mrizka.Pocet != polohy.Pocet)
            svet.Mrizka.Odstran(id => !polohy.Ma(id));
    }
}