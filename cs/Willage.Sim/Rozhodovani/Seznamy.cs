using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Profily;

namespace Willage.Sim.Rozhodovani;

/// <summary>Určení vztahu podle výjimek jedince a seznamů v profilu druhu.</summary>
public static class Seznamy
{
    static readonly StringComparer Text = StringComparer.OrdinalIgnoreCase;

    /// <inheritdoc cref="Vztah"/>
    public static Vztah VztahK(ProfilDruhu profil, SeznamyKomponenta? jedinci, EntitaId protejsek,
        IdentitaKomponenta identitaProtejsku)
    {
        if (jedinci is { } j)
        {
            if (j.Blacklist is not null && j.Blacklist.Contains(protejsek)) return Vztah.Ohrozeni;
            if (j.Whitelist is not null && j.Whitelist.Contains(protejsek)) return Vztah.Bezpeci;
        }

        if (NaSeznamu(profil.Blacklist, identitaProtejsku)) return Vztah.Ohrozeni;
        if (NaSeznamu(profil.Whitelist, identitaProtejsku)) return Vztah.Bezpeci;
        return Vztah.Nezarazeny;
    }

    static bool NaSeznamu(IReadOnlyList<string> seznam, IdentitaKomponenta identita)
    {
        for (int i = 0; i < seznam.Count; i++)
        {
            var polozka = seznam[i];
            if (Text.Equals(polozka, identita.Druh) || Text.Equals(polozka, identita.Role)) return true;
        }
        return false;
    }
}