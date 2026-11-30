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
/// Gen-UI 10: funkční schémata bloků M2 (kontinenty, moře, šev torusu, ostrovy a start, pánve): grafy počítá skutečný kód generátoru, parametry je hýbou živě, nepoužívané parametry jsou zešedlé.
/// Snímky: --snimky=složka (pod Xvfb): pět bloků ve výchozím stavu a po změně parametrů. Spuštění: Godot_mono --path godot-prototyp res://nastroje/testy/BlokyM2Test.tscn -- --snimky=/tmp/s
/// </summary>
public partial class BlokyM2Test : Node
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
        GD.Print($"- Gen-UI 10: schémata bloků M2 ({DisplayServer.GetName()})");
        var O = GD.Load<PackedScene>("res://nastroje/GeneratorSveta.tscn").Instantiate<GeneratorSvetaOkno>();
        var hotovo = ToSignal(J, WillageJadro.SignalName.PlanetaHotova); AddChild(O); await hotovo;
        await Cekej(() => O.Seznam.ItemCount == 11, 300);
        await Cekej(() => O.Konfigurator.Modul == "M0" && O.Konfigurator.Postaveni > 0, 300); int pp = O.Konfigurator.Postaveni; O.Seznam.Vyber("M2"); await Cekej(() => O.Konfigurator.Modul == "M2" && O.Konfigurator.Postaveni > pp, 600); await Snimky(40);
        var K = O.Konfigurator; var sk = K.Skupiny;
        BlokSchema? B(string n) => sk.FirstOrDefault(g => g.Nazev == n) as BlokSchema;
        var jmena = new[] { "Kontinenty", "Moře", "Šev torusu", "Ostrovy a start", "Pánve" };
        var klice = new[] { "kontinenty", "more", "sev", "ostrovy", "panve" };
        var bl = jmena.Select(B).ToArray();
        Je(sk.Count == 5 && bl.All(b => b is not null) && bl.Select(b => b!.Schema).SequenceEqual(klice), "M2: všech pět bloků má scénu s funkčním schématem (BlokSchema) a správný klíč schématu");
        Je(bl.All(b => b!.SceneFilePath.EndsWith(".tscn") && b.SceneFilePath.Contains("/bloky/Blok")), "každý blok je ve své .tscn odvozené od SkupinaParametru");
        foreach (var g in sk) g.Zobraz(true);
        await Snimky(40);
        string Podpis(BlokSchema b) { var v = b.Vysledek!; var h = new System.Text.StringBuilder(); foreach (var p in v.Panely) { foreach (var q in p.Serie) foreach (var y in q.Y) h.Append(double.IsNaN(y) ? "n" : Math.Round(y, 3).ToString()).Append(','); if (p.Rastr is not null) foreach (var t in p.Rastr.Tridy) h.Append(t); foreach (var c in p.Sloupce) h.Append(c.Hodnota).Append(';'); foreach (var c in p.Body) h.Append(c.ToString()); } foreach (var t in v.Souhrn) if (!t.Contains("trval")) h.Append(t); return h.ToString(); }
        EditorParametru E(string id) => K.Editor(id)!;
        async Task<string> Zmen(BlokSchema b, params (string, Variant)[] z) { foreach (var (i, h) in z) E(i).ZadejJakoUzivatel(h); b.Obnov(); await Snimky(5); return Podpis(b); }
        Je(bl.All(b => (!IsInstanceValid(b!.Ilustrace) || !b.Ilustrace.Visible) && b.Pohled.Visible && b.Vysledek is not null && b.Pohled.Kresby.Count > 0 && b.Vysledek.Panely.Count == b.Pohled.Kresby.Count), "místo obrázku je schéma, panely jsou spočítané a nakreslené");
        Je(bl.All(b => b!.Pohled.Kresby.All(k => k.Prvku > 0)), $"všechny grafy mají prvky (grafů po blocích {string.Join("/", bl.Select(b => b!.Pohled.Kresby.Count))})");
        Je(bl.All(b => b!.Pohled.SouhrnText.Length > 80 && b!.Pohled.PoznamkaText.Length > 20), "každý blok vysvětluje, co skutečně dělá kód (souhrn) a co je náhled (poznámka)");
        var kon = bl[0]!; var mor = bl[1]!; var sev = bl[2]!; var ost = bl[3]!; var pan = bl[4]!;
        const string P = "ParametrySveta.";

        // ---- Kontinenty
        var k0 = Podpis(kon);
        Je(kon.Pohled.SouhrnText.Contains("Kontinentů:") && kon.Vysledek!.Panely[0].Rastr is not null, "Kontinenty: mapa pevniny planety a souhrn s počtem kontinentů");
        await SnimekBloku("m2-kontinenty-vychozi.png", kon, sk);
        Je(await Zmen(kon, (P + "KontinentuMin", 4.0), (P + "KontinentuMax", 4.0)) != k0 && kon.Pohled.SouhrnText.Contains("Kontinentů: 4"), "Kontinenty: KontinentuMin = Max = 4 přestaví mapu (4 kontinenty)");
        await SnimekBloku("m2-kontinenty-4.png", kon, sk);
        Je(await Zmen(kon, (P + "KontinentuMin", 3.0), (P + "KontinentuMax", 2.0)) != k0 && kon.Pohled.Kresby.Count == 0 && kon.Pohled.SouhrnText.Contains("Math.Clamp"), "Kontinenty: Min > Max skutečný kód shodí, schéma to oznámí a nepadne");
        await Zmen(kon, (P + "KontinentuMin", 2.0), (P + "KontinentuMax", 4.0));
        Je(Podpis(kon) == k0 && kon.Pohled.Kresby.Count == 3, "Kontinenty: po vrácení hodnot je mapa přesně původní");
        Je(await Zmen(kon, (P + "ClenitostSila", 0.4)) != k0, "Kontinenty: ClenitostSila 0,4 mění pobřeží živě"); await Zmen(kon, (P + "ClenitostSila", 0.12));

        // ---- Moře
        var m0 = Podpis(mor);
        Je(mor.Pohled.Kresby.Count == 3 && mor.Pohled.SouhrnText.Contains("HladinaMoreM"), "Moře: řez pobřežím, sklon a sloupce podílu moře");
        await SnimekBloku("m2-more-vychozi.png", mor, sk);
        Je(await Zmen(mor, (P + "HloubkaMoreM", 100.0)) != m0, "Moře: HloubkaMoreM 100 m prohloubí dno (živě)");
        await SnimekBloku("m2-more-hloubka100.png", mor, sk);
        await Zmen(mor, (P + "HloubkaMoreM", 25.0));
        Je(await Zmen(mor, (P + "PodilMore", 1.0)) != m0 && mor.Pohled.SouhrnText.Contains("zadáno 1, platí 0,9"), "Moře: PodilMore 1: souhrn „zadáno 1, platí 0,9“");
        await Zmen(mor, (P + "PodilMore", 0.35));
        Je(await Zmen(mor, (P + "SklonOdPobreziM", 0.0)) != m0 && mor.Pohled.SouhrnText.Contains("zadáno 0 m, platí"), "Moře: SklonOdPobreziM 0: souhrn „zadáno 0 m, platí D0“");
        await Zmen(mor, (P + "SklonOdPobreziM", 1400.0));
        Je(await Zmen(mor, (P + "HloubkaMoreM", 2.0)) != m0 && mor.Pohled.UpozorneniText.Contains("nebude žádné moře"), "Moře: HloubkaMoreM 2 m: varování, že dno je nad hladinou a moře nevznikne"); await Zmen(mor, (P + "HloubkaMoreM", 25.0));
        Je(Podpis(mor) == m0, "Moře: po vrácení hodnot je výsledek přesně původní");

        // ---- Šev torusu
        var s0 = Podpis(sev);
        Je(sev.Pohled.SouhrnText.Contains("Šířka moře kolem švu") && sev.Vysledek!.Panely[2].Rastr is not null, "Šev: řez maskou přes šev, mapa okolí a šířka moře u švu");
        await SnimekBloku("m2-sev-vychozi.png", sev, sk);
        Je(await Zmen(sev, (P + "RezervaSevuM", 1500.0)) != s0, "Šev: RezervaSevuM 1500 m rozšíří moře u švu");
        await SnimekBloku("m2-sev-rezerva1500.png", sev, sk);
        await Zmen(sev, (P + "RezervaSevuM", 512.0));
        Je(await Zmen(sev, (P + "SevZvlneniM", 0.0)) != s0 && sev.Pohled.SouhrnText.Contains("SevZvlneniM = 0"), "Šev: SevZvlneniM 0 narovná okraj (souhrn říká, že navazující vlny nic nemění)"); await Zmen(sev, (P + "SevZvlneniM", 400.0));
        Je(sev.Pohled.SouhrnText.Contains("SevMekkySpad = 0") && await Zmen(sev, (P + "SevMekkySpad", 0.3)) != s0, "Šev: SevMekkySpad = 0 nic nedělá; 0,3 pás změní"); await Zmen(sev, (P + "SevMekkySpad", 0.0));

        // ---- Ostrovy a start
        var o0 = Podpis(ost);
        Je(ost.Pohled.SouhrnText.Contains("Ostrovů: zadáno 5, platí") && ost.Pohled.UpozorneniText.Contains("Vzniklo jen"), "Ostrovy: „zadáno 5, platí N“ a varování, že kód nenašel dost míst");
        await SnimekBloku("m2-ostrovy-vychozi.png", ost, sk);
        Je(await Zmen(ost, (P + "OstrovuPocet", 0.0)) != o0 && ost.Pohled.Kresby.Count == 3, "Ostrovy: OstrovuPocet 0 odstraní ostrovy i detail ostrova");
        await Zmen(ost, (P + "OstrovuPocet", 5.0));
        Je(await Zmen(ost, (P + "KontinentuMin", 1.0), (P + "KontinentuMax", 1.0)) != o0 && ost.Pohled.Kresby.Count >= 3, "Ostrovy: jediný kontinent (editor povolí nejméně 1) přestaví ostrovy i start"); await Zmen(ost, (P + "KontinentuMin", 2.0), (P + "KontinentuMax", 4.0));
        Je(Podpis(ost) == o0, "Ostrovy: po vrácení hodnot je výsledek přesně původní");

        // ---- Pánve
        var a0 = Podpis(pan);
        Je(pan.Pohled.SouhrnText.Contains("Pánví: 4") && pan.Pohled.Kresby.Count == 2, "Pánve: mapa středů pánví a profil první pánve");
        await SnimekBloku("m2-panve-vychozi.png", pan, sk);
        Je(await Zmen(pan, (P + "PanviPocet", 12.0)) != a0 && pan.Pohled.SouhrnText.Contains("zadáno 12, platí") && pan.Pohled.UpozorneniText.Contains("z 12"), "Pánve: PanviPocet 12 (maximum editoru): „zadáno 12, platí N“ a varování");
        await Zmen(pan, (P + "PanviPocet", 4.0));
        Je(await Zmen(pan, (P + "PanevHloubkaM", 40.0)) != a0, "Pánve: PanevHloubkaM 40 prohloubí pánev (živě)");
        await SnimekBloku("m2-panve-hloubka40.png", pan, sk);
        await Zmen(pan, (P + "PanevHloubkaM", 15.0));
        Je(Podpis(pan) == a0, "Pánve: po vrácení hodnot je výsledek přesně původní");

        GD.Print($"\nOK {_ok}, CHYB {_chyb}"); GetTree().Quit(_chyb == 0 ? 0 : 1);
    }
}
