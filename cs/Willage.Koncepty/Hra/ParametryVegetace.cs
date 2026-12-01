namespace Willage.Koncepty.Hra;

/// <summary>Hustoty a rozestupy pro rozmístění. Čísla jsou na celou plochu, ne na buňku.</summary>
public sealed class ParametryVegetace
{
    public int Seed { get; init; } = 1;

    /// <summary>Okraj, kam se rostliny nedávají (metry od hrany plochy).</summary>
    public float OkrajM { get; init; } = 4f;

    public float MinVzdalenostStromM { get; init; } = 6.5f;
    public float MinVzdalenostKerM { get; init; } = 2.4f;
    public float MinVzdalenostKvetM { get; init; } = 1.1f;

    public int ShlukuListnac { get; init; } = 8;
    public int ShlukuJehlicnan { get; init; } = 6;
    public float PolomerShlukuM { get; init; } = 16f;
    public int StromuVeShlukuOd { get; init; } = 6;
    public int StromuVeShlukuDo { get; init; } = 12;
    public int SoliteruListnac { get; init; } = 10;
    public int SoliteruJehlicnan { get; init; } = 8;

    public int Keru { get; init; } = 280;
    public int Kvetin { get; init; } = 520;
    public int SklukuKvetin { get; init; } = 18;
    public float PolomerKvetinovehoSklukuM { get; init; } = 8f;
}
