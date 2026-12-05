using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Profily;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;

namespace Willage.Sim.Systemy;

/// <summary>Přepočet záměrů entit podle profilů, potřeb a okolí ve střídaném režimu.</summary>
public sealed class RozhodovaniSystem : ISystem
{
    readonly NastaveniRozhodovani _nastaveni;
    readonly List<EntitaId> _sousedi = new(32);
    readonly List<Soused> _okoli = new(32);
    readonly List<KandidatZameru> _kandidati = new(32);
    int _kurzor;
    long _prepoctuCelkem;
    int _prepoctuVPoslednimTiku;

    public RozhodovaniSystem(NastaveniRozhodovani? nastaveni = null) =>
        _nastaveni = nastaveni ?? new NastaveniRozhodovani();

    public string Id => "rozhodovani";
    public long PrepoctuCelkem => _prepoctuCelkem;
    public int PrepoctuVPoslednimTiku => _prepoctuVPoslednimTiku;

    public void Tik(SvetSimulace svet, Tick tick)
    {
        _prepoctuVPoslednimTiku = 0;
        var zamerSklad = svet.Entity.Sklad<ZamerKomponenta>();
        if (zamerSklad.Pocet == 0) return;

        var polohy = svet.Entity.Sklad<PolohaKomponenta>();
        var identity = svet.Entity.Sklad<IdentitaKomponenta>();
        var seznamySklad = svet.Entity.Sklad<SeznamyKomponenta>();
        var potrebySklad = svet.Entity.Sklad<PotrebyKomponenta>();

        var entity = zamerSklad.Entity;
        int n = entity.Length;

        for (int i = 0; i < n; i++)
        {
            ref var z = ref zamerSklad.Vezmi(entity[i]);
            if (z.Cil.JePlatne && !svet.Entity.Existuje(z.Cil)) z.Naleha = true;
        }

        int max = _nastaveni.MaxPrepoctuNaTik;
        bool bezStropu = max <= 0;

        for (int i = 0; i < n; i++)
        {
            if (!bezStropu && _prepoctuVPoslednimTiku >= max) break;
            var id = entity[i];
            ref var z = ref zamerSklad.Vezmi(id);
            if (!z.Naleha && !z.Hotovo) continue;
            if (preskoc(id, identity, polohy, svet.Profily)) continue;
            if (PrepocitejEntitu(svet, tick, id, ref z, polohy, identity, seznamySklad, potrebySklad)) _prepoctuVPoslednimTiku++;
        }

        int pocetZp = PocetZpusobilnych(entity, identity, polohy, svet.Profily);
        if (pocetZp == 0) return;

        int naTik = (pocetZp + _nastaveni.PeriodaTiku - 1) / _nastaveni.PeriodaTiku;
        int zbyva = bezStropu ? naTik : Math.Min(naTik, max - _prepoctuVPoslednimTiku);
        if (zbyva <= 0) return;

        int zkuseno = 0;
        int index = _kurzor % (n > 0 ? n : 1);
        while (zbyva > 0 && zkuseno < n)
        {
            var id = entity[index];
            index = (index + 1) % n;
            zkuseno++;
            if (preskoc(id, identity, polohy, svet.Profily)) continue;
            ref var z = ref zamerSklad.Vezmi(id);
            if (z.Naleha || z.Hotovo || z.PosledniPrepocetTik == tick.Poradi) continue;   // naléhavé už přepočtené v tomto tiku se nepočítají podruhé
            if (PrepocitejEntitu(svet, tick, id, ref z, polohy, identity, seznamySklad, potrebySklad))
            {
                _prepoctuVPoslednimTiku++;
                zbyva--;
            }
        }
        _kurzor = index;
    }

    bool PrepocitejEntitu(SvetSimulace svet, Tick tick, EntitaId id, ref ZamerKomponenta zamer,
        SkladKomponent<PolohaKomponenta> polohy, SkladKomponent<IdentitaKomponenta> identity,
        SkladKomponent<SeznamyKomponenta> seznamySklad, SkladKomponent<PotrebyKomponenta> potrebySklad)
    {
        ref readonly var identita = ref identity.Vezmi(id);
        var profil = svet.Profily.Vezmi(identita.Druh);
        ref readonly var poloha = ref polohy.Vezmi(id);
        svet.Mrizka.Vyhledej(poloha.X, poloha.Z, profil.PolomerHledaniM, _sousedi, id);

        var potreby = potrebySklad.Zkus(id, out var p) ? p : default;
        SeznamyKomponenta? seznamy = seznamySklad.Zkus(id, out var s) ? s : null;
        SestavOkoli(identity, polohy, profil, seznamy, id, poloha.X, poloha.Z);

        string staraCinnost = zamer.Cinnost;
        EntitaId staryCil = zamer.Cil;

        var vysledek = HodnoceniZameru.Prepocitej(id, profil, in potreby, _okoli, ref zamer,
            _kandidati, svet.Entity, tick.HerniSekundy, tick.Poradi);

        _prepoctuCelkem++;
        if (vysledek.ZmenaCinnostiNeboCile && vysledek.Zduvod is { } zduvod)
            svet.Udalosti.Vydej(new UdalostZamerZmenen(tick, id, staraCinnost, zamer.Cinnost, zamer.Cil, zduvod));
        return true;
    }

    /// <summary>Z nalezených sousedů udělá <see cref="Soused"/> (vztah a vzdálenost se počítají jednou na souseda).</summary>
    void SestavOkoli(SkladKomponent<IdentitaKomponenta> identity, SkladKomponent<PolohaKomponenta> polohy, ProfilDruhu profil,
        SeznamyKomponenta? seznamy, EntitaId self, double x, double z)
    {
        _okoli.Clear();
        for (int i = 0; i < _sousedi.Count; i++)
        {
            var sid = _sousedi[i];
            if (!identity.Zkus(sid, out var ident) || !polohy.Zkus(sid, out var pol)) continue;
            double dx = x - pol.X, dz = z - pol.Z;
            _okoli.Add(new Soused(sid, Seznamy.VztahK(profil, seznamy, sid, ident), ident.Druh, ident.Role, Math.Sqrt(dx * dx + dz * dz)));
        }
    }

    static bool preskoc(EntitaId id, SkladKomponent<IdentitaKomponenta> identity, SkladKomponent<PolohaKomponenta> polohy,
        KatalogProfilu profily) =>
        !polohy.Ma(id) || !identity.Zkus(id, out var ident) || ident.JeHracovaPostava || profily.Najdi(ident.Druh) is null;

    static int PocetZpusobilnych(ReadOnlySpan<EntitaId> entity, SkladKomponent<IdentitaKomponenta> identity,
        SkladKomponent<PolohaKomponenta> polohy, KatalogProfilu profily)
    {
        int pocet = 0;
        for (int i = 0; i < entity.Length; i++)
            if (!preskoc(entity[i], identity, polohy, profily)) pocet++;
        return pocet;
    }
}