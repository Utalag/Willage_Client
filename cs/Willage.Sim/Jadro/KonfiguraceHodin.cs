namespace Willage.Sim.Jadro;

/// <summary>
/// Nastavení simulačních hodin. Výchozí: pevný tik 10 Hz a herní den 24 minut reálného času
/// (1 reálná minuta = 1 herní hodina, tedy 60 herních sekund na reálnou). Frekvence i poměr jsou nastavitelné.
/// </summary>
public sealed record KonfiguraceHodin
{
    public const double VychoziFrekvenceHz = 10.0;
    public const double VychoziDelkaDneMinut = 24.0;
    /// <summary>Herní den má 24 herních hodin = 86 400 herních sekund.</summary>
    public const double HerniSekundDne = 86_400.0;

    /// <summary>Počet tiků za reálnou sekundu.</summary>
    public double FrekvenceHz { get; init; } = VychoziFrekvenceHz;

    /// <summary>Herní sekundy na reálnou sekundu (60 = den za 24 minut).</summary>
    public double PomerDne { get; init; } = PomerZDelkyDneVMinutach(VychoziDelkaDneMinut);

    /// <summary>Herní čas na začátku v sekundách od půlnoci dne 0 (výchozí 0).</summary>
    public double PocatecniHerniSekundy { get; init; }

    /// <summary>Poměr dne pro den dlouhý <paramref name="minut"/> reálných minut (24 → 60).</summary>
    public static double PomerZDelkyDneVMinutach(double minut)
    {
        if (!(minut > 0) || double.IsInfinity(minut)) throw new ArgumentOutOfRangeException(nameof(minut), minut, "délka dne musí být kladné konečné číslo");
        return HerniSekundDne / (minut * 60.0);
    }

    /// <summary>Konfigurace pro den dlouhý <paramref name="minut"/> reálných minut při dané frekvenci.</summary>
    public static KonfiguraceHodin ZDelkyDneVMinutach(double minut, double frekvenceHz = VychoziFrekvenceHz) =>
        new() { FrekvenceHz = frekvenceHz, PomerDne = PomerZDelkyDneVMinutach(minut) };

    /// <summary>Vyhodí výjimku, pokud hodnoty nejsou kladné konečné (a počáteční čas konečný a nezáporný).</summary>
    public void Over()
    {
        OverKladne(FrekvenceHz, nameof(FrekvenceHz));
        OverKladne(PomerDne, nameof(PomerDne));
        if (!double.IsFinite(PocatecniHerniSekundy) || PocatecniHerniSekundy < 0)
            throw new ArgumentOutOfRangeException(nameof(PocatecniHerniSekundy), PocatecniHerniSekundy, "počáteční čas musí být konečný a nezáporný");
    }

    internal static void OverKladne(double hodnota, string jmeno)
    {
        if (!(hodnota > 0) || double.IsInfinity(hodnota)) throw new ArgumentOutOfRangeException(jmeno, hodnota, "hodnota musí být kladné konečné číslo");
    }
}
