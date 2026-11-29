namespace Willage.Gen.Api.Ilustrace;

/// <summary>Gen-UI 9: obarvení výřezu do RGBA bajtů (N·M·4) – bez Godotu, Godot z nich jen složí obrázek. Tmavě zelená paleta, stínování ze severozápadu.</summary>
public static class VyrezRender
{
    static readonly (float t, uint c)[] Hypso = { (0f, 0x2A5A3A), (0.4f, 0x6FA55A), (0.7f, 0xB59C5E), (1f, 0xF1F1E6) };
    static readonly (float t, uint c)[] Teplo = { (-20f, 0x3B4CC0), (0f, 0x9DB8E8), (12f, 0xF2E8C8), (35f, 0xC0392B) };

    static (float r, float g, float b) Rgb(uint c) => (((c >> 16) & 255) / 255f, ((c >> 8) & 255) / 255f, (c & 255) / 255f);
    static (float r, float g, float b) Mix((float r, float g, float b) a, (float r, float g, float b) b, float t) => (a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t);

    static (float r, float g, float b) Stupnice((float t, uint c)[] s, float t)
    {
        if (t <= s[0].t) return Rgb(s[0].c);
        for (int i = 1; i < s.Length; i++) if (t <= s[i].t) return Mix(Rgb(s[i - 1].c), Rgb(s[i].c), (t - s[i - 1].t) / (s[i].t - s[i - 1].t));
        return Rgb(s[^1].c);
    }

    /// <summary>Světlost 0.6..1.4 podle sklonu k severozápadu.</summary>
    public static float Stin(Vyrez v, int x, int y)
    {
        float Vys(int xx, int yy) => v.H[v.Index(Math.Clamp(xx, 0, v.N - 1), Math.Clamp(yy, 0, v.M - 1))];
        float dx = Vys(x + 1, y) - Vys(x - 1, y), dy = Vys(x, y + 1) - Vys(x, y - 1), rozsah = Math.Max(v.Hmax - v.Hmin, 1e-3f);
        return 1 + Math.Clamp((-dx - dy) / (2 * rozsah) * 7, -0.4f, 0.4f);
    }

    public static (float r, float g, float b) Barva(Vyrez v, int x, int y)
    {
        int i = v.Index(x, y); float rozsah = Math.Max(v.Hmax - v.Hmin, 1e-3f), t = Math.Clamp((v.H[i] - v.Hmin) / rozsah, 0, 1);
        (float r, float g, float b) c;
        bool more = v.JeMore(i);
        switch (v.Rezim)
        {
            case RezimBarev.Trida:
                if (v.T[i] >= v.Paleta.Length) return (0.1f, 0.15f, 0.13f);
                c = Rgb(v.Paleta[v.T[i]]);
                if (v.Stin) { float s = Stin(v, x, y); c = (c.r * s, c.g * s, c.b * s); }
                return c;
            case RezimBarev.Srazky: c = Mix(Rgb(0xC9B27A), Rgb(0x2F7FC0), Math.Clamp(v.Q[i], 0, 1)); break;
            case RezimBarev.Teplota: c = more ? Rgb(0x1F4E79) : Stupnice(Teplo, v.Q[i]); break;
            default: c = more ? Mix(Rgb(0x1F4E79), Rgb(0x4C93BF), Math.Clamp(1 - (v.Hladina - v.H[i]) / (rozsah * 0.35f), 0, 1)) : Stupnice(Hypso, t); break;
        }
        if (v.Rezim == RezimBarev.Voda) c = Mix((c.r * 0.45f, c.g * 0.45f, c.b * 0.45f), Rgb(0x3FA9F5), Math.Clamp(v.Q[i], 0, 1));
        if (v.Rezim == RezimBarev.Vyska && v.Q[i] > 0) c = Mix(c, Rgb(0x3FA9F5), Math.Clamp(v.Q[i], 0, 1) * 0.95f);
        if (v.Rezim == RezimBarev.Znacka && v.Q[i] > 0) c = Mix(c, Rgb(0xF59A3F), Math.Clamp(v.Q[i], 0, 1) * 0.85f);
        if (!more) { float s = Stin(v, x, y); c = (c.r * s, c.g * s, c.b * s); }
        return c;
    }

    /// <summary>RGBA bajty výřezu (řádek po řádku).</summary>
    public static byte[] Rgba(Vyrez v)
    {
        var b = new byte[v.N * v.M * 4];
        for (int y = 0; y < v.M; y++)
            for (int x = 0; x < v.N; x++)
            {
                var (r, g, bl) = Barva(v, x, y); int o = (y * v.N + x) * 4;
                b[o] = (byte)Math.Clamp((int)(r * 255), 0, 255); b[o + 1] = (byte)Math.Clamp((int)(g * 255), 0, 255); b[o + 2] = (byte)Math.Clamp((int)(bl * 255), 0, 255); b[o + 3] = 255;
            }
        return b;
    }

    /// <summary>
    /// Izometrický blok výškové mapy (pohled „izo“): sloupce od zadní hrany, vršek barvou buňky, boky tmavší; pod hladinou moře plochá voda.
    /// Vrací RGBA bajty a rozměry; pozadí je průhledné.
    /// </summary>
    public static (byte[] rgba, int w, int h) Izo(Vyrez v, double vyskaPx = 38)
    {
        int w = (v.N + v.M) * 2 + 4, vk = (int)vyskaPx, hh = (v.N + v.M) + vk + 6;
        var b = new byte[w * hh * 4]; double rozsah = Math.Max(v.Hmax - v.Hmin, 1e-3);
        void Bod(int x, int y, (float r, float g, float b) c)
        {
            if (x < 0 || y < 0 || x >= w || y >= hh) return; int o = (y * w + x) * 4;
            b[o] = (byte)Math.Clamp((int)(c.r * 255), 0, 255); b[o + 1] = (byte)Math.Clamp((int)(c.g * 255), 0, 255); b[o + 2] = (byte)Math.Clamp((int)(c.b * 255), 0, 255); b[o + 3] = 255;
        }
        for (int y = 0; y < v.M; y++)
            for (int x = 0; x < v.N; x++)
            {
                int i = v.Index(x, y); float vys = float.IsNaN(v.Hladina) ? v.H[i] : Math.Max(v.H[i], v.Hladina);
                int sx = (x - y + v.M) * 2 + 2, vrch = (int)((vys - v.Hmin) / rozsah * (vk - 4)), sy = (x + y) + vk - vrch, zakl = (x + y) + vk;
                var c = Barva(v, x, y);
                for (int dx = 0; dx < 2; dx++)
                {
                    Bod(sx + dx, sy, c); Bod(sx + dx, sy + 1, c);
                    for (int yy = sy + 2; yy <= zakl + 1; yy++) Bod(sx + dx, yy, (c.r * 0.55f, c.g * 0.55f, c.b * 0.55f));
                }
            }
        return (b, w, hh);
    }
}
