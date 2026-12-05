using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Profily;
using Willage.Sim.Prostor;

namespace Willage.Sim.Rozhodovani;

/// <summary>Přepočet záměru podle profilu a okolí (bez přímého přístupu ke světu).</summary>
public static class HodnoceniZameru
{
    static readonly StringComparer Text = StringComparer.OrdinalIgnoreCase;

    /// <summary>Přepočte záměr; výsledná komponenta je v <paramref name="zamer"/>; událost jen při změně činnosti nebo cíle.</summary>
    public static VysledekPrepocetu Prepocitej(
        EntitaId entita,
        ProfilDruhu profil,
        in PotrebyKomponenta potreby,
        List<Soused> okoli,
        ref ZamerKomponenta zamer,
        List<KandidatZameru> kandidati,
        RegistrEntit registry,
        double herniS,
        long tik)
    {
        string staraCinnost = zamer.Cinnost;
        EntitaId staryCil = zamer.Cil;

        kandidati.Clear();
        SestaveniKandidatu.Sestav(profil, potreby, okoli, kandidati, Rozvrh.HodinaDne(herniS), staraCinnost, staryCil);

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
                PouzijNejlepsiho(ref zamer, kandidati, herniS);
                zduvod = ZduvodZmeny.Hotovo;
            }
            zamer.ZacatekHerniS = herniS;   // nový běh (i téže činnosti): časy činností (trvaniS, příležitost) se počítají od nuly
        }
        else if (!zamer.JePrilezitost && soucasneSkore > 0 && soucasneSkore < profil.PrahSpechu)   // bez rozdělaného hlavního záměru není co odkládat
        {
            if (ZkusPrilezitost(profil, ref zamer, kandidati, herniS, staraCinnost, staryCil, soucasneSkore))
                zduvod = ZduvodZmeny.Prilezitost;
        }

        if (zduvod is null)
        {
            var nej = Nejlepsi(kandidati);
            // Závazek: rozdělaná činnost si drží skóre z okamžiku zvolení, dokud nestojí za zahození; jinak by ji vlastní
            // uspokojování potřeby (pití, jídlo) přebilo jiným kandidátem dřív, než se dokončí, a entita by přepínala každý přepočet.
            double reference = !cilNeplatny && soucasneSkore >= profil.PrahZahozeni
                ? Math.Max(soucasneSkore, zamer.SkoreZvoleni) : soucasneSkore;
            if (nej.Skore > reference + profil.Hystereze)
            {
                // Příležitost se při změně priorit zahazuje (do odloženého patří jen rozdělaný hlavní záměr, který zůstává).
                if (!zamer.JePrilezitost && soucasneSkore >= profil.PrahZahozeni && !string.IsNullOrEmpty(staraCinnost))
                    UlozOdlozeny(ref zamer, staraCinnost, staryCil, soucasneSkore);
                NastavZCinnosti(ref zamer, nej.Cinnost ?? "", nej.Cil, nej.Skore, herniS, false);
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
        // Odložený záměr se vrací, jen když pořád stojí za to: kdyby ho nejlepší kandidát přebil o víc než hysterezi,
        // vrátil by se na jeden přepočet a ten další by ho hned zase odložil (dvojice událostí po každém Hotovo).
        return sk >= profil.PrahZahozeni && sk + profil.Hystereze >= Nejlepsi(kandidati).Skore;
    }

    static void PouzijNejlepsiho(ref ZamerKomponenta zamer, List<KandidatZameru> kandidati, double herniS)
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
        NastavZCinnosti(ref zamer, nej.Cinnost ?? "", nej.Cil, nej.Skore, herniS, false);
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

    internal static bool JeLepsi(KandidatZameru a, KandidatZameru b)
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

    static void NastavZCinnosti(ref ZamerKomponenta zamer, string cinnost, EntitaId cil, double skore, double herniS, bool prilezitost)
    {
        if (zamer.Cinnost != cinnost || zamer.Cil != cil) zamer.ZacatekHerniS = herniS;
        zamer.Cinnost = cinnost;
        zamer.Cil = cil;
        zamer.Skore = skore;
        zamer.SkoreZvoleni = skore;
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
}
