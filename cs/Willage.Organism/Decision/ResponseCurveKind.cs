namespace Willage.Organism.Decision;

/// <summary>Druh křivky odezvy pro sílu potřeby při sestavování kandidátů M06 (řez 5).</summary>
public enum ResponseCurveKind
{
    /// <summary>Lineární identita: výstup rovná vstupu v rozsahu 0 až 1.</summary>
    Linear,
    /// <summary>Mocninná křivka s parametrem <see cref="ResponseCurve.Exponent"/>.</summary>
    Power,
    /// <summary>Logistická křivka s parametrem střed a strmost.</summary>
    Logistic,
}