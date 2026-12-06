using Godot;

namespace WillagePrototyp.Nastroje.Organismus;

/// <summary>
/// Kořen ladící scény organismů: terén, kapsle druhů, debug vrstvy a orbit kamera.
/// Spuštění: godot --path godot-prototyp res://nastroje/organismus/OrganismusLadiciScena.tscn
/// </summary>
public partial class OrganismusLadiciScena : Node3D
{
    static readonly (string nameCs, Color color, Vector2 size, Vector3 center, float y)[] TerrainPatches =
    [
        ("tráva", new Color("5a9e4b"), new Vector2(22f, 18f), new Vector3(-1f, 0f, 0f), 0f),
        ("hlína", new Color("8b6914"), new Vector2(10f, 9f), new Vector3(11f, 0f, 8f), 0f),
        ("kámen", new Color("7a7d82"), new Vector2(9f, 10f), new Vector3(-12f, 0f, 7f), 0.05f),
        ("voda / bahno", new Color("4a6d7a"), new Vector2(11f, 8f), new Vector3(10f, 0f, -10f), -0.12f)
    ];

    public override void _Ready()
    {
        BuildTerrain();
        BuildCreatures(HardcodedOrganismDebugSample.Shared);
    }

    void BuildTerrain()
    {
        var root = GetNode<Node3D>("Terrain");
        foreach (var p in TerrainPatches)
        {
            var mi = new MeshInstance3D
            {
                Mesh = new BoxMesh { Size = new Vector3(p.size.X, 0.2f, p.size.Y) },
                Position = p.center with { Y = p.y }
            };
            var mat = new StandardMaterial3D
            {
                AlbedoColor = p.color,
                Roughness = 1f
            };
            mi.MaterialOverride = mat;
            root.AddChild(mi);

            var lbl = new Label3D
            {
                Text = p.nameCs,
                Position = p.center + new Vector3(0f, 0.35f, 0f),
                PixelSize = 0.01f,
                Modulate = Colors.White,
                Billboard = BaseMaterial3D.BillboardModeEnum.Enabled
            };
            root.AddChild(lbl);
        }
    }

    void BuildCreatures(IOrganismDebugViewSource source)
    {
        var root = GetNode<Node3D>("Creatures");
        foreach (var c in source.Creatures)
        {
            var body = new Node3D
            {
                Position = c.Position,
                Rotation = new Vector3(0f, c.BodyYawRad, 0f)
            };
            root.AddChild(body);

            float cylH = Mathf.Max(0.05f, c.Height - 2f * c.Radius);
            var cap = new MeshInstance3D
            {
                Mesh = new CapsuleMesh { Radius = c.Radius, Height = c.Height },
                Position = new Vector3(0f, c.Radius + cylH * 0.5f, 0f),
                MaterialOverride = new StandardMaterial3D { AlbedoColor = c.Albedo, Roughness = 0.85f }
            };
            body.AddChild(cap);

            var lbl = new Label3D
            {
                Text = $"{c.DisplayNameCs}\n({c.SpeciesKey})",
                Position = new Vector3(0f, c.Height + 0.35f, 0f),
                PixelSize = 0.011f,
                Modulate = c.Albedo.Lightened(0.35f),
                Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            body.AddChild(lbl);
        }
    }
}