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

/// <summary>
/// Testy chyb nalezených v revizi: rozsah a rozdělení náhody, nový cíl procházky po dokončení,
/// restart času záměru po „Hotovo“ (rozhodování), vlastní činnost v katalogu.
/// </summary>
public static partial class TestyCinnosti
{
    static void Revize()
    {
        T.Sekce("revize: náhoda, procházka, restart záměru, vlastní činnost");
        NahodaRozsahy();
        ProchazkaMeziBody();
        ProchazkaVPolomeru();
        RestartZameruPoHotovo();
        VlastniCinnost();
    }

    static readonly ProfilDruhu ProfilTulak = KatalogProfilu.ZeJson("""
        {
          "druh": "test_tulak", "polovicniVzdalenostM": 5, "polomerHledaniM": 20,
          "rychlostChuzeMS": 3, "rychlostBehuMS": 5, "rychlostPlizeniMS": 1,
          "cinnosti": [{"cinnost":"prochazet","zaklad":0.3,"vaha":0,"kratka":false}],
          "provedeni": [{"cinnost":"prochazet","polomerM":10},{"cinnost":"utikat","bezpecnaVzdalenostM":5}]
        }
        """).Vezmi("test_tulak");

    static readonly ProfilDruhu ProfilPracant = KatalogProfilu.ZeJson("""
        {
          "druh": "test_pracant", "polovicniVzdalenostM": 5, "polomerHledaniM": 20,
          "rychlostChuzeMS": 1, "rychlostBehuMS": 2, "rychlostPlizeniMS": 1,
          "cinnosti": [{"cinnost":"zastupna_prace","zaklad":0.3,"vaha":0,"kratka":false}],
          "provedeni": [{"cinnost":"zastupna_prace","trvaniS":60},{"cinnost":"utikat","bezpecnaVzdalenostM":5}]
        }
        """).Vezmi("test_pracant");

    static void NahodaRozsahy()
    {
        double sumU = 0, sumV = 0, sumH = 0;
        const int n = 20_000;
        double minU = double.MaxValue, maxU = double.MinValue, maxV = 0, maxH = 0;
        for (int i = 0; i < n; i++)
        {
            var e = new EntitaId(1 + i % 500);
            double u = Nahoda.UhluRad(7, e, i, i % 4);
            double v = Nahoda.Vzdalenost(7, e, i, i % 4, 10);
            double h = Nahoda.Hodnota01(7, new Tick(i, 0, 6, 0.1), e, new EntitaId(1 + i % 7));
            sumU += u; sumV += v; sumH += h;
            minU = Math.Min(minU, u); maxU = Math.Max(maxU, u); maxV = Math.Max(maxV, v); maxH = Math.Max(maxH, h);
        }
        T.Je(minU >= 0 && maxU < Math.PI * 2, $"úhel v <0, 2π): {minU:0.000}..{maxU:0.000}");
        T.Je(maxV < 10 && maxH < 1, $"vzdálenost < max a hodnota < 1: {maxV:0.00}, {maxH:0.000}");
        T.Je(Math.Abs(sumU / n - Math.PI) < 0.1, $"střední úhel ≈ π, bylo {sumU / n:0.000}");
        T.Je(Math.Abs(sumV / n - 5) < 0.15, $"střední vzdálenost ≈ max/2, bylo {sumV / n:0.000}");
        T.Je(Math.Abs(sumH / n - 0.5) < 0.02, $"střední hodnota ≈ 0,5, bylo {sumH / n:0.000}");
    }

    /// <summary>Po dokončení procházky si další běh vybere NOVÝ bod, ne starý (dříve zůstal MaBodProchazky = true).</summary>
    static void ProchazkaMeziBody()
    {
        var s = ScenaCinnosti(Katalog.Plus(ProfilTulak), seed: 3, plneRozhodovani: true);
        var id = PridatNpc(s, "test_tulak", 100, 100, new PotrebyKomponenta());
        var body = new HashSet<(long, long)>();
        int dokonceno = 0;
        double ujeto = 0, px = 100, pz = 100;
        for (int i = 0; i < 1200; i++)
        {
            s.Tik();
            foreach (var u in s.Udalosti.ProTentoTik)
                if (u is UdalostCinnostDokoncena { Cinnost: "prochazet", Vysledek: VysledekCinnosti.Splneno })
                {
                    dokonceno++;
                    ref var ck = ref s.Entity.Vezmi<CinnostKomponenta>(id);
                    body.Add(((long)Math.Round(ck.CilX * 1000), (long)Math.Round(ck.CilZ * 1000)));
                }
            ref var p = ref s.Entity.Vezmi<PolohaKomponenta>(id);
            ujeto += Math.Sqrt((p.X - px) * (p.X - px) + (p.Z - pz) * (p.Z - pz));
            px = p.X; pz = p.Z;
        }
        T.Je(dokonceno >= 8, $"tulák dokončil aspoň 8 procházek za 2 min, bylo {dokonceno}");
        T.Je(body.Count >= dokonceno - 1, $"každá procházka má jiný cíl: {body.Count} různých z {dokonceno}");
        T.Je(ujeto > 100, $"tulák urazil přes 100 m, bylo {ujeto:0.0}");
    }

    static void ProchazkaVPolomeru()
    {
        var s = ScenaCinnosti(Katalog.Plus(ProfilTulak), seed: 11);
        var ids = new List<EntitaId>();
        for (int i = 0; i < 300; i++)
        {
            var id = PridatNpc(s, "test_tulak", 100 + i * 7, 50, new PotrebyKomponenta());
            NastavZamer(s, id, "prochazet");
            ids.Add(id);
        }
        s.Tik();
        double nejDal = 0, sx = 0;
        foreach (var id in ids)
        {
            var ck = s.Entity.Vezmi<CinnostKomponenta>(id);
            // Bod blíž než jeden krok (0,3 m) se dokončí hned v témže tiku a stav se vynuluje; jinak musí bod existovat.
            T.Je(ck.MaBodProchazky || s.Entity.Vezmi<ZamerKomponenta>(id).Hotovo, "bod procházky vybrán (nebo hned dokončen)");
            double d = Math.Sqrt((ck.CilX - ck.DomovX) * (ck.CilX - ck.DomovX) + (ck.CilZ - ck.DomovZ) * (ck.CilZ - ck.DomovZ));
            nejDal = Math.Max(nejDal, d);
            sx += d;
        }
        T.Je(nejDal <= 10.0 + 1e-9, $"cíl do polomeru 10 m, nejdál {nejDal:0.00}");
        T.Je(sx / ids.Count > 3 && sx / ids.Count < 7, $"cíle jsou rozptýlené (průměr {sx / ids.Count:0.0} m)");
    }

    /// <summary>
    /// Záměr „zástupná práce“ (60 s) se po dokončení znovu zvolí. Čas záměru se musí počítat od nového zvolení:
    /// dříve zůstal ZacatekHerniS starý, činnost se hotovila každý tik a generovala událost za událostí.
    /// </summary>
    static void RestartZameruPoHotovo()
    {
        var s = ScenaCinnosti(Katalog.Plus(ProfilPracant), plneRozhodovani: true);
        var id = PridatNpc(s, "test_pracant", 5, 5, new PotrebyKomponenta());
        int dokonceno = 0;
        const int tiku = 220;   // 22 s reálně = 1320 herních s → 60 s práce = 10 tiků + 1 tik na nové zvolení
        for (int i = 0; i < tiku; i++)
        {
            s.Tik();
            dokonceno += s.Udalosti.ProTentoTik.OfType<UdalostCinnostDokoncena>().Count();
        }
        T.Je(dokonceno >= 18 && dokonceno <= 22, $"60 s práce se dokončí zhruba každých 11 tiků (18–22 z {tiku}), bylo {dokonceno}");
    }

    sealed class ZkusebniCinnost : ICinnost
    {
        public int Zavolano;
        public string Id => "zkusebni";
        public string? ChybiVProvedeni(PravidloProvedeni? pravidlo, ProfilDruhu profil) => pravidlo is null ? "chybí pravidlo" : null;
        public void Proved(ref KontextCinnosti k) { Zavolano++; k.Poloha.X += 1; }
    }

    /// <summary>Katalog je otevřený: činnost přidaná mimo knihovnu se vykoná a profil, který ji pojmenuje, projde validací.</summary>
    static void VlastniCinnost()
    {
        var profily = Katalog.Plus(KatalogProfilu.ZeJson("""
            {"druh":"test_zkusebnik","polovicniVzdalenostM":5,"rychlostChuzeMS":1,"rychlostBehuMS":2,"rychlostPlizeniMS":1,
             "cinnosti":[{"cinnost":"zkusebni","zaklad":0.3,"vaha":0,"kratka":false}],
             "provedeni":[{"cinnost":"zkusebni"},{"cinnost":"utikat","bezpecnaVzdalenostM":5}]}
            """).Vezmi("test_zkusebnik"));
        var zk = new ZkusebniCinnost();
        var katalog = KatalogCinnosti.Vychozi();
        T.Vyhodi<InvalidOperationException>(() => katalog.Pridej(zk), "výchozí katalog je uzavřený");
        var otevreny = new KatalogCinnosti();
        foreach (var c in new ICinnost[] { PitCinnost.Instance, JistCinnost.Instance, SpatCinnost.Instance, ProchazetCinnost.Instance,
                     ZastupnaPraceCinnost.Instance, UtikatCinnost.Instance, LovitCinnost.Instance, zk })
            otevreny.Pridej(c);

        var s = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: profily);
        s.Pridej(new CinnostiSystem(otevreny));
        var id = PridatNpc(s, "test_zkusebnik", 0, 0, new PotrebyKomponenta());
        NastavZamer(s, id, "zkusebni");
        for (int i = 0; i < 5; i++) s.Tik();
        T.Je(zk.Zavolano == 5, $"vlastní činnost zavolána 5×, bylo {zk.Zavolano}");
        T.Je(Math.Abs(s.Entity.Vezmi<PolohaKomponenta>(id).X - 5) < 1e-9, "vlastní činnost posunula entitu");

        // Systém s výchozím katalogem profil s neznámou činností odmítne už při registraci.
        var bez = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: profily);
        T.Vyhodi<Exception>(() => bez.Pridej(new CinnostiSystem()), "neznámá činnost v profilu = chyba při registraci systému");
    }
}
