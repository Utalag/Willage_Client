using System;
using Godot;
using Willage.Koncepty;

namespace WillagePrototyp.Koncepty.Voxel;

/// <summary>Jeden blok 8×8×8: culled-face mesh a materiál s per-voxel nebo world-space texturou.</summary>
public partial class VoxelBlok : MeshInstance3D
{
    [Export] public RezimUv Rezim { get; set; } = RezimUv.Svet;
    [Export] public float BunkaM { get; set; } = VoxelSit.BunkaM;
    [Export] public float MetryNaOpakovani { get; set; } = 2f;
    [Export] public Vector3 UvOffset { get; set; }
    [Export] public Texture2D? Textura { get; set; }
    public bool[] Bunky { get; set; } = VoxelSit.PlnaKostka();
    public Func<int, int, int, bool>? JePlna { get; set; }
    public VoxelSit? Posledni { get; private set; }
    ShaderMaterial? _mat;

    public override void _Ready() => Sestav();

    public void NastavParametry(float mereni, Vector3 offset)
    {
        MetryNaOpakovani = mereni;
        UvOffset = offset;
        if (_mat is not null)
        {
            _mat.SetShaderParameter("metry_na_opakovani", mereni);
            _mat.SetShaderParameter("uv_offset", offset);
        }
    }

    public void Sestav()
    {
        var p = GlobalPosition;
        Posledni = VoxelSit.Sestav(Bunky, Rezim, BunkaM, MetryNaOpakovani, (UvOffset.X, UvOffset.Y, UvOffset.Z), (p.X, p.Y, p.Z), JePlna);
        var st = Posledni;
        var verts = new Vector3[st.Vrcholy.Length];
        var norms = new Vector3[st.Vrcholy.Length];
        var uvs = new Vector2[st.Vrcholy.Length];
        for (int i = 0; i < st.Vrcholy.Length; i++)
        {
            var v = st.Vrcholy[i];
            verts[i] = new Vector3(v.X, v.Y, v.Z);
            norms[i] = new Vector3(v.Nx, v.Ny, v.Nz);
            uvs[i] = new Vector2(v.U, v.V);
        }
        var a = new Godot.Collections.Array();
        a.Resize((int)Mesh.ArrayType.Max);
        a[(int)Mesh.ArrayType.Vertex] = verts;
        a[(int)Mesh.ArrayType.Normal] = norms;
        a[(int)Mesh.ArrayType.TexUV] = uvs;
        a[(int)Mesh.ArrayType.Index] = st.Indexy;
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, a);
        Mesh = mesh;
        MaterialOverride = Material();
    }

    ShaderMaterial Material()
    {
        _mat = new ShaderMaterial();
        _mat.Shader = GD.Load<Shader>("res://shaders/koncepty/voxel_triplanar.gdshader");
        if (Textura is not null) _mat.SetShaderParameter("albedo", Textura);
        _mat.SetShaderParameter("rezim", Rezim == RezimUv.Svet ? 1 : 0);
        _mat.SetShaderParameter("metry_na_opakovani", MetryNaOpakovani);
        _mat.SetShaderParameter("uv_offset", UvOffset);
        return _mat;
    }
}
