namespace Willage.Gen.Api.Ilustrace;

/// <summary>Gen-UI 9: deterministický základní terén výřezů (hodnotový šum, bez náhody): stejný seed = stejný výřez, takže rozdíl před/po je jen účinek parametrů.</summary>
public static class ReferencniTeren
{
    public static float Hash(int x, int y, int seed)
    {
        unchecked
        {
            uint h = (uint)(x * 374761393) + (uint)(y * 668265263) + (uint)(seed * 1442695041);
            h = (h ^ (h >> 13)) * 1274126177u; h ^= h >> 16;
            return (h & 0xFFFFFF) / (float)0x1000000;
        }
    }

    public static double Dist(double a, double b) => System.Math.Sqrt(a * a + b * b);

    static float Hlad(float t) => t * t * (3 - 2 * t);

    /// <summary>Hodnotový šum 0..1 v bodě (x, y) – souřadnice v „periodách“.</summary>
    public static float Sum(float x, float y, int seed)
    {
        int xi = (int)System.MathF.Floor(x), yi = (int)System.MathF.Floor(y);
        float fx = Hlad(x - xi), fy = Hlad(y - yi);
        float a = Hash(xi, yi, seed), b = Hash(xi + 1, yi, seed), c = Hash(xi, yi + 1, seed), d = Hash(xi + 1, yi + 1, seed);
        return (a + (b - a) * fx) + ((c + (d - c) * fx) - (a + (b - a) * fx)) * fy;
    }

    /// <summary>Fraktální součet oktáv, výsledek přibližně 0..1 (nenormalizovaný – amplituda parametrů se tak projeví).</summary>
    public static float Fbm(float x, float y, int seed, int oktav = 4)
    {
        float s = 0, a = 0.5f, n = 0;
        for (int o = 0; o < oktav; o++) { s += a * Sum(x, y, seed + o * 17); n += a; x *= 2; y *= 2; a *= 0.5f; }
        return s / n;
    }

    public static float Smoothstep(float a, float b, float x) { if (a == b) return x < a ? 0 : 1; return Hlad(System.Math.Clamp((x - a) / (b - a), 0f, 1f)); }

    /// <summary>Pole n × m normalizované na 0..1 (min–max), pevný tvar pro eroze apod.</summary>
    public static float[] Zaklad(int n, int m, int seed, float perioda = 3f, int oktav = 4)
    {
        var h = new float[n * m]; float lo = float.MaxValue, hi = float.MinValue;
        for (int y = 0; y < m; y++) for (int x = 0; x < n; x++)
        { float v = Fbm(x * perioda / n, y * perioda / m, seed, oktav); h[y * n + x] = v; lo = System.MathF.Min(lo, v); hi = System.MathF.Max(hi, v); }
        for (int i = 0; i < h.Length; i++) h[i] = (h[i] - lo) / (hi - lo);
        return h;
    }
}
