using Godot;
using Willage.Koncepty;

namespace WillagePrototyp.Koncepty.Voxel;

/// <summary>
/// Scéna konceptu: vlevo ostrov z vápencových kamenů, vpravo stejná data jako holé kostky.
/// Tráva, květy a liány tu nejsou.
/// </summary>
public partial class KonceptVoxelKameny : Node3D
{
    public CameraRig Rig { get; private set; } = null!;
    public KamenyOstrov Ostrov { get; private set; } = null!;
    public VoxelBlok Kostky { get; private set; } = null!;
    public Node3D Porovnani { get; private set; } = null!;

    public const float MetryNaOpakovani = 1.2f;
    public const string TexSrovnani = KamenyOstrov.TexVrstveny;

    public override void _Ready()
    {
        if (GetNodeOrNull("Svetlo") is null) PostavScenu();
        Rig = GetNode<CameraRig>("CameraRig");
        Porovnani = GetNode<Node3D>("Porovnani");
        Ostrov = GetNode<KamenyOstrov>("Porovnani/Ostrov");
        Kostky = GetNode<VoxelBlok>("Porovnani/Kostky");

        var bunky = KamenRozlozeni.Ostrov(Ostrov.Seed);
        Ostrov.Bunky = bunky;
        Ostrov.MetryNaOpakovani = MetryNaOpakovani;
        Ostrov.Sestav();

        Kostky.Textura = GD.Load<Texture2D>(TexSrovnani);
        Kostky.Rezim = RezimUv.Svet;
        Kostky.Bunky = bunky;
        Kostky.MetryNaOpakovani = MetryNaOpakovani;
        Kostky.Sestav();
        var km = new ShaderMaterial();
        km.Shader = GD.Load<Shader>(KamenyOstrov.ShaderCesta);
        km.SetShaderParameter("albedo", Kostky.Textura);
        km.SetShaderParameter("albedo_vrch", GD.Load<Texture2D>(KamenyOstrov.TexMasivni));
        km.SetShaderParameter("metry_na_opakovani", MetryNaOpakovani);
        km.SetShaderParameter("albedo_nasobek", 0.82f);
        Kostky.MaterialOverride = km;

        if (GetNodeOrNull("Ui") is null) PostavUi();
        PohledOstrov();
    }

    public void SkryjUi(bool skryt)
    {
        if (GetNodeOrNull("Ui") is CanvasLayer ui) ui.Visible = !skryt;
    }

    public void PohledOstrov()
    {
        Ostrov.Visible = true;
        Kostky.Visible = false;
        Popis("PopisOstrov", true);
        Popis("PopisKostky", false);
        Rig.Nastav(new Vector3(1.0f, 0.70f, 1.0f), 0.95f, 0.36f, 4.3f);
    }

    public void PohledDetail()
    {
        Ostrov.Visible = true;
        Kostky.Visible = false;
        Popis("PopisOstrov", false);
        Popis("PopisKostky", false);
        // bok ostrova: spáry, sražené hrany, vrstvy vápence (pohled na −X stěnu)
        Rig.Nastav(new Vector3(0.20f, 1.15f, 1.00f), -0.75f, 0.22f, 2.35f);
    }

    public void PohledPorovnani()
    {
        Ostrov.Visible = true;
        Kostky.Visible = true;
        Popis("PopisOstrov", true);
        Popis("PopisKostky", true);
        Rig.Nastav(new Vector3(1.9f, 0.70f, 1.0f), 0.95f, 0.36f, 5.8f);
    }

    void Popis(string jmeno, bool vis)
    {
        if (Porovnani.GetNodeOrNull<Label3D>(jmeno) is { } l) l.Visible = vis;
    }

    void PostavScenu()
    {
        var env = new WorldEnvironment { Name = "Prostredi" };
        env.Environment = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Color,
            BackgroundColor = new Color(0.08f, 0.07f, 0.06f),
            AmbientLightSource = Godot.Environment.AmbientSource.Color,
            AmbientLightColor = new Color(0.42f, 0.40f, 0.36f),
            AmbientLightEnergy = 0.42f,
        };
        AddChild(env);
        var svetlo = new DirectionalLight3D
        {
            Name = "Svetlo",
            Rotation = new Vector3(Mathf.DegToRad(-50), Mathf.DegToRad(40), 0),
            ShadowEnabled = true,
            LightEnergy = 1.25f,
        };
        AddChild(svetlo);
        var rig = GD.Load<PackedScene>("res://nastroje/koncepty/voxel-textura/CameraRig.tscn").Instantiate<CameraRig>();
        rig.Name = "CameraRig";
        AddChild(rig);
        var porov = new Node3D { Name = "Porovnani" };
        AddChild(porov);
        var ostrov = new KamenyOstrov { Name = "Ostrov" };
        porov.AddChild(ostrov);
        var scBlok = GD.Load<PackedScene>("res://nastroje/koncepty/voxel-textura/VoxelBlok.tscn");
        var kostky = scBlok.Instantiate<VoxelBlok>();
        kostky.Name = "Kostky";
        kostky.Position = new Vector3(2.8f, 0, 0);
        porov.AddChild(kostky);
        var lo = new Label3D { Name = "PopisOstrov", Text = "kameny (vápenec)", FontSize = 48, PixelSize = 0.006f, Position = new Vector3(1.0f, 2.35f, 1.0f), OutlineSize = 6, Billboard = BaseMaterial3D.BillboardModeEnum.Enabled };
        var lk = new Label3D { Name = "PopisKostky", Text = "holé kostky", FontSize = 48, PixelSize = 0.006f, Position = new Vector3(3.8f, 2.35f, 1.0f), OutlineSize = 6, Billboard = BaseMaterial3D.BillboardModeEnum.Enabled };
        porov.AddChild(lo); porov.AddChild(lk);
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
        panel.AddChild(new Label { Text = "Koncept: vápencové kameny na bokách ostrova 8×8×8  (buňka 0,25 m, bez trávy)" });
        var rady = new HBoxContainer();
        panel.AddChild(rady);
        rady.AddChild(Tlacitko("Ostrov", PohledOstrov));
        rady.AddChild(Tlacitko("Detail boků", PohledDetail));
        rady.AddChild(Tlacitko("Srovnání s kostkami", PohledPorovnani));
    }

    static Button Tlacitko(string text, System.Action akce)
    {
        var b = new Button { Text = text };
        b.Pressed += akce;
        return b;
    }
}
