using Willage.Organism.Identity;

namespace Willage.Organism.Tests;

/// <summary>Testy definice druhu: povinné závislosti se ověřují už při načtení druhu (<see cref="OrganismDefinition.Load"/>), ne až při vzniku jedince.</summary>
public static class DefinitionTests
{
    static ModuleDescriptor D(string id, string[]? required = null, string[]? optional = null, string[]? owned = null)
        => new(id, ModuleCadence.Slow(), required, optional, owned);

    public static void Run()
    {
        T.Section("OrganismDefinition.Load: ověření při načtení druhu");
        {
            var wolf = OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, new[]
            {
                D("rozhodovani", required: new[] { "potreby" }, optional: new[] { "vnimani" }),
                D("potreby", required: new[] { "identita" }, owned: new[] { "hlad", "unava_body" }),
                IdentityModule.Descriptor,
            });
            T.Is(wolf.SpeciesId == "vlk_obecny" && wolf.Identity.Name == "vlk obecný", "druh se načte");
            T.Is(string.Join(",", wolf.Modules.Select(m => m.Id)) == "identita,potreby,rozhodovani", "moduly druhu v pořadí výpočtu: " + string.Join(",", wolf.Modules.Select(m => m.Id)));
        }
        {
            var slime = OrganismDefinition.Load("sliz", ReferenceCreatures.Goblin, ReferenceCreatures.OnlyIdentity());
            T.Is(slime.Modules.Count == 1 && slime.Modules[0].Id == "identita", "sliz: druh jen s identitou je platný");
        }
        T.Is(OrganismDefinition.Load("zajic_polni", ReferenceCreatures.Hare, new[] { IdentityModule.Descriptor, D("vnimani", required: new[] { "identita" }) }).Modules.Count == 2, "volitelný modul bez volitelné závislosti projde");
        T.Is(OrganismDefinition.Load("zajic_polni", ReferenceCreatures.Hare, new[] { IdentityModule.Descriptor, D("rozhodovani", optional: new[] { "vnimani" }) }).Modules.Count == 2, "chybějící volitelná závislost při načtení nevadí");

        T.Section("OrganismDefinition.Load: chyby při načtení druhu (bez jediného jedince)");
        {
            var e = T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, new[] { IdentityModule.Descriptor, D("rozhodovani", required: new[] { "potreby" }) }),
                ComposeError.MissingRequiredDependency, "chybí povinná závislost při načtení druhu");
            T.Is(e?.ModuleId == "rozhodovani" && e.Related.SequenceEqual(new[] { "potreby" }), "hlášení jmenuje modul a chybějící závislost");
        }
        {
            var e = T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, new[] { D("potreby") }), ComposeError.MissingIdentity, "druh bez identity se nenačte");
            T.Is(e?.ModuleId == "identita", "MissingIdentity jmenuje identitu");
        }
        T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, Array.Empty<ModuleDescriptor>()), ComposeError.MissingIdentity, "druh bez modulů nemá identitu");
        T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, new[] { IdentityModule.Descriptor, D("a", required: new[] { "b" }), D("b", required: new[] { "a" }) }),
            ComposeError.DependencyCycle, "cyklus závislostí při načtení druhu");
        T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, new[] { IdentityModule.Descriptor, D("a", owned: new[] { "x" }), D("b", owned: new[] { "x" }) }),
            ComposeError.DuplicateOwnedValue, "dva vlastníci hodnoty při načtení druhu");
        T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, new[] { IdentityModule.Descriptor, D("a", owned: new[] { "name" }) }),
            ComposeError.DuplicateOwnedValue, "cizí modul si nárokuje hodnotu identity");
        T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, new[] { IdentityModule.Descriptor, IdentityModule.Descriptor }), ComposeError.DuplicateModuleId, "identita dvakrát");
        T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, new[] { IdentityModule.Descriptor, D("a", required: new[] { "Identita" }) }),
            ComposeError.InvalidModule, "překlep v Id závislosti při načtení druhu");
        T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, new[] { IdentityModule.Descriptor, new ModuleDescriptor("a", default) }),
            ComposeError.InvalidModule, "kadence None při načtení druhu");
        T.Throws(() => OrganismDefinition.Load("Vlk", ReferenceCreatures.Wolf, ReferenceCreatures.OnlyIdentity()), ComposeError.InvalidModule, "neplatný klíč druhu (velké písmeno)");
        T.Throws(() => OrganismDefinition.Load("", ReferenceCreatures.Wolf, ReferenceCreatures.OnlyIdentity()), ComposeError.InvalidModule, "prázdný klíč druhu");
        T.Is(ThrowsArgNull(() => OrganismDefinition.Load("vlk_obecny", null!, ReferenceCreatures.OnlyIdentity())), "identita druhu null je chyba");
        T.Is(ThrowsArgNull(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, null!)), "moduly null jsou chyba");

        T.Section("OrganismDefinition.Compose: jedinec podle druhu");
        {
            var potreby = D("potreby", required: new[] { "identita" }, owned: new[] { "hlad" });
            var wolf = OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, new[] { IdentityModule.Descriptor, potreby });
            var facade = wolf.Compose(new IOrganismModule[] { Potreby(new[] { "identita" }, new[] { "hlad" }), ReferenceCreatures.Wolf1() });
            T.Is(facade.Has("identita") && facade.Has("potreby") && ReferenceEquals(facade.Get<IIdentity>().Species, ReferenceCreatures.Wolf), "jedinec složený podle druhu");
            T.Throws(() => wolf.Compose(new IOrganismModule[] { ReferenceCreatures.Wolf1() }), ComposeError.InvalidModule, "jedinci chybí modul z definice druhu");
            T.Throws(() => wolf.Compose(new IOrganismModule[] { Potreby(new[] { "identita" }, new[] { "hlad" }), ReferenceCreatures.Wolf1(), new PerceptionTest() }), ComposeError.InvalidModule, "jedinec má modul navíc");
            T.Throws(() => wolf.Compose(new IOrganismModule[] { Potreby(new[] { "identita" }, new[] { "hlad" }) }), ComposeError.MissingIdentity, "jedinec bez identity selže i při Compose z druhu");
            var e = T.Throws(() => wolf.Compose(new IOrganismModule[] { ReferenceCreatures.Wolf1() }), ComposeError.InvalidModule, "hlášení nesouladu");
            T.Is(e != null && e.Message.Contains("potreby") && e.Message.Contains("vlk_obecny"), "hlášení jmenuje druh a chybějící modul: " + e?.Message);
        }
        {
            var slime = OrganismDefinition.Load("sliz", ReferenceCreatures.Goblin, ReferenceCreatures.OnlyIdentity());
            var facade = slime.Compose(new IOrganismModule[] { new IdentityModule(ReferenceCreatures.Goblin, "sliz", Sex.Asexual, 3) });
            T.Is(facade.Get<IIdentity>().Sex == Sex.Asexual, "sliz bez pohlaví složený z druhu jen s identitou");
        }

        T.Section("OrganismDefinition.Compose: IIdentity.Species musí být tentýž objekt jako definice");
        {
            var wolf = OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.OnlyIdentity());
            T.Is(ReferenceEquals(wolf.Compose(new IOrganismModule[] { ReferenceCreatures.Wolf1() }).Get<IIdentity>().Species, wolf.Identity), "vlk složený ze svého druhu");
            var e = T.Throws(() => wolf.Compose(new IOrganismModule[] { ReferenceCreatures.Hind() }), ComposeError.SpeciesMismatch, "laň v definici vlka");
            T.Is(e?.ModuleId == ModuleIds.Identity && e.Related.Contains("vlk_obecny") && e.Message.Contains("vlk_obecny"), "SpeciesMismatch jmenuje druh: " + e?.Message);
            var copy = new SpeciesIdentity("vlk obecný", new[] { "dravec", "hrozba" }, DangerLevel.High, 2008, SpeciesRarity.Rare, 3);
            T.Throws(() => wolf.Compose(new IOrganismModule[] { new IdentityModule(copy, "", Sex.Female, 1460) }),
                ComposeError.SpeciesMismatch, "stejná pole druhu, ale jiná instance");
        }

        T.Section("OrganismDefinition.Compose: deklarace instance se musí shodovat s ModuleDescriptor (obsah, ne reference)");
        {
            var descriptor = D("potreby", required: new[] { "identita" }, optional: new[] { "vnimani" }, owned: new[] { "hlad", "zizen" });
            var wolf = OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, new[] { IdentityModule.Descriptor, descriptor });
            // jiné instance polí, jiné pořadí vlastněných hodnot — obsah je stejný
            var matching = new TestModule("potreby", required: new[] { "identita" }, optional: new[] { "vnimani" }, owned: new[] { "zizen", "hlad" }, cadence: ModuleCadence.Slow());
            T.Is(wolf.Compose(new IOrganismModule[] { matching, ReferenceCreatures.Wolf1() }).Has("potreby"), "stejný obsah deklarace, jiná reference i pořadí, projde");
            T.Throws(() => wolf.Compose(new IOrganismModule[] { new TestModule("potreby", required: Array.Empty<string>(), optional: new[] { "vnimani" }, owned: new[] { "hlad", "zizen" }, cadence: ModuleCadence.Slow()), ReferenceCreatures.Wolf1() }),
                ComposeError.ModuleMismatch, "jiné povinné závislosti");
            T.Throws(() => wolf.Compose(new IOrganismModule[] { new TestModule("potreby", required: new[] { "identita" }, optional: Array.Empty<string>(), owned: new[] { "hlad", "zizen" }, cadence: ModuleCadence.Slow()), ReferenceCreatures.Wolf1() }),
                ComposeError.ModuleMismatch, "chybějící volitelná závislost v instanci");
            T.Throws(() => wolf.Compose(new IOrganismModule[] { new TestModule("potreby", required: new[] { "identita" }, optional: new[] { "vnimani" }, owned: new[] { "hlad" }, cadence: ModuleCadence.Slow()), ReferenceCreatures.Wolf1() }),
                ComposeError.ModuleMismatch, "jiné vlastněné hodnoty");
            var e = T.Throws(() => wolf.Compose(new IOrganismModule[] { new TestModule("potreby", required: new[] { "identita" }, optional: new[] { "vnimani" }, owned: new[] { "hlad", "zizen" }, cadence: ModuleCadence.EverySeconds(1)), ReferenceCreatures.Wolf1() }),
                ComposeError.ModuleMismatch, "jiná kadence");
            T.Is(e?.ModuleId == "potreby" && e.Message.Contains("vlk_obecny"), "ModuleMismatch jmenuje modul a druh: " + e?.Message);
        }
    }

    /// <summary>Zkušební <c>potreby</c> s kadencí <see cref="ModuleCadence.Slow"/>, aby seděla na deklaraci z <see cref="D"/>.</summary>
    static TestModule Potreby(string[] required, string[] owned)
        => new("potreby", required: required, owned: owned, cadence: ModuleCadence.Slow());

    static bool ThrowsArgNull(Action action) { try { action(); return false; } catch (ArgumentNullException) { return true; } }
}
