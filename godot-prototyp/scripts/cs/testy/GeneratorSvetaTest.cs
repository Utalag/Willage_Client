using WillagePrototyp.Ui;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WillagePrototyp.Jadro;
using WillagePrototyp.OknoGeneratoru;

namespace WillagePrototyp.Testy;

/// <summary>
/// G-5: test okna 1 (instancuje res://nastroje/GeneratorSveta.tscn). Seznam modulů, konfigurátory ze schématu pro všechny moduly
/// (počet editorů, hodnoty editorů = sada), změna parametru přes editor → neplatné jen dotčené, přepočet → M0–M4 z paměti,
/// výchozí hodnoty modulu → otisky zpět, zástupný modul, uložení a potvrzení (zamčené editory). Snímky okna, když běží renderer
/// (pod Xvfb bez --headless): --snimky=složka.
/// Spuštění: Godot_mono [--headless] --path godot-prototyp res://nastroje/testy/GeneratorSvetaTest.tscn -- --kes=/tmp/willage-test-kes-6d [--snimky=/tmp/g5]
/// </summary>
public partial class GeneratorSvetaTest : Node
{
    int _ok, _chyb;
    void Je(bool c, string co) { if (c) { _ok++; GD.Print("  OK: ", co); } else { _chyb++; GD.Print("  CHYBA: ", co); } }
    static string Arg(string k, string d) => OS.GetCmdlineUserArgs().FirstOrDefault(a => a.StartsWith("--" + k + "="))?.Split('=', 2)[1] ?? d;

    async Task<bool> Cekej(Func<bool> podminka, int snimku = 1200)
    {
        for (int i = 0; i < snimku; i++) { if (podminka()) return true; await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        return podminka();
    }

    string _snimky = "";
    bool Renderer => DisplayServer.GetName() != "headless";
    async Task Snimek(string jmeno)
    {
        if (_snimky == "" || !Renderer) return;
        for (int i = 0; i < 4; i++) await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        System.IO.Directory.CreateDirectory(_snimky);
        var img = GetViewport().GetTexture().GetImage();
        img.SavePng(System.IO.Path.Combine(_snimky, jmeno));
        GD.Print($"  snímek {jmeno} {img.GetWidth()}×{img.GetHeight()}");
    }

    public override async void _Ready()
    {
        var j = WillageJadro.Instance;
        if (j is null) { GD.Print("CHYBA: autoload WillageJadro chybí"); GetTree().Quit(1); return; }
        j.KesCesta = Arg("kes", j.KesCesta); _snimky = Arg("snimky", "");
        if (Renderer) { GetWindow().Size = new Vector2I(1600, 960); }
        GD.Print($"- G-5: okno Generátor světa ({DisplayServer.GetName()})");
        var moduly = new List<string>();
        j.ModulHotov += (id, n, st, ms) => moduly.Add($"{id}:{st}");

        // 1. otevření okna = generace celé planety na pozadí
        var sw = Stopwatch.StartNew();
        var okno = GD.Load<PackedScene>("res://nastroje/GeneratorSveta.tscn").Instantiate<GeneratorSvetaOkno>();
        var hotovo = ToSignal(j, WillageJadro.SignalName.PlanetaHotova);
        AddChild(okno);
        var s = (Godot.Collections.Dictionary)(await hotovo)[0];
        double celaMs = sw.Elapsed.TotalMilliseconds;
        Je((string)s["OtiskMapy"] == "800d420bb00047de" && (string)s["OtiskKlimatu"] == "cb11da8d141a2a5e" && (int)s["Vodniku"] == 86,
            $"celá planeta při otevření okna {celaMs:F0} ms (fasáda {j.PosledniVysledek?.Ms:F0} ms; keš eroze {j.KesCesta}): mapa {s["OtiskMapy"]}, klima {s["OtiskKlimatu"]}, vodníků {s["Vodniku"]}");
        var seznam = okno.Seznam; var konf = okno.Konfigurator;
        await Cekej(() => seznam.ItemCount == 11 && konf.Modul == "M0" && konf.Postaveni > 0);
        Je(seznam.ItemCount == 11, $"SeznamModulu: {seznam.ItemCount} modulů (M0–M7 + zástupné M6d, M8, M9)");
        Je(konf.Modul == "M0" && konf.Editory.Count() == 10, $"po otevření vybrán M0 s {konf.Editory.Count()} editory");
        await Cekej(() => okno.Retez.Stavy.Count == 11 && okno.Retez.Stavy.Values.All(v => v is "Spocitano" or "Zastupny"));
        Je(okno.Retez.Stavy.Count == 11 && okno.Retez.Stavy.Values.All(v => v is "Spocitano" or "Zastupny"), "RetezPrepoctu: 11 článků, spočteno / zástupný");

        // 2. konfigurátor pro každý modul ze schématu; hodnota editoru = hodnota sady (žádné zaokrouhlení prvkem)
        int editoru = 0, jinych = 0, skupin = 0;
        foreach (var m in j.PosledniModuly)
        {
            int pred = konf.Postaveni; seznam.Vyber(m.Id);
            await Cekej(() => konf.Postaveni > pred);
            int ocek = m.Zastupny ? 0 : j.ParametryDto(m.Id).Count;
            if (konf.Editory.Count() != ocek) Je(false, $"{m.Id}: {konf.Editory.Count()} editorů ≠ {ocek}");
            editoru += konf.Editory.Count(); skupin += m.Zastupny ? 0 : konf.Popis!.Skupiny.Count;
            foreach (var e in konf.Editory) if (e.HodnotaJson() != e.Popis!.Parametr.Hodnota) { jinych++; GD.Print($"    {e.Id}: editor {e.HodnotaJson()} ≠ sada {e.Popis.Parametr.Hodnota}"); }
        }
        Je(editoru == 202 && skupin == 35, $"konfigurátory ze schématu: {editoru} editorů ve {skupin} skupinách (202 / 35)");
        Je(jinych == 0, $"hodnota každého editoru = hodnota sady ({jinych} rozdílů)");

        // 3. M4: 20 editorů v 5 skupinách + náhled eroze
        { int pred = konf.Postaveni; seznam.Vyber("M4"); await Cekej(() => konf.Postaveni > pred); }
        Je(konf.Editory.Count() == 20 && konf.Popis!.Skupiny.Count == 5, $"M4: {konf.Editory.Count()} editorů v {konf.Popis?.Skupiny.Count} skupinách");
        // G-7: M4 má vlastní náhled (výchozí vrstva VyskaPlanety), už ne vrstvu Eroze hotové planety
        await Cekej(() => okno.Nahled.Modul == "M4" && okno.Nahled.VrstvaModulu == Willage.Gen.Api.Dto.VrstvaNahleduDto.VyskaPlanety && okno.Nahled.MapaModulu.Texture is ImageTexture);
        Je(okno.Nahled.VlastniNahled && okno.Nahled.VrstvaModulu == Willage.Gen.Api.Dto.VrstvaNahleduDto.VyskaPlanety && okno.Nahled.MapaModulu.Texture is ImageTexture, "NahledModulu: M4 → vlastní náhled (výška planety), textura");
        await Snimek("01-okno-m4.png");

        // 4. změna parametru M5 přes editor → neplatné jen M5 a závislé
        { int pred = konf.Postaveni; seznam.Vyber("M5"); await Cekej(() => konf.Postaveni > pred); }
        var ed = konf.Editor("ParametryKlimatu.VyskovyGradientCNaM")!;
        var zm = ToSignal(j, WillageJadro.SignalName.ParametrZmenen);
        ed.ZadejJakoUzivatel(0.06);
        var z = await zm;
        var nepl = string.Join(",", z[3].AsStringArray());
        Je(z[1].AsBool() && nepl == "M5,M6,M6d,M7,M8,M9", $"editor VyskovyGradientCNaM 0.05 → 0.06: přijato, neplatné {nepl}");
        await Cekej(() => okno.Retez.Stavy.GetValueOrDefault("M5") == "Ceka");
        Je(okno.Retez.Stavy["M4"] == "Spocitano" && okno.Retez.Stavy["M5"] == "Ceka" && okno.Retez.Stavy["M7"] == "Ceka", "RetezPrepoctu: M4 spočteno, M5 a M7 čeká");
        Je(seznam.StavPolozky("M6").Contains("čeká") && seznam.StavPolozky("M3").Contains("spočteno"), "SeznamModulu ukazuje čeká / spočteno");
        await Cekej(() => okno.Nahled.Nahled.Vrstva == Willage.Gen.Api.Dto.VrstvaMapyDto.Teplota, 60);
        await Snimek("02-okno-m5-zmena.png");
        var zast = okno.Zastaralost;
        Je(zast.Zastaraly("M5") && zast.Zastaraly("M7") && !zast.Zastaraly("M4") && !zast.Zastaraly("M0"), $"Gen-UI 6: zastaralé moduly po změně M5: {string.Join(",", zast.Moduly.OrderBy(x => x))} (M4 ne)");
        Je(okno.Nahled.ZnackaViditelna && okno.Nahled.ZnackaText.Contains("Zastaralý náhled") && okno.Nahled.MapaModulu.Modulate.R < 0.8f && okno.Rez.ZnackaViditelna && okno.Rez.Plocha.Modulate.R < 0.8f, "Gen-UI 6: náhled i řez M5 mají značku zastaralosti a jsou ztmavené");
        await Snimek("02b-zastaraly-nahled.png");
        { int pred = konf.Postaveni; seznam.Vyber("M4"); await Cekej(() => konf.Postaveni > pred); }
        Je(!okno.Nahled.ZnackaViditelna || !okno.Nahled.ZnackaText.Contains("Zastaralý"), "Gen-UI 6: M4 (nezměněný) značku zastaralosti nemá");
        { int pred = konf.Postaveni; seznam.Vyber("M5"); await Cekej(() => konf.Postaveni > pred); }
        Je(okno.Nahled.ZnackaText.Contains("Zastaralý"), "Gen-UI 6: návrat na M5 – značka zůstává");

        // 5. Přepočítat modul + závislé
        moduly.Clear(); sw.Restart();
        hotovo = ToSignal(j, WillageJadro.SignalName.PlanetaHotova);
        konf.GetNode<Button>("Akce/Prepocitat").EmitSignal(BaseButton.SignalName.Pressed);
        s = (Godot.Collections.Dictionary)(await hotovo)[0];
        double prepMs = sw.Elapsed.TotalMilliseconds;
        await Cekej(() => !okno.Nahled.ZnackaViditelna && !okno.Rez.ZnackaViditelna, 600);
        Je(!zast.Nejake && !okno.Nahled.ZnackaViditelna && !okno.Rez.ZnackaViditelna && okno.Nahled.MapaModulu.Modulate.R > 0.99f, "Gen-UI 6: po přepočtu značka zmizí a mapa není ztmavená");
        var mstr = string.Join(",", moduly);
        Je(mstr.StartsWith("M0:ZPameti,M1:ZPameti,M2:ZPameti,M3:ZPameti,M4:ZPameti,M5:Spocitano,M6:Spocitano,M6d:Zastupny,M7:Spocitano"), $"přepočet {prepMs:F0} ms: {mstr}");
        Je((string)s["OtiskKlimatu"] != "cb11da8d141a2a5e" && (string)s["OtiskMapy"] == "800d420bb00047de", $"jiný gradient → klima {s["OtiskKlimatu"]}, mapa beze změny");
        await Cekej(() => okno.Diagnostika.Text.Contains("spočteno 3"), 120);
        Je(okno.Diagnostika.Text.Contains("spočteno 3, z paměti 5"), "Diagnostika: spočteno 3 (M5, M6, M7), z paměti 5 (M0–M4): " + okno.Diagnostika.Text.Replace("\n", " | "));

        // 6. výchozí hodnoty modulu → otisky zpět
        { int pred = konf.Postaveni; konf.VychoziModulu(); await Cekej(() => konf.Postaveni > pred); }
        Je(konf.Editor("ParametryKlimatu.VyskovyGradientCNaM")!.HodnotaJson() == "0.05", "Výchozí hodnoty: editor zpět 0.05");
        hotovo = ToSignal(j, WillageJadro.SignalName.PlanetaHotova);
        konf.GetNode<Button>("Akce/Prepocitat").EmitSignal(BaseButton.SignalName.Pressed);
        s = (Godot.Collections.Dictionary)(await hotovo)[0];
        Je((string)s["OtiskKlimatu"] == "cb11da8d141a2a5e" && (int)s["Vodniku"] == 86 && (string)s["OtiskMapy"] == "800d420bb00047de", $"otisky zpět: klima {s["OtiskKlimatu"]}, vodníků {s["Vodniku"]}");

        // 7. zástupný modul
        { int pred = konf.Postaveni; seznam.Vyber("M8"); await Cekej(() => konf.Postaveni > pred); }
        Je(konf.Editory.Count() == 0 && konf.GetNode<Label>("Nehotovy").Visible && konf.GetNode<Label>("Nehotovy").Text.Contains("zatím není hotový"), "M8: nehotový modul: krátký text, žádné editory");
        Je(GetTree().GetNodesInGroup("zastupne").Count == 0 && konf.GetNodeOrNull<Button>("Akce/UlozitSadu") is { Disabled: true }, "Gen-UI 8: v okně nejsou zástupné panely; Uložit sadu je vypnuté tlačítko (TODO: jádro nemá sady)");
        await Snimek("03-okno-m8-nehotovy.png");

        // 7b. seed v horní liště (Gen-UI 2)
        { int pred = konf.Postaveni; seznam.Vyber("M0"); await Cekej(() => konf.Postaveni > pred); }
        var seed = okno.Lista.Seed;
        Je((long)seed.Value == 49 && konf.Editor(SeedPlanety.IdParametru)!.HodnotaJson() == "49", "seed v liště = 49 = editor M0");
        var zs = ToSignal(j, WillageJadro.SignalName.ParametrZmenen);
        seed.Value = 50;   // jako zadání uživatelem (ValueChanged)
        var zz = await zs;
        Je(zz[0].AsString() == SeedPlanety.IdParametru && zz[1].AsBool() && zz[3].AsStringArray().Contains("M0") && zz[3].AsStringArray().Contains("M7"), $"seed 50: přijato, neplatné {string.Join(",", zz[3].AsStringArray())}");
        await Cekej(() => konf.Editor(SeedPlanety.IdParametru)!.HodnotaJson() == "50" && j.PosledniInfo?.Seed == 50, 600);
        Je(zast.Zastaraly("M0") && zast.Zastaraly("M7"), "Gen-UI 6: změna seedu označí zastaralé všechny moduly (M0…M7)");
        Je(konf.Editor(SeedPlanety.IdParametru)!.HodnotaJson() == "50" && j.PosledniInfo?.Seed == 50, "editor M0 sleduje seed z lišty, PlanetaInfo.Seed = 50");
        zs = ToSignal(j, WillageJadro.SignalName.ParametrZmenen);
        konf.Editor(SeedPlanety.IdParametru)!.ZadejJakoUzivatel(49);   // zpět přes editor M0
        await zs;
        await Cekej(() => (long)seed.Value == 49 && j.PosledniInfo?.Seed == 49, 600);
        Je((long)seed.Value == 49 && j.PosledniInfo?.Seed == 49, "seed v liště sleduje editor M0 (zpět na 49)");
        zast.Zrus();   // seed jsme vrátili na 49: planeta je zase ta, kterou ukazují náhledy
        await Snimek("06-seed-lista.png");

        // 7c. sbalitelné skupiny a hledání (Gen-UI 3)
        { int pred = konf.Postaveni; seznam.Vyber("M4"); await Cekej(() => konf.Postaveni > pred); }
        int celk = konf.Editory.Count();
        Je(konf.Skupiny.Count >= 3 && konf.Skupiny[0].Rozbaleno && konf.Skupiny.Skip(1).All(g => !g.Rozbaleno), $"M4: {konf.Skupiny.Count} skupin, rozbalená jen první");
        Je(konf.ViditelnychEditoru > 0 && konf.ViditelnychEditoru < celk, $"sbalené skupiny skryjí editory ({konf.ViditelnychEditoru} viditelných z {celk})");
        Je(konf.Skupiny.All(g => g.Ilustrace.Texture is not null && g.PopisText.Length > 10 && g.IlustraceCesta.StartsWith("res://nastroje/ilustrace/m4/")), "Gen-UI 7: každá skupina má ilustraci (zástupnou) a popis");
        await Snimek("08b-skupina-ilustrace.png");
        var druha = konf.Skupiny[1]; druha.Klikni();
        Je(druha.Rozbaleno && druha.HlavickaText.StartsWith("▾"), "klik na hlavičku skupinu rozbalí");
        konf.Hledani.Rozbalit();
        Je(konf.Skupiny.All(g => g.Rozbaleno) && konf.ViditelnychEditoru == celk, "Rozbalit vše: všechny skupiny a editory viditelné");
        konf.Hledani.Sbalit();
        Je(konf.Skupiny.All(g => !g.Rozbaleno) && konf.ViditelnychEditoru == 0, "Sbalit vše: nic viditelného");
        konf.Skupiny[2].Klikni();   // zapamatované sbalení: přežije hledání i změnu modulu
        konf.Hledani.Hledat.Text = "koryto"; konf.Hledani.Hledat.EmitSignal(LineEdit.SignalName.TextChanged, "koryto");
        int shod = konf.ViditelnychEditoru;
        Je(konf.Skupiny.Where(g => g.Visible).All(g => !g.Uvod.Visible), "Gen-UI 7: při hledání se úvod skupiny (ilustrace) schová");
        Je(shod >= 3 && shod < celk && konf.Hledani.PocetText == $"{shod} z {celk}" && !konf.Hledani.AkceZapnute, $"hledání „koryto“: {shod} z {celk}, Sbalit/Rozbalit vše vypnuté");
        Je(konf.Skupiny.Where(g => g.Visible).All(g => g.Rozbaleno && g.HlavickaText.Contains(" z ")), "skupiny s nálezem jsou rozbalené a ukazují „n z N“");
        Je(konf.Skupiny.Count(g => g.Visible) < konf.Skupiny.Count, "skupiny bez nálezu se skryjí");
        await Snimek("07-hledani-koryto.png");
        konf.Hledani.Hledat.Text = "xyzneexistuje"; konf.Hledani.Hledat.EmitSignal(LineEdit.SignalName.TextChanged, "xyzneexistuje");
        Je(konf.ViditelnychEditoru == 0 && konf.Hledani.PocetText.StartsWith("nic nenalezeno"), "nenalezeno: nic viditelného a hláška");
        konf.Hledani.Hledat.Text = ""; konf.Hledani.Hledat.EmitSignal(LineEdit.SignalName.TextChanged, "");
        Je(konf.Skupiny[2].Rozbaleno && konf.Skupiny.Where((g, i) => i != 2).All(g => !g.Rozbaleno) && konf.Skupiny.All(g => g.Visible), "po smazání dotazu se vrátí uložené sbalení (rozbalená jen třetí skupina)");
        { int pred = konf.Postaveni; seznam.Vyber("M5"); await Cekej(() => konf.Postaveni > pred); }
        Je(konf.Hledani.Hledat.Text == "" && konf.Dotaz == "", "změna modulu vymaže dotaz");
        { int pred = konf.Postaveni; seznam.Vyber("M4"); await Cekej(() => konf.Postaveni > pred); }
        Je(konf.Skupiny[2].Rozbaleno && !konf.Skupiny[0].Rozbaleno, "sbalení M4 se pamatuje při návratu k modulu");
        await Snimek("08-skupiny-sbalene.png");

        // 7d. nápověda „?“ (Gen-UI 4)
        konf.Skupiny[0].Zobraz(true);
        var e0 = konf.Editory.First(e => e.IsVisibleInTree() && !e.Zamceny);
        var otazka = e0.GetNode<Button>("Napoveda");
        Je(!konf.NapovedaPanel.Visible && otazka.TooltipText.Contains(e0.Id), "panel nápovědy je zpočátku skrytý, tooltip „?“ má text o parametru");
        otazka.EmitSignal(BaseButton.SignalName.Pressed);
        Je(konf.NapovedaPanel.Visible && konf.NapovedaId == e0.Id && konf.NapovedaPanelText.Contains(e0.Id) && konf.NapovedaPanelText.Contains("Typ: ") && !konf.NapovedaPanelText.Contains("zástupný"), "„?“ ukáže panel s popisem z metadat (bez „zástupný“)");
        Je(konf.NadpisTooltip.Contains("Závisí na: M2") && konf.NadpisTooltip.Contains("M4"), "nadpis modulu má v tooltipu přehled o modulu");
        await Snimek("09-napoveda.png");
        otazka.EmitSignal(BaseButton.SignalName.Pressed);
        Je(!konf.NapovedaPanel.Visible, "druhý stisk „?“ panel schová");
        otazka.EmitSignal(BaseButton.SignalName.Pressed);
        { int pred = konf.Postaveni; seznam.Vyber("M5"); await Cekej(() => konf.Postaveni > pred); }
        Je(!konf.NapovedaPanel.Visible, "změna modulu panel nápovědy schová");
        { int pred = konf.Postaveni; seznam.Vyber("M0"); await Cekej(() => konf.Postaveni > pred); }

        // 8. uložení a potvrzení
        string wpln = "/tmp/g5test/planeta.wpln"; System.IO.Directory.CreateDirectory("/tmp/g5test");
        if (System.IO.File.Exists(wpln)) System.IO.File.Delete(wpln);
        okno.Lista.GetNode<Button>("Ulozit").EmitSignal(BaseButton.SignalName.Pressed);   // otevře dialog Uložit
        await Cekej(() => okno.Lista.DialogUlozit.Visible, 120);
        Je(okno.Lista.DialogUlozit.Visible && okno.Lista.DialogUlozit.FileMode == FileDialog.FileModeEnum.SaveFile && okno.Lista.DialogNacist.FileMode == FileDialog.FileModeEnum.OpenFile, "Uložit jako…: otevře se FileDialog (uložit), Načíst… má dialog (otevřít)");
        await Snimek("05-dialog-ulozit.png");
        okno.Lista.DialogUlozit.Hide();
        okno.Lista.DialogUlozit.EmitSignal(FileDialog.SignalName.FileSelected, "/tmp/g5test/planeta");   // výběr v dialogu bez přípony
        await Cekej(() => System.IO.File.Exists(wpln), 600);
        Je(System.IO.File.Exists(wpln), "Uložit WPLN: soubor existuje");
        { int pred = konf.Postaveni; seznam.Vyber("M5"); await Cekej(() => konf.Postaveni > pred); }
        int predP = konf.Postaveni;
        okno.Lista.GetNode<Button>("Potvrdit").EmitSignal(BaseButton.SignalName.Pressed);
        await Cekej(() => konf.Postaveni > predP && j.PosledniInfo is { Potvrzena: true });
        Je(j.PosledniInfo?.Potvrzena == true && okno.Lista.Info.Text.Contains("POTVRZENÁ"), "Potvrdit planetu: " + okno.Lista.Info.Text);
        Je(konf.Editory.All(e => e.Zamceny), "po potvrzení jsou všechny editory zamčené");
        int odeslano = 0; foreach (var e in konf.Editory) e.Zmena += (_, _) => odeslano++;
        konf.Editor("ParametryKlimatu.VyskovyGradientCNaM")!.ZadejJakoUzivatel(0.07);
        zm = ToSignal(j, WillageJadro.SignalName.ParametrZmenen);
        j.Nastav("ParametryKlimatu.VyskovyGradientCNaM", "0.07");
        z = await zm;
        Je(odeslano == 0 && !z[1].AsBool() && konf.Editor("ParametryKlimatu.VyskovyGradientCNaM")!.HodnotaJson() == "0.05", $"zamčený editor nic neodešle a drží 0.05; Nastav odmítnut: {z[2]}");
        await Snimek("04-okno-potvrzeno.png");

        GD.Print($"OK {_ok}, chyb {_chyb}");
        GetTree().Quit(_chyb);
    }
}
