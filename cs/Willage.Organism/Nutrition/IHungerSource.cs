namespace Willage.Organism.Nutrition;

/// <summary>Vnitřní zdroj signálu hladu pro modul <c>potreby</c> (vazba bez cyklu konstruktorů).</summary>
internal interface IHungerSource
{
    /// <summary>Hlad v bodě tiku po líném dopočtu trávení.</summary>
    double HungerAt(long tick);
    /// <summary>Přidá body žaludku (stejná cesta jako šev SatisfyNeed pro Eat).</summary>
    void IngestStomachPoints(long tick, double points);
    /// <summary>Dopočte trávení až k tik<paramref name="tick"/>.</summary>
    void AdvanceDigestionTo(long tick);
}