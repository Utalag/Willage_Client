using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WillagePrototyp.Ui;

namespace WillagePrototyp.Testy;

/// <summary>
/// Knihovna UI: test galerie komponent (res://nastroje/ui/GalerieUi.tscn). Ověří, že galerie postaví všechny druhy komponent knihovny
/// (panely, vstupy, volby, náhledy, tabulka, štítky + průběh, ikony, akce, pipeline) a pod Xvfb uloží snímek (--snimky=složka).
/// Spuštění: Godot_mono [--headless] --path godot-prototyp res://nastroje/testy/GalerieUiTest.tscn -- [--snimky=/tmp/ui]
/// </summary>
public partial class GalerieUiTest : Node
{
    int _ok, _chyb;
    void Je(bool c, string co) { if (c) { _ok++; GD.Print("  OK: ", co); } else { _chyb++; GD.Print("  CHYBA: ", co); } }
    static string Arg(string k, string d) => OS.GetCmdlineUserArgs().FirstOrDefault(a => a.StartsWith("--" + k + "="))?.Split('=', 2)[1] ?? d;

    public override async void _Ready()
    {
        string snimky = Arg("snimky", ""); bool renderer = DisplayServer.GetName() != "headless";
        if (renderer) { var v = Arg("velikost", "1700x1000").Split('x'); GetWindow().Size = new Vector2I(int.Parse(v[0]), int.Parse(v[1])); }
        GD.Print($"- Knihovna UI: galerie komponent ({DisplayServer.GetName()})");
        var g = GD.Load<PackedScene>("res://nastroje/ui/GalerieUi.tscn").Instantiate<GalerieUi>();
        AddChild(g);
        for (int i = 0; i < 20; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        var p = g.Pocty;
        Je(p.GetValueOrDefault("panel-hlavni") == 2 && p.GetValueOrDefault("panel-hlaska") == 4 && p.GetValueOrDefault("panel-statistika") == 1, "panely: hlavní rozbalený/sbalený, 4 druhy hlášek, statistický");
        Je(new[] { "vstup-cislo", "vstup-zamcena", "vstup-posuvnik", "vstup-rozsah", "vstup-souradnice", "vstup-text", "vstup-seznam" }.All(k => p.GetValueOrDefault(k) == 1), "vstupy: číslo s jednotkou, zamčená, posuvník, rozsah, souřadnice, text, seznam");
        Je(new[] { "volba-prepinac", "volba-tlacitka", "volba-radio", "volba-checkbox", "volba-segment" }.All(k => p.GetValueOrDefault(k) == 1), "volby: přepínač, tlačítka, rádio, checkbox, segment");
        Je(new[] { "nahled-mapa", "nahled-3d", "nahled-profil", "tabulka", "progress", "akce" }.All(k => p.GetValueOrDefault(k) == 1) && p["stitek"] == 4 && p["ikona"] == IkonaUi.Sada.Length && p["pipeline"] == 10, "náhledy, tabulka, štítky ×4, průběh, ikony, akce, pipeline M0–M9");
        var rz = g.GetNode<KartaPanel>("%Vstupy").Obsah.GetChildren().OfType<EditorParametru>().ToList();
        Je(rz.Any(e => e.Zamceny && e.GetNodeOrNull("Zamek") is not null) && rz.Any(e => e.Dvojice is { Length: 2 }) && rz.Any(e => e.Prvek is OptionButton { Visible: true }), "řádky: zámek, dvojice [X,Y], rozbalovací seznam");
        var vol = g.GetNode<KartaPanel>("%Volby").Obsah.GetChildren().OfType<EditorParametru>().ToList();
        Je(vol.Any(e => e.TlacitkaVolby is { } tv && tv.GetChildCount() == 3) && vol.Any(e => e.Prvek is CheckButton), "volby: tlačítková volba (3) a přepínač");
        if (renderer && snimky != "")
        {
            for (int i = 0; i < 6; i++) await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            System.IO.Directory.CreateDirectory(snimky);
            GetViewport().GetTexture().GetImage().SavePng(System.IO.Path.Combine(snimky, "knihovna-ui-galerie.png"));
            GD.Print("  snímek knihovna-ui-galerie.png");
        }
        // Gen-UI 9: galerie ilustrací skupin (statický obrázek + rozbalitelný živý pohled)
        g.QueueFree();
        var gi = GD.Load<PackedScene>("res://nastroje/ui/GalerieIlustraci.tscn").Instantiate<GalerieIlustraci>(); AddChild(gi);
        for (int i = 0; i < 40; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        Je(gi.Panelu == 3 && gi.Receptu == Willage.Gen.Api.Ilustrace.KatalogVyrezu.Recepty.Count && gi.Obrazku == 35, $"galerie ilustrací: {gi.Panelu} panely, {gi.Receptu} receptů živého pohledu, {gi.Obrazku} statických obrázků");
        Je(gi.PanelSbaleny is { MaVyrez: true, ZiveRozbaleno: false } sb && !sb.Vyrez.Visible && sb.Ilustrace.Texture is not null && gi.PanelRozbaleny is { ZiveRozbaleno: true } rb && rb.Vyrez.Visible && rb.Vyrez.Po is not null, "panel: sbalený = jen obrázek, rozbalený = i živý pohled");
        if (renderer && snimky != "")
        {
            for (int i = 0; i < 6; i++) await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            GetViewport().GetTexture().GetImage().SavePng(System.IO.Path.Combine(snimky, "galerie-ilustraci.png"));
            GD.Print("  snímek galerie-ilustraci.png");
        }
        GD.Print($"\nOK {_ok}, CHYB {_chyb}");
        GetTree().Quit(_chyb == 0 ? 0 : 1);
    }
}
