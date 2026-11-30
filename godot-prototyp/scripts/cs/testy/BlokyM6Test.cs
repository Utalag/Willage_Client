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
/// Gen-UI 10: funkční schémata bloků M6 (zvodnění, prameny, dobití 7c, průsak, pobřežní pás, koeficient): grafy počítá skutečný kód generátoru, parametry je hýbou živě, nepoužívané parametry jsou zešedlé.
/// Snímky: --snimky=složka (pod Xvfb): osm bloků ve výchozím stavu a po změně parametrů. Spuštění: Godot_mono --path godot-prototyp res://nastroje/testy/BlokyM6Test.tscn -- --snimky=/tmp/s
/// </summary>
public partial class BlokyM6Test : Node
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
        GD.Print($"- Gen-UI 10: schémata bloků M6 ({DisplayServer.GetName()})");
        var O = GD.Load<PackedScene>("res://nastroje/GeneratorSveta.tscn").Instantiate<GeneratorSvetaOkno>();
        var hotovo = ToSignal(J, WillageJadro.SignalName.PlanetaHotova); AddChild(O); await hotovo;
        await Cekej(() => O.Seznam.ItemCount == 11, 300);
        await Cekej(() => O.Konfigurator.Modul == "M0" && O.Konfigurator.Postaveni > 0, 300); int pp = O.Konfigurator.Postaveni; O.Seznam.Vyber("M6"); await Cekej(() => O.Konfigurator.Modul == "M6" && O.Konfigurator.Postaveni > pp, 600); await Snimky(40);
        var K = O.Konfigurator; var sk = K.Skupiny;
        BlokSchema? B(string n) => sk.FirstOrDefault(g => g.Nazev == n) as BlokSchema;
        var jmena = new[] { "Dobití hladiny 7c", "Obecné", "Regionální hladina", "Profil a artéská voda", "Prameny", "Průsak", "Pobřežní pás", "Koeficient průsaku" };
        var klice = new[] { "dobiti", "obecne", "hladina", "profil", "prameny", "prusak", "pobrezi", "koeficient" };
        var bl = jmena.Select(B).ToArray();
        Je(sk.Count == 8 && bl.All(b => b is not null) && bl.Select(b => b!.Schema).SequenceEqual(klice), "M6: všech osm bloků má scénu s funkčním schématem (BlokSchema) a správný klíč schématu");
        Je(bl.All(b => b!.SceneFilePath.EndsWith(".tscn") && b.SceneFilePath.Contains("/bloky/Blok")), "každý blok je ve své .tscn odvozené od SkupinaParametru");
        foreach (var g in sk) g.Zobraz(true);
        await Snimky(40);
        string Podpis(BlokSchema b) { var v = b.Vysledek!; var h = new System.Text.StringBuilder(); foreach (var p in v.Panely) { foreach (var q in p.Serie) foreach (var y in q.Y) h.Append(double.IsNaN(y) ? "n" : Math.Round(y, 3).ToString()).Append(','); if (p.Rastr is not null) foreach (var t in p.Rastr.Tridy) h.Append(t); foreach (var c in p.Sloupce) h.Append(c.Hodnota).Append(';'); foreach (var c in p.Body) h.Append(c.ToString()); } foreach (var t in v.Souhrn) h.Append(t); return h.ToString(); }
        EditorParametru E(string id) => K.Editor(id)!;
        async Task<string> Zmen(BlokSchema b, params (string, Variant)[] z) { foreach (var (i, h) in z) E(i).ZadejJakoUzivatel(h); b.Obnov(); await Snimky(5); return Podpis(b); }
        Je(bl.All(b => (!IsInstanceValid(b!.Ilustrace) || !b.Ilustrace.Visible) && b.Pohled.Visible && b.Vysledek is not null && b.Pohled.Kresby.Count > 0 && b.Vysledek.Panely.Count == b.Pohled.Kresby.Count), "místo obrázku je schéma, panely jsou spočítané a nakreslené");
        Je(bl.All(b => b!.Pohled.Kresby.All(k => k.Prvku > 0)), $"všechny grafy mají prvky (po blocích {string.Join("/", bl.Select(b => b!.Pohled.Kresby.Count))} grafů)");
        Je(bl.All(b => b!.Pohled.SouhrnText.Length > 80 && b!.Pohled.PoznamkaText.Length > 20), "každý blok vysvětluje, co skutečně dělá kód (souhrn) a co je náhled (poznámka)");
        var dob = bl[0]!; var obe = bl[1]!; var hla = bl[2]!; var pro = bl[3]!; var pra = bl[4]!; var pru = bl[5]!; var pob = bl[6]!; var koe = bl[7]!;

        // ---- Regionální hladina
        var h0 = Podpis(hla);
        Je(hla.Pohled.SouhrnText.Contains("tlumená kopie povrchu") && hla.Pohled.Kresby[0].Legenda.Any(l => l.Contains("surová")), "Regionální hladina: souhrn říká, že hladina je tlumená kopie povrchu; v řezu je surová hladina i povrch");
        await SnimekBloku("m6-hladina-vychozi.png", hla, sk);
        Je(await Zmen(hla, ("ParametryVody.ZesileniUdoliBeta", 0.0)) != h0 && await Zmen(hla, ("ParametryVody.ZesileniUdoliBeta", 1.0)) == h0, "Regionální hladina: ZesileniUdoliBeta mění hladinu živě (a návrat na výchozí vrátí původní graf)");
        Je(await Zmen(hla, ("ParametryVody.HloubkaD0M", 6.0)) != h0, "Regionální hladina: HloubkaD0M 6 m posune hladinu"); E("ParametryVody.HloubkaD0M").ZadejJakoUzivatel(1.5);
        Je(await Zmen(hla, ("ParametryVody.HladinaPrechodM", 60.0)) != h0, "Regionální hladina: HladinaPrechodM 60 m mění přechod u moře");
        await SnimekBloku("m6-hladina-prechod60.png", hla, sk);
        E("ParametryVody.HladinaPrechodM").ZadejJakoUzivatel(5.0);
        hla.Obnov(); await Snimky(5);
        Je(Podpis(hla) == h0, "Regionální hladina: po vrácení všech hodnot je graf přesně původní (výpočet je deterministický)");

        // ---- Obecné
        var o0 = Podpis(obe);
        Je(obe.Pohled.Kresby[0].Prvku > 0 && obe.Vysledek!.Panely[0].Rastr is not null, "Obecné: řez sloupců vody (rastr tříd) se kreslí");
        await SnimekBloku("m6-obecne-vychozi.png", obe, sk);
        Je(await Zmen(obe, ("ParametryVody.SopkaNepropustna", false)) != o0, "Obecné: SopkaNepropustna = ne změní sopečnou zátku (sevřené vrstvy) v řezu");
        E("ParametryVody.SopkaNepropustna").ZadejJakoUzivatel(true);
        Je(await Zmen(obe, ("ParametryVody.HladinaSledujeErozi", false)) != o0, "Obecné: HladinaSledujeErozi = ne změní hladinu v rokli");
        E("ParametryVody.HladinaSledujeErozi").ZadejJakoUzivatel(true);
        Je(obe.Pohled.SouhrnText.Contains("Seed"), "Obecné: souhrn říká, kde se Seed vody v kódu uplatní");

        // ---- Profil a artéská voda
        var p0 = Podpis(pro);
        Je(pro.Pohled.SouhrnText.Contains("sevřen") || pro.Pohled.SouhrnText.Contains("artés"), "Profil: souhrn popisuje sevřenou (artéskou) vodu");
        await SnimekBloku("m6-profil-vychozi.png", pro, sk);
        Je(await Zmen(pro, ("ParametryVody.PolomerDoplnM", 40.0)) != p0, "Profil: PolomerDoplnM 40 m zkrátí dosah tlakové výšky");
        await SnimekBloku("m6-profil-polomer40.png", pro, sk);
        E("ParametryVody.PolomerDoplnM").ZadejJakoUzivatel(192.0);
        Je(await Zmen(pro, ("ParametryVody.FilmM", 3.0)) != p0, "Profil: FilmM 3 m mění film vody ve sloupcích"); E("ParametryVody.FilmM").ZadejJakoUzivatel(0.5);

        // ---- Prameny
        var pr0 = Podpis(pra);
        Je(pra.Pohled.SouhrnText.Contains("Seed"), "Prameny: souhrn uvádí Seed pramenů a počty druhů pramenů");
        await SnimekBloku("m6-prameny-vychozi.png", pra, sk);
        Je(await Zmen(pra, ("ParametryVody.PravdepodobnostBunky", 0.0)) != pr0 && pra.Pohled.Kresby.Count >= 2, "Prameny: PravdepodobnostBunky 0 odstraní prameny");
        E("ParametryVody.PravdepodobnostBunky").ZadejJakoUzivatel(0.6);
        Je(await Zmen(pra, ("ParametryVody.KrokKandidatuM", 100.0), ("ParametryVody.BunkaPramenuM", 8.0)) != pr0 && E("ParametryVody.KrokKandidatuM").HodnotaJson() == "10" && pra.Pohled.UpozorneniText.Contains("kandid"), "Prameny: editor sám omezí KrokKandidatuM na 10; při buňce 8 m schéma varuje, že krok je větší než buňka (kandidát mimo buňku)");
        E("ParametryVody.KrokKandidatuM").ZadejJakoUzivatel(2.0); E("ParametryVody.BunkaPramenuM").ZadejJakoUzivatel(24.0); pra.Obnov(); await Snimky(5);
        Je(Podpis(pra) == pr0, "Prameny: po vrácení hodnot je výsledek přesně původní");

        // ---- Průsak
        var u0 = Podpis(pru);
        Je(pru.Pohled.SouhrnText.Contains("dutin"), "Průsak: souhrn říká, že průsak se dnes týká jen plnění dutin");
        await SnimekBloku("m6-prusak-vychozi.png", pru, sk);
        Je(await Zmen(pru, ("ParametryVody.PrusakKoeficient", true)) != u0, "Průsak: zapnutí PrusakKoeficient změní křivky plnění dutiny");
        E("ParametryVody.PrusakKoeficient").ZadejJakoUzivatel(false);
        Je(await Zmen(pru, ("ParametryVody.PrusakSpadMax", 2.0)) != u0 && pru.Pohled.SouhrnText.Contains("zadáno 16, platí 2"), "Průsak: PrusakSpadMax 2: souhrn ukáže „zadáno X, platí Y“ u omezeného spádu");
        E("ParametryVody.PrusakSpadMax").ZadejJakoUzivatel(10.0);

        // ---- Pobřežní pás
        var b0 = Podpis(pob);
        await SnimekBloku("m6-pobrezi-vychozi.png", pob, sk);
        Je(await Zmen(pob, ("ParametryVody.PobrezHorizontDni", 365.0)) != b0, "Pobřežní pás: PobrezHorizontDni 365 dní rozšíří pás"); E("ParametryVody.PobrezHorizontDni").ZadejJakoUzivatel(30.0);
        Je(await Zmen(pob, ("ParametryVody.PrusakPobrezi", true)) != b0, "Pobřežní pás: PrusakPobrezi zapnuto: šířku dává průsak, ne pevný přechod");
        await SnimekBloku("m6-pobrezi-prusak.png", pob, sk);
        E("ParametryVody.PrusakPobrezi").ZadejJakoUzivatel(false);
        Je(await Zmen(pob, ("ParametryVody.PobrezPorovitost", 0.3)) == b0 || pob.Pohled.SouhrnText.Contains("nic nemění"), "Pobřežní pás: PobrezPorovitost nemění nic (souhrn to říká)");

        // ---- Dobití hladiny 7c
        var d0 = Podpis(dob); const double SUCHO0 = 30.0;
        await SnimekBloku("m6-dobiti-vychozi.png", dob, sk);
        Je(await Zmen(dob, ("ParametryKlimatu.HladinaSuchoM", 60.0)) != d0, "Dobití 7c: HladinaSuchoM 60 m sníží hladinu při slabém dobití");
        E("ParametryKlimatu.HladinaSuchoM").ZadejJakoUzivatel(SUCHO0);
        Je(await Zmen(dob, ("ParametryKlimatu.HladinaKlimaZapnuta", false)) != d0 && dob.Pohled.SouhrnText.Contains("vypnutá"), "Dobití 7c: HladinaKlimaZapnuta = ne: souhrn hlásí vypnuté dobití");
        E("ParametryKlimatu.HladinaKlimaZapnuta").ZadejJakoUzivatel(true); dob.Obnov(); await Snimky(5);

        // ---- Koeficient průsaku
        Je(koe.Vysledek!.Panely[0].Sloupce.Count > 10 && koe.Pohled.Kresby[0].Prvku > 10, $"Koeficient průsaku: sloupcový graf koeficientů ({koe.Vysledek.Panely[0].Sloupce.Count} hornin)");
        await SnimekBloku("m6-koeficient-vychozi.png", koe, sk);
        Je(koe.Pohled.UpozorneniText.Contains("53") || koe.Pohled.UpozorneniText.Contains("katalog"), "Koeficient průsaku: upozornění na materiály, které nejsou v katalogu");

        GD.Print($"\nOK {_ok}, CHYB {_chyb}"); GetTree().Quit(_chyb == 0 ? 0 : 1);
    }
}
