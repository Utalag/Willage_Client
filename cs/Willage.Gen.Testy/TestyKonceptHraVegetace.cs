using Willage.Koncepty.Hra;

namespace Willage.Gen.Testy;

/// <summary>Rovný terén a deterministické rozmístění vegetace (bez Godotu).</summary>
public static class TestyKonceptHraVegetace
{
    public static void Spust()
    {
        T.Sekce("koncept hra-vegetace: terén a rozmístění");

        var t = new TerenRovina();
        T.Je(t.SirkaM == 256f && t.DelkaM == 256f, $"výchozí plocha 256×256 m ({t.SirkaM}×{t.DelkaM})");
        T.Je(t.VyskaV(0, 0) == 0f && t.VyskaV(100, 200) == 0f, "rovina má konstantní výšku 0");
        T.Je(t.JeNaPlose(0, 0) && t.JeNaPlose(256, 256) && t.JeNaPlose(128, 128), "rohy a střed jsou na ploše");
        T.Je(!t.JeNaPlose(-0.01f, 10) && !t.JeNaPlose(10, 256.01f), "mimo plochu JeNaPlose = false");
        var t2 = new TerenRovina(64, 32, vyskaM: 5, x0: 10, z0: 20);
        T.Je(t2.VyskaV(11, 21) == 5f && t2.JeNaPlose(10, 20) && !t2.JeNaPlose(9.9f, 20), "vlastní rozměr, výška a počátek");
        T.Je(Math.Abs(t2.StredX - 42) < 1e-5f && Math.Abs(t2.StredZ - 36) < 1e-5f, "střed plochy");

        try { _ = new TerenRovina(0, 10); T.Je(false, "nulová šířka má hodit výjimku"); }
        catch (ArgumentOutOfRangeException) { T.Je(true, "nulová šířka hodí ArgumentOutOfRangeException"); }

        var p = new ParametryVegetace { Seed = 7 };
        var a = VegetaceRozlozeni.Rozmist(t, p);
        var b = VegetaceRozlozeni.Rozmist(t, p);
        T.Je(a.Count == b.Count && a.Count > 0, $"stejný seed dává stejný počet rostlin ({a.Count})");
        T.Je(Stejne(a, b), "stejný seed dává stejné rostliny (druh, pozice, měřítko, yaw, fáze)");

        var c = VegetaceRozlozeni.Rozmist(t, new ParametryVegetace { Seed = 8 });
        T.Je(!Stejne(a, c), "jiný seed dává jiné rozmístění");

        foreach (var druh in Enum.GetValues<DruhVegetace>())
        {
            int n = a.Count(r => r.Druh == druh);
            T.Je(n > 0, $"{druh} je zastoupený ({n})");
        }

        T.Je(a.All(r => t.JeNaPlose(r.X, r.Z)), "všechny rostliny leží na ploše");
        T.Je(a.All(r => Math.Abs(r.Y - t.VyskaV(r.X, r.Z)) < 1e-5f), "Y rostliny = výška terénu");
        T.Je(a.Any(r => r.Faze == FazeRustu.Sazenice) && a.Any(r => r.Faze == FazeRustu.Dospely),
            "jsou zastoupené sazenice i dospělí");
        T.Je(a.All(r => r.Meritko > 0.2f && r.Meritko < 2f), "měřítka jsou v rozumném rozsahu");

        T.Je(MinVzdalenost(a, DruhVegetace.Listnac, DruhVegetace.Jehlicnan) >= p.MinVzdalenostStromM - 1e-3f,
            $"stromy drží min. {p.MinVzdalenostStromM} m (min {MinVzdalenost(a, DruhVegetace.Listnac, DruhVegetace.Jehlicnan):F2})");
        T.Je(MinVzdalenost(a, DruhVegetace.Ker) >= p.MinVzdalenostKerM - 1e-3f,
            $"keře drží min. {p.MinVzdalenostKerM} m");
        T.Je(MinVzdalenost(a, DruhVegetace.Kvetiny) >= p.MinVzdalenostKvetM - 1e-3f,
            $"květiny drží min. {p.MinVzdalenostKvetM} m");

        // shluky: medián vzdálenosti stromu k nejbližšímu jinému stromu je výrazně menší
        // než kdyby byly rovnoměrně po 256 m (hrubý odhad ~20 m+). Ve shluku čekáme typicky < 12 m.
        var stromy = a.Where(r => r.Druh is DruhVegetace.Listnac or DruhVegetace.Jehlicnan).ToList();
        T.Je(stromy.Count >= 20, $"stromů je dost na shluky ({stromy.Count})");
        var nejbliz = new List<float>(stromy.Count);
        for (int i = 0; i < stromy.Count; i++)
        {
            float m = 999f;
            for (int j = 0; j < stromy.Count; j++)
                if (i != j) m = Math.Min(m, Dist(stromy[i], stromy[j]));
            nejbliz.Add(m);
        }
        nejbliz.Sort();
        float median = nejbliz[nejbliz.Count / 2];
        T.Je(median < 12f, $"shluky: medián vzdálenosti k nejbližšímu stromu {median:F2} m < 12 m");

        // malá plocha: nesmí spadnout, rostliny zůstanou na ploše
        var mala = new TerenRovina(32, 32);
        var naMale = VegetaceRozlozeni.Rozmist(mala, new ParametryVegetace { Seed = 1, OkrajM = 2 });
        T.Je(naMale.All(r => mala.JeNaPlose(r.X, r.Z)), $"i na 32×32 m jsou rostliny na ploše ({naMale.Count})");
    }

    static bool Stejne(IReadOnlyList<Rostlina> a, IReadOnlyList<Rostlina> b)
    {
        if (a.Count != b.Count) return false;
        for (int i = 0; i < a.Count; i++)
        {
            if (a[i] != b[i]) return false;
        }
        return true;
    }

    static float Dist(Rostlina a, Rostlina b)
    {
        float dx = a.X - b.X, dz = a.Z - b.Z;
        return MathF.Sqrt(dx * dx + dz * dz);
    }

    static float MinVzdalenost(IReadOnlyList<Rostlina> vse, DruhVegetace druh, DruhVegetace? druh2 = null)
    {
        var s = vse.Where(r => r.Druh == druh || (druh2 is { } d && r.Druh == d)).ToList();
        float min = float.MaxValue;
        for (int i = 0; i < s.Count; i++)
        for (int j = i + 1; j < s.Count; j++)
            min = Math.Min(min, Dist(s[i], s[j]));
        return min;
    }
}
