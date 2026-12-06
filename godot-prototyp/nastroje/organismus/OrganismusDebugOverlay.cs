using System.Collections.Generic;
using Godot;

namespace WillagePrototyp.Nastroje.Organismus;

/// <summary>Vrstvy vizualizace vnímání a stavu — čtou pouze <see cref="IOrganismDebugViewSource"/>.</summary>
public partial class OrganismusDebugOverlay : Node3D
{
    Node3D? _visionRoot;
    Node3D? _hearingRoot;
    Node3D? _smellRoot;
    Node3D? _attentionRoot;
    Node3D? _headingRoot;

    bool _showVision = true;
    bool _showHearing = true;
    bool _showSmell = true;
    bool _showAttention = true;
    bool _showHeading = true;

    public bool ShowVision
    {
        get => _showVision;
        set { _showVision = value; if (_visionRoot is not null) _visionRoot.Visible = value; }
    }

    public bool ShowHearing
    {
        get => _showHearing;
        set { _showHearing = value; if (_hearingRoot is not null) _hearingRoot.Visible = value; }
    }

    public bool ShowSmell
    {
        get => _showSmell;
        set { _showSmell = value; if (_smellRoot is not null) _smellRoot.Visible = value; }
    }

    public bool ShowAttention
    {
        get => _showAttention;
        set { _showAttention = value; if (_attentionRoot is not null) _attentionRoot.Visible = value; }
    }

    public bool ShowHeading
    {
        get => _showHeading;
        set { _showHeading = value; if (_headingRoot is not null) _headingRoot.Visible = value; }
    }

    public override void _Ready()
    {
        _visionRoot = new Node3D { Name = "Vision" };
        _hearingRoot = new Node3D { Name = "Hearing" };
        _smellRoot = new Node3D { Name = "Smell" };
        _attentionRoot = new Node3D { Name = "Attention" };
        _headingRoot = new Node3D { Name = "Heading" };
        AddChild(_visionRoot);
        AddChild(_hearingRoot);
        AddChild(_smellRoot);
        AddChild(_attentionRoot);
        AddChild(_headingRoot);
        Refresh(HardcodedOrganismDebugSample.Shared);
    }

    public void Refresh(IOrganismDebugViewSource source)
    {
        ClearChildren(_visionRoot);
        ClearChildren(_hearingRoot);
        ClearChildren(_smellRoot);
        ClearChildren(_attentionRoot);
        ClearChildren(_headingRoot);

        for (int i = 0; i < source.Senses.Count; i++)
        {
            var s = source.Senses[i];
            var pos = s.Position;

            var vision = new MeshInstance3D
            {
                Mesh = OrganismusMeshUtil.MakeVisionSector(s.VisionRange, s.VisionHalfAngleDeg, 28),
                MaterialOverride = OrganismusMeshUtil.MakeUnshaded(new Color("4da6ff"), 0.28f),
                Position = pos,
                Rotation = new Vector3(0f, s.VisionYawRad, 0f)
            };
            _visionRoot!.AddChild(vision);

            var hearing = new MeshInstance3D
            {
                Mesh = OrganismusMeshUtil.MakeHorizontalDisc(s.HearingRadius, 48),
                MaterialOverride = OrganismusMeshUtil.MakeUnshaded(new Color("9b7bff"), 0.22f),
                Position = pos with { Y = pos.Y + 0.01f }
            };
            _hearingRoot!.AddChild(hearing);

            var smell = new MeshInstance3D
            {
                Mesh = OrganismusMeshUtil.MakeHorizontalDisc(s.SmellRadius, 48),
                MaterialOverride = OrganismusMeshUtil.MakeUnshaded(new Color("c4a35a"), 0.2f),
                Position = pos with { Y = pos.Y + 0.015f }
            };
            _smellRoot!.AddChild(smell);

            var ring = OrganismusMeshUtil.MakeHorizontalDisc(0.55f, 32, 0.04f);
            var attention = new MeshInstance3D
            {
                Mesh = ring,
                MaterialOverride = OrganismusMeshUtil.MakeUnshaded(OrganismusMeshUtil.AttentionColor(s.Attention), 0.55f),
                Position = pos with { Y = pos.Y + 0.04f }
            };
            _attentionRoot!.AddChild(attention);

            var dir = OrganismusMeshUtil.HeadingToVector(s.Heading);
            var arrowRoot = new Node3D { Position = pos with { Y = pos.Y + 0.5f } };
            var shaft = new MeshInstance3D
            {
                Mesh = new CylinderMesh { TopRadius = 0.04f, BottomRadius = 0.04f, Height = 0.7f },
                MaterialOverride = OrganismusMeshUtil.MakeUnshaded(Colors.White, 0.9f),
                Position = dir * 0.35f + Vector3.Up * 0.35f,
                Rotation = new Vector3(0f, Mathf.Atan2(dir.X, -dir.Z), Mathf.Pi / 2f)
            };
            arrowRoot.AddChild(shaft);
            var tip = new MeshInstance3D
            {
                Mesh = new CylinderMesh { TopRadius = 0f, BottomRadius = 0.12f, Height = 0.22f },
                MaterialOverride = OrganismusMeshUtil.MakeUnshaded(Colors.White, 0.9f),
                Position = dir * 0.7f + Vector3.Up * 0.35f,
                Rotation = shaft.Rotation
            };
            arrowRoot.AddChild(tip);
            _headingRoot!.AddChild(arrowRoot);
        }

        ShowVision = _showVision;
        ShowHearing = _showHearing;
        ShowSmell = _showSmell;
        ShowAttention = _showAttention;
        ShowHeading = _showHeading;
    }

    static void ClearChildren(Node3D? n)
    {
        if (n is null) return;
        foreach (var child in n.GetChildren())
        {
            child.QueueFree();
        }
    }
}