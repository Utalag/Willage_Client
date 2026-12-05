using Willage.Sim.Entity;

namespace Willage.Sim.Rozhodovani;

/// <summary>Výjimky whitelist/blacklist pro konkrétní jedince (druhá vrstva nad pravidly druhu).</summary>
public struct SeznamyKomponenta : IKomponenta
{
    public HashSet<EntitaId>? Whitelist;
    public HashSet<EntitaId>? Blacklist;

    /// <summary>Přidá entitu na whitelist jedince; id musí být platné.</summary>
    public void PridejDoWhitelistu(EntitaId id)
    {
        if (!id.JePlatne) throw new ArgumentException("neplatné id entity", nameof(id));
        Whitelist ??= new HashSet<EntitaId>();
        Whitelist.Add(id);
    }

    /// <summary>Přidá entitu na blacklist jedince.</summary>
    public void PridejDoBlacklistu(EntitaId id)
    {
        if (!id.JePlatne) throw new ArgumentException("neplatné id entity", nameof(id));
        Blacklist ??= new HashSet<EntitaId>();
        Blacklist.Add(id);
    }
}