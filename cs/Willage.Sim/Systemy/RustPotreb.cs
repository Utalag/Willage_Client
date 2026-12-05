namespace Willage.Sim.Systemy;

/// <summary>Sazby růstu potřeb v bodech stupnice 0–100 za <b>herní hodinu</b>. Žádné výchozí hodnoty druhů; zadávají je profily a testy.</summary>
public readonly record struct RustPotreb(float Hlad, float Zizen, float Unava, float Stres);
