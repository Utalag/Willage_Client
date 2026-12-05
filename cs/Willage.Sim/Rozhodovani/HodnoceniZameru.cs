using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Profily;
using Willage.Sim.Prostor;

namespace Willage.Sim.Rozhodovani;

/// <summary>Výsledek přepočtu jedné entity.</summary>
public readonly struct VysledekPrepocetu
{
    public bool ZmenaCinnostiNeboCile { get; init; }
    public ZduvodZmeny? Zduvod { get; init; }
}

/// <summary>Kandidát záměru pro výběr a porovnání.</summary>
public struct KandidatZameru
{
    public string Cinnost;
    public EntitaId Cil;
    public double Skore;
    public bool Kratka;
    public int Poradi;
}

/// <summary>Přepočet záměru podle profilu a okolí (bez přímého přístupu ke světu).</summary>
public static class HodnoceniZameru
{
    static readonly StringComparer Text = StringComparer.OrdinalIgnoreCase;

    /// <summary>Přepočte záměr; výsledná komponenta je v <paramref name="zamer"/>; událost jen při změně činnosti nebo cíle.</summary>
    public static VysledekPrepocetu Prepocitej(
        EntitaId entita,
        ProfilDruhu profil,
        in PotrebyKomponenta potreby,
        double x,
        double z,
        in SeznamyKomponenta? seznamyJedince,
        ref ZamerKomponenta zamer,
        List<EntitaId> sousedi,
        List<KandidatZameru> kandidati,
        RegistrEntit registry,
        double herniS,
        long tik)
    {
        string staraCinnost = zamer.Cinnost;
        EntitaId staryCil = zamer.Cil;

        kandidati.Clear();
        SestavKandidaty(profil, potreby, x, z, seznamyJedince, sousedi, registry, kandidati);

        bool cilNeplatny = zamer.Cil.JePlatne && !registry.Existuje(zamer.Cil);
        double soucasneSkore = cilNeplatny ? 0 : SkorePro(staraCinnost, staryCil, kandidati);

        zamer.Skore = soucasneSkore;
        ZduvodZmeny? zduvod = null;

        bool prilezitostVyprsela = zamer.JePrilezitost && herniS - zamer.ZacatekHerniS > profil.KratkaVecMaxS;
        if (zamer.Hotovo || prilezitostVyprsela)
        {
            if (OdlozenyJePlatny(profil, ref zamer, kandidati, registry))
            {
                double skOdloz = SkorePro(zamer.OdlozenaCinnost, zamer.OdlozenyCil, kandidati);
                NastavZCinnosti(ref zamer, zamer.OdlozenaCinnost, zamer.OdlozenyCil, skOdloz, herniS, false);
                VymazOdlozeny(ref zamer);
                zduvod = ZduvodZmeny.NavratKOdlozenemu;
            }
            else
            {
                PouzijNejlepsiho(profil, ref zamer, kandidati, herniS, false);
                zduvod = ZduvodZmeny.Hotovo;
            }
        }
        else if (!zamer.JePrilezitost && soucasneSkore < profil.PrahSpechu)
        {
            if (ZkusPrilezitost(profil, ref zamer, kandidati, herniS, staraCinnost, staryCil, soucasneSkore))
                zduvod = ZduvodZmeny.Prilezitost;
        }

        if (zduvod is null)
        {
            var nej = Nejlepsi(kandidati);
            if (nej.Skore > soucasneSkore + profil.Hystereze)
            {
                if (zamer.JePrilezitost && JeReakceOhrozeni(nej, profil))
                {
                    NastavZCinnosti(ref zamer, nej.Cinnost, nej.Cil, nej.Skore, herniS, false);
                }
                else
                {
                    if (soucasneSkore >= profil.PrahZahozeni && !string.IsNullOrEmpty(staraCinnost))
                        UlozOdlozeny(ref zamer, staraCinnost, staryCil, soucasneSkore);
                    NastavZCinnosti(ref zamer, nej.Cinnost ?? "", nej.Cil, nej.Skore, herniS, nej.Kratka);
                }
                zduvod = cilNeplatny ? ZduvodZmeny.NeplatnyCil : ZduvodZmeny.Skore;
            }
        }

        zamer.Naleha = false;
        zamer.Hotovo = false;
        zamer.PosledniPrepocetTik = tik;

        bool zmena = zamer.Cinnost != staraCinnost || zamer.Cil != staryCil;
        if (zmena && cilNeplatny) zduvod = ZduvodZmeny.NeplatnyCil;
        return new VysledekPrepocetu { ZmenaCinnostiNeboCile = zmena, Zduvod = zmena ? zduvod : null };
    }

    static void SestavKandidaty(ProfilDruhu profil, in PotrebyKomponenta potreby, double x, double z,
        in SeznamyKomponenta? seznamy, List<EntitaId> sousedi, RegistrEntit registry, List<KandidatZameru> kandidati)
    {
        int poradi = 0;
        var cinnosti = profil.Cinnosti;
        for (int i = 0; i < cinnosti.Count; i++)
        {
            var pr = cinnosti[i];
            double skore = pr.Zaklad;
            if (pr.Potreba is { } pot) skore += pr.Vaha * Uzitek.SilaPotreby(potreby.Hodnota(pot));
            if (skore > 0)
                kandidati.Add(new KandidatZameru { Cinnost = pr.Cinnost, Cil = EntitaId.Zadna, Skore = skore, Kratka = pr.Kratka, Poradi = poradi++ });
        }

        var identity = registry.Sklad<IdentitaKomponenta>();
        var polohy = registry.Sklad<PolohaKomponenta>();
        var zajmy = profil.Zajmy;
        for (int zi = 0; zi < zajmy.Count; zi++)
        {
            var pr = zajmy[zi];
            double sila = Uzitek.SilaPotreby(potreby.Hodnota(pr.Potreba));
            if (sila <= 0) { poradi++; continue; }
            KandidatZameru nej = default;
            bool ma = false;
            for (int s = 0; s < sousedi.Count; s++)
            {
                var sid = sousedi[s];
                if (!identity.Zkus(sid, out var ident)) continue;
                var vztah = Seznamy.VztahK(profil, seznamy, sid, ident);
                if (vztah is Vztah.Bezpeci or Vztah.Ohrozeni) continue;
                if (!ShodaCile(pr.Cil, ident)) continue;
                if (!polohy.Zkus(sid, out var pol)) continue;
                double d = Vzdalenost(x, z, pol.X, pol.Z);
                double sk = sila * pr.Hodnota * Uzitek.FaktorVzdalenosti(d, profil.PolovicniVzdalenostM);
                if (sk <= 0) continue;
                var k = new KandidatZameru { Cinnost = pr.Cinnost, Cil = sid, Skore = sk, Kratka = pr.Kratka, Poradi = poradi };
                if (!ma || JeLepsi(k, nej)) { nej = k; ma = true; }
            }
            poradi++;
            if (ma) kandidati.Add(nej);
        }

        EntitaId nejblizsiHrozba = EntitaId.Zadna;
        double nejblizsiD = double.MaxValue;
        for (int s = 0; s < sousedi.Count; s++)
        {
            var sid = sousedi[s];
            if (!identity.Zkus(sid, out var ident)) continue;
            if (Seznamy.VztahK(profil, seznamy, sid, ident) != Vztah.Ohrozeni) continue;
            if (!polohy.Zkus(sid, out var pol)) continue;
            double d = Vzdalenost(x, z, pol.X, pol.Z);
            if (d < nejblizsiD) { nejblizsiD = d; nejblizsiHrozba = sid; }
        }
        if (nejblizsiHrozba.JePlatne)
        {
            double sk = profil.VahaOhrozeni * Uzitek.FaktorVzdalenosti(nejblizsiD, profil.PolovicniVzdalenostM);
            if (sk > 0)
                kandidati.Add(new KandidatZameru
                {
                    Cinnost = profil.ReakceOhrozeni, Cil = nejblizsiHrozba, Skore = sk, Kratka = false, Poradi = poradi
                });
        }
    }

    static bool ZkusPrilezitost(ProfilDruhu profil, ref ZamerKomponenta zamer, List<KandidatZameru> kandidati, double herniS,
        string staraCinnost, EntitaId staryCil, double soucasneSkore)
    {
        KandidatZameru nej = default;
        bool ma = false;
        for (int i = 0; i < kandidati.Count; i++)
        {
            var k = kandidati[i];
            if (!k.Kratka || k.Skore < profil.PrahPrilezitosti) continue;
            if (k.Cinnost == staraCinnost && k.Cil == staryCil) continue;
            if (!ma || JeLepsi(k, nej)) { nej = k; ma = true; }
        }
        if (!ma) return false;
        if (soucasneSkore >= profil.PrahZahozeni && !string.IsNullOrEmpty(staraCinnost))
            UlozOdlozeny(ref zamer, staraCinnost, staryCil, soucasneSkore);
        NastavZCinnosti(ref zamer, nej.Cinnost ?? "", nej.Cil, nej.Skore, herniS, true);
        return true;
    }

    static bool OdlozenyJePlatny(ProfilDruhu profil, ref ZamerKomponenta zamer, List<KandidatZameru> kandidati, RegistrEntit registry)
    {
        if (string.IsNullOrEmpty(zamer.OdlozenaCinnost)) return false;
        if (zamer.OdlozenyCil.JePlatne && !registry.Existuje(zamer.OdlozenyCil)) return false;
        double sk = SkorePro(zamer.OdlozenaCinnost, zamer.OdlozenyCil, kandidati);
        return sk >= profil.PrahZahozeni;
    }

    static void PouzijNejlepsiho(ProfilDruhu profil, ref ZamerKomponenta zamer, List<KandidatZameru> kandidati, double herniS, bool kratka)
    {
        var nej = Nejlepsi(kandidati);
        if (nej.Skore <= 0)
        {
            zamer.Cinnost = "";
            zamer.Cil = EntitaId.Zadna;
            zamer.Skore = 0;
            zamer.JePrilezitost = false;
            return;
        }
        NastavZCinnosti(ref zamer, nej.Cinnost ?? "", nej.Cil, nej.Skore, herniS, kratka || nej.Kratka);
    }

    static KandidatZameru Nejlepsi(List<KandidatZameru> kandidati)
    {
        KandidatZameru nej = default;
        bool ma = false;
        for (int i = 0; i < kandidati.Count; i++)
        {
            var k = kandidati[i];
            if (k.Skore <= 0) continue;
            if (!ma || JeLepsi(k, nej)) { nej = k; ma = true; }
        }
        return nej;
    }

    static bool JeLepsi(KandidatZameru a, KandidatZameru b)
    {
        if (a.Skore > b.Skore) return true;
        if (a.Skore < b.Skore) return false;
        if (a.Poradi < b.Poradi) return true;
        if (a.Poradi > b.Poradi) return false;
        return a.Cil.Hodnota < b.Cil.Hodnota;
    }

    static double SkorePro(string cinnost, EntitaId cil, List<KandidatZameru> kandidati)
    {
        if (string.IsNullOrEmpty(cinnost)) return 0;
        for (int i = 0; i < kandidati.Count; i++)
        {
            var k = kandidati[i];
            if (k.Cinnost == cinnost && k.Cil == cil) return k.Skore;
        }
        return 0;
    }

    static bool ShodaCile(string cil, IdentitaKomponenta identita) =>
        Text.Equals(cil, identita.Druh) || Text.Equals(cil, identita.Role);

    static bool JeReakceOhrozeni(KandidatZameru k, ProfilDruhu profil) =>
        Text.Equals(k.Cinnost, profil.ReakceOhrozeni);

    static void NastavZCinnosti(ref ZamerKomponenta zamer, string cinnost, EntitaId cil, double skore, double herniS, bool prilezitost)
    {
        if (zamer.Cinnost != cinnost || zamer.Cil != cil) zamer.ZacatekHerniS = herniS;
        zamer.Cinnost = cinnost;
        zamer.Cil = cil;
        zamer.Skore = skore;
        zamer.JePrilezitost = prilezitost;
    }

    static void UlozOdlozeny(ref ZamerKomponenta zamer, string cinnost, EntitaId cil, double skore)
    {
        zamer.OdlozenaCinnost = cinnost;
        zamer.OdlozenyCil = cil;
        zamer.OdlozeneSkore = skore;
    }

    static void VymazOdlozeny(ref ZamerKomponenta zamer)
    {
        zamer.OdlozenaCinnost = "";
        zamer.OdlozenyCil = EntitaId.Zadna;
        zamer.OdlozeneSkore = 0;
    }

    static double Vzdalenost(double x, double z, double px, double pz)
    {
        double dx = x - px;
        double dz = z - pz;
        return Math.Sqrt(dx * dx + dz * dz);
    }
}