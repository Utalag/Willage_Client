namespace Willage.Koncepty.Hra;

/// <summary>Jedna rostlina jako data (oddělená od zobrazení).</summary>
public readonly record struct Rostlina(
    DruhVegetace Druh,
    float X,
    float Y,
    float Z,
    float Meritko,
    float YawRad,
    FazeRustu Faze)
{
    /// <summary>Poloměr kmene / kolize ve vodorovné rovině (metry), už po měřítku.</summary>
    public float PolomerKmeneM => Druh switch
    {
        DruhVegetace.Listnac => 0.35f * Meritko,
        DruhVegetace.Jehlicnan => 0.28f * Meritko,
        DruhVegetace.Ker => 0.45f * Meritko,
        DruhVegetace.Kvetiny => 0.12f * Meritko,
        _ => 0.2f * Meritko,
    };
}
