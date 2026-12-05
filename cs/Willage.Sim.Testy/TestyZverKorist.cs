using Willage.Sim.Cinnosti;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Profily;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Systemy;

namespace Willage.Sim.Testy;

public static partial class TestyZver
{
    static void VyberKoristi()
    {
        var vlk = Katalog.Vezmi("vlk_obecny");
        T.Sekce("vlk: skóre kořisti (hlad × hodnota × vzdálenost)");

        double OcekSkore(float hlad, double hodnota, double vzdal) =>
            Uzitek.SilaPotreby(hlad) * hodnota * Uzitek.FaktorVzdalenosti(vzdal, vlk.PolovicniVzdalenostM);

        var okoli = new List<Soused>
        {
            new(new EntitaId(10), Vztah.Nezarazeny, "jelen_evropsky", "lan", 20),
        };
        var k = Kandidati(vlk, new PotrebyKomponenta { Hlad = 70 }, okoli);
        var lov = k.First(x => x.Cinnost == "lovit");
        double ocek = OcekSkore(70, 3.0, 20);
        T.Blizko(lov.Skore, ocek, 1e-6, $"lan 20 m (naměřeno {lov.Skore:0.####}, oček. {ocek:0.####})");

        var oba = new List<Soused>
        {
            new(new EntitaId(11), Vztah.Nezarazeny, "jelen_evropsky", "lan", 25),
            new(new EntitaId(12), Vztah.Nezarazeny, "zajic_polni", "zver", 10),
        };
        var k2 = Kandidati(vlk, new PotrebyKomponenta { Hlad = 60 }, oba);
        var nej = k2.Where(x => x.Cinnost == "lovit").OrderByDescending(x => x.Skore).First();
        double skLan = OcekSkore(60, 3.0, 25);
        double skZaj = OcekSkore(60, 2.0, 10);
        T.Je(skZaj > skLan, $"bližší zajíc vs laň dál (zaj {skZaj:0.##} lan {skLan:0.##})");
        T.Je(nej.Cil == new EntitaId(12), "vyhraje zajíc z blízka při těchto hodnotách");

        T.Sekce("vlk: hlad ≤ 20 neloví");
        var blizko = new List<Soused> { new(new EntitaId(20), Vztah.Nezarazeny, "jelen_evropsky", "lan", 8) };
        var cNiz = CinnostPoPrepocetu(vlk, new PotrebyKomponenta { Hlad = 15 }, blizko, 10 * 3600);
        T.Je(cNiz != "lovit", $"sytý vlk: {cNiz}");
        var kk = Kandidati(vlk, new PotrebyKomponenta { Hlad = 20 }, blizko);
        T.Je(!kk.Any(x => x.Cinnost == "lovit" && x.Skore > 0.5), "při hladu 20 žádné lovit nad prah");

        T.Sekce("vlk: hlad 80 v 40 m → lovit");
        var s = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: Katalog);
        s.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 1 }));
        s.Pridej(new CinnostiSystem(seed: 2));
        s.Pridej(new ProstorSystem());
        s.ZalozZver("vlk_obecny", "dravec", new ZadaniNpc("", 0, 0, new PotrebyKomponenta { Hlad = 80 }));
        var korist = s.ZalozZver("jelen_evropsky", "lan", new ZadaniNpc("", 40, 0, new PotrebyKomponenta()));
        for (int i = 0; i < 3; i++) s.Tik();
        EntitaId vlkId = default;
        foreach (var id in s.Entity.Zive)
        {
            if (s.Entity.Vezmi<IdentitaKomponenta>(id).Druh == "vlk_obecny") { vlkId = id; break; }
        }
        var cin = s.Entity.Vezmi<ZamerKomponenta>(vlkId).Cinnost;
        T.Je(cin == "lovit" && s.Entity.Vezmi<ZamerKomponenta>(vlkId).Cil == korist, $"hladový vlk loví (bylo {cin})");
    }
}