using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using Willage.Gen.Api.Ilustrace;
using WillagePrototyp.Jadro;
using WillagePrototyp.OknoGeneratoru;
using WillagePrototyp.Ui;
using WillagePrototyp.Ui.Bloky;

namespace WillagePrototyp.Testy;

/// <summary>
/// Gen-UI 10: funkční schémata bloků M4 (planeta a mřížka, odtok a srážky, stream power, toky a vodníci, koryto): grafy počítá skutečný kód generátoru, parametry je hýbou živě, nepoužívané parametry jsou zešedlé.
/// Snímky: --snimky=složka (pod Xvfb): pět bloků ve výchozím stavu a po změně parametrů. Spuštění: Godot_mono --path godot-prototyp res://nastroje/testy/BlokyM4Test.tscn -- --snimky=/tmp/s
/// </summary>
public partial class BlokyM4Test : Node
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

    /// <summary>Snímek jen jednoho bloku: ostatní bloky se na chvíli sbalí.</summary>
    async Task SnimekBloku(string jmeno, SkupinaParametru g, System.Collections.Generic.IEnumerable<SkupinaParametru> sk)
    {
        foreach (var o in sk) o.Zobraz(o == g); await Snimky(30); await Snimek(jmeno, g);
        foreach (var o in sk) o.Zobraz(true); await Snimky(10);
    }

    public override async void _Ready()
    {
        var J = WillageJadro.Instance; if (J is null) { GD.Print("CHYBA: autoload chybí"); GetTree().Quit(1); return; }
        J.KesCesta = Arg("kes", J.KesCesta); _snimky = Arg("snimky", "");
        if (Renderer) { var v = Arg("velikost", "1700x1900").Split('x'); GetWindow().Size = new Vector2I(int.Parse(v[0]), int.Parse(v[1])); }
        GD.Print($"- Gen-UI 10: schémata bloků M4 ({DisplayServer.GetName()})");
        var O = GD.Load<PackedScene>("res://nastroje/GeneratorSveta.tscn").Instantiate<GeneratorSvetaOkno>();
        var hotovo = ToSignal(J, WillageJadro.SignalName.PlanetaHotova); AddChild(O); await hotovo;
        await Cekej(() => O.Seznam.ItemCount == 11, 300);
        await Cekej(() => O.Konfigurator.Modul == "M0" && O.Konfigurator.Postaveni > 0, 300); int pp = O.Konfigurator.Postaveni; O.Seznam.Vyber("M4"); await Cekej(() => O.Konfigurator.Modul == "M4" && O.Konfigurator.Postaveni > pp, 600); await Snimky(40);
        var K = O.Konfigurator; var sk = K.Skupiny;
        BlokSchema? B(string n) => sk.FirstOrDefault(g => g.Nazev == n) as BlokSchema;
        var jmena = new[] { "Planeta a mřížka", "Odtok a srážky", "Stream power", "Toky a vodníci", "Koryto" };
        var klice = new[] { "eroze-planeta", "eroze-odtok", "eroze-stream", "eroze-toky", "eroze-koryto" };
        var bl = jmena.Select(B).ToArray();
        Je(sk.Count == 5 && bl.All(b => b is not null) && bl.Select(b => b!.Schema).SequenceEqual(klice), "M4: všech pět bloků má scénu s funkčním schématem (BlokSchema) a správný klíč schématu");
        Je(bl.All(b => b!.SceneFilePath.EndsWith(".tscn") && b.SceneFilePath.Contains("/bloky/Blok")), "každý blok je ve své .tscn odvozené od SkupinaParametru");
        foreach (var g in sk) g.Zobraz(true);
        await Snimky(40);
        string Podpis(BlokSchema b) { var v = b.Vysledek!; var h = new System.Text.StringBuilder(); foreach (var p in v.Panely) { foreach (var q in p.Serie) foreach (var y in q.Y) h.Append(double.IsNaN(y) ? "n" : Math.Round(y, 3).ToString()).Append(','); if (p.Rastr is not null) foreach (var t in p.Rastr.Tridy) h.Append(t); foreach (var c in p.Sloupce) h.Append(c.Hodnota).Append(';'); foreach (var c in p.Body) h.Append(c.ToString()); } foreach (var t in v.Souhrn) if (!t.Contains("trval")) h.Append(t); return h.ToString(); }
        EditorParametru E(string id) => K.Editor(id)!;
        async Task<string> Zmen(BlokSchema b, params (string, Variant)[] z) { foreach (var (i, h) in z) E(i).ZadejJakoUzivatel(h); b.Obnov(); await Snimky(5); return Podpis(b); }
        Je(bl.All(b => (!IsInstanceValid(b!.Ilustrace) || !b.Ilustrace.Visible) && b.Pohled.Visible && b.Vysledek is not null && b.Pohled.Kresby.Count > 0 && b.Vysledek.Panely.Count == b.Pohled.Kresby.Count), "místo obrázku je schéma, panely jsou spočítané a nakreslené");
        Je(bl.All(b => b!.Pohled.Kresby.All(k => k.Prvku > 0)), $"všechny grafy mají prvky (grafů po blocích {string.Join("/", bl.Select(b => b!.Pohled.Kresby.Count))})");
        Je(bl.All(b => b!.Pohled.SouhrnText.Length > 80 && b!.Pohled.PoznamkaText.Length > 20), "každý blok vysvětluje, co skutečně dělá kód (souhrn) a co je náhled (poznámka)");
        var pl = bl[0]!; var od = bl[1]!; var spw = bl[2]!; var tk = bl[3]!; var ko = bl[4]!;
        const string P = "ParametryEroze.";

        // ---- Planeta a mřížka
        var pl0 = Podpis(pl);
        Je(pl.Pohled.SouhrnText.Contains("980 × 488 uzlů") && pl.Vysledek!.Panely.Count == 2 && pl.Vysledek.Panely[1].Rastr is not null, "Planeta: počet uzlů mřížky 980 × 488, šev a mapa mini planety");
        await SnimekBloku("m4-planeta-vychozi.png", pl, sk);
        Je(await Zmen(pl, (P + "KrokM", 24.0)) != pl0 && pl.Pohled.SouhrnText.Contains("zadáno 31360 m, platí 31368 m"), "Planeta: KrokM 24 → „zadáno 31360 m, platí 31368 m“ (planeta se zaokrouhlí na celé uzly)"); await Zmen(pl, (P + "KrokM", 32.0));
        Je(await Zmen(pl, (P + "PasProlnutiM", 0.0)) != pl0 && pl.Pohled.UpozorneniText.Contains("žádné prolnutí"), "Planeta: PasProlnutiM 0 změní šev a varuje"); 
        await SnimekBloku("m4-planeta-bez-pasu.png", pl, sk); await Zmen(pl, (P + "PasProlnutiM", 512.0));
        Je(await Zmen(pl, (P + "KrokM", 64.0)) != pl0 && pl.Pohled.SouhrnText.Contains("490 × 244 uzlů"), "Planeta: KrokM 64 → 490 × 244 uzlů a jiná mini planeta"); await Zmen(pl, (P + "KrokM", 32.0));
        Je(Podpis(pl) == pl0, "Planeta: po vrácení hodnot je výsledek přesně původní");

        // ---- Odtok a srážky
        var od0 = Podpis(od);
        Je(od.Vysledek!.Panely.Count == 3 && od.Pohled.SouhrnText.Contains("OdtokMore") && od.Pohled.UpozorneniText.Contains("OdtokPodil se nepoužije"), "Odtok: mapa moře a jezer, plocha povodí a upozornění na nepoužitý OdtokPodil");
        await SnimekBloku("m4-odtok-vychozi.png", od, sk);
        var odR = od.Vysledek!.Panely[0].Rastr!.Tridy.ToArray(); await Zmen(od, (P + "OdtokPodil", 0.5));
        Je(od.Vysledek!.Panely[0].Rastr!.Tridy.SequenceEqual(odR) && od.Pohled.SouhrnText.Contains("OdtokPodil = 50 %"), "Odtok: OdtokPodil 50 % nezmění mapu odtoku (parametr se nepoužije), souhrn jen opakuje zadanou hodnotu"); await Zmen(od, (P + "OdtokPodil", 0.02));
        Je(await Zmen(od, (P + "Srazky", 5.0)) != od0 && od.Pohled.SouhrnText.Contains("× 5"), "Odtok: Srazky 5 zvětší plochu povodí (živě)");
        await SnimekBloku("m4-odtok-srazky5.png", od, sk); await Zmen(od, (P + "Srazky", 1.0));
        Je(await Zmen(od, (P + "EpsilonVyplneM", 0.0)) != od0 && od.Pohled.UpozorneniText.Contains("EpsilonVyplneM"), "Odtok: EpsilonVyplneM 0 varuje, že koryta zmizí"); await Zmen(od, (P + "EpsilonVyplneM", 0.001));
        Je(Podpis(od) == od0, "Odtok: po vrácení hodnot je výsledek přesně původní");

        // ---- Stream power
        var sp0 = Podpis(spw);
        Je(spw.Vysledek!.Panely.Count == 3 && spw.Pohled.SouhrnText.Contains("Čas eroze: 20 kroků × 1000 let"), "Stream power: mapa eroze, profil toku, křivka kroku a souhrn času");
        await SnimekBloku("m4-stream-vychozi.png", spw, sk);
        Je(await Zmen(spw, (P + "MaxEroseM", 5.0)) != sp0 && spw.Pohled.SouhrnText.Contains("na stropu MaxEroseM (5 m)"), "Stream power: MaxEroseM 5 změní strop (živě)");
        await SnimekBloku("m4-stream-strop5.png", spw, sk); await Zmen(spw, (P + "MaxEroseM", 20.0));
        Je(await Zmen(spw, (P + "K", 0.0)) != sp0 && spw.Pohled.SouhrnText.Contains("Největší eroze v kuse 0,00 m") && spw.Pohled.UpozorneniText.Contains("nic neodebere"), "Stream power: K = 0 → žádná eroze a varování"); await Zmen(spw, (P + "K", 1e-5));
        Je(await Zmen(spw, (P + "KrokuCasu", 200.0)) != sp0 && spw.Pohled.SouhrnText.Contains("200 kroků × 1000 let"), "Stream power: KrokuCasu 200 (maximum editoru) → 200 000 let eroze (živě)"); await Zmen(spw, (P + "KrokuCasu", 20.0));
        Je(Podpis(spw) == sp0, "Stream power: po vrácení hodnot je výsledek přesně původní");

        // ---- Toky a vodníci
        var tk0 = Podpis(tk);
        Je(tk.Vysledek!.Panely.Count == 3 && tk.Pohled.SouhrnText.Contains("Koryto:") && tk.Pohled.SouhrnText.Contains("HydrologieKlimatu"), "Toky: mapa sítě, rozdělení ploch povodí, váhy kopců a souhrn (včetně klimatické větve)");
        await SnimekBloku("m4-toky-vychozi.png", tk, sk);
        Je(await Zmen(tk, (P + "AKritM2", 60000.0)) != tk0, "Toky: AKritM2 60 000 m² přidá koryta (živě)");
        await SnimekBloku("m4-toky-akrit60000.png", tk, sk); await Zmen(tk, (P + "AKritM2", 250000.0));
        Je(await Zmen(tk, (P + "VodnikVahaKopcu", 2.0)) != tk0 && tk.Pohled.SouhrnText.Contains("vodníků 0"), "Toky: VodnikVahaKopcu 2 → žádný vodník"); await Zmen(tk, (P + "VodnikVahaKopcu", 0.5));
        Je(await Zmen(tk, (P + "SpecifickyOdtokLsKm2", 100.0)) != tk0 && tk.Pohled.SouhrnText.Contains("100 l/s/km²"), "Toky: SpecifickyOdtokLsKm2 100 mění průtok vodníků"); await Zmen(tk, (P + "SpecifickyOdtokLsKm2", 10.0));
        Je(Podpis(tk) == tk0, "Toky: po vrácení hodnot je výsledek přesně původní");

        // ---- Koryto
        var ko0 = Podpis(ko);
        Je(ko.Vysledek!.Panely.Count == 3 && ko.Pohled.SouhrnText.Contains("největší tok"), "Koryto: příčný řez, křivky šířky a hloubky a tři interpolace");
        await SnimekBloku("m4-koryto-vychozi.png", ko, sk);
        Je(await Zmen(ko, (P + "KorytoA", 12.0), (P + "KorytoC", 1.5)) != ko0, "Koryto: KorytoA 12 a KorytoC 1,5 zvětší koryto (živě)");
        await SnimekBloku("m4-koryto-siroke.png", ko, sk); await Zmen(ko, (P + "KorytoA", 3.0), (P + "KorytoC", 0.6));
        Je(await Zmen(ko, (P + "InterpolaceE", "bspline")) != ko0 && ko.Pohled.SouhrnText.Contains("Platná interpolace E: bspline"), "Koryto: InterpolaceE bspline mění platnou interpolaci"); await Zmen(ko, (P + "InterpolaceE", "catmullrom"));
        Je(await Zmen(ko, (P + "KrokM", 8.0), (P + "KorytoMinSirkaM", 10.0)) != ko0 && ko.Pohled.UpozorneniText.Contains("větší než krok mřížky"), "Koryto: KorytoMinSirkaM 10 m při kroku 8 m → platí krok mřížky, varování"); await Zmen(ko, (P + "KrokM", 32.0), (P + "KorytoMinSirkaM", 1.0));
        Je(Podpis(ko) == ko0, "Koryto: po vrácení hodnot je výsledek přesně původní");

        GD.Print($"\nOK {_ok}, CHYB {_chyb}"); GetTree().Quit(_chyb == 0 ? 0 : 1);
    }
}
