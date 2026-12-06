using Godot;

namespace WillagePrototyp.Nastroje.Organismus;

/// <summary>Panel pro zapínání debug vrstev a stručnou nápovědu ovládání.</summary>
public partial class OrganismusLadiciUi : CanvasLayer
{
    OrganismusDebugOverlay? _overlay;

    public override void _Ready()
    {
        _overlay = GetNode<OrganismusDebugOverlay>("../DebugOverlay");
        var box = GetNode<VBoxContainer>("Panel/Margin/VBox");

        AddToggle(box, "Zrak (výseč)", true, v => _overlay!.ShowVision = v);
        AddToggle(box, "Sluch (kruh)", true, v => _overlay!.ShowHearing = v);
        AddToggle(box, "Čich (kruh)", true, v => _overlay!.ShowSmell = v);
        AddToggle(box, "Pozornost (barva)", true, v => _overlay!.ShowAttention = v);
        AddToggle(box, "Směr (8 směrů)", true, v => _overlay!.ShowHeading = v);
    }

    static void AddToggle(VBoxContainer parent, string label, bool on, System.Action<bool> changed)
    {
        var cb = new CheckBox { Text = label, ButtonPressed = on };
        cb.Toggled += pressed => changed(pressed);
        parent.AddChild(cb);
    }
}