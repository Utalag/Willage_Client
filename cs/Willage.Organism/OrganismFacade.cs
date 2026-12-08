using Willage.Organism.Activities;
using Willage.Organism.Attributes;
using Willage.Organism.Combat;
using Willage.Organism.Decision;
using Willage.Organism.Memory;
using Willage.Organism.Movement;
using Willage.Organism.Needs;
using Willage.Organism.Psychology;
using Willage.Organism.Nutrition;
using Willage.Organism.Perception;
using Willage.Organism.Preferences;
using Willage.Organism.Schedule;

namespace Willage.Organism;

/// <summary>
/// Fasáda entity: jediné místo, přes které ostatní systémy (simulace, boj, UI) sahají na moduly organismu.
/// Sestavení ověří celou sadu a při chybě selže hned (<see cref="ComposeException"/>), tedy při načtení druhu.
/// </summary>
public sealed class OrganismFacade
{
    /// <summary>Ověřená sada modulů v pořadí výpočtu.</summary>
    public ModuleSet Modules { get; }

    OrganismFacade(ModuleSet modules) => Modules = modules;

    /// <summary>
    /// Sestaví a ověří sadu modulů. Selže s <see cref="ComposeException"/>, když je Id modulu nebo závislosti
    /// neplatné, kadence je <see cref="CadenceKind.None"/> nebo periodická s intervalem ≤ 0, Id je duplicitní,
    /// hodnotu si nárokují dva moduly, stejné veřejné rozhraní implementuje víc modulů, chybí povinná závislost
    /// nebo závislosti tvoří cyklus. Chybějící volitelná závislost je v pořádku.
    /// </summary>
    /// <param name="modules">Moduly entity; pořadí předání slouží jako tie-break při stejném pořadí výpočtu.</param>
    public static OrganismFacade Compose(IEnumerable<IOrganismModule> modules)
    {
        ArgumentNullException.ThrowIfNull(modules);
        var set = ModuleSet.Build(modules);
        var attrs = set.Find<IAttributes>();
        if (set.Find<IPotreby>() is { } needs && attrs is not null && !ReferenceEquals(needs.Attributes, attrs))
            throw new ComposeException(ComposeError.ModuleMismatch,
                "Modul potreby musí používat tentýž objekt IAttributes jako modul atributy v sadě.",
                ModuleIds.Needs);
        if (set.Find<IVyziva>() is { } nutrition && set.Find<IPotreby>() is { } potreby
            && !ReferenceEquals(nutrition.Needs, potreby))
            throw new ComposeException(ComposeError.ModuleMismatch,
                "Modul vyziva musí používat tentýž objekt IPotreby jako modul potreby v sadě.",
                ModuleIds.Nutrition);
        if (set.Find<IMovement>() is { } movement && set.Find<IPotreby>() is { } linkedPotreby
            && (movement.Needs is null || !ReferenceEquals(movement.Needs, linkedPotreby)))
            throw new ComposeException(ComposeError.ModuleMismatch,
                "Modul pohyb musí používat tentýž objekt IPotreby jako modul potreby v sadě, je-li modul potreby přítomen.",
                ModuleIds.Movement);
        if (set.Find<IMovement>() is { } movementWithAttrs && set.Find<IAttributes>() is { } linkedAttributes
            && (movementWithAttrs.Attributes is null || !ReferenceEquals(movementWithAttrs.Attributes, linkedAttributes)))
            throw new ComposeException(ComposeError.ModuleMismatch,
                "Modul pohyb musí používat tentýž objekt IAttributes jako modul atributy v sadě, je-li modul atributy přítomen.",
                ModuleIds.Movement);
        if (set.Find<IRozhodovani>() is { } decision && set.Find<IPotreby>() is { } decisionNeeds
            && !ReferenceEquals(decision.Needs, decisionNeeds))
            throw new ComposeException(ComposeError.ModuleMismatch,
                "Modul rozhodovani musí používat tentýž objekt IPotreby jako modul potreby v sadě.",
                ModuleIds.Decision);
        if (set.Find<IRozhodovani>() is { } decisionWithPerception && set.Find<IPerception>() is { } linkedPerception
            && (decisionWithPerception.Perception is null || !ReferenceEquals(decisionWithPerception.Perception, linkedPerception)))
            throw new ComposeException(ComposeError.ModuleMismatch,
                "Modul rozhodovani musí používat tentýž objekt IPerception jako modul vnimani v sadě, je-li modul vnimani přítomen.",
                ModuleIds.Decision);
        if (set.Find<IRozhodovani>() is { } decisionWithMovement && set.Find<IMovement>() is { } linkedMovement
            && (decisionWithMovement.Movement is null || !ReferenceEquals(decisionWithMovement.Movement, linkedMovement)))
            throw new ComposeException(ComposeError.ModuleMismatch,
                "Modul rozhodovani musí používat tentýž objekt IMovement jako modul pohyb v sadě, je-li modul pohyb přítomen.",
                ModuleIds.Decision);
        if (set.Find<ICinnosti>() is { } activities && set.Find<IRozhodovani>() is { } linkedDecision
            && !ReferenceEquals(activities.Decision, linkedDecision))
            throw new ComposeException(ComposeError.ModuleMismatch,
                "Modul cinnosti musí používat tentýž objekt IRozhodovani jako modul rozhodovani v sadě.",
                ModuleIds.Activities);
        if (set.Find<ICinnosti>() is { } activitiesWithMovement && set.Find<IMovement>() is { } activitiesMovement
            && (activitiesWithMovement.Movement is null || !ReferenceEquals(activitiesWithMovement.Movement, activitiesMovement)))
            throw new ComposeException(ComposeError.ModuleMismatch,
                "Modul cinnosti musí používat tentýž objekt IMovement jako modul pohyb v sadě, je-li modul pohyb přítomen.",
                ModuleIds.Activities);
        if (set.Find<ICinnosti>() is { } activitiesWithNeeds && set.Find<IPotreby>() is { } activitiesNeeds
            && (activitiesWithNeeds.Needs is null || !ReferenceEquals(activitiesWithNeeds.Needs, activitiesNeeds)))
            throw new ComposeException(ComposeError.ModuleMismatch,
                "Modul cinnosti musí používat tentýž objekt IPotreby jako modul potreby v sadě, je-li modul potreby přítomen.",
                ModuleIds.Activities);
        if (set.Find<ICinnosti>() is { } activitiesWithPerception && set.Find<IPerception>() is { } activitiesPerception
            && (activitiesWithPerception.Perception is null || !ReferenceEquals(activitiesWithPerception.Perception, activitiesPerception)))
            throw new ComposeException(ComposeError.ModuleMismatch,
                "Modul cinnosti musí používat tentýž objekt IPerception jako modul vnimani v sadě, je-li modul vnimani přítomen.",
                ModuleIds.Activities);
        if (set.Find<IPreference>() is { } preferences && set.Find<IPotreby>() is { } preferencesNeeds
            && (preferences.Needs is null || !ReferenceEquals(preferences.Needs, preferencesNeeds)))
            throw new ComposeException(ComposeError.ModuleMismatch,
                "Modul preference musí používat tentýž objekt IPotreby jako modul potreby v sadě, je-li modul potreby přítomen.",
                ModuleIds.Preferences);
        if (set.Find<IPreference>() is { } preferencesWithNutrition && set.Find<IVyziva>() is { } linkedNutrition
            && (preferencesWithNutrition.Nutrition is null || !ReferenceEquals(preferencesWithNutrition.Nutrition, linkedNutrition)))
            throw new ComposeException(ComposeError.ModuleMismatch,
                "Modul preference musí používat tentýž objekt IVyziva jako modul vyziva v sadě, je-li modul vyziva přítomen.",
                ModuleIds.Preferences);
        if (set.Find<IMemory>() is { } memory && set.Find<IAttributes>() is { } memoryAttributes
            && !ReferenceEquals(memory.Attributes, memoryAttributes))
            throw new ComposeException(ComposeError.ModuleMismatch,
                "Modul pamet musí používat tentýž objekt IAttributes jako modul atributy v sadě.",
                ModuleIds.Memory);
        if (set.Find<ICombat>() is { } combat && set.Find<IAttributes>() is { } combatAttributes
            && !ReferenceEquals(combat.Attributes, combatAttributes))
            throw new ComposeException(ComposeError.ModuleMismatch,
                "Modul boj musí používat tentýž objekt IAttributes jako modul atributy v sadě.",
                ModuleIds.Combat);
        if (set.Find<ICombat>() is { } combatWithNeeds && set.Find<IPotreby>() is { } combatNeeds
            && (combatWithNeeds.Needs is null || !ReferenceEquals(combatWithNeeds.Needs, combatNeeds)))
            throw new ComposeException(ComposeError.ModuleMismatch,
                "Modul boj musí používat tentýž objekt IPotreby jako modul potreby v sadě, je-li modul potreby přítomen.",
                ModuleIds.Combat);
        if (set.Find<ICombat>() is { } combatWithEmotions && set.Find<IEmotions>() is { } combatEmotions
            && (combatWithEmotions.Emotions is null || !ReferenceEquals(combatWithEmotions.Emotions, combatEmotions)))
            throw new ComposeException(ComposeError.ModuleMismatch,
                "Modul boj musí používat tentýž objekt IEmotions jako modul emoce_nalada v sadě, je-li modul emoce_nalada přítomen.",
                ModuleIds.Combat);
        if (set.Find<IRozvrh>() is { } schedule && set.Find<IPotreby>() is { } scheduleNeeds
            && (schedule.Needs is null || !ReferenceEquals(schedule.Needs, scheduleNeeds)))
            throw new ComposeException(ComposeError.ModuleMismatch,
                "Modul rozvrh musí používat tentýž objekt IPotreby jako modul potreby v sadě, je-li modul potreby přítomen.",
                ModuleIds.Schedule);
        return new OrganismFacade(set);
    }

    /// <summary>Modul s veřejným rozhraním <typeparamref name="T"/>; null, pokud ho entita nemá.</summary>
    /// <typeparam name="T">Veřejné rozhraní hledaného modulu.</typeparam>
    public T? Find<T>() where T : class => Modules.Find<T>();

    /// <summary>Modul s veřejným rozhraním <typeparamref name="T"/>; chybí-li, výjimka.</summary>
    /// <typeparam name="T">Veřejné rozhraní hledaného modulu.</typeparam>
    public T Get<T>() where T : class => Modules.Get<T>();

    /// <summary>Zjistí, zda entita obsahuje modul s daným Id.</summary>
    /// <param name="moduleId">Id hledaného modulu.</param>
    public bool Has(string moduleId) => Modules.Contains(moduleId);

    /// <summary>
    /// Výsledný bonus atributu po únavě: odečte se od bonusu (ne od základu). Modul <c>potreby</c> se v M02 nevytváří;
    /// postih předává volající synteticky. Inteligence ≤ 2: postih k inteligenci neplatí; jinak bonus inteligence neklesne pod bonus stupně 2 (−4).
    /// </summary>
    /// <param name="id">Atribut.</param>
    /// <param name="fatiguePenalty">Nezáporný postih z únavy; null = z modulu potreby, pokud je v sadě.</param>
    public int GetEffectiveAttributeBonus(AttributeId id, int? fatiguePenalty = null)
    {
        var penalty = fatiguePenalty ?? Modules.Find<IPotreby>()?.GetFatiguePenalty(id) ?? 0;
        if (penalty < 0) throw new ArgumentOutOfRangeException(nameof(fatiguePenalty), fatiguePenalty, "Postih z únavy nesmí být záporný.");
        var attrs = Modules.Get<IAttributes>();
        var bonus = attrs.GetBonus(id);
        if (penalty == 0) return bonus;
        if (id == AttributeId.Intelligence && attrs.GetBaseline(AttributeId.Intelligence) <= 2)
            return bonus;
        var effective = bonus - penalty;
        if (id == AttributeId.Intelligence && effective < AttributeBonusTable.IntelligenceFloorBonus)
            return AttributeBonusTable.IntelligenceFloorBonus;
        return effective;
    }
}
