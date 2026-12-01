namespace Willage.Koncepty.Hra;

/// <summary>
/// Deterministické rozmístění rostlin na <see cref="ITeren"/>.
/// Stromy ve shlucích + několik solitérů, keře rozptýlené, květiny v záhonech.
/// </summary>
public static class VegetaceRozlozeni
{
    public static IReadOnlyList<Rostlina> Rozmist(ITeren teren, ParametryVegetace? p = null)
    {
        p ??= new ParametryVegetace();
        var rng = new VegetaceRng(p.Seed);
        var outList = new List<Rostlina>(p.Keru + p.Kvetin + 200);
        var stromy = new List<(float X, float Z)>();
        var kere = new List<(float X, float Z)>();
        var kvety = new List<(float X, float Z)>();

        // 1) středy shluků (listnáče a jehličnany zvlášť, středy od sebe)
        var stredy = new List<(float X, float Z, DruhVegetace Druh)>();
        UmistiStredy(teren, p, ref rng, stredy, DruhVegetace.Listnac, p.ShlukuListnac);
        UmistiStredy(teren, p, ref rng, stredy, DruhVegetace.Jehlicnan, p.ShlukuJehlicnan);

        foreach (var s in stredy)
        {
            int n = rng.RozsahInt(p.StromuVeShlukuOd, p.StromuVeShlukuDo);
            for (int i = 0; i < n; i++)
            {
                if (!ZkusBod(teren, p, ref rng, s.X, s.Z, p.PolomerShlukuM, p.MinVzdalenostStromM, stromy, out float x, out float z))
                    continue;
                stromy.Add((x, z));
                outList.Add(Nova(teren, s.Druh, x, z, ref rng, soliter: false));
            }
        }

        PridejSolitery(teren, p, ref rng, outList, stromy, DruhVegetace.Listnac, p.SoliteruListnac);
        PridejSolitery(teren, p, ref rng, outList, stromy, DruhVegetace.Jehlicnan, p.SoliteruJehlicnan);

        // 2) keře: rozptyl, ne přes kmeny stromů
        for (int i = 0; i < p.Keru; i++)
        {
            if (!ZkusBodVolny(teren, p, ref rng, p.MinVzdalenostKerM, kere, p.MinVzdalenostKerM * 0.7f, stromy, out float x, out float z))
                continue;
            kere.Add((x, z));
            outList.Add(Nova(teren, DruhVegetace.Ker, x, z, ref rng, soliter: true));
        }

        // 3) květiny v záhonech
        var kvetStredy = new List<(float X, float Z)>();
        for (int i = 0; i < p.SklukuKvetin; i++)
        {
            if (!NahodnyBod(teren, p, ref rng, out float sx, out float sz)) continue;
            kvetStredy.Add((sx, sz));
        }
        int naZahon = Math.Max(1, p.Kvetin / Math.Max(1, kvetStredy.Count));
        foreach (var ks in kvetStredy)
        {
            for (int i = 0; i < naZahon; i++)
            {
                if (!ZkusBod(teren, p, ref rng, ks.X, ks.Z, p.PolomerKvetinovehoSklukuM, p.MinVzdalenostKvetM, kvety, out float x, out float z))
                    continue;
                kvety.Add((x, z));
                outList.Add(Nova(teren, DruhVegetace.Kvetiny, x, z, ref rng, soliter: true));
            }
        }

        return outList;
    }

    static void UmistiStredy(ITeren t, ParametryVegetace p, ref VegetaceRng rng,
        List<(float X, float Z, DruhVegetace Druh)> stredy, DruhVegetace druh, int pocet)
    {
        float minMezi = p.PolomerShlukuM * 1.6f;
        var jen = stredy.Select(s => (s.X, s.Z)).ToList();
        for (int i = 0; i < pocet; i++)
        {
            if (!ZkusBodVolny(t, p, ref rng, minMezi, jen, 0, [], out float x, out float z, pokusu: 80))
                continue;
            stredy.Add((x, z, druh));
            jen.Add((x, z));
        }
    }

    static void PridejSolitery(ITeren t, ParametryVegetace p, ref VegetaceRng rng,
        List<Rostlina> outList, List<(float X, float Z)> stromy, DruhVegetace druh, int pocet)
    {
        for (int i = 0; i < pocet; i++)
        {
            if (!ZkusBodVolny(t, p, ref rng, p.MinVzdalenostStromM, stromy, 0, [], out float x, out float z))
                continue;
            stromy.Add((x, z));
            outList.Add(Nova(t, druh, x, z, ref rng, soliter: true));
        }
    }

    static Rostlina Nova(ITeren t, DruhVegetace druh, float x, float z, ref VegetaceRng rng, bool soliter)
    {
        var u = rng.Next01();
        var faze = u < 0.08f ? FazeRustu.Sazenice : u < 0.28f ? FazeRustu.Mlady : FazeRustu.Dospely;
        float mer = faze switch
        {
            FazeRustu.Sazenice => rng.Rozsah(0.35f, 0.50f),
            FazeRustu.Mlady => rng.Rozsah(0.60f, 0.80f),
            _ => rng.Rozsah(0.90f, 1.20f),
        };
        if (soliter && druh is DruhVegetace.Listnac or DruhVegetace.Jehlicnan && faze == FazeRustu.Dospely)
            mer = rng.Rozsah(1.05f, 1.30f);
        if (druh == DruhVegetace.Ker) mer *= rng.Rozsah(0.85f, 1.15f);
        if (druh == DruhVegetace.Kvetiny) mer = rng.Rozsah(0.70f, 1.20f);
        return new Rostlina(druh, x, t.VyskaV(x, z), z, mer, rng.Rozsah(0f, MathF.Tau), faze);
    }

    static bool NahodnyBod(ITeren t, ParametryVegetace p, ref VegetaceRng rng, out float x, out float z)
    {
        float o = p.OkrajM;
        if (t.SirkaM <= 2 * o || t.DelkaM <= 2 * o)
        {
            x = t.X0 + t.SirkaM * 0.5f;
            z = t.Z0 + t.DelkaM * 0.5f;
            return t.JeNaPlose(x, z);
        }
        x = rng.Rozsah(t.X0 + o, t.X0 + t.SirkaM - o);
        z = rng.Rozsah(t.Z0 + o, t.Z0 + t.DelkaM - o);
        return true;
    }

    static bool ZkusBod(ITeren t, ParametryVegetace p, ref VegetaceRng rng,
        float cx, float cz, float polomer, float minDist, List<(float X, float Z)> existujici,
        out float x, out float z, int pokusu = 40)
    {
        for (int i = 0; i < pokusu; i++)
        {
            float a = rng.Rozsah(0f, MathF.Tau);
            float r = MathF.Sqrt(rng.Next01()) * polomer;
            x = cx + MathF.Cos(a) * r;
            z = cz + MathF.Sin(a) * r;
            if (!Uvnitř(t, p, x, z)) continue;
            if (Blizko(existujici, x, z, minDist)) continue;
            return true;
        }
        x = 0; z = 0;
        return false;
    }

    static bool ZkusBodVolny(ITeren t, ParametryVegetace p, ref VegetaceRng rng,
        float minDist, List<(float X, float Z)> vlastni, float minCizi, List<(float X, float Z)> cizi,
        out float x, out float z, int pokusu = 50)
    {
        for (int i = 0; i < pokusu; i++)
        {
            if (!NahodnyBod(t, p, ref rng, out x, out z)) continue;
            if (Blizko(vlastni, x, z, minDist)) continue;
            if (minCizi > 0 && Blizko(cizi, x, z, minCizi)) continue;
            return true;
        }
        x = 0; z = 0;
        return false;
    }

    static bool Uvnitř(ITeren t, ParametryVegetace p, float x, float z) =>
        x >= t.X0 + p.OkrajM && x <= t.X0 + t.SirkaM - p.OkrajM
        && z >= t.Z0 + p.OkrajM && z <= t.Z0 + t.DelkaM - p.OkrajM
        && t.JeNaPlose(x, z);

    static bool Blizko(List<(float X, float Z)> body, float x, float z, float min)
    {
        float min2 = min * min;
        for (int i = 0; i < body.Count; i++)
        {
            float dx = body[i].X - x, dz = body[i].Z - z;
            if (dx * dx + dz * dz < min2) return true;
        }
        return false;
    }

    public static IReadOnlyList<Rostlina> JenDruh(IReadOnlyList<Rostlina> vse, DruhVegetace druh) =>
        vse.Where(r => r.Druh == druh).ToList();
}
