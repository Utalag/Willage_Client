using Godot;

namespace WillagePrototyp.Ui;

/// <summary>
/// Knihovna UI: 3D náhled planety – torus (TorusMesh) v SubViewportu s nízkým rozlišením, na povrch se nalepí mapa planety (Nastav(textura)).
/// Mapa se omotá přibližně: osa x kolem prstence, osa y kolem trubice (UV toru); je to jen orientační náhled, ne věrná projekce. Kamera šikmo shora.
/// Uzly (SubViewport, kamera, světlo, mesh) vyrobí _Ready.
/// </summary>
[GlobalClass]
public partial class Nahled3DTorus : SubViewportContainer
{
    [Export] public Vector2I Rozliseni { get; set; } = new(560, 280);
    SubViewport _vp = null!; MeshInstance3D _mesh = null!; StandardMaterial3D _mat = null!;
    public bool MaTexturu => _mat?.AlbedoTexture is not null;

    public override void _Ready()
    {
        Stretch = true; CustomMinimumSize = new Vector2(Rozliseni.X, Rozliseni.Y);
        _vp = new SubViewport { Name = "Okno3D", Size = Rozliseni, TransparentBg = true, Msaa3D = Viewport.Msaa.Msaa2X, RenderTargetUpdateMode = SubViewport.UpdateMode.Always };
        _mat = new StandardMaterial3D { Roughness = 0.85f, AlbedoColor = new Color(0.45f, 0.65f, 0.5f), TextureFilter = BaseMaterial3D.TextureFilterEnum.Linear };
        _mesh = new MeshInstance3D { Name = "Torus", Mesh = new TorusMesh { InnerRadius = 1.1f, OuterRadius = 2.1f, Rings = 96, RingSegments = 48, Material = _mat } };
        _mesh.RotationDegrees = new Vector3(0, 0, 0);
        var kamera = new Camera3D { Name = "Kamera", Fov = 40 };
        var svetlo = new DirectionalLight3D { Name = "Slunce", RotationDegrees = new Vector3(-50, 30, 0), LightEnergy = 1.2f };
        var okolí = new WorldEnvironment { Environment = new Godot.Environment { AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = new Color(0.75f, 0.85f, 0.8f), AmbientLightEnergy = 0.7f } };
        var koren = new Node3D { Name = "Scena" };
        koren.AddChild(_mesh); koren.AddChild(kamera); koren.AddChild(svetlo); koren.AddChild(okolí);
        _vp.AddChild(koren); AddChild(_vp);
        kamera.Position = new Vector3(0, 4.3f, 4.6f); kamera.LookAt(Vector3.Zero, Vector3.Up);
    }

    /// <summary>Nalepí mapu planety na torus (null = jen barva).</summary>
    public void Nastav(Texture2D? mapa) { if (_mat is null) return; _mat.AlbedoTexture = mapa; _mat.AlbedoColor = mapa is null ? new Color(0.45f, 0.65f, 0.5f) : Colors.White; }
}
