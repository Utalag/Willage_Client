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
/// Gen-UI 10: funkční schémata bloků M3 (vrstvy a mince E82, útvary a šum hornin, nitro sopek): grafy počítá skutečný kód generátoru, parametry je hýbou živě, nepoužívané parametry jsou zešedlé.
/// Snímky: --snimky=složka (pod Xvfb): pět bloků ve výchozím stavu a po změně parametrů. Spuštění: Godot_mono --path godot-prototyp res://nastroje/testy/BlokyM3Test.tscn -- --snimky=/tmp/s
/// </summary>
public partial class BlokyM3Test : Node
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
        GD.Print($"- Gen-UI 10: schémata bloků M3 ({DisplayServer.GetName()})");
        var O = GD.Load<PackedScene>("res://nastroje/GeneratorSveta.tscn").Instantiate<GeneratorSvetaOkno>();
        var hotovo = ToSignal(J, WillageJadro.SignalName.PlanetaHotova); AddChild(O); await hotovo;
        await Cekej(() => O.Seznam.ItemCount == 11, 300);
        await Cekej(() => O.Konfigurator.Modul == "M0" && O.Konfigurator.Postaveni > 0, 300); int pp = O.Konfigurator.Postaveni; O.Seznam.Vyber("M3"); await Cekej(() => O.Konfigurator.Modul == "M3" && O.Konfigurator.Postaveni > pp, 600); await Snimky(40);
        var K = O.Konfigurator; var sk = K.Skupiny;
        BlokSchema? B(string n) => sk.FirstOrDefault(g => g.Nazev == n) as BlokSchema;
        var jmena = new[] { "Vrstvy a mince E82", "Útvary a šum hornin", "Nitro sopky" };
        var klice = new[] { "vrstvy", "utvary", "nitro" };
        var bl = jmena.Select(B).ToArray();
        Je(sk.Count == 3 && bl.All(b => b is not null) && bl.Select(b => b!.Schema).SequenceEqual(klice), "M3: všechny tři bloky mají scénu s funkčním schématem (BlokSchema) a správný klíč schématu");
        Je(bl.All(b => b!.SceneFilePath.EndsWith(".tscn") && b.SceneFilePath.Contains("/bloky/Blok")), "každý blok je ve své .tscn odvozené od SkupinaParametru");
        foreach (var g in sk) g.Zobraz(true);
        await Snimky(40);
        string Podpis(BlokSchema b) { var v = b.Vysledek!; var h = new System.Text.StringBuilder(); foreach (var p in v.Panely) { foreach (var q in p.Serie) foreach (var y in q.Y) h.Append(double.IsNaN(y) ? "n" : Math.Round(y, 3).ToString()).Append(','); if (p.Rastr is not null) foreach (var t in p.Rastr.Tridy) h.Append(t); foreach (var c in p.Sloupce) h.Append(c.Hodnota).Append(';'); foreach (var c in p.Body) h.Append(c.ToString()); } foreach (var t in v.Souhrn) if (!t.Contains("trval")) h.Append(t); return h.ToString(); }
        EditorParametru E(string id) => K.Editor(id)!;
        async Task<string> Zmen(BlokSchema b, params (string, Variant)[] z) { foreach (var (i, h) in z) E(i).ZadejJakoUzivatel(h); b.Obnov(); await Snimky(5); return Podpis(b); }
        Je(bl.All(b => (!IsInstanceValid(b!.Ilustrace) || !b.Ilustrace.Visible) && b.Pohled.Visible && b.Vysledek is not null && b.Pohled.Kresby.Count > 0 && b.Vysledek.Panely.Count == b.Pohled.Kresby.Count), "místo obrázku je skutečné schéma, počet grafů = počet panelů");
        Je(bl.All(b => b!.Pohled.Kresby.All(k => k.Prvku > 0)), $"všechny grafy mají prvky (grafů po blocích {string.Join("/", bl.Select(b => b!.Pohled.Kresby.Count))})");
        Je(bl.All(b => b!.Pohled.SouhrnText.Length > 80 && b!.Pohled.PoznamkaText.Length > 20), "každý blok vysvětluje, co skutečně dělá kód (souhrn) a co je náhled (poznámka)");
        var vrs = bl[0]!; var utv = bl[1]!; var nit = bl[2]!;
        const string P = "ParametrySveta.";

        // ---- Vrstvy a mince E82
        var v0 = Podpis(vrs);
        Je(vrs.Pohled.Kresby.Count == 4 && vrs.Pohled.SouhrnText.Contains("Vápenec končí") && vrs.Vysledek!.Panely[0].Rastr is not null, "Vrstvy: řez světem, síla mince, pásma a vrstvy ve sloupcích");
        await SnimekBloku("m3-vrstvy-vychozi.png", vrs, sk);
        Je(await Zmen(vrs, (P + "P82Podil", 1.0)) != v0, "Vrstvy: P82Podil = 1 (vápenec všude) přestaví řez i křivku mince");
        await Zmen(vrs, (P + "P82Podil", 0.5));
        Je(await Zmen(vrs, (P + "P82PrechodM", 0.0)) != v0, "Vrstvy: P82PrechodM = 0 změní přechod mince na skok");
        await SnimekBloku("m3-vrstvy-skok.png", vrs, sk);
        Je(await Zmen(vrs, (P + "P82PrechodM", 200.0)) != v0 && vrs.Pohled.UpozorneniText.Contains("větší než blok"), "Vrstvy: P82PrechodM 200 m (větší než blok) varuje, že mince nedosáhne plné síly");
        await Zmen(vrs, (P + "P82PrechodM", 32.0));
        Je(await Zmen(vrs, (P + "P82Vapenec", false)) != v0 && vrs.Pohled.UpozorneniText.Contains("P82Vapenec = ne") && vrs.Pohled.SouhrnText.Contains("zadáno 0,5, platí 0"), "Vrstvy: P82Vapenec = ne vypne minci (varování, zadáno 0,5, platí 0)");
        await SnimekBloku("m3-vrstvy-bez-mince.png", vrs, sk);
        await Zmen(vrs, (P + "P82Vapenec", true));
        Je(await Zmen(vrs, (P + "PasmoSpodek", 0.0)) != v0, "Vrstvy: PasmoSpodek = 0 odstraní spodní pásmo ze sloupce"); await Zmen(vrs, (P + "PasmoSpodek", 0.32));
        Je(Podpis(vrs) == v0, "Vrstvy: po vrácení hodnot je výsledek přesně původní");

        // ---- Útvary a šum hornin
        var u0 = Podpis(utv);
        Je(utv.Pohled.Kresby.Count == 4 && utv.Pohled.SouhrnText.Contains("útvarů v okně") && utv.Vysledek!.Panely[0].Rastr is not null, "Útvary: mapa útvarů, řez žílou, řez dómem a šum hornin");
        await SnimekBloku("m3-utvary-vychozi.png", utv, sk);
        Je(await Zmen(utv, (P + "A10SumHornin", false)) != u0, "Útvary: A10SumHornin = ne přepne šum hornin na původní (živě)"); await Zmen(utv, (P + "A10SumHornin", true));
        Je(await Zmen(utv, (P + "UtvaryKlicGd", true)) != u0 && utv.Pohled.SouhrnText.Contains("kolizí klíče") && utv.Pohled.UpozorneniText.Contains("UtvaryKlicGd"), "Útvary: UtvaryKlicGd = ano → kolize klíče a upozornění"); await Zmen(utv, (P + "UtvaryKlicGd", false));
        // parametr z jiného bloku (Vrstvy a mince) hýbe i blokem Útvary: dóm v pásmu sedimentů
        Je(await Zmen(utv, (P + "DomPasmoSedimenty", false)) != u0 && utv.Pohled.SouhrnText.Contains("55–75 %"), "Útvary: DomPasmoSedimenty (z bloku Vrstvy) přestaví dóm i v tomto bloku");
        await SnimekBloku("m3-utvary-dom-bez-pasma.png", utv, sk);
        await Zmen(utv, (P + "DomPasmoSedimenty", true));
        Je(Podpis(utv) == u0, "Útvary: po vrácení hodnot je výsledek přesně původní");

        // ---- Nitro sopky
        var n0 = Podpis(nit);
        Je(nit.Pohled.Kresby.Count == 1 && nit.Pohled.SouhrnText.Contains("zadáno 2 m, platí") && nit.Vysledek!.Panely[0].Rastr is not null, "Nitro: řez první sopkou a „zadáno 2 m, platí …“ u poloměru průduchu");
        await SnimekBloku("m3-nitro-vychozi.png", nit, sk);
        Je(await Zmen(nit, (P + "SopkaLavaId", 3.0), (P + "SopkaPopelId", 6.0)) != n0, "Nitro: jiný materiál lávy a popela se hned ukáže v řezu");
        await SnimekBloku("m3-nitro-jine-materialy.png", nit, sk);
        await Zmen(nit, (P + "SopkaLavaId", 7.0), (P + "SopkaPopelId", 57.0));
        Je(await Zmen(nit, (P + "SopkaPruduchRM", 10.0)) != n0 && nit.Pohled.SouhrnText.Contains("Poloměr průduchu: 10 m"), "Nitro: SopkaPruduchRM 10 m rozšíří průduch (už neplatí 35 % kráteru)");
        await SnimekBloku("m3-nitro-siroky-pruduch.png", nit, sk);
        await Zmen(nit, (P + "SopkaPruduchRM", 2.0));
        Je(await Zmen(nit, (P + "SopkaSlupkaM", 0.1)) != n0 && nit.Pohled.SouhrnText.Contains("zadáno 0,1 m, platí 0,5 m"), "Nitro: SopkaSlupkaM 0,1 → platí 0,5 m"); await Zmen(nit, (P + "SopkaSlupkaM", 5.0));
        Je(await Zmen(nit, (P + "SopkaLavaId", 57.0)) != n0 && nit.Pohled.UpozorneniText.Contains("stejné"), "Nitro: stejné id lávy a popela varuje"); await Zmen(nit, (P + "SopkaLavaId", 7.0));
        Je(Podpis(nit) == n0, "Nitro: po vrácení hodnot je výsledek přesně původní");

        GD.Print($"\nOK {_ok}, CHYB {_chyb}"); GetTree().Quit(_chyb == 0 ? 0 : 1);
    }
}
