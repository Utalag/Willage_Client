using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Entity;
using Willage.Sim.Profily;

namespace Willage.Sim.Rozhodovani;

/// <summary>Sestaví kandidáty záměru z pravidel profilu, potřeb a okolí (činnosti bez cíle, seznam zájmu, hrozba).</summary>
static class SestaveniKandidatu
{
    static readonly StringComparer Text = StringComparer.OrdinalIgnoreCase;

    public static void Sestav(ProfilDruhu profil, in PotrebyKomponenta potreby, List<Soused> okoli, List<KandidatZameru> kandidati, double hodinaDne,
        string staraCinnost = "", EntitaId staryCil = default)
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

        var zajmy = profil.Zajmy;
        for (int zi = 0; zi < zajmy.Count; zi++)
        {
            var pr = zajmy[zi];
            double sila = Uzitek.SilaPotreby(potreby.Hodnota(pr.Potreba));
            if (sila <= 0) { poradi++; continue; }
            KandidatZameru nej = default, soucasny = default;
            bool ma = false, jeSoucasny = false;
            for (int s = 0; s < okoli.Count; s++)
            {
                var o = okoli[s];
                if (o.Vztah != Vztah.Nezarazeny) continue;   // Bezpeci = stálé bezpečí, Ohrozeni nikdy není cíl zájmu
                if (!Text.Equals(pr.Cil, o.Druh) && !Text.Equals(pr.Cil, o.Role)) continue;
                double sk = sila * pr.Hodnota * Uzitek.FaktorVzdalenosti(o.VzdalenostM, profil.PolovicniVzdalenostM);
                if (sk <= 0) continue;
                var k = new KandidatZameru { Cinnost = pr.Cinnost, Cil = o.Id, Skore = sk, Kratka = pr.Kratka, Poradi = poradi };
                if (!ma || HodnoceniZameru.JeLepsi(k, nej)) { nej = k; ma = true; }
                if (o.Id == staryCil && Text.Equals(pr.Cinnost, staraCinnost)) { soucasny = k; jeSoucasny = true; }
            }
            poradi++;
            if (ma) kandidati.Add(nej);
            // Dnešní cíl rozdělané činnosti zůstane v seznamu, i když ho těsně předběhl jiný cíl téhož zájmu; jinak by měl skóre 0,
            // závazek ani hystereze by se na něj nevztahovaly a entita by přeskakovala mezi stejně dobrými cíli (lovec mezi laněmi).
            if (ma && jeSoucasny && soucasny.Cil != nej.Cil) kandidati.Add(soucasny);
        }

        var hrozba = EntitaId.Zadna;
        double nejblizsiD = double.MaxValue;
        for (int s = 0; s < okoli.Count; s++)
        {
            var o = okoli[s];
            if (o.Vztah != Vztah.Ohrozeni) continue;
            if (o.VzdalenostM < nejblizsiD || (o.VzdalenostM == nejblizsiD && o.Id.Hodnota < hrozba.Hodnota))
            {
                nejblizsiD = o.VzdalenostM;
                hrozba = o.Id;
            }
        }
        if (hrozba.JePlatne)
        {
            double sk = profil.VahaOhrozeni * Uzitek.FaktorVzdalenosti(nejblizsiD, profil.PolovicniVzdalenostM);
            if (sk > 0)
                kandidati.Add(new KandidatZameru { Cinnost = profil.ReakceOhrozeni, Cil = hrozba, Skore = sk, Kratka = false, Poradi = poradi });
        }

        for (int i = 0; i < kandidati.Count; i++)
        {
            var k = kandidati[i];
            double b = Rozvrh.Bonus(profil, k.Cinnost, hodinaDne, potreby);
            if (b > 0)
            {
                k.Skore += b;
                kandidati[i] = k;
            }
        }
    }
}
