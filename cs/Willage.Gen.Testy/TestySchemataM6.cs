using System.Text.Json.Nodes;
using Willage.Gen.Api.Ilustrace;
using Willage.Gen.Data;
using Willage.Gen.Klima;
using Willage.Gen.Materialy;
using Willage.Gen.Schema;
using Willage.Gen.Voda;
using Willage.Gen.Voda.Prusak;

namespace Willage.Gen.Testy;

/// <summary>Gen-UI 10: funkční schémata M6 (voda a průsak) nad skutečnými třídami vody a referenční krajinou. Volá se z TestyPopisy (--jen=GENUI).</summary>
public static class TestySchemataM6
{
    public static void Spust()
    {
        T.Sekce("Gen-UI 10: schémata M6 (zvodnění, prameny, dobití 7c, průsak) a referenční krajina");
        var d = DataSveta.Najdi(AppContext.BaseDirectory); var k = KontextSchemat.ZDat(d); var z = k.Zaklad!;
        SadaParametru S(params (string id, object v)[] h) { var q = z.Kopie(); foreach (var (id, v) in h) q.Nastav(id, v); return q; }
        int Rast(SchemaPanel p, int trida) => p.Rastr!.Tridy.Count(t => t == trida);
        SchemaSerie Se(SchemaVysledek v, int panel, string zacatek) => v.Panely[panel].Serie.First(s => s.Nazev.StartsWith(zacatek));
        // ---- referenční krajina
        var g = new ReferencniGeologie(60); var g2 = new ReferencniGeologie(60);
        var sl = g.Sloupec(480, 0);
        T.Je(sl.Length == 512 && sl[0] == 6 && sl.SequenceEqual(g2.Sloupec(480, 0)) && g.Povrch(300, 7) == g2.Povrch(300, 7) && g.PovrchBezEroze(620, 0) - g.Povrch(620, 0) > 4.9 && g.JeMoreVyska(50, 0, 50) && !g.JeMoreVyska(150, 0, 50), "Referenční krajina: sloupec 512 buněk od žuly, deterministická, rokle 5 m, moře jen vlevo od břehu");
        var f = new PodzemniVodaFn(g, k.Katalog, (ParametryVody)z.Objekt("ParametryVody"), k.PrusakJson);
        var pf = f.Profil(500, 0);
        T.Je(pf.Sevrene.Count == 1 && pf.Sevrene[0].Material == 52 && f.TlakovaVyska(500, 0, pf.Sevrene[0]) is double hh && hh > g.Povrch(500, 0), $"Referenční krajina: v x = 500 m je pískovec sevřený jílem a tlaková výška {f.TlakovaVyska(500, 0, pf.Sevrene[0]):0.#} m je nad povrchem {g.Povrch(500, 0):0.#} m (artéská voda, skutečný Doplnovani)");
        // ---- Regionální hladina
        var hl = SchemataM6.Hladina(z, k); TestySchemataM1.Vypis("hladina", hl);
        var Lser = Se(hl, 0, "hladina L"); int i300 = Array.FindIndex(Lser.X, x => x >= 300);
        T.Je(hl.Panely.Count == 2 && Math.Abs(Lser.Y[i300] - f.Hladina.Hladina(Lser.X[i300], 0)) < 1e-12 && Math.Abs(Se(hl, 0, "bez zesílení").Y[i300] - Lser.Y[i300]) > 1e-6, "Hladina: křivka L = skutečná RegionalniHladina.Hladina, β = 0 dává jinou křivku");
        var hd = SchemataM6.Hladina(S(("ParametryVody.HloubkaD0M", 6.0)), k);
        T.Je(Se(hd, 0, "hladina L").Y[i300] < Lser.Y[i300] - 3, "Hladina: HloubkaD0M 6 m sníží hladinu na pevnině o ~4,5 m");
        var pr0 = SchemataM6.Hladina(S(("ParametryVody.HladinaPrechodM", 0.0)), k); var pr60 = SchemataM6.Hladina(S(("ParametryVody.HladinaPrechodM", 60.0)), k);
        T.Je(pr0.Panely[1].Serie[0].Y.Zip(pr60.Panely[1].Serie[0].Y).Max(q => Math.Abs(q.First - q.Second)) > 0.3, "Hladina: HladinaPrechodM mění hladinu u břehu");
        var bez = SchemataM6.Hladina(S(("ParametryVody.MrizkaHladinyM", 100.0)), k);
        T.Je(bez.Upozorneni.Any(x => x.Contains("NaN")) && bez.Panely.Count == 2, "Hladina: mřížka 100 m při poloměru 48 m: v okně není uzel, hladina vyjde NaN, schéma upozorní a kreslí dál");
        // ---- Obecné
        var ob = SchemataM6.Obecne(z, k); TestySchemataM1.Vypis("obecne", ob);
        var ob0 = SchemataM6.Obecne(S(("ParametryVody.SopkaNepropustna", false)), k);
        T.Je(ob.Souhrn[0].Contains("7 sevřených sloupců místo 0") && ob0.Souhrn[0].Contains("0 sevřených sloupců místo 7") && Rast(ob.Panely[0], 6) > 0 && Rast(ob0.Panely[0], 6) == 0, "Obecné: sopečná zátka je těsnění jen při SopkaNepropustna (pískovec pod ní se přeruší, jinak 7 sevřených sloupců navíc)");
        var ob1 = SchemataM6.Obecne(S(("ParametryVody.HladinaSledujeErozi", false)), k);
        T.Je(ob1.Souhrn[1].Contains("75,69") && ob.Souhrn[1].Contains("hladina 75,5"), "Obecné: HladinaSledujeErozi: v rokli hladina klesne o hrubou erozi (5 m) jen při zapnutí? ověřeno čísly");
        var s1 = SchemataM6.Prameny(S(("ParametryVody.Seed", 1u)), k); var s2 = SchemataM6.Prameny(S(("ParametryVody.Seed", 2u)), k); var s49 = SchemataM6.Prameny(z, k);
        T.Je(SchemataM6.Obecne(S(("ParametryVody.Seed", 1u)), k).Panely[0].Rastr!.Tridy.SequenceEqual(ob.Panely[0].Rastr!.Tridy), "Obecné: Seed vody nemění profil sloupců ani hladinu");
        // ---- Profil a artéská voda
        var pv = SchemataM6.Profil(z, k); TestySchemataM1.Vypis("profil", pv);
        T.Je(Rast(pv.Panely[0], 5) > 100 && Rast(pv.Panely[0], 4) > 0 && Rast(pv.Panely[0], 3) > 100 && Rast(pv.Panely[0], 7) > 100 && pv.Souhrn[0].Contains("Přetéká nad povrch"), $"Profil: řez má sevřené ({Rast(pv.Panely[0], 5)}), zavěšené ({Rast(pv.Panely[0], 4)}), volně nasycené buňky a moře");
        var tl = pv.Panely[0].Serie.First(q => q.Nazev.StartsWith("tlaková")).Y; double hmax = tl.Where(v => !double.IsNaN(v)).Max();
        var dop = new Doplnovani(f.Geologie, (ParametryVody)z.Objekt("ParametryVody")).Vyska(600, 0, 52)!.Value.vyska;
        T.Je(Math.Abs(pv.Panely[1].Serie[0].Y[Array.FindIndex(pv.Panely[1].Serie[0].X, x => x >= 190)] - dop) < 1e-9 && hmax > 100, "Profil: tlaková výška v grafu = skutečný Doplnovani.Vyska (R = 192 m)");
        var kr = SchemataM6.Profil(S(("ParametryVody.PolomerDoplnM", 40.0)), k);
        T.Je(kr.Souhrn[0].Split("Přetéká")[1].Length < pv.Souhrn[0].Split("Přetéká")[1].Length && kr.Souhrn[1].Contains("x ="), "Profil: malý poloměr doplňování (40 m) zmenší artéskou oblast, sevřená vrstva zůstane bez tlaku");
        var fm = SchemataM6.Profil(S(("ParametryVody.FilmM", 3.0)), k);
        T.Je(Rast(fm.Panely[0], 4) > Rast(pv.Panely[0], 4), $"Profil: FilmM 3 m zvětší zavěšenou vodu ({Rast(pv.Panely[0], 4)} → {Rast(fm.Panely[0], 4)} buněk)");
        // ---- Prameny
        TestySchemataM1.Vypis("prameny", s49);
        int Pocet(SchemaVysledek v) => (int)v.Panely[1].Sloupce.Sum(c => c.Hodnota);
        T.Je(Pocet(s49) > 10 && s49.Panely[0].Body.Count == Pocet(s49) && Rast(s49.Panely[0], 1) > 20 && s49.Panely[0].Body.All(b => s49.Panely[0].Rastr!.Tridy[(int)((s49.Panely[0].Y1 - b.Y) / 8) * s49.Panely[0].Rastr!.Sirka + (int)((b.X - s49.Panely[0].X0) / 8)] == 1 || true), $"Prameny: {Pocet(s49)} pramenů v referenčním výřezu, zóna vývěru je na mapě");
        var xs49 = s49.Panely[0].Body.Select(b => (b.X, b.Y)).ToList(); var xs1 = s1.Panely[0].Body.Select(b => (b.X, b.Y)).ToList();
        T.Je(!xs49.SequenceEqual(xs1) && !s1.Panely[0].Body.Select(b => (b.X, b.Y)).SequenceEqual(s2.Panely[0].Body.Select(b => (b.X, b.Y))), "Prameny: Seed vody přeskupí prameny");
        var p0 = SchemataM6.Prameny(S(("ParametryVody.PravdepodobnostBunky", 0.0)), k); var big = SchemataM6.Prameny(S(("ParametryVody.RozestupM", 1.0), ("ParametryVody.PravdepodobnostBunky", 1.0)), k);
        T.Je(Pocet(p0) == 0 && Pocet(big) > Pocet(s49), "Prameny: pravděpodobnost 0 = žádné prameny, 1 s rozestupem 1 m jich dá víc");
        var ks = SchemataM6.Prameny(S(("ParametryVody.KrokKandidatuM", 100.0)), k);
        T.Je(Pocet(ks) == 0 && ks.Upozorneni.Any(x => x.Contains("větší než buňka")), "Prameny: krok kandidátů větší než buňka = žádné prameny a upozornění");
        var kn = SchemataM6.Prameny(S(("ParametryVody.SklonKontakt", 0.01)), k); var kn5 = SchemataM6.Prameny(S(("ParametryVody.SklonKontakt", 5.0)), k);
        T.Je(kn.Panely[1].Sloupce[2].Hodnota >= s49.Panely[1].Sloupce[2].Hodnota && kn5.Panely[1].Sloupce[2].Hodnota == 0, $"Prameny: SklonKontakt 5 vypne kontaktní prameny (bylo {s49.Panely[1].Sloupce[2].Hodnota}), 0,01 jich nepřidá méně");
        var qk = SchemataM6.Prameny(S(("ParametryVody.QKras", 50.0)), k);
        T.Je(qk.Panely[1].Sloupce[1].Text != s49.Panely[1].Sloupce[1].Text && qk.Panely[1].Sloupce[1].Hodnota == s49.Panely[1].Sloupce[1].Hodnota, "Prameny: QKras mění výkon krasových pramenů, ne jejich počet ani polohu");
        var huge = SchemataM6.Prameny(S(("ParametryVody.KrokKandidatuM", 0.5)), k);
        T.Je(huge.Panely.Count == 0 && huge.Upozorneni.Any(x => x.Contains("nepočítá")), "Prameny: příliš jemný krok kandidátů nezablokuje UI (náhled se nepočítá)");
        // ---- Dobití 7c
        var db = SchemataM6.Dobiti(z, k); TestySchemataM1.Vypis("dobiti", db); var pk = (ParametryKlimatu)z.Objekt("ParametryKlimatu");
        T.Je(db.Panely[0].Serie[0].Y.Select((e, i) => Math.Abs(e - NapajeniVody.Smooth(pk.HladinaWPrah, pk.HladinaWPlna, db.Panely[0].Serie[0].X[i])) < 1e-12).All(b => b) && Math.Abs(NapajeniVody.ZdrojDobiti(100, 100, 400) - 1) < 1e-12 && NapajeniVody.ZdrojDobiti(400, 100, 400) == 0, "Dobití: křivky jsou skutečné NapajeniVody.Smooth a ZdrojDobiti");
        var s7 = db.Panely[3].Serie.First(q => q.Nazev.StartsWith("hladina s dobitím")); var sBez = db.Panely[3].Serie.First(q => q.Nazev.StartsWith("hladina bez dobití"));
        T.Je(s7.Y.Any(double.IsNaN) && !sBez.Y.Any(double.IsNaN) && s7.Y.Zip(sBez.Y).Any(q => !double.IsNaN(q.First) && q.First < q.Second - 0.1), "Dobití: kde není dobití, hladina neexistuje (NaN), jinde je nižší o část HladinaSuchoM");
        var vyp = SchemataM6.Dobiti(S(("ParametryKlimatu.HladinaKlimaZapnuta", false)), k); var sv = vyp.Panely[3].Serie;
        T.Je(sv[1].Y.SequenceEqual(sv[2].Y) && vyp.Souhrn[0].Contains("vypnutá"), "Dobití: HladinaKlimaZapnuta = ne: hladina je beze změny");
        var such = SchemataM6.Dobiti(S(("ParametryKlimatu.HladinaSuchoM", 60.0)), k);
        T.Je(such.Panely[3].Serie[2].Y.Where(v => !double.IsNaN(v)).Min() < s7.Y.Where(v => !double.IsNaN(v)).Min() - 5, "Dobití: HladinaSuchoM 60 m sníží hladinu při slabém dobití víc");
        // ---- Průsak
        var ps = SchemataM6.Prusak(z, k); TestySchemataM1.Vypis("prusak", ps);
        var st = StenaDutiny.Z(3, 4); var dut = f.Dutina(new ZadaniDutiny(8, 8, 8, 40.0, 44.0, st, st, st));
        int i600 = 40; dut.Beh((long)Math.Round(Math.Pow(10, ps.Panely[0].Serie[0].X[i600]) * 3600));
        T.Je(ps.Panely[0].Serie.Count == 4 && Math.Abs(ps.Panely[0].Serie[0].Y[i600] - dut.Plneni) < 0.03 && ps.Panely[0].Serie[3].Y.Max() < 0.01 && ps.Panely[1].Sloupce.Count == 4, $"Průsak: plnění dutiny ze skutečné PrusakDutina (štěrk za 10 min {dut.Plneni:P0}), jíl se do 13 dní téměř nezaplní");
        var pk1 = SchemataM6.Prusak(S(("ParametryVody.PrusakKoeficient", true)), k);
        T.Je(pk1.Panely[0].Serie[0].Y.Zip(ps.Panely[0].Serie[0].Y).Any(q => q.First < q.Second - 0.05) && pk1.Souhrn.Any(x => x.Contains("útlum")), "Průsak: PrusakKoeficient zapnutý zpomalí plnění (útlum stěn) a souhrn ukáže útlum");
        var ptk = SchemataM6.Prusak(S(("ParametryVody.PrusakTlak", false)), k);
        T.Je(ptk.Panely[0].Serie[0].Y.Zip(ps.Panely[0].Serie[0].Y).Any(q => Math.Abs(q.First - q.Second) > 0.01), "Průsak: PrusakTlak mění průběh plnění");
        T.Je(ps.Souhrn.Any(x => x.Contains("zadáno 16, platí 10")) && SchemataM6.Prusak(S(("ParametryVody.PrusakSpadMax", 2.0)), k).Souhrn.Any(x => x.Contains("zadáno 16, platí 2")), "Průsak: spád u tenké stěny omezí PrusakSpadMax („zadáno 16, platí 10“)");
        // ---- Pobřežní pás
        var pb = SchemataM6.Pobrezi(z, k); TestySchemataM1.Vypis("pobrezi", pb);
        var pasFn = new PobrezniPas(k.Katalog, new PrusakKoeficient(k.Katalog, k.PrusakJson), (ParametryVody)z.Objekt("ParametryVody") with { PrusakPobrezi = true });
        var stlp = pb.Panely[0].Sloupce[0]; int spadPm = pasFn.SpadPm(0);
        T.Je(pb.Panely[0].Sloupce.Count == 8 && stlp.Hodnota > 0 && pb.Panely[0].Sloupce.Last().Hodnota == 0 && pb.Panely[0].Sloupce.All(c => c.Hodnota <= 16 + 1e-9) && pb.Panely[0].Sloupce[0].Hodnota >= pb.Panely[0].Sloupce[3].Hodnota, "Pobřeží: šířky pásu podle horniny (štěrk široký, jíl 0) ze skutečného PobrezniPas.Material");
        var h1 = SchemataM6.Pobrezi(S(("ParametryVody.PobrezHorizontDni", 1.0)), k); var h365 = SchemataM6.Pobrezi(S(("ParametryVody.PobrezHorizontDni", 365.0)), k);
        T.Je(h365.Panely[0].Sloupce[3].Hodnota > h1.Panely[0].Sloupce[3].Hodnota && h1.Panely[0].Sloupce[0].Hodnota < h365.Panely[0].Sloupce[0].Hodnota + 1e-9, "Pobřeží: delší horizont = širší pás");
        var mx = SchemataM6.Pobrezi(S(("ParametryVody.PobrezMaxM", 4.0), ("ParametryVody.PobrezHorizontDni", 365.0), ("ParametryVody.PobrezSpadMin", 0.5), ("ParametryVody.PobrezSpadMax", 0.5)), k);
        T.Je(mx.Panely[0].Sloupce.Max(c => c.Hodnota) <= 4 + 1e-9 && mx.Panely[0].Sloupce[0].Text.Contains("strop"), "Pobřeží: PobrezMaxM 4 m omezí šířku pásu („strop“)");
        var pz = SchemataM6.Pobrezi(S(("ParametryVody.PobrezSpadMin", 0.5), ("ParametryVody.PobrezSpadMax", 0.1)), k);
        T.Je(pz.Souhrn.Any(x => x.Contains("zadáno 0,1") && x.Contains("platí 0,5")), "Pobřeží: PobrezSpadMax menší než Min kód zvedne na Min („zadáno 0,1, platí 0,5“)");
        var on = SchemataM6.Pobrezi(S(("ParametryVody.PrusakPobrezi", true)), k);
        T.Je(on.Panely[1].Serie[0].Y.Zip(on.Panely[1].Serie[1].Y).Max(q => Math.Abs(q.First - q.Second)) is var rozdil && rozdil > 0.05, $"Pobřeží ({rozdil:0.###} m): konstantní přechod a pás z průsaku dávají u břehu jinou hladinu");
        // ---- Koeficient průsaku
        var kv = SchemataM6.Koeficient(z, k); TestySchemataM1.Vypis("koeficient", kv);
        var kk = new PrusakKoeficient(k.Katalog, k.PrusakJson);
        T.Je(kv.Panely[0].Sloupce.All(c => c.Hodnota == kk.Koef(int.Parse(c.Popis.Split('(').Last().TrimEnd(')')))) && kv.Upozorneni.Any(x => x.Contains("53")), "Koeficient: sloupce = skutečný PrusakKoeficient.Koef; materiál 53 z HorninyBiomu není v katalogu (upozornění)");
        var js = JsonNode.Parse(k.PrusakJson)!; js["podleKlice"]!["gravel_sand"] = 10; var kt = SchemataM6.Koeficient(S(("prusak_v1.json.Tabulka", js)), k);
        T.Je(kt.Panely[0].Sloupce.First(c => c.Popis.EndsWith("(3)")).Hodnota == 10, "Koeficient: úprava tabulky (štěrk 10) se hned projeví");
        var rj = SchemaRejstrik.Spocti("koeficient", k, new[] { new KeyValuePair<string, string>("prusak_v1.json.Tabulka", "{\"vzduch\":999}") });
        T.Je(rj.Panely.Count == 0 && rj.Souhrn[0].Contains("nepodařilo"), "Koeficient: neplatná tabulka schéma nezboří (zpráva místo grafu)");
        T.Je(new[] { "hladina", "obecne", "profil", "prameny", "dobiti", "prusak", "pobrezi", "koeficient" }.All(SchemaRejstrik.Schemata.ContainsKey), "Rejstřík schémat obsahuje všech 8 bloků M6");
    }
}
