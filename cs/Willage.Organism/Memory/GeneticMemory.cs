namespace Willage.Organism.Memory;

/// <summary>
/// Genetika paměti (<c>pamet.genetika</c>). Docs M08: „Zatím prázdný slot (vzorec dědičnosti je odložen).
/// Navržená korekce, čeká na potvrzení: korekce kapacity.“
/// </summary>
public sealed class GeneticMemory
{
    /// <summary>
    /// Korekce kapacity (záznamy navíc / méně) oproti druhu.
    /// PRACOVNÍ HODNOTA – nerozhodnuto Janem: docs M08 uvádějí korekci kapacity jako návrh čekající na potvrzení.
    /// </summary>
    public int CapacityBonus { get; }

    /// <summary>Prázdný slot genetiky (bez korekce).</summary>
    public static GeneticMemory Empty { get; } = new(0);

    /// <summary>Vytvoří genetiku paměti.</summary>
    /// <param name="capacityBonus">Korekce kapacity v záznamech (0 = bez korekce).</param>
    public GeneticMemory(int capacityBonus = 0) => CapacityBonus = capacityBonus;
}
