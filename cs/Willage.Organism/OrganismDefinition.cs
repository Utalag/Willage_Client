using Willage.Organism.Activities;
using Willage.Organism.Anatomy;
using Willage.Organism.Attributes;
using Willage.Organism.Combat;
using Willage.Organism.Decision;
using Willage.Organism.Identity;
using Willage.Organism.Needs;
using Willage.Organism.Memory;
using Willage.Organism.Movement;
using Willage.Organism.Nutrition;
using Willage.Organism.Perception;
using Willage.Organism.Preferences;
using Willage.Organism.Psychology;
using Willage.Organism.Schedule;

namespace Willage.Organism;

/// <summary>
/// Definice druhu (sdílená, neměnná): klíč druhu, identita druhu (M01), atributy (M02), volitelná anatomie (M02)
/// a deklarace modulů, ze kterých se jedinec skládá.
/// Sestavení se ověří už při načtení druhu (<see cref="Load"/>), ne až při vzniku jedince.
/// </summary>
public sealed class OrganismDefinition
{
    /// <summary>Stabilní klíč druhu (snake_case, např. <c>vlk_obecny</c>); po zveřejnění se nemění.</summary>
    public string SpeciesId { get; }
    /// <summary>Identita druhu (M01).</summary>
    public SpeciesIdentity Identity { get; }
    /// <summary>Atributy druhu (M02); povinné.</summary>
    public SpeciesAttributes Attributes { get; }
    /// <summary>Anatomie druhu (M02); null, pokud druh nemá tělo.</summary>
    public SpeciesAnatomy? Anatomy { get; }
    /// <summary>Potřeby druhu (M03); null, pokud druh nemá modul potreby.</summary>
    public SpeciesNeeds? Needs { get; }
    /// <summary>Výživa druhu (M03); null, pokud druh nemá modul vyziva.</summary>
    public SpeciesNutrition? Nutrition { get; }
    /// <summary>Vnímání druhu (M04); null, pokud druh nemá modul vnimani.</summary>
    public SpeciesPerception? Perception { get; }
    /// <summary>Pohyb druhu (M05); null, pokud druh nemá modul pohyb.</summary>
    public SpeciesMovement? Movement { get; }
    /// <summary>Rozhodování druhu (M06); null, pokud druh nemá modul rozhodovani.</summary>
    public SpeciesDecision? Decision { get; }
    /// <summary>Provádění činností druhu (M06); null, pokud druh nemá modul cinnosti.</summary>
    public SpeciesActivities? Activities { get; }
    /// <summary>Preference druhu (M07); null, pokud druh nemá modul preference.</summary>
    public SpeciesPreferences? Preferences { get; }
    /// <summary>Rozvrh druhu (M07); null, pokud druh nemá modul rozvrh.</summary>
    public SpeciesSchedule? Schedule { get; }
    /// <summary>Paměť druhu (M08); null, pokud druh nemá modul pamet.</summary>
    public SpeciesMemory? Memory { get; }
    /// <summary>Povaha druhu (M10); null, pokud druh nemá modul povaha_rysy.</summary>
    public SpeciesPersonality? Personality { get; }
    /// <summary>Emoce a nálada druhu (M10); null, pokud druh nemá modul emoce_nalada.</summary>
    public SpeciesEmotions? Emotions { get; }
    /// <summary>Přesvědčení druhu (M10); null, pokud druh nemá modul presvedceni.</summary>
    public SpeciesConviction? Conviction { get; }
    /// <summary>Boj druhu (M11); null, pokud druh nemá modul boj.</summary>
    public SpeciesCombat? Combat { get; }
    /// <summary>Deklarace modulů druhu v pořadí výpočtu odvozeném ze závislostí.</summary>
    public IReadOnlyList<ModuleDescriptor> Modules { get; }

    OrganismDefinition(string speciesId, SpeciesIdentity identity, SpeciesAttributes attributes, SpeciesAnatomy? anatomy, SpeciesNeeds? needs, SpeciesNutrition? nutrition, SpeciesPerception? perception, SpeciesMovement? movement, SpeciesDecision? decision, SpeciesActivities? activities, SpeciesPreferences? preferences, SpeciesSchedule? schedule, SpeciesMemory? memory, SpeciesPersonality? personality, SpeciesEmotions? emotions, SpeciesConviction? conviction, SpeciesCombat? combat, IReadOnlyList<ModuleDescriptor> modules)
    {
        SpeciesId = speciesId; Identity = identity; Attributes = attributes; Anatomy = anatomy; Needs = needs; Nutrition = nutrition; Perception = perception; Movement = movement; Decision = decision; Activities = activities; Preferences = preferences; Schedule = schedule; Memory = memory; Personality = personality; Emotions = emotions; Conviction = conviction; Combat = combat; Modules = modules;
    }

    /// <summary>Načte a ověří definici druhu.</summary>
    /// <param name="speciesId">Klíč druhu (snake_case).</param>
    /// <param name="identity">Identita druhu (M01).</param>
    /// <param name="attributes">Atributy druhu (M02); povinné.</param>
    /// <param name="modules">Deklarace modulů; musí obsahovat <see cref="ModuleIds.Identity"/> a <see cref="ModuleIds.Attributes"/>.</param>
    /// <param name="combat">Boj druhu (M11); null, pokud druh nemá modul boj.</param>
    /// <param name="anatomy">Anatomie druhu (M02); null, pokud druh nemá tělo — pak nesmí být v <paramref name="modules"/> deklarace <see cref="ModuleIds.Anatomy"/>.</param>
    /// <exception cref="ComposeException">Sada modulů je neplatná nebo je nesoulad anatomie a deklarací.</exception>
    public static OrganismDefinition Load(string speciesId, SpeciesIdentity identity, SpeciesAttributes attributes, IEnumerable<ModuleDescriptor> modules, SpeciesAnatomy? anatomy = null, SpeciesNeeds? needs = null, SpeciesNutrition? nutrition = null, SpeciesPerception? perception = null, SpeciesMovement? movement = null, SpeciesDecision? decision = null, SpeciesActivities? activities = null, SpeciesPreferences? preferences = null, SpeciesSchedule? schedule = null, SpeciesMemory? memory = null, SpeciesPersonality? personality = null, SpeciesEmotions? emotions = null, SpeciesConviction? conviction = null, SpeciesCombat? combat = null)
    {
        ArgumentNullException.ThrowIfNull(identity);
        ArgumentNullException.ThrowIfNull(attributes);
        ArgumentNullException.ThrowIfNull(modules);
        if (!ModuleGraph.IsValidId(speciesId))
            throw new ComposeException(ComposeError.InvalidModule, $"Neplatný klíč druhu „{speciesId}“ (povoleno: malá písmena a–z, číslice a „_“, začíná písmenem).", speciesId);
        var graph = ModuleGraph.Validate(modules.ToList());
        var moduleIds = graph.Order.Select(m => m.Id).ToHashSet(StringComparer.Ordinal);
        ValidateOptionalModule(speciesId, ModuleIds.Anatomy, anatomy is not null, moduleIds.Contains(ModuleIds.Anatomy));
        ValidateOptionalModule(speciesId, ModuleIds.Needs, needs is not null, moduleIds.Contains(ModuleIds.Needs));
        ValidateOptionalModule(speciesId, ModuleIds.Nutrition, nutrition is not null, moduleIds.Contains(ModuleIds.Nutrition));
        ValidateOptionalModule(speciesId, ModuleIds.Perception, perception is not null, moduleIds.Contains(ModuleIds.Perception));
        if (moduleIds.Contains(ModuleIds.Perception) && anatomy is null)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ deklaruje modul „{ModuleIds.Perception}“, ale chybí {nameof(SpeciesAnatomy)} ({ModuleIds.Anatomy}).", ModuleIds.Perception);
        if (perception is null && moduleIds.Contains(ModuleIds.Perception))
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ deklaruje modul „{ModuleIds.Perception}“ bez definice {nameof(SpeciesPerception)}.", ModuleIds.Perception);
        ValidateOptionalModule(speciesId, ModuleIds.Movement, movement is not null, moduleIds.Contains(ModuleIds.Movement));
        if (movement is null && moduleIds.Contains(ModuleIds.Movement))
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ deklaruje modul „{ModuleIds.Movement}“ bez definice {nameof(SpeciesMovement)}.", ModuleIds.Movement);
        if (movement is not null && anatomy is null)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ má {nameof(SpeciesMovement)}, ale chybí anatomie druhu.", ModuleIds.Movement);
        if (needs is null && TryGetModule(graph.Order, ModuleIds.Needs, out var needsDecl)
            && needsDecl.RequiredDependencies.Contains(ModuleIds.Attributes))
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ deklaruje modul „{ModuleIds.Needs}“ bez definice {nameof(SpeciesNeeds)}.", ModuleIds.Needs);
        if (nutrition is null && moduleIds.Contains(ModuleIds.Nutrition))
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ deklaruje modul „{ModuleIds.Nutrition}“ bez definice {nameof(SpeciesNutrition)}.", ModuleIds.Nutrition);
        if (nutrition is not null && needs is null)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ má {nameof(SpeciesNutrition)}, ale chybí {nameof(SpeciesNeeds)}.", ModuleIds.Nutrition);
        // deklarace modulu bez dat druhu u M06 nevadí (definice druhu se skládá i z obecných deklarací);
        // že jedinec modul má, se ověří až v Compose
        if (decision is not null && !moduleIds.Contains(ModuleIds.Decision))
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ má data pro modul „{ModuleIds.Decision}“, ale v deklaracích chybí.", ModuleIds.Decision);
        if (activities is not null && !moduleIds.Contains(ModuleIds.Activities))
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ má data pro modul „{ModuleIds.Activities}“, ale v deklaracích chybí.", ModuleIds.Activities);
        if (activities is not null && decision is null)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ má {nameof(SpeciesActivities)}, ale chybí {nameof(SpeciesDecision)}.", ModuleIds.Activities);
        if (preferences is not null && !moduleIds.Contains(ModuleIds.Preferences))
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ má data pro modul „{ModuleIds.Preferences}“, ale v deklaracích chybí.", ModuleIds.Preferences);
        if (preferences is null && moduleIds.Contains(ModuleIds.Preferences))
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ deklaruje modul „{ModuleIds.Preferences}“ bez definice {nameof(SpeciesPreferences)}.", ModuleIds.Preferences);
        if (schedule is not null && !moduleIds.Contains(ModuleIds.Schedule))
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ má data pro modul „{ModuleIds.Schedule}“, ale v deklaracích chybí.", ModuleIds.Schedule);
        if (schedule is null && moduleIds.Contains(ModuleIds.Schedule))
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ deklaruje modul „{ModuleIds.Schedule}“ bez definice {nameof(SpeciesSchedule)}.", ModuleIds.Schedule);
        if (memory is not null && !moduleIds.Contains(ModuleIds.Memory))
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ má data pro modul „{ModuleIds.Memory}“, ale v deklaracích chybí.", ModuleIds.Memory);
        // deklarace modulu bez dat druhu u M08 a M10 nevadí (stejně jako u M06); že jedinec modul má, se ověří až v Compose
        if (personality is not null && !moduleIds.Contains(ModuleIds.Personality))
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ má data pro modul „{ModuleIds.Personality}“, ale v deklaracích chybí.", ModuleIds.Personality);
        if (emotions is not null && !moduleIds.Contains(ModuleIds.Emotions))
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ má data pro modul „{ModuleIds.Emotions}“, ale v deklaracích chybí.", ModuleIds.Emotions);
        if (conviction is not null && !moduleIds.Contains(ModuleIds.Conviction))
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ má data pro modul „{ModuleIds.Conviction}“, ale v deklaracích chybí.", ModuleIds.Conviction);
        if (combat is not null && !moduleIds.Contains(ModuleIds.Combat))
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ má data pro modul „{ModuleIds.Combat}“, ale v deklaracích chybí.", ModuleIds.Combat);
        // deklarace modulu bez dat druhu u M11 nevadí (stejně jako u M06, M08 a M10); že jedinec modul má, se ověří až v Compose
        var attributesDecl = graph.Order.FirstOrDefault(m => m.Id == ModuleIds.Attributes);
        if (attributesDecl is not null)
        {
            var expected = AttributesModule.DescriptorFor(attributes.Set);
            if (!DescriptorSame(expected, attributesDecl))
                throw new ComposeException(ComposeError.InvalidModule,
                    $"Deklarace modulu „{ModuleIds.Attributes}“ neodpovídá sadě atributů druhu „{speciesId}“.",
                    ModuleIds.Attributes);
        }
        return new OrganismDefinition(speciesId, identity, attributes, anatomy, needs, nutrition, perception, movement, decision, activities, preferences, schedule, memory, personality, emotions, conviction, combat, graph.Order);
    }

    static void ValidateOptionalModule(string speciesId, string moduleId, bool hasSpecies, bool hasDecl, bool requireDeclWhenData = true)
    {
        if (requireDeclWhenData && hasSpecies && !hasDecl)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{speciesId}“ má data pro modul „{moduleId}“, ale v deklaracích chybí.", moduleId);
        if (moduleId is ModuleIds.Anatomy)
        {
            if (!hasSpecies && hasDecl)
                throw new ComposeException(ComposeError.InvalidModule,
                    $"Druh „{speciesId}“ nemá data pro modul „{moduleId}“, ale deklarace ho obsahuje.", moduleId);
        }
    }

    static bool TryGetModule(IReadOnlyList<ModuleDescriptor> modules, string id, out ModuleDescriptor descriptor)
    {
        foreach (var m in modules)
            if (m.Id == id) { descriptor = m; return true; }
        descriptor = default!;
        return false;
    }

    static bool DescriptorSame(ModuleDescriptor expected, ModuleDescriptor actual)
        => expected.Cadence == actual.Cadence
        && SameItems(expected.RequiredDependencies, actual.RequiredDependencies)
        && SameItems(expected.OptionalDependencies, actual.OptionalDependencies)
        && SameItems(expected.OwnedValues, actual.OwnedValues);

    /// <summary>
    /// Sestaví entitu z instancí modulů. Moduly musí odpovídat deklaracím druhu a sdílet objekty druhu
    /// (<see cref="IIdentity.Species"/>, <see cref="IAttributes.Species"/>, případně <see cref="IAnatomy.Species"/>).
    /// </summary>
    /// <param name="modules">Instance modulů jedince.</param>
    /// <exception cref="ComposeException">Moduly neodpovídají definici druhu nebo je sada neplatná.</exception>
    public OrganismFacade Compose(IEnumerable<IOrganismModule> modules)
    {
        ArgumentNullException.ThrowIfNull(modules);
        var facade = OrganismFacade.Compose(modules);
        var expected = Modules.Select(m => m.Id).ToHashSet(StringComparer.Ordinal);
        var actual = facade.Modules.Select(m => m.Id).ToHashSet(StringComparer.Ordinal);
        var missing = expected.Except(actual).OrderBy(x => x, StringComparer.Ordinal).ToList();
        var extra = actual.Except(expected).OrderBy(x => x, StringComparer.Ordinal).ToList();
        if (missing.Count > 0 || extra.Count > 0)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Moduly jedince neodpovídají druhu „{SpeciesId}“ (chybí: {string.Join(", ", missing)}; navíc: {string.Join(", ", extra)}).",
                SpeciesId, missing.Concat(extra).ToList());

        var descriptors = Modules.ToDictionary(m => m.Id, StringComparer.Ordinal);
        foreach (var module in facade.Modules)
        {
            var declared = descriptors[module.Id];
            var fromModule = ModuleDescriptor.From(module);
            if (fromModule.Cadence != declared.Cadence
                || !SameItems(fromModule.RequiredDependencies, declared.RequiredDependencies)
                || !SameItems(fromModule.OptionalDependencies, declared.OptionalDependencies)
                || !SameItems(fromModule.OwnedValues, declared.OwnedValues))
                throw new ComposeException(ComposeError.ModuleMismatch,
                    $"Modul „{module.Id}“ neodpovídá deklaraci druhu „{SpeciesId}“.",
                    module.Id);
        }

        if (!ReferenceEquals(facade.Get<IIdentity>().Species, Identity))
            throw new ComposeException(ComposeError.SpeciesMismatch,
                $"Identita jedince nepatří k druhu „{SpeciesId}“ (IIdentity.Species musí být tentýž objekt jako definice).",
                ModuleIds.Identity, new[] { SpeciesId });

        if (!ReferenceEquals(facade.Get<IAttributes>().Species, Attributes))
            throw new ComposeException(ComposeError.SpeciesMismatch,
                $"Atributy jedince nepatří k druhu „{SpeciesId}“ (IAttributes.Species musí být tentýž objekt jako definice).",
                ModuleIds.Attributes, new[] { SpeciesId });

        if (Anatomy is not null)
        {
            if (facade.Find<IAnatomy>() is not { } anatomy || !ReferenceEquals(anatomy.Species, Anatomy))
                throw new ComposeException(ComposeError.SpeciesMismatch,
                    $"Anatomie jedince nepatří k druhu „{SpeciesId}“ (IAnatomy.Species musí být tentýž objekt jako definice).",
                    ModuleIds.Anatomy, new[] { SpeciesId });
        }
        else if (facade.Find<IAnatomy>() is not null)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{SpeciesId}“ nemá anatomii, ale jedinec modul „{ModuleIds.Anatomy}“ obsahuje.", ModuleIds.Anatomy);

        if (Needs is not null)
        {
            if (facade.Find<IPotreby>() is not { } potreby || !ReferenceEquals(potreby.Species, Needs))
                throw new ComposeException(ComposeError.SpeciesMismatch,
                    $"Potřeby jedince nepatří k druhu „{SpeciesId}“ (IPotreby.Species musí být tentýž objekt jako definice).",
                    ModuleIds.Needs, new[] { SpeciesId });
        }
        else if (facade.Find<IPotreby>() is not null)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{SpeciesId}“ nemá potreby, ale jedinec modul „{ModuleIds.Needs}“ obsahuje.", ModuleIds.Needs);

        if (Nutrition is not null)
        {
            if (facade.Find<IVyziva>() is not { } vyziva || !ReferenceEquals(vyziva.Species, Nutrition))
                throw new ComposeException(ComposeError.SpeciesMismatch,
                    $"Výživa jedince nepatří k druhu „{SpeciesId}“ (IVyziva.Species musí být tentýž objekt jako definice).",
                    ModuleIds.Nutrition, new[] { SpeciesId });
        }
        else if (facade.Find<IVyziva>() is not null)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{SpeciesId}“ nemá výživu, ale jedinec modul „{ModuleIds.Nutrition}“ obsahuje.", ModuleIds.Nutrition);

        if (Perception is not null)
        {
            if (facade.Find<IPerception>() is not { } vnimani || !ReferenceEquals(vnimani.Species, Perception))
                throw new ComposeException(ComposeError.SpeciesMismatch,
                    $"Vnímání jedince nepatří k druhu „{SpeciesId}“ (IPerception.Species musí být tentýž objekt jako definice).",
                    ModuleIds.Perception, new[] { SpeciesId });
            if (!string.Equals(vnimani.SpeciesId, SpeciesId, StringComparison.Ordinal))
                throw new ComposeException(ComposeError.SpeciesMismatch,
                    $"Klíč druhu vnímání jedince „{vnimani.SpeciesId}“ neodpovídá druhu „{SpeciesId}“.",
                    ModuleIds.Perception, new[] { SpeciesId });
        }
        else if (facade.Find<IPerception>() is not null)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{SpeciesId}“ nemá vnímání, ale jedinec modul „{ModuleIds.Perception}“ obsahuje.", ModuleIds.Perception);

        if (Movement is not null)
        {
            if (Anatomy is null)
                throw new ComposeException(ComposeError.InvalidModule,
                    $"Druh „{SpeciesId}“ má pohyb, ale chybí anatomie druhu.", ModuleIds.Movement);
            if (facade.Find<IMovement>() is not { } movement || !ReferenceEquals(movement.Species, Movement))
                throw new ComposeException(ComposeError.SpeciesMismatch,
                    $"Pohyb jedince nepatří k druhu „{SpeciesId}“ (IMovement.Species musí být tentýž objekt jako definice).",
                    ModuleIds.Movement, new[] { SpeciesId });
        }
        else if (facade.Find<IMovement>() is not null)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{SpeciesId}“ nemá pohyb, ale jedinec modul „{ModuleIds.Movement}“ obsahuje.", ModuleIds.Movement);

        if (Decision is not null)
        {
            if (facade.Find<IRozhodovani>() is not { } rozhodovani || !ReferenceEquals(rozhodovani.Species, Decision))
                throw new ComposeException(ComposeError.SpeciesMismatch,
                    $"Rozhodování jedince nepatří k druhu „{SpeciesId}“ (IRozhodovani.Species musí být tentýž objekt jako definice).",
                    ModuleIds.Decision, new[] { SpeciesId });
        }
        else if (facade.Find<IRozhodovani>() is not null)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{SpeciesId}“ nemá rozhodování, ale jedinec modul „{ModuleIds.Decision}“ obsahuje.", ModuleIds.Decision);

        if (Activities is not null)
        {
            if (facade.Find<ICinnosti>() is not { } cinnosti || !ReferenceEquals(cinnosti.Species, Activities))
                throw new ComposeException(ComposeError.SpeciesMismatch,
                    $"Činnosti jedince nepatří k druhu „{SpeciesId}“ (ICinnosti.Species musí být tentýž objekt jako definice).",
                    ModuleIds.Activities, new[] { SpeciesId });
        }
        else if (facade.Find<ICinnosti>() is not null)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{SpeciesId}“ nemá činnosti, ale jedinec modul „{ModuleIds.Activities}“ obsahuje.", ModuleIds.Activities);

        if (Memory is not null)
        {
            if (facade.Find<IMemory>() is not { } pamet || !ReferenceEquals(pamet.Species, Memory))
                throw new ComposeException(ComposeError.SpeciesMismatch,
                    $"Paměť jedince nepatří k druhu „{SpeciesId}“ (IMemory.Species musí být tentýž objekt jako definice).",
                    ModuleIds.Memory, new[] { SpeciesId });
        }
        else if (facade.Find<IMemory>() is not null)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{SpeciesId}“ nemá paměť, ale jedinec modul „{ModuleIds.Memory}“ obsahuje.", ModuleIds.Memory);

        if (Personality is not null)
        {
            if (facade.Find<IPersonality>() is not { } povaha || !ReferenceEquals(povaha.Species, Personality))
                throw new ComposeException(ComposeError.SpeciesMismatch,
                    $"Povaha jedince nepatří k druhu „{SpeciesId}“ (IPersonality.Species musí být tentýž objekt jako definice).",
                    ModuleIds.Personality, new[] { SpeciesId });
        }
        else if (facade.Find<IPersonality>() is not null)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{SpeciesId}“ nemá povahu, ale jedinec modul „{ModuleIds.Personality}“ obsahuje.", ModuleIds.Personality);

        if (Emotions is not null)
        {
            if (facade.Find<IEmotions>() is not { } emoce || !ReferenceEquals(emoce.Species, Emotions))
                throw new ComposeException(ComposeError.SpeciesMismatch,
                    $"Emoce a nálada jedince nepatří k druhu „{SpeciesId}“ (IEmotions.Species musí být tentýž objekt jako definice).",
                    ModuleIds.Emotions, new[] { SpeciesId });
        }
        else if (facade.Find<IEmotions>() is not null)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{SpeciesId}“ nemá emoce a náladu, ale jedinec modul „{ModuleIds.Emotions}“ obsahuje.", ModuleIds.Emotions);

        if (Conviction is not null)
        {
            if (facade.Find<IConviction>() is not { } presvedceni || !ReferenceEquals(presvedceni.Species, Conviction))
                throw new ComposeException(ComposeError.SpeciesMismatch,
                    $"Přesvědčení jedince nepatří k druhu „{SpeciesId}“ (IConviction.Species musí být tentýž objekt jako definice).",
                    ModuleIds.Conviction, new[] { SpeciesId });
        }
        else if (facade.Find<IConviction>() is not null)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{SpeciesId}“ nemá přesvědčení, ale jedinec modul „{ModuleIds.Conviction}“ obsahuje.", ModuleIds.Conviction);

        if (Combat is not null)
        {
            if (facade.Find<ICombat>() is not { } boj || !ReferenceEquals(boj.Species, Combat))
                throw new ComposeException(ComposeError.SpeciesMismatch,
                    $"Boj jedince nepatří k druhu „{SpeciesId}“ (ICombat.Species musí být tentýž objekt jako definice).",
                    ModuleIds.Combat, new[] { SpeciesId });
        }
        else if (facade.Find<ICombat>() is not null)
            throw new ComposeException(ComposeError.InvalidModule,
                $"Druh „{SpeciesId}“ nemá boj, ale jedinec modul „{ModuleIds.Combat}“ obsahuje.", ModuleIds.Combat);

        return facade;
    }

    /// <summary>Porovná kolekce Id podle obsahu (pořadí nehraje roli, násobnost ano).</summary>
    static bool SameItems(IReadOnlyCollection<string> a, IReadOnlyCollection<string> b)
        => a.Count == b.Count
        && a.OrderBy(x => x, StringComparer.Ordinal).SequenceEqual(b.OrderBy(x => x, StringComparer.Ordinal), StringComparer.Ordinal);
}