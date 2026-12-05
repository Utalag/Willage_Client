namespace Willage.Sim.Prostor;

/// <summary>
/// Porovnávač klíčů buněk a uzlů zabalených do <c>long</c> (<c>ix</c> nahoře, <c>iz</c> dole). Výchozí <c>long.GetHashCode</c> dává
/// <c>ix ^ iz</c>, takže sousední uzly se hromadně srážejí a slovník zpomalí o řády; tady se klíč promíchá násobením.
/// </summary>
internal sealed class PorovnavacKlicu : IEqualityComparer<long>
{
    public static readonly PorovnavacKlicu Instance = new();

    public bool Equals(long a, long b) => a == b;

    public int GetHashCode(long klic) => (int)(((ulong)klic * 0x9E3779B97F4A7C15UL) >> 32);

    /// <summary>Zabalí index uzlu nebo buňky do jednoho klíče.</summary>
    public static long Klic(int ix, int iz) => ((long)ix << 32) | (uint)iz;
}
