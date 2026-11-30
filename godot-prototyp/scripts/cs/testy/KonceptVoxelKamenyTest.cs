using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using Willage.Koncepty;
using WillagePrototyp.Koncepty.Voxel;

namespace WillagePrototyp.Testy;

/// <summary>
/// Headless / Xvfb test scény konceptu voxel-kameny.
/// Spuštění: Godot_mono --path godot-prototyp res://nastroje/testy/KonceptVoxelKamenyTest.tscn -- --snimky=složka
/// </summary>
public partial class KonceptVoxelKamenyTest : Node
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
        GD.Print($"- koncept voxel-kameny ({DisplayServer.GetName()})");

        Je(ResourceLoader.Exists(KamenyOstrov.TexMasivni)
            && ResourceLoader.Exists(KamenyOstrov.TexVrstveny)
            && ResourceLoader.Exists(KamenyOstrov.TexLavicovy),
            "tři textury vápence jsou v projektu");
        Je(ResourceLoader.Exists(KamenyOstrov.ShaderCesta), "shader vapenec_triplanar je v projektu");

        var sc = GD.Load<PackedScene>("res://nastroje/koncepty/voxel-kameny/KonceptVoxelKameny.tscn");
        Je(sc is not null, "scéna KonceptVoxelKameny.tscn se načte");
        var k = sc!.Instantiate<KonceptVoxelKameny>();
        AddChild(k);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

        Je(k.Ostrov is not null && k.Kostky is not null && k.Rig is not null,
            "uzly CameraRig, KamenyOstrov, VoxelBlok jsou ve scéně");

        var ocek = KamenRozlozeni.Rozloz(KamenRozlozeni.Ostrov(1), 1);
        Je(k.Ostrov.PocetInstanci == ocek.Count && k.Ostrov.Umisteni.Count == ocek.Count,
            $"instancí {k.Ostrov.PocetInstanci} = C# rozložení ({ocek.Count})");
        Je(k.Ostrov.Umisteni.Any(u => u.Spicaty) && k.Ostrov.Umisteni.Any(u => !u.Spicaty),
            "ve scéně jsou špičaté i obyčejné kameny");
        Je(k.Ostrov.Umisteni.Any(u => u.SirkaBunek == 2), "ve scéně je aspoň jedna lavice 2×1");
        Je(k.Ostrov.GetChildren().OfType<MultiMeshInstance3D>().Any(), "kameny jsou v MultiMesh");
        Je(k.Kostky.Rezim == RezimUv.Svet && k.Kostky.Posledni is { Sten: > 0 },
            "srovnávací kostky: world-space mesh ostrova");
        Je(k.Ostrov.Bunky.SequenceEqual(k.Kostky.Bunky), "kameny i kostky sdílí stejná data ostrova");
        Je(!k.FindChildren("*", "", true, false).Any(n =>
                n.Name.ToString().Contains("Trav", StringComparison.OrdinalIgnoreCase)
                || n.Name.ToString().Contains("Kvet", StringComparison.OrdinalIgnoreCase)
                || n.Name.ToString().Contains("Lian", StringComparison.OrdinalIgnoreCase)),
            "ve scéně není tráva, květ ani liána");

        // determinismus: druhé sestavení stejný počet i první transformace
        var t0 = k.Ostrov.Xform(k.Ostrov.Umisteni[0]);
        int n0 = k.Ostrov.PocetInstanci;
        k.Ostrov.Sestav();
        Je(k.Ostrov.PocetInstanci == n0 && k.Ostrov.Xform(k.Ostrov.Umisteni[0]) == t0,
            "druhé Sestav() dá stejný počet a stejnou první transformaci");

        k.SkryjUi(true);
        k.PohledOstrov();
        for (int i = 0; i < 12; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await Snimek("01-ostrov-isometrie.png");

        k.PohledDetail();
        for (int i = 0; i < 8; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await Snimek("02-detail-kameny.png");

        k.PohledPorovnani();
        for (int i = 0; i < 8; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await Snimek("03-porovnani-kostky.png");

        GD.Print($"OK {_ok}, chyb {_chyb}");
        GetTree().Quit(_chyb == 0 ? 0 : 1);
    }
}
