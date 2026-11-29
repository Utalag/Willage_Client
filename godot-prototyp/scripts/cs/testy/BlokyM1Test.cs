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
/// Gen-UI 10: funkční schémata bloků M1 (Masiv E87, Biomy, Mapa hornin, Mapa klimatu; BlokSchema): grafy počítá skutečný kód generátoru, parametry je hýbou živě, nepoužívané parametry jsou zešedlé.
/// Snímky: --snimky=složka (pod Xvfb): čtyři bloky ve výchozím stavu a po změně parametrů. Spuštění: Godot_mono --path godot-prototyp res://nastroje/testy/BlokyM1Test.tscn -- --snimky=/tmp/s
/// </summary>
public partial class BlokyM1Test : Node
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
        GD.Print($"- Gen-UI 10: schémata bloků M1 ({DisplayServer.GetName()})");
        var O = GD.Load<PackedScene>("res://nastroje/GeneratorSveta.tscn").Instantiate<GeneratorSvetaOkno>(); O.PrvniModul = "M1";
        var hotovo = ToSignal(J, WillageJadro.SignalName.PlanetaHotova); AddChild(O); await hotovo;
        await Cekej(() => O.Seznam.ItemCount == 11, 300);
        O.Seznam.Vyber("M1"); await Cekej(() => O.Konfigurator.Modul == "M1" && O.Konfigurator.Postaveni > 0, 300); await Snimky(40);
        var K = O.Konfigurator; var sk = K.Skupiny;
        BlokSchema? B(string n) => sk.FirstOrDefault(g => g.Nazev == n) as BlokSchema;
        var masiv = B("Masiv E87"); var biomy = B("Biomy"); var horniny = B("Mapa hornin"); var klima = B("Mapa klimatu");
        Je(sk.Count == 5 && masiv is not null && biomy is not null && horniny is not null && klima is not null && new[] { masiv, biomy, horniny, klima }.All(b => b!.Schema != ""), "M1: čtyři bloky mají scénu s funkčním schématem (BlokSchema), Sopky vlastní scénu");
        Je(masiv!.SceneFilePath.EndsWith("BlokMasiv.tscn") && biomy!.SceneFilePath.EndsWith("BlokBiomy.tscn") && horniny!.SceneFilePath.EndsWith("BlokHorniny.tscn") && klima!.SceneFilePath.EndsWith("BlokKlima.tscn"), "každý blok je ve své .tscn odvozené od SkupinaParametru");
        foreach (var g in sk) g.Zobraz(true);
        await Snimky(30);
        EditorParametru E(string id) => K.Editor("ParametrySveta." + id)!;
        Je(new[] { masiv, biomy, horniny, klima }.All(b => !b!.Ilustrace.Visible && b.Pohled.Visible && b.Vysledek is not null && b.Pohled.Kresby.Count > 0), "místo obrázku je schéma, panely jsou spočítané");
        Je(masiv.Pohled.Kresby.All(k => k.Prvku > 0 && k.Graf.Size.X > 300), $"Masiv: {masiv.Pohled.Kresby.Count} grafy se kreslí (prvků {string.Join("/", masiv.Pohled.Kresby.Select(k => k.Prvku))})");

        // ---- Masiv E87
        var v0 = masiv.Vysledek!; var vaha0 = v0.Panely[0].Serie[0].Y.ToArray();
        Je(masiv.Pohled.Kresby[0].Legenda.Contains("váha masivu") && masiv.Pohled.SouhrnText.Contains("MasivPodilDetail") && masiv.Pohled.UpozorneniText.Contains("preset"), "Masiv: legenda, souhrn (nepoužívaný MasivPodilDetail) a upozornění na preset jsou vidět");
        await SnimekBloku("m1-masiv-vychozi.png", masiv, sk);
        E("MasivM0").ZadejJakoUzivatel(0.7); E("MasivM1").ZadejJakoUzivatel(0.95); masiv.Obnov(); await Snimky(5);
        Je(!masiv.Vysledek!.Panely[0].Serie[0].Y.SequenceEqual(vaha0) && masiv.Vysledek.Panely[0].Serie[0].Y[80] == 0 && masiv.Pohled.Kresby[0].Prvku >= 3, "Masiv: MasivM0 a MasivM1 přestaví křivku váhy (živě, bez ručního obnovení uvnitř bloku)");
        E("MasivM0").ZadejJakoUzivatel(0.35); E("MasivM1").ZadejJakoUzivatel(0.7);
        E("P87AmpM").ZadejJakoUzivatel(60.0); masiv.Obnov(); await Snimky(5);
        Je(masiv.Pohled.SouhrnText.Contains("Délka velkých vln masivu (1 / P87Freq): zadáno 125 m, platí"), "Masiv: P87AmpM 60 m: souhrn ukáže, že kód natáhl vlny („zadáno 125 m, platí …“)");
        await SnimekBloku("m1-masiv-amp60.png", masiv, sk);
        E("P87AmpM").ZadejJakoUzivatel(12.0);
        var nepouziva = E("MasivPodilDetail");
        Je(nepouziva.Info is { Nepouziva: true } && nepouziva.Modulate.A < 0.7f && nepouziva.Info.Podpis.Contains("kód nepoužívá") && !E("P87AmpM").Info!.Nepouziva && E("P87AmpM").Modulate.A == 1f, "Masiv: MasivPodilDetail je zešedlý a označený „kód nepoužívá“, ostatní parametry běžně");

        // ---- Biomy
        biomy.Obnov(); await Snimky(5);
        var r0 = biomy.Vysledek!.Panely[0].Rastr!; int N0 = r0.Tridy.Count(t => t == 0);
        Je(biomy.Pohled.Kresby[0].Prvku >= 1 && r0.Tridy.Length == 4096 && biomy.Pohled.Kresby[0].Legenda.Count == 5 && biomy.Pohled.Kresby[1].Legenda.Count == 5, "Biomy: mapa biomů s legendou a podíly, řez reliéfem pěti biomů");
        await SnimekBloku("m1-biomy-vychozi.png", biomy, sk);
        var tr0 = biomy.Vysledek!.Panely[0].Rastr!.Tridy.ToArray();
        E("BiomRoztecM").ZadejJakoUzivatel(512.0); biomy.Obnov(); await Snimky(5);
        Je(!biomy.Vysledek!.Panely[0].Rastr!.Tridy.SequenceEqual(tr0), "Biomy: BiomRoztecM 512 m přestaví mapu biomů (větší oblasti)");
        await SnimekBloku("m1-biomy-roztec512.png", biomy, sk);
        E("BiomRoztecM").ZadejJakoUzivatel(256.0); biomy.Obnov();
        Je(E("Podil").Popis.Zamceny && E("Podil").Popis.DuvodZamceni.Contains("preset") && biomy.Pohled.UpozorneniText.Contains("preset"), "Biomy: Podil je v editoru jen ke čtení (přepíše ho preset typu planety) a schéma na to upozorňuje");
        E("BiomVelkeOblasti").ZadejJakoUzivatel(true); biomy.Obnov(); await Snimky(5);
        Je(biomy.Pohled.UpozorneniText.Contains("NotSupportedException") && biomy.Pohled.Kresby.Count == 3, "Biomy: BiomVelkeOblasti zapnuto: upozornění na pád generátoru, schéma se kreslí dál");
        E("BiomVelkeOblasti").ZadejJakoUzivatel(false); biomy.Obnov();
        Je(biomy.Pohled.SouhrnText.Contains("Pahorkatina: převýšení: 10 m; vlna: zadáno 140 m, platí"), "Biomy: souhrn ukazuje i u výchozích hodnot, že pahorkatině kód natáhl vlnu (zadáno 140 m, platí 172 m)");

        // ---- Mapa hornin
        horniny.Obnov(); await Snimky(5);
        Je(horniny.Pohled.Kresby[0].Legenda.Count >= 2 && horniny.Pohled.Kresby[1].Panel!.Sloupce.Count > 3 && horniny.Pohled.Kresby[1].Prvku > 3 && horniny.Pohled.SouhrnText.Contains("Zastupcu"), "Mapa hornin: mapa převládající horniny s legendou a sloupce zastoupení ve středu výřezu");
        await SnimekBloku("m1-horniny-vychozi.png", horniny, sk);
        E("Zastupcu").ZadejJakoUzivatel(1.0); horniny.Obnov(); await Snimky(5);
        Je(horniny.Pohled.Kresby[1].Panel!.Nadpis.Contains("prvních 1 z"), "Mapa hornin: Zastupcu 1: bere se jediná hornina, ostatní jsou vynechané");
        await SnimekBloku("m1-horniny-zastupcu1.png", horniny, sk);
        E("Zastupcu").ZadejJakoUzivatel(3.0);

        // ---- Mapa klimatu
        klima.Obnov(); await Snimky(5);
        var s1 = klima.Vysledek!.Panely[0].Sloupce.Max(c => c.Hodnota);
        Je(klima.Pohled.SouhrnText.Contains("nepoužívá") && klima.Pohled.UpozorneniText.Contains("preset"), "Mapa klimatu: souhrn a upozornění jsou vidět");
        await SnimekBloku("m1-klima-vychozi.png", klima, sk);
        Je(E("KlimaKHorniny").Popis.Zamceny && E("KlimaKHorniny").Popis.DuvodZamceni.Contains("preset") && E("KlimaKVoda").Popis.Zamceny, "Mapa klimatu: KlimaKHorniny a KlimaKVoda jsou v editoru jen ke čtení (přepíše je preset typu planety)");
        var zes = new[] { "KlimaMapaRoztecM", "KlimaMapaPrechodM", "KlimaMapaSila", "KlimaKVoda" };
        Je(zes.All(i => E(i).Info is { Nepouziva: true } && E(i).Modulate.A < 0.7f), "Mapa klimatu: čtyři nepoužívané parametry jsou zešedlé („kód nepoužívá“)");

        GD.Print($"\nOK {_ok}, CHYB {_chyb}"); GetTree().Quit(_chyb == 0 ? 0 : 1);
    }
}
