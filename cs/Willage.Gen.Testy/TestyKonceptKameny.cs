using Willage.Koncepty;

namespace Willage.Gen.Testy;

/// <summary>Tvary kamenů, ostrov 8×8×8 a determinismus rozložení (bez Godotu).</summary>
public static class TestyKonceptKameny
{
    public static void Spust()
    {
        T.Sekce("koncept voxel-kameny: tvary a rozložení");

        T.Je(KamenTvar.Pocet == 8 && KamenTvar.Kvadru == 6 && KamenTvar.Spicatych == 2, "6 kvádrů + 2 špičaté");
        for (int i = 0; i < KamenTvar.Pocet; i++)
        {
            var s = KamenTvar.Tvar(i);
            T.Je(s.Vrcholy.Length >= 12 && s.Indexy.Length >= 12 && s.Indexy.Length % 3 == 0,
                $"tvar {i}: {s.Vrcholy.Length} vrcholů, {s.Indexy.Length / 3} trojúhelníků");
            float cx = 0, cy = 0, cz = 0;
            foreach (var v in s.Vrcholy) { cx += v.X; cy += v.Y; cz += v.Z; }
            cx /= s.Vrcholy.Length; cy /= s.Vrcholy.Length; cz /= s.Vrcholy.Length;
            bool ven = true;
            for (int k = 0; k < s.Indexy.Length; k += 3)
            {
                var va = s.Vrcholy[s.Indexy[k]];
                var vb = s.Vrcholy[s.Indexy[k + 1]];
                var vc = s.Vrcholy[s.Indexy[k + 2]];
                float ex = vb.X - va.X, ey = vb.Y - va.Y, ez = vb.Z - va.Z;
                float fx = vc.X - va.X, fy = vc.Y - va.Y, fz = vc.Z - va.Z;
                float nx = ey * fz - ez * fy, ny = ez * fx - ex * fz, nz = ex * fy - ey * fx;
                float mx = (va.X + vb.X + vc.X) / 3f - cx;
                float my = (va.Y + vb.Y + vc.Y) / 3f - cy;
                float mz = (va.Z + vb.Z + vc.Z) / 3f - cz;
                if (nx * mx + ny * my + nz * mz < -1e-5f) ven = false;
            }
            T.Je(ven, $"tvar {i}: vinutí trojúhelníků směřuje ven");
            var znovu = KamenTvar.Tvar(i);
            T.Je(StejnaSit(s, znovu), $"tvar {i} je deterministický");
        }
        T.Je(KamenTvar.Tvar(0).Vrcholy.All(v => v.Y <= 0.55f && v.Y >= -0.55f), "kvádr 0 zůstává v buňce (y)");
        T.Je(KamenTvar.Tvar(6).Vrcholy.Any(v => v.Y < -1.0f) && KamenTvar.Tvar(7).Vrcholy.Any(v => v.Y < -1.0f),
            "špičaté tvary přesahují dolů pod buňku");

        var ostrov = KamenRozlozeni.Ostrov(1);
        int plnych = KamenRozlozeni.PocetPlnych(ostrov);
        int obn = KamenRozlozeni.PocetObnazenych(ostrov);
        int dno = KamenRozlozeni.PocetVeVrstve(ostrov, 0);
        int temeno = KamenRozlozeni.PocetVeVrstve(ostrov, 7);
        T.Je(plnych > 30 && plnych < 8 * 8 * 8, $"ostrov má {plnych} buněk (ne prázdný, ne plná kostka)");
        T.Je(temeno > dno && temeno >= 12, $"temeno ({temeno}) je širší než dno ({dno})");
        T.Je(obn > 0 && obn <= plnych, $"obnažených {obn} z {plnych}");
        T.Je(KamenRozlozeni.Ostrov(1).SequenceEqual(KamenRozlozeni.Ostrov(1)), "ostrov ze seedu 1 je deterministický");
        T.Je(!KamenRozlozeni.Ostrov(1).SequenceEqual(KamenRozlozeni.Ostrov(2)), "jiný seed změní tvar ostrova");

        var a = KamenRozlozeni.Rozloz(ostrov, 1);
        var b = KamenRozlozeni.Rozloz(ostrov, 1);
        T.Je(a.Count == b.Count && a.SequenceEqual(b), $"rozložení seed 1 je bitově stejné ({a.Count} kamenů)");
        var c = KamenRozlozeni.Rozloz(ostrov, 2);
        T.Je(c.Count > 0 && !a.SequenceEqual(c), "jiný seed změní rozložení");
        T.Je(a.Count <= obn && a.Count > obn * 0.5, $"kamenů {a.Count} ≤ obnažených {obn} (slučování 2×1)");
        T.Je(a.All(u => KamenRozlozeni.Obnazena(ostrov, u.X, u.Y, u.Z)), "každý kámen stojí na obnažené buňce");
        T.Je(a.All(u => u.Spicaty == (!KamenRozlozeni.Plna(ostrov, u.X, u.Y - 1, u.Z) && u.Y <= 2)),
            "špičatý jen dole (y ≤ 2) a jen když pod buňkou není soused");
        T.Je(a.Where(u => u.Y >= 3).All(u => !u.Spicaty), "boky nad y=2 jsou kvádry, ne krápníky");
        T.Je(a.Any(u => u.Spicaty) && a.Any(u => !u.Spicaty), "jsou špičaté i obyčejné kameny");
        T.Je(a.Any(u => u.SirkaBunek == 2) && a.Any(u => u.SirkaBunek == 1), "jsou sloučené lavice i jednotlivé kameny");
        T.Je(a.All(u => u.Textura is >= 0 and <= 2 && u.Tvar is >= 0 and < KamenTvar.Pocet), "textura 0–2, tvar 0–7");

        // zahrabaná buňka nemá kámen: plná kostka, vnitřek 1,1,1
        var plna = VoxelSit.PlnaKostka();
        var rp = KamenRozlozeni.Rozloz(plna, 1, slucovat: false);
        T.Je(rp.Count == KamenRozlozeni.PocetObnazenych(plna), "plná kostka: kamenů = obnažených (bez slučování)");
        T.Je(rp.All(u => u.X is 0 or 7 || u.Y is 0 or 7 || u.Z is 0 or 7), "uvnitř plné kostky žádný kámen");

        var bezSluc = KamenRozlozeni.Rozloz(ostrov, 1, slucovat: false);
        T.Je(bezSluc.Count == obn && bezSluc.All(u => u.SirkaBunek == 1), "bez slučování: 1 kámen na obnaženou buňku");
    }

    static bool StejnaSit(SitKamen a, SitKamen b)
    {
        if (a.Vrcholy.Length != b.Vrcholy.Length || a.Indexy.Length != b.Indexy.Length) return false;
        for (int i = 0; i < a.Vrcholy.Length; i++)
            if (a.Vrcholy[i] != b.Vrcholy[i]) return false;
        return a.Indexy.SequenceEqual(b.Indexy);
    }
}
