using Willage.Organism.Attributes;
using Willage.Organism.Combat;
using Willage.Organism.Identity;

namespace Willage.Organism.Tests;

/// <summary>Testy modulu <c>boj</c> (M11) na pracovních testovacích datech; čísla zbraní nejsou rozhodnutá data.</summary>
public static class CombatTests
{
    static readonly WeaponProfile Fangs = new("tesaky", 3, 2, 0, "tesaky");
    static readonly WeaponProfile ShortSword = new("kratky_mec", 4, 3, 1);

    static SpeciesCombat NewWolfCombat() => new(Fangs, VulnerabilityProfile.Animal, 70);
    static SpeciesCombat NewVillagerCombat() => new(new WeaponProfile("pest", 1, 1, 0, "pest"), VulnerabilityProfile.Humanoid, 30);

    public static void Run()
    {
        ModuleContract();
        SnapshotFormulas();
        FatigueAndGenetics();
        HitRules();
        VulnerabilityRules();
        InitiativeOrder();
        Dice();
        AttackBetweenIndividuals();
        InstanceState();
        ComposeChecks();
        DefinitionChecks();
    }

    static void ModuleContract()
    {
        T.Section("M11 boj: kontrakt modulu");
        var d = CombatModule.Descriptor;
        T.Is(d.Id == ModuleIds.Combat && d.Id == "boj", "Id modulu je boj");
        T.Is(d.Cadence == ModuleCadence.OnEvent, "kadence jen na událost");
        T.Is(d.RequiredDependencies.SequenceEqual(new[] { ModuleIds.Attributes }), "povinná závislost: atributy");
        T.Is(d.OptionalDependencies.Contains(ModuleIds.Needs) && d.OptionalDependencies.Contains(ModuleIds.Emotions)
            && d.OptionalDependencies.Contains(ModuleIds.Anatomy) && d.OptionalDependencies.Contains(CombatModule.HealthModuleId),
            "volitelné závislosti: anatomie, potreby, emoce_nalada, zdravi");
        T.Is(d.OwnedValues.SequenceEqual(new[] { CombatModule.WeaponKey, CombatModule.ArmorQualityKey, CombatModule.StateKey }),
            "vlastněné klíče: zbraň, kvalita zbroje, stav souboje");
        var module = new CombatModule(NewWolfCombat(), ReferenceCreatures.WolfAttributesModule());
        T.Is(module.Id == "boj" && module.Species.NaturalWeapon == Fangs && module.Genetics == GeneticCombat.Empty, "instance modulu");
    }

    static void SnapshotFormulas()
    {
        T.Section("M11 boj: pět čísel souboje (vlk: síla 12, obratnost 15; tesáky 3/2/0)");
        var wolf = new CombatModule(NewWolfCombat(), ReferenceCreatures.WolfAttributesModule());
        var s = wolf.GetSnapshot();
        // B(ceil((12 + 15) / 2)) = B(14) = 1; B(síla 12) = 0; B(obratnost 15) = 2
        T.Is(s.AttackNumber == 3 + 1, $"útočné číslo = zbraň + B(průměr) ({s.AttackNumber})");
        T.Is(s.Offense == 2 + 0, $"útočnost = zbraň + B(síla) ({s.Offense})");
        T.Is(s.DefenseNumber == 2 + 0, $"obranné číslo = B(obratnost) + zbraň ({s.DefenseNumber})");
        T.Is(s.Initiative == 2, $"iniciativa = B(obratnost) ({s.Initiative})");
        T.Is(s.ArmorQuality == 0, "bez zbroje je kvalita 0");
        T.Is(wolf.CurrentWeapon == Fangs, "bez výbavy se použije přirozená zbraň druhu");

        wolf.Equip(ShortSword);
        var armed = wolf.GetSnapshot();
        T.Is(armed.AttackNumber == 4 + 1 && armed.Offense == 3 + 0 && armed.DefenseNumber == 2 + 1, "výbava změní čísla");
        wolf.Equip(null);
        T.Is(wolf.CurrentWeapon == Fangs && wolf.GetSnapshot() == s, "null vrátí přirozenou zbraň");

        wolf.SetArmorQuality(3);
        T.Is(wolf.GetSnapshot().ArmorQuality == 3, "kvalita zbroje je součástí čísel souboje");

        T.Is(CombatRules.AverageBonus(12, 15) == 1 && CombatRules.AverageBonus(10, 11) == 0 && CombatRules.AverageBonus(13, 14) == 1,
            "bonus z průměru se zaokrouhluje nahoru a čte z tabulky");
    }

    static void FatigueAndGenetics()
    {
        T.Section("M11 boj: postih z únavy a genetika (pravidla nad čísly)");
        var baseSnap = CombatRules.CreateSnapshot(Fangs, 12, 15, 0, 2, 0, 0, 0);
        var tired = CombatRules.CreateSnapshot(Fangs, 12, 15, 0, 2, 2, 1, 0);
        T.Is(tired.Offense == baseSnap.Offense - 2 && tired.DefenseNumber == baseSnap.DefenseNumber - 1 && tired.Initiative == baseSnap.Initiative - 1,
            "postih se odečítá od bonusu");
        T.Is(tired.AttackNumber == baseSnap.AttackNumber - 2, "u útočného čísla se odečte větší z obou postihů");
        var genes = CombatRules.CreateSnapshot(Fangs, 12, 15, 0, 2, 0, 0, 0, new GeneticCombat(1, -1));
        T.Is(genes.AttackNumber == baseSnap.AttackNumber + 1 && genes.Offense == baseSnap.Offense + 1 && genes.DefenseNumber == baseSnap.DefenseNumber - 1,
            "genetika upraví útok i obranu");
        T.Is(ThrowsOut(() => CombatRules.CreateSnapshot(Fangs, 12, 15, 0, 2, -1, 0, 0)), "záporný postih neprojde");
        T.Is(ThrowsOut(() => CombatRules.CreateSnapshot(Fangs, 12, 15, 0, 2, 0, 0, -1)), "záporná kvalita zbroje neprojde");
    }

    static void HitRules()
    {
        T.Section("M11 boj: zásah (porovnává se hod)");
        var animal = VulnerabilityProfile.Animal;
        var equal = CombatRules.ResolveHit(10, 10, 2, 0, animal, VulnerabilityCode.OrdinaryWeapon);
        T.Is(equal.Defended && equal.Damage == 0, "AttackRoll ≤ DefenseRoll je úspěšná obrana");
        var hit = CombatRules.ResolveHit(11, 10, 2, 0, animal, VulnerabilityCode.OrdinaryWeapon);
        T.Is(!hit.Defended && hit.PotentialDamage == 3 && hit.Damage == 3, "zranění = AttackRoll − DefenseRoll + Offense − 2 × zbroj");
        var armored = CombatRules.ResolveHit(11, 10, 2, 2, animal, VulnerabilityCode.OrdinaryWeapon);
        T.Is(armored.Defended && armored.PotentialDamage == -1 && armored.Damage == 0, "záporný výsledek je stále úspěšná obrana");
        var zero = CombatRules.ResolveHit(12, 10, 2, 2, animal, VulnerabilityCode.OrdinaryWeapon);
        T.Is(zero.Defended && zero.PotentialDamage == 0, "výsledek 0 není zranění");
        var immune = CombatRules.ResolveHit(15, 5, 2, 0, animal, VulnerabilityCode.Wrestling);
        T.Is(immune.Damage == 0 && !immune.Vulnerable && immune.Multiplier == 0, "kód mimo profil neublíží");
    }

    static void VulnerabilityRules()
    {
        T.Section("M11 boj: zranitelnost A–P, násobiče a varianta Plus");
        T.Is(!VulnerabilityProfile.Animal.IsVulnerable(VulnerabilityCode.Wrestling) && VulnerabilityProfile.Animal.IsVulnerable(VulnerabilityCode.OrdinaryWeapon),
            "preset zvíře: bez A, s B");
        T.Is(VulnerabilityProfile.Humanoid.IsVulnerable(VulnerabilityCode.Wrestling) && !VulnerabilityProfile.Humanoid.IsVulnerable(VulnerabilityCode.Wolfsbane),
            "výchozí profil humanoida");
        T.Is(VulnerabilityProfile.Animal.MultiplierFor(VulnerabilityCode.OrdinaryWeapon) == 1.0, "chybějící násobič = 1");
        var tough = new VulnerabilityProfile(new[]
        {
            new VulnerabilityEntry(VulnerabilityCode.OrdinaryWeapon, 0.5),
            new VulnerabilityEntry(VulnerabilityCode.MagicalWeapon, 2.0, plus: true),
        });
        T.Is(tough.Apply(5, VulnerabilityCode.OrdinaryWeapon) == 3, "ceil(5 × 0,5) = 3");
        T.Is(tough.Apply(3, VulnerabilityCode.OrdinaryWeapon) == 2, "ceil(3 × 0,5) = 2");
        T.Is(tough.Apply(3, VulnerabilityCode.FireFrostExplosives) == 0, "kód mimo profil");
        T.Is(tough.Apply(3, VulnerabilityCode.MagicalWeapon, requiresPlus: true) == 6, "útok C+ zasáhne položku C+ (× 2)");
        T.Is(tough.Apply(3, VulnerabilityCode.MagicalWeapon) == 0, "útok bez Plus položku C+ nezasáhne");
        var hit = CombatRules.ResolveHit(12, 10, 1, 0, tough, VulnerabilityCode.OrdinaryWeapon);
        T.Is(!hit.Defended && hit.PotentialDamage == 3 && hit.Damage == 2 && hit.Multiplier == 0.5, "zranění po násobiči");
        T.Is(ThrowsOut(() => new VulnerabilityEntry(VulnerabilityCode.OrdinaryWeapon, 0)), "násobič musí být kladný");
        T.Is(ThrowsOut(() => new VulnerabilityEntry(VulnerabilityCode.OrdinaryWeapon, plus: true)), "Plus jen u C, D, H, P");
        T.Is(ThrowsOut(() => new VulnerabilityProfile(new[]
        {
            new VulnerabilityEntry(VulnerabilityCode.OrdinaryWeapon),
            new VulnerabilityEntry(VulnerabilityCode.OrdinaryWeapon, 2),
        })), "stejný kód dvakrát neprojde");
        T.Is(ThrowsOut(() => new VulnerabilityProfile(Array.Empty<VulnerabilityEntry>())), "prázdný profil neprojde");
    }

    static void InitiativeOrder()
    {
        T.Section("M11 boj: iniciativa a shoda");
        T.Is(CombatRules.CompareInitiative(7, 10, 10, 6, 20, 20) > 0, "vyšší hod iniciativy začíná");
        T.Is(CombatRules.CompareInitiative(5, 10, 10, 6, 20, 20) < 0, "nižší hod iniciativy je druhý");
        T.Is(CombatRules.CompareInitiative(6, 15, 10, 6, 12, 20) > 0, "při shodě rozhoduje vyšší obratnost");
        T.Is(CombatRules.CompareInitiative(6, 12, 15, 6, 12, 12) > 0, "při shodě obratnosti rozhoduje vyšší síla");
        T.Is(CombatRules.CompareInitiative(6, 12, 12, 6, 12, 12) == 0, "úplná shoda");
    }

    static void Dice()
    {
        T.Section("M11 boj: deterministická k6");
        var seen = new HashSet<int>();
        for (var seed = 0; seed < 200; seed++)
        {
            var roll = CombatDice.D6(seed);
            T.Is(roll >= 1 && roll <= 6, $"k6 v rozsahu 1–6 (seed {seed})");
            T.Is(roll == CombatDice.D6(seed), $"stejný seed dá stejný hod (seed {seed})");
            seen.Add(roll);
        }
        T.Is(seen.Count == 6, "všechny stěny padnou");
        var wolf = new CombatModule(NewWolfCombat(), ReferenceCreatures.WolfAttributesModule());
        var snapshot = wolf.GetSnapshot();
        T.Is(wolf.RollAttack(42) == snapshot.AttackNumber + CombatDice.D6(42, 1)
            && wolf.RollDefense(42) == snapshot.DefenseNumber + CombatDice.D6(42, 2)
            && wolf.RollInitiative(42) == snapshot.Initiative + CombatDice.D6(42, 3), "hody = číslo + k6");
    }

    static void AttackBetweenIndividuals()
    {
        T.Section("M11 boj: útok vlka na vesničana (kód B)");
        var wolf = new CombatModule(NewWolfCombat(), ReferenceCreatures.WolfAttributesModule());
        var villager = new CombatModule(NewVillagerCombat(), ReferenceCreatures.VillagerAttributes());
        var result = wolf.Attack(villager, VulnerabilityCode.OrdinaryWeapon, seed: 123);
        T.Is(result.AttackRoll == wolf.RollAttack(123) && result.DefenseRoll == villager.RollDefense(123), "hody útoku a obrany");
        var expectedPotential = result.AttackRoll - result.DefenseRoll + wolf.GetSnapshot().Offense - 2 * villager.ArmorQuality;
        T.Is(result.PotentialDamage == expectedPotential, "potenciální zranění odpovídá vzorci");
        T.Is(result.Damage == (result.AttackRoll > result.DefenseRoll && expectedPotential > 0 ? expectedPotential : 0), "zranění jen při zásahu");
        T.Is(wolf.Attack(villager, VulnerabilityCode.OrdinaryWeapon, seed: 123) == result, "stejný seed dá stejný výsledek");
        var magic = wolf.Attack(villager, VulnerabilityCode.Wolfsbane, seed: 123);
        T.Is(magic.Damage == 0 && !magic.Vulnerable, "vlčí mor vesničanovi neublíží");
        T.Is(ThrowsOut(() => wolf.Attack(null!, VulnerabilityCode.OrdinaryWeapon, 1)), "útok bez obránce neprojde");
    }

    static void InstanceState()
    {
        T.Section("M11 boj: stav souboje a výbava");
        var wolf = new CombatModule(NewWolfCombat(), ReferenceCreatures.WolfAttributesModule());
        T.Is(wolf.State == CombatState.Idle, "výchozí stav je mimo boj");
        wolf.EnterCombat();
        T.Is(wolf.State == CombatState.Engaged, "vstup do souboje");
        wolf.Withdraw();
        T.Is(wolf.State == CombatState.Withdrawn, "ústup ze souboje");
        T.Is(ThrowsOut(() => wolf.SetArmorQuality(-1)), "záporná kvalita zbroje neprojde");
        T.Is(ThrowsOut(() => new WeaponProfile(" ", 1, 1, 1)), "prázdné Id zbraně neprojde");
        T.Is(ThrowsOut(() => new SpeciesCombat(Fangs, VulnerabilityProfile.Animal, 101)), "bojovnost mimo 0–100 neprojde");
    }

    static void ComposeChecks()
    {
        T.Section("M11 boj: skládání entity");
        var attrs = ReferenceCreatures.WolfAttributesModule();
        var facade = OrganismFacade.Compose(new IOrganismModule[]
        {
            ReferenceCreatures.Wolf1(), attrs, new CombatModule(NewWolfCombat(), attrs),
        });
        T.Is(facade.Has("boj") && ReferenceEquals(facade.Get<ICombat>().Attributes, attrs), "boj se složí s atributy");
        T.Is(facade.Modules.OwnerOf(CombatModule.WeaponKey) == "boj", "vlastník hodnoty je boj");

        var other = ReferenceCreatures.WolfAttributesModule();
        T.Throws(() => OrganismFacade.Compose(new IOrganismModule[]
        {
            ReferenceCreatures.Wolf1(), attrs, new CombatModule(NewWolfCombat(), other),
        }), ComposeError.ModuleMismatch, "boj s cizím objektem atributů");
    }

    static void DefinitionChecks()
    {
        T.Section("M11 boj: definice druhu");
        var modules = ReferenceCreatures.IdentityAndAttributes(AttributeSet.Animal).Append(CombatModule.Descriptor).ToArray();
        var combat = NewWolfCombat();
        var definition = OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes, modules, combat: combat);
        T.Is(ReferenceEquals(definition.Combat, combat), "definice druhu drží boj");
        var attrs = ReferenceCreatures.WolfAttributesModule();
        var facade = definition.Compose(new IOrganismModule[]
        {
            ReferenceCreatures.Wolf1(), attrs, new CombatModule(combat, attrs),
        });
        T.Is(facade.Get<ICombat>().Species.NaturalWeapon == Fangs, "jedinec se složí podle druhu");

        T.Throws(() => definition.Compose(new IOrganismModule[]
        {
            ReferenceCreatures.Wolf1(), attrs, new CombatModule(NewWolfCombat(), attrs),
        }), ComposeError.SpeciesMismatch, "boj jedince z jiné definice druhu");

        T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes,
            ReferenceCreatures.IdentityAndAttributes(AttributeSet.Animal), combat: combat),
            ComposeError.InvalidModule, "data boje bez deklarace modulu");

        var withoutData = OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes, modules);
        T.Is(withoutData.Combat is null, "deklarace bez dat druhu projde (jako u M06, M08 a M10)");
        T.Throws(() => withoutData.Compose(new IOrganismModule[]
        {
            ReferenceCreatures.Wolf1(), attrs, new CombatModule(combat, attrs),
        }), ComposeError.InvalidModule, "jedinec s bojem u druhu bez dat boje");
    }

    static bool ThrowsOut(Action action)
    {
        try { action(); return false; }
        catch (ArgumentException) { return true; }
        catch (InvalidOperationException) { return true; }
    }
}
