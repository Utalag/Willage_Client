using System.Collections.Generic;
using Godot;

namespace WillagePrototyp.Koncepty.HraVegetace;

/// <summary>Jednoduché low-poly meshe (vertex barva) pro MultiMesh — bez .glb.</summary>
public static class VegetaceMeshe
{
    public static ArrayMesh Listnac()
    {
        var b = new Stavitel();
        b.Valec(0.18f, 1.25f, 0f, 6, new Color(0.48f, 0.32f, 0.22f), new Color(0.40f, 0.26f, 0.16f));
        b.Koruna(new Vector3(0, 1.55f, 0), 0.85f, new Color(0.45f, 0.72f, 0.32f));
        b.Koruna(new Vector3(0.35f, 1.85f, 0.15f), 0.62f, new Color(0.55f, 0.80f, 0.38f));
        b.Koruna(new Vector3(-0.28f, 1.75f, -0.22f), 0.58f, new Color(0.38f, 0.64f, 0.28f));
        return b.Hotovo();
    }

    public static ArrayMesh Jehlicnan()
    {
        var b = new Stavitel();
        b.Valec(0.14f, 1.05f, 0f, 6, new Color(0.42f, 0.28f, 0.18f), new Color(0.34f, 0.22f, 0.14f));
        b.Kuzel(0.95f, 1.05f, 0.85f, new Color(0.22f, 0.48f, 0.32f));
        b.Kuzel(0.72f, 1.70f, 0.90f, new Color(0.26f, 0.55f, 0.36f));
        b.Kuzel(0.45f, 2.40f, 0.95f, new Color(0.32f, 0.62f, 0.40f));
        return b.Hotovo();
    }

    public static ArrayMesh Ker()
    {
        var b = new Stavitel();
        b.Koruna(new Vector3(0, 0.38f, 0), 0.48f, new Color(0.36f, 0.62f, 0.30f));
        b.Koruna(new Vector3(0.28f, 0.42f, 0.12f), 0.38f, new Color(0.44f, 0.70f, 0.34f));
        b.Koruna(new Vector3(-0.22f, 0.40f, -0.16f), 0.36f, new Color(0.30f, 0.55f, 0.26f));
        return b.Hotovo();
    }

    public static ArrayMesh Kvetiny()
    {
        var b = new Stavitel();
        var stonek = new Color(0.35f, 0.58f, 0.28f);
        b.Valec(0.02f, 0.28f, 0f, 4, stonek, stonek);
        var bile = new Color(1.00f, 0.62f, 0.78f);
        var c = new Vector3(0, 0.30f, 0);
        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.Tau / 5f;
            var p1 = c + new Vector3(Mathf.Cos(a), 0.01f, Mathf.Sin(a)) * 0.10f;
            var p2 = c + new Vector3(Mathf.Cos(a + 0.7f), 0.01f, Mathf.Sin(a + 0.7f)) * 0.10f;
            b.Trojuhelnik(c + new Vector3(0, 0.04f, 0), p1, p2, bile);
        }
        return b.Hotovo();
    }

    sealed class Stavitel
    {
        readonly List<Vector3> _v = new();
        readonly List<Vector3> _n = new();
        readonly List<Color> _c = new();
        readonly List<int> _i = new();

        public void Trojuhelnik(Vector3 a, Vector3 b, Vector3 c, Color col)
        {
            var n = (b - a).Cross(c - a);
            if (n.LengthSquared() < 1e-12f) return;
            n = n.Normalized();
            int i = _v.Count;
            _v.Add(a); _v.Add(b); _v.Add(c);
            _n.Add(n); _n.Add(n); _n.Add(n);
            // vrch světlejší
            float s = Mathf.Clamp(0.75f + 0.35f * n.Y, 0.55f, 1.1f);
            var cc = new Color(col.R * s, col.G * s, col.B * s, 1);
            _c.Add(cc); _c.Add(cc); _c.Add(cc);
            _i.Add(i); _i.Add(i + 1); _i.Add(i + 2);
        }

        public void Valec(float r, float h, float y0, int seg, Color spodek, Color vrch)
        {
            for (int i = 0; i < seg; i++)
            {
                float a0 = i * Mathf.Tau / seg, a1 = (i + 1) * Mathf.Tau / seg;
                var p0 = new Vector3(Mathf.Cos(a0) * r, y0, Mathf.Sin(a0) * r);
                var p1 = new Vector3(Mathf.Cos(a1) * r, y0, Mathf.Sin(a1) * r);
                var q0 = p0 + new Vector3(0, h, 0);
                var q1 = p1 + new Vector3(0, h, 0);
                Trojuhelnik(p0, p1, q1, spodek);
                Trojuhelnik(p0, q1, q0, vrch);
            }
        }

        public void Kuzel(float r, float y0, float h, Color col)
        {
            int seg = 7;
            var tip = new Vector3(0, y0 + h, 0);
            for (int i = 0; i < seg; i++)
            {
                float a0 = i * Mathf.Tau / seg, a1 = (i + 1) * Mathf.Tau / seg;
                var p0 = new Vector3(Mathf.Cos(a0) * r, y0, Mathf.Sin(a0) * r);
                var p1 = new Vector3(Mathf.Cos(a1) * r, y0, Mathf.Sin(a1) * r);
                Trojuhelnik(p0, p1, tip, col);
            }
        }

        public void Koruna(Vector3 stred, float r, Color col)
        {
            // osmistěn (low-poly „koule“)
            var px = stred + new Vector3(r, 0, 0);
            var mx = stred + new Vector3(-r, 0, 0);
            var py = stred + new Vector3(0, r, 0);
            var my = stred + new Vector3(0, -r * 0.7f, 0);
            var pz = stred + new Vector3(0, 0, r);
            var mz = stred + new Vector3(0, 0, -r);
            Trojuhelnik(py, px, pz, col);
            Trojuhelnik(py, pz, mx, col);
            Trojuhelnik(py, mx, mz, col);
            Trojuhelnik(py, mz, px, col);
            Trojuhelnik(my, pz, px, col);
            Trojuhelnik(my, mx, pz, col);
            Trojuhelnik(my, mz, mx, col);
            Trojuhelnik(my, px, mz, col);
        }

        public ArrayMesh Hotovo()
        {
            var a = new Godot.Collections.Array();
            a.Resize((int)Mesh.ArrayType.Max);
            a[(int)Mesh.ArrayType.Vertex] = _v.ToArray();
            a[(int)Mesh.ArrayType.Normal] = _n.ToArray();
            a[(int)Mesh.ArrayType.Color] = _c.ToArray();
            a[(int)Mesh.ArrayType.Index] = _i.ToArray();
            var mesh = new ArrayMesh();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, a);
            return mesh;
        }
    }
}
