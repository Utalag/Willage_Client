using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using Willage.Koncepty.Hra;
using WillagePrototyp.Koncepty.HraVegetace;
using WillagePrototyp.Koncepty.Voxel;

namespace WillagePrototyp.Testy;

/// <summary>
/// Ověření referenční scény (návod pro Jana). Není to Janova herní scéna.
/// Godot_mono --path godot-prototyp res://nastroje/testy/KonceptHraVegetaceTest.tscn -- --snimky=složka
/// </summary>
public partial class KonceptHraVegetaceTest : Node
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
        GD.Print($"- koncept hra-vegetace reference ({DisplayServer.GetName()})");

        Je(ResourceLoader.Exists(VegetaceVrstva.ShaderCesta), "shader hra_vegetace");
        var sc = GD.Load<PackedScene>("res://nastroje/koncepty/hra-vegetace/reference/ReferenceHraVegetace.tscn");
        Je(sc is not null, "referenční scéna se načte");
        var root = sc!.Instantiate<Node3D>();
        AddChild(root);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

        var teren = root.GetNode<TerenPlocha>("Teren");
        var veg = root.GetNode<VegetaceVrstva>("Vegetace");
        var kam = root.GetNode<IsoKamera>("IsoKamera");

        Je(teren.Model is not null && teren.Model.SirkaM >= 255.9f && teren.Model.DelkaM >= 255.9f,
            $"plocha {teren.Model?.SirkaM}×{teren.Model?.DelkaM} m");
        Je(Mathf.IsZeroApprox(teren.Model!.VyskaV(10, 20) - teren.Model.VyskaV(200, 200)),
            "výška plochy je konstantní");
        Je(kam.Kamera.Projection == Camera3D.ProjectionType.Orthogonal, "kamera je ortografická");
        Je(Mathf.IsEqualApprox(IsoKamera.Azimut, Mathf.Pi / 4f)
           && Mathf.IsEqualApprox(IsoKamera.Vyskac, 0.6154797f),
            "pevný iso úhel 45° / 35,264°");
        Je(kam.ZoomMinimum >= 10f && kam.Zoom <= kam.ZoomMaximum,
            $"zoom {kam.Zoom} v rozsahu {kam.ZoomMinimum}–{kam.ZoomMaximum}");

        var ocek = VegetaceRozlozeni.Rozmist(teren.Model, new ParametryVegetace { Seed = veg.Seed });
        Je(veg.Rostliny.Count == ocek.Count, $"vegetace ve scéně = C# data ({veg.Rostliny.Count})");
        Je(veg.Rostliny.SequenceEqual(ocek), "instance odpovídají deterministickému rozmístění seed 1");
        foreach (var druh in Enum.GetValues<DruhVegetace>())
            Je(veg.Pocet(druh) > 0, $"ve scéně je {druh} ({veg.Pocet(druh)})");

        // krok 1 návodu: jen plocha
        veg.Skryt(true);
        kam.Nastav(new Vector3(teren.SirkaM * 0.5f, 1f, teren.DelkaM * 0.5f), 200f);
        for (int i = 0; i < 12; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await Snimek("01-plocha-kamera.png");

        // krok 2: vegetace celek + detail
        veg.Skryt(false);
        for (int i = 0; i < 10; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await Snimek("02-vegetace-celek.png");

        var strom = veg.Rostliny.First(r => r.Druh == DruhVegetace.Listnac && r.Faze == FazeRustu.Dospely);
        kam.Nastav(new Vector3(strom.X, 1.6f, strom.Z), 36f);
        for (int i = 0; i < 10; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await Snimek("03-vegetace-detail.png");

        var dts = new System.Collections.Generic.List<double>();
        kam.Nastav(new Vector3(teren.SirkaM * 0.5f, 1f, teren.DelkaM * 0.5f), 200f);
        for (int i = 0; i < 8; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        for (int i = 0; i < 60; i++)
        {
            var t0 = Time.GetTicksUsec();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            dts.Add((Time.GetTicksUsec() - t0) / 1e6);
        }
        double avg = dts.Average();
        double fps = avg > 1e-6 ? 1.0 / avg : 0;
        GD.Print($"  FPS (ProcessFrame, llvmpipe) průměr {fps:0.1}, Engine.FPS {Engine.GetFramesPerSecond()}, rostlin {veg.Rostliny.Count}");
        Je(fps > 5 || Engine.GetFramesPerSecond() > 5, $"FPS měřitelné ({fps:0.1} / Engine {Engine.GetFramesPerSecond()})");

        GD.Print($"VYSLEDEK: OK {_ok}, chyb {_chyb}");
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        GetTree().Quit(_chyb == 0 ? 0 : 1);
    }
}
