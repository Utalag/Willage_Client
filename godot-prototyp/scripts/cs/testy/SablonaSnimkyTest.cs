using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WillagePrototyp.Jadro;
using WillagePrototyp.OknoGeneratoru;
using WillagePrototyp.Ui;

namespace WillagePrototyp.Testy;

/// <summary>
/// Gen-UI 8: šablona okna pro všechny moduly M0–M9 (snímek každého modulu ve výchozím stavu, kontrola záložek náhledu, štítku stavu,
/// hlavičky modulu a pipeline). Snímky: --snimky=složka (pod Xvfb). Spuštění: Godot_mono --path godot-prototyp res://nastroje/testy/SablonaSnimkyTest.tscn -- --snimky=/tmp/s
/// </summary>
public partial class SablonaSnimkyTest : Node
{
    int _ok, _chyb;
    void Je(bool c, string co) { if (c) { _ok++; GD.Print("  OK: ", co); } else { _chyb++; GD.Print("  CHYBA: ", co); } }
    static string Arg(string k, string d) => OS.GetCmdlineUserArgs().FirstOrDefault(a => a.StartsWith("--" + k + "="))?.Split('=', 2)[1] ?? d;
    async Task<bool> Cekej(Func<bool> p, int snimku = 1800) { for (int i = 0; i < snimku; i++) { if (p()) return true; await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); } return p(); }
    string _snimky = ""; bool Renderer => DisplayServer.GetName() != "headless";
    async Task Snimek(string jmeno)
    {
        if (_snimky == "" || !Renderer) return;
        for (int i = 0; i < 6; i++) await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        System.IO.Directory.CreateDirectory(_snimky);
        GetViewport().GetTexture().GetImage().SavePng(System.IO.Path.Combine(_snimky, jmeno)); GD.Print($"  snímek {jmeno}");
    }

    public override async void _Ready()
    {
        var J = WillageJadro.Instance; if (J is null) { GD.Print("CHYBA: autoload chybí"); GetTree().Quit(1); return; }
        J.KesCesta = Arg("kes", J.KesCesta); _snimky = Arg("snimky", "");
        if (Renderer) { var v = Arg("velikost", "1920x1080").Split('x'); GetWindow().Size = new Vector2I(int.Parse(v[0]), int.Parse(v[1])); }
        GD.Print($"- Gen-UI 8: šablona pro M0–M9 ({DisplayServer.GetName()})");
        var O = GD.Load<PackedScene>("res://nastroje/GeneratorSveta.tscn").Instantiate<GeneratorSvetaOkno>(); O.PrvniModul = "M0";
        var hotovo = ToSignal(J, WillageJadro.SignalName.PlanetaHotova); AddChild(O); await hotovo;
        await Cekej(() => O.Seznam.ItemCount == 11, 300);
        foreach (var m in new[] { "M0", "M1", "M2", "M3", "M4", "M5", "M6", "M6d", "M7", "M8", "M9" })
        {
            int n = O.Nahled.PrijatychNahledu, r = O.Rez.PrijatychRezu; bool nahled = Willage.Gen.Api.Sluzby.NahledyModuluApi.ModulySNahledem.Contains(m);
            O.Seznam.Vyber(m);
            if (nahled) await Cekej(() => O.Nahled.PrijatychNahledu > n && O.Rez.PrijatychRezu > r && J.Cekajicich == 0 && J.Bezi is null); else await Cekej(() => O.Konfigurator.Modul == m, 120);
            await Cekej(() => O.Konfigurator.Postaveni > 0 && O.Konfigurator.Modul == m, 300);
            for (int i = 0; i < 40; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            string stav = O.Konfigurator.Stitek.TextStitku;
            bool zast = m is "M6d" or "M8" or "M9";
            Je(stav != "" && (zast ? stav == "NEAKTIVNÍ" : stav == "SPOČÍTÁNO"), $"{m}: štítek stavu „{stav}“");
            Je(O.Retez.Kroky.TryGetValue(m, out var k) && k.Zvoleny, $"{m}: v řetězu zvýrazněný");
            Je(!nahled || O.Nahled.Zalozky.Pocet >= 3, $"{m}: záložek náhledu {O.Nahled.Zalozky.Pocet}");
            if (m is "M0" or "M7") Je(O.Nahled.Je3D && O.Nahled.Torus3D.Visible, $"{m}: výchozí záložka Torus (3D)");
            if (m is "M2" or "M3") Je(O.Nahled.Legenda.Visible && O.Nahled.Legenda.PocetPolozek >= 2, $"{m}: legenda vrstvy {O.Nahled.Legenda.PocetPolozek} položek ({string.Join(", ", O.Nahled.Legenda.Texty.Take(3))}…)");
            if (nahled && m is not ("M0" or "M7")) Je(O.Nahled.Souhrn is { Visible: true, PocetRadku: >= 3 }, $"{m}: souhrn náhledu {O.Nahled.Souhrn?.PocetRadku} řádků");
            var sp = O.GetNode<PanelStatistika>("%SouhrnParametru");
            Je(zast ? !sp.Visible : sp.Visible && sp.PocetRadku >= 3 && sp.NadpisText.Contains(m), $"{m}: souhrn parametrů {(zast ? "skrytý" : sp.PocetRadku + " řádků")}");
            await Snimek($"modul-{m}.png");
        }
        // M0: přepnutí na plochou mapu
        O.Seznam.Vyber("M0"); await Cekej(() => O.Nahled.Modul == "M0", 120);
        O.Nahled.Zobraz3D(false); for (int i = 0; i < 60; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        Je(!O.Nahled.Je3D && O.Nahled.Nahled.Visible, "M0: záložka Mapa ukáže plochou mapu planety");
        await Snimek("modul-M0-mapa.png");
        GD.Print($"\nOK {_ok}, CHYB {_chyb}"); GetTree().Quit(_chyb == 0 ? 0 : 1);
    }
}
