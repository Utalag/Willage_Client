using Willage.Sim.Systemy;

namespace Willage.Sim.Jadro;

/// <summary>
/// Svět simulace: hodiny, systémy a měřič času tiku. V kroku sim-hodiny žádné entity ani chování. Jedna instance = jedna scéna.
/// Není vláknově bezpečný (volající řadí tiky za sebe, jako u fasády generátoru).
/// </summary>
public sealed class SvetSimulace
{
    readonly List<ISystem> _systemy = new();

    public SvetSimulace() : this(new KonfiguraceHodin(), new MericiCasuTiku()) { }

    public SvetSimulace(KonfiguraceHodin konfigurace, MericiCasuTiku? merici = null)
    {
        Hodiny = new Hodiny(konfigurace);
        Merici = merici ?? new MericiCasuTiku();
    }

    public Hodiny Hodiny { get; }
    public MericiCasuTiku Merici { get; }
    public IReadOnlyList<ISystem> Systemy => _systemy;

    /// <summary>Zaregistruje systém na konec pořadí (volá se jednou za tik).</summary>
    public void Pridej(ISystem system)
    {
        ArgumentNullException.ThrowIfNull(system);
        _systemy.Add(system);
    }

    /// <summary>Jeden tik: posune hodiny, zavolá systémy v pořadí registrace a změří celkový čas.</summary>
    public Tick Tik()
    {
        long z = MericiCasuTiku.Zacni();
        var tick = Hodiny.Dalsi();
        for (int i = 0; i < _systemy.Count; i++) _systemy[i].Tik(this, tick);
        Merici.Skonci(z);
        return tick;
    }
}
