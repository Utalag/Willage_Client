using Willage.Gen.Api.Ilustrace;
using Willage.Gen.Data;
using Willage.Gen.Schema;
using Willage.Gen.Svet;
using static Willage.Gen.Api.Ilustrace.SchemaPomocnik;

namespace Willage.Gen.Testy;

/// <summary>Gen-UI 10: funkční schémata M2 (Moře a kontinenty) nad skutečnou MaskaPevniny, MoreSklon a Panve. Volá se z TestyPopisy (--jen=GENUI).</summary>
public static class TestySchemataM2
{
    static bool Throws<E>(Action a) where E : Exception { try { a(); return false; } catch (E) { return true; } catch (AggregateException e) when (e.InnerExceptions.Any(x => x is E)) { return true; } }

    public static void Spust()
    {
        T.Sekce("Gen-UI 10: schémata M2 (kontinenty, moře, šev, ostrovy, pánve) nad skutečnou maskou pevniny");
        var d = DataSveta.Najdi(AppContext.BaseDirectory); var k = KontextSchemat.ZDat(d); var z = k.Zaklad!;
        SadaParametru S(params (string id, object v)[] h) { var q = z.Kopie(); foreach (var (id, v) in h) q.Nastav(id, v); return q; }
        ParametrySveta PZ(Action<ParametrySveta>? f = null) { var q = ((ParametrySveta)z.Objekt("ParametrySveta")).Kopie(); q.Seed = 49; f?.Invoke(q); return q; }
        MaskaPevniny Maska(Action<ParametrySveta>? f = null) => new(PZ(f), new HashSveta(49));
        MoreSklon More(Action<ParametrySveta>? f = null) => new(PZ(f), 49, new HashSveta(49));
        string Souhrn(SchemaVysledek v) => string.Join("\n", v.Souhrn); string Upoz(SchemaVysledek v) => string.Join("\n", v.Upozorneni);
        SchemaSerie Se(SchemaVysledek v, int panel, string zacatek) => v.Panely[panel].Serie.First(s => s.Nazev.StartsWith(zacatek));
        var sw = System.Diagnostics.Stopwatch.StartNew();

        // ---- Kontinenty
        var mk = Maska(); var kon = SchemataM2.Kontinenty(z, k); TestySchemataM1.Vypis("kontinenty", kon);
        const int W = 128, H = 64; var rs = kon.Panely[0].Rastr!; double dx = mk.StartX * 0 + 31360.0 / W, dy = 15616.0 / H; int ci = 30, cj = 20;
        double cx = (ci + 0.5) * dx, cy = (H - 1 - cj + 0.5) * dy;
        T.Je(kon.Panely.Count == 3 && Souhrn(kon).Contains($"Kontinentů: {mk.Kontinentu}") && rs.Tridy[cj * W + ci] == (mk.K(cx, cy) >= 0.5 ? 1 : 0) && rs.Tridy.Select((t, i) => (t, i)).Take(400).All(q => q.t == (mk.K(((q.i % W) + 0.5) * dx, (H - 1 - q.i / W + 0.5) * dy) >= 0.5 ? 1 : 0)), "Kontinenty: mapa pevniny je skutečná MaskaPevniny.K a počet kontinentů z kódu");
        T.Je(kon.Panely[1].Cary.Any(c => c.Svisla && Math.Abs(c.Hodnota - mk.Prah) < 1e-12) && kon.Panely[1].Cary.Any(c => !c.Svisla && Math.Abs(c.Hodnota - mk.Podil) < 1e-12) && kon.Panely[1].Serie[0].Y.Zip(kon.Panely[1].Serie[0].Y.Skip(1)).All(q => q.Second >= q.First) && kon.Panely[2].Serie[0].Y.Length == 321 && Math.Abs(kon.Panely[2].Serie[0].Y[10] - mk.M(kon.Panely[2].Serie[0].X[10], mk.StartY)) < 1e-12, "Kontinenty: práh a podíl moře jsou z kódu, distribuční funkce roste, řez je MaskaPevniny.M");
        T.Je(kon.Panely[0].Body.Count(b => b.Nazev.StartsWith("K")) == mk.Kontinentu && kon.Panely[0].Body.Count(b => b.Barva == 0xFFB347) == mk.Ostrovu && kon.Panely[0].Body.Any(b => b.Nazev == "start"), "Kontinenty: body = středy kontinentů, ostrovy a start");
        T.Je(Souhrn(SchemataM2.Kontinenty(S(("ParametrySveta.KontinentuMin", 4), ("ParametrySveta.KontinentuMax", 4)), k)).Contains("Kontinentů: 4") && Souhrn(SchemataM2.Kontinenty(S(("ParametrySveta.KontinentuMin", 2), ("ParametrySveta.KontinentuMax", 2)), k)).Contains("Kontinentů: 2") && Maska(p => { p.KontinentuMin = 4; p.KontinentuMax = 4; }).Kontinentu == 4, "Kontinenty: KontinentuMin = Max určí počet (shoda se skutečnou maskou)");
        var obr = SchemataM2.Kontinenty(S(("ParametrySveta.KontinentuMin", 3), ("ParametrySveta.KontinentuMax", 2)), k);
        T.Je(obr.Panely.Count == 0 && Souhrn(obr).Contains("Math.Clamp") && Throws<ArgumentException>(() => Maska(p => { p.KontinentuMin = 3; p.KontinentuMax = 2; })), "Kontinenty: KontinentuMin > KontinentuMax skutečný kód shodí (ArgumentException z Math.Clamp), schéma to oznámí místo výpadku");
        var nula = SchemataM2.Kontinenty(S(("ParametrySveta.KontinentuMin", 0), ("ParametrySveta.KontinentuMax", 0)), k);
        T.Je(nula.Panely.Count == 3 && Souhrn(nula).Contains("Kontinentů: 0") && Upoz(nula).Contains("KontinentuMin 0") && Maska(p => { p.KontinentuMin = 0; p.KontinentuMax = 0; }).Kontinentu == 0, "Kontinenty: počet 0 kód nezboří (planeta bez kontinentů), schéma varuje");
        var sv0 = SchemataM2.Kontinenty(S(("ParametrySveta.SumVln", 0)), k); var mk0 = Maska(p => p.SumVln = 0);
        T.Je(sv0.Panely.Count == 3 && Upoz(sv0).Contains("SumVln") && !double.IsNaN(mk0.M(5000, 5000)), "Kontinenty: SumVln = 0 kód nezboří (šum se nepoužije), schéma varuje");
        T.Je(SchemataM2.Kontinenty(S(("ParametrySveta.MrizkaPrahuM", 0.0)), k).Panely.Count == 0 && Throws<AggregateException>(() => Maska(p => p.MrizkaPrahuM = 0)) && SchemataM2.Kontinenty(S(("ParametrySveta.MrizkaPrahuM", 4.0)), k).Panely.Count == 0, "Kontinenty: MrizkaPrahuM 0 skutečný kód shodí (index pole), příliš jemná mřížka se nepočítá");
        var vel = SchemataM2.Kontinenty(S(("ParametrySveta.PodilMore", 0.6)), k); var mkp = Maska(p => p.PodilMore = 0.6);
        T.Je(Math.Abs(mkp.Prah - mk.Prah) > 0.01 && Souhrn(vel).Contains($"platí {F(mkp.Podil, "0.###")}") && vel.Panely[1].Cary.Any(c => Math.Abs(c.Hodnota - mkp.Prah) < 1e-12), "Kontinenty: PodilMore 0,6 posune práh (kvantil) podle skutečné masky");
        T.Je(!SchemataM2.Kontinenty(S(("ParametrySveta.KontinentVelikost", 2.0)), k).Panely[0].Rastr!.Tridy.SequenceEqual(rs.Tridy) && !SchemataM2.Kontinenty(S(("ParametrySveta.WarpM", 2500.0)), k).Panely[0].Rastr!.Tridy.SequenceEqual(rs.Tridy) && !SchemataM2.Kontinenty(S(("ParametrySveta.ClenitostSila", 0.4)), k).Panely[2].Serie[0].Y.SequenceEqual(kon.Panely[2].Serie[0].Y), "Kontinenty: KontinentVelikost, WarpM a ClenitostSila mění mapu živě");

        // ---- Moře
        var mo = More(); var more = SchemataM2.More(z, k); TestySchemataM1.Vypis("more", more);
        double neutral = 64.0, h0 = neutral + 15, sy = mo.Maska.StartY; var po = Se(more, 0, "po Aplikuj");
        T.Je(more.Panely.Count == 3 && Enumerable.Range(0, po.X.Length).All(i => Math.Abs(po.Y[i] - mo.Aplikuj(po.X[i], sy, h0, neutral)) < 1e-9) && po.Y.Min() < po.Y.Max() - 20, "Moře: řez pobřežím je skutečná MoreSklon.Aplikuj (561 bodů shodných) a moře snižuje terén");
        var skl = Se(more, 1, "sklon kontinentu"); int i8 = Array.FindIndex(skl.X, x => x >= 8000);
        T.Je(Math.Abs(skl.Y[i8] - 0.002 * Math.Max(0, skl.X[i8] - mo.D0)) < 1e-12 && more.Panely[1].Cary.Any(c => c.Svisla && Math.Abs(c.Hodnota - mo.D0) < 1e-9), "Moře: křivka sklonu S·max(0, D − D0) a D0 z kódu");
        var bar = more.Panely[2].Sloupce; var mo1 = More(p => p.PodilMore = 1.0);
        T.Je(bar.Count == 3 && Math.Abs(bar[0].Hodnota - 35) < 1e-9 && Math.Abs(bar[1].Hodnota - 100 * mo.Podil) < 1e-9 && bar[2].Hodnota > 20 && bar[2].Hodnota < 60 && Math.Abs(mo1.Podil - 0.9) < 1e-12 && Souhrn(SchemataM2.More(S(("ParametrySveta.PodilMore", 1.0)), k)).Contains("zadáno 1, platí 0,9"), "Moře: sloupce podílu zadaný / po odchylce / skutečný; PodilMore 1 kód omezí na 0,9 („zadáno 1, platí 0,9“)");
        var mo0 = More(p => p.SklonOdPobreziM = 0);
        T.Je(mo0.D0 < 1400 && Souhrn(SchemataM2.More(S(("ParametrySveta.SklonOdPobreziM", 0.0)), k)).Contains($"zadáno 0 m, platí {F(mo0.D0)} m"), $"Moře: SklonOdPobreziM 0: D0 = {F(mo0.D0)} m (největší vzdálenost od moře uvnitř startu), souhrn „zadáno 0 m, platí …“");
        var h100 = SchemataM2.More(S(("ParametrySveta.HloubkaMoreM", 100.0)), k); var h100po = Se(h100, 0, "po Aplikuj");
        T.Je(h100po.Y.Min() < po.Y.Min() - 50 && !Upoz(h100).Contains("dno moře"), "Moře: HloubkaMoreM 100 m prohloubí dno (živě)");
        var hm2 = SchemataM2.More(S(("ParametrySveta.HloubkaMoreM", 2.0)), k);
        T.Je(Upoz(hm2).Contains("v generovaném světě pak nebude žádné moře") && (Souhrn(hm2).Contains("NAD hladinou") || Souhrn(hm2).Contains("POZOR")), "Moře: dno nad hladinou moře (HloubkaMoreM 2 m) varování, že moře nevznikne");
        T.Je(Souhrn(more).Contains("HladinaMoreM (60 m) se v tomto kroku nepoužívá k úpravě povrchu"), "Moře: souhrn říká, že HladinaMoreM neupravuje povrch (jen určuje, co je moře)");
        var hl = SchemataM2.More(S(("ParametrySveta.HladinaMoreM", 70.0)), k); var hlpo = Se(hl, 0, "po Aplikuj");
        T.Je(hlpo.Y.SequenceEqual(po.Y) && hl.Panely[0].Cary.Any(c => !c.Svisla && Math.Abs(c.Hodnota - 70) < 1e-9), "Moře: HladinaMoreM nemění povrch, jen čáru hladiny (shoda s kódem)");

        // ---- Šev torusu
        var sev = SchemataM2.Sev(z, k); TestySchemataM1.Vypis("sev", sev); var ms = Se(sev, 0, "maska M");
        T.Je(sev.Panely.Count == 3 && Enumerable.Range(0, ms.X.Length).All(i => Math.Abs(ms.Y[i] - mk.M(ms.X[i], 15616.0 * 0.5)) < 1e-12) && Math.Abs(Se(sev, 1, "K").Y[7] - mk.K(Se(sev, 1, "K").X[7], 15616.0 * 0.5)) < 1e-12, "Šev: řez maskou přes šev je skutečná MaskaPevniny.M / K (401 bodů)");
        int mor = sev.Panely[2].Rastr!.Tridy.Count(t => t == 0), moreSirsi = SchemataM2.Sev(S(("ParametrySveta.RezervaSevuM", 1500.0)), k).Panely[2].Rastr!.Tridy.Count(t => t == 0);
        T.Je(moreSirsi > mor + 500 && Souhrn(sev).Contains("Šířka moře kolem švu"), "Šev: RezervaSevuM 1500 m rozšíří moře u švu (živě na mapě)");
        T.Je(Souhrn(sev).Contains("SevMekkySpad = 0: měkký pokles masky u švu se nepoužívá") && Souhrn(SchemataM2.Sev(S(("ParametrySveta.SevMekkySpad", 0.3)), k)).Contains("navíc plynulý pokles") && Souhrn(SchemataM2.Sev(S(("ParametrySveta.SevZvlneniM", 0.0)), k)).Contains("SevZvlneniM = 0"), "Šev: SevMekkySpad = 0 a SevZvlneniM = 0 mají v souhrnu poznámku, že navazující parametry nic nemění");
        T.Je(!SchemataM2.Sev(S(("ParametrySveta.SevZvlneniM", 0.0)), k).Panely[2].Rastr!.Tridy.SequenceEqual(sev.Panely[2].Rastr!.Tridy) && SchemataM2.Sev(S(("ParametrySveta.SevPrechodM", 0.0)), k).Panely.Count == 3, "Šev: zvlnění mění okraj pásu a SevPrechodM = 0 kód nezboří");
        var sm = SchemataM2.Sev(S(("ParametrySveta.SevMekkySpad", 0.0), ("ParametrySveta.SevMekkyPasM", 5000.0)), k);
        T.Je(sm.Panely[0].Serie[0].Y.SequenceEqual(sev.Panely[0].Serie[0].Y), "Šev: SevMekkyPasM při SevMekkySpad = 0 nemění nic (měřeno na řezu)");

        // ---- Ostrovy a start
        var ost = SchemataM2.Ostrovy(z, k); TestySchemataM1.Vypis("ostrovy", ost); var mkO = Maska();
        T.Je(ost.Panely.Count == 4 && Souhrn(ost).Contains($"Ostrovů: zadáno 5, platí {mkO.Ostrovu}") && Upoz(ost).Contains($"jen {mkO.Ostrovu} z 5") && ost.Panely[0].Body.Count(b => b.Barva == 0xFFB347) == mkO.Ostrovu, $"Ostrovy: zadáno 5, platí {mkO.Ostrovu} (kód nenajde dost míst) – shoda se skutečnou maskou");
        var o0 = SchemataM2.Ostrovy(S(("ParametrySveta.OstrovuPocet", 0)), k);
        T.Je(o0.Panely.Count == 3 && Souhrn(o0).Contains("Ostrovů: 0") && Maska(p => p.OstrovuPocet = 0).Ostrovu == 0 && Souhrn(SchemataM2.Ostrovy(S(("ParametrySveta.OstrovuPocet", 50)), k)).Contains("zadáno 50, platí"), "Ostrovy: OstrovuPocet 0 = žádné ostrovy (bez detailu), 50 = „zadáno 50, platí …“");
        var oo = Maska(p => p.OstrovPolomerM = 1500); var o15 = SchemataM2.Ostrovy(S(("ParametrySveta.OstrovPolomerM", 1500.0)), k);
        T.Je(o15.Panely.Count == (oo.Ostrovu > 0 ? 4 : 3) && (oo.Ostrovu == 0 || o15.Panely[1].Nadpis.Contains(F(oo.Ostrovy[0].R, "0"))), "Ostrovy: OstrovPolomerM mění ostrovy (poloměr v detailu je ze skutečné masky)");
        var vz = SchemataM2.Ostrovy(S(("ParametrySveta.KontinentuMin", 0), ("ParametrySveta.KontinentuMax", 0)), k); var mkv = Maska(p => { p.KontinentuMin = 0; p.KontinentuMax = 0; });
        T.Je(mkv.Zvednuti > 0 && Souhrn(vz).Contains($"teď {F(mkv.Zvednuti, "0.###")}") && Souhrn(ost).Contains("nebylo potřeba"), "Ostrovy: zvednutí startu dopočítané kódem (0 ve výchozím světě, > 0 bez kontinentů)");

        // ---- Pánve
        var pan = SchemataM2.Panve(z, k); TestySchemataM1.Vypis("panve", pan); var moP = More(); var pvv = new Svet.Panve(PZ(), new HashSveta(49), moP);
        var pr = Se(pan, 1, "posun povrchu"); int imid = Array.FindIndex(pr.X, x => Math.Abs(x) < 1e-6);
        T.Je(pan.Panely.Count == 2 && Souhrn(pan).Contains("Pánví: 4") && pvv.Stredy.Count == 4 && pan.Panely[0].Body.Count(b => b.Nazev.StartsWith("P")) == 4 && imid >= 0 && Math.Abs(pr.Y[imid] - pvv.Posun(pvv.Stredy[0].X, pvv.Stredy[0].Y)) < 1e-9 && Math.Abs(pr.Y[imid] + 15) < 1e-9, "Pánve: středy a profil jsou skutečná třída Panve (střed −D = −15 m)");
        var p40 = SchemataM2.Panve(S(("ParametrySveta.PanviPocet", 40)), k); var pvv40 = new Svet.Panve(PZ(p => p.PanviPocet = 40), new HashSveta(49), moP);
        T.Je(pvv40.Stredy.Count < 40 && Souhrn(p40).Contains($"zadáno 40, platí {pvv40.Stredy.Count}") && Upoz(p40).Contains($"jen {pvv40.Stredy.Count} z 40"), $"Pánve: PanviPocet 40 → „zadáno 40, platí {pvv40.Stredy.Count}“ (kód nenajde dost míst), varování");
        var hd = SchemataM2.Panve(S(("ParametrySveta.PanevHloubkaM", 40.0)), k);
        T.Je(Math.Abs(Se(hd, 1, "posun povrchu").Y[imid] + 40) < 1e-9, "Pánve: PanevHloubkaM 40 prohloubí pánev (živě)");
        var pm = SchemataM2.Panve(S(("ParametrySveta.PanevPolomerM", 600.0)), k); var pvm = new Svet.Panve(PZ(p => p.PanevPolomerM = 600), new HashSveta(49), moP);
        T.Je(pm.Panely[1].X1 < pan.Panely[1].X1 && pvm.Stredy.Count >= 4, "Pánve: PanevPolomerM mění rozsah řezu a počet nalezených pánví");

        // ---- Rejstřík a cena
        T.Je(new[] { "kontinenty", "more", "sev", "ostrovy", "panve" }.All(SchemaRejstrik.Schemata.ContainsKey), "Rejstřík schémat obsahuje 5 bloků M2");
        var rj = SchemaRejstrik.Spocti("kontinenty", k, new[] { new KeyValuePair<string, string>("ParametrySveta.KontinentuMin", "3"), new KeyValuePair<string, string>("ParametrySveta.KontinentuMax", "2") });
        T.Je(rj.Panely.Count == 0 && rj.Souhrn[0].Contains("Math.Clamp"), "Rejstřík: špatné hodnoty M2 nikdy nevyhodí výjimku do UI");
        T.Je(sw.ElapsedMilliseconds < 120000, $"M2: všechny testy schémat poběží do 2 min ({sw.ElapsedMilliseconds} ms)");
    }
}
