using System.Collections.Generic;
using Godot;
using Willage.Koncepty;

namespace WillagePrototyp.Koncepty.Voxel;

/// <summary>Blok 8×8×8 s autotile sítí a Texture2DArray glyphů.</summary>
public partial class AutotileBlok : MeshInstance3D
{
    public const string GlyphSlozka = "res://nastroje/koncepty/voxel-autotile/glyphs/";
    public const string ShaderCesta = "res://shaders/koncepty/autotile_glyph.gdshader";

    [Export] public int Seed { get; set; } = 1;
    [Export] public bool Karty { get; set; } = true;
    [Export] public float BunkaM { get; set; } = AutotileMask.BunkaM;

    public bool[] Bunky { get; set; } = [];
    public AutotileSit? Posledni { get; private set; }
    public int[] Masky { get; private set; } = [];
    Texture2DArray? _pole;

    public override void _Ready() => Sestav();

    public void Resetuj()
    {
        Bunky = AutotileMask.OstrovSDirami(Seed);
        Masky = AutotileMask.PoleMasky(Bunky);
        Sestav();
    }

    public bool Odeber(int x, int y, int z)
    {
        if (!AutotileMask.Odeber(Bunky, x, y, z)) return false;
        AutotileMask.PrepoctiOkoli(Bunky, Masky, x, y, z);
        Sestav(prepocitatPole: false);
        return true;
    }

    public bool Pridej(int x, int y, int z)
    {
        if (!AutotileMask.Pridej(Bunky, x, y, z)) return false;
        AutotileMask.PrepoctiOkoli(Bunky, Masky, x, y, z);
        Sestav(prepocitatPole: false);
        return true;
    }

    public void Sestav(bool prepocitatPole = true)
    {
        if (Bunky.Length != AutotileMask.N * AutotileMask.N * AutotileMask.N)
            Bunky = AutotileMask.OstrovSDirami(Seed);
        if (prepocitatPole || Masky.Length == 0)
            Masky = AutotileMask.PoleMasky(Bunky);
        Posledni = AutotileSit.Sestav(Bunky, BunkaM, Karty);
        var st = Posledni;
        var verts = new Vector3[st.Vrcholy.Length];
        var norms = new Vector3[st.Vrcholy.Length];
        var uvs = new Vector2[st.Vrcholy.Length];
        var uv2 = new Vector2[st.Vrcholy.Length];
        var cols = new Color[st.Vrcholy.Length];
        for (int i = 0; i < st.Vrcholy.Length; i++)
        {
            var v = st.Vrcholy[i];
            verts[i] = new Vector3(v.X, v.Y, v.Z);
            norms[i] = new Vector3(v.Nx, v.Ny, v.Nz);
            uvs[i] = new Vector2(v.U, v.V);
            uv2[i] = new Vector2(v.Vrstva, 0);
            cols[i] = new Color(v.R, v.G, v.B);
        }
        var a = new Godot.Collections.Array();
        a.Resize((int)Mesh.ArrayType.Max);
        a[(int)Mesh.ArrayType.Vertex] = verts;
        a[(int)Mesh.ArrayType.Normal] = norms;
        a[(int)Mesh.ArrayType.TexUV] = uvs;
        a[(int)Mesh.ArrayType.TexUV2] = uv2;
        a[(int)Mesh.ArrayType.Color] = cols;
        a[(int)Mesh.ArrayType.Index] = st.Indexy;
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, a);
        Mesh = mesh;
        MaterialOverride = Material();
    }

    public StenaAutotile? Trefil(Vector3 orig, Vector3 dir)
    {
        if (Posledni is null) return null;
        var o = ToLocal(orig);
        var d = GlobalTransform.Basis.Inverse() * dir;
        return AutotileSit.Paprsok(Posledni.Steny, o.X, o.Y, o.Z, d.X, d.Y, d.Z, BunkaM);
    }

    ShaderMaterial Material()
    {
        var m = new ShaderMaterial();
        m.Shader = GD.Load<Shader>(ShaderCesta);
        m.SetShaderParameter("glyphs", Pole());
        return m;
    }

    Texture2DArray Pole()
    {
        if (_pole is not null) return _pole;
        var imgs = new Godot.Collections.Array<Image>();
        for (int i = 0; i < 16; i++)
            imgs.Add(NactiObrazek($"{GlyphSlozka}{i:00}.png"));
        imgs.Add(NactiObrazek($"{GlyphSlozka}16-karta.png"));
        var arr = new Texture2DArray();
        var err = arr.CreateFromImages(imgs);
        if (err != Error.Ok) GD.PushError($"Texture2DArray: {err}");
        _pole = arr;
        return arr;
    }

    static Image NactiObrazek(string cesta)
    {
        var tex = GD.Load<Texture2D>(cesta);
        var im = tex.GetImage();
        if (im.GetFormat() != Image.Format.Rgba8) im.Convert(Image.Format.Rgba8);
        return im;
    }
}
