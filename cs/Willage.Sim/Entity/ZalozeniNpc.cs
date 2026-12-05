using Willage.Sim.Cinnosti;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;

namespace Willage.Sim.Entity;

/// <summary>Zadání pro založení NPC ve scéně.</summary>
public sealed record ZadaniNpc(string Jmeno, double X, double Z, PotrebyKomponenta Potreby, string Povaha = "klidná");

/// <summary>Továrna vesničana a zvěře z profilu: komponenty života + zápis do mřížky.</summary>
public static class ZalozeniNpc
{
    /// <summary>Založí entitu druhu <paramref name="druh"/> s rolí vesničana.</summary>
    public static EntitaId ZalozNpc(this SvetSimulace svet, string druh, ZadaniNpc zadani) =>
        ZalozZProfilu(svet, druh, "vesnican", zadani);

    /// <summary>Založí zvěř: <paramref name="role"/> je např. lan, zver, dravec.</summary>
    public static EntitaId ZalozZver(this SvetSimulace svet, string druh, string role, ZadaniNpc zadani) =>
        ZalozZProfilu(svet, druh, role, zadani);

    static EntitaId ZalozZProfilu(SvetSimulace svet, string druh, string role, ZadaniNpc zadani)
    {
        ArgumentNullException.ThrowIfNull(svet);
        var id = svet.Entity.Zaloz();
        svet.Entity.Pridej(id, IdentitaKomponenta.Vytvor(druh, role, zadani.Jmeno));
        svet.Entity.Pridej(id, new PolohaKomponenta(zadani.X, zadani.Z));
        svet.Entity.Pridej(id, CinnostKomponenta.Pro(zadani.X, zadani.Z));
        svet.Entity.Pridej(id, new ZamerKomponenta { Naleha = true });
        svet.Entity.Pridej(id, zadani.Potreby);
        svet.Entity.Pridej(id, PovahaKomponenta.Vytvor(zadani.Povaha));
        svet.Entity.Pridej(id, new SeznamyKomponenta());
        svet.Mrizka.Aktualizuj(id, zadani.X, zadani.Z);
        return id;
    }
}