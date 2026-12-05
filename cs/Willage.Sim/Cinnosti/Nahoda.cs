using Willage.Sim.Entity;
using Willage.Sim.Jadro;

namespace Willage.Sim.Cinnosti;

/// <summary>Deterministická „náhoda“ z čistého hashe (bez <see cref="Random"/>).</summary>
public static class Nahoda
{
    public static double Hodnota01(ulong seed, Tick tick, EntitaId a, EntitaId b)
    {
        ulong h = seed;
        h = Smich(h, (ulong)tick.Poradi);
        h = Smich(h, (ulong)(uint)a.Hodnota);
        h = Smich(h, (ulong)(uint)b.Hodnota);
        return (h >> 11) * (1.0 / (1UL << 53));
    }

    public static double UhluRad(ulong seed, EntitaId entita, long tik, int pokus)
    {
        ulong h = seed;
        h = Smich(h, (ulong)(uint)entita.Hodnota);
        h = Smich(h, (ulong)tik);
        h = Smich(h, (ulong)(uint)pokus);
        return (h >> 11) * (Math.PI * 2.0 / (1UL << 53));
    }

    public static double Vzdalenost(ulong seed, EntitaId entita, long tik, int pokus, double max)
    {
        ulong h = seed;
        h = Smich(h, (ulong)(uint)entita.Hodnota);
        h = Smich(h, (ulong)tik);
        h = Smich(h, (ulong)(uint)(pokus + 17));
        double t = (h >> 11) * (1.0 / (1UL << 53));
        return t * max;
    }

    static ulong Smich(ulong h, ulong v)
    {
        h ^= v;
        h *= 0x9E3779B97F4A7C15UL;
        h ^= h >> 32;
        return h;
    }
}