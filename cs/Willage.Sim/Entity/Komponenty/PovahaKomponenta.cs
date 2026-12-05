using System.Collections.ObjectModel;

namespace Willage.Sim.Entity.Komponenty;

/// <summary>
/// Modul <c>povaha_rysy</c>: temperament (text / enum z dokumentace, např. „plašší“) a rysy na stupnici 0–100.
/// Seznam rysů je otevřený (podle <c>ZivaBytost_PARAMETRY</c>), proto slovník. Vytvářet přes <see cref="Vytvor"/>.
/// </summary>
public readonly record struct PovahaKomponenta(string Povaha, IReadOnlyDictionary<string, float> Rysy) : IKomponenta
{
    public const float Min = 0f;
    public const float Max = 100f;

    /// <summary>Rysy se ořežou na 0–100; NaN → <see cref="ArgumentOutOfRangeException"/>, prázdná povaha nebo název rysu → <see cref="ArgumentException"/>.</summary>
    public static PovahaKomponenta Vytvor(string povaha, IEnumerable<KeyValuePair<string, float>>? rysy = null)
    {
        if (string.IsNullOrWhiteSpace(povaha)) throw new ArgumentException("povaha nesmí být prázdná", nameof(povaha));
        var d = new Dictionary<string, float>(StringComparer.Ordinal);
        if (rysy is not null)
            foreach (var (nazev, hodnota) in rysy)
            {
                if (string.IsNullOrWhiteSpace(nazev)) throw new ArgumentException("název rysu nesmí být prázdný", nameof(rysy));
                if (float.IsNaN(hodnota)) throw new ArgumentOutOfRangeException(nameof(rysy), $"rys {nazev} je NaN");
                d[nazev] = Math.Clamp(hodnota, Min, Max);
            }
        return new PovahaKomponenta(povaha, new ReadOnlyDictionary<string, float>(d));
    }

    /// <summary>Stupeň rysu, nebo <c>null</c>, pokud rys není zadán.</summary>
    public float? Rys(string nazev) => Rysy is not null && Rysy.TryGetValue(nazev, out var h) ? h : null;
}
