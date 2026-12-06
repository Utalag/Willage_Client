using Willage.Organism.Identity;

namespace Willage.Organism.Tests;

/// <summary>Testy modulu <c>identita</c> (M01) na pracovních testovacích datech, viz <see cref="ReferenceCreatures"/>.</summary>
public static class IdentityTests
{
    public static void Run()
    {
        SpeciesFields();
        HasTag();
        Individuals();
        SexEnum();
        SpeciesValidation();
        ModuleContract();
    }

    static void SpeciesFields()
    {
        T.Section("M01 druh: šestice polí Name, OrganismTags, Danger, LifespanDays, Rarity, TrophicLevel (testovací data)");
        var deer = ReferenceCreatures.Deer;
        T.Is(deer.Name == "jelen evropský" && deer.OrganismTags.SequenceEqual(new[] { "lovna_zver" }) && deer.Danger == DangerLevel.Low
            && deer.LifespanDays == 3833 && deer.Rarity == SpeciesRarity.Common && deer.TrophicLevel == 2, "jelen: pole se uloží");
        var hare = ReferenceCreatures.Hare;
        T.Is(hare.OrganismTags.SequenceEqual(new[] { "lovna_zver", "samotar" }) && hare.Danger == DangerLevel.VeryLow && hare.LifespanDays == 913, "zajíc: štítky, nebezpečnost, délka života");
        var wolf = ReferenceCreatures.Wolf;
        T.Is(wolf.Danger == DangerLevel.High && wolf.Rarity == SpeciesRarity.Rare && wolf.LifespanDays == 2008 && wolf.TrophicLevel == 3, "vlk: High, Rare, 2008, hladina 3");
        T.Is(ReferenceCreatures.Human.LifespanDays == 26645 && ReferenceCreatures.Human.OrganismTags.SequenceEqual(new[] { "humanoid" }), "člověk: 26645 dní, humanoid");
        var goblin = ReferenceCreatures.Goblin;
        T.Is(goblin.Danger == DangerLevel.Medium && goblin.Rarity == SpeciesRarity.Uncommon && goblin.LifespanDays == 10950, "skřet: Medium, Uncommon, 10950");
    }

    static void HasTag()
    {
        T.Section("M01 HasTag");
        var wolf = ReferenceCreatures.Wolf1();
        T.Is(wolf.HasTag("dravec") && wolf.HasTag("hrozba"), "vlk má dravec i hrozba");
        var villager = ReferenceCreatures.Villager();
        T.Is(villager.HasTag("humanoid") && !villager.HasTag("hrozba"), "vesničan má humanoid, ale ne hrozba");
        var grak = ReferenceCreatures.Grak();
        T.Is(grak.HasTag("humanoid") && grak.HasTag("hrozba"), "skřet má humanoid i hrozba");
        T.Is(!ReferenceCreatures.Hare1().HasTag("dravec") && ReferenceCreatures.Hare1().HasTag("samotar"), "zajíc nemá dravec, má samotar");
        T.Is(!wolf.HasTag("neexistuje") && !wolf.HasTag(""), "neznámý a prázdný štítek: false");
        T.Is(!wolf.HasTag("Dravec"), "štítky se porovnávají přesně (malá písmena)");
        T.Is(ReferenceCreatures.Deer.HasTag("lovna_zver") && !ReferenceCreatures.Deer.HasTag("dravec"), "HasTag i přímo na druhu");
        T.Is(ThrowsArgNull(() => wolf.HasTag(null!)), "HasTag(null) hodí ArgumentNullException");
        IIdentity viaInterface = wolf;
        T.Is(viaInterface.HasTag("hrozba"), "HasTag přes rozhraní IIdentity");
    }

    static void Individuals()
    {
        T.Section("M01 jedinec: Name, Sex, AgeDays");
        var hind = ReferenceCreatures.Hind();
        T.Is(hind.Name == "" && hind.Sex == Sex.Female && hind.AgeDays == 1825 && ReferenceEquals(hind.Species, ReferenceCreatures.Deer), "laň: prázdné jméno, Female, 1825 dní, sdílený druh");
        var villager = ReferenceCreatures.Villager();
        T.Is(villager.Name == "Tomáš" && villager.Sex == Sex.Male && villager.AgeDays == 10950, "vesničan Tomáš: Male, 10950");
        var grak = ReferenceCreatures.Grak();
        T.Is(grak.Name == "Grak" && grak.AgeDays == 5475, "skřet Grak: 5475");
        T.Is(ReferenceCreatures.Hare1().Sex == Sex.Male && ReferenceCreatures.Hare1().AgeDays == 365, "zajíc: Male, 365");
        T.Is(ReferenceCreatures.Wolf1().Sex == Sex.Female && ReferenceCreatures.Wolf1().AgeDays == 1460, "vlk: Female, 1460");

        T.Is(new IdentityModule(ReferenceCreatures.Hare, "", Sex.Male, 365).Name == "", "prázdné jméno projde (zvířata)");
        T.Is(ThrowsArgNull(() => new IdentityModule(ReferenceCreatures.Hare, null!, Sex.Male, 365)), "jméno null je chyba");
        T.Is(ThrowsArgNull(() => new IdentityModule(null!, "x", Sex.Male, 1)), "druh null je chyba");
        T.Is(new IdentityModule(ReferenceCreatures.Hare, "", Sex.Male, 0).AgeDays == 0, "věk 0 (novorozenec) projde");
        T.Is(ThrowsRange(() => new IdentityModule(ReferenceCreatures.Hare, "", Sex.Male, -1)), "záporný věk je chyba");
        T.Is(ThrowsRange(() => new IdentityModule(ReferenceCreatures.Hare, "", Sex.Male, double.NaN)), "věk NaN je chyba");
        T.Is(ThrowsRange(() => new IdentityModule(ReferenceCreatures.Hare, "", Sex.Male, double.PositiveInfinity)), "věk nekonečno je chyba");
        var old = new IdentityModule(ReferenceCreatures.Hare, "", Sex.Male, 1500);
        T.Is(old.AgeDays > old.Species.LifespanDays, "věk nad typickou délku života je v pořádku (zajíc 1500 > 913)");
    }

    static void SexEnum()
    {
        T.Section("M01 Sex (odsouhlaseno 2026-12-06)");
        T.Is(default(Sex) == Sex.Unknown, "výchozí Sex je Unknown");
        foreach (var sex in Enum.GetValues<Sex>())
            T.Is(new IdentityModule(ReferenceCreatures.Hare, "", sex, 1).Sex == sex, "Sex " + sex + " projde");
        var slime = new IdentityModule(ReferenceCreatures.Goblin, "sliz", Sex.Asexual, 10);
        T.Is(slime.Sex == Sex.Asexual, "bez pohlaví (Asexual) pro sliz");
        T.Is(ThrowsRange(() => new IdentityModule(ReferenceCreatures.Hare, "", (Sex)99, 1)), "neznámá hodnota Sex je chyba");
        T.Is(ThrowsRange(() => new IdentityModule(ReferenceCreatures.Hare, "", (Sex)(-1), 1)), "záporná hodnota Sex je chyba");
        T.Is(Enum.GetNames<Sex>().SequenceEqual(new[] { "Unknown", "Male", "Female", "Hermaphrodite", "Asexual" }), "hodnoty Sex podle docs");
    }

    static void SpeciesValidation()
    {
        T.Section("M01 druh: validace polí");
        var tags = new[] { "lovna_zver" };
        T.Is(ThrowsArg(() => new SpeciesIdentity("", tags, DangerLevel.Low, 1, SpeciesRarity.Common, 2)), "prázdný název je chyba");
        T.Is(ThrowsArg(() => new SpeciesIdentity("  ", tags, DangerLevel.Low, 1, SpeciesRarity.Common, 2)), "název jen z mezer je chyba");
        T.Is(ThrowsArgNull(() => new SpeciesIdentity("x", null!, DangerLevel.Low, 1, SpeciesRarity.Common, 2)), "štítky null jsou chyba");
        T.Is(new SpeciesIdentity("x", Array.Empty<string>(), DangerLevel.Low, 1, SpeciesRarity.Common, 2).OrganismTags.Count == 0, "druh bez štítků je platný");
        T.Is(ThrowsArg(() => new SpeciesIdentity("x", new[] { "Dravec" }, DangerLevel.Low, 1, SpeciesRarity.Common, 2)), "štítek s velkým písmenem je chyba");
        T.Is(ThrowsArg(() => new SpeciesIdentity("x", new[] { "" }, DangerLevel.Low, 1, SpeciesRarity.Common, 2)), "prázdný štítek je chyba");
        T.Is(ThrowsArg(() => new SpeciesIdentity("x", new[] { "dravec", "dravec" }, DangerLevel.Low, 1, SpeciesRarity.Common, 2)), "duplicitní štítek je chyba");
        T.Is(ThrowsRange(() => new SpeciesIdentity("x", tags, DangerLevel.None, 1, SpeciesRarity.Common, 2)), "Danger None je chyba");
        T.Is(ThrowsRange(() => new SpeciesIdentity("x", tags, (DangerLevel)42, 1, SpeciesRarity.Common, 2)), "Danger mimo enum je chyba");
        T.Is(ThrowsRange(() => new SpeciesIdentity("x", tags, DangerLevel.Low, 0, SpeciesRarity.Common, 2)), "LifespanDays 0 je chyba");
        T.Is(ThrowsRange(() => new SpeciesIdentity("x", tags, DangerLevel.Low, -5, SpeciesRarity.Common, 2)), "záporný LifespanDays je chyba");
        T.Is(ThrowsRange(() => new SpeciesIdentity("x", tags, DangerLevel.Low, double.NaN, SpeciesRarity.Common, 2)), "LifespanDays NaN je chyba");
        T.Is(ThrowsRange(() => new SpeciesIdentity("x", tags, DangerLevel.Low, 1, SpeciesRarity.None, 2)), "Rarity None je chyba");
        T.Is(ThrowsRange(() => new SpeciesIdentity("x", tags, DangerLevel.Low, 1, (SpeciesRarity)9, 2)), "Rarity mimo enum je chyba");
        T.Is(ThrowsRange(() => new SpeciesIdentity("x", tags, DangerLevel.Low, 1, SpeciesRarity.Common, 0)), "TrophicLevel 0 je chyba");
        T.Is(ThrowsRange(() => new SpeciesIdentity("x", tags, DangerLevel.Low, 1, SpeciesRarity.Common, 5)), "TrophicLevel 5 je chyba");
        T.Is(new SpeciesIdentity("x", tags, DangerLevel.Low, 1, SpeciesRarity.Common, 1).TrophicLevel == 1
            && new SpeciesIdentity("x", tags, DangerLevel.High, 0.5, SpeciesRarity.Rare, 4).TrophicLevel == 4, "krajní hladiny 1 a 4 projdou");
        T.Is(default(DangerLevel) == DangerLevel.None && default(SpeciesRarity) == SpeciesRarity.None, "default enumů je None (neplatné)");

        // štítky jsou kopie jen ke čtení: změna vstupního pole druh nezmění, nelze přetypovat na string[]
        var input = new[] { "dravec" };
        var species = new SpeciesIdentity("x", input, DangerLevel.Low, 1, SpeciesRarity.Common, 2);
        input[0] = "zmena";
        T.Is(species.HasTag("dravec") && !species.HasTag("zmena"), "druh drží kopii štítků");
        T.Is(species.OrganismTags is not string[], "OrganismTags nelze přetypovat na string[]");
        T.Is(species.OrganismTags is System.Collections.ObjectModel.ReadOnlyCollection<string>, "OrganismTags je ReadOnlyCollection");
        T.Is(ThrowsNotSupported(() => ((IList<string>)species.OrganismTags)[0] = "x"), "prvek štítků nelze přepsat");
        T.Is(ThrowsNotSupported(() => ((IList<string>)species.OrganismTags).Add("x")), "štítek nelze přidat");
        T.Is(ReferenceCreatures.Hare.OrganismTags is not string[] && ReferenceCreatures.Hare.OrganismTags.Count == 2, "štítky referenčních druhů jsou taky jen ke čtení");
    }

    static void ModuleContract()
    {
        T.Section("M01 modul identita: kontrakt a zapojení do fasády");
        var module = ReferenceCreatures.Wolf1();
        T.Is(module.Id == "identita" && module.Id == ModuleIds.Identity, "Id modulu je identita");
        T.Is(module.RequiredDependencies.Count == 0 && module.OptionalDependencies.Count == 0, "identita nemá závislosti");
        T.Is(module.OwnedValues.OrderBy(x => x).SequenceEqual(new[] { "age_days", "name", "sex" }), "identita vlastní name, sex, age_days");
        T.Is(module.Cadence.Kind == CadenceKind.GameHourToDay && module.Cadence.IntervalTicks == ModuleCadence.TicksPerGameHour, "kadence identity: herní hodina–den");
        T.Is(IdentityModule.Descriptor.Id == module.Id && IdentityModule.Descriptor.OwnedValues.SequenceEqual(module.OwnedValues)
            && IdentityModule.Descriptor.Cadence == module.Cadence && IdentityModule.Descriptor.RequiredDependencies.Count == 0, "Descriptor odpovídá modulu");

        var facade = OrganismFacade.Compose(new IOrganismModule[] { ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAttributesModule() });
        T.Is(facade.Get<IIdentity>() is IdentityModule && facade.Find<IIdentity>()!.Species.Name == "vlk obecný", "fasáda vrací identitu přes IIdentity");
        T.Is(facade.Modules.OwnerOf(IdentityModule.NameKey) == "identita" && facade.Modules.OwnerOf(IdentityModule.SexKey) == "identita" && facade.Modules.OwnerOf(IdentityModule.AgeDaysKey) == "identita", "OwnerOf name / sex / age_days = identita");
        T.Is(facade.Modules.CanWrite("identita", "sex") && !facade.Modules.CanWrite("potreby", "sex"), "jen identita smí zapisovat pohlaví");
        T.Throws(() => OrganismFacade.Compose(new IOrganismModule[] { ReferenceCreatures.Wolf1(), ReferenceCreatures.Hind(), ReferenceCreatures.WolfAttributesModule() }), ComposeError.DuplicateModuleId, "dvě identity v jedné entitě");
        T.Throws(() => OrganismFacade.Compose(new IOrganismModule[] { new NullListModule(), ReferenceCreatures.MinimalAttributesModule() }), ComposeError.InvalidModule, "modul vracející null seznam");
    }

    sealed class NullListModule : IOrganismModule
    {
        public string Id => "identita";
        public IReadOnlyCollection<string> RequiredDependencies => null!;
        public IReadOnlyCollection<string> OptionalDependencies => Array.Empty<string>();
        public IReadOnlyCollection<string> OwnedValues => Array.Empty<string>();
        public ModuleCadence Cadence => ModuleCadence.OnEvent;
    }

    static bool ThrowsArg(Action action) { try { action(); return false; } catch (ArgumentOutOfRangeException) { return false; } catch (ArgumentNullException) { return false; } catch (ArgumentException) { return true; } }
    static bool ThrowsArgNull(Action action) { try { action(); return false; } catch (ArgumentNullException) { return true; } }
    static bool ThrowsRange(Action action) { try { action(); return false; } catch (ArgumentOutOfRangeException) { return true; } }
    static bool ThrowsNotSupported(Action action) { try { action(); return false; } catch (NotSupportedException) { return true; } }
}
