namespace Willage.Organism.Decision;

/// <summary>Ohodnocený kandidát na akci.</summary>
/// <param name="ActivityId">Id činnosti.</param>
/// <param name="Target">Cíl akce.</param>
/// <param name="Score">Priorita (užitek) kandidáta.</param>
/// <param name="NeedStrength">Síla potřeby (lineární 0–1) vstupující do priority.</param>
/// <param name="Value">Hodnota cíle včetně váhy instinktu a síly vnímané hrozby.</param>
/// <param name="DistanceFactor">Hyperbolický faktor vzdálenosti <c>1 / (1 + d / d½)</c>.</param>
/// <param name="IsThreatResponse">Jde o reakci na vnímanou hrozbu?</param>
public readonly record struct ActionCandidate(
    string ActivityId,
    ActivityTarget Target,
    double Score,
    double NeedStrength,
    double Value,
    double DistanceFactor,
    bool IsThreatResponse);
