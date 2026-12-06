using Willage.Organism.Identity;

namespace Willage.Organism.Tests;

/// <summary>
/// <b>Pracovní testovací data</b> referenčních tvorů (laň, zajíc, vlk, vesničan, skřet) z Willage-source
/// (<c>organismus-m01-referencni-tvorove.md</c>, sekce „Testovací data M01“). Hodnoty jsou NÁVRH odvozený ze zdrojů,
/// u skřeta bez zdroje; nejsou to závazné herní hodnoty. Rok = 365 dní. Id <c>clovek</c> a <c>skret</c> jsou návrhy.
/// </summary>
public static class ReferenceCreatures
{
    /// <summary>Jelen evropský (laň je jeho samice, instance).</summary>
    public static SpeciesIdentity Deer { get; } = new("jelen evropský", new[] { "lovna_zver" }, DangerLevel.Low, 3833, SpeciesRarity.Common, 2);
    /// <summary>Zajíc polní.</summary>
    public static SpeciesIdentity Hare { get; } = new("zajíc polní", new[] { "lovna_zver", "samotar" }, DangerLevel.VeryLow, 913, SpeciesRarity.Common, 2);
    /// <summary>Vlk obecný.</summary>
    public static SpeciesIdentity Wolf { get; } = new("vlk obecný", new[] { "dravec", "hrozba" }, DangerLevel.High, 2008, SpeciesRarity.Rare, 3);
    /// <summary>Člověk (vesničan je instance, role pro pozdější modul).</summary>
    public static SpeciesIdentity Human { get; } = new("člověk", new[] { "humanoid" }, DangerLevel.Low, 26645, SpeciesRarity.Common, 3);
    /// <summary>Skřet (herní návrh bez zdroje).</summary>
    public static SpeciesIdentity Goblin { get; } = new("skřet", new[] { "humanoid", "hrozba" }, DangerLevel.Medium, 10950, SpeciesRarity.Uncommon, 3);

    /// <summary>Laň: samice jelena, 5 let.</summary>
    public static IdentityModule Hind() => new(Deer, "", Sex.Female, 1825);
    /// <summary>Zajíc: samec, 1 rok.</summary>
    public static IdentityModule Hare1() => new(Hare, "", Sex.Male, 365);
    /// <summary>Vlk: samice, 4 roky.</summary>
    public static IdentityModule Wolf1() => new(Wolf, "", Sex.Female, 1460);
    /// <summary>Vesničan Tomáš: člověk, samec, 30 let.</summary>
    public static IdentityModule Villager() => new(Human, "Tomáš", Sex.Male, 10950);
    /// <summary>Skřet Grak: samec, 15 let.</summary>
    public static IdentityModule Grak() => new(Goblin, "Grak", Sex.Male, 5475);

    /// <summary>Deklarace modulů pro druh: samotná <c>identita</c> (sliz, zvěř v prvním kroku).</summary>
    public static ModuleDescriptor[] OnlyIdentity() => new[] { IdentityModule.Descriptor };
}
