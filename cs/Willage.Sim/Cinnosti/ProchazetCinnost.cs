using Willage.Sim.Profily;

namespace Willage.Sim.Cinnosti;

public sealed class ProchazetCinnost : ICinnost
{
    public static readonly ProchazetCinnost Instance = new();
    public string Id => "prochazet";
    public string? ChybiVProvedeni(PravidloProvedeni? pravidlo, ProfilDruhu profil)
    {
        if (pravidlo is null) return "chybí pravidlo provedeni";
        if (pravidlo.PolomerM <= 0) return "polomerM musí být > 0";
        if (profil.RychlostChuzeMS <= 0) return "rychlostChuzeMS musí být > 0";
        return null;
    }

    public void Proved(ref KontextCinnosti k)
    {
        if (!k.Cinnost.MaBodProchazky)
        {
            if (!VyberBod(ref k))
            {
                k.Dokonci(VysledekCinnosti.Blokovano);
                return;
            }
            k.Cinnost.MaBodProchazky = true;
        }

        double dist = KrokPoTerenu.Vzdalenost(k.Poloha.X, k.Poloha.Z, k.Cinnost.CilX, k.Cinnost.CilZ);
        double krok = k.Profil.RychlostChuzeMS * k.Tick.RealnyKrok;
        if (dist <= krok + 1e-9)
        {
            // Poslední krok: na místě cíle, pak Hotovo (Splneno). Cíl byl vybrán na průchodném povrchu.
            if (k.Svet.Teren.JePruchodne(k.Cinnost.CilX, k.Cinnost.CilZ))
            {
                k.Poloha.X = k.Cinnost.CilX;
                k.Poloha.Z = k.Cinnost.CilZ;
            }
            k.Dokonci(VysledekCinnosti.Splneno);
            return;
        }
        KrokPoTerenu.KrokK(ref k.Poloha.X, ref k.Poloha.Z, k.Cinnost.CilX, k.Cinnost.CilZ,
            k.Profil.RychlostChuzeMS, k.Tick.RealnyKrok, k.Svet.Teren);
    }

    static bool VyberBod(ref KontextCinnosti k)
    {
        double polomer = k.Pravidlo.PolomerM;
        var teren = k.Svet.Teren;
        for (int pokus = 0; pokus < 4; pokus++)
        {
            double u = Nahoda.UhluRad(k.Seed, k.Entita, k.Tick.Poradi, pokus);
            double r = Nahoda.Vzdalenost(k.Seed, k.Entita, k.Tick.Poradi, pokus, polomer);
            double bx = k.Cinnost.DomovX + Math.Cos(u) * r;
            double bz = k.Cinnost.DomovZ + Math.Sin(u) * r;
            if (teren.JePruchodne(bx, bz))
            {
                k.Cinnost.CilX = bx;
                k.Cinnost.CilZ = bz;
                return true;
            }
        }
        return false;
    }
}