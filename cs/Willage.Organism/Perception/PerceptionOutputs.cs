namespace Willage.Organism.Perception;

/// <summary>Efektivní výstupy jedince (dopočtené, neukládají se).</summary>
/// <param name="SoundRadiusM">Efektivní rádius zvuku (m).</param>
/// <param name="Visibility">Efektivní viditelnost (násobek základu).</param>
/// <param name="SmellRadiusM">Efektivní rádius pachu (m).</param>
public readonly record struct PerceptionOutputs(double SoundRadiusM, double Visibility, double SmellRadiusM);