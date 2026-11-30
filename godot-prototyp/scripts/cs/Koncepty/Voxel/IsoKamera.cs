using Godot;

namespace WillagePrototyp.Koncepty.Voxel;

/// <summary>
/// Pevná izometrická ortografická kamera. Úhel zamčený (azimut 45°, výška 35,264°),
/// mění se jen zoom (Size) v omezeném rozsahu.
/// </summary>
public partial class IsoKamera : Node3D
{
    public const float Azimut = Mathf.Pi / 4f;
    public const float Vyskac = 0.6154797f; // atan(1/√2) ≈ 35,264°
    public const float ZoomMin = 2.0f;
    public const float ZoomMax = 8.0f;
    public const float Vzdalenost = 20f;

    public Camera3D Kamera { get; private set; } = null!;
    [Export] public float Zoom { get; set; } = 5.0f;
    [Export] public Vector3 Cil { get; set; } = new(1.0f, 0.8f, 1.0f);
    /// <summary>Rozsah zoomu scény (výchozí = konstanty 2–8 pro malé koncepty). Velký ostrov nastaví vlastní.</summary>
    [Export] public float ZoomMinimum { get; set; } = ZoomMin;
    [Export] public float ZoomMaximum { get; set; } = ZoomMax;
    [Export] public float VzdalenostKamery { get; set; } = Vzdalenost;
    [Export] public float Daleko { get; set; } = 80f;

    public override void _Ready()
    {
        Kamera = GetNodeOrNull<Camera3D>("Kamera") ?? new Camera3D { Name = "Kamera" };
        if (Kamera.GetParent() is null) AddChild(Kamera);
        Kamera.Projection = Camera3D.ProjectionType.Orthogonal;
        Kamera.Near = 0.05f;
        Kamera.Far = Daleko;
        Kamera.Current = true;
        Obnov();
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is InputEventMouseButton b && b.Pressed)
        {
            if (b.ButtonIndex == MouseButton.WheelUp) NastavZoom(Zoom * 0.9f);
            if (b.ButtonIndex == MouseButton.WheelDown) NastavZoom(Zoom * 1.1f);
        }
    }

    public void NastavZoom(float z)
    {
        Zoom = Mathf.Clamp(z, ZoomMinimum, ZoomMaximum);
        Obnov();
    }

    public void Nastav(Vector3 cil, float zoom)
    {
        Cil = cil;
        NastavZoom(zoom);
    }

    public void Obnov()
    {
        if (Kamera is null) return;
        Zoom = Mathf.Clamp(Zoom, ZoomMinimum, ZoomMaximum);
        float cp = Mathf.Cos(Vyskac);
        var smer = new Vector3(Mathf.Sin(Azimut) * cp, Mathf.Sin(Vyskac), Mathf.Cos(Azimut) * cp);
        GlobalPosition = Cil;
        Kamera.Projection = Camera3D.ProjectionType.Orthogonal;
        Kamera.Far = Daleko;
        Kamera.Size = Zoom;
        Kamera.Position = smer * VzdalenostKamery;
        Kamera.LookAt(Cil, Vector3.Up);
    }
}
