using Willage.Sim.Entity.Komponenty;

namespace Willage.Sim.Entity;

/// <summary>Ruční založení entity ze zadaných komponent (profily druhů z JSON přijdou v dalším kroku).</summary>
public static class ZalozeniEntity
{
    /// <summary>Založí entitu s identitou a volitelně s potřebami a povahou. Co se nezadá, entita nemá (není to nulová hodnota, ale chybějící modul).</summary>
    public static EntitaId ZalozRucne(this RegistrEntit registr, IdentitaKomponenta identita,
        PotrebyKomponenta? potreby = null, PovahaKomponenta? povaha = null)
    {
        ArgumentNullException.ThrowIfNull(registr);
        var id = registr.Zaloz();
        registr.Pridej(id, identita);
        if (potreby is { } p) registr.Pridej(id, p);
        if (povaha is { } v) registr.Pridej(id, v);
        return id;
    }
}
