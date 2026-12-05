using Willage.Sim.Entity;
using Willage.Sim.Profily;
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
        double velikostBunkyM = MrizkaEntit.VychoziVelikostM, KatalogProfilu? profily = null)
    {
        Hodiny = new Hodiny(konfigurace);
        Merici = merici ?? new MericiCasuTiku();
        Teren = teren ?? new JednoduchyTeren();
        Mrizka = new MrizkaEntit(velikostBunkyM);
        Profily = profily ?? KatalogProfilu.Prazdny;
    }

    public Hodiny Hodiny { get; }
    public MericiCasuTiku Merici { get; }
    public ITerenniPovrch Teren { get; }
    public MrizkaEntit Mrizka { get; }
    public KatalogProfilu Profily { get; }
    public RegistrEntit Entity { get; } = new();
    public SberniceUdalosti Udalosti { get; } = new();
    public IReadOnlyList<ISystem> Systemy => _systemy;

    /// <summary>Zaregistruje systém na konec pořadí (volá se jednou za tik).</summary>
    public void Pridej(ISystem system)
    {
        ArgumentNullException.ThrowIfNull(system);
        _systemy.Add(system);
        system.Priprav(this);
    }

    /// <summary>
    /// Jednorázové předehřátí výškové cache při načtení scény (rozhodnuto t1269u: ne rozkládat přes tiky).
    /// Načte uzly pokrývající obdélník. Když <see cref="Teren"/> není <see cref="CacheTerenu"/>, nedělá nic a vrátí 0.
    /// </summary>
    /// <returns>Počet nově načtených uzlů.</returns>
    public int PredehrejTeren(double x0, double z0, double x1, double z1) =>
        Teren is CacheTerenu cache ? cache.Predehrej(x0, z0, x1, z1) : 0;

    /// <summary>
    /// Předehřeje cache kolem všech entit s polohou: obdélník všech poloh zvětšený o <paramref name="okrajM"/>
    /// (typicky největší dosah hledání entit). Prázdný svět vrátí 0.
    /// </summary>
    /// <returns>Počet nově načtených uzlů.</returns>
    public int PredehrejTerenKolemEntit(double okrajM)
    {
        if (!(okrajM >= 0) || double.IsInfinity(okrajM)) throw new ArgumentOutOfRangeException(nameof(okrajM), "Okraj musí být konečný a nezáporný.");
        var data = Entity.Sklad<PolohaKomponenta>().Data;
        if (data.Length == 0) return 0;
        double minX = data[0].X, maxX = minX, minZ = data[0].Z, maxZ = minZ;
        for (int i = 1; i < data.Length; i++)
        {
            ref readonly var p = ref data[i];
            if (p.X < minX) minX = p.X;
            if (p.X > maxX) maxX = p.X;
            if (p.Z < minZ) minZ = p.Z;
            if (p.Z > maxZ) maxZ = p.Z;
        }
        return PredehrejTeren(minX - okrajM, minZ - okrajM, maxX + okrajM, maxZ + okrajM);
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
