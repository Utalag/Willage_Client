namespace Willage.Sim.Jadro;

/// <summary>
/// Převod uplynulého reálného času na počet tiků pevného kroku. Hostitel (konzole, později Godot fasáda) po každém snímku zavolá
/// <see cref="Pridej"/> a provede tolik tiků, kolik vrátí. Zbytek času se přenáší. Horní limit tiků na volání zahodí zpoždění,
/// aby po dlouhém zaseknutí nevznikla spirála dohánění. Jádro samo nespí a nečte hodiny stroje.
/// </summary>
public sealed class AkumulatorTiku
{
    const double Tolerance = 1e-9;   // proti chybě zaokrouhlení double (0,25 − 0,2 + 0,05 má dát přesně jeden tik)

    readonly double _krok;
    double _zbytek;

    public AkumulatorTiku(double frekvenceHz, int maxTikuNaVolani = 5)
    {
        KonfiguraceHodin.OverKladne(frekvenceHz, nameof(frekvenceHz));
        if (maxTikuNaVolani < 1) throw new ArgumentOutOfRangeException(nameof(maxTikuNaVolani), maxTikuNaVolani, "alespoň 1 tik na volání");
        _krok = 1.0 / frekvenceHz;
        MaxTikuNaVolani = maxTikuNaVolani;
    }

    public int MaxTikuNaVolani { get; }

    /// <summary>Počet tiků do dalšího volání bez zbytku (sekundy).</summary>
    public double ZbyvaDoTiku => Math.Max(0, _krok - _zbytek);

    /// <summary>Přidá uplynulý reálný čas (sekundy, nezáporný) a vrátí počet tiků k provedení.</summary>
    public int Pridej(double realneSekundy)
    {
        if (!double.IsFinite(realneSekundy) || realneSekundy < 0) throw new ArgumentOutOfRangeException(nameof(realneSekundy), realneSekundy, "čas musí být konečný a nezáporný");
        _zbytek += realneSekundy;
        int n = 0;
        while (_zbytek + Tolerance >= _krok)
        {
            _zbytek -= _krok;
            if (_zbytek < 0) _zbytek = 0;
            if (++n >= MaxTikuNaVolani) { _zbytek = 0; break; }   // zahodí zpoždění nad limit
        }
        return n;
    }

    public void Vynuluj() => _zbytek = 0;
}
