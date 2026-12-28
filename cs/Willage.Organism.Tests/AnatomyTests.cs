using Willage.Organism.Anatomy;
using Willage.Organism.Identity;

namespace Willage.Organism.Tests;

public static class AnatomyTests
{
    public static void Run()
    {
        FiveCreatures();
        SizeClassBoundaries();
        DimensionValidation();
        HeightRangeAndSpeciesBounds();
        OwnerAndOptional();
        SpeciesAnatomyComputed();
        AnatomyProfile();
    }

    static void AnatomyProfile()
    {
        T.Section("M02 profil anatomie F2.7 a řádky D1");
        // Hydra: pět hlav, oči 2 na hlavu dopočtem, vazba entity
        // na nadřazený řádek objektu drží strukturu v plochém tvaru.
        var profile = new SpeciesAnatomyProfile("castecny", 1, new[]
        {
            new SpeciesAnatomyRow("trup", "standardni", null, null, -1, 1, 0, new[] { "obrana" }, true, "srst"),
            new SpeciesAnatomyRow("hlava", "standardni", null, null, -1, 5, 0, new[] { "smysl" }, true, "srst"),
            new SpeciesAnatomyRow("hlava", "standardni", "oci", "predni", 1, 0, 2, new[] { "smysl" }, false, "srst"),
            new SpeciesAnatomyRow("hlava", "standardni", "usta", null, 1, 0, 1, new[] { "uchop", "utok" }, false, "srst"),
        });
        var withProfile = new SpeciesAnatomy(0.8, 1.1, profile: profile);
        var withoutProfile = new SpeciesAnatomy(0.8, 1.1);
        T.Is(withProfile.Profile == profile && withoutProfile.Profile is null &&
             withProfile.SizeClass == withoutProfile.SizeClass &&
             profile.Rows[2].ParentRowIndex == 1 && profile.Rows[2].CountPerObject == 2 &&
             profile.Rows[1].Count * profile.Rows[2].CountPerObject == 10,
            "D1 profil je volitelný, řádky nesou vazbu na objekt a počet na objekt, rozměry se nemění");
        T.Is(Throws(() => new SpeciesAnatomyRow("křídlo", "pernate", null, null, -1, 2, 0, new[] { "pohyb" }, false, "kuze")),
            "D1 klíč skupiny s diakritikou se odmítne");
        T.Is(Throws(() => new SpeciesAnatomyRow("koncetina", "noha", null, null, -1, 0, 0, new[] { "pohyb" }, false, "srst")) &&
             Throws(() => new SpeciesAnatomyRow("hlava", "standardni", "oci", null, 0, 2, 2, new[] { "smysl" }, false, "srst")) &&
             Throws(() => new SpeciesAnatomyRow("hlava", "standardni", "oci", null, 0, 0, 0, new[] { "smysl" }, false, "srst")) &&
             Throws(() => new SpeciesAnatomyRow("hlava", "standardni", "oci", null, 0, 0, 2, new[] { "smysl" }, true, "srst")),
            "D1 neplatné počty objektu a entity a vitální entita se odmítnou");
        T.Is(Throws(() => new SpeciesAnatomyProfile("zadny", -1, Array.Empty<SpeciesAnatomyRow>())),
            "F2.7 záporný počet částí schopných úchopu se odmítne");
        T.Is(Throws(() => new SpeciesAnatomyRow("koncetina", "noha", null, null, -1, 4, 0, new[] { "pohyb", "pohyb" }, false, "srst")),
            "D1 opakovaná funkce řádku se odmítne");
        T.Is(Throws(() => new SpeciesAnatomyProfile("plný", 2, Array.Empty<SpeciesAnatomyRow>())) &&
             Throws(() => new SpeciesAnatomyRow("koncetina", "noha", null, null, -1, 4, 0, new[] { "Pohyb" }, false, "srst")) &&
             Throws(() => new SpeciesAnatomyRow("koncetina", "noha", null, null, -1, 4, 0, new[] { "pohyb" }, false, "")),
            "D1 neplatné klíče úchopu, funkce a obrany se odmítnou");
        T.Is(Throws(() => new SpeciesAnatomyProfile("zadny", 0, new[]
             {
                 new SpeciesAnatomyRow("hlava", "standardni", "oci", null, 1, 0, 2, new[] { "smysl" }, false, "srst"),
                 new SpeciesAnatomyRow("hlava", "standardni", null, null, -1, 1, 0, new[] { "smysl" }, true, "srst"),
             })) &&
             Throws(() => new SpeciesAnatomyProfile("zadny", 0, new[]
             {
                 new SpeciesAnatomyRow("trup", "standardni", null, null, -1, 1, 0, new[] { "obrana" }, true, "srst"),
                 new SpeciesAnatomyRow("hlava", "standardni", "oci", null, 0, 0, 2, new[] { "smysl" }, false, "srst"),
             })),
            "D1 index rodiče mimo dřívější řádek objektu téže skupiny a varianty se odmítne");
    }

    static bool Throws(Action action)
    {
        try { action(); return false; }
        catch (ArgumentException) { return true; }
    }

    static void FiveCreatures()
    {
        T.Section("M02 anatomie: pět referenčních tvorů");
        Check(ReferenceCreatures.HindAnatomy(), 1.1, 1.4, 120, SizeClass.A);
        Check(ReferenceCreatures.HareAnatomyModule(), 0.35, 0.5, 4.0, SizeClass.A);
        Check(ReferenceCreatures.WolfAnatomyModule(), 0.8, 1.1, 30, SizeClass.A);
        Check(ReferenceCreatures.VillagerAnatomy(), 1.75, 0.5, 81, SizeClass.B);
        Check(ReferenceCreatures.GrakAnatomy(), 1.25, 0.4, 70, SizeClass.A);
    }

    static void Check(IAnatomy a, double h, double l, double mass, SizeClass expected)
    {
        T.Is(a.HeightM == h && a.LengthM == l && a.MassKg == mass && a.SizeClass == expected,
            $"{a.Species.HeightM}: rozměry a {expected}");
    }

    static void SizeClassBoundaries()
    {
        T.Section("M02 SizeClass: odsouhlasené hranice A0–C");
        T.Is(SizeClassRules.FromGameDimensions(0.25, 0.1) == SizeClass.A0, "0,25 m → A0");
        T.Is(SizeClassRules.FromGameDimensions(0.25, 0.25) == SizeClass.A0, "max 0,25 → A0");
        T.Is(SizeClassRules.FromGameDimensions(0.250001, 0.1) == SizeClass.A, "těsně nad 0,25 → A");
        T.Is(SizeClassRules.FromGameDimensions(1.5, 0.5) == SizeClass.A, "1,5 m → A");
        T.Is(SizeClassRules.FromGameDimensions(1.500001, 0.5) == SizeClass.B, "těsně nad 1,5 → B");
        T.Is(SizeClassRules.FromGameDimensions(2, 1) == SizeClass.B, "2 m → B");
        T.Is(SizeClassRules.FromGameDimensions(2.000001, 1) == SizeClass.C, "těsně nad 2 → C");
        T.Is(SizeClassRules.FromGameDimensions(3, 1) == SizeClass.C, "3 m → C");
        T.Is(ReferenceCreatures.VillagerAnatomy().SizeClass == SizeClass.B, "člověk 1,75 → B");
        T.Is(ReferenceCreatures.GrakAnatomy().SizeClass == SizeClass.A, "skřet 1,25 → A");
        T.Is(ReferenceCreatures.WolfAnatomyModule().SizeClass == SizeClass.A, "vlk max(0,8;1,1) → A");
        T.Is(ReferenceCreatures.WolfAnatomy.SizeClass == SizeClass.A, "druh vlk: stejná třída jako jedinec");

        T.Section("M02 SizeClass: provizorium D a E (mez D = 20 m)");
        T.Is(SizeClassRules.FromGameDimensions(3.000001, 1) == SizeClass.D, "provizorium: těsně nad 3 → D");
        T.Is(SizeClassRules.FromGameDimensions(20, 1) == SizeClass.D, "provizorium: 20 m → D");
        T.Is(SizeClassRules.FromGameDimensions(20.000001, 1) == SizeClass.E, "provizorium: těsně nad 20 → E");
    }

    static void DimensionValidation()
    {
        T.Section("M02 anatomie: validace rozměrů");
        T.Is(ThrowsRange(() => new AnatomyModule(ReferenceCreatures.WolfAnatomy, 0, 1, 30)), "výška 0");
        T.Is(ThrowsRange(() => new AnatomyModule(ReferenceCreatures.WolfAnatomy, 1, -1, 30)), "záporná délka");
        T.Is(ThrowsRange(() => new AnatomyModule(ReferenceCreatures.WolfAnatomy, double.NaN, 1, 30)), "NaN výška");
        T.Is(ThrowsRange(() => new AnatomyModule(ReferenceCreatures.HareAnatomy, 0.35, 0.5, 10)), "hmotnost zajíce mimo rozsah druhu");
        T.Is(ThrowsExact(typeof(ArgumentException), () => new SpeciesAnatomy(1, 2, massKgMin: 10, massKgMax: 5)), "min hmotnost > max");
    }

    static void HeightRangeAndSpeciesBounds()
    {
        T.Section("M02 anatomie: výška a meze druhu");
        var ranged = new SpeciesAnatomy(1.0, 1.0, heightMMin: 0.9, heightMMax: 1.2, massKgMin: 50, massKgMax: 100);
        T.Is(ThrowsRange(() => new AnatomyModule(ranged, 0.85, 1.0, 60)), "výška jedince pod minimem druhu");
        T.Is(ThrowsRange(() => new AnatomyModule(ranged, 1.25, 1.0, 60)), "výška jedince nad maximem druhu");
        T.Is(ThrowsArg(() => new SpeciesAnatomy(1.0, 1.0, heightMMin: 1.5, heightMMax: 1.0)), "druh: min výška > max");
        T.Is(ThrowsRange(() => new SpeciesAnatomy(0, 1)), "druh: výška 0");
        T.Is(ThrowsRange(() => new SpeciesAnatomy(double.PositiveInfinity, 1)), "druh: nekonečná výška");
        T.Is(ThrowsRange(() => new SpeciesAnatomy(1, 0)), "druh: délka 0");
    }

    static void OwnerAndOptional()
    {
        T.Section("M02 anatomie: vlastník hodnot a volitelnost");
        var facade = OrganismFacade.Compose(new IOrganismModule[]
        {
            ReferenceCreatures.Wolf1(),
            ReferenceCreatures.WolfAttributesModule(),
            ReferenceCreatures.WolfAnatomyModule(),
        });
        T.Is(facade.Modules.OwnerOf(AnatomyModule.HeightMKey) == ModuleIds.Anatomy
            && facade.Modules.OwnerOf(AnatomyModule.LengthMKey) == ModuleIds.Anatomy
            && facade.Modules.OwnerOf(AnatomyModule.MassKgKey) == ModuleIds.Anatomy, "rozměry vlastní anatomie");
        T.Is(facade.Modules.OwnerOf("height_m") == ModuleIds.Anatomy && facade.Modules.OwnerOf("size_class") is null, "SizeClass nemá vlastníka");
        T.Is(!facade.Modules.CanWrite(ModuleIds.Attributes, AnatomyModule.MassKgKey), "atributy nesmí zapisovat rozměry");
        T.Is(AnatomyModule.Descriptor.RequiredDependencies.SequenceEqual(new[] { ModuleIds.Identity }), "anatomie vyžaduje identitu");
        T.Is(AnatomyModule.Descriptor.Cadence.Kind == CadenceKind.Event, "kadence anatomie: událost");

        var slime = OrganismFacade.Compose(new IOrganismModule[]
        {
            new IdentityModule(ReferenceCreatures.Goblin, "sliz", Sex.Asexual, 1),
            ReferenceCreatures.MinimalAttributesModule(),
        });
        T.Is(!slime.Has(ModuleIds.Anatomy), "entita bez anatomie projde");
    }

    static void SpeciesAnatomyComputed()
    {
        T.Section("M02 SpeciesAnatomy: SizeClass se dopočítá");
        var sp = ReferenceCreatures.DeerAnatomy;
        T.Is(sp.SizeClass == SizeClass.A && sp.HeightM == 1.1, "druh: dopočtená třída");
    }

    static bool ThrowsExact(Type type, Action action)
    {
        try { action(); return false; }
        catch (Exception e) { return e.GetType() == type; }
    }

    static bool ThrowsRange(Action action) { try { action(); return false; } catch (ArgumentOutOfRangeException) { return true; } }
    static bool ThrowsArg(Action action) { try { action(); return false; } catch (ArgumentException) { return true; } }
}
