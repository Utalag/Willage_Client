namespace Willage.Sim.Jadro;

/// <summary>
/// Simulační hodiny. Čas se počítá po tikách (ne z hodin stroje), takže je deterministický. Herní krok jednoho tiku je
/// <c>PomerDne / FrekvenceHz</c> herních sekund. Herní čas = základ + tiky od poslední změny poměru × krok, proto nenarůstá
/// chyba sčítání a změna poměru za běhu nikdy nepřepíše už započtený čas.
/// </summary>
public sealed class Hodiny
{
    double _pomer;
    double _zakladSekundy;
    long _tikuOdZmeny;

    public Hodiny() : this(new KonfiguraceHodin()) { }

    public Hodiny(KonfiguraceHodin konfigurace)
    {
        ArgumentNullException.ThrowIfNull(konfigurace);
        konfigurace.Over();
        FrekvenceHz = konfigurace.FrekvenceHz;
        _pomer = konfigurace.PomerDne;
        _zakladSekundy = konfigurace.PocatecniHerniSekundy;
    }

    /// <summary>Tiků za reálnou sekundu (pevná po vytvoření).</summary>
    public double FrekvenceHz { get; }

    /// <summary>Nominální reálná délka tiku v sekundách.</summary>
    public double RealnyKrok => 1.0 / FrekvenceHz;

    /// <summary>Herní sekundy na reálnou sekundu. Změna platí od příštího tiku.</summary>
    public double PomerDne
    {
        get => _pomer;
        set
        {
            KonfiguraceHodin.OverKladne(value, nameof(PomerDne));
            if (value == _pomer) return;
            _zakladSekundy = HerniSekundy;   // zmrazí dosavadní čas, ať se nezmění zpětně
            _tikuOdZmeny = 0;
            _pomer = value;
        }
    }

    /// <summary>O kolik herních sekund posune jeden tik při dnešním poměru.</summary>
    public double HerniKrok => _pomer / FrekvenceHz;

    /// <summary>Počet provedených tiků.</summary>
    public long Poradi { get; private set; }

    /// <summary>Herní čas v sekundách od půlnoci dne 0.</summary>
    public double HerniSekundy => _zakladSekundy + _tikuOdZmeny * HerniKrok;

    /// <summary>Číslo herního dne (od 0).</summary>
    public long HerniDen => (long)Math.Floor(HerniSekundy / KonfiguraceHodin.HerniSekundDne);

    /// <summary>Hodina dne v rozsahu [0, 24).</summary>
    public double HerniHodina => HerniSekundy % KonfiguraceHodin.HerniSekundDne / 3600.0;

    /// <summary>Posune hodiny o jeden tik a vrátí jeho hodnotu.</summary>
    public Tick Dalsi()
    {
        Poradi++;
        _tikuOdZmeny++;
        return new Tick(Poradi, HerniSekundy, HerniKrok, RealnyKrok);
    }
}
