using System;
using Godot;
using Willage.Koncepty;

namespace WillagePrototyp.Koncepty.Voxel;

/// <summary>
/// Scéna konceptu: vlevo per-voxel UV, vpravo globální ukotvení; dole dva sousední bloky se schody.
/// Parametry: měřítko textury, offset, posun bloků ve světě.
/// </summary>
public partial class KonceptVoxelTextura : Node3D
{
    public const string TexturaCesta = "res://nastroje/koncepty/voxel-textura/piskovec.png";
    public CameraRig Rig { get; private set; } = null!;
    public VoxelBlok PerVoxel { get; private set; } = null!;
    public VoxelBlok Svet { get; private set; } = null!;
    public VoxelBlok BlokA { get; private set; } = null!;
    public VoxelBlok BlokB { get; private set; } = null!;
    public Node3D Porovnani { get; private set; } = null!;
    public Node3D DvaBloky { get; private set; } = null!;
    public float Mereno { get; private set; } = 2f;
    public Vector3 Offset { get; private set; }
    public Vector3 PosunObe { get; private set; }
    public float PosunPravy { get; private set; }
    readonly System.Collections.Generic.Dictionary<string, HSlider> _posuv = new();

    Texture2D Textura => GD.Load<Texture2D>(TexturaCesta);

    public override void _Ready()
    {
        if (GetNodeOrNull("Svetlo") is null) PostavScenu();
        Rig = GetNode<CameraRig>("CameraRig");
        Porovnani = GetNode<Node3D>("Porovnani");
        DvaBloky = GetNode<Node3D>("DvaBloky");
        PerVoxel = GetNode<VoxelBlok>("Porovnani/PerVoxel");
        Svet = GetNode<VoxelBlok>("Porovnani/Svet");
        BlokA = GetNode<VoxelBlok>("DvaBloky/BlokA");
        BlokB = GetNode<VoxelBlok>("DvaBloky/BlokB");
        var tex = Textura;
        foreach (var b in new[] { PerVoxel, Svet, BlokA, BlokB }) b.Textura = tex;
        PerVoxel.Rezim = RezimUv.PerVoxel;
        PerVoxel.Bunky = VoxelSit.Vykus();
        Svet.Rezim = RezimUv.Svet;
        Svet.Bunky = VoxelSit.Vykus();
        BlokA.Rezim = RezimUv.Svet;
        BlokA.Bunky = VoxelSit.SchodySvet(0);
        BlokB.Rezim = RezimUv.Svet;
        BlokB.Bunky = VoxelSit.SchodySvet(8);
        NapojSousedy();
        Rozestavit();
        if (GetNodeOrNull("Ui") is null) PostavUi();
        PohledPorovnani();
    }

    void NapojSousedy()
    {
        BlokA.JePlna = VoxelSit.Obsazeni(BlokA.Bunky, plusX: BlokB.Bunky);
        BlokB.JePlna = VoxelSit.Obsazeni(BlokB.Bunky, minusX: BlokA.Bunky);
    }

    public void Rozestavit()
    {
        // Porovnání: dvě kostky vedle sebe s mezerou 1 m (nejsou sousedé).
        PerVoxel.Position = new Vector3(-2.5f, 0, 0) + PosunObe;
        Svet.Position = new Vector3(0.5f, 0, 0) + PosunObe + new Vector3(PosunPravy, 0, 0);
        // Dva bloky na sebe navazují (šířka 2 m), pravý lze odsunout.
        BlokA.Position = new Vector3(0, 0, 4.5f) + PosunObe;
        BlokB.Position = new Vector3(2f + PosunPravy, 0, 4.5f) + PosunObe;
        // Kulení švu platí jen když bloky skutečně leží vedle sebe (ne při mezeře).
        if (Mathf.IsZeroApprox(PosunPravy)) NapojSousedy();
        else
        {
            BlokA.JePlna = VoxelSit.Obsazeni(BlokA.Bunky);
            BlokB.JePlna = VoxelSit.Obsazeni(BlokB.Bunky);
        }
        PerVoxel.Sestav();
        Svet.Sestav();
        BlokA.Sestav();
        BlokB.Sestav();
        foreach (var b in new[] { PerVoxel, Svet, BlokA, BlokB }) b.NastavParametry(Mereno, Offset);
    }

    public void Nastav(float mereno, Vector3 offset, Vector3 posunObe, float posunPravy)
    {
        Mereno = mereno;
        Offset = offset;
        PosunObe = posunObe;
        PosunPravy = posunPravy;
        NastavPosuvnik("mer", mereno);
        NastavPosuvnik("ox", offset.X);
        NastavPosuvnik("oy", offset.Y);
        NastavPosuvnik("obe", posunObe.X);
        NastavPosuvnik("pravy", posunPravy);
        Rozestavit();
    }

    public void SkryjUi(bool skryt)
    {
        if (GetNodeOrNull("Ui") is CanvasLayer ui) ui.Visible = !skryt;
    }

    public void PohledPorovnani()
    {
        Porovnani.Visible = true;
        DvaBloky.Visible = false;
        PerVoxel.Visible = true;
        GetNodeOrNull<Label3D>("Porovnani/PopisPer")?.Show();
        GetNodeOrNull<Label3D>("Porovnani/PopisSvet")?.Show();
        Rig.Nastav(new Vector3(-0.5f, 1.0f, 0) + PosunObe, 0.9f, 0.55f, 6.5f);
    }

    public void PohledDvaBloky()
    {
        Porovnani.Visible = false;
        DvaBloky.Visible = true;
        GetNodeOrNull<Label3D>("DvaBloky/PopisDva")?.Hide();
        Rig.Nastav(new Vector3(2f + PosunPravy * 0.5f, 0.5f, 4.5f) + PosunObe, 2.45f, 0.62f, 6.4f);
    }

    public void PohledHrana()
    {
        Porovnani.Visible = true;
        DvaBloky.Visible = false;
        PerVoxel.Visible = false;
        GetNodeOrNull<Label3D>("Porovnani/PopisPer")?.Hide();
        GetNodeOrNull<Label3D>("Porovnani/PopisSvet")?.Hide();
        Rig.Nastav(Svet.Position + new Vector3(1.0f, 1.1f, 1.0f), 0.62f, 0.42f, 3.0f);
    }

    void PostavScenu()
    {
        var env = new WorldEnvironment { Name = "Prostredi" };
        env.Environment = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Color,
            BackgroundColor = new Color(0.12f, 0.14f, 0.13f),
            AmbientLightSource = Godot.Environment.AmbientSource.Color,
            AmbientLightColor = new Color(0.45f, 0.46f, 0.44f),
            AmbientLightEnergy = 0.55f,
        };
        AddChild(env);
        var svetlo = new DirectionalLight3D
        {
            Name = "Svetlo",
            Rotation = new Vector3(Mathf.DegToRad(-50), Mathf.DegToRad(40), 0),
            ShadowEnabled = true,
            LightEnergy = 1.15f,
        };
        AddChild(svetlo);
        var rig = GD.Load<PackedScene>("res://nastroje/koncepty/voxel-textura/CameraRig.tscn").Instantiate<CameraRig>();
        rig.Name = "CameraRig";
        AddChild(rig);
        var porov = new Node3D { Name = "Porovnani" };
        var dva = new Node3D { Name = "DvaBloky" };
        AddChild(porov);
        AddChild(dva);
        var scBlok = GD.Load<PackedScene>("res://nastroje/koncepty/voxel-textura/VoxelBlok.tscn");
        var per = scBlok.Instantiate<VoxelBlok>(); per.Name = "PerVoxel";
        var sv = scBlok.Instantiate<VoxelBlok>(); sv.Name = "Svet";
        var a = scBlok.Instantiate<VoxelBlok>(); a.Name = "BlokA";
        var b = scBlok.Instantiate<VoxelBlok>(); b.Name = "BlokB";
        porov.AddChild(per); porov.AddChild(sv);
        dva.AddChild(a); dva.AddChild(b);
        var lp = new Label3D { Name = "PopisPer", Text = "per-voxel UV", FontSize = 48, PixelSize = 0.006f, Position = new Vector3(-1.5f, 2.25f, 0), OutlineSize = 6 };
        var ls = new Label3D { Name = "PopisSvet", Text = "globální ukotvení", FontSize = 48, PixelSize = 0.006f, Position = new Vector3(1.5f, 2.25f, 0), OutlineSize = 6 };
        var ld = new Label3D { Name = "PopisDva", Text = "dva sousední bloky (2 m + 2 m)", FontSize = 40, PixelSize = 0.006f, Position = new Vector3(2f, 2.25f, 4.5f), OutlineSize = 6 };
        porov.AddChild(lp); porov.AddChild(ls); dva.AddChild(ld);
    }

    void PostavUi()
    {
        var ui = new CanvasLayer { Name = "Ui" };
        AddChild(ui);
        var panel = new VBoxContainer
        {
            Name = "Panel",
            Position = new Vector2(16, 16),
            CustomMinimumSize = new Vector2(420, 0),
        };
        ui.AddChild(panel);
        var st = new Label { Text = "Koncept: globálně ukotvená textura 8×8×8  (buňka 0,25 m)" };
        panel.AddChild(st);
        panel.AddChild(Posuvnik("mer", "Měřítko (m / opakování)", 0.25f, 8f, Mereno, v => { Mereno = v; Rozestavit(); }));
        panel.AddChild(Posuvnik("ox", "Offset X (m)", -2f, 2f, Offset.X, v => { Offset = new Vector3(v, Offset.Y, Offset.Z); Rozestavit(); }));
        panel.AddChild(Posuvnik("oy", "Offset Y (m)", -2f, 2f, Offset.Y, v => { Offset = new Vector3(Offset.X, v, Offset.Z); Rozestavit(); }));
        panel.AddChild(Posuvnik("obe", "Posun obou bloků X (m)", -2f, 2f, PosunObe.X, v => { PosunObe = new Vector3(v, 0, 0); Rozestavit(); }));
        panel.AddChild(Posuvnik("pravy", "Posun jen pravého (m)", 0f, 2f, PosunPravy, v => { PosunPravy = v; Rozestavit(); }));
        var rady = new HBoxContainer();
        panel.AddChild(rady);
        rady.AddChild(Tlacitko("Porovnání", PohledPorovnani));
        rady.AddChild(Tlacitko("Dva bloky", PohledDvaBloky));
        rady.AddChild(Tlacitko("Hrana výkusu", PohledHrana));
    }

    Control Posuvnik(string klic, string nazev, float min, float max, float hodnota, System.Action<float> zmena)
    {
        var box = new VBoxContainer();
        var pop = new Label { Name = "Pop", Text = $"{nazev}: {hodnota:0.##}" };
        var s = new HSlider { MinValue = min, MaxValue = max, Step = 0.05, Value = hodnota, CustomMinimumSize = new Vector2(400, 16) };
        s.ValueChanged += v => { pop.Text = $"{nazev}: {v:0.##}"; zmena((float)v); };
        box.AddChild(pop);
        box.AddChild(s);
        _posuv[klic] = s;
        return box;
    }

    void NastavPosuvnik(string klic, float v)
    {
        if (_posuv.TryGetValue(klic, out var s) && !Mathf.IsEqualApprox((float)s.Value, v)) s.Value = v;
    }

    static Button Tlacitko(string text, System.Action akce)
    {
        var b = new Button { Text = text };
        b.Pressed += akce;
        return b;
    }
}
