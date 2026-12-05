using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Profily;

namespace Willage.Sim.Rozhodovani;

/// <summary>Denní rozvrh podle herního času — bonusy ke skóre, ne tvrdé příkazy.</summary>
public static class Rozvrh
{
    public static double HodinaDne(double herniSekundy)
    {
        double v = herniSekundy % KonfiguraceHodin.HerniSekundDne;
        if (v < 0) v += KonfiguraceHodin.HerniSekundDne;
        return v / 3600.0;
    }

    /// <summary>Úsek přes půlnoc: <paramref name="odHodina"/> &gt; <paramref name="doHodina"/>; od včetně, do vyjma.</summary>
    public static bool JeVUseku(PravidloRozvrhu u, double hodina)
    {
        if (u.OdHodina < u.DoHodina) return hodina >= u.OdHodina && hodina < u.DoHodina;
        return hodina >= u.OdHodina || hodina < u.DoHodina;
    }

    static bool SplnujePrah(PravidloRozvrhu u, in PotrebyKomponenta potreby)
    {
        if (u.Potreba is not { } pot) return true;
        return potreby.Hodnota(pot) >= u.MinPotreba;
    }

    /// <summary>První aktivní úsek rozvrhu, jinak <c>null</c>.</summary>
    public static string? AktivniCinnost(ProfilDruhu profil, double hodina, in PotrebyKomponenta potreby)
    {
        var rozvrh = profil.Rozvrh;
        for (int i = 0; i < rozvrh.Count; i++)
        {
            var u = rozvrh[i];
            if (JeVUseku(u, hodina) && SplnujePrah(u, potreby)) return u.Cinnost;
        }
        return null;
    }

    /// <summary>Součet bonusů aktivních úseků stejné činnosti.</summary>
    public static double Bonus(ProfilDruhu profil, string cinnost, double hodina, in PotrebyKomponenta potreby)
    {
        if (string.IsNullOrEmpty(cinnost)) return 0;
        double soucet = 0;
        var rozvrh = profil.Rozvrh;
        for (int i = 0; i < rozvrh.Count; i++)
        {
            var u = rozvrh[i];
            if (!string.Equals(u.Cinnost, cinnost, StringComparison.OrdinalIgnoreCase)) continue;
            if (JeVUseku(u, hodina) && SplnujePrah(u, potreby)) soucet += u.Bonus;
        }
        return soucet;
    }
}