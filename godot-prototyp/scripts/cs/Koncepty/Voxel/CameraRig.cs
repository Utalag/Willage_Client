using System;
using Godot;

namespace WillagePrototyp.Koncepty.Voxel;

/// <summary>Orbitální kamera kolem cíle. Testy volají <see cref="Nastav"/>.</summary>
public partial class CameraRig : Node3D
{
    public Camera3D Kamera { get; private set; } = null!;
    [Export] public float Vzdalenost { get; set; } = 6f;
    [Export] public float Azimut { get; set; } = Mathf.Pi * 0.28f;
    [Export] public float Vyskac { get; set; } = 0.55f;
    [Export] public Vector3 Cil { get; set; }

    public override void _Ready()
    {
        Kamera = GetNodeOrNull<Camera3D>("Kamera") ?? new Camera3D { Name = "Kamera" };
        if (Kamera.GetParent() is null) AddChild(Kamera);
        Kamera.Current = true;
        Obnov();
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is InputEventMouseMotion m && (m.ButtonMask & MouseButtonMask.Left) != 0)
        {
            Azimut -= m.Relative.X * 0.007f;
            Vyskac = Mathf.Clamp(Vyskac + m.Relative.Y * 0.007f, 0.08f, 1.4f);
            Obnov();
        }
        if (e is InputEventMouseButton b && b.Pressed)
        {
            if (b.ButtonIndex == MouseButton.WheelUp) Vzdalenost = Mathf.Max(1.5f, Vzdalenost * 0.9f);
            if (b.ButtonIndex == MouseButton.WheelDown) Vzdalenost = Mathf.Min(20f, Vzdalenost * 1.1f);
            Obnov();
        }
    }

    public void Nastav(Vector3 cil, float azimut, float vyskac, float vzdalenost)
    {
        Cil = cil; Azimut = azimut; Vyskac = vyskac; Vzdalenost = vzdalenost;
        Obnov();
    }

    public void Obnov()
    {
        if (Kamera is null) return;
        float cp = Mathf.Cos(Vyskac);
        var smer = new Vector3(Mathf.Sin(Azimut) * cp, Mathf.Sin(Vyskac), Mathf.Cos(Azimut) * cp);
        GlobalPosition = Cil;
        Kamera.Position = smer * Vzdalenost;
        Kamera.LookAt(Cil, Vector3.Up);
    }
}
