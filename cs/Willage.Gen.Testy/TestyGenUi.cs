using Willage.Gen.Api;
using Willage.Gen.Api.Konfigurator;
using Willage.Gen.Data;

namespace Willage.Gen.Testy;

/// <summary>Gen-UI (okno Generátor světa): logika bez Godotu – hledání parametrů, text nápovědy z metadat. Godot část: GeneratorSvetaTest.</summary>
public static class TestyGenUi
{
    public static void Spust()
    {
        var data = DataSveta.Najdi(AppContext.BaseDirectory);
        var kes = Path.Combine(Path.GetTempPath(), "willage-test-kes-6d");
        var g = new GeneratorSveta(data, kes);

        T.Sekce("Gen-UI 3: hledání parametrů (diakritika, víc slov, skupina, jednotka)");
        T.Je(HledaniParametru.Normalizuj("Šířka Řeky Ž") == "sirka reky z", "normalizace: malá písmena bez diakritiky");
        T.Je(HledaniParametru.Slova("  Sklon  eroze ").SequenceEqual(new[] { "sklon", "eroze" }) && HledaniParametru.Slova(" ").Count == 0, "slova dotazu");
        var vse = new Dictionary<string, PopisKonfiguratoru>();
        foreach (var m in g.Moduly.Seznam().Where(m => !m.Zastupny)) vse[m.Id] = Konfigurator.Sestav(m.Id, g.Moduly.Parametry(m.Id), false);
        int celkem = vse.Values.Sum(k => k.PocetEditoru);
        T.Je(celkem == 202 && vse.Values.All(k => HledaniParametru.Najdi(k, "") is null && HledaniParametru.Najdi(k, "   ") is null), "prázdný dotaz = žádný filtr (202 parametrů)");

        var m0 = vse["M0"]; var seed = HledaniParametru.Najdi(m0, "seed");
        T.Je(seed is not null && seed.Contains("ParametrySveta.Seed"), "„seed“ najde ParametrySveta.Seed v M0");
        T.Je(HledaniParametru.Najdi(m0, "SEED")!.SetEquals(seed!), "velikost písmen nevadí");
        var m4 = vse["M4"];
        var kk = HledaniParametru.Najdi(m4, "koryto")!;
        T.Je(kk.Count >= 3 && kk.All(id => id.Contains("Koryto", StringComparison.OrdinalIgnoreCase) || HledaniParametru.Seno(m4.Skupiny.SelectMany(s => s.Editory).First(e => e.Parametr.Id == id)).Contains("koryto")), $"„koryto“ v M4: {kk.Count} parametrů (název nebo skupina Koryto)");
        var dva = HledaniParametru.Najdi(m4, "koryto sirk")!;
        T.Je(dva.Count >= 1 && dva.Count < kk.Count && dva.All(kk.Contains), $"dvě slova = průnik ({dva.Count} z {kk.Count})");
        var diak = HledaniParametru.Najdi(m4, "odtok srazky");   // skupina „Odtok a srážky“ bez diakritiky
        T.Je(diak is not null && diak.Count >= 3, $"hledání bez diakritiky najde skupinu „Odtok a srážky“ ({diak?.Count})");
        T.Je(HledaniParametru.Najdi(m4, "xyzneexistuje")!.Count == 0, "neexistující slovo = 0 výsledků");
        var jedn = vse.Values.SelectMany(k => k.Skupiny.SelectMany(s => s.Editory)).Where(e => e.Parametr.Jednotka == "m").Select(e => e.Parametr.Id).ToHashSet();
        var hl = vse.Values.Select(k => HledaniParametru.Najdi(k, "[m]")).Where(x => x is not null).SelectMany(x => x!).ToHashSet();
        T.Je(jedn.Count > 0 && jedn.IsSubsetOf(hl), $"hledání podle jednotky „[m]“ najde všech {jedn.Count} parametrů v metrech");

        T.Sekce("Gen-UI 4: nápověda z metadat schématu");
        var vsechny = vse.Values.SelectMany(k => k.Skupiny.SelectMany(sk => sk.Editory)).Select(e => e.Parametr).ToList();
        T.Je(vsechny.All(p => NapovedaParametru.Text(p).Contains(p.Id) && NapovedaParametru.Text(p).Contains($"Modul {p.Modul}") && NapovedaParametru.Text(p).Contains("Typ: ") && NapovedaParametru.Text(p).Contains("Hodnota: ")), "nápověda všech 202 parametrů: id, modul, typ, hodnota");
        var dec = vsechny.First(p => !p.JenCteni && p.Typ == "Desetinne" && p.Min is double a && p.Max is double b && b > a && p.Jednotka is not ("" or "–"));
        string td = NapovedaParametru.Text(dec);
        T.Je(td.Contains("Rozsah: ") && td.Contains("jednotka " + dec.Jednotka) && td.Contains("(výchozí)") && td.Contains("Změna zneplatní modul " + dec.Modul), $"desetinný parametr {dec.Id}: rozsah, jednotka, výchozí, dopad změny");
        T.Je(NapovedaParametru.Text(dec with { Hodnota = "123.5", Vychozi = "1" }).Contains("(změněno)"), "změněná hodnota je označená");
        var ro = vsechny.First(p => p.JenCteni);
        T.Je(NapovedaParametru.Text(ro).Contains("Jen čtení") && !NapovedaParametru.Text(ro).Contains("Změna zneplatní"), "jen čtení: důvod, bez věty o zneplatnění");
        T.Je(NapovedaParametru.Text(dec, true).Contains("zamčený"), "potvrzená planeta: parametr je zamčený");
        var vol = vsechny.First(p => p.Typ == "Volba");
        T.Je(NapovedaParametru.Text(vol).Contains("Volby: ") && NapovedaParametru.Text(vol).Contains("volba z nabídky"), "volba: výčet voleb");
        var js = vsechny.First(p => p.Typ is "Pole" or "Tabulka");
        T.Je(NapovedaParametru.Text(js).Contains("(JSON)"), "pole a tabulka: označené jako JSON");
        T.Je(NapovedaParametru.Text(dec with { Napoveda = "Podíl moře na povrchu." }).StartsWith("Podíl moře na povrchu.\n"), "autorský text schématu (až bude) jde jako úvodní věta");
        var ed = Konfigurator.Editor(dec with { Napoveda = "" }, false);
        T.Je(ed.NapovedaZMetadat && !Konfigurator.Editor(dec with { Napoveda = "x" }, false).NapovedaZMetadat, "příznak NapovedaZMetadat: bez autorského textu = true");
        var mm = g.Moduly.Seznam();
        var m4t = NapovedaParametru.Modul(mm.First(m => m.Id == "M4"), Konfigurator.Zavisle(mm, "M4"), 20, 5);
        T.Je(m4t.Contains("M4") && m4t.Contains("Závisí na: M2") && m4t.Contains("M5") && m4t.Contains("20 ve 5"), "text o modulu M4: závislosti, co se přepočte, počet parametrů");
        T.Je(NapovedaParametru.Modul(mm.First(m => m.Zastupny), Array.Empty<string>(), 0, 0).Contains("Zástupný modul"), "zástupný modul: text o nehotovosti");

        T.Sekce("Gen-UI 7: ilustrace a popis skupin");
        T.Je(IlustraceSkupin.Slug("Odtok a srážky") == "odtok-a-srazky" && IlustraceSkupin.Cesta("M4", "Stream power") == "res://nastroje/ilustrace/m4/stream-power.png", "cesta ilustrace: modul malými, skupina bez diakritiky s pomlčkami");
        var skm4 = vse["M4"].Skupiny[0];
        string pop = IlustraceSkupin.Popis(skm4);
        T.Je(pop.StartsWith($"{skm4.Editory.Count} ") && pop.Contains(skm4.Editory[0].Popisek.Split(' ')[0]) && pop.EndsWith("."), "popis skupiny: počet a názvy parametrů: " + pop);
        T.Je(vse.Values.SelectMany(k => k.Skupiny).All(sk => IlustraceSkupin.Popis(sk).Length > 10) && vse.Values.SelectMany(k => k.Skupiny.Select(sk => k.Modul + "/" + IlustraceSkupin.Slug(sk.Nazev))).Distinct().Count() == vse.Values.Sum(k => k.Skupiny.Count), "všech 35 skupin má popis a jednoznačnou cestu ilustrace");

        T.Sekce("Gen-UI 8: texty modulů a názvy vrstev");
        T.Je(g.Moduly.Seznam().All(m => PopisModulu.Moduly.Contains(m.Id)) && g.Moduly.Seznam().All(m => PopisModulu.Pro(m.Id).Popis.Length > 20), "každý z 11 modulů má popis, nadpis náhledu a řezu");
        T.Je(Enum.GetValues<Willage.Gen.Api.Dto.VrstvaNahleduDto>().All(v => PopisModulu.Vrstva(v) != v.ToString() || v.ToString().Length > 0) && PopisModulu.Vrstva(Willage.Gen.Api.Dto.VrstvaNahleduDto.MaterialPovrchu) == "Typy hornin", "české názvy vrstev");
        T.Je(PopisModulu.Ikona("M6d") == "res://nastroje/ilustrace/ikony/m6d.png", "cesta ikony modulu");

        T.Sekce("Gen-UI 8: řádky šablony (rozsah, dvojice, štítky)");
        var dv = vse.Values.SelectMany(k => k.Skupiny).Select(sk => (sk, DvojiceParametru.Najdi(sk.Editory))).Where(x => x.Item2.Count > 0).ToList();
        T.Je(dv.Count >= 3 && dv.All(x => x.Item2.All(d => x.sk.Editory[d.min].Parametr.Id.Contains("Min") && x.sk.Editory[d.max].Parametr.Id == x.sk.Editory[d.min].Parametr.Id.Replace("Min", "Max"))), $"dvojice min/max: {dv.Sum(x => x.Item2.Count)} řádků Rozsah ve schématu");
        T.Je(vse.Values.SelectMany(k => k.Skupiny).Any(sk => sk.Editory.Any(e => e.Parametr.Id == "ParametrySveta.SopkaVyskaMinM") && DvojiceParametru.Najdi(sk.Editory).Any(d => sk.Editory[d.max].Parametr.Id == "ParametrySveta.SopkaVyskaMaxM")), "SopkaVyskaMinM/MaxM tvoří rozsah");
        T.Je(DvojiceParametru.JeDvojiceCisel("[14,14]", out var px, out var py) && px == 14 && py == 14 && !DvojiceParametru.JeDvojiceCisel("[1,2,3]", out _, out _) && !DvojiceParametru.JeDvojiceCisel("[\"a\",1]", out _, out _) && !DvojiceParametru.JeDvojiceCisel("nesmysl", out _, out _), "pole [X, Y]");
        T.Je(DvojiceParametru.DvojiceNaJson(14, 0.5) == "[14,0.5]" && FormatyUi.Cislo(4096) == "4 096" && FormatyUi.Cislo(63.8, 1) == "63,8", "formáty: " + DvojiceParametru.DvojiceNaJson(14, 0.5));
        T.Je(PopisModulu.Stitek("Spocitano") == ("SPOČÍTÁNO", "OdznakZeleny") && PopisModulu.Stitek("ZPameti").Varianta == "OdznakZeleny" && PopisModulu.Stitek("Bezi").Varianta == "OdznakZluty"
            && PopisModulu.Stitek("Chyba").Varianta == "OdznakCerveny" && PopisModulu.Stitek("Zastupny") == ("NEAKTIVNÍ", "OdznakSedy"), "stavové štítky podle katalogu");
        T.Sekce("Gen-UI 9: legenda a souhrn náhledu z reálných hodnot");
        var syn = new Willage.Gen.Api.Dto.NahledMapyDto("M5", Willage.Gen.Api.Dto.VrstvaNahleduDto.BiomKlimatu, false, 0, 0, 32, 3, 2, new float[] { 0, 0, 4, 4, 4, 6 }, "t", new Dictionary<string, double> { ["min"] = 0, ["max"] = 6, ["t_prumer"] = 12.34, ["oaz"] = 3 }, 5);
        var lg = Willage.Gen.Api.Vizual.LegendaNahledu.Polozky(syn, g.Nahledy.Materialy());
        T.Je(lg.Count == 3 && lg[0].Text == "moře" && Math.Abs(lg[0].Podil!.Value - 1.0 / 3) < 1e-9 && lg[1].Text == "mírný les" && Math.Abs(lg[1].Podil!.Value - 0.5) < 1e-9 && lg[2].Text == "poušť"
            && (lg[0].R, lg[0].G, lg[0].B) == Willage.Gen.Api.Vizual.BarvyNahledu.PaletaBiomuKlimatu[0], "legenda biomů: jen přítomné třídy, podíl z hodnot, barva z palety: " + string.Join(", ", lg.Select(x => x.Text + " " + x.Podil)));
        var sh = Willage.Gen.Api.Vizual.SouhrnNahledu.Radky(syn);
        T.Je(sh.Any(x => x.Popisek == "Počet oáz" && x.Hodnota == "3") && sh.Any(x => x.Popisek == "Teplota průměr" && x.Hodnota == "12,3 °C") && sh.Any(x => x.Popisek == "Velikost náhledu" && x.Hodnota == "96 × 64 m") && !sh.Any(x => x.Popisek.Contains("sopek")), "souhrn: jen klíče, které náhled spočítal: " + string.Join("; ", sh.Select(x => x.Popisek + "=" + x.Hodnota)));
        T.Je(IlustraceSkupin.IkonaZastupna("Rozměry planety").EndsWith("rozmery.png") && IlustraceSkupin.IkonaZastupna("Šum").EndsWith("skupina.png") && IlustraceSkupin.Ikona("M1", "Tvar planety") == "res://nastroje/ilustrace/m1/tvar-planety-ikona.png", "ikony hlaviček skupin: " + IlustraceSkupin.Ikona("M1", "Tvar planety"));
        TestyVyrezy.Spust(vse);
        TestyPopisy.Spust(vse);
    }
}
