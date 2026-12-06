using Willage.Organism.Attributes;
using Willage.Organism.Identity;

namespace Willage.Organism.Tests;

public static class AttributesTests
{
    public static void Run()
    {
        FiveCreatures();
        BonusTable0To32();
        Validation33To40();
        AnimalVsHumanoidSet();
        BaselineOutsideSet();
        OwnerAndDependencies();
        FatigueViaFacade();
        ModuleContract();
    }

    static void FiveCreatures()
    {
        T.Section("M02 atributy: pět referenčních tvorů (hodnoty a bonusy)");
        CheckAnimal(ReferenceCreatures.HindAttributes(), 14, 15, 12, 1, 1, 2, 0, -5);
        CheckAnimal(ReferenceCreatures.HareAttributesModule(), 3, 17, 6, 1, -4, 3, -2, -5);
        CheckAnimal(ReferenceCreatures.WolfAttributesModule(), 12, 15, 10, 1, 0, 2, 0, -5);
        CheckHumanoid(ReferenceCreatures.VillagerAttributes(), 11, 11, 11, 12, 10, 10, 0, 0, 0, 0, 0, 0);
        CheckHumanoid(ReferenceCreatures.GrakAttributes(), 9, 11, 8, 4, 3, 3, -1, 0, -1, -3, -4, -4);
    }

    static void CheckAnimal(AttributesModule m, int s, int d, int t, int i, int bs, int bd, int bt, int bi, bool expectMissingSocial = true)
    {
        T.Is(m.GetBaseline(AttributeId.Strength) == s && m.GetBonus(AttributeId.Strength) == bs, "síla");
        T.Is(m.GetBaseline(AttributeId.Dexterity) == d && m.GetBonus(AttributeId.Dexterity) == bd, "obratnost");
        T.Is(m.GetBaseline(AttributeId.Toughness) == t && m.GetBonus(AttributeId.Toughness) == bt, "odolnost");
        T.Is(m.GetBaseline(AttributeId.Intelligence) == i && m.GetBonus(AttributeId.Intelligence) == bi, "inteligence");
        if (!expectMissingSocial) return;
        T.Is(ThrowsOut(() => m.GetBaseline(AttributeId.Charisma)), "zvíře nemá Charisma");
        T.Is(ThrowsOut(() => m.GetBonus(AttributeId.Appearance)), "zvíře nemá Appearance");
        T.Is(!m.OwnedValues.Contains(AttributesModule.KeyFor(AttributeId.Charisma)), "owned bez charisma");
    }

    static void CheckHumanoid(AttributesModule m, int s, int d, int t, int i, int c, int a,
        int bs, int bd, int bt, int bi, int bc, int ba)
    {
        T.Is(m.GetBaseline(AttributeId.Charisma) == c && m.GetBonus(AttributeId.Charisma) == bc, "charisma");
        T.Is(m.GetBaseline(AttributeId.Appearance) == a && m.GetBonus(AttributeId.Appearance) == ba, "vzhled");
        CheckAnimal(m, s, d, t, i, bs, bd, bt, bi, expectMissingSocial: false);
    }

    static void BonusTable0To32()
    {
        T.Section("M02 atributy: tabulka bonusů 0–32");
        for (var degree = 1; degree <= AttributeBonusTable.MaxConfirmedDegree; degree++)
        {
            var expected = ExpectedBonusForDegree(degree);
            T.Is(AttributeBonusTable.BonusFor(degree, AttributeId.Strength) == expected, $"síla {degree} → {expected}");
            T.Is(AttributeBonusTable.BonusFor(degree, AttributeId.Dexterity) == expected, $"obratnost {degree}");
            T.Is(AttributeBonusTable.BonusFor(degree, AttributeId.Intelligence) == expected, $"inteligence {degree}");
        }

        T.Is(AttributeBonusTable.BonusFor(0, AttributeId.Intelligence) == -10, "inteligence 0 → −10");
    }

    static int ExpectedBonusForDegree(int degree) => degree switch
    {
        1 => -5,
        >= 2 and <= 3 => -4,
        >= 4 and <= 5 => -3,
        >= 6 and <= 7 => -2,
        >= 8 and <= 9 => -1,
        >= 10 and <= 12 => 0,
        >= 13 and <= 14 => 1,
        >= 15 and <= 16 => 2,
        >= 17 and <= 18 => 3,
        >= 19 and <= 20 => 4,
        21 or 22 => 5,
        >= 23 and <= 24 => 6,
        >= 25 and <= 26 => 7,
        >= 27 and <= 28 => 8,
        >= 29 and <= 30 => 9,
        >= 31 and <= 32 => 10,
        _ => throw new InvalidOperationException($"neočekávaný stupeň {degree}"),
    };

    static void Validation33To40()
    {
        T.Section("M02 atributy: validace stupňů (provizorium 33–40)");
        T.Is(new AttributesModule(ReferenceCreatures.WolfAttributes, ReferenceCreatures.Animal(32, 10, 10, 1)).GetBonus(AttributeId.Strength) == 10, "32 → bonus +10");
        T.Is(ThrowsRange(() => new AttributesModule(ReferenceCreatures.WolfAttributes, ReferenceCreatures.Animal(33, 10, 10, 1))),
            "33 síla selže");
        T.Is(ThrowsRange(() => new AttributesModule(ReferenceCreatures.WolfAttributes, ReferenceCreatures.Animal(40, 10, 10, 1))),
            "40 síla selže");
        T.Is(ThrowsRange(() => new AttributesModule(ReferenceCreatures.WolfAttributes, ReferenceCreatures.Animal(41, 10, 10, 1))),
            "41 selže");
        string? msg = null;
        try { new AttributesModule(ReferenceCreatures.WolfAttributes, ReferenceCreatures.Animal(33, 10, 10, 1)); }
        catch (ArgumentOutOfRangeException e) { msg = e.Message; }
        T.Is(msg != null && msg.Contains("33") && msg.Contains("provizorium"), "hlášení zmiňuje provizorium: " + msg);
        T.Is(new AttributesModule(ReferenceCreatures.WolfAttributes, ReferenceCreatures.Animal(10, 10, 10, 0)).GetBonus(AttributeId.Intelligence) == -10, "inteligence 0 → −10");
        T.Is(ThrowsRange(() => new AttributesModule(ReferenceCreatures.WolfAttributes, ReferenceCreatures.Animal(0, 10, 10, 1))), "síla 0 selže");
        T.Is(ThrowsRange(() => new AttributesModule(ReferenceCreatures.WolfAttributes, ReferenceCreatures.Animal(10, 10, 10, -1))), "inteligence −1 selže");
    }

    static void AnimalVsHumanoidSet()
    {
        T.Section("M02 atributy: sada druhu explicitně");
        T.Is(ThrowsArg(() => new SpeciesAttributes(AttributeSet.Animal, ReferenceCreatures.Humanoid(10, 10, 10, 10, 5, 5))),
            "zvíře: Charisma v hodnotách selže");
        T.Is(ThrowsArg(() => new SpeciesAttributes(AttributeSet.Humanoid, ReferenceCreatures.Animal(10, 10, 10, 10))),
            "humanoid: chybí Charisma a Vzhled selže");
    }

    static void BaselineOutsideSet()
    {
        T.Section("M02 atributy: baseline mimo sadu");
        var humanoidBaseline = new AttributeBaseline(AttributeSet.Humanoid, ReferenceCreatures.Humanoid(10, 10, 10, 10, 5, 5));
        T.Is(ThrowsArg(() => new SpeciesAttributes(AttributeSet.Animal, humanoidBaseline)), "AttributeBaseline humanoid u Animal");
    }

    static void OwnerAndDependencies()
    {
        T.Section("M02 atributy: vlastník a závislosti");
        var facade = OrganismFacade.Compose(new IOrganismModule[]
        {
            ReferenceCreatures.Wolf1(),
            ReferenceCreatures.WolfAttributesModule(),
        });
        T.Is(facade.Modules.OwnerOf("strength") == ModuleIds.Attributes, "strength vlastní atributy");
        T.Is(!facade.Modules.CanWrite("potreby", "strength"), "potreby nesmí zapisovat sílu");
        T.Is(ThrowsOp(() => facade.Modules.EnsureCanWrite("potreby", "dexterity")), "EnsureCanWrite cizímu modulu");
        var attrs = ReferenceCreatures.WolfAttributesModule();
        T.Is(!attrs.RequiredDependencies.Contains("potreby") && !attrs.OptionalDependencies.Contains("potreby"),
            "atributy nemají závislost na potreby");
        T.Is(attrs.RequiredDependencies.SequenceEqual(new[] { ModuleIds.Identity }), "atributy vyžadují identitu");
    }

    static void FatigueViaFacade()
    {
        T.Section("M02 únava přes fasádu");
        var facade = OrganismFacade.Compose(new IOrganismModule[]
        {
            ReferenceCreatures.Wolf1(),
            ReferenceCreatures.WolfAttributesModule(),
        });
        T.Is(facade.GetEffectiveAttributeBonus(AttributeId.Strength) == 0, "bez postihu = základní bonus");
        T.Is(facade.GetEffectiveAttributeBonus(AttributeId.Strength, fatiguePenalty: 2) == -2, "postih se odečte od bonusu");
        T.Is(ReferenceCreatures.WolfAttributesModule().GetBonus(AttributeId.Strength) == 0, "modul atributů se postihem nemění");

        var lowInt = OrganismFacade.Compose(new IOrganismModule[]
        {
            ReferenceCreatures.Hare1(),
            ReferenceCreatures.HareAttributesModule(),
        });
        T.Is(lowInt.GetEffectiveAttributeBonus(AttributeId.Intelligence, fatiguePenalty: 5) == -5, "inteligence 1 (≤2): postih se neaplikuje");

        var int2 = OrganismFacade.Compose(new IOrganismModule[]
        {
            ReferenceCreatures.Wolf1(),
            new AttributesModule(ReferenceCreatures.WolfAttributes, ReferenceCreatures.Animal(10, 10, 10, 2)),
        });
        T.Is(int2.GetEffectiveAttributeBonus(AttributeId.Intelligence, fatiguePenalty: 10) == -4, "inteligence ≤2: postih se neaplikuje, zůstane −4");

        var int5 = OrganismFacade.Compose(new IOrganismModule[]
        {
            ReferenceCreatures.Wolf1(),
            new AttributesModule(ReferenceCreatures.WolfAttributes, ReferenceCreatures.Animal(10, 10, 10, 5)),
        });
        T.Is(int5.GetEffectiveAttributeBonus(AttributeId.Intelligence, fatiguePenalty: 10) == -4, "inteligence >2: bonus neklesne pod −4");

        var int0 = OrganismFacade.Compose(new IOrganismModule[]
        {
            ReferenceCreatures.Wolf1(),
            new AttributesModule(ReferenceCreatures.WolfAttributes, ReferenceCreatures.Animal(10, 10, 10, 0)),
        });
        T.Is(int0.GetEffectiveAttributeBonus(AttributeId.Intelligence) == -10, "inteligence 0 bez postihu");
        T.Is(int0.GetEffectiveAttributeBonus(AttributeId.Intelligence, fatiguePenalty: 3) == -10, "inteligence 0: postih se neaplikuje");

        var int3 = OrganismFacade.Compose(new IOrganismModule[]
        {
            ReferenceCreatures.Wolf1(),
            new AttributesModule(ReferenceCreatures.WolfAttributes, ReferenceCreatures.Animal(10, 10, 10, 3)),
        });
        T.Is(int3.GetEffectiveAttributeBonus(AttributeId.Intelligence) == -4, "inteligence 3 bonus");
        T.Is(int3.GetEffectiveAttributeBonus(AttributeId.Intelligence, fatiguePenalty: 2) == -4, "inteligence 3: podlaha −4");
    }

    static void ModuleContract()
    {
        T.Section("M02 atributy: kontrakt modulu");
        var m = ReferenceCreatures.WolfAttributesModule();
        T.Is(m.Id == ModuleIds.Attributes && m.Cadence.Kind == CadenceKind.Event, "Id a kadence");
        T.Is(AttributesModule.DescriptorFor(AttributeSet.Animal).OwnedValues.OrderBy(x => x).SequenceEqual(m.OwnedValues.OrderBy(x => x)),
            "DescriptorFor sedí na instanci");
    }

    static bool ThrowsOut(Action action) { try { action(); return false; } catch (ArgumentOutOfRangeException) { return true; } }
    static bool ThrowsRange(Action action) { try { action(); return false; } catch (ArgumentOutOfRangeException) { return true; } }
    static bool ThrowsArg(Action action) { try { action(); return false; } catch (ArgumentException) { return true; } }
    static bool ThrowsOp(Action action) { try { action(); return false; } catch (InvalidOperationException) { return true; } }
}