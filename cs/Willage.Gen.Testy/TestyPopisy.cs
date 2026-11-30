using Willage.Gen.Api.Ilustrace;
using Willage.Gen.Api.Konfigurator;

namespace Willage.Gen.Testy;

/// <summary>Gen-UI 10: tabulka popisů v datech (popisy.csv), sloupec scena a geometrie referenčního torusu. Volá se z TestyGenUi (--jen=GENUI).</summary>
public static class TestyPopisy
{
    public static void Spust(IReadOnlyDictionary<string, PopisKonfiguratoru> vse)
    {
        T.Sekce("Gen-UI 10: popisy skupin a parametrů v datech (popisy.csv)");
        string dir = AppContext.BaseDirectory, csv = "";
        while (dir != null && !File.Exists(csv = Path.Combine(dir, "godot-prototyp", "nastroje", "popisy", "popisy.csv"))) dir = Path.GetDirectoryName(dir)!;
        var tab = TabulkaPopisu.Parsuj(File.ReadAllText(csv));
        var skupiny = vse.Values.SelectMany(k => k.Skupiny.Select(s => (k.Modul, s))).ToList();
        var parametry = skupiny.SelectMany(x => x.s.Editory.Select(e => (x.Modul, x.s.Nazev, e))).ToList();
        T.Je(skupiny.Count == 35 && skupiny.All(x => tab.Skupina(x.Modul, x.s.Nazev) is { Popis.Length: > 20, Nazev.Length: > 0 }), "každá z 35 skupin má v tabulce popis (alespoň věta)");
        var chybi = parametry.Where(x => tab.Parametr(x.e.Parametr.Id) is not { Nazev.Length: > 0, Popis.Length: > 10 }).Select(x => x.e.Parametr.Id).ToList();
        T.Je(parametry.Count == 202 && chybi.Count == 0, $"každý z {parametry.Count} parametrů má název a popis" + (chybi.Count > 0 ? ": chybí " + string.Join(", ", chybi.Take(8)) : ""));
        var idSchema = parametry.Select(x => x.e.Parametr.Id).ToHashSet();
        T.Je(tab.Radky.Where(r => r.Typ == "parametr").All(r => idSchema.Contains(r.Klic)) && tab.Radky.Where(r => r.Typ == "parametr").Select(r => r.Klic).Distinct().Count() == 202, "v tabulce nejsou osiřelé ani duplicitní parametry");
        T.Je(tab.Radky.Where(r => r.Typ == "parametr").All(r => parametry.First(x => x.e.Parametr.Id == r.Klic) is var p && p.Modul == r.Modul && p.Nazev == r.Skupina), "parametr je v tabulce ve stejné skupině jako ve schématu");
        bool M0(string m) => m == "M0"; bool Dalsi(string m) => m != "M0";
        T.Je(tab.Pocet("parametr", "k-overeni", M0) == 0 && tab.Pocet("skupina", "k-overeni", M0) == 0, "M0 je hotové: nic není „k ověření“");
        var prep = new[] { "ParametrySveta.More", "ParametrySveta.Panve", "ParametrySveta.VseKrok06", "ParametrySveta.KlimaKrok07" }.Select(i => tab.Parametr(i)).ToList();
        T.Je(prep.All(p => p is { Stav: "schvaleno" }) && prep.Select(p => p!.Nazev).SequenceEqual(new[] { "Moře a sklon pevnin", "Velké pánve pro jezera", "Eroze planety: moře, pánve, řeky", "Klima a biomy" }), "čtyři přepínače M0 mají texty schválené Janem");
        T.Je(prep.Select(p => p!.InterniNazev).SequenceEqual(new[] { "more", "panve", "vsekrok06", "klimakrok07" }) && prep.All(p => p!.Podpis == p.InterniNazev), "interní název malými písmeny, u schváleného textu bez dalšího štítku");
        T.Je(tab.Parametr("ParametrySveta.VseKrok06")!.Popis.Contains("Vypnutý = holá geologie bez vody, M4 vypnutý") && tab.Parametr("ParametrySveta.KlimaKrok07")!.Popis.Contains("Tvar terénu po erozi nemění"), "popisy hlavních přepínačů nesou význam podle zadání");
        var klima = tab.Parametr("ParametrySveta.Klima")!; var volby = parametry.First(x => x.e.Parametr.Id == "ParametrySveta.Klima").e.Parametr.Volby!;
        T.Je(klima.Volby.Select(v => v.Hodnota).SequenceEqual(volby) && klima.Volby.All(v => v.Nazev != "" && v.Popis.Length > 15), $"volby typu planety ({string.Join(", ", volby)}) mají název a popis");
        int kp = tab.Pocet("parametr", "k-overeni", Dalsi), kg = tab.Pocet("skupina", "k-overeni", Dalsi), np = tab.Pocet("parametr", "navrh", Dalsi);
        var schv = tab.Radky.Where(r => r.Stav == "schvaleno" && r.Modul != "M0").ToList();
        T.Je(kp > 0 && np > 0 && tab.Pocet("parametr", null, Dalsi) == kp + np + 14 && schv.Count == 15 && schv.All(r => r.Modul == "M1" && r.Skupina == "Sopky") && schv.Count(r => r.Typ == "parametr") == 14, $"M1–M6: schválen jen blok Sopky (karta + 14 parametrů, Jan 29. 11. 23:39), ostatní návrh: {np} parametrů návrh z kódu, {kp} parametrů a {kg} skupin „k ověření“");
        TestySopkaRez.Spust();
        TestySchemataM1.Spust(); SchemaVypis.Spust(); TestySchemataM2.Spust(); TestySchemataM6.Spust(); TestySchemataM3.Spust(); TestySchemataM4.Spust();
        T.Je(new InfoParametru("A.VseKrok06", "n", "p", "k-overeni", new List<VolbaPopis>()).Podpis == "vsekrok06 · k ověření" && tab.Parametr("Neexistuje") is null, "štítek neschváleného popisu a chybějící parametr");
        foreach (var (spatne, proc) in new[] { ("a;b\nx", "špatná hlavička"), (string.Join(';', TabulkaPopisu.Sloupce) + "\nparametr;M0;x", "krátký řádek"), (string.Join(';', TabulkaPopisu.Sloupce) + "\nzvire;;;;;;;navrh;", "neznámý typ"), (string.Join(';', TabulkaPopisu.Sloupce) + "\nparametr;;;;;;;hotovo;", "neznámý stav") })
        { try { TabulkaPopisu.Parsuj(spatne); T.Je(false, "chyba: " + proc); } catch (FormatException) { T.Je(true, "chybný vstup je chyba: " + proc); } }

        T.Sekce("Gen-UI 10: scény bloků (sloupec scena) a rozvinutá plocha planety");
        string ilu = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(csv))!, "ilustrace", "ilustrace-skupin.csv"), proj = Path.GetDirectoryName(Path.GetDirectoryName(csv))!;
        var zaz = KatalogIlustraci.Parsuj(File.ReadAllText(ilu)); proj = Path.GetDirectoryName(proj)!;
        var sc = zaz.Where(z => z.Scena != "").ToList();
        T.Je(sc.Count >= 29 && sc.All(z => File.Exists(Path.Combine(proj, z.Scena.Replace("res://", "")))) && sc.Select(z => z.Modul + "/" + z.Skupina).Order().Intersect(new[] { "M0/Planeta", "M0/Přepínače", "M0/Rozměry", "M1/Sopky", "M1/Masiv E87", "M1/Biomy", "M1/Mapa hornin", "M1/Mapa klimatu", "M6/Dobití hladiny 7c", "M6/Obecné", "M6/Regionální hladina", "M6/Profil a artéská voda", "M6/Prameny", "M6/Průsak", "M6/Pobřežní pás", "M6/Koeficient průsaku", "M2/Kontinenty", "M2/Moře", "M2/Šev torusu", "M2/Ostrovy a start", "M2/Pánve", "M3/Vrstvy a mince E82", "M3/Útvary a šum hornin", "M3/Nitro sopky", "M4/Planeta a mřížka", "M4/Odtok a srážky", "M4/Stream power", "M4/Toky a vodníci", "M4/Koryto" }).Count() == 29, "vlastní scénu mají 3 bloky M0, 5 bloků M1 a všech 8 bloků M6, 5 bloků M2, 3 bloky M3, 5 bloků M4, soubory .tscn existují");
        T.Je(zaz.First(z => z.Skupina == "Rozměry").Rezerva == "rozmery" && !zaz.First(z => z.Skupina == "Rozměry").JeZive, "starý živý recept Rozměrů je v rezervě, blok má vlastní scénu");

        T.Je(PlochaSchema.Bloku(31360, 128) == 245 && PlochaSchema.Bloku(15616, 128) == 122 && PlochaSchema.Bloku(127, 128) == 0 && PlochaSchema.Bloku(100, 0) == 0, "počet bloků: 31 360 / 128 = 245, 15 616 / 128 = 122, neceločíselný zbytek se nepočítá");
        T.Je(PlochaSchema.KrokCar(30) == 1 && PlochaSchema.KrokCar(245) == 4 && PlochaSchema.KrokCar(245) * PlochaSchema.MaxCarMrizky >= 245, "mřížka se zhustí na nejvýš 64 čar na osu");
        var (px, py, pw, ph) = PlochaSchema.Vloz(31360, 15616, 280, 200); var (_, _, pw2, ph2) = PlochaSchema.Vloz(62720, 15616, 280, 200); var (_, _, pw3, ph3) = PlochaSchema.Vloz(12800, 25600, 280, 200);
        T.Je(Math.Abs(pw / ph - 31360.0 / 15616) < 1e-9 && Math.Abs(pw2 / ph2 - 62720.0 / 15616) < 1e-9 && Math.Abs(pw3 / ph3 - 0.5) < 1e-9 && pw <= 280 && ph <= 200 && ph3 <= 200 && Math.Abs(px + pw / 2 - 140) < 1e-9 && Math.Abs(py + ph / 2 - 100) < 1e-9, $"rozvinutá plocha je obdélník v poměru X : Y ({pw:0}×{ph:0} → {pw2:0}×{ph2:0} → {pw3:0}×{ph3:0}), vždy na středu plochy");
        var cx = PlochaSchema.Cary(31360, 128); var cy = PlochaSchema.Cary(15616, 128); var cx1 = PlochaSchema.Cary(31360, 128, 1);
        T.Je(cx.Count == 62 && cy.Count == 62 && cx[0] == 0 && Math.Abs(cx[^1] - 244 * 128.0 / 31360) < 1e-9 && cx.Zip(cx.Skip(1)).All(d => d.First < d.Second) && cx1.Count == 246 && PlochaSchema.Cary(31360, 1024).Count < cx.Count, $"mřížka bloků: {cx.Count} × {cy.Count} čar po 128 m (zhuštěno), bez zhuštění {cx1.Count}, méně po 1024 m");
        var (su, sv) = PlochaSchema.PodilSveta(31360, 15616, 4096);
        T.Je(Math.Abs(su - 4096 / 31360.0) < 1e-9 && Math.Abs(sv - 4096 / 15616.0) < 1e-9 && PlochaSchema.PodilSveta(1000, 1000, 5000) == (1, 1), "počítaný svět: podíl rozměru a ořez na celou plochu");
        var sb = PlochaSchema.StartBlok(31360, 15616, 128, 14, 14); var sb2 = PlochaSchema.StartBlok(31360, 15616, 128, 9999, 0);
        T.Je(Math.Abs(sb.X - 14 * 128 / 31360.0) < 1e-9 && Math.Abs(sb.W - 128 / 31360.0) < 1e-9 && sb2.X == 1 && sb2.W == 0, "začáteční blok: zlomek plochy, mimo plochu se ořízne");
        T.Je(PlochaSchema.ZnackyOkraju.Length == 3 && PlochaSchema.ZnackyOkraju.All(z => z is > 0 and < 1), "značky navazování okrajů: 3 na každé hraně, stejné polohy na protilehlých okrajích");
        var s = PlochaSchema.Souhrn(31360, 15616, 128, 128, 4096, 14, 14);
        T.Je(s.Length == 6 && s[0].Contains("245 × 122 bloků po 128 m") && s[1].Contains("4 × 2") && s[2].Contains("128 m (100 %") && s[3].Contains("32 × 32") && s[4].Contains("[14, 14]") && s[5].Contains("levý ↔ pravý") && s[5].Contains("horní ↔ dolní"), "souhrn pod plochou: počet bloků, hustota mřížky, výška sloupce, svět, start, navazování okrajů");
        T.Je(PlochaSchema.Souhrn(8192, 8192, 128, 256, 4096, 0, 0)[1].Contains("každá hranice") && PlochaSchema.Souhrn(8192, 8192, 128, 256, 4096, 0, 0)[2].Contains("200 %"), "souhrn: řídká mřížka a vyšší sloupec");
    }
}
