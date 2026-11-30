using System.Collections.Generic;
using Godot;
using Willage.Koncepty;

namespace WillagePrototyp.Koncepty.Voxel;

/// <summary>Ostrov 8×8×8 z MultiMesh kamenů (jeden MultiMesh na tvar × texturu).</summary>
public partial class KamenyOstrov : Node3D
{
    public const string TexMasivni = "res://nastroje/koncepty/voxel-kameny/vapenec-masivni.png";
    public const string TexVrstveny = "res://nastroje/koncepty/voxel-kameny/vapenec-vrstveny.png";
    public const string TexLavicovy = "res://nastroje/koncepty/voxel-kameny/vapenec-lavicovy.png";
    public const string ShaderCesta = "res://shaders/koncepty/vapenec_triplanar.gdshader";

    [Export] public int Seed { get; set; } = 1;
    [Export] public bool Slucovat { get; set; } = true;
    [Export] public float BunkaM { get; set; } = VoxelSit.BunkaM;
    [Export] public float MetryNaOpakovani { get; set; } = 1.2f;
    [Export] public Vector3 UvOffset { get; set; }

    public bool[] Bunky { get; set; } = [];
    public IReadOnlyList<UmisteniKamen> Umisteni { get; private set; } = [];
    public int PocetInstanci { get; private set; }

    static readonly string[] TexCesty = [TexMasivni, TexVrstveny, TexLavicovy];

    public override void _Ready() => Sestav();

    public void Sestav()
    {
        if (Bunky.Length != KamenRozlozeni.N * KamenRozlozeni.N * KamenRozlozeni.N)
            Bunky = KamenRozlozeni.Ostrov(Seed);
        Umisteni = KamenRozlozeni.Rozloz(Bunky, Seed, BunkaM, Slucovat);

        var stare = new List<Node>();
        foreach (var c in GetChildren())
            if (c.Name.ToString().StartsWith("MM_")) stare.Add(c);
        foreach (var c in stare) { RemoveChild(c); c.QueueFree(); }

        var site = KamenTvar.Vsechny();
        var meshe = new ArrayMesh[site.Count];
        for (int i = 0; i < site.Count; i++) meshe[i] = SitNaMesh(site[i]);
        var tex = new Texture2D[3];
        for (int i = 0; i < 3; i++) tex[i] = GD.Load<Texture2D>(TexCesty[i]);
        var texVrch = tex[0];

        var skupiny = new List<UmisteniKamen>[KamenTvar.Pocet * 3];
        for (int i = 0; i < skupiny.Length; i++) skupiny[i] = new List<UmisteniKamen>();
        foreach (var u in Umisteni)
            skupiny[u.Tvar * 3 + u.Textura].Add(u);

        int inst = 0;
        for (int t = 0; t < KamenTvar.Pocet; t++)
        for (int k = 0; k < 3; k++)
        {
            var g = skupiny[t * 3 + k];
            if (g.Count == 0) continue;
            var mm = new MultiMesh
            {
                TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
                Mesh = meshe[t],
                InstanceCount = g.Count,
            };
            for (int i = 0; i < g.Count; i++) mm.SetInstanceTransform(i, Xform(g[i]));
            var uzel = new MultiMeshInstance3D
            {
                Name = $"MM_{t}_{k}",
                Multimesh = mm,
                MaterialOverride = Material(tex[k], texVrch),
            };
            AddChild(uzel);
            inst += g.Count;
        }
        PocetInstanci = inst;
    }

    public Transform3D Xform(UmisteniKamen u)
    {
        var b = Basis.FromEuler(new Vector3(u.Rx, u.Ry, u.Rz)) * Basis.FromScale(new Vector3(u.Sx, u.Sy, u.Sz));
        return new Transform3D(b, new Vector3(u.Px, u.Py, u.Pz));
    }

    ShaderMaterial Material(Texture2D tex, Texture2D texVrch)
    {
        var m = new ShaderMaterial();
        m.Shader = GD.Load<Shader>(ShaderCesta);
        m.SetShaderParameter("albedo", tex);
        m.SetShaderParameter("albedo_vrch", texVrch);
        m.SetShaderParameter("metry_na_opakovani", MetryNaOpakovani);
        m.SetShaderParameter("uv_offset", UvOffset);
        return m;
    }

    public static ArrayMesh SitNaMesh(SitKamen s)
    {
        var verts = new Vector3[s.Vrcholy.Length];
        var norms = new Vector3[s.Vrcholy.Length];
        var cols = new Color[s.Vrcholy.Length];
        for (int i = 0; i < s.Vrcholy.Length; i++)
        {
            var v = s.Vrcholy[i];
            verts[i] = new Vector3(v.X, v.Y, v.Z);
            norms[i] = new Vector3(v.Nx, v.Ny, v.Nz);
            cols[i] = new Color(v.R, v.G, v.B);
        }
        var a = new Godot.Collections.Array();
        a.Resize((int)Mesh.ArrayType.Max);
        a[(int)Mesh.ArrayType.Vertex] = verts;
        a[(int)Mesh.ArrayType.Normal] = norms;
        a[(int)Mesh.ArrayType.Color] = cols;
        a[(int)Mesh.ArrayType.Index] = s.Indexy;
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, a);
        return mesh;
    }
}
