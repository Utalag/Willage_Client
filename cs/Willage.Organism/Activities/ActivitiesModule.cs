using Willage.Organism.Decision;

namespace Willage.Organism.Activities;

/// <summary>
/// Modul <c>cinnosti</c> (M06), řez 1: deklarace a vazba na rozhodování téhož jedince.
/// Provádění záměru krok za krokem (StepActivity) a klíče provádění činností
/// (action_outcome, action_arrived, action_elapsed_ticks, hunt_pause_until_tick,
/// chase_started_tick) patří řezu 3 a 4; v řezu 1 se nedeklarují, aby nevznikl
/// dluh mrtvých klíčů C14/DEV.27.
/// </summary>
public sealed class ActivitiesModule : IActivities
{
    static readonly string[] RequiredDeps = { ModuleIds.Decision };
    static readonly string[] OptionalDeps = { ModuleIds.Movement, ModuleIds.Needs, ModuleIds.Perception };

    /// <summary>Deklarace modulu pro druh.</summary>
    public static ModuleDescriptor Descriptor { get; } =
        new(ModuleIds.Activities, ModuleCadence.EveryTick, RequiredDeps, OptionalDeps, Array.Empty<string>());

    /// <summary>Vytvoří modul činností jedince.</summary>
    /// <param name="decision">Rozhodování téhož jedince (povinná závislost).</param>
    public ActivitiesModule(IDecision decision)
    {
        ArgumentNullException.ThrowIfNull(decision);
        Decision = decision;
    }

    /// <inheritdoc />
    public string Id => ModuleIds.Activities;
    /// <inheritdoc />
    public IReadOnlyCollection<string> RequiredDependencies => RequiredDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OptionalDependencies => OptionalDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OwnedValues => Array.Empty<string>();
    /// <inheritdoc />
    public ModuleCadence Cadence => ModuleCadence.EveryTick;
    /// <inheritdoc />
    public IDecision Decision { get; }
}
