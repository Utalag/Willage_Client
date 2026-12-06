namespace Willage.Organism.Perception;

/// <summary>Efektivní vstupy jedince (dopočtené, neukládají se).</summary>
/// <param name="VisionRangeM">Dosah zraku (m).</param>
/// <param name="VisionAngleDeg">Úhel výseče zraku (°).</param>
/// <param name="HearingInputRadiusM">Dosah sluchu (m).</param>
/// <param name="SmellInputRadiusM">Dosah čichu (m).</param>
public readonly record struct PerceptionInputs(double VisionRangeM, double VisionAngleDeg, double HearingInputRadiusM, double SmellInputRadiusM);