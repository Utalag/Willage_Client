namespace Willage.Organism.Activities;

/// <summary>
/// Definice provádění činností druhu (<c>cinnosti.definice</c>). Docs M06 popisují u modulu <c>cinnosti</c> jen pravidla
/// útěku a honu, ne tvar definice; všechna pole jsou PRACOVNÍ HODNOTA – nerozhodnuto Janem.
/// </summary>
public sealed class SpeciesActivities
{
    /// <summary>Bezpečná vzdálenost útěku (m). Musí být menší než poloměr vnímání. PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public double FleeSafeDistanceM { get; }
    /// <summary>Tolerance příchodu k cíli (m). PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public double ArrivalToleranceM { get; }
    /// <summary>Vzdálenost dostižení kořisti (m). PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public double CatchDistanceM { get; }
    /// <summary>Poloměr vzdání honu (m). PRACOVNÍ HODNOTA – nerozhodnuto Janem (docs: čeká na návrh a potvrzení).</summary>
    public double HuntGiveUpRadiusM { get; }
    /// <summary>Maximální doba honu (tiky). PRACOVNÍ HODNOTA – nerozhodnuto Janem.</summary>
    public int HuntGiveUpTicks { get; }
    /// <summary>Pauza po neúspěchu honu (tiky). PRACOVNÍ HODNOTA – nerozhodnuto Janem (jádro simulace: vlk 600 herních s).</summary>
    public int HuntPauseTicks { get; }

    /// <summary>Vytvoří a ověří definici provádění činností.</summary>
    public SpeciesActivities(
        double fleeSafeDistanceM,
        double arrivalToleranceM,
        double catchDistanceM,
        double huntGiveUpRadiusM,
        int huntGiveUpTicks,
        int huntPauseTicks)
    {
        if (!double.IsFinite(fleeSafeDistanceM) || fleeSafeDistanceM <= 0)
            throw new ArgumentOutOfRangeException(nameof(fleeSafeDistanceM), fleeSafeDistanceM, "Bezpečná vzdálenost musí být konečné číslo > 0.");
        if (!double.IsFinite(arrivalToleranceM) || arrivalToleranceM < 0)
            throw new ArgumentOutOfRangeException(nameof(arrivalToleranceM), arrivalToleranceM, "Tolerance příchodu musí být konečné číslo ≥ 0.");
        if (!double.IsFinite(catchDistanceM) || catchDistanceM < 0)
            throw new ArgumentOutOfRangeException(nameof(catchDistanceM), catchDistanceM, "Vzdálenost dostižení musí být konečné číslo ≥ 0.");
        if (!double.IsFinite(huntGiveUpRadiusM) || huntGiveUpRadiusM <= 0)
            throw new ArgumentOutOfRangeException(nameof(huntGiveUpRadiusM), huntGiveUpRadiusM, "Poloměr vzdání honu musí být konečné číslo > 0.");
        if (huntGiveUpTicks < 1) throw new ArgumentOutOfRangeException(nameof(huntGiveUpTicks), huntGiveUpTicks, "Doba honu musí být alespoň 1 tik.");
        if (huntPauseTicks < 0) throw new ArgumentOutOfRangeException(nameof(huntPauseTicks), huntPauseTicks, "Pauza po neúspěchu musí být ≥ 0.");
        FleeSafeDistanceM = fleeSafeDistanceM;
        ArrivalToleranceM = arrivalToleranceM;
        CatchDistanceM = catchDistanceM;
        HuntGiveUpRadiusM = huntGiveUpRadiusM;
        HuntGiveUpTicks = huntGiveUpTicks;
        HuntPauseTicks = huntPauseTicks;
    }
}
