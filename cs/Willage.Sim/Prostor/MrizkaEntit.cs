using Willage.Sim.Entity;

namespace Willage.Sim.Prostor;

/// <summary>
/// Prostorový index entit po buňkách (výchozí 8 m, násobky dělící blok 128 m).
/// Drží kopii polohy; zdrojem pravdy je <see cref="PolohaKomponenta"/> (mezi tiky může být rozdíl, než poběží <see cref="Systemy.ProstorSystem"/>).
/// Není vláknově bezpečný.
/// </summary>
public sealed class MrizkaEntit
{
    public const double VychoziVelikostM = 8;

    readonly double _velikost;
    readonly double _invVelikost;
    readonly Dictionary<long, BunkaVnitrni> _bunky = new(PorovnavacKlicu.Instance);
    readonly Stack<BunkaVnitrni> _volneBunky = new();   // prázdné buňky k opětovnému použití (bez alokace při pohybu entit)
    readonly Dictionary<int, (long bunka, int index)> _umisteni = new();
    int[] _odstranKlice = Array.Empty<int>();
    int _pocet;
    int _pocetBunek;

    public MrizkaEntit(double velikostBunkyM = VychoziVelikostM)
    {
        OverVelikost(velikostBunkyM);
        _velikost = velikostBunkyM;
        _invVelikost = 1.0 / velikostBunkyM;
    }

    public double VelikostBunkyM => _velikost;
    public int Pocet => _pocet;
    public int PocetBunek => _pocetBunek;

    public bool Ma(EntitaId id) => id.JePlatne && _umisteni.ContainsKey(id.Hodnota);

    public BunkaMrizky BunkaV(double x, double z)
    {
        OverSouradnice(x, z);
        return new BunkaMrizky((int)Math.Floor(x * _invVelikost), (int)Math.Floor(z * _invVelikost));
    }

    /// <summary>Přidá entitu, nebo aktualizuje/přesune stávající.</summary>
    public void Aktualizuj(EntitaId id, double x, double z)
    {
        if (!id.JePlatne) throw new ArgumentException("neplatné id entity", nameof(id));
        OverSouradnice(x, z);

        long nova = KlicBunky(BunkaV(x, z));
        if (_umisteni.TryGetValue(id.Hodnota, out var stara))
        {
            if (stara.bunka == nova)
            {
                var bunka = _bunky[stara.bunka];
                bunka.X[stara.index] = x;
                bunka.Z[stara.index] = z;
                return;
            }
            OdeberZBunky(id, stara.bunka, stara.index);
        }
        else _pocet++;

        var cil = ZajistiBunku(nova);
        int idx = cil.Pocet;
        if (idx == cil.Entity.Length) Rozsir(cil);
        cil.Entity[idx] = id;
        cil.X[idx] = x;
        cil.Z[idx] = z;
        cil.Pocet++;
        _umisteni[id.Hodnota] = (nova, idx);
    }

    public bool Odeber(EntitaId id)
    {
        if (!_umisteni.Remove(id.Hodnota, out var u)) return false;
        OdeberZBunky(id, u.bunka, u.index);
        _pocet--;
        return true;
    }

    /// <summary>Odebere entity, pro které platí predikát; vrací počet odebraných.</summary>
    public int Odstran(Func<EntitaId, bool> predikat)
    {
        ArgumentNullException.ThrowIfNull(predikat);
        int odebrano = 0;
        int potreb = _umisteni.Count;
        if (_odstranKlice.Length < potreb) Array.Resize(ref _odstranKlice, potreb);
        int n = 0;
        foreach (var kv in _umisteni) _odstranKlice[n++] = kv.Key;

        for (int i = 0; i < n; i++)
        {
            var id = new EntitaId(_odstranKlice[i]);
            if (!predikat(id)) continue;
            if (Odeber(id)) odebrano++;
        }
        return odebrano;
    }

    /// <summary>Vymaže <paramref name="vysledek"/>, přidá entity ve vzdálenosti ≤ poloměr (hranice včetně); pořadí: Ix, pak Iz, pak členové buňky.</summary>
    public int Vyhledej(double x, double z, double polomerM, List<EntitaId> vysledek, EntitaId vynech = default)
    {
        OverSouradnice(x, z);
        if (!double.IsFinite(polomerM) || polomerM < 0)
            throw new ArgumentOutOfRangeException(nameof(polomerM), polomerM, "poloměr musí být konečné nezáporné číslo");

        vysledek.Clear();
        double r2 = polomerM * polomerM;
        int minIx = (int)Math.Floor((x - polomerM) * _invVelikost);
        int maxIx = (int)Math.Floor((x + polomerM) * _invVelikost);
        int minIz = (int)Math.Floor((z - polomerM) * _invVelikost);
        int maxIz = (int)Math.Floor((z + polomerM) * _invVelikost);
        for (int ix = minIx; ix <= maxIx; ix++)
        {
            for (int iz = minIz; iz <= maxIz; iz++)
            {
                if (!_bunky.TryGetValue(PorovnavacKlicu.Klic(ix, iz), out var bunka)) continue;
                int pocet = bunka.Pocet;
                var entity = bunka.Entity;
                var bx = bunka.X;
                var bz = bunka.Z;
                for (int i = 0; i < pocet; i++)
                {
                    var id = entity[i];
                    if (id == vynech) continue;
                    double dx = x - bx[i];
                    double dz = z - bz[i];
                    if (dx * dx + dz * dz <= r2) vysledek.Add(id);
                }
            }
        }
        return vysledek.Count;
    }

    void OdeberZBunky(EntitaId id, long k, int index)
    {
        var bunka = _bunky[k];
        int posledni = --bunka.Pocet;
        if (index != posledni)
        {
            var presunuta = bunka.Entity[posledni];
            bunka.Entity[index] = presunuta;
            bunka.X[index] = bunka.X[posledni];
            bunka.Z[index] = bunka.Z[posledni];
            _umisteni[presunuta.Hodnota] = (k, index);
        }
        bunka.Entity[posledni] = default;
        bunka.X[posledni] = 0;
        bunka.Z[posledni] = 0;
        _umisteni.Remove(id.Hodnota);

        if (bunka.Pocet == 0)
        {
            _bunky.Remove(k);
            _volneBunky.Push(bunka);
            _pocetBunek--;
        }
    }

    BunkaVnitrni ZajistiBunku(long k)
    {
        if (!_bunky.TryGetValue(k, out var b))
        {
            b = _volneBunky.Count > 0 ? _volneBunky.Pop() : new BunkaVnitrni();
            _bunky[k] = b;
            _pocetBunek++;
        }
        return b;
    }

    static void Rozsir(BunkaVnitrni b)
    {
        int nova = b.Pocet * 2;
        Array.Resize(ref b.Entity, nova);
        Array.Resize(ref b.X, nova);
        Array.Resize(ref b.Z, nova);
    }

    static long KlicBunky(BunkaMrizky bunka) => PorovnavacKlicu.Klic(bunka.Ix, bunka.Iz);

    static long KlicBunky(int ix, int iz) => PorovnavacKlicu.Klic(ix, iz);

    static double VzdalenostCtverec(double x, double z, double px, double pz)
    {
        double dx = x - px;
        double dz = z - pz;
        return dx * dx + dz * dz;
    }

    static void OverVelikost(double velikostBunkyM)
    {
        if (velikostBunkyM is not (8 or 16 or 32))
            throw new ArgumentOutOfRangeException(nameof(velikostBunkyM), velikostBunkyM, "velikost buňky musí být 8, 16 nebo 32 m");
    }

    static void OverSouradnice(double x, double z)
    {
        if (!double.IsFinite(x)) throw new ArgumentOutOfRangeException(nameof(x), x, "souřadnice musí být konečné číslo");
        if (!double.IsFinite(z)) throw new ArgumentOutOfRangeException(nameof(z), z, "souřadnice musí být konečné číslo");
    }

    sealed class BunkaVnitrni
    {
        public EntitaId[] Entity = new EntitaId[4];
        public double[] X = new double[4];
        public double[] Z = new double[4];
        public int Pocet;
    }
}