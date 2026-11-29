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
/// Gen-UI 10: scéna bloku M1 Sopky (BlokSopky): funkční 2D řez kuželem počítaný skutečnou třídou Sopky, tvarové parametry ho hýbou živě, rozmísťovací ne. Schválený popis z tabulky.
/// Snímky: --snimky=složka (pod Xvfb): výchozí řez, gamma 3 a kráter 0,4. Spuštění: Godot_mono --path godot-prototyp res://nastroje/testy/BlokySopkyTest.tscn -- --snimky=/tmp/s
/// </summary>
public partial class BlokySopkyTest : Node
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
        GD.Print($"- Gen-UI 10: scéna bloku M1 Sopky ({DisplayServer.GetName()})");
        var O = GD.Load<PackedScene>("res://nastroje/GeneratorSveta.tscn").Instantiate<GeneratorSvetaOkno>(); O.PrvniModul = "M1";
        var hotovo = ToSignal(J, WillageJadro.SignalName.PlanetaHotova); AddChild(O); await hotovo;
        await Cekej(() => O.Seznam.ItemCount == 11, 300);
        O.Seznam.Vyber("M1"); await Cekej(() => O.Konfigurator.Modul == "M1" && O.Konfigurator.Postaveni > 0, 300); await Snimky(40);
        var K = O.Konfigurator; var sk = K.Skupiny;
        var blok = sk.FirstOrDefault(g => g.Nazev == "Sopky") as BlokSopky;
        Je(sk.Count == 5 && blok is not null && blok.SceneFilePath.EndsWith("bloky/BlokSopky.tscn"), "M1: blok Sopky je ve vlastní scéně BlokSopky (ostatní bloky M1 zůstávají obecné)");
        foreach (var g in sk) g.Zobraz(true);
        var rez = blok!.Rez; var kr = rez.Kresba; SopkaRezVysledek R() => kr.Vysledek!;
        Je(blok.PopisText.Length > 40 && !blok.PopisText.Contains("k ověření") && blok.PopisText.StartsWith("Sopky: kolik"), "popis karty je z tabulky popisů a je schválený (bez štítku „k ověření“)");
        string[] tvar = { "SopkaVyskaMinM", "SopkaVyskaMaxM", "SopkaSklonDeg", "SopkaGamma", "SopkaStropDeg", "KraterRPodil", "KraterHloubkaPodil", "SopkaRezervaM", "StropPovrchuHladkostM" };
        string[] rozmisteni = { "Sopek", "SopkyRoztecM", "SopkyRoztecTol", "SopkyOkrajM", "SopkaOdOkrajeStartuM" };
        EditorParametru E(string id) => K.Editor("ParametrySveta." + id)!;
        Je(tvar.Concat(rozmisteni).All(i => E(i) is { Info.Stav: "schvaleno" }), "všech 14 parametrů Sopek má schválený popis (název, popis, interní název z tabulky)");
        Je(blok.MaVyrez == false && !blok.Ilustrace.Visible && rez.Visible && blok.Uvod.Visible, "Sopky: místo obrázku funkční řez (bez živého výřezu z generátoru)");

        // ---- výchozí řez: skutečné veličiny a kresba
        await Snimky(20);
        var r0 = R();
        Je(r0.Max.Hef == 40 && r0.Min.Hef == 20 && r0.Max.Gamma == 1.5 && r0.StropPovrchuM == 123 && r0.OkoliM == 64 && kr.Graf.Size.X > 300 && kr.Graf.Size.Y > 200 && kr.Vrstev >= 4, $"výchozí řez: min 20 m, max 40 m, γ 1,5, strop 123 m, graf {kr.Graf.Size.X:0}×{kr.Graf.Size.Y:0} px, osy {kr.XMin:0} … {kr.XMax:0} m a {kr.YMin:0} … {kr.YMax:0} m");
        Je(rez.SouhrnText.Contains("Min: zadáno 20 m") && rez.SouhrnText.Contains("Max: zadáno 40 m") && rez.SouhrnText.Contains("poloměr 146,5 m") && rez.SouhrnText.Contains("strop povrchu 123 m"), "souhrn pod řezem ukazuje skutečné poloměry a strop: " + rez.SouhrnText.Replace("\n", " | ").Substring(0, 120));
        await SnimekBloku("m1-sopky-vychozi.png", blok, sk);

        // ---- tvarové parametry hýbou řezem živě
        var puvodni = r0.Max.Kuzel.ToArray(); int stred = r0.R.Length / 2;
        E("SopkaGamma").ZadejJakoUzivatel(3.0); await Snimky(15);
        Je(Math.Abs(R().Max.Gamma - (0.95 * Math.Tan(35 * Math.PI / 180) - r0.TanReliefu) / Math.Tan(17 * Math.PI / 180)) < 1e-6 && R().Max.Gamma < 3 && rez.SouhrnText.Contains("γ 1,6 (zadáno 3"), $"gamma 3: strop sklonu 35 ° ji omezí na {R().Max.Gamma:0.00} (řez to ukáže, souhrn také)");
        await SnimekBloku("m1-sopky-gamma3.png", blok, sk);
        E("SopkaStropDeg").ZadejJakoUzivatel(60.0); await Snimky(15);
        Je(R().Max.Gamma == 3 && R().Max.Kuzel[stred + 40] < puvodni[stred + 40] && R().Max.MaxSklonDeg > r0.Max.MaxSklonDeg, "strop sklonu 60 °: platí gamma 3, svah je při patě plošší a pod vrcholem strmější");
        await SnimekBloku("m1-sopky-gamma3-strop60.png", blok, sk);
        E("SopkaStropDeg").ZadejJakoUzivatel(35.0); E("SopkaGamma").ZadejJakoUzivatel(1.5); await Snimky(10);
        Je(R().Max.Kuzel.SequenceEqual(puvodni), "návrat gamma 1,5 a stropu 35 ° dá původní řez");
        E("KraterRPodil").ZadejJakoUzivatel(0.4); await Snimky(15);
        Je(Math.Abs(R().Max.Rc - 0.4 * (40 / Math.Tan(17 * Math.PI / 180))) < 1e-6 && R().Max.Rc > 3 * r0.Max.Rc && R().Max.D > r0.Max.D && rez.SouhrnText.Contains("kráter 52,3 m"), $"kráter 0,4: poloměr {R().Max.Rc:0.#} m a hloubka {R().Max.D:0.#} m (z {r0.Max.Rc:0.#} a {r0.Max.D:0.#})");
        await SnimekBloku("m1-sopky-krater04.png", blok, sk);
        E("KraterRPodil").ZadejJakoUzivatel(0.12); await Snimky(10);
        E("SopkaSklonDeg").ZadejJakoUzivatel(30.0); await Snimky(10);
        Je(R().Max.R < r0.Max.R && kr.XMax == R().R[^1] && kr.XMax < 150, $"sklon 30 ° zúží kužel (poloměr {R().Max.R:0.#} m) a osa X se přizpůsobí (±{kr.XMax:0} m)");
        E("SopkaSklonDeg").ZadejJakoUzivatel(17.0);
        E("SopkaVyskaMaxM").ZadejJakoUzivatel(200.0); await Snimky(10);
        Je(R().Max.OrezanoStropem && R().Max.Hef < 200 && rez.SouhrnText.Contains("omezeno stropem"), $"výška 200 m: sopku omezí strop na {R().Max.Hef:0.#} m, souhrn to říká");
        E("SopkaVyskaMaxM").ZadejJakoUzivatel(40.0);
        E("SopkaRezervaM").ZadejJakoUzivatel(20.0); await Snimky(10);
        Je(R().StropPovrchuM == 108 && R().Max.Hef < 40, "rezerva 20 m posune strop povrchu na 108 m a zmenší sopku");
        E("SopkaRezervaM").ZadejJakoUzivatel(5.0);
        var hladkaPred = R().Max.Povrch[stred]; E("StropPovrchuHladkostM").ZadejJakoUzivatel(10.0); await Snimky(10);
        Je(R().Max.Povrch[stred] < hladkaPred - 0.5 && R().Max.Povrch[stred] < r0.OkoliM + R().Max.Hef - R().Max.D - 0.5, $"měkkost stropu 10 m (největší, co editor dovolí) ohne výsledný povrch níž než surový kužel (povrch {R().Max.Povrch[stred]:0.0} m, surový kužel {hladkaPred:0.0} m)");
        E("StropPovrchuHladkostM").ZadejJakoUzivatel(2.0); E("SopkaVyskaMinM").ZadejJakoUzivatel(30.0); await Snimky(10);
        Je(R().Min.Hef == 30 && R().Min.R > r0.Min.R, "nejmenší výška 30 m: spodní křivka se zvedne");
        E("SopkaVyskaMinM").ZadejJakoUzivatel(20.0);

        // ---- rozmísťovací parametry řez nemění
        await Snimky(10); var ref0 = R().Max.Kuzel.ToArray(); var ref1 = R().Min.Kuzel.ToArray();
        E("Sopek").ZadejJakoUzivatel(6.0); E("SopkyRoztecM").ZadejJakoUzivatel(800.0); E("SopkyRoztecTol").ZadejJakoUzivatel(0.3); E("SopkyOkrajM").ZadejJakoUzivatel(500.0); E("SopkaOdOkrajeStartuM").ZadejJakoUzivatel(300.0); await Snimky(10);
        Je(R().Max.Kuzel.SequenceEqual(ref0) && R().Min.Kuzel.SequenceEqual(ref1), "počet sopek, rozteč, tolerance a odstupy řez nemění (jen popis rozmístění)");
        E("Sopek").ZadejJakoUzivatel(2.0); E("SopkyRoztecM").ZadejJakoUzivatel(384.0); E("SopkyRoztecTol").ZadejJakoUzivatel(0.1); E("SopkyOkrajM").ZadejJakoUzivatel(320.0); E("SopkaOdOkrajeStartuM").ZadejJakoUzivatel(100.0);
        Je(R().Max.Kuzel.SequenceEqual(puvodni), "po návratu všech hodnot je řez opět výchozí");

        // ---- nesmyslné hodnoty řez nezboří
        E("SopkaRezervaM").ZadejJakoUzivatel(120.0); await Snimky(10);
        Je(!R().Max.Vejde && rez.SouhrnText.Contains("zadáno 40 m, skutečně 0 m"), "příliš velká rezerva: sopka se pod strop nevejde, řez se nezboří a souhrn to ukáže");
        E("SopkaRezervaM").ZadejJakoUzivatel(5.0);

        GD.Print($"\nOK {_ok}, CHYB {_chyb}"); GetTree().Quit(_chyb == 0 ? 0 : 1);
    }
}
