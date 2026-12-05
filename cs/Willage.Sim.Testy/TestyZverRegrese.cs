using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Rozhodovani;

namespace Willage.Sim.Testy;

/// <summary>Regrese jádra nalezené v kroku sim-zver.</summary>
public static partial class TestyZver
{
    static void RegreseCilZustane()
    {
        T.Sekce("regrese: stejně dobré cíle téhož zájmu (lovec mezi dvěma laněmi) se nepřeskakují");
        var vlk = Katalog.Vezmi("vlk_obecny");
        var zamer = new ZamerKomponenta { Naleha = true };
        var kandidati = new List<KandidatZameru>();
        var reg = new RegistrEntit();
        var a = reg.Zaloz();
        var b = reg.Zaloz();
        var potreby = new PotrebyKomponenta { Hlad = 70 };
        var cile = new List<EntitaId>();
        for (int i = 0; i < 12; i++)
        {
            // vzdálenosti se po každém přepočtu těsně prohodí (rozdíl skóre ≈ 0,004 ≪ hystereze 0,03)
            double da = i % 2 == 0 ? 20.0 : 20.3, db = i % 2 == 0 ? 20.3 : 20.0;
            var okoli = new List<Soused>
            {
                new(a, Vztah.Nezarazeny, "jelen_evropsky", "lan", da),
                new(b, Vztah.Nezarazeny, "jelen_evropsky", "lan", db),
            };
            HodnoceniZameru.Prepocitej(EntitaId.Zadna, vlk, potreby, okoli, ref zamer, kandidati, reg, 10 * 3600 + i, i);
            zamer.Hotovo = false;
            cile.Add(zamer.Cil);
        }
        T.Je(cile.All(c => c == cile[0]) && cile[0].JePlatne, $"cíl lovu zůstal stejný ({cile.Select(c => c.Hodnota).Distinct().Count()} různých z 12 přepočtů)");
    }
}
