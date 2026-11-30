using System.Numerics;

namespace Willage.Koncepty;

/// <summary>Vrchol kamene (místní prostor, střed v počátku; Y nahoru). Barva = stínování stěny.</summary>
public readonly record struct VrcholKamen(
    float X, float Y, float Z,
    float Nx, float Ny, float Nz,
    float R, float G, float B);

/// <summary>Jedna síť kamene (sražený kvádr nebo špičatý spodní kus).</summary>
public sealed class SitKamen
{
    public VrcholKamen[] Vrcholy { get; init; } = [];
    public int[] Indexy { get; init; } = [];
}

/// <summary>
/// Procedurální tvary kamenů bez Godotu. 6 sražených kvádrů (0–5) a 2 špičaté (6–7),
/// nepravidelnost je zapečená z indexu tvaru. Jednotkový prostor: kvádr v [−0,5, 0,5]³,
/// špičatý přesahuje dolů (y &lt; −0,5).
/// </summary>
public static class KamenTvar
{
    public const int Kvadru = 6;
    public const int Spicatych = 2;
    public const int Pocet = Kvadru + Spicatych;

    public static bool JeSpicaty(int tvar) => tvar >= Kvadru;

    public static SitKamen Tvar(int i)
    {
        if ((uint)i >= Pocet) throw new ArgumentOutOfRangeException(nameof(i));
        return JeSpicaty(i) ? Spicaty(i - Kvadru) : Kvad(i);
    }

    public static IReadOnlyList<SitKamen> Vsechny()
    {
        var s = new SitKamen[Pocet];
        for (int i = 0; i < Pocet; i++) s[i] = Tvar(i);
        return s;
    }

    internal static float Hash01(int a, int b, int c)
    {
        int v = (a * 73856093) ^ (b * 19349663) ^ (c * 83492791);
        v = (v ^ (v >> 13)) * 1274126177;
        v ^= v >> 16;
        return (v & 0xFFFFFF) / 16777216f;
    }

    static float Mix(int tvar, int k, float a, float b) => a + (b - a) * Hash01(tvar, k, 91);

    static SitKamen Kvad(int tvar)
    {
        float sx = Mix(tvar, 1, 0.40f, 0.47f);
        float sy = Mix(tvar, 2, 0.36f, 0.46f);
        float sz = Mix(tvar, 3, 0.40f, 0.47f);
        if (tvar == 4) { sx = 0.48f; sy = 0.32f; sz = 0.44f; } // plošší „lavice“
        if (tvar == 5) { sx = 0.36f; sy = 0.47f; sz = 0.38f; } // vyšší užší
        float c = Mix(tvar, 4, 0.08f, 0.14f);
        c = Math.Min(c, Math.Min(sx, Math.Min(sy, sz)) * 0.45f);
        float jit = Mix(tvar, 5, 0.012f, 0.028f);
        return Sestaveni.SrazenyKval(sx, sy, sz, c, tvar, jit);
    }

    static SitKamen Spicaty(int varianta)
    {
        // kroužky: y, poloměr (v jednotkách buňky); špička dolů
        float[] ys = varianta == 0
            ? [0.42f, 0.08f, -0.35f, -0.85f, -1.30f]
            : [0.44f, 0.05f, -0.50f, -1.05f, -1.65f];
        float[] rs = varianta == 0
            ? [0.38f, 0.34f, 0.24f, 0.13f, 0.07f]
            : [0.36f, 0.30f, 0.20f, 0.10f, 0.06f];
        float tipY = varianta == 0 ? -1.55f : -1.95f;
        float bend = Mix(varianta + 6, 8, -0.08f, 0.08f);
        float bendZ = Mix(varianta + 6, 9, -0.08f, 0.08f);
        return Sestaveni.Jehla(ys, rs, tipY, varianta + 6, bend, bendZ);
    }

    static class Sestaveni
    {
        static Vector3 V(float x, float y, float z) => new(x, y, z);

        static Vector3 Jitter(Vector3 p, int seed, float amt)
        {
            if (amt <= 0) return p;
            float dx = (Hash01(seed, (int)MathF.Round(p.X * 1000), 11) - 0.5f) * 2 * amt;
            float dy = (Hash01(seed, (int)MathF.Round(p.Y * 1000), 22) - 0.5f) * 2 * amt;
            float dz = (Hash01(seed, (int)MathF.Round(p.Z * 1000), 33) - 0.5f) * 2 * amt;
            return p + new Vector3(dx, dy, dz);
        }

        static (float R, float G, float B) Barva(Vector3 n)
        {
            float t = 0.84f + 0.12f * MathF.Max(n.Y, 0) - 0.22f * MathF.Max(-n.Y, 0);
            // sražené / šikmé hrany trochu světlejší
            float hrana = 1 - MathF.Max(MathF.Abs(n.X), MathF.Max(MathF.Abs(n.Y), MathF.Abs(n.Z)));
            t = Math.Clamp(t + 0.08f * hrana, 0.55f, 1f);
            return (t, t * 0.99f, t * 0.96f);
        }

        static void Quad(List<VrcholKamen> vr, List<int> ix, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 n)
        {
            n = Vector3.Normalize(n);
            var cr = Vector3.Cross(b - a, d - a);
            if (Vector3.Dot(cr, n) < 0) (b, d) = (d, b);
            var (r, g, bl) = Barva(n);
            int i0 = vr.Count;
            foreach (var p in new[] { a, b, c, d })
                vr.Add(new VrcholKamen(p.X, p.Y, p.Z, n.X, n.Y, n.Z, r, g, bl));
            ix.Add(i0); ix.Add(i0 + 1); ix.Add(i0 + 2);
            ix.Add(i0); ix.Add(i0 + 2); ix.Add(i0 + 3);
        }

        static void Tri(List<VrcholKamen> vr, List<int> ix, Vector3 a, Vector3 b, Vector3 c, Vector3 n)
        {
            n = Vector3.Normalize(n);
            var cr = Vector3.Cross(b - a, c - a);
            if (Vector3.Dot(cr, n) < 0) (b, c) = (c, b);
            var (r, g, bl) = Barva(n);
            int i0 = vr.Count;
            foreach (var p in new[] { a, b, c })
                vr.Add(new VrcholKamen(p.X, p.Y, p.Z, n.X, n.Y, n.Z, r, g, bl));
            ix.Add(i0); ix.Add(i0 + 1); ix.Add(i0 + 2);
        }

        public static SitKamen SrazenyKval(float sx, float sy, float sz, float c, int seed, float jit)
        {
            var vr = new List<VrcholKamen>(80);
            var ix = new List<int>(120);
            Vector3 P(float x, float y, float z) => Jitter(V(x, y, z), seed, jit);

            // 6 vsazených stěn
            Quad(vr, ix, P(sx, -(sy - c), -(sz - c)), P(sx, -(sy - c), sz - c), P(sx, sy - c, sz - c), P(sx, sy - c, -(sz - c)), V(1, 0, 0));
            Quad(vr, ix, P(-sx, -(sy - c), sz - c), P(-sx, -(sy - c), -(sz - c)), P(-sx, sy - c, -(sz - c)), P(-sx, sy - c, sz - c), V(-1, 0, 0));
            Quad(vr, ix, P(-(sx - c), sy, -(sz - c)), P(sx - c, sy, -(sz - c)), P(sx - c, sy, sz - c), P(-(sx - c), sy, sz - c), V(0, 1, 0));
            Quad(vr, ix, P(-(sx - c), -sy, sz - c), P(sx - c, -sy, sz - c), P(sx - c, -sy, -(sz - c)), P(-(sx - c), -sy, -(sz - c)), V(0, -1, 0));
            Quad(vr, ix, P(-(sx - c), -(sy - c), sz), P(sx - c, -(sy - c), sz), P(sx - c, sy - c, sz), P(-(sx - c), sy - c, sz), V(0, 0, 1));
            Quad(vr, ix, P(sx - c, -(sy - c), -sz), P(-(sx - c), -(sy - c), -sz), P(-(sx - c), sy - c, -sz), P(sx - c, sy - c, -sz), V(0, 0, -1));

            // 12 sražených hran
            // +X+Y
            Quad(vr, ix, P(sx, sy - c, -(sz - c)), P(sx, sy - c, sz - c), P(sx - c, sy, sz - c), P(sx - c, sy, -(sz - c)), V(1, 1, 0));
            Quad(vr, ix, P(sx, -(sy - c), sz - c), P(sx, -(sy - c), -(sz - c)), P(sx - c, -sy, -(sz - c)), P(sx - c, -sy, sz - c), V(1, -1, 0));
            Quad(vr, ix, P(-sx, sy - c, sz - c), P(-sx, sy - c, -(sz - c)), P(-(sx - c), sy, -(sz - c)), P(-(sx - c), sy, sz - c), V(-1, 1, 0));
            Quad(vr, ix, P(-sx, -(sy - c), -(sz - c)), P(-sx, -(sy - c), sz - c), P(-(sx - c), -sy, sz - c), P(-(sx - c), -sy, -(sz - c)), V(-1, -1, 0));
            // ±X±Z
            Quad(vr, ix, P(sx, -(sy - c), sz - c), P(sx, sy - c, sz - c), P(sx - c, sy - c, sz), P(sx - c, -(sy - c), sz), V(1, 0, 1));
            Quad(vr, ix, P(sx, sy - c, -(sz - c)), P(sx, -(sy - c), -(sz - c)), P(sx - c, -(sy - c), -sz), P(sx - c, sy - c, -sz), V(1, 0, -1));
            Quad(vr, ix, P(-sx, sy - c, sz - c), P(-sx, -(sy - c), sz - c), P(-(sx - c), -(sy - c), sz), P(-(sx - c), sy - c, sz), V(-1, 0, 1));
            Quad(vr, ix, P(-sx, -(sy - c), -(sz - c)), P(-sx, sy - c, -(sz - c)), P(-(sx - c), sy - c, -sz), P(-(sx - c), -(sy - c), -sz), V(-1, 0, -1));
            // ±Y±Z
            Quad(vr, ix, P(-(sx - c), sy, sz - c), P(sx - c, sy, sz - c), P(sx - c, sy - c, sz), P(-(sx - c), sy - c, sz), V(0, 1, 1));
            Quad(vr, ix, P(sx - c, sy, -(sz - c)), P(-(sx - c), sy, -(sz - c)), P(-(sx - c), sy - c, -sz), P(sx - c, sy - c, -sz), V(0, 1, -1));
            Quad(vr, ix, P(sx - c, -sy, sz - c), P(-(sx - c), -sy, sz - c), P(-(sx - c), -(sy - c), sz), P(sx - c, -(sy - c), sz), V(0, -1, 1));
            Quad(vr, ix, P(-(sx - c), -sy, -(sz - c)), P(sx - c, -sy, -(sz - c)), P(sx - c, -(sy - c), -sz), P(-(sx - c), -(sy - c), -sz), V(0, -1, -1));

            // 8 rohů
            void Roh(float ex, float ey, float ez)
            {
                var px = P(ex * sx, ey * (sy - c), ez * (sz - c));
                var py = P(ex * (sx - c), ey * sy, ez * (sz - c));
                var pz = P(ex * (sx - c), ey * (sy - c), ez * sz);
                Tri(vr, ix, px, py, pz, V(ex, ey, ez));
            }
            foreach (var ex in new[] { -1f, 1f })
            foreach (var ey in new[] { -1f, 1f })
            foreach (var ez in new[] { -1f, 1f })
                Roh(ex, ey, ez);

            return new SitKamen { Vrcholy = [.. vr], Indexy = [.. ix] };
        }

        public static SitKamen Jehla(float[] ys, float[] rs, float tipY, int seed, float bendX, float bendZ)
        {
            var vr = new List<VrcholKamen>(80);
            var ix = new List<int>(120);
            const int S = 6; // šestiboký kmen, fazety
            Vector3 Ring(int k, int i)
            {
                float a = i * (MathF.PI * 2 / S) + Hash01(seed, k, 5) * 0.15f;
                float r = rs[k] * (0.88f + 0.24f * Hash01(seed, k, i + 40));
                float t = (ys[0] - ys[k]) / MathF.Max(ys[0] - tipY, 0.01f);
                return Jitter(V(MathF.Cos(a) * r + bendX * t, ys[k], MathF.Sin(a) * r + bendZ * t), seed, 0.015f);
            }
            // horní víko
            var top = new Vector3[S];
            for (int i = 0; i < S; i++) top[i] = Ring(0, i);
            var tc = V(bendX * 0, ys[0], 0);
            for (int i = 0; i < S; i++)
                Tri(vr, ix, tc, top[i], top[(i + 1) % S], V(0, 1, 0));
            // plášť mezi kroužky
            for (int k = 0; k < ys.Length - 1; k++)
            {
                for (int i = 0; i < S; i++)
                {
                    var a = Ring(k, i);
                    var b = Ring(k, (i + 1) % S);
                    var c = Ring(k + 1, (i + 1) % S);
                    var d = Ring(k + 1, i);
                    var n = Vector3.Cross(b - a, d - a);
                    if (n.LengthSquared() < 1e-10f) n = a;
                    Quad(vr, ix, a, b, c, d, n);
                }
            }
            // špička: střed posledního kroužku, jen y dolů — degenerované trojúhelníky odpadnou
            int last = ys.Length - 1;
            var lastRing = new Vector3[S];
            var tip = Vector3.Zero;
            for (int i = 0; i < S; i++) { lastRing[i] = Ring(last, i); tip += lastRing[i]; }
            tip /= S;
            tip = new Vector3(tip.X, tipY, tip.Z);
            for (int i = 0; i < S; i++)
            {
                var a = lastRing[i];
                var b = lastRing[(i + 1) % S];
                var n = Vector3.Cross(b - a, tip - a);
                if (n.LengthSquared() < 1e-10f) n = V(0, -1, 0);
                Tri(vr, ix, a, b, tip, n);
            }
            return new SitKamen { Vrcholy = [.. vr], Indexy = [.. ix] };
        }
    }
}
