using Willage.Sim.Cinnosti;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Profily;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Systemy;
using Willage.Sim.Udalosti;

namespace Willage.Sim.Testy;

public static partial class TestyCinnosti
{
    static void Lov()
    {
        T.Sekce("lovit");
        LovFaze();
        DostizeniJiste();
        Statistika();
        DeterminismusLov();
    }

    static ProfilDruhu ProfilLovec(double pravd)
    {
        var p = pravd.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var id = $"test_lovec_{p}".Replace('.', '_');
        return KatalogProfilu.ZeJson($$"""
            {
              "druh": "{{id}}", "polovicniVzdalenostM": 10, "polomerHledaniM": 30,
              "rychlostChuzeMS": 1, "rychlostBehuMS": 5, "rychlostPlizeniMS": 0.5,
              "zajmy": [{"cinnost":"lovit","potreba":"hlad","cil":"test_korist","hodnota":2,"kratka":false}],
              "cinnosti": [{"cinnost":"zastupna_prace","zaklad":0.1,"vaha":0,"kratka":false}],
              "provedeni": [
                {"cinnost":"lovit","potreba":"hlad","jednorazova":40,"dosahM":1,"polomerM":15,"pravdepodobnostUlovu":{{p}},
                 "pauzaPoNeuspechuS":30,"stresKoristiPoUniku":25,"davkaBodu":5},
                {"cinnost":"zastupna_prace","trvaniS":0},
                {"cinnost":"utikat","bezpecnaVzdalenostM":10}
              ]
            }
            """).Vezmi(id);
    }

    static (SvetSimulace s, EntitaId lovec, EntitaId korist) ScenaLov(ProfilDruhu profilLovec, double vzdal = 20, ulong seed = 99)
    {
        var profily = Katalog.Plus(profilLovec);
        var s = ScenaCinnosti(profily, seed: seed);
        var korist = PridatNpc(s, "test_korist", vzdal, 0, new PotrebyKomponenta { Stres = 10 });
        var lovec = PridatNpc(s, profilLovec.Druh, 0, 0, new PotrebyKomponenta { Hlad = 80 });
        s.Tik();
        return (s, lovec, korist);
    }

    static void LovFaze()
    {
        var profil = ProfilLovec(0.5);
        var (s, lovec, korist) = ScenaLov(profil, 18);
        NastavZamer(s, lovec, "lovit", korist);
        s.Tik();
        T.Je(s.Entity.Vezmi<CinnostKomponenta>(lovec).Faze == FazeLovu.Plizeni, "plížení daleko");
        ref var pol = ref s.Entity.Vezmi<PolohaKomponenta>(lovec);
        pol.X = 14;
        s.Tik();
        T.Je(s.Entity.Vezmi<CinnostKomponenta>(lovec).Faze == FazeLovu.Honicka, "honička blízko");
    }

    static void DostizeniJiste()
    {
        var profil1 = ProfilLovec(1);
        var (s1, l1, k1) = ScenaLov(profil1, 0.5);
        NastavZamer(s1, l1, "lovit", k1);
        s1.Tik();
        T.Je(!s1.Entity.Existuje(k1), "pravd 1 → smrt kořisti");
        T.Je(s1.Entity.Vezmi<ZamerKomponenta>(l1).Hotovo, "lovec hotovo");
        s1.Tik();
        T.Je(s1.Udalosti.ProTentoTik.OfType<UdalostLov>().Any(u => u.Vysledek == VysledekLovu.Smrt), "UdalostLov Smrt");

        var profil0 = ProfilLovec(0);
        var (s0, l0, k0) = ScenaLov(profil0, 0.5);
        NastavZamer(s0, l0, "lovit", k0);
        s0.Tik();
        T.Je(s0.Entity.Existuje(k0), "pravd 0 → únik živý");
        T.Je(s0.Entity.Vezmi<ZamerKomponenta>(k0).Naleha, "Naleha kořisti");
        T.Je(s0.Entity.Vezmi<CinnostKomponenta>(l0).NelzeLovitDoS > s0.Hodiny.HerniSekundy, "pauza lovce");
        s0.Tik();
        T.Je(s0.Udalosti.ProTentoTik.OfType<UdalostLov>().Any(u => u.Vysledek == VysledekLovu.Unik), "Unik");
        s0.Tik();
        T.Je(s0.Entity.Vezmi<PotrebyKomponenta>(k0).Stres > 10, "stres kořisti");
    }

    static void Statistika()
    {
        int smrti = 0, uniky = 0, chybne = 0;
        var profil = ProfilLovec(0.5);
        for (int i = 0; i < 2000; i++)
        {
            var (s, l, k) = ScenaLov(profil, 0.5, seed: (ulong)(i + 1000));
            NastavZamer(s, l, "lovit", k);
            s.Tik();
            s.Tik();
            var vysledky = s.Udalosti.ProTentoTik.OfType<UdalostLov>().ToList();
            if (vysledky.Count != 1) chybne++;
            else if (vysledky[0].Vysledek == VysledekLovu.Smrt) smrti++;
            else uniky++;
        }
        T.Je(chybne == 0 && smrti + uniky == 2000, $"právě jeden výsledek na dostižení (chybně {chybne})");
        double p = smrti / 2000.0;
        T.Je(p >= 0.45 && p <= 0.55, $"frekvence 0,5 v 0,45–0,55, bylo {p:0.3} ({smrti} smrt / {uniky} únik)");
    }

    static void DeterminismusLov()
    {
        var profil = ProfilLovec(0.5);
        bool Beh(ulong seed)
        {
            var (s, l, k) = ScenaLov(profil, 0.5, seed);
            NastavZamer(s, l, "lovit", k);
            s.Tik();
            s.Tik();
            return s.Udalosti.ProTentoTik.OfType<UdalostLov>().FirstOrDefault()?.Vysledek == VysledekLovu.Smrt;
        }
        T.Je(Beh(5) == Beh(5), "stejný seed = stejný výsledek lovu");
    }
}