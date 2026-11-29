using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WillagePrototyp.Jadro;
using WillagePrototyp.OknoGeneratoru;
using WillagePrototyp.Ui;
using WillagePrototyp.Ui.Bloky;

namespace WillagePrototyp.Testy;

/// <summary>
/// Gen-UI 10: samostatné scény bloků M0 (Planeta, Rozměry, Přepínače), popisy parametrů z tabulky a interaktivita (rozvinutá plocha se natahuje podle X : Y, volba typu planety s popisy, přepínače jako karty).
/// Snímky: --snimky=složka (pod Xvfb), celý M0, každý blok zvlášť a Rozměry při dvou hodnotách. Spuštění: Godot_mono --path godot-prototyp res://nastroje/testy/BlokyM0Test.tscn -- --snimky=/tmp/s
/// </summary>
public partial class BlokyM0Test : Node
{
    int _ok, _chyb;
    void Je(bool c, string co) { if (c) { _ok++; GD.Print("  OK: ", co); } else { _chyb++; GD.Print("  CHYBA: ", co); } }
    static string Arg(string k, string d) => OS.GetCmdlineUserArgs().FirstOrDefault(a => a.StartsWith("--" + k + "="))?.Split('=', 2)[1] ?? d;
    async Task Snimky(int n = 1) { for (int i = 0; i < n; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    async Task<bool> Cekej(Func<bool> p, int snimku = 1800) { for (int i = 0; i < snimku; i++) { if (p()) return true; await Snimky(); } return p(); }
    string _snimky = ""; bool Renderer => DisplayServer.GetName() != "headless";

    async Task Snimek(string jmeno, Control? uzel = null)
    {
        if (_snimky == "" || !Renderer) return;
        for (int i = 0; i < 6; i++) await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        var cil = System.IO.Path.Combine(_snimky, jmeno); System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(cil)!);
        var img = GetViewport().GetTexture().GetImage();
        if (uzel is not null) { var r = uzel.GetGlobalRect(); var ri = new Rect2I(Mathf.Max(0, (int)r.Position.X), Mathf.Max(0, (int)r.Position.Y), (int)r.Size.X, (int)r.Size.Y).Intersection(new Rect2I(Vector2I.Zero, img.GetSize())); img = img.GetRegion(ri); }
        img.SavePng(cil); GD.Print($"  snímek {jmeno}");
    }

    public override async void _Ready()
    {
        var J = WillageJadro.Instance; if (J is null) { GD.Print("CHYBA: autoload chybí"); GetTree().Quit(1); return; }
        J.KesCesta = Arg("kes", J.KesCesta); _snimky = Arg("snimky", "");
        if (Renderer) { var v = Arg("velikost", "1700x1900").Split('x'); GetWindow().Size = new Vector2I(int.Parse(v[0]), int.Parse(v[1])); }
        GD.Print($"- Gen-UI 10: scény bloků M0 ({DisplayServer.GetName()})");
        var O = GD.Load<PackedScene>("res://nastroje/GeneratorSveta.tscn").Instantiate<GeneratorSvetaOkno>(); O.PrvniModul = "M0";
        var hotovo = ToSignal(J, WillageJadro.SignalName.PlanetaHotova); AddChild(O); await hotovo;
        await Cekej(() => O.Seznam.ItemCount == 11, 300);
        O.Seznam.Vyber("M0"); await Cekej(() => O.Konfigurator.Modul == "M0" && O.Konfigurator.Postaveni > 0, 300); await Snimky(40);
        var K = O.Konfigurator; var sk = K.Skupiny;

        // ---- společné: každý blok má vlastní scénu a krátký popis z dat
        var planeta = sk.FirstOrDefault(g => g.Nazev == "Planeta") as BlokPlaneta; var rozmery = sk.FirstOrDefault(g => g.Nazev == "Rozměry") as BlokRozmery; var prepinace = sk.FirstOrDefault(g => g.Nazev == "Přepínače") as BlokPrepinace;
        Je(sk.Count == 3 && planeta is not null && rozmery is not null && prepinace is not null, "M0: tři bloky, každý ve vlastní scéně (BlokPlaneta, BlokRozmery, BlokPrepinace)");
        Je(planeta!.SceneFilePath.EndsWith("bloky/BlokPlaneta.tscn") && rozmery!.SceneFilePath.EndsWith("bloky/BlokRozmery.tscn") && prepinace!.SceneFilePath.EndsWith("bloky/BlokPrepinace.tscn"), "scény bloků jsou samostatné soubory ve sdílené knihovně (nastroje/ui/bloky)");
        Je(sk.All(g => g.PopisText.Length > 40 && !g.PopisText.Contains("parametr")), "popis bloku je z tabulky popisů, ne automatický výpis parametrů");
        foreach (var g in sk) g.Zobraz(true);

        // ---- Planeta: statický obrázek + popis, bez živého pohledu; řádky s názvem, popisem a interním názvem; Klima jako tlačítka s popisem
        Je(!planeta.MaVyrez && planeta.Ilustrace.Visible && planeta.Ilustrace.Texture is not null && planeta.Uvod.Visible, "Planeta: jen statický obrázek toru a popis (bez živého pohledu)");
        var seed = K.Editor("ParametrySveta.Seed")!;
        Je(seed.Info is { Nazev: "Seed planety" } && seed.Popisky.GetNode<Label>("Nazev").Text == "Seed planety" && seed.Popisky.GetNode<Label>("Popis").Text.Length > 20 && seed.Popisky.GetNode<Label>("Interni").Text == "seed · návrh popisu", "Seed: název, popis a malý interní název „seed“");
        var klima = K.Editor("ParametrySveta.Klima")!;
        Je(klima.TlacitkaVolby is VBoxContainer && klima.TlacitkaVoleb.Count == 5 && klima.TlacitkaVolby.GetChildren().OfType<HBoxContainer>().All(r => r.GetNode<Label>("Popis").Text.Length > 15) && klima.TlacitkaVoleb.Select(b => b.Text).SequenceEqual(new[] { "Mírné", "Poušť", "Step", "Tundra", "Ledovec" }), "Klima (typ planety): 5 tlačítek, každé s názvem a popisem; není to přepínač");
        string puvodni = klima.HodnotaJson(); string poslednuZmena = ""; klima.Zmena += (_, j) => poslednuZmena = j;
        klima.TlacitkaVoleb.First(b => b.Name == "V_poust").EmitSignal(BaseButton.SignalName.Pressed);
        Je(klima.HodnotaJson() == "\"poust\"" && poslednuZmena == "\"poust\"", "volba typu planety tlačítkem vyšle změnu („poust“)");
        klima.TlacitkaVoleb.First(b => b.Name == "V_" + puvodni.Trim('"')).EmitSignal(BaseButton.SignalName.Pressed);
        await Snimky(10); Je(klima.HodnotaJson() == puvodni, "vrácení původního typu planety");

        // ---- Rozměry: interaktivní rozvinutá plocha (torus zobrazený jako obdélník)
        var t = rozmery!.Plocha; var kr = t.Kresba;
        Je(!rozmery.MaVyrez && !rozmery.Ilustrace.Visible && t.Visible && rozmery.Uvod.Visible, "Rozměry: místo obrázku interaktivní rozvinutá plocha (bez živého výřezu z generátoru)");
        Je(kr.CarX == 62 && kr.CarY == 62 && kr.Znacek == 12 && Math.Abs(kr.Obdelnik.Size.X / kr.Obdelnik.Size.Y - 31360.0 / 15616) < 0.01 && t.SouhrnText.Contains("245 × 122 bloků po 128 m") && t.SouhrnText.Contains("Sloupec: výška 128 m") && t.SouhrnText.Contains("levý ↔ pravý") && t.SouhrnText.Contains("horní ↔ dolní"), $"Rozměry: výchozí plocha {kr.Obdelnik.Size.X:0}×{kr.Obdelnik.Size.Y:0} px (poměr X:Y), {kr.CarX}×{kr.CarY} čar mřížky, {kr.Znacek} značek navazujících okrajů; „{t.SouhrnText.Split('\n')[0]}“");
        await Snimky(20); await Snimek("m0-rozmery-31360x15616.png", rozmery);
        var o0 = kr.Obdelnik; int c0 = kr.Car; string s0 = t.SouhrnText; int zmeneno = 0; t.Zmeneno += () => zmeneno++;
        t.NastavPlanetu(62720, 15616); await Snimky(20);
        Je(zmeneno > 0 && t.SouhrnText.Contains("490 × 122 bloků") && t.SouhrnText != s0 && t.Kresba.XM == 62720 && Math.Abs(kr.Obdelnik.Size.X / kr.Obdelnik.Size.Y - 62720.0 / 15616) < 0.01 && kr.Obdelnik.Size.Y < o0.Size.Y, $"Rozměry: X = 62 720 m → plocha {kr.Obdelnik.Size.X:0}×{kr.Obdelnik.Size.Y:0} px, {t.SouhrnText.Split('\n')[0]}");
        await Snimek("m0-rozmery-62720x15616.png", rozmery);
        t.NastavPlanetu(12800, 25600); await Snimky(20);
        Je(t.SouhrnText.Contains("100 × 200 bloků") && Math.Abs(kr.Obdelnik.Size.X / kr.Obdelnik.Size.Y - 0.5) < 0.01 && kr.CarX == 51 && kr.CarY == 51 && kr.Znacek == 12, $"Rozměry: X = 12 800, Y = 25 600 → plocha {kr.Obdelnik.Size.X:0}×{kr.Obdelnik.Size.Y:0} px, {t.SouhrnText.Split('\n')[0]}");
        await Snimek("m0-rozmery-12800x25600.png", rozmery);
        t.PosuvnikX.Value = 20480; await Snimky(5); Je(Math.Abs(t.PoleX.Value - 20480) < 1e-6 && t.SouhrnText.Contains("160 ×"), "posuvník a pole X jsou propojené");
        t.NastavPlanetu(31360, 15616); await Snimky(20); Je(t.SouhrnText == s0 && kr.Obdelnik == o0 && kr.Car == c0, "návrat na výchozí rozměr dá stejný obraz");
        var bm = K.Editor("ParametrySveta.BlokM")!; var sm = K.Editor("ParametrySveta.SvetMaxM")!;
        Je(bm.Popis!.Parametr.JenCteni && sm.Popis!.Parametr.JenCteni && bm.Zamceny, "BlokM / SloupecM / SvetMaxM jsou jen ke čtení (neladí se) – schéma je ukazuje, plocha je jen čte");
        Je(new[] { "BlokM", "SloupecM", "SvetMaxM", "StartBlok" }.All(n => K.Editor("ParametrySveta." + n) is { Info: not null } e && e.Popisky.GetNode<Label>("Interni").Text.StartsWith(n.ToLowerInvariant())), "Rozměry: každý řádek má název, popis a interní název malým písmem");
        var start = K.Editor("ParametrySveta.StartBlok")!; Je(start.Dvojice is { Length: 2 }, "StartBlok je dvojice [X, Y]"); double sx0 = start.Dvojice![0].Value, sy0 = start.Dvojice[1].Value;
        start.Dvojice![0].Value = 9; start.Dvojice[1].Value = 4; await Snimky(10);
        Je(rozmery.Plocha.SouhrnText.Contains("[9, 4]"), "změna StartBlok se promítne do plochy (červený čtverec na ploše)");
        start.Dvojice[0].Value = sx0; start.Dvojice[1].Value = sy0;

        // ---- Přepínače: bez obrázku, karty
        var radky = prepinace!.Radky.GetChildren().OfType<PanelContainer>().ToList();
        Je(!prepinace.Uvod.Visible && prepinace.BezUvodu && radky.Count == 4 && radky.All(r => r.GetChildren().OfType<EditorParametru>().Count() == 1), "Přepínače: bez obrázku, 4 karty (každý přepínač v kartě)");
        var ocek = new[] { ("More", "Moře a sklon pevnin", false), ("Panve", "Velké pánve pro jezera", false), ("VseKrok06", "Eroze planety: moře, pánve, řeky", true), ("KlimaKrok07", "Klima a biomy", true) };
        foreach (var (id, nazev, vych) in ocek)
        {
            var e = K.Editor("ParametrySveta." + id)!; var cb = e.Prvek as CheckButton;
            Je(e.Popisky.GetNode<Label>("Nazev").Text == nazev && e.Popisky.GetNode<Label>("Popis").Text.Length > 40 && e.Popisky.GetNode<Label>("Interni").Text == id.ToLowerInvariant() && cb is not null && cb.ButtonPressed == vych, $"{id}: „{nazev}“, popis, interní název „{id.ToLowerInvariant()}“, výchozí {(vych ? "zapnuto" : "vypnuto")}");
        }
        var more = K.Editor("ParametrySveta.More")!; string mj = ""; more.Zmena += (_, j) => mj = j;
        more.ZadejJakoUzivatel(true); Je(((CheckButton)more.Prvek!).ButtonPressed && mj == "true", "přepínač Moře a sklon pevnin lze zapnout"); more.ZadejJakoUzivatel(false); await Snimky(5);
        await Snimek("m0-prepinace.png", prepinace);
        K.Hledej("pánve"); await Snimky(5);
        Je(radky.Count(r => r.Visible) == 1 && !prepinace.Uvod.Visible, $"hledání „pánve“ nechá {radky.Count(r => r.Visible)} karty a obrázek se nevrátí");
        K.Hledej(""); await Snimky(5); Je(radky.All(r => r.Visible) && !prepinace.Uvod.Visible, "po zrušení hledání jsou všechny karty zpět, blok je pořád bez obrázku");

        // ---- snímky bloků a celého M0
        foreach (var (g, jmeno) in new (SkupinaParametru, string)[] { (planeta, "m0-planeta.png"), (rozmery, "m0-rozmery.png"), (prepinace, "m0-prepinace-blok.png") })
        {
            foreach (var o in sk) o.Zobraz(o == g); await Snimky(30);
            await Snimek(jmeno, g);
        }
        foreach (var g in sk) g.Zobraz(true); await Snimky(30);
        await Snimek("m0-cely.png");

        // ---- popisy všude: každý parametr M0–M6 má název, popis a interní název (M1–M6 jsou návrh)
        int spolu = 0, bez = 0;
        foreach (var m in new[] { "M0", "M1", "M2", "M3", "M4", "M5", "M6" })
        {
            if (m != "M0") { int pp = K.Postaveni; O.Seznam.Vyber(m); await Cekej(() => K.Modul == m && K.Postaveni > pp, 600); await Snimky(10); }
            foreach (var g in K.Skupiny)
                foreach (var c in g.Radky.GetChildren())
                {
                    var radek = c is PanelContainer pc ? pc.GetChildren().OfType<EditorParametru>().FirstOrDefault() as Control : c as Control;
                    if (radek is EditorParametru e) { spolu++; if (e.Info is null || e.Popisky.GetChildCount() != 3) bez++; }
                    else if (radek is RozsahParametru r) { spolu += 2; if (r.Min.Info is null || r.Max.Info is null || r.GetNodeOrNull<VBoxContainer>("Popisky") is not { } pv || pv.GetChildCount() != 4) bez += 2; }
                }
            GD.Print($"  {m}: {spolu} dosud, bez popisu {bez}, editorů v modulu {K.Skupiny.Sum(g => g.Radky.GetChildren().Count)} řádků");
            if (m is "M1" or "M4") await Snimek($"m{m[1]}-popisy.png");
        }
        Je(spolu == 202 && bez == 0, $"popisy všude: {spolu - bez} z {spolu} parametrů M0–M6 (i dvojice Min/Max) má název, popis a interní název");

        GD.Print($"\nOK {_ok}, CHYB {_chyb}"); GetTree().Quit(_chyb == 0 ? 0 : 1);
    }
}
