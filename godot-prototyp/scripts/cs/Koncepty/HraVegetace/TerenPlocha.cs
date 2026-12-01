using Godot;
using Willage.Koncepty.Hra;

namespace WillagePrototyp.Koncepty.HraVegetace;

/// <summary>
/// Rovná plocha jedné vrstvy. Připoj na uzel MeshInstance3D.
/// Roh plochy je v počátku uzlu, plocha leží v +X / +Z, výška je Y = VyskaM.
/// </summary>
public partial class TerenPlocha : MeshInstance3D
{
    public const float VychoziStranaM = TerenRovina.VychoziStranaM;

    [Export] public float SirkaM { get; set; } = VychoziStranaM;
    [Export] public float DelkaM { get; set; } = VychoziStranaM;
    [Export] public float VyskaM { get; set; } = 0f;
    /// <summary>Výchozí tráva (BarvyVrstev id 1, #569c40).</summary>
    [Export] public Color Barva { get; set; } = new(0x56 / 255f, 0x9c / 255f, 0x40 / 255f);

    public TerenRovina Model { get; private set; } = null!;

    public override void _Ready() => Sestav();

    public void Sestav()
    {
        // počátek modelu = světová pozice uzlu (Jan může plochu posunout)
        Model = new TerenRovina(SirkaM, DelkaM, VyskaM, GlobalPosition.X, GlobalPosition.Z);
        Mesh = Kvadr(SirkaM, DelkaM, VyskaM);
        MaterialOverride = new ShaderMaterial
        {
            Shader = GD.Load<Shader>("res://shaders/koncepty/hra_vegetace.gdshader"),
        };
        // barva přes vertex color
    }

    ArrayMesh Kvadr(float sx, float sz, float y)
    {
        // mírně svažitý odstín, ať rovina není plochá skvrna: dva trojúhelníky, stejná barva
        var c = Barva;
        var verts = new Vector3[]
        {
            new(0, y, 0), new(sx, y, 0), new(sx, y, sz), new(0, y, sz),
        };
        var norms = new Vector3[] { Vector3.Up, Vector3.Up, Vector3.Up, Vector3.Up };
        var cols = new Color[] { c, c, c, c };
        var idx = new int[] { 0, 1, 2, 0, 2, 3 };
        var a = new Godot.Collections.Array();
        a.Resize((int)Godot.Mesh.ArrayType.Max);
        a[(int)Godot.Mesh.ArrayType.Vertex] = verts;
        a[(int)Godot.Mesh.ArrayType.Normal] = norms;
        a[(int)Godot.Mesh.ArrayType.Color] = cols;
        a[(int)Godot.Mesh.ArrayType.Index] = idx;
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Godot.Mesh.PrimitiveType.Triangles, a);
        return mesh;
    }
}
