using Godot;

namespace WillagePrototyp.Ui;

/// <summary>Gen-UI 8, šablona: barevná tečka stavu (seznam modulů, stavový řádek). Jen kreslí kruh barvou <c>Barva</c>.</summary>
[GlobalClass]
public partial class TeckaStavu : Control
{
    Color _barva = new(0.5f, 0.5f, 0.5f);
    [Export] public Color Barva { get => _barva; set { _barva = value; QueueRedraw(); } }

    public override void _Ready() { if (CustomMinimumSize == Vector2.Zero) CustomMinimumSize = new Vector2(16, 16); MouseFilter = MouseFilterEnum.Ignore; }
    public override void _Draw() => DrawCircle(Size / 2, Mathf.Min(Size.X, Size.Y) * 0.32f, _barva);
}
