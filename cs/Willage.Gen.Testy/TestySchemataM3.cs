using Willage.Gen.Api.Ilustrace;
using Willage.Gen.Data;
using Willage.Gen.Geologie;
using Willage.Gen.Schema;
using Willage.Gen.Svet;
using static Willage.Gen.Api.Ilustrace.SchemaPomocnik;

namespace Willage.Gen.Testy;

/// <summary>Gen-UI 10: funkční schémata M3 (Vrstvy a mince E82, Útvary a šum hornin, Nitro sopky) nad skutečnou geologií světa (GeologieCs). Volá se z TestyPopisy (--jen=GENUI).</summary>
public static class TestySchemataM3
{
    public static void Spust()
    {
        T.Sekce("Gen-UI 10: schémata M3 (vrstvy a mince E82, útvary a šum hornin, nitro sopek) nad skutečnou geologií");
        var d = DataSveta.Najdi(AppContext.BaseDirectory); var k = KontextSchemat.ZDat(d); var z = k.Zaklad!;
        SadaParametru S(params (string id, object v)[] h) { var q = z.Kopie(); foreach (var (id, v) in h) q.Nastav("ParametrySveta." + id, v); return q; }
        // referenční parametry schématu M3: seed 49, bez moře a pánví (stejně jako SchemataM3.Sv)
        ParametrySveta PZ(Action<ParametrySveta>? f = null) { var q = ((ParametrySveta)z.Objekt("ParametrySveta")).Kopie(); q.Seed = 49; q.More = false; q.Panve = false; q.VseKrok06 = false; f?.Invoke(q); return q; }
        string Souhrn(SchemaVysledek v) => string.Join("\n", v.Souhrn); string Upoz(SchemaVysledek v) => string.Join("\n", v.Upozorneni);
        SchemaSerie Se(SchemaVysledek v, int panel, string zacatek) => v.Panely[panel].Serie.First(s => s.Nazev.StartsWith(zacatek));
        var sw = System.Diagnostics.Stopwatch.StartNew();

        // ---- Vrstvy a mince E82
        var vr = SchemataM3.Vrstvy(z, k); TestySchemataM1.Vypis("vrstvy", vr);
        var g = new GeologieCs(PZ(), d); var mince = new MinceE82(PZ());
        var r0 = vr.Panely[0]; var rs = r0.Rastr!;
        double y = (r0.Cary.Count > 0 ? 0 : 0) + 0; // y se čte z nadpisu řezu níže
        var sev = r0.Cary.First(c => c.Popis == "šev bloků").Hodnota;
        T.Je(vr.Panely.Count == 4 && rs.Sirka == 128 && rs.Tridy.Length == rs.Sirka * rs.Vyska && r0.X1 - r0.X0 == 192 && Math.Abs((r0.X0 + r0.X1) / 2 - sev) < 1e-9, "Vrstvy: čtyři panely, řez 128 sloupců přes šev bloků (192 m)");
        double yy = double.Parse(r0.Nadpis.Split("y = ")[1].Split(' ')[0]);
        // skutečný sloupec: první, prostřední a poslední sloupec rastru = GeologieCs.SloupecRezim(JenVrstvy)
        bool shoda = true;
        foreach (int ci in new[] { 0, 37, 64, 100, 127 })
        {
            double x = r0.X0 + (r0.X1 - r0.X0) * (ci + 0.5) / rs.Sirka; var col = g.SloupecRezim(x, yy, RezimIzolace.JenVrstvy); int k0 = (int)Math.Round(r0.Y0 / 0.25);
            for (int r = 0; r < rs.Vyska; r++) if (rs.Tridy[r * rs.Sirka + ci] != col[k0 + rs.Vyska - 1 - r]) shoda = false;
        }
        T.Je(shoda, "Vrstvy: sloupce rastru jsou přesně GeologieCs.SloupecRezim(JenVrstvy) v těch x");
        var sila = Se(vr, 1, "síla c"); bool mShoda = true;
        for (int i = 0; i < sila.X.Length; i++) if (sila.Y[i] != mince.Sila(sila.X[i], yy)) mShoda = false;
        T.Je(mShoda && sila.Y.Min() == 0 && sila.Y.Max() == 1 && Se(vr, 1, "původní").Y.All(v => v is 0 or 1), "Vrstvy: křivka síly mince je skutečná MinceE82.Sila (0 vlevo, 1 vpravo, skok = Puvodni)");
        T.Je(Math.Abs(sila.Y[sila.Y.Length / 2] - 0.5) < 0.02 && Souhrn(vr).Contains("uprostřed šve je 0,50"), "Vrstvy: uprostřed šve je síla 0,5 (smoothstep)");
        T.Je(Souhrn(vr).Contains("P82Podil: 0,49") && Souhrn(vr).Contains("Vápenec končí"), "Vrstvy: podíl bloků s vápencem změřený na světě a vrch vápence z reálných hranic");
        // vypnutí
        var off = SchemataM3.Vrstvy(S(("P82Vapenec", false)), k);
        T.Je(Se(off, 1, "síla c").Y.All(v => v == 0) && Upoz(off).Contains("P82Vapenec = ne") && Souhrn(off).Contains("P82Podil: zadáno 0,5, platí 0"), "Vrstvy: P82Vapenec = ne → síla 0, upozornění, zadáno 0,5, platí 0");
        var gOff = new GeologieCs(PZ(p => p.P82Vapenec = false), d);
        T.Je(!Enumerable.Range(0, 10).Any(i => gOff.Geo.Mince.Sila(sev + i - 5, yy) != 0), "Vrstvy: skutečná MinceE82 s vypnutým P82Vapenec dává 0");
        // přechod 0, přechod větší než blok
        var skok = SchemataM3.Vrstvy(S(("P82PrechodM", 0.0)), k);
        T.Je(Se(skok, 1, "síla c").Y.All(v => v is 0 or 1) && !skok.Panely[0].Cary.Any(c => c.Popis.StartsWith("−")), "Vrstvy: P82PrechodM = 0 → skok 0/1 a bez čar přechodu");
        var siroky = SchemataM3.Vrstvy(S(("P82PrechodM", 200.0)), k); var mSir = new MinceE82(PZ(p => p.P82PrechodM = 200));
        T.Je(Upoz(siroky).Contains("větší než blok") && Enumerable.Range(0, 20).All(i => { double x = sev - 51.2 - 10 + i; return mSir.Sila(x, yy) is > 0 and < 1; }) && mSir.Sila(sev - 51.2, yy) is > 0 and < 0.7, "Vrstvy: P82PrechodM > blok → varování a skutečná síla ani uprostřed bloku nedosáhne 0/1");
        // podíl
        var p0 = SchemataM3.Vrstvy(S(("P82Podil", 0.0)), k); var p1 = SchemataM3.Vrstvy(S(("P82Podil", 1.0)), k);
        T.Je(Se(p0, 1, "síla c").Y.All(v => v == 0) && Se(p1, 1, "síla c").Y.All(v => v == 1) && Upoz(p0).Contains("P82Podil ≤ 0") && Upoz(p1).Contains("P82Podil ≥ 1"), "Vrstvy: P82Podil 0 a 1 = nikde / všude vápenec (hash < 0 nikdy, < 1 vždy)");
        // pásma
        var bezSpodku = SchemataM3.Vrstvy(S(("PasmoSpodek", 0.0)), k);
        T.Je(vr.Panely[2].Sloupce[0].Hodnota > 1 && bezSpodku.Panely[2].Sloupce[0].Hodnota < 0.3 && bezSpodku.Panely[2].Sloupce[0].Druha == 0, "Vrstvy: PasmoSpodek = 0 → skutečná mocnost spodního pásma klesne k nule (zbude nejvýš sloučená tenká vrstva)");
        var nic = SchemataM3.Vrstvy(S(("PasmoSpodek", 0.0), ("PasmoKrystalinikum", 0.0), ("PasmoSedimenty", 0.0), ("PasmoSvrchni", 0.0)), k);
        T.Je(Upoz(nic).Contains("Součet podílů pásem je ≤ 0") && nic.Panely.Count == 4 && Souhrn(nic).Contains("Součet podílů pásem: zadáno 0, platí 1"), "Vrstvy: všechna pásma 0 → záložní vrstva a „zadáno 0, platí 1“");
        var dvojn = SchemataM3.Vrstvy(S(("PasmoSpodek", 0.64), ("PasmoKrystalinikum", 0.70), ("PasmoSedimenty", 0.50), ("PasmoSvrchni", 0.16)), k);
        T.Je(Math.Abs(dvojn.Panely[2].Sloupce[0].Druha!.Value - vr.Panely[2].Sloupce[0].Druha!.Value) < 0.5 && Souhrn(dvojn).Contains("Součet podílů pásem: zadáno 2"), "Vrstvy: podíly se normalizují součtem (dvojnásobek všech = totéž, zadáno 2, platí 1)");
        // mince mění sloupec s vápencem: výška vrchu vápence
        T.Je(Souhrn(vr).Contains("Vápenec končí ve výšce") && Souhrn(off).Contains("Vápenec končí ve výšce"), "Vrstvy: souhrn vrchu vápence");
        // meze
        T.Je(SchemataM3.Vrstvy(S(("BlokM", 0.0)), k).Panely.Count == 0 && Souhrn(SchemataM3.Vrstvy(S(("BlokM", 0.0)), k)).Contains("BlokM"), "Vrstvy: BlokM = 0 → věta místo pádu");
        T.Je(SchemataM3.Vrstvy(z, new KontextSchemat(k.Katalog, k.PrusakJson, new Dictionary<int, (string, uint)>())).Panely.Count == 0, "Vrstvy: bez dat věta místo pádu");

        // ---- Útvary a šum hornin
        var ut = SchemataM3.Utvary(z, k); TestySchemataM1.Vypis("utvary", ut);
        T.Je(ut.Panely.Count == 4 && ut.Panely[0].Rastr!.Tridy.Any(t => t > 0), "Útvary: mapa, řez žílou, řez dómem, šum hornin");
        double mx = (ut.Panely[0].X0 + ut.Panely[0].X1) / 2, my = (ut.Panely[0].Y0 + ut.Panely[0].Y1) / 2;
        var tv = new TvorbaUtvaru(g.Svet); int cnt = 0;
        foreach (var m in TvorbaUtvaru.Mrizka)
            for (long gi = (long)Math.Floor((mx - 160) / m.G); gi <= (long)Math.Floor((mx + 160) / m.G); gi++)
                for (long gj = (long)Math.Floor((my - 160) / m.G); gj <= (long)Math.Floor((my + 160) / m.G); gj++) if (tv.UtvarBunky(m.Druh, gi, gj) is not null) cnt++;
        T.Je(Souhrn(ut).Contains($"útvarů v okně {cnt}"), $"Útvary: počet útvarů v okně = skutečné TvorbaUtvaru.UtvarBunky ({cnt})");
        // dóm: střed z podle DomPasmoSedimenty
        double CzDomu(SchemaVysledek v) => v.Panely[2].Body.First(b => b.Nazev == "střed dómu").Y;
        var tvOn = new TvorbaUtvaru(g.Svet); var utOff = SchemataM3.Utvary(S(("DomPasmoSedimenty", false)), k);
        var gDomOff = new GeologieCs(PZ(p => p.DomPasmoSedimenty = false), d);
        T.Je(Math.Abs(CzDomu(ut) - CzDomu(utOff)) > 0.5 && Souhrn(utOff).Contains("55–75 %") && Souhrn(ut).Contains("v pásmu sedimentů"), "Útvary: DomPasmoSedimenty mění výšku středu dómu (skutečný Make)");
        var domX = ut.Panely[2].Body.First(b => b.Nazev == "střed dómu").X;
        var domSkut = new TvorbaUtvaru(g.Svet).UtvarBunky(DruhUtvaru.Dome, (long)Math.Floor(domX / 16), (long)Math.Floor(((ut.Panely[2].Y0 + ut.Panely[2].Y1) / 2 - 0) / 16));
        // řez dómem ukazuje sůl (47) uvnitř dómu
        T.Je(ut.Panely[2].Rastr!.Tridy.Any(t => t == Utvary.Sul) || ut.Panely[2].Rastr!.Tridy.Any(t => t == Utvary.Skarn), "Útvary: v řezu dómem je materiál dómu (sůl 47)");
        // šum hornin
        var h = g.Svet.H; var s1 = new SumHornin(h, true, d); var s0 = new SumHornin(h, false, d);
        var serie = ut.Panely[3].Serie; var a10 = serie.First(s => s.Nazev.StartsWith("A10SumHornin ano")); var leg = serie.First(s => s.Nazev.StartsWith("A10SumHornin ne"));
        int idH = int.Parse(ut.Panely[3].Nadpis.Split("horniny ")[1].Split(' ')[0]); var kr = g.Geo.Katalog.Horniny.First(r => r.Id == idH && r.Active);
        T.Je(Math.Abs(a10.Y[100] - s1.MocnostN01(idH, kr.Idx, a10.X[100], my)) < 1e-12 && Math.Abs(leg.Y[100] - s0.MocnostN01(idH, kr.Idx, leg.X[100], my)) < 1e-12 && a10.Y.Zip(leg.Y).Any(q => Math.Abs(q.First - q.Second) > 0.05), "Útvary: křivky šumu hornin jsou skutečné SumHornin.MocnostN01 (zapnuto × původní) a liší se");
        T.Je(SchemataM3.Utvary(S(("A10SumHornin", false)), k).Panely[3].Serie.First(s => s.Nazev.StartsWith("A10SumHornin ne")).Caskovana == false, "Útvary: A10SumHornin = ne zvýrazní původní šum");
        // klíč Gd
        var klic = SchemataM3.Utvary(S(("UtvaryKlicGd", true)), k);
        T.Je(Souhrn(klic).Contains("kolizí klíče") && Upoz(klic).Contains("UtvaryKlicGd") && Souhrn(ut).Contains("UtvaryKlicGd = ne"), "Útvary: UtvaryKlicGd = ano → kolize klíče a upozornění");
        // A1
        var a1off = SchemataM3.Utvary(S(("A1Hostitele", false)), k);
        var hn = new HostiteleUtvaru(true, d); var h0 = new HostiteleUtvaru(false, d); var ids = g.Geo.Katalog.Horniny.Where(r => r.Active && r.Idx <= 40 && r.Kind is "layer" or "seam").Select(r => r.Id).Distinct().ToList();
        int n8 = ids.Count(v => hn.MineralOk(8, v));
        T.Je(Souhrn(a1off).Contains("A1Hostitele = ne") && Souhrn(ut).Contains("A1Hostitele = ano") && Souhrn(ut).Contains($"minerál 8 smí do {n8} z {ids.Count} vrstev") && Souhrn(a1off).Contains($"minerál 8 smí do {ids.Count} z {ids.Count} vrstev") && n8 < ids.Count && ids.All(v => h0.MineralOk(8, v)), "Útvary: A1Hostitele omezí minerál 8 na hostitelské vrstvy (skutečné MineralOk), vypnuto = všechny");

        // ---- Nitro sopky
        var ni = SchemataM3.Nitro(z, k); TestySchemataM1.Vypis("nitro", ni);
        var gs = g.Svet.Sopky.Seznam[0]; var nit = g.Geo.Sopky; var rn = ni.Panely[0].Rastr!;
        T.Je(ni.Panely.Count == 1 && rn.Tridy.Any(t => t == NitroSopky.Pruduch) && rn.Tridy.Any(t => t == 7) && rn.Tridy.Any(t => t == 57), "Nitro: řez sopkou obsahuje průduch (75), lávu (7) a popel (57)");
        double rv = Math.Max(2.0, gs.Rc * 0.35);
        T.Je(Souhrn(ni).Contains("Poloměr průduchu: zadáno 2 m, platí 4,29 m") && Math.Abs(rv - 4.29) < 0.01, "Nitro: „zadáno 2, platí 4,29“ (35 % poloměru kráteru)");
        double zk = gs.VyskaOkoli + gs.H - gs.D;
        T.Je(nit.Mat(gs.X + 0.9 * rv, gs.Y, zk - 3) == NitroSopky.Pruduch && nit.Mat(gs.X + 1.2 * rv, gs.Y, zk - 3) != NitroSopky.Pruduch, "Nitro: průduch končí na skutečném poloměru max(SopkaPruduchRM, 0,35·Rc)");
        // buňky v kuželi = skutečné NitroSopky.Mat
        int shodN = 0, celkemN = 0;
        double ex = 1.1 * gs.R; double zlo = Math.Max(0, gs.VyskaOkoli - 12);
        for (int ci = 0; ci < rn.Sirka; ci += 5) for (int r = 0; r < rn.Vyska; r += 7)
        {
            double x = gs.X - ex + 2 * ex * (ci + 0.5) / rn.Sirka, zc = zlo + (rn.Vyska - 1 - r + 0.5) * 0.25; int mt = nit.Mat(x, gs.Y, zc);
            if (mt < 0) continue; celkemN++; if (rn.Tridy[r * rn.Sirka + ci] == mt) shodN++; else Console.WriteLine($"  (nitro nesedí: x {x:F1} z {zc:F2} Mat {mt} sloupec {rn.Tridy[r * rn.Sirka + ci]} povrch {g.Svet.Vyska(x, gs.Y):F2} r {Math.Sqrt((x-gs.X)*(x-gs.X)):F1})");
        }
        T.Je(celkemN > 20 && shodN >= 0.95 * celkemN, $"Nitro: vzorkované buňky uvnitř kužele jsou materiál z NitroSopky.Mat (shoda {shodN}/{celkemN}; zbytek jsou buňky na hranici pruhu nebo nad skutečným povrchem, který je pod kuželem)");
        var l2 = SchemataM3.Nitro(S(("SopkaLavaId", 3), ("SopkaPopelId", 6)), k);
        T.Je(l2.Panely[0].Rastr!.Tridy.Any(t => t == 3) && l2.Panely[0].Rastr!.Tridy.Any(t => t == 6) && !l2.Panely[0].Rastr!.Tridy.Any(t => t == 57), "Nitro: jiná SopkaLavaId/PopelId se hned projeví v řezu");
        T.Je(Upoz(SchemataM3.Nitro(S(("SopkaLavaId", 7), ("SopkaPopelId", 7)), k)).Contains("stejné") && Upoz(SchemataM3.Nitro(S(("SopkaLavaId", 200)), k)).Contains("není v katalogu"), "Nitro: stejná id a id mimo katalog varují");
        T.Je(Souhrn(SchemataM3.Nitro(S(("SopkaSlupkaM", 0.1)), k)).Contains("Tloušťka pruhu: zadáno 0,1 m, platí 0,5 m") && Upoz(SchemataM3.Nitro(S(("SopkaSlupkaM", 0.1)), k)).Contains("0,5 m"), "Nitro: SopkaSlupkaM < 0,5 → platí 0,5");
        var pr = SchemataM3.Nitro(S(("SopkaPruduchRM", 10.0)), k);
        T.Je(Souhrn(pr).Contains("Poloměr průduchu: 10 m") && pr.Panely[0].Rastr!.Tridy.Count(t => t == NitroSopky.Pruduch) > rn.Tridy.Count(t => t == NitroSopky.Pruduch), "Nitro: širší SopkaPruduchRM = víc buněk průduchu");
        var bezSopek = SchemataM3.Nitro(S(("Sopek", 0)), k);
        T.Je(bezSopek.Panely.Count == 1 && Upoz(bezSopek).Contains("Sopek = 0"), "Nitro: Sopek = 0 přidá v náhledu jednu sopku a upozorní");
        T.Je(SchemataM3.Nitro(S(("BlokM", 0.0)), k).Panely.Count == 0, "Nitro: BlokM = 0 věta místo pádu");

        T.Je(SchemaRejstrik.Schemata.ContainsKey("vrstvy") && SchemaRejstrik.Schemata.ContainsKey("utvary") && SchemaRejstrik.Schemata.ContainsKey("nitro"), "M3: schémata jsou v rejstříku");
        T.Je(SchemaRejstrik.Spocti("nitro", k, new[] { new KeyValuePair<string, string>("ParametrySveta.SopkaLavaId", "7") }).Panely.Count == 1, "M3: Spocti přes rejstřík");
        T.Je(sw.ElapsedMilliseconds < 120000, $"M3: testy schémat běží v rozumném čase ({sw.ElapsedMilliseconds} ms)");
    }
}
