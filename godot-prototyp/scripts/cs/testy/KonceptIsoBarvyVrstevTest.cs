using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using Willage.Koncepty;
using WillagePrototyp.Koncepty.IsoBarvy;
using WillagePrototyp.Koncepty.Voxel;

namespace WillagePrototyp.Testy;

/// <summary>
/// Test scény konceptu iso-barvy-vrstev.
/// Spuštění: Godot_mono --path godot-prototyp res://nastroje/testy/KonceptIsoBarvyVrstevTest.tscn -- --snimky=složka
/// </summary>
public partial class KonceptIsoBarvyVrstevTest : Node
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
        GD.Print($"- koncept iso-barvy-vrstev ({DisplayServer.GetName()})");

        Je(ResourceLoader.Exists(IsoSvetBlok.ShaderCesta), "shader iso_barvy_vrstev");
        var sc = GD.Load<PackedScene>("res://nastroje/koncepty/iso-barvy-vrstev/KonceptIsoBarvyVrstev.tscn");
        Je(sc is not null, "scéna KonceptIsoBarvyVrstev.tscn se načte");
        var sw = Stopwatch.StartNew();
        var k = sc!.Instantiate<KonceptIsoBarvyVrstev>();
        AddChild(k);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        GD.Print($"  scéna _Ready {sw.ElapsedMilliseconds} ms (vzorek {k.Blok.CasVzorkuMs:0} ms, síť {k.Blok.CasSiteMs:0} ms, ctor geo {k.Blok.CasGeoCtorMs:0} ms)");

        Je(k.Rig is not null && k.Blok is not null, "uzly IsoKamera a IsoSvetBlok jsou ve scéně");
        Je(k.Rig.Kamera.Projection == Camera3D.ProjectionType.Orthogonal, "kamera je ortografická");
        Je(Mathf.IsEqualApprox(IsoKamera.Azimut, Mathf.Pi / 4f)
           && Mathf.IsEqualApprox(IsoKamera.Vyskac, 0.6154797f),
            "pevný iso úhel 45° / 35,264°");
        Je(k.Rig.ZoomMinimum >= 10f && k.Rig.ZoomMaximum > k.Rig.ZoomMinimum,
            $"rozsah zoomu scény {k.Rig.ZoomMinimum}–{k.Rig.ZoomMaximum}");
        Je(Mathf.IsEqualApprox(k.Rig.Zoom, Mathf.Clamp(k.Rig.Zoom, k.Rig.ZoomMinimum, k.Rig.ZoomMaximum)),
            $"zoom {k.Rig.Zoom} je v rozsahu scény");

        Je(k.Blok.Mrizka is not null && k.Blok.RozmerM >= 127.9f, $"vzorek pokrývá blok {k.Blok.RozmerM:0.##} m");
        Je(k.Blok.Posledni is { Sten: > 0 }, $"síť má {k.Blok.Posledni?.Sten} stěn");
        Je(k.Blok.Posledni!.Vrcholy.All(v => v.Nx >= -1e-4f && v.Ny >= -1e-4f && v.Nz >= -1e-4f),
            "ve scéně jen přivrácené normály +X/+Y/+Z");
        Je(k.Blok.Posledni.Materialy.All(BarvyVrstev.Ma),
            $"všechny materiály sítě jsou v tabulce ({k.Blok.Posledni.Materialy.Length})");
        Je(k.Blok.Posledni.Vrcholy.Any(v => v.Ny > 0.5f)
           && k.Blok.Posledni.Vrcholy.Any(v => v.Nx > 0.5f)
           && k.Blok.Posledni.Vrcholy.Any(v => v.Nz > 0.5f),
            "jsou zastoupené vrch i oba viditelné boky");
        Je(k.Legenda is not null && k.Legenda.Visible, "legenda je ve scéně a viditelná");

        k.SkryjLegendu(false);
        k.PohledCelek();
        for (int i = 0; i < 16; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await Snimek("01-iso-celek.png");

        k.PohledDetail();
        for (int i = 0; i < 12; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await Snimek("02-detail-boku.png");

        k.PohledCelek();
        k.SkryjLegendu(false);
        if (k.Legenda is not null) k.Legenda.Visible = true;
        for (int i = 0; i < 8; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await Snimek("03-legenda.png");

        // FPS přes 60 snímků po sestavení
        var dts = new System.Collections.Generic.List<double>();
        for (int i = 0; i < 60; i++)
        {
            var t0 = Time.GetTicksUsec();
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            dts.Add((Time.GetTicksUsec() - t0) / 1e6);
        }
        double avg = dts.Average();
        double fps = avg > 1e-6 ? 1.0 / avg : 0;
        double p5 = dts.OrderBy(x => x).ElementAt(dts.Count / 20);
        double fpsP95 = p5 > 1e-6 ? 1.0 / p5 : 0;
        GD.Print($"  FPS průměr {fps:0.1}, 95p {fpsP95:0.1}  (renderer {DisplayServer.GetName()}, {Engine.GetFramesPerSecond()} Engine.FPS)");
        Je(fps > 5, $"průměrné FPS {fps:0.1} (llvmpipe může být nízké, práh 5)");

        GD.Print($"VYSLEDEK: OK {_ok}, chyb {_chyb}");
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        GetTree().Quit(_chyb == 0 ? 0 : 1);
    }
}
