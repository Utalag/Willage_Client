namespace Willage.Sim.Entity;

/// <summary>Stabilní identifikátor entity. Platná id začínají od 1 a po zrušení entity se nepoužijí znovu; <c>default</c> = <see cref="Zadna"/>.</summary>
public readonly record struct EntitaId(int Hodnota)
{
    public static readonly EntitaId Zadna;
    public bool JePlatne => Hodnota > 0;
    public override string ToString() => "E" + Hodnota;
}
