using Willage.Sim.Entity;
using Willage.Sim.Prostor;
using Willage.Sim.Systemy;
using Willage.Sim.Udalosti;

namespace Willage.Sim.Jadro;

/// <summary>
/// Svět simulace: hodiny, registr entit, sběrnice událostí, systémy a měřič času tiku. Jedna instance = jedna scéna.
/// Není vláknově bezpečný (volající řadí tiky za sebe, jako u fasády generátoru).
/// </summary>
public sealed class SvetSimulace
{
    readonly List<ISystem> _systemy = new();

    public SvetSimulace() : this(new KonfiguraceHodin()) { }

    public SvetSimulace(KonfiguraceHodin konfigurace, MericiCasuTiku? merici = null, ITerenniPovrch? teren = null,
        double velikostBunkyM = MrizkaEntit.VychoziVelikostM)
    {
        Hodiny = new Hodiny(konfigurace);
        Merici = merici ?? new MericiCasuTiku();
        Teren = teren ?? new JednoduchyTeren();
        Mrizka = new MrizkaEntit(velikostBunkyM);
    }

    public Hodiny Hodiny { get; }
    public MericiCasuTiku Merici { get; }
    public ITerenniPovrch Teren { get; }
    public MrizkaEntit Mrizka { get; }
    public RegistrEntit Entity { get; } = new();
    public SberniceUdalosti Udalosti { get; } = new();
    public IReadOnlyList<ISystem> Systemy => _systemy;

    /// <summary>Zaregistruje systém na konec pořadí (volá se jednou za tik).</summary>
    public void Pridej(ISystem system)
    {
        ArgumentNullException.ThrowIfNull(system);
        _systemy.Add(system);
    }

    /// <summary>Jeden tik: posune sběrnici událostí a hodiny, zavolá systémy v pořadí registrace a změří celkový čas.</summary>
    public Tick Tik()
    {
        long z = MericiCasuTiku.Zacni();
        Udalosti.Posun();
        var tick = Hodiny.Dalsi();
        for (int i = 0; i < _systemy.Count; i++) _systemy[i].Tik(this, tick);
        Merici.Skonci(z);
        return tick;
    }
}
