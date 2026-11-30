using Godot;
using Willage.Koncepty;

namespace WillagePrototyp.Koncepty.Voxel;

/// <summary>
/// Scéna konceptu: pevná iso kamera, autotile ze znaků, klik přidá/odebere buňku.
/// LMB odebírá, RMB přidá na vnější stranu stěny, R reset, kolečko zoom.
/// </summary>
public partial class KonceptVoxelAutotile : Node3D
{
    public IsoKamera Rig { get; private set; } = null!;
    public AutotileBlok Blok { get; private set; } = null!;
    Label? _stav;

    public override void _Ready()
    {
        if (GetNodeOrNull("Svetlo") is null) PostavScenu();
        Rig = GetNode<IsoKamera>("IsoKamera");
        Blok = GetNode<AutotileBlok>("Blok");
        Blok.Resetuj();
        if (GetNodeOrNull("Ui") is null) PostavUi();
        _stav = GetNodeOrNull<Label>("Ui/Panel/Stav");
        PohledCelek();
        ObnovStav();
    }

    public void SkryjUi(bool skryt)
    {
        if (GetNodeOrNull("Ui") is CanvasLayer ui) ui.Visible = !skryt;
    }

    public void PohledCelek() => Rig.Nastav(new Vector3(1.0f, 0.75f, 1.0f), 4.6f);

    public void PohledDetail() => Rig.Nastav(new Vector3(1.15f, 1.15f, 1.05f), 2.2f);

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is InputEventKey k && k.Pressed && !k.Echo)
        {
            if (k.Keycode == Key.R) { Blok.Resetuj(); ObnovStav(); GetViewport().SetInputAsHandled(); }
            if (k.Keycode == Key.H)
            {
                Blok.Karty = !Blok.Karty;
                Blok.Sestav(prepocitatPole: false);
                ObnovStav();
                GetViewport().SetInputAsHandled();
            }
        }
        if (e is InputEventMouseButton b && b.Pressed
            && b.ButtonIndex is MouseButton.Left or MouseButton.Right)
        {
            if (Klik(b.ButtonIndex == MouseButton.Right)) GetViewport().SetInputAsHandled();
        }
    }

    public bool Klik(bool pridat)
    {
        var cam = Rig.Kamera;
        if (cam is null) return false;
        var mpos = GetViewport().GetMousePosition();
        var orig = cam.ProjectRayOrigin(mpos);
        var dir = cam.ProjectRayNormal(mpos);
        var hit = Blok.Trefil(orig, dir);
        if (hit is null) return false;
        var st = hit.Value;
        bool ok = pridat
            ? PridejPred(st)
            : Blok.Odeber(st.X, st.Y, st.Z);
        if (ok) ObnovStav();
        return ok;
    }

    /// <summary>Pro testy a snímky: odeber konkrétní buňky bez myši.</summary>
    public int OdeberBunky(params (int X, int Y, int Z)[] bunky)
    {
        int n = 0;
        foreach (var (x, y, z) in bunky)
            if (Blok.Odeber(x, y, z)) n++;
        ObnovStav();
        return n;
    }

    bool PridejPred(StenaAutotile st)
    {
        var p = AutotileMask.BunkaPredStenou(st.X, st.Y, st.Z, st.Smer);
        return Blok.Pridej(p.X, p.Y, p.Z);
    }

    void ObnovStav()
    {
        if (_stav is null || Blok.Posledni is null) return;
        int masek = 0;
        var vid = new bool[16];
        foreach (var s in Blok.Posledni.Steny)
        {
            if (s.Karta) continue;
            if (!vid[s.Maska]) { vid[s.Maska] = true; masek++; }
        }
        int plnych = 0;
        foreach (var v in Blok.Bunky) if (v) plnych++;
        _stav.Text = $"buněk {plnych}, stěn {Blok.Posledni.Sten}, karet {Blok.Posledni.Karet}, různých masek {masek}/16   ·   LMB odeber, RMB přidej, R reset, H karty, kolečko zoom";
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
        // iso: slabé světlo stačí (shader je unshaded, ale ať scéna není prázdná)
        var svetlo = new DirectionalLight3D
        {
            Name = "Svetlo",
            Rotation = new Vector3(Mathf.DegToRad(-35.264f), Mathf.DegToRad(45), 0),
            LightEnergy = 0.6f,
        };
        AddChild(svetlo);
        var rig = new IsoKamera { Name = "IsoKamera" };
        AddChild(rig);
        var blok = new AutotileBlok { Name = "Blok" };
        AddChild(blok);
    }

    void PostavUi()
    {
        var ui = new CanvasLayer { Name = "Ui" };
        AddChild(ui);
        var panel = new VBoxContainer
        {
            Name = "Panel",
            Position = new Vector2(16, 16),
            CustomMinimumSize = new Vector2(720, 0),
        };
        ui.AddChild(panel);
        panel.AddChild(new Label { Text = "Koncept: autotile ze znaků, pevná iso kamera (buňka 0,25 m)" });
        panel.AddChild(new Label { Name = "Stav", Text = "" });
        var rady = new HBoxContainer();
        panel.AddChild(rady);
        rady.AddChild(Tlacitko("Celek", PohledCelek));
        rady.AddChild(Tlacitko("Detail", PohledDetail));
        rady.AddChild(Tlacitko("Reset (R)", () => { Blok.Resetuj(); ObnovStav(); }));
    }

    static Button Tlacitko(string text, System.Action akce)
    {
        var b = new Button { Text = text };
        b.Pressed += akce;
        return b;
    }
}
