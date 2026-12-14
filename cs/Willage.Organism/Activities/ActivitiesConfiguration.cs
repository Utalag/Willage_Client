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
    /// <summary>Účinek Feed v bodech hladu za herní hodinu (R5-04 B, řez 5).</summary>
    public double FeedEffectPointsPerGameHour { get; }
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
    /// <summary>
    /// Pauza lovu po vzdání honu v ticích; rozhodnuto Janem 13. 12. 2026 na
    /// 3 000 tiků (300 simulačních sekund, 5 herních hodin), odchylka proti
    /// PAR.M06.hunt_pause_s 600 s ze specifikace (plán řezu 4, R4-03).
    /// </summary>
    public long HuntPauseTicks { get; }
    /// <summary>
    /// Časový strop výpadu a stíhání v ticích; rozhodnutý rozsah 2 až 5 minut
    /// (1 200 až 3 000 tiků), výchozí 1 800 tiků (3 minuty) je pracovní hodnota.
    /// </summary>
    public long HuntMaxChaseTicks { get; }
    /// <summary>Limit hledání kořisti v ticích (OPEN.06 varianta A); pracovní hodnota 300 tiků.</summary>
    public long SearchLimitTicks { get; }
    /// <summary>
    /// Časový strop plížení v pásmu Sneak v ticích; rozhodnuto Janem
    /// 13. 12. 2026 na 1 200 tiků a měří se až pod
    /// <see cref="StalkSneakDistanceM"/> (O4-12).
    /// </summary>
    public long StalkMaxTicks { get; }
    /// <summary>
    /// Pojistný strop celého přiblížení od začátku záměru Hunt v ticích
    /// (rozhodnutí Jana A4-02, 13. 12. 2026): kořist odcházející rychlostí
    /// chůze lovce až po práh útěku drží lovce v pásmu Walk bez limitu
    /// a držený Hunt blokuje L3 včetně žízně. Výchozí 3 600 tiků je
    /// pracovní hodnota; přiblížení ke stojící kořisti ze 150 m trvá
    /// asi 1 381 tiků, takže strop běžný hon neukončí. Po vypršení se hon
    /// vzdá důvodem HuntGivenUpStalkTimeout a nasadí se pauza lovu.
    /// </summary>
    public long HuntApproachMaxTicks { get; }
    /// <summary>
    /// Hranice pásem přiblížení v metrech: nad ní režim
    /// <see cref="HuntApproachMode"/>, pod ní a na ní <see cref="HuntStalkMode"/>.
    /// Rozhodnuto Janem 13. 12. 2026 na 50 m, nad dohledem referenčního jelena.
    /// </summary>
    public double StalkSneakDistanceM { get; }
    /// <summary>Dosah výpadu v metrech (OPEN.12); pracovní hodnota 10 m.</summary>
    public double LungeRangeM { get; }
    /// <summary>Dosah úlovku v metrech (OPEN.12); pracovní hodnota 2 m.</summary>
    public double CatchRangeM { get; }
    /// <summary>
    /// Práh rychlosti kořisti v m/s, nad kterým se kořist čte jako utíkající;
    /// pracovní hodnota 2,0 m/s, nad chůzí jelena a pod jeho poklusem (O4-03).
    /// </summary>
    public double PreyFleeSpeedThresholdMS { get; }
    /// <summary>Režim pohybu přiblížení nad hranicí pásem; rozhodnuto Walk, omezí se povolenými režimy.</summary>
    public MovementMode HuntApproachMode { get; }
    /// <summary>Režim pohybu plížení pod hranicí pásem; pracovní hodnota Sneak, omezí se povolenými režimy.</summary>
    public MovementMode HuntStalkMode { get; }
    /// <summary>Režim pohybu výpadu a stíhání; pracovní hodnota Sprint, omezí se povolenými režimy.</summary>
    public MovementMode HuntChaseMode { get; }

    /// <summary>Vytvoří konfiguraci; hodnoty mimo rozsah, duplicitní a neznámé činnosti odmítne výjimkou.</summary>
    /// <param name="executedActivities">Činnosti katalogu, které modul provádí.</param>
    /// <param name="arrivalToleranceM">Tolerance dorazení v metrech, rozsah 0 až 10.</param>
    /// <param name="fleeSafeDistanceM">Bezpečná vzdálenost útěku v metrech, &gt; 0.</param>
    /// <param name="eatEffectPointsPerGameHour">Účinek Eat v bodech za herní hodinu; &gt; 0, když se provádí Eat.</param>
    /// <param name="drinkEffectPointsPerGameHour">Účinek Drink v bodech za herní hodinu; &gt; 0, když se provádí Drink.</param>
    /// <param name="feedEffectPointsPerGameHour">Účinek Feed v bodech za herní hodinu; &gt; 0, když se provádí Feed.</param>
    /// <param name="restCompleteStage">Stupeň únavy ukončení Restu; nejhorší přípustný je Exhausted.</param>
    /// <param name="feedingActivityLevel">Úroveň aktivity při krmení a pití, 0 až 1.</param>
    /// <param name="movingActivityLevel">Úroveň aktivity při pohybu, 0 až 1.</param>
    /// <param name="travelMode">Režim pohybu při přesunu.</param>
    /// <param name="escapeMode">Režim pohybu při útěku.</param>
    /// <param name="huntPauseTicks">Pauza lovu po vzdání honu v ticích, &gt; 0.</param>
    /// <param name="huntMaxChaseTicks">Strop výpadu a stíhání v ticích, rozsah 1 200 až 3 000.</param>
    /// <param name="searchLimitTicks">Limit hledání kořisti v ticích, &gt; 0.</param>
    /// <param name="stalkMaxTicks">Strop plížení v pásmu Sneak v ticích, &gt; 0.</param>
    /// <param name="huntApproachMaxTicks">Strop celého přiblížení od začátku záměru v ticích, &gt; 0
    /// a nejméně <paramref name="stalkMaxTicks"/>: strop plížení se měří od pozdějšího
    /// vstupu do pásma Sneak, kratší strop přiblížení by ho tiše vyřadil.</param>
    /// <param name="stalkSneakDistanceM">Hranice pásem přiblížení v metrech, konečná a nejméně dosah výpadu.</param>
    /// <param name="lungeRangeM">Dosah výpadu v metrech; platí 0 &lt; dosah úlovku ≤ dosah výpadu ≤ 10.</param>
    /// <param name="catchRangeM">Dosah úlovku v metrech, &gt; 0.</param>
    /// <param name="preyFleeSpeedThresholdMS">Práh rychlosti utíkající kořisti v m/s, konečný a ≥ 0.</param>
    /// <param name="huntApproachMode">Režim pohybu přiblížení nad hranicí pásem.</param>
    /// <param name="huntStalkMode">Režim pohybu plížení pod hranicí pásem.</param>
    /// <param name="huntChaseMode">Režim pohybu výpadu a stíhání.</param>
    public ActivitiesConfiguration(
        IReadOnlyList<string> executedActivities,
        double arrivalToleranceM = 1.0,
        double fleeSafeDistanceM = 30.0,
        double eatEffectPointsPerGameHour = 0,
        double drinkEffectPointsPerGameHour = 0,
        double feedEffectPointsPerGameHour = 0,
        FatigueStage restCompleteStage = FatigueStage.Tired,
        double feedingActivityLevel = 0.3,
        double movingActivityLevel = 1.0,
        MovementMode travelMode = MovementMode.Walk,
        MovementMode escapeMode = MovementMode.Run,
        long huntPauseTicks = 3000,
        long huntMaxChaseTicks = 1800,
        long searchLimitTicks = 300,
        long stalkMaxTicks = 1200,
        long huntApproachMaxTicks = 3600,
        double stalkSneakDistanceM = 50,
        double lungeRangeM = 10,
        double catchRangeM = 2,
        double preyFleeSpeedThresholdMS = 2.0,
        MovementMode huntApproachMode = MovementMode.Walk,
        MovementMode huntStalkMode = MovementMode.Sneak,
        MovementMode huntChaseMode = MovementMode.Sprint)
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
        FeedEffectPointsPerGameHour = ValidateEffectRate(feedEffectPointsPerGameHour,
            nameof(feedEffectPointsPerGameHour), ActivityIds.Feed);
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

        // Parametry lovu se validují vždy, ne jen když se Hunt provádí: výchozí
        // hodnoty jsou platné vždy a podmíněná validace by skryla chybnou
        // konfiguraci (plán řezu 4 sekce 4.4).
        if (huntPauseTicks <= 0)
            throw new ArgumentOutOfRangeException(nameof(huntPauseTicks), huntPauseTicks,
                "Pauza lovu musí být kladný počet tiků.");
        HuntPauseTicks = huntPauseTicks;
        if (huntMaxChaseTicks is < 1200 or > 3000)
            throw new ArgumentOutOfRangeException(nameof(huntMaxChaseTicks), huntMaxChaseTicks,
                "Strop stíhání má rozhodnutý rozsah 1200 až 3000 tiků (2 až 5 minut).");
        HuntMaxChaseTicks = huntMaxChaseTicks;
        if (searchLimitTicks <= 0)
            throw new ArgumentOutOfRangeException(nameof(searchLimitTicks), searchLimitTicks,
                "Limit hledání musí být kladný počet tiků.");
        SearchLimitTicks = searchLimitTicks;
        if (stalkMaxTicks <= 0)
            throw new ArgumentOutOfRangeException(nameof(stalkMaxTicks), stalkMaxTicks,
                "Strop plížení musí být kladný počet tiků.");
        StalkMaxTicks = stalkMaxTicks;
        if (huntApproachMaxTicks <= 0)
            throw new ArgumentOutOfRangeException(nameof(huntApproachMaxTicks), huntApproachMaxTicks,
                "Strop celého přiblížení musí být kladný počet tiků.");
        if (huntApproachMaxTicks < stalkMaxTicks)
            throw new ArgumentOutOfRangeException(nameof(huntApproachMaxTicks), huntApproachMaxTicks,
                "Strop celého přiblížení nesmí být kratší než strop plížení, jinak by strop plížení nikdy nezasáhl.");
        HuntApproachMaxTicks = huntApproachMaxTicks;
        if (!double.IsFinite(catchRangeM) || catchRangeM <= 0)
            throw new ArgumentOutOfRangeException(nameof(catchRangeM), catchRangeM,
                "Dosah úlovku musí být konečné číslo > 0.");
        CatchRangeM = catchRangeM;
        if (!double.IsFinite(lungeRangeM) || lungeRangeM < catchRangeM || lungeRangeM > 10)
            throw new ArgumentOutOfRangeException(nameof(lungeRangeM), lungeRangeM,
                "Dosah výpadu musí splňovat dosah úlovku ≤ dosah výpadu ≤ 10 m (OPEN.12).");
        LungeRangeM = lungeRangeM;
        if (!double.IsFinite(stalkSneakDistanceM) || stalkSneakDistanceM < lungeRangeM)
            throw new ArgumentOutOfRangeException(nameof(stalkSneakDistanceM), stalkSneakDistanceM,
                "Hranice pásem přiblížení musí být konečná a nejméně dosah výpadu.");
        StalkSneakDistanceM = stalkSneakDistanceM;
        if (!double.IsFinite(preyFleeSpeedThresholdMS) || preyFleeSpeedThresholdMS < 0)
            throw new ArgumentOutOfRangeException(nameof(preyFleeSpeedThresholdMS), preyFleeSpeedThresholdMS,
                "Práh rychlosti utíkající kořisti musí být konečné číslo ≥ 0.");
        PreyFleeSpeedThresholdMS = preyFleeSpeedThresholdMS;
        HuntApproachMode = ValidateMode(huntApproachMode, nameof(huntApproachMode));
        HuntStalkMode = ValidateMode(huntStalkMode, nameof(huntStalkMode));
        HuntChaseMode = ValidateMode(huntChaseMode, nameof(huntChaseMode));
    }

    static MovementMode ValidateMode(MovementMode mode, string name)
    {
        if (!Enum.IsDefined(mode))
            throw new ArgumentOutOfRangeException(name, mode, "Neznámý režim pohybu.");
        return mode;
    }

    double ValidateEffectRate(double value, string name, string activityId)
    {
        if (!double.IsFinite(value) || value < 0)
            throw new ArgumentOutOfRangeException(name, value,
                "Rychlost účinku musí být konečné číslo ≥ 0 bodů za herní hodinu.");
        if (value == 0 && Executes(activityId)
            && activityId is not ActivityIds.Eat and not ActivityIds.Feed)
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
