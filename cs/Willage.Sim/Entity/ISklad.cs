namespace Willage.Sim.Entity;

/// <summary>Netypové rozhraní skladu, aby registr uměl při zrušení entity odebrat všechny její komponenty.</summary>
internal interface ISklad
{
    Type TypKomponenty { get; }
    bool Ma(EntitaId id);
    bool Odeber(EntitaId id);
}
