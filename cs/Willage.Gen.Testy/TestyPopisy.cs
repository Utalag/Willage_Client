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
        T.Je(kp > 0 && np > 0 && tab.Pocet("parametr", null, Dalsi) == kp + np && tab.Pocet("parametr", "schvaleno", Dalsi) == 0, $"M1–M6 jsou návrh: {np} parametrů návrh z kódu, {kp} parametrů a {kg} skupin „k ověření“ (Jan schválí po blocích)");
        T.Je(new InfoParametru("A.VseKrok06", "n", "p", "k-overeni", new List<VolbaPopis>()).Podpis == "vsekrok06 · k ověření" && tab.Parametr("Neexistuje") is null, "štítek neschváleného popisu a chybějící parametr");
        foreach (var (spatne, proc) in new[] { ("a;b\nx", "špatná hlavička"), (string.Join(';', TabulkaPopisu.Sloupce) + "\nparametr;M0;x", "krátký řádek"), (string.Join(';', TabulkaPopisu.Sloupce) + "\nzvire;;;;;;;navrh;", "neznámý typ"), (string.Join(';', TabulkaPopisu.Sloupce) + "\nparametr;;;;;;;hotovo;", "neznámý stav") })
        { try { TabulkaPopisu.Parsuj(spatne); T.Je(false, "chyba: " + proc); } catch (FormatException) { T.Je(true, "chybný vstup je chyba: " + proc); } }

        T.Sekce("Gen-UI 10: scény bloků (sloupec scena) a referenční torus");
        string ilu = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(csv))!, "ilustrace", "ilustrace-skupin.csv"), proj = Path.GetDirectoryName(Path.GetDirectoryName(csv))!;
        var zaz = KatalogIlustraci.Parsuj(File.ReadAllText(ilu)); proj = Path.GetDirectoryName(proj)!;
        var sc = zaz.Where(z => z.Scena != "").ToList();
        T.Je(sc.Count == 3 && sc.All(z => z.Modul == "M0" && File.Exists(Path.Combine(proj, z.Scena.Replace("res://", "")))) && sc.Select(z => z.Skupina).Order().SequenceEqual(new[] { "Planeta", "Přepínače", "Rozměry" }.Order()), "vlastní scénu mají zatím jen 3 bloky M0 a soubory .tscn existují");
        T.Je(zaz.First(z => z.Skupina == "Rozměry").Rezerva == "rozmery" && !zaz.First(z => z.Skupina == "Rozměry").JeZive, "starý živý recept Rozměrů je v rezervě, blok má vlastní scénu");

        T.Je(TorusSchema.Bloku(31360, 128) == 245 && TorusSchema.Bloku(15616, 128) == 122 && TorusSchema.Bloku(127, 128) == 0 && TorusSchema.Bloku(100, 0) == 0, "počet bloků: 31 360 / 128 = 245, 15 616 / 128 = 122, neceločíselný zbytek se nepočítá");
        T.Je(TorusSchema.KrokCar(30) == 1 && TorusSchema.KrokCar(245) == 4 && TorusSchema.KrokCar(245) * TorusSchema.MaxCarMrizky >= 245, "mřížka se zhustí na nejvýš 64 čar na osu");
        var (R1, r1) = TorusSchema.Polomery(31360, 15616); var (R2, r2) = TorusSchema.Polomery(62720, 15616); var (R3, r3) = TorusSchema.Polomery(8192, 60000);
        T.Je(Math.Abs(R1 + r1 - 1) < 1e-9 && Math.Abs(r1 / R1 - 15616.0 / 31360) < 1e-9 && r2 / R2 < r1 / R1 && Math.Abs(r3 / R3 - 0.85) < 1e-9, "torus: R : r = X : Y, delší X ho zeštíhlí, trubice se nikdy nezlomí do sebe (r ≤ 0,85 R)");
        var p1 = TorusSchema.Povrch(31360, 15616); var p2 = TorusSchema.Povrch(62720, 15616);
        T.Je(p1.Count > 200 && p1.All(q => q.A.Predni || q.B.Predni || q.C.Predni || q.D.Predni) && p1.Zip(p1.Skip(1)).All(d => d.First.Hloubka <= d.Second.Hloubka) && p1.All(q => q.Stin is >= 0 and <= 1), $"povrch: {p1.Count} předních políček seřazených zezadu dopředu");
        double Sirka(List<PolickoTorusu> p) => p.Max(q => Math.Max(Math.Max(q.A.Sx, q.B.Sx), Math.Max(q.C.Sx, q.D.Sx))) - p.Min(q => Math.Min(Math.Min(q.A.Sx, q.B.Sx), Math.Min(q.C.Sx, q.D.Sx)));
        double Vyska(List<PolickoTorusu> p) => p.Max(q => Math.Max(Math.Max(q.A.Sy, q.B.Sy), Math.Max(q.C.Sy, q.D.Sy))) - p.Min(q => Math.Min(Math.Min(q.A.Sy, q.B.Sy), Math.Min(q.C.Sy, q.D.Sy)));
        T.Je(Math.Abs(Sirka(p1) - 2) < 0.05 && Vyska(p2) < Vyska(p1) && Vyska(TorusSchema.Povrch(31360, 40000)) > Vyska(p1), $"natažení: šířka obrazu je pevná (2), výška klesá s delším X ({Vyska(p1):0.00} → {Vyska(p2):0.00}) a roste s vyšším Y");
        var m = TorusSchema.Mrizka(31360, 15616, 128); var m2 = TorusSchema.Mrizka(31360, 15616, 512);
        T.Je(m.Count(u => u.Osa == 0) > 0 && m.Count(u => u.Osa == 1) > 0 && m.Count > m2.Count && TorusSchema.Mrizka(31360, 15616, 128, 1, 1).Count > m.Count, $"mřížka bloků: {m.Count} úseků po 128 m, méně po 512 m, hustší bez zhuštění");
        var (su, sv) = TorusSchema.PodilSveta(31360, 15616, 4096);
        T.Je(Math.Abs(su - 4096 / 31360.0) < 1e-9 && Math.Abs(sv - 4096 / 15616.0) < 1e-9 && TorusSchema.PodilSveta(1000, 1000, 5000) == (1, 1), "počítaný svět: podíl obvodu a ořez na celý obvod");
        T.Je(TorusSchema.Oblast(31360, 15616, 0, 1, 0, 1, 8, 8, false).Count == 64 && TorusSchema.Oblast(31360, 15616, 0, 1, 0, 1, 8, 8).Count < 64 && TorusSchema.Oblast(31360, 15616, 0.5, 0.2, 0, 1, 4, 4, false).Count == 16, "oblast povrchu: zadní strana se vynechá, obrácené meze se ošetří");
        var s = TorusSchema.Souhrn(31360, 15616, 128, 128, 4096, 3, 5);
        T.Je(s.Length == 5 && s[0].Contains("245 × 122 bloků po 128 m") && s[1].Contains("4 × 2") && s[2].Contains("128 m (100 %") && s[3].Contains("32 × 32") && s[4].Contains("[3, 5]"), "souhrn pod torusem: počet bloků, hustota mřížky, výška sloupce, svět, start");
        T.Je(TorusSchema.Souhrn(8192, 8192, 128, 256, 4096, 0, 0)[1].Contains("každá hranice") && TorusSchema.Souhrn(8192, 8192, 128, 256, 4096, 0, 0)[2].Contains("200 %"), "souhrn: řídká mřížka a vyšší sloupec");
    }
}
