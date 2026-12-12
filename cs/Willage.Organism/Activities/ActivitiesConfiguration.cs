using Willage.Organism.Decision;
using Willage.Organism.Movement;
using Willage.Organism.Needs;

namespace Willage.Organism.Activities;

/// <summary>
/// Konfigurace provádění konkrétního organismu jako data (řez 3 M06): které
/// činnosti modul <c>cinnosti</c> provádí a parametry provádění, které
/// <see cref="ActivityDefinition"/> nenese. Předává se konstruktoru modulu
/// činností stejně jako parametry; slot v OrganismDefinition je otevřený bod.
/// Hodnoty jsou pracovní, pokud nejsou rozhodnuté Janem (plán řezu 3 sekce 6).
/// </summary>
public sealed class ActivitiesConfiguration
{
    readonly string[] _executedActivities;
    readonly System.Collections.ObjectModel.ReadOnlyCollection<string> _executedView;

    /// <summary>
    /// Činnosti, které modul provádí, v pořadí konfigurace. Idle provádění umí
    /// vždy a v seznamu být nemusí. Pohled jen pro čtení vytvořený jednou
    /// v konstruktoru; čtení nealokuje.
    /// </summary>
    public IReadOnlyList<string> ExecutedActivities => _executedView;

    /// <summary>Tolerance dorazení k bodovému cíli v metrech; pracovní hodnota, rozsah 0 až 10 podle druhu.</summary>
    public double ArrivalToleranceM { get; }
    /// <summary>Bezpečná vzdálenost útěku v metrech; rozhodnuté hodnoty podle druhu (jelen 30, zajíc 20, vlk 30, člověk 35, skřet 30).</summary>
    public double FleeSafeDistanceM { get; }
    /// <summary>Účinek Eat v bodech hladu za herní hodinu (jednotka rozhodnuta Janem 12. 12. 2026, kalibrace pracovní).</summary>
    public double EatEffectPointsPerGameHour { get; }
    /// <summary>Účinek Drink v bodech žízně za herní hodinu (jednotka rozhodnuta Janem 12. 12. 2026, kalibrace pracovní).</summary>
    public double DrinkEffectPointsPerGameHour { get; }
    /// <summary>Stupeň únavy, na který Rest odpočívá; výchozí Tired (rozhodnutí Jana 12. 12. 2026).</summary>
    public FatigueStage RestCompleteStage { get; }
    /// <summary>Úroveň aktivity při Eating a Drinking; pracovní hodnota 0 až 1 (OPEN.18).</summary>
    public double FeedingActivityLevel { get; }
    /// <summary>Úroveň aktivity při přesunu a útěku; pracovní hodnota 0 až 1 (OPEN.18).</summary>
    public double MovingActivityLevel { get; }
    /// <summary>Režim pohybu při přesunu k cíli; pracovní hodnota, omezí se povolenými režimy.</summary>
    public MovementMode TravelMode { get; }
    /// <summary>Režim pohybu při útěku; pracovní hodnota, omezí se povolenými režimy.</summary>
    public MovementMode EscapeMode { get; }

    /// <summary>Vytvoří konfiguraci; hodnoty mimo rozsah, duplicitní a neznámé činnosti odmítne výjimkou.</summary>
    /// <param name="executedActivities">Činnosti katalogu, které modul provádí.</param>
    /// <param name="arrivalToleranceM">Tolerance dorazení v metrech, rozsah 0 až 10.</param>
    /// <param name="fleeSafeDistanceM">Bezpečná vzdálenost útěku v metrech, &gt; 0.</param>
    /// <param name="eatEffectPointsPerGameHour">Účinek Eat v bodech za herní hodinu; &gt; 0, když se provádí Eat.</param>
    /// <param name="drinkEffectPointsPerGameHour">Účinek Drink v bodech za herní hodinu; &gt; 0, když se provádí Drink.</param>
    /// <param name="restCompleteStage">Stupeň únavy ukončení Restu; nejhorší přípustný je Exhausted.</param>
    /// <param name="feedingActivityLevel">Úroveň aktivity při krmení a pití, 0 až 1.</param>
    /// <param name="movingActivityLevel">Úroveň aktivity při pohybu, 0 až 1.</param>
    /// <param name="travelMode">Režim pohybu při přesunu.</param>
    /// <param name="escapeMode">Režim pohybu při útěku.</param>
    public ActivitiesConfiguration(
        IReadOnlyList<string> executedActivities,
        double arrivalToleranceM = 1.0,
        double fleeSafeDistanceM = 30.0,
        double eatEffectPointsPerGameHour = 0,
        double drinkEffectPointsPerGameHour = 0,
        FatigueStage restCompleteStage = FatigueStage.Tired,
        double feedingActivityLevel = 0.3,
        double movingActivityLevel = 1.0,
        MovementMode travelMode = MovementMode.Walk,
        MovementMode escapeMode = MovementMode.Run)
    {
        ArgumentNullException.ThrowIfNull(executedActivities);
        _executedActivities = new string[executedActivities.Count];
        for (var i = 0; i < executedActivities.Count; i++)
        {
            var activityId = executedActivities[i];
            if (string.IsNullOrEmpty(activityId) || !ActivityCatalog.IsKnown(activityId))
                throw new ArgumentException($"Neznámá činnost „{activityId}“ v konfiguraci provádění.",
                    nameof(executedActivities));
            for (var j = 0; j < i; j++)
                if (_executedActivities[j] == activityId)
                    throw new ArgumentException($"Duplicitní činnost „{activityId}“ v konfiguraci provádění.",
                        nameof(executedActivities));
            _executedActivities[i] = activityId;
        }
        _executedView = Array.AsReadOnly(_executedActivities);

        if (!double.IsFinite(arrivalToleranceM) || arrivalToleranceM < 0 || arrivalToleranceM > 10)
            throw new ArgumentOutOfRangeException(nameof(arrivalToleranceM), arrivalToleranceM,
                "Tolerance dorazení má rozsah 0 až 10 m.");
        ArrivalToleranceM = arrivalToleranceM;
        if (!double.IsFinite(fleeSafeDistanceM) || fleeSafeDistanceM <= 0)
            throw new ArgumentOutOfRangeException(nameof(fleeSafeDistanceM), fleeSafeDistanceM,
                "Bezpečná vzdálenost útěku musí být konečné číslo > 0.");
        FleeSafeDistanceM = fleeSafeDistanceM;
        EatEffectPointsPerGameHour = ValidateEffectRate(eatEffectPointsPerGameHour,
            nameof(eatEffectPointsPerGameHour), ActivityIds.Eat);
        DrinkEffectPointsPerGameHour = ValidateEffectRate(drinkEffectPointsPerGameHour,
            nameof(drinkEffectPointsPerGameHour), ActivityIds.Drink);
        if (!Enum.IsDefined(restCompleteStage) || restCompleteStage > FatigueStage.Exhausted)
            throw new ArgumentOutOfRangeException(nameof(restCompleteStage), restCompleteStage,
                "Stupeň ukončení Restu smí být nejhorší Exhausted.");
        RestCompleteStage = restCompleteStage;
        FeedingActivityLevel = ValidateActivityLevel(feedingActivityLevel, nameof(feedingActivityLevel));
        MovingActivityLevel = ValidateActivityLevel(movingActivityLevel, nameof(movingActivityLevel));
        if (!Enum.IsDefined(travelMode))
            throw new ArgumentOutOfRangeException(nameof(travelMode), travelMode, "Neznámý režim pohybu.");
        TravelMode = travelMode;
        if (!Enum.IsDefined(escapeMode))
            throw new ArgumentOutOfRangeException(nameof(escapeMode), escapeMode, "Neznámý režim pohybu.");
        EscapeMode = escapeMode;
    }

    double ValidateEffectRate(double value, string name, string activityId)
    {
        if (!double.IsFinite(value) || value < 0)
            throw new ArgumentOutOfRangeException(name, value,
                "Rychlost účinku musí být konečné číslo ≥ 0 bodů za herní hodinu.");
        if (value == 0 && Executes(activityId))
            throw new ArgumentOutOfRangeException(name, value,
                $"Prováděná činnost {activityId} vyžaduje rychlost účinku > 0 bodů za herní hodinu.");
        return value;
    }

    static double ValidateActivityLevel(double value, string name)
    {
        if (!double.IsFinite(value) || value < 0 || value > 1)
            throw new ArgumentOutOfRangeException(name, value, "Úroveň aktivity má rozsah 0 až 1.");
        return value;
    }

    /// <summary>Provádí modul činnost? Idle provádí vždy. Bez alokací.</summary>
    /// <param name="activityId">Id činnosti katalogu.</param>
    public bool Executes(string activityId)
    {
        if (activityId == ActivityIds.Idle) return true;
        for (var i = 0; i < _executedActivities.Length; i++)
            if (_executedActivities[i] == activityId) return true;
        return false;
    }
}
