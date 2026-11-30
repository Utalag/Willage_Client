using System;
using System.Linq;
using Godot;
using Willage.Koncepty;
using WillagePrototyp.Koncepty.Voxel;

namespace WillagePrototyp.Koncepty.IsoBarvy;

/// <summary>
/// Klasické izometrické zobrazení startovního 128 m bloku: barva na viditelných stěnách, legenda, tři úrovně zoomu.
/// Klávesy: 1 celek, 2 střed, 3 detail boku, L legenda, kolečko zoom.
/// </summary>
public partial class KonceptIsoBarvyVrstev : Node3D
{
    public const float ZoomCelek = 150f;
    public const float ZoomStred = 70f;
    public const float ZoomDetail = 24f;

    public IsoKamera Rig { get; private set; } = null!;
    public IsoSvetBlok Blok { get; private set; } = null!;
    public Control? Legenda { get; private set; }

    Label? _stav;
    readonly System.Collections.Generic.List<double> _dt = new();
    int _fpsOkno;

    public override void _Ready()
    {
        if (GetNodeOrNull("Svetlo") is null) PostavScenu();
        Rig = GetNode<IsoKamera>("IsoKamera");
        Blok = GetNode<IsoSvetBlok>("Blok");
        PripravKameru();
        Blok.Sestav();
        if (GetNodeOrNull("Ui") is null) PostavUi();
        _stav = GetNodeOrNull<Label>("Ui/Panel/Stav");
        Legenda = GetNodeOrNull<Control>("Ui/Legenda");
        SestavLegendu();
        PohledCelek();
        ObnovStav(0);
    }

    public override void _Process(double dt)
    {
        _dt.Add(dt);
        if (_dt.Count > 90) _dt.RemoveAt(0);
        _fpsOkno++;
        if (_fpsOkno % 20 == 0) ObnovStav(Fps());
    }

    public double Fps()
    {
        if (_dt.Count < 5) return 0;
        double prumer = _dt.Average();
        return prumer > 1e-6 ? 1.0 / prumer : 0;
    }

    public void SkryjUi(bool skryt)
    {
        if (GetNodeOrNull("Ui") is CanvasLayer ui) ui.Visible = !skryt;
    }

    public void SkryjLegendu(bool skryt)
    {
        if (Legenda is not null) Legenda.Visible = !skryt;
    }

    public void PohledCelek()
    {
        float s = Blok.RozmerM > 0 ? Blok.RozmerM : 128f;
        Rig.Nastav(new Vector3(s * 0.5f, 36f, s * 0.5f), ZoomCelek);
    }

    public void PohledStred()
    {
        float s = Blok.RozmerM > 0 ? Blok.RozmerM : 128f;
        Rig.Nastav(new Vector3(s * 0.72f, 34f, s * 0.72f), ZoomStred);
    }

    public void PohledDetail()
    {
        float s = Blok.RozmerM > 0 ? Blok.RozmerM : 128f;
        // roh řezu +X / +Z, střed výšky vrstev
        Rig.Nastav(new Vector3(s * 0.92f, 32f, s * 0.92f), ZoomDetail);
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is InputEventKey k && k.Pressed && !k.Echo)
        {
            if (k.Keycode == Key.Key1) { PohledCelek(); GetViewport().SetInputAsHandled(); }
            if (k.Keycode == Key.Key2) { PohledStred(); GetViewport().SetInputAsHandled(); }
            if (k.Keycode == Key.Key3) { PohledDetail(); GetViewport().SetInputAsHandled(); }
            if (k.Keycode == Key.L)
            {
                if (Legenda is not null) Legenda.Visible = !Legenda.Visible;
                GetViewport().SetInputAsHandled();
            }
        }
    }

    void PripravKameru()
    {
        Rig.ZoomMinimum = 18f;
        Rig.ZoomMaximum = 200f;
        Rig.VzdalenostKamery = 400f;
        Rig.Daleko = 800f;
        if (Rig.Kamera is not null)
        {
            Rig.Kamera.Near = 0.5f;
            Rig.Kamera.Far = 800f;
        }
    }

    void SestavLegendu()
    {
        var box = GetNodeOrNull<VBoxContainer>("Ui/Legenda/Svit/Radek");
        if (box is null || Blok.Posledni is null) return;
        foreach (var c in box.GetChildren()) c.QueueFree();
        var nadpis = new Label { Text = "Legenda vrstev" };
        nadpis.AddThemeColorOverride("font_color", Colors.White);
        box.AddChild(nadpis);
        foreach (int id in Blok.Posledni.Materialy)
        {
            var z = BarvyVrstev.ZaznamId(id);
            var radek = new HBoxContainer();
            var vzorek = new ColorRect
            {
                CustomMinimumSize = new Vector2(18, 18),
                Color = new Color(z.R / 255f, z.G / 255f, z.B / 255f),
            };
            var txt = new Label { Text = $"{z.Id}  {z.Nazev}" };
            txt.AddThemeColorOverride("font_color", Colors.White);
            radek.AddChild(vzorek);
            radek.AddChild(txt);
            box.AddChild(radek);
        }
    }

    void ObnovStav(double fps)
    {
        if (_stav is null || Blok.Posledni is null || Blok.Mrizka is null) return;
        int n = Blok.Mrizka.Nx;
        _stav.Text =
            $"blok {Blok.BlokIx},{Blok.BlokIy}  {Blok.RozmerM:0}×{Blok.RozmerM:0} m  krok {Blok.KrokM:0.##} m ({n}×{n})"
            + $"  ·  stěn {Blok.Posledni.Sten}  materiálů {Blok.Posledni.Materialy.Length}"
            + $"  ·  vzorek {Blok.CasVzorkuMs:0} ms, síť {Blok.CasSiteMs:0} ms"
            + (fps > 0 ? $"  ·  {fps:0.0} FPS" : "")
            + "   ·   1 celek, 2 střed, 3 detail, L legenda, kolečko zoom";
    }

    void PostavScenu()
    {
        var env = new WorldEnvironment { Name = "Prostredi" };
        env.Environment = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Color,
            BackgroundColor = new Color(0.10f, 0.11f, 0.12f),
            AmbientLightSource = Godot.Environment.AmbientSource.Color,
            AmbientLightColor = new Color(1, 1, 1),
            AmbientLightEnergy = 1.0f,
        };
        AddChild(env);
        var svetlo = new DirectionalLight3D
        {
            Name = "Svetlo",
            LightEnergy = 0.4f,
        };
        svetlo.RotationDegrees = new Vector3(-50, 45, 0);
        AddChild(svetlo);
        var kam = new IsoKamera { Name = "IsoKamera" };
        AddChild(kam);
        var blok = new IsoSvetBlok { Name = "Blok" };
        AddChild(blok);
    }

    void PostavUi()
    {
        var ui = new CanvasLayer { Name = "Ui" };
        var panel = new PanelContainer { Name = "Panel" };
        panel.SetAnchorsPreset(Control.LayoutPreset.TopWide);
        panel.OffsetBottom = 48;
        var stav = new Label { Name = "Stav", AutowrapMode = TextServer.AutowrapMode.WordSmart };
        stav.AddThemeColorOverride("font_color", Colors.White);
        panel.AddChild(stav);
        ui.AddChild(panel);

        var legenda = new PanelContainer { Name = "Legenda" };
        legenda.SetAnchorsPreset(Control.LayoutPreset.RightWide);
        legenda.OffsetLeft = -340;
        legenda.OffsetTop = 56;
        legenda.OffsetBottom = -8;
        var svit = new ScrollContainer { Name = "Svit" };
        var box = new VBoxContainer { Name = "Radek" };
        box.AddThemeConstantOverride("separation", 4);
        svit.AddChild(box);
        legenda.AddChild(svit);
        ui.AddChild(legenda);
        AddChild(ui);
    }
}
