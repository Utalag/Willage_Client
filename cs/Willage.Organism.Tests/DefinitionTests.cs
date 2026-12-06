using Willage.Organism.Anatomy;
using Willage.Organism.Attributes;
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
            var wolf = OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes, new[]
            {
                D("rozhodovani", required: new[] { "potreby" }, optional: new[] { "vnimani" }),
                D("potreby", required: new[] { "identita" }, owned: new[] { "hlad", "unava_body" }),
                IdentityModule.Descriptor,
                AttributesModule.DescriptorFor(AttributeSet.Animal),
            });
            T.Is(wolf.SpeciesId == "vlk_obecny" && wolf.Identity.Name == "vlk obecný", "druh se načte");
            T.Is(string.Join(",", wolf.Modules.Select(m => m.Id)) == "identita,potreby,rozhodovani,atributy", "moduly druhu v pořadí výpočtu: " + string.Join(",", wolf.Modules.Select(m => m.Id)));
        }
        {
            var slime = OrganismDefinition.Load("sliz", ReferenceCreatures.Goblin, ReferenceCreatures.MinimalAnimalAttributes,
                ReferenceCreatures.IdentityAndAttributes(AttributeSet.Animal));
            T.Is(slime.Modules.Count == 2 && slime.Modules[0].Id == "identita" && slime.Anatomy is null, "sliz: identita + atributy bez anatomie");
        }
        T.Is(OrganismDefinition.Load("zajic_polni", ReferenceCreatures.Hare, ReferenceCreatures.HareAttributes,
            ReferenceCreatures.IdentityAndAttributes(AttributeSet.Animal).Concat(new[] { D("vnimani", required: new[] { "identita" }) })).Modules.Count == 3,
            "volitelný modul bez volitelné závislosti projde");
        T.Is(OrganismDefinition.Load("zajic_polni", ReferenceCreatures.Hare, ReferenceCreatures.HareAttributes,
            ReferenceCreatures.IdentityAndAttributes(AttributeSet.Animal).Concat(new[] { D("rozhodovani", optional: new[] { "vnimani" }) })).Modules.Count == 3,
            "chybějící volitelná závislost při načtení nevadí");

        T.Section("OrganismDefinition.Load: chyby při načtení druhu (bez jediného jedince)");
        {
            var e = T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes, new[]
            {
                IdentityModule.Descriptor, AttributesModule.DescriptorFor(AttributeSet.Animal),
                D("rozhodovani", required: new[] { "potreby" }),
            }), ComposeError.MissingRequiredDependency, "chybí povinná závislost při načtení druhu");
            T.Is(e?.ModuleId == "rozhodovani" && e.Related.SequenceEqual(new[] { "potreby" }), "hlášení jmenuje modul a chybějící závislost");
        }
        {
            var e = T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes, new[] { D("potreby") }),
                ComposeError.MissingIdentity, "druh bez identity se nenačte");
            T.Is(e?.ModuleId == "identita", "MissingIdentity jmenuje identitu");
        }
        T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes, Array.Empty<ModuleDescriptor>()),
            ComposeError.MissingIdentity, "druh bez modulů nemá identitu");
        T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes,
            new[] { IdentityModule.Descriptor }), ComposeError.MissingAttributes, "druh bez atributů se nenačte");
        {
            var e = T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes, new[]
            {
                IdentityModule.Descriptor, AttributesModule.DescriptorFor(AttributeSet.Humanoid),
            }), ComposeError.InvalidModule, "deklarace atributů humanoida u zvířecí sady se při Load odmítne");
            T.Is(e?.ModuleId == ModuleIds.Attributes && e.Message.Contains("atributy"), "Load jmenuje nesoulad deklarace atributů: " + e?.Message);
        }
        T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes, new[]
        {
            IdentityModule.Descriptor, AttributesModule.DescriptorFor(AttributeSet.Animal),
            D("a", required: new[] { "b" }), D("b", required: new[] { "a" }),
        }), ComposeError.DependencyCycle, "cyklus závislostí při načtení druhu");
        T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes, new[]
        {
            IdentityModule.Descriptor, AttributesModule.DescriptorFor(AttributeSet.Animal),
            D("a", owned: new[] { "x" }), D("b", owned: new[] { "x" }),
        }), ComposeError.DuplicateOwnedValue, "dva vlastníci hodnoty při načtení druhu");
        T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes, new[]
        {
            IdentityModule.Descriptor, AttributesModule.DescriptorFor(AttributeSet.Animal), D("a", owned: new[] { "name" }),
        }), ComposeError.DuplicateOwnedValue, "cizí modul si nárokuje hodnotu identity");
        T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes, new[]
        {
            IdentityModule.Descriptor, IdentityModule.Descriptor, AttributesModule.DescriptorFor(AttributeSet.Animal),
        }), ComposeError.DuplicateModuleId, "identita dvakrát");
        T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes, new[]
        {
            IdentityModule.Descriptor, AttributesModule.DescriptorFor(AttributeSet.Animal), D("a", required: new[] { "Identita" }),
        }), ComposeError.InvalidModule, "překlep v Id závislosti při načtení druhu");
        T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes, new[]
        {
            IdentityModule.Descriptor, AttributesModule.DescriptorFor(AttributeSet.Animal), new ModuleDescriptor("a", default),
        }), ComposeError.InvalidModule, "kadence None při načtení druhu");
        T.Throws(() => OrganismDefinition.Load("Vlk", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes,
            ReferenceCreatures.IdentityAndAttributes(AttributeSet.Animal)), ComposeError.InvalidModule, "neplatný klíč druhu (velké písmeno)");
        T.Throws(() => OrganismDefinition.Load("", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes,
            ReferenceCreatures.IdentityAndAttributes(AttributeSet.Animal)), ComposeError.InvalidModule, "prázdný klíč druhu");
        T.Is(ThrowsArgNull(() => OrganismDefinition.Load("vlk_obecny", null!, ReferenceCreatures.WolfAttributes,
            ReferenceCreatures.IdentityAndAttributes(AttributeSet.Animal))), "identita druhu null je chyba");
        T.Is(ThrowsArgNull(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, null!,
            ReferenceCreatures.IdentityAndAttributes(AttributeSet.Animal))), "atributy druhu null jsou chyba");
        T.Is(ThrowsArgNull(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes, null!)), "moduly null jsou chyba");

        T.Section("OrganismDefinition.Load: nesoulad anatomie a deklarací");
        T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes,
            ReferenceCreatures.WithAnatomy(AttributeSet.Animal), anatomy: null), ComposeError.InvalidModule, "deklarace anatomie bez SpeciesAnatomy");
        T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes,
            ReferenceCreatures.IdentityAndAttributes(AttributeSet.Animal), anatomy: ReferenceCreatures.WolfAnatomy),
            ComposeError.InvalidModule, "SpeciesAnatomy bez deklarace anatomie");

        T.Section("OrganismDefinition.Compose: jedinec podle druhu");
        {
            var potreby = D("potreby", required: new[] { "identita" }, owned: new[] { "hlad" });
            var wolf = OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes, new[]
            {
                IdentityModule.Descriptor, AttributesModule.DescriptorFor(AttributeSet.Animal), potreby,
            });
            var facade = wolf.Compose(new IOrganismModule[] { Potreby(new[] { "identita" }, new[] { "hlad" }), ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAttributesModule() });
            T.Is(facade.Has("identita") && facade.Has("potreby") && facade.Has("atributy") && ReferenceEquals(facade.Get<IIdentity>().Species, ReferenceCreatures.Wolf), "jedinec složený podle druhu");
            T.Throws(() => wolf.Compose(new IOrganismModule[] { ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAttributesModule() }), ComposeError.InvalidModule, "jedinci chybí modul z definice druhu");
            T.Throws(() => wolf.Compose(new IOrganismModule[] { Potreby(new[] { "identita" }, new[] { "hlad" }), ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAttributesModule(), new PerceptionTest() }), ComposeError.InvalidModule, "jedinec má modul navíc");
            T.Throws(() => wolf.Compose(new IOrganismModule[] { Potreby(new[] { "identita" }, new[] { "hlad" }) }), ComposeError.MissingIdentity, "jedinec bez identity selže i při Compose z druhu");
            var e = T.Throws(() => wolf.Compose(new IOrganismModule[] { ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAttributesModule() }), ComposeError.InvalidModule, "hlášení nesouladu");
            T.Is(e != null && e.Message.Contains("potreby") && e.Message.Contains("vlk_obecny"), "hlášení jmenuje druh a chybějící modul: " + e?.Message);
        }
        {
            var slime = OrganismDefinition.Load("sliz", ReferenceCreatures.Goblin, ReferenceCreatures.MinimalAnimalAttributes,
                ReferenceCreatures.IdentityAndAttributes(AttributeSet.Animal));
            var facade = slime.Compose(new IOrganismModule[]
            {
                new IdentityModule(ReferenceCreatures.Goblin, "sliz", Sex.Asexual, 3),
                ReferenceCreatures.MinimalAttributesModule(),
            });
            T.Is(facade.Get<IIdentity>().Sex == Sex.Asexual && !facade.Has("anatomie"), "sliz: identita + atributy bez anatomie");
        }

        T.Section("OrganismDefinition.Compose: IIdentity.Species musí být tentýž objekt jako definice");
        {
            var wolf = OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes,
                ReferenceCreatures.IdentityAndAttributes(AttributeSet.Animal));
            T.Is(ReferenceEquals(wolf.Compose(new IOrganismModule[] { ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAttributesModule() }).Get<IIdentity>().Species, wolf.Identity), "vlk složený ze svého druhu");
            var e = T.Throws(() => wolf.Compose(new IOrganismModule[] { ReferenceCreatures.Hind(), ReferenceCreatures.HindAttributes() }), ComposeError.SpeciesMismatch, "laň v definici vlka (identita)");
            T.Is(e?.ModuleId == ModuleIds.Identity && e.Related.Contains("vlk_obecny"), "SpeciesMismatch jmenuje druh: " + e?.Message);
            var copy = new SpeciesIdentity("vlk obecný", new[] { "dravec", "hrozba" }, DangerLevel.High, 2008, SpeciesRarity.Rare, 3);
            T.Throws(() => wolf.Compose(new IOrganismModule[] { new IdentityModule(copy, "", Sex.Female, 1460), ReferenceCreatures.WolfAttributesModule() }),
                ComposeError.SpeciesMismatch, "stejná pole druhu, ale jiná instance identity");
        }

        T.Section("OrganismDefinition.Compose: shoda objektu druhu u atributů a anatomie");
        {
            var wolf = OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes,
                ReferenceCreatures.WithAnatomy(AttributeSet.Animal), anatomy: ReferenceCreatures.WolfAnatomy);
            T.Is(ReferenceEquals(wolf.Compose(new IOrganismModule[]
            {
                ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAttributesModule(), ReferenceCreatures.WolfAnatomyModule(),
            }).Get<IAttributes>().Species, wolf.Attributes), "atributy jedince sdílí objekt druhu");
            T.Throws(() => wolf.Compose(new IOrganismModule[]
            {
                ReferenceCreatures.Wolf1(),
                new AttributesModule(ReferenceCreatures.DeerAttributes, ReferenceCreatures.Animal(14, 15, 12, 1)),
                ReferenceCreatures.WolfAnatomyModule(),
            }), ComposeError.SpeciesMismatch, "atributy z jiného druhu");
            T.Throws(() => wolf.Compose(new IOrganismModule[]
            {
                ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAttributesModule(),
                new AnatomyModule(ReferenceCreatures.DeerAnatomy, 1.1, 1.4, 120),
            }), ComposeError.SpeciesMismatch, "anatomie z jiného druhu");
        }

        T.Section("OrganismDefinition.Compose: deklarace instance se musí shodovat s ModuleDescriptor (obsah, ne reference)");
        {
            var descriptor = D("potreby", required: new[] { "identita" }, optional: new[] { "vnimani" }, owned: new[] { "hlad", "zizen" });
            var wolf = OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes, new[]
            {
                IdentityModule.Descriptor, AttributesModule.DescriptorFor(AttributeSet.Animal), descriptor,
            });
            var matching = new TestModule("potreby", required: new[] { "identita" }, optional: new[] { "vnimani" }, owned: new[] { "zizen", "hlad" }, cadence: ModuleCadence.Slow());
            T.Is(wolf.Compose(new IOrganismModule[] { matching, ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAttributesModule() }).Has("potreby"), "stejný obsah deklarace projde");
            T.Throws(() => wolf.Compose(new IOrganismModule[] { new TestModule("potreby", required: Array.Empty<string>(), optional: new[] { "vnimani" }, owned: new[] { "hlad", "zizen" }, cadence: ModuleCadence.Slow()), ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAttributesModule() }),
                ComposeError.ModuleMismatch, "jiné povinné závislosti");
            T.Throws(() => wolf.Compose(new IOrganismModule[] { new TestModule("potreby", required: new[] { "identita" }, optional: Array.Empty<string>(), owned: new[] { "hlad", "zizen" }, cadence: ModuleCadence.Slow()), ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAttributesModule() }),
                ComposeError.ModuleMismatch, "chybějící volitelná závislost v instanci");
            T.Throws(() => wolf.Compose(new IOrganismModule[] { new TestModule("potreby", required: new[] { "identita" }, optional: new[] { "vnimani" }, owned: new[] { "hlad" }, cadence: ModuleCadence.Slow()), ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAttributesModule() }),
                ComposeError.ModuleMismatch, "jiné vlastněné hodnoty");
            var e = T.Throws(() => wolf.Compose(new IOrganismModule[] { new TestModule("potreby", required: new[] { "identita" }, optional: new[] { "vnimani" }, owned: new[] { "hlad", "zizen" }, cadence: ModuleCadence.EverySeconds(1)), ReferenceCreatures.Wolf1(), ReferenceCreatures.WolfAttributesModule() }),
                ComposeError.ModuleMismatch, "jiná kadence");
            T.Is(e?.ModuleId == "potreby" && e.Message.Contains("vlk_obecny"), "ModuleMismatch jmenuje modul a druh: " + e?.Message);
        }
    }

    static TestModule Potreby(string[] required, string[] owned)
        => new("potreby", required: required, owned: owned, cadence: ModuleCadence.Slow());

    static bool ThrowsArgNull(Action action) { try { action(); return false; } catch (ArgumentNullException) { return true; } }
}
