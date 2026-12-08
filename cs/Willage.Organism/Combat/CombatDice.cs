namespace Willage.Organism.Combat;

/// <summary>
/// Deterministická šestistěnná kostka: hod vychází ze semene a čísla proudu (hash), ne z <c>System.Random</c>,
/// aby byl boj opakovatelný jako zbytek simulace (pevný tik 10 Hz, deterministický běh).
/// </summary>
public static class CombatDice
{
    /// <summary>Hodí k6: vrátí 1 až 6.</summary>
    /// <param name="seed">Semeno hodu (např. tik a id entity).</param>
    /// <param name="stream">Číslo proudu, aby z téhož semene šlo hodit víc různých hodů (útok, obrana, iniciativa).</param>
    public static int D6(long seed, int stream = 0)
    {
        var z = unchecked((ulong)seed * 0x9E3779B97F4A7C15UL + (ulong)(uint)stream * 0xD1B54A32D192ED03UL + 0x2545F4914F6CDD1DUL);
        z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
        z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
        z ^= z >> 31;
        return (int)(z % 6) + 1;
    }
}
