using Willage.Sim.Prostor;

namespace Willage.Sim.Cinnosti;

/// <summary>Přímý krok po terénu s kontrolou průchodnosti a obcházením (±45°, ±90°).</summary>
public static class KrokPoTerenu
{
    static readonly double[] OdchylkyRad =
    {
        0,
        45 * Math.PI / 180,
        -45 * Math.PI / 180,
        90 * Math.PI / 180,
        -90 * Math.PI / 180,
    };

    /// <summary>Krok k bodu <paramref name="cilX"/>,<paramref name="cilZ"/>; vrací, zda se entita posunula.</summary>
    public static bool KrokK(
        ref double x, ref double z, double cilX, double cilZ, double rychlostMs, double realnyKrok,
        ITerenniPovrch teren, bool zkousetObchazeni = true)
    {
        double dx = cilX - x, dz = cilZ - z;
        double dist = Math.Sqrt(dx * dx + dz * dz);
        if (dist <= 1e-12) return false;
        double krok = Math.Min(rychlostMs * realnyKrok, dist);
        double nx = x + dx / dist * krok;
        double nz = z + dz / dist * krok;
        if (JePruchodne(teren, nx, nz))
        {
            x = nx;
            z = nz;
            return true;
        }
        if (!zkousetObchazeni) return false;
        double smer = Math.Atan2(dz, dx);
        for (int i = 1; i < OdchylkyRad.Length; i++)
        {
            double u = smer + OdchylkyRad[i];
            nx = x + Math.Cos(u) * krok;
            nz = z + Math.Sin(u) * krok;
            if (JePruchodne(teren, nx, nz))
            {
                x = nx;
                z = nz;
                return true;
            }
        }
        return false;
    }

    /// <summary>Krok přímo od bodu <paramref name="odX"/>,<paramref name="odZ"/> (útěk).</summary>
    public static bool KrokOd(
        ref double x, ref double z, double odX, double odZ, double rychlostMs, double realnyKrok,
        ITerenniPovrch teren)
    {
        double dx = x - odX, dz = z - odZ;
        double dist = Math.Sqrt(dx * dx + dz * dz);
        if (dist <= 1e-12)
        {
            dx = 1;
            dz = 0;
            dist = 1;
        }
        double krok = rychlostMs * realnyKrok;
        double nx = x + dx / dist * krok;
        double nz = z + dz / dist * krok;
        if (JePruchodne(teren, nx, nz))
        {
            x = nx;
            z = nz;
            return true;
        }
        double smer = Math.Atan2(dz, dx);
        for (int i = 1; i < OdchylkyRad.Length; i++)
        {
            double u = smer + OdchylkyRad[i];
            nx = x + Math.Cos(u) * krok;
            nz = z + Math.Sin(u) * krok;
            if (JePruchodne(teren, nx, nz))
            {
                x = nx;
                z = nz;
                return true;
            }
        }
        return false;
    }

    public static double Vzdalenost(double x, double z, double cx, double cz)
    {
        double dx = cx - x, dz = cz - z;
        return Math.Sqrt(dx * dx + dz * dz);
    }

    static bool JePruchodne(ITerenniPovrch teren, double x, double z) =>
        teren is JednoduchyTeren && !((JednoduchyTeren)teren).ObsahujeMore
            || teren.JePruchodne(x, z);
}