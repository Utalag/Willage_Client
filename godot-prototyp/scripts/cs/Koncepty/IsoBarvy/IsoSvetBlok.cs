using System;
using System.Diagnostics;
using Godot;
using Willage.Gen.Data;
using Willage.Gen.Geologie;
using Willage.Gen.Svet;
using Willage.Koncepty;

namespace WillagePrototyp.Koncepty.IsoBarvy;

/// <summary>MeshInstance: vzorkuje startovní 128 m blok z GeologieCs a sestaví greedy síť barevných stěn.</summary>
public partial class IsoSvetBlok : MeshInstance3D
{
    public const string ShaderCesta = "res://shaders/koncepty/iso_barvy_vrstev.gdshader";

    [Export] public int Seed { get; set; } = 49;
    [Export] public float KrokM { get; set; } = 0.5f;
    [Export] public int BlokIx { get; set; } = 14;
    [Export] public int BlokIy { get; set; } = 14;

    public IsoSvetMrizka? Mrizka { get; private set; }
    public IsoSvetSit? Posledni { get; private set; }
    public double CasVzorkuMs { get; private set; }
    public double CasSiteMs { get; private set; }
    public double CasGeoCtorMs { get; private set; }
    public double HladinaMore { get; private set; }
    public float RozmerM => (Mrizka?.Nx ?? 0) * (Mrizka?.KrokM ?? KrokM);

    public void Sestav()
    {
        var data = new DataSveta(ProjectSettings.GlobalizePath("res://data"));
        var p = new ParametrySveta { Seed = Seed };
        var sw = Stopwatch.StartNew();
        var geo = new GeologieCs(p, data);
        CasGeoCtorMs = sw.Elapsed.TotalMilliseconds;
        HladinaMore = geo.HladinaMore;
        // první sloupec zkompiluje GEO2
        float x0 = (float)(BlokIx * p.BlokM), z0 = (float)(BlokIy * p.BlokM);
        geo.Sloupec(x0 + 0.125, z0 + 0.125);
        int n = Mathf.Max(1, Mathf.RoundToInt((float)(p.BlokM / KrokM)));
        sw.Restart();
        Mrizka = IsoSvetVzorek.VzorkujParalelne(n, n, KrokM, x0, z0, geo.HladinaMore, () =>
        {
            var g2 = geo.Klon();
            return (x, y) => g2.Sloupec(x, y);
        });
        CasVzorkuMs = sw.Elapsed.TotalMilliseconds;
        sw.Restart();
        Posledni = IsoSvetSit.Sestav(Mrizka);
        CasSiteMs = sw.Elapsed.TotalMilliseconds;
        Mesh = SitNaMesh(Posledni);
        MaterialOverride = Material();
        Position = Vector3.Zero;
    }

    public static ArrayMesh SitNaMesh(IsoSvetSit st)
    {
        var verts = new Vector3[st.Vrcholy.Length];
        var norms = new Vector3[st.Vrcholy.Length];
        var cols = new Color[st.Vrcholy.Length];
        for (int i = 0; i < st.Vrcholy.Length; i++)
        {
            var v = st.Vrcholy[i];
            verts[i] = new Vector3(v.X, v.Y, v.Z);
            norms[i] = new Vector3(v.Nx, v.Ny, v.Nz);
            cols[i] = new Color(v.R, v.G, v.B, v.A);
        }
        var a = new Godot.Collections.Array();
        a.Resize((int)Mesh.ArrayType.Max);
        a[(int)Mesh.ArrayType.Vertex] = verts;
        a[(int)Mesh.ArrayType.Normal] = norms;
        a[(int)Mesh.ArrayType.Color] = cols;
        a[(int)Mesh.ArrayType.Index] = st.Indexy;
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, a);
        return mesh;
    }

    static ShaderMaterial Material()
    {
        var mat = new ShaderMaterial();
        mat.Shader = GD.Load<Shader>(ShaderCesta);
        return mat;
    }
}
