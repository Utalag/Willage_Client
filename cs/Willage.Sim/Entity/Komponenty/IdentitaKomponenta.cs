namespace Willage.Sim.Entity.Komponenty;

/// <summary>Modul <c>identita</c>: kdo to je (druh, role, jméno) a zda jde o hráčovu postavu.</summary>
public readonly record struct IdentitaKomponenta(string Druh, string Role, string Jmeno, bool JeHracovaPostava) : IKomponenta
{
    /// <summary>Prázdný druh → <see cref="ArgumentException"/>.</summary>
    public static IdentitaKomponenta Vytvor(string druh, string role = "", string jmeno = "", bool jeHracovaPostava = false)
    {
        if (string.IsNullOrWhiteSpace(druh)) throw new ArgumentException("druh nesmí být prázdný", nameof(druh));
        return new IdentitaKomponenta(druh, role ?? "", jmeno ?? "", jeHracovaPostava);
    }
}
