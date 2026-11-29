using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using Willage.Gen.Api.Ilustrace;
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
        var cil = System.IO.Path.Combine(_snimky, jmeno); System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(cil)!);
        GetViewport().GetTexture().GetImage().SavePng(cil); GD.Print($"  snímek {jmeno}");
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
            if (zast) continue;
            // Gen-UI 9: každá skupina má statický obrázek; skupiny se živým pohledem navíc rozbalitelný referenční kus
            var ks = O.Konfigurator.Skupiny; var tab = KatalogIlustraciUi.Tabulka;
            Je(ks.All(g => g.Ilustrace.Texture is not null && g.Ilustrace.Texture.GetWidth() >= 300 && g.IlustraceCesta == tab.First(z => z.Modul == m && z.Skupina == g.Nazev).Obrazek && g.Znacka.Visible), $"{m}: všech {ks.Count} skupin má statický obrázek (PNG z tabulky) a štítek placeholderu");
            Je(ks.All(g => g.MaVyrez == tab.First(z => z.Modul == m && z.Skupina == g.Nazev).JeZive && !g.ZiveRozbaleno && !g.Vyrez.Visible && g.ZiveTlacitko.Visible == g.MaVyrez), $"{m}: živý pohled mají {ks.Count(g => g.MaVyrez)} skupin, ve výchozím stavu sbalený");
            foreach (var g in ks.Where(g => g.MaVyrez))
            {
                foreach (var o in ks) o.Zobraz(o == g);
                for (int i = 0; i < 20; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                string slug = Willage.Gen.Api.Konfigurator.IlustraceSkupin.Slug(g.Nazev);
                await Snimek($"skupiny/{m}-{slug}-sbaleno.png");
                g.Ilustrace.EmitSignal(Control.SignalName.GuiInput, new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true });
                for (int i = 0; i < 20; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                Je(g.ZiveRozbaleno && g.Vyrez.Visible && g.Vyrez.ObrazekPred.Texture is not null && g.Vyrez.ObrazekPo.Texture is not null && g.Vyrez.PopisekText.Length > 15, $"{m}/{g.Nazev}: klik na obrázek rozbalí živý pohled ({g.Vyrez.Zaznam!.Pohled})");
                await Snimek($"skupiny/{m}-{slug}-rozbaleno.png");
                g.PrepniZive(); Je(!g.ZiveRozbaleno && !g.Vyrez.Visible, $"{m}/{g.Nazev}: druhý klik živý pohled sbalí");
            }
            for (int i = 0; i < ks.Count; i++) ks[i].Zobraz(i == 0);
        }
        // Gen-UI 9: výřez je živý – změna parametru uživatelem přepočítá pravý výřez, levý (výchozí) zůstane
        O.Seznam.Vyber("M2"); await Cekej(() => O.Konfigurator.Modul == "M2" && O.Konfigurator.Postaveni > 0, 300);
        for (int i = 0; i < 20; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        var more = O.Konfigurator.Skupiny.First(g => g.Nazev == "Moře"); more.Zobraz(true); more.NastavZive(true);
        var pred = more.Vyrez.Pred!; int moreVychozi = more.Vyrez.Po!.PocetMore(); int prepoctu = more.Vyrez.Prepoctu;
        var ed = O.Konfigurator.Editor("ParametrySveta.HladinaMoreM")!;
        double puvodni = ((SpinBox)ed.Prvek!).Value; ed.ZadejJakoUzivatel(puvodni + 25);
        await Cekej(() => more.Vyrez.Prepoctu > prepoctu, 120);
        Je(more.Vyrez.Prepoctu > prepoctu && more.Vyrez.Po!.PocetMore() > moreVychozi && more.Vyrez.Pred == pred, $"Moře: vyšší hladina → víc moře ve výřezu „aktuální“ ({moreVychozi} → {more.Vyrez.Po!.PocetMore()} buněk), levý výchozí zůstal");
        Je(more.Vyrez.ObrazekPo.Texture is not null && !more.Vyrez.Pred!.Shoduje(more.Vyrez.Po!), "pravý výřez se liší od levého");
        await Snimek("skupiny/M2-more-zmena-hladiny-rozbaleno.png");
        ed.ZadejJakoUzivatel(puvodni); await Cekej(() => more.Vyrez.Po!.Shoduje(more.Vyrez.Pred!), 120);
        Je(more.Vyrez.Po!.Shoduje(more.Vyrez.Pred!), "vrácení hodnoty vrátí oba výřezy do shody");
        // M0: přepnutí na plochou mapu
        O.Seznam.Vyber("M0"); await Cekej(() => O.Nahled.Modul == "M0", 120);
        O.Nahled.Zobraz3D(false); for (int i = 0; i < 60; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        Je(!O.Nahled.Je3D && O.Nahled.Nahled.Visible, "M0: záložka Mapa ukáže plochou mapu planety");
        await Snimek("modul-M0-mapa.png");
        GD.Print($"\nOK {_ok}, CHYB {_chyb}"); GetTree().Quit(_chyb == 0 ? 0 : 1);
    }
}
