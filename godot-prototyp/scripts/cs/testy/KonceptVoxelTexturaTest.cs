using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using Willage.Koncepty;
using WillagePrototyp.Koncepty.Voxel;

namespace WillagePrototyp.Testy;

/// <summary>
/// Headless / Xvfb test scény konceptu voxel-textura.
/// Spuštění: Godot_mono --path godot-prototyp res://nastroje/testy/KonceptVoxelTexturaTest.tscn -- --snimky=složka
/// </summary>
public partial class KonceptVoxelTexturaTest : Node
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
        GD.Print($"- koncept voxel-textura ({DisplayServer.GetName()})");

        var sc = GD.Load<PackedScene>("res://nastroje/koncepty/voxel-textura/KonceptVoxelTextura.tscn");
        Je(sc is not null, "scéna KonceptVoxelTextura.tscn se načte");
        var k = sc!.Instantiate<KonceptVoxelTextura>();
        AddChild(k);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

        Je(k.PerVoxel is not null && k.Svet is not null && k.BlokA is not null && k.BlokB is not null && k.Rig is not null,
            "uzly CameraRig, VoxelBlok (4×) jsou ve scéně");
        Je(k.PerVoxel.Rezim == RezimUv.PerVoxel && k.Svet.Rezim == RezimUv.Svet, "porovnání: vlevo per-voxel, vpravo svět");
        Je(Math.Abs(VoxelSit.BunkaM - 0.25f) < 1e-8, "buňka 0,25 m");
        Je(k.PerVoxel.Posledni is { Sten: 384 } && k.Svet.Posledni is { Sten: 384 },
            $"výkus 384 stěn (per-voxel {k.PerVoxel.Posledni?.Sten}, svět {k.Svet.Posledni?.Sten})");
        Je(k.BlokA.Posledni is { Sten: > 0 } && k.BlokB.Posledni is { Sten: > 0 }, "dva bloky se schody mají mesh");
        // šev: kde jsou oba bloky plné, stěna je vykulena; na stylu schodů (y = 4, výška 1,0–1,25 m) je stupeň u B
        Je(k.BlokA.Posledni!.Vrcholy.All(v => !(v.Nx == 1 && Math.Abs(v.X - 2) < 1e-5)),
            "levý blok nemá +X stěnu na švu (soused je tam plný)");
        Je(k.BlokB.Posledni!.Vrcholy.Where(v => v.Nx == -1 && Math.Abs(v.X) < 1e-5).All(v => v.Y >= 1f - 1e-5)
            && k.BlokB.Posledni.Vrcholy.Any(v => v.Nx == -1 && Math.Abs(v.X) < 1e-5 && v.Y >= 1f - 1e-5),
            "pravý blok má na švu jen stupeň schodů (y ≥ 1 m)");
        Je(k.Svet.MaterialOverride is ShaderMaterial sm && (int)sm.GetShaderParameter("rezim") == 1,
            "shader pravého bloku je v režimu world-space");
        Je(k.PerVoxel.MaterialOverride is ShaderMaterial sm0 && (int)sm0.GetShaderParameter("rezim") == 0,
            "shader levého bloku je per-voxel");
        Je(ResourceLoader.Exists(KonceptVoxelTextura.TexturaCesta), "textura pískovce je v projektu");

        k.SkryjUi(true);
        k.PohledPorovnani();
        for (int i = 0; i < 12; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await Snimek("01-per-voxel-vs-globalni.png");

        k.PohledHrana();
        for (int i = 0; i < 8; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await Snimek("02-detail-hrany.png");

        k.PohledDvaBloky();
        for (int i = 0; i < 8; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await Snimek("03-dva-bloky.png");

        // posun jen pravého: šev se otevře, stěny se objeví, textura zůstane ukotvená (měřítko / offset beze změny)
        float mer = k.Mereno;
        k.Nastav(mer, Vector3.Zero, Vector3.Zero, 0.5f);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        Je(k.BlokB.Position.X == 2.5f && k.BlokA.Position.X == 0,
            "posun jen pravého o 0,5 m (mezera na švu)");
        Je(k.BlokA.Posledni!.Vrcholy.Any(v => v.Nx == 1 && Math.Abs(v.X - 2) < 1e-5)
            && k.BlokB.Posledni!.Vrcholy.Any(v => v.Nx == -1 && Math.Abs(v.X) < 1e-5),
            "po odsunutí se na švu objeví stěny");
        Je(k.Svet.MaterialOverride is ShaderMaterial sm2 && Mathf.IsEqualApprox((float)sm2.GetShaderParameter("metry_na_opakovani"), mer),
            "měřítko textury se posunem bloku nezmění");
        k.PohledDvaBloky();
        for (int i = 0; i < 8; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await Snimek("04-dva-bloky-mezera.png");
        k.Nastav(mer, Vector3.Zero, Vector3.Zero, 0);

        GD.Print($"OK {_ok}, chyb {_chyb}");
        GetTree().Quit(_chyb == 0 ? 0 : 1);
    }
}
