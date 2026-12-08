using Willage.Organism.Movement;
using Willage.Organism.Needs;

namespace Willage.Organism.Decision;

/// <summary>
/// Položka seznamu činností druhu (<c>rozhodovani.definice</c>: seznam činností a zájmů druhu, váhy).
/// Hodnoty <see cref="Value"/>, <see cref="PlannedSeconds"/>, <see cref="ActivityLevel"/> a účinky jsou data druhu.
/// </summary>
public sealed class ActivityDefinition
{
    /// <summary>Id činnosti z <see cref="BehaviorCatalog"/> (nebo vlastní id druhu).</summary>
    public string Id { get; }
    /// <summary>Instinkt, jehož váhou se hodnota cíle násobí; prázdné = bez instinktu.</summary>
    public string Instinct { get; }
    /// <summary>Potřeba, kterou činnost uspokojuje; null = činnost bez potřeby.</summary>
    public NeedId? Need { get; }
    /// <summary>Hodnota cíle (násobič priority).</summary>
    public double Value { get; }
    /// <summary>Způsob pohybu při činnosti.</summary>
    public MovementMode MovementMode { get; }
    /// <summary>Druh činnosti pro sazby únavy (M03).</summary>
    public ActivityKind ActivityKind { get; }
    /// <summary>Úroveň aktivity A (0–1) hlášená modulu potřeb.</summary>
    public double ActivityLevel { get; }
    /// <summary>Lze činnost přerušit jiným záměrem?</summary>
    public bool Interruptible { get; }
    /// <summary>Plánovaná délka v reálných sekundách; 0 = bez plánovaného konce (do uspokojení potřeby).</summary>
    public double PlannedSeconds { get; }
    /// <summary>Je to reakce na vnímanou hrozbu (útěk)? Bez modulu vnímání se taková činnost nenabídne.</summary>
    public bool RequiresThreat { get; }
    /// <summary>Účinek činnosti.</summary>
    public ActivityEffect Effect { get; }

    /// <summary>Vytvoří a ověří položku činnosti druhu.</summary>
    public ActivityDefinition(
        string id,
        string instinct,
        NeedId? need,
        double value,
        MovementMode movementMode,
        ActivityKind activityKind,
        double activityLevel,
        bool interruptible,
        double plannedSeconds,
        bool requiresThreat,
        ActivityEffect effect)
    {
        if (!BehaviorCatalog.IsValidId(id)) throw new ArgumentException($"Neplatné id činnosti „{id}“.", nameof(id));
        if (!string.IsNullOrEmpty(instinct) && !InstinctCatalog.IsValidId(instinct))
            throw new ArgumentException($"Neplatné id instinktu „{instinct}“.", nameof(instinct));
        if (need is { } n && !Enum.IsDefined(n)) throw new ArgumentOutOfRangeException(nameof(need), need, "Neznámá potřeba.");
        if (!double.IsFinite(value) || value <= 0) throw new ArgumentOutOfRangeException(nameof(value), value, "Hodnota cíle musí být konečné číslo > 0.");
        if (!Enum.IsDefined(movementMode)) throw new ArgumentOutOfRangeException(nameof(movementMode), movementMode, "Neznámý způsob pohybu.");
        if (!Enum.IsDefined(activityKind)) throw new ArgumentOutOfRangeException(nameof(activityKind), activityKind, "Neznámá činnost.");
        if (!double.IsFinite(activityLevel) || activityLevel is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(activityLevel), activityLevel, "A musí být 0–1.");
        if (!double.IsFinite(plannedSeconds) || plannedSeconds < 0)
            throw new ArgumentOutOfRangeException(nameof(plannedSeconds), plannedSeconds, "Plánovaná délka musí být konečné číslo ≥ 0.");
        if (!Enum.IsDefined(effect.Kind)) throw new ArgumentOutOfRangeException(nameof(effect), effect.Kind, "Neznámý účinek.");
        if (effect.Kind != EffectKind.None && (!double.IsFinite(effect.AmountPerSecond) || effect.AmountPerSecond <= 0))
            throw new ArgumentOutOfRangeException(nameof(effect), effect.AmountPerSecond, "Účinek musí mít kladné množství za sekundu.");
        if (effect.Kind == EffectKind.SatisfyNeed && need is null)
            throw new ArgumentException("Účinek SatisfyNeed vyžaduje uvedenou potřebu.", nameof(effect));
        Id = id;
        Instinct = instinct ?? string.Empty;
        Need = need;
        Value = value;
        MovementMode = movementMode;
        ActivityKind = activityKind;
        ActivityLevel = activityLevel;
        Interruptible = interruptible;
        PlannedSeconds = plannedSeconds;
        RequiresThreat = requiresThreat;
        Effect = effect;
    }
}
