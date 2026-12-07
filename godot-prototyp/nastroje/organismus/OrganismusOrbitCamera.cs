using Godot;

namespace WillagePrototyp.Nastroje.Organismus;

/// <summary>Orbit / posun / zoom kolem středu zájmu (perspektivní kamera pro ladění organismů).</summary>
public partial class OrganismusOrbitCamera : Node3D
{
    const float PitchMin = -85f;
    const float PitchMax = -10f;
    const float DistMin = 4f;
    const float DistMax = 80f;

    [Export] public Vector3 Target { get; set; } = new(0f, 0.5f, 0f);
    [Export] public float YawDeg { get; set; } = 45f;
    [Export] public float PitchDeg { get; set; } = -35f;
    [Export] public float Distance { get; set; } = 28f;

    Camera3D? _cam;
    bool _orbiting;

    public override void _Ready()
    {
        _cam = GetNode<Camera3D>("Camera3D");
        PlaceCamera();
    }

    public override void _Process(double delta)
    {
        var pan = Vector2.Zero;
        if (Input.IsKeyPressed(Key.W) || Input.IsKeyPressed(Key.Up))
            pan.Y -= 1f;
        if (Input.IsKeyPressed(Key.S) || Input.IsKeyPressed(Key.Down))
            pan.Y += 1f;
        if (Input.IsKeyPressed(Key.A) || Input.IsKeyPressed(Key.Left))
            pan.X -= 1f;
        if (Input.IsKeyPressed(Key.D) || Input.IsKeyPressed(Key.Right))
            pan.X += 1f;
        if (pan != Vector2.Zero)
            Pan(pan * (float)delta * Distance * 0.25f);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mb && mb.Pressed)
        {
            if (mb.ButtonIndex == MouseButton.WheelUp)
            {
                Distance = Mathf.Clamp(Distance * 0.9f, DistMin, DistMax);
                PlaceCamera();
            }
            else if (mb.ButtonIndex == MouseButton.WheelDown)
            {
                Distance = Mathf.Clamp(Distance * 1.1f, DistMin, DistMax);
                PlaceCamera();
            }
            else if (mb.ButtonIndex is MouseButton.Middle or MouseButton.Right)
                _orbiting = true;
        }
        else if (@event is InputEventMouseButton mbUp && !mbUp.Pressed &&
                 mbUp.ButtonIndex is MouseButton.Middle or MouseButton.Right)
        {
            _orbiting = false;
        }
        else if (@event is InputEventMouseMotion motion && _orbiting)
        {
            YawDeg -= motion.Relative.X * 0.35f;
            PitchDeg = Mathf.Clamp(PitchDeg - motion.Relative.Y * 0.35f, PitchMin, PitchMax);
            PlaceCamera();
        }
    }

    void Pan(Vector2 deltaScreen)
    {
        float yaw = Mathf.DegToRad(YawDeg);
        var right = new Vector3(Mathf.Cos(yaw), 0f, -Mathf.Sin(yaw));
        var fwd = new Vector3(-Mathf.Sin(yaw), 0f, -Mathf.Cos(yaw));
        Target += right * deltaScreen.X - fwd * deltaScreen.Y;
        PlaceCamera();
    }

    void PlaceCamera()
    {
        if (_cam is null) return;
        var basis = Basis.FromEuler(new Vector3(Mathf.DegToRad(PitchDeg), Mathf.DegToRad(YawDeg), 0f));
        GlobalPosition = Target + basis.Z * Distance;
        LookAt(Target, Vector3.Up);
        _cam.Current = true;
    }
}