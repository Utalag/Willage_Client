using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using Willage.Koncepty;
using WillagePrototyp.Koncepty.Voxel;

namespace WillagePrototyp.Testy;

/// <summary>
/// Headless / Xvfb test scény konceptu voxel-autotile.
/// Spuštění: Godot_mono --path godot-prototyp res://nastroje/testy/KonceptVoxelAutotileTest.tscn -- --snimky=složka
/// </summary>
public partial class KonceptVoxelAutotileTest : Node
{
    int _ok, _chyb;
    void Je(bool c, string co) { if (c) { _ok++; GD.Print("  OK: ", co); } else { _chyb++; GD.Print("  CHYBA: ", co); } }
    static string Arg(string k, string d) => OS.GetCmdlineUserArgs().FirstOrDefault(a => a.StartsWith("--" + k + "="))?.Split('=', 2)[1] ?? d;
    string _snimky = "";
    bool Renderer => DisplayServer.GetName() != "headless";

    async Task Snimek(string jmeno)
    {
        if (_snimky == "" || !Renderer) return;
        for (int i = 0; i < 8; i++) await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        var cil = System.IO.Path.Combine(_snimky, jmeno);
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(cil)!);
        GetViewport().GetTexture().GetImage().SavePng(cil);
        GD.Print($"  snímek {jmeno}");
    }

    public override async void _Ready()
    {
        _snimky = Arg("snimky", "");
        if (Renderer)
        {
            var v = Arg("velikost", "1600x900").Split('x');
            GetWindow().Size = new Vector2I(int.Parse(v[0]), int.Parse(v[1]));
        }
        GD.Print($"- koncept voxel-autotile ({DisplayServer.GetName()})");

        for (int i = 0; i < 16; i++)
            Je(ResourceLoader.Exists($"{AutotileBlok.GlyphSlozka}{i:00}.png"), $"glyph {i:00}.png");
        Je(ResourceLoader.Exists($"{AutotileBlok.GlyphSlozka}16-karta.png"), "karta 16-karta.png");
        Je(ResourceLoader.Exists(AutotileBlok.ShaderCesta), "shader autotile_glyph");

        var sc = GD.Load<PackedScene>("res://nastroje/koncepty/voxel-autotile/KonceptVoxelAutotile.tscn");
        Je(sc is not null, "scéna KonceptVoxelAutotile.tscn se načte");
        var k = sc!.Instantiate<KonceptVoxelAutotile>();
        AddChild(k);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

        Je(k.Rig is not null && k.Blok is not null, "uzly IsoKamera a AutotileBlok jsou ve scéně");
        Je(k.Rig.Kamera.Projection == Camera3D.ProjectionType.Orthogonal, "kamera je ortografická");
        Je(Mathf.IsEqualApprox(k.Rig.Zoom, Mathf.Clamp(k.Rig.Zoom, IsoKamera.ZoomMin, IsoKamera.ZoomMax)),
            $"zoom {k.Rig.Zoom} je v rozsahu {IsoKamera.ZoomMin}–{IsoKamera.ZoomMax}");
        // úhel nejde měnit orbitálně — konstanty
        Je(Mathf.IsEqualApprox(IsoKamera.Azimut, Mathf.Pi / 4f)
            && Mathf.IsEqualApprox(IsoKamera.Vyskac, 0.6154797f),
            "pevný iso úhel 45° / 35,264°");

        Je(k.Blok.Posledni is { Sten: > 0 }, $"síť má {k.Blok.Posledni?.Sten} stěn");
        Je(k.Blok.Posledni!.Vrcholy.All(v => v.Nx >= -1e-4f && v.Ny >= -1e-4f && v.Nz >= -1e-4f),
            "ve scéně jen přivrácené normály (+X/+Y/+Z a karty)");
        var ocek = AutotileSit.Sestav(AutotileMask.OstrovSDirami(1));
        Je(k.Blok.Posledni.Sten == ocek.Sten && k.Blok.Posledni.Karet == ocek.Karet,
            $"Godot síť = C# ({ocek.Sten} stěn, {ocek.Karet} karet)");
        var masek = k.Blok.Posledni.Steny.Where(s => !s.Karta).Select(s => s.Maska).Distinct().Count();
        Je(masek >= 8, $"ve scéně je {masek} různých masek");

        k.SkryjUi(true);
        k.PohledCelek();
        for (int i = 0; i < 12; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await Snimek("01-iso-celek.png");

        k.PohledDetail();
        for (int i = 0; i < 8; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await Snimek("02-detail-znaky.png");

        k.PohledCelek();
        for (int i = 0; i < 6; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await Snimek("03-pred-odebranim.png");

        // odeber pár buněk z temene (hledej plné s obnaženou +Y)
        var kOdebrani = k.Blok.Posledni.Steny
            .Where(s => !s.Karta && s.Smer == SmerSteny.PlusY && s.Y >= 5)
            .Select(s => (s.X, s.Y, s.Z))
            .Distinct()
            .Take(6)
            .ToArray();
        int n0 = k.Blok.Posledni.Sten;
        int odebr = k.OdeberBunky(kOdebrani);
        Je(odebr == kOdebrani.Length && odebr >= 3, $"odebráno {odebr} buněk");
        Je(k.Blok.Posledni!.Sten != n0, "po odebrání se síť změnila");
        var znovu = AutotileMask.PoleMasky(k.Blok.Bunky);
        Je(k.Blok.Masky.SequenceEqual(znovu), "masky po odebrání sedí s plným přepočtem");

        k.PohledCelek();
        for (int i = 0; i < 8; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await Snimek("04-po-odebrani.png");

        // zoom je omezený
        k.Rig.NastavZoom(0.5f);
        Je(k.Rig.Zoom == IsoKamera.ZoomMin, "zoom pod minimum se ořízne");
        k.Rig.NastavZoom(99f);
        Je(k.Rig.Zoom == IsoKamera.ZoomMax, "zoom nad maximum se ořízne");
        k.PohledCelek();

        GD.Print($"OK {_ok}, chyb {_chyb}");
        GetTree().Quit(_chyb == 0 ? 0 : 1);
    }
}
