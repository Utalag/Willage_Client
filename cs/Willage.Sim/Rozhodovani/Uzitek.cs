namespace Willage.Sim.Rozhodovani;

/// <summary>Pomocné výpočty užitku pro rozhodování (vzorce lze vyměnit na jednom místě).</summary>
public static class Uzitek
{
    /// <summary>Potřeba 0–100 → síla 0–1.</summary>
    public static double SilaPotreby(float potreba) => Math.Clamp(potreba / 100.0, 0, 1);

    /// <summary>Faktor vzdálenosti: 1 u nuly, 0,5 na poloviční vzdálenosti.</summary>
    public static double FaktorVzdalenosti(double vzdalenostM, double polovicniM) =>
        1.0 / (1.0 + vzdalenostM / polovicniM);
}