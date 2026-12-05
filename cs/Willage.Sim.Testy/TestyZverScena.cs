using Willage.Sim.Cinnosti;
using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Systemy;

namespace Willage.Sim.Testy;

/// <summary>Lov od začátku do konce s produkčními profily (vlk, laň, zajíc): vlk se rozhodne sám, nic se nenastavuje ručně.</summary>
public static partial class TestyZver
{
    internal sealed class ZaznamLovu
    {
        public string Cinnost = "";
        public readonly List<int> Tiky = new();
        public int PrvniLovTik = -1, PlizeniTiku, HonickaTiku, UtikTiku, Smrti, Uniku, KonecTik = -1;
        public double NejmensiVzdalenost = double.MaxValue, VzdalenostPoKonci;
        public float HladPred, HladPo;
        public bool KoristZije;
    }

    internal static ZaznamLovu BehLovu(string druhKoristi, string roleKoristi, double vzdalenostM, ulong seed, int tiku = 600, float hladVlka = 85)
    {
        var s = new SvetSimulace(new KonfiguraceHodin(), teren: new JednoduchyTeren(), profily: Katalog);
        s.Pridej(new PotrebySystem(new RustPotreb()));
        s.Pridej(new RozhodovaniSystem(new NastaveniRozhodovani { PeriodaTiku = 10 }));
        s.Pridej(new CinnostiSystem(seed: seed));
        s.Pridej(new ProstorSystem());
        var vlk = s.ZalozZver("vlk_obecny", "dravec", new ZadaniNpc("Vlk", 0, 0, new PotrebyKomponenta { Hlad = hladVlka }));
        var korist = s.ZalozZver(druhKoristi, roleKoristi, new ZadaniNpc("K", vzdalenostM, 0, new PotrebyKomponenta()));
        s.PredehrejTerenKolemEntit(60);
        var r = new ZaznamLovu { HladPred = hladVlka };
        for (int t = 0; t < tiku; t++)
        {
            s.Tik();
            foreach (var u in s.Udalosti.ProTentoTik.OfType<UdalostLov>())
            {
                if (u.Vysledek == VysledekLovu.Smrt) r.Smrti++; else r.Uniku++;
                if (r.KonecTik < 0) r.KonecTik = t;
                r.Tiky.Add(t);
            }
            var zv = s.Entity.Vezmi<ZamerKomponenta>(vlk);
            if (zv.Cinnost == "lovit" && r.PrvniLovTik < 0) r.PrvniLovTik = t;
            if (zv.Cinnost == "lovit")
            {
                var f = s.Entity.Vezmi<CinnostKomponenta>(vlk).Faze;
                if (f == FazeLovu.Plizeni) r.PlizeniTiku++;
                if (f == FazeLovu.Honicka) r.HonickaTiku++;
            }
            if (s.Entity.Existuje(korist))
            {
                if (s.Entity.Vezmi<ZamerKomponenta>(korist).Cinnost == "utikat") r.UtikTiku++;
                var pv = s.Entity.Vezmi<PolohaKomponenta>(vlk);
                var pk = s.Entity.Vezmi<PolohaKomponenta>(korist);
                double d = KrokPoTerenu.Vzdalenost(pv.X, pv.Z, pk.X, pk.Z);
                r.NejmensiVzdalenost = Math.Min(r.NejmensiVzdalenost, d);
                r.VzdalenostPoKonci = d;
            }
        }
        r.KoristZije = s.Entity.Existuje(korist);
        r.HladPo = s.Entity.Vezmi<PotrebyKomponenta>(vlk).Hlad;
        return r;
    }

    static void LovZaplne()
    {
        T.Sekce("lov od začátku do konce: vlk z profilu, laň z 20 m (honička hned)");
        int sUnikem = 0, bezUniku = 0;
        for (ulong seed = 1; seed <= 6; seed++)
        {
            var r = BehLovu("jelen_evropsky", "lan", 20, seed);
            // naměřeno: lov od tiku 0, honička 95–388 tiků, laň prchá po celou honičku; 6/6 běhů končí smrtí, 3 z nich až po 1–2 únicích
            T.Je(r.PrvniLovTik is >= 0 and <= 10, $"seed {seed}: vlk začne lovit hned (tik {r.PrvniLovTik})");
            T.Je(r.HonickaTiku >= 90 && r.UtikTiku >= r.HonickaTiku, $"seed {seed}: honička {r.HonickaTiku} tiků, laň prchá {r.UtikTiku} tiků");
            T.Je(r.Smrti == 1 && r.Uniku <= 2, $"seed {seed}: smrt {r.Smrti}, úniků {r.Uniku}");
            T.Je(!r.KoristZije, $"seed {seed}: ulovená laň je zrušená");
            T.Blizko(r.HladPo, r.HladPred - 60, 0.5, $"seed {seed}: hlad vlka −60 ({r.HladPred} → {r.HladPo:0.0})");
            if (r.Uniku > 0) sUnikem++; else bezUniku++;
            for (int i = 1; i < r.Tiky.Count; i++)
                T.Je(r.Tiky[i] - r.Tiky[i - 1] >= 95, $"seed {seed}: po výsledku lovu pauza ≥ 95 tiků (600 herních s), bylo {r.Tiky[i] - r.Tiky[i - 1]}");
        }
        T.Je(sUnikem >= 2 && bezUniku >= 2, $"seedy 1–6: s únikem {sUnikem}, bez úniku {bezUniku}");

        T.Sekce("lov: zajíc z 20 m");
        var z = BehLovu("zajic_polni", "zver", 20, 2);
        T.Je(z.Smrti == 1 && !z.KoristZije && z.HonickaTiku >= 150, $"zajíc ulovený po honičce {z.HonickaTiku} tiků (naměřeno 188)");
        T.Blizko(z.HladPo, z.HladPred - 60, 0.5, "hlad vlka −60 po zajíci");

        T.Sekce("lov: laň z 38 m (vlk ji vidí na 40 m, plíží se do 35 m, pak honička)");
        var d38 = BehLovu("jelen_evropsky", "lan", 38, 2);
        // naměřeno: plížení 50 tiků (3 m při 0,6 m/s), pak honička 152 tiků a smrt v tiku 203
        T.Je(d38.PlizeniTiku is >= 40 and <= 60 && d38.HonickaTiku >= 100, $"plížení {d38.PlizeniTiku}, honička {d38.HonickaTiku}");
        T.Je(d38.Smrti == 1 && !d38.KoristZije, "laň ulovena");

        T.Sekce("lov: laň ze 45 m je mimo vnímání vlka i její");
        var d45 = BehLovu("jelen_evropsky", "lan", 45, 2, 300);
        T.Je(d45.PrvniLovTik == -1 && d45.UtikTiku == 0 && d45.KoristZije && d45.Smrti + d45.Uniku == 0,
            $"nikdo si nikoho nevšimne (lov tik {d45.PrvniLovTik}, útěk {d45.UtikTiku} tiků)");

        T.Sekce("lov: sytý vlk neloví, laň přesto prchá (zástupné: hrozba je vlk vždy)");
        var s = BehLovu("jelen_evropsky", "lan", 20, 1, 300, 8);
        T.Je(s.PrvniLovTik == -1 && s.Smrti + s.Uniku == 0, $"sytý vlk neloví (tik {s.PrvniLovTik})");
        T.Je(s.UtikTiku > 0 && s.KoristZije, $"laň před ním prchá {s.UtikTiku} tiků a žije");

        T.Sekce("lov: determinismus");
        var a1 = BehLovu("jelen_evropsky", "lan", 20, 2);
        var a2 = BehLovu("jelen_evropsky", "lan", 20, 2);
        T.Je(a1.Smrti == a2.Smrti && a1.Uniku == a2.Uniku && a1.Tiky.SequenceEqual(a2.Tiky) && a1.HonickaTiku == a2.HonickaTiku
            && a1.NejmensiVzdalenost == a2.NejmensiVzdalenost, "stejný seed = stejný lov");
    }
}
