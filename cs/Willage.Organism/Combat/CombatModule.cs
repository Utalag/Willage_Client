using Willage.Organism.Attributes;
using Willage.Organism.Needs;
using Willage.Organism.Psychology;

namespace Willage.Organism.Combat;

/// <summary>
/// Modul <c>boj</c> (M11): útok, obrana, iniciativa, zranění a zranitelnost.
/// Boj běží v kolech (~1–2 s herního času) v samostatném kroku simulace; modul sám kola nespouští, jen vyhodnocuje jednotlivé akce.
/// Životy (<c>HitPoints</c>) nejsou v tomto modulu: patří M12 (<c>zdravi</c>), který v kódu zatím není.
/// </summary>
public sealed class CombatModule : ICombat
{
    /// <summary>Klíč vlastněné hodnoty „aktuální zbraň“.</summary>
    public const string WeaponKey = "combat_weapon";
    /// <summary>Klíč vlastněné hodnoty „kvalita zbroje“.</summary>
    public const string ArmorQualityKey = "combat_armor_quality";
    /// <summary>Klíč vlastněné hodnoty „stav souboje“.</summary>
    public const string StateKey = "combat_state";

    /// <summary>Id modulu <c>zdravi</c> (M12); v kódu zatím není, proto je jen volitelnou závislostí.</summary>
    public const string HealthModuleId = "zdravi";

    // PRACOVNÍ HODNOTA – nerozhodnuto Janem: docs M11 uvádějí závislosti „M2 (atributy, části), M12 (životy)“ bez rozdělení na povinné a volitelné.
    // Atributy jsou povinné (stejně jako u M08), anatomie, potřeby, psychika a zdraví jsou volitelné; M12 v kódu není a modul ho nečte.
    static readonly string[] RequiredDeps = { ModuleIds.Attributes };
    static readonly string[] OptionalDeps = { ModuleIds.Anatomy, ModuleIds.Needs, ModuleIds.Emotions, HealthModuleId };
    static readonly string[] Owned = { WeaponKey, ArmorQualityKey, StateKey };

    /// <summary>Číslo proudu hodu k6 pro útok.</summary>
    const int AttackStream = 1;
    /// <summary>Číslo proudu hodu k6 pro obranu.</summary>
    const int DefenseStream = 2;
    /// <summary>Číslo proudu hodu k6 pro iniciativu.</summary>
    const int InitiativeStream = 3;

    WeaponProfile? _equipped;
    int _armorQuality;
    CombatState _state = CombatState.Idle;

    /// <summary>Kadence <c>boj</c>: jen na událost (zásah v boji, vstup do souboje); kola boje řídí simulace (Jan, t1321u).</summary>
    public static ModuleCadence DefaultCadence => ModuleCadence.OnEvent;

    /// <summary>Deklarace modulu pro definici druhu.</summary>
    public static ModuleDescriptor Descriptor { get; } = new(ModuleIds.Combat, DefaultCadence, RequiredDeps, OptionalDeps, Owned);

    /// <summary>Vytvoří modul boje jedince.</summary>
    /// <param name="species">Definice boje druhu.</param>
    /// <param name="attributes">Atributy téhož jedince.</param>
    /// <param name="genetics">Genetika boje; null = prázdný slot.</param>
    /// <param name="needs">Potřeby téhož jedince, pokud jsou v sadě.</param>
    /// <param name="emotions">Emoce a nálada téhož jedince, pokud jsou v sadě.</param>
    public CombatModule(SpeciesCombat species, IAttributes attributes, GeneticCombat? genetics = null, IPotreby? needs = null, IEmotions? emotions = null)
    {
        ArgumentNullException.ThrowIfNull(species);
        ArgumentNullException.ThrowIfNull(attributes);
        Species = species;
        Attributes = attributes;
        Genetics = genetics ?? GeneticCombat.Empty;
        Needs = needs;
        Emotions = emotions;
        _armorQuality = species.DefaultArmorQuality;
    }

    /// <inheritdoc />
    public string Id => ModuleIds.Combat;
    /// <inheritdoc />
    public IReadOnlyCollection<string> RequiredDependencies => RequiredDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OptionalDependencies => OptionalDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OwnedValues => Owned;
    /// <inheritdoc />
    public ModuleCadence Cadence => DefaultCadence;
    /// <inheritdoc />
    public SpeciesCombat Species { get; }
    /// <inheritdoc />
    public GeneticCombat Genetics { get; }
    /// <inheritdoc />
    public IAttributes Attributes { get; }
    /// <inheritdoc />
    public IPotreby? Needs { get; }
    /// <inheritdoc />
    public IEmotions? Emotions { get; }
    /// <inheritdoc />
    public WeaponProfile CurrentWeapon => _equipped ?? Species.NaturalWeapon;
    /// <inheritdoc />
    public int ArmorQuality => _armorQuality;
    /// <inheritdoc />
    public CombatState State => _state;

    /// <inheritdoc />
    public CombatSnapshot GetSnapshot()
    {
        var strengthPenalty = Needs?.GetFatiguePenalty(AttributeId.Strength) ?? 0;
        var dexterityPenalty = Needs?.GetFatiguePenalty(AttributeId.Dexterity) ?? 0;
        return CombatRules.CreateSnapshot(
            CurrentWeapon,
            Attributes.GetBaseline(AttributeId.Strength),
            Attributes.GetBaseline(AttributeId.Dexterity),
            Attributes.GetBonus(AttributeId.Strength),
            Attributes.GetBonus(AttributeId.Dexterity),
            strengthPenalty, dexterityPenalty, _armorQuality, Genetics);
    }

    /// <inheritdoc />
    public int RollAttack(long seed) => GetSnapshot().AttackNumber + CombatDice.D6(seed, AttackStream);
    /// <inheritdoc />
    public int RollDefense(long seed) => GetSnapshot().DefenseNumber + CombatDice.D6(seed, DefenseStream);
    /// <inheritdoc />
    public int RollInitiative(long seed) => GetSnapshot().Initiative + CombatDice.D6(seed, InitiativeStream);

    /// <inheritdoc />
    public AttackResolution Attack(ICombat defender, VulnerabilityCode attackCode, long seed, bool requiresPlus = false)
    {
        ArgumentNullException.ThrowIfNull(defender);
        var attackRoll = RollAttack(seed);
        var defenseRoll = defender.RollDefense(seed);
        return CombatRules.ResolveHit(attackRoll, defenseRoll, GetSnapshot().Offense, defender.ArmorQuality,
            defender.Species.Vulnerability, attackCode, requiresPlus);
    }

    /// <inheritdoc />
    public void Equip(WeaponProfile? weapon) => _equipped = weapon;

    /// <inheritdoc />
    public void SetArmorQuality(int armorQuality)
    {
        if (armorQuality < 0) throw new ArgumentOutOfRangeException(nameof(armorQuality), armorQuality, "Kvalita zbroje nesmí být záporná.");
        _armorQuality = armorQuality;
    }

    /// <inheritdoc />
    public void EnterCombat() => _state = CombatState.Engaged;

    /// <inheritdoc />
    public void Withdraw() => _state = CombatState.Withdrawn;
}
