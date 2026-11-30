using Willage.Gen.Api.Ilustrace;
using Willage.Gen.Data;
using Willage.Gen.Schema;
using Willage.Gen.Svet;

namespace Willage.Gen.Testy;

/// <summary>Gen-UI 10: funkční schémata M1 (Masiv E87, Biomy, Mapa hornin, Mapa klimatu) nad skutečnými třídami generátoru. Volá se z TestyPopisy (--jen=GENUI).</summary>
public static class TestySchemataM1
{
    static bool Throws<E>(Action a) where E : Exception { try { a(); return false; } catch (E) { return true; } }

    public static void Vypis(string n, SchemaVysledek v)
    {
        if (Environment.GetEnvironmentVariable("SCHEMA_VYPIS") != "1" && Environment.GetEnvironmentVariable("PROBA_M6") != "1") return;
        Console.WriteLine($"## {n}");
        foreach (var p in v.Panely) Console.WriteLine($"  panel {p.Nadpis} serie={p.Serie.Count} sloupce={p.Sloupce.Count} rastr={p.Rastr is not null}");
        foreach (var s in v.Souhrn) Console.WriteLine("  S: " + s);
        foreach (var s in v.Upozorneni) Console.WriteLine("  U: " + s);
    }

    public static void Spust()
    {
        T.Sekce("Gen-UI 10: schémata M1 (Masiv, Biomy, Mapa hornin, Mapa klimatu)");
        var d = DataSveta.Najdi(AppContext.BaseDirectory); var k = KontextSchemat.ZDat(d);
        var z = k.Zaklad!;
        SadaParametru S(params (string id, object v)[] h) { var q = z.Kopie(); foreach (var (id, v) in h) q.Nastav(id, v); return q; }
        var mas = SchemataM1.Masiv(z); Vypis("masiv", mas);
        // ---- Masiv E87
        var p0 = (ParametrySveta)z.Objekt("ParametrySveta"); var masiv = new Masiv(p0, SchemataM1.Seed, new Sumy());
        T.Je(mas.Panely.Count == 3 && mas.Panely[0].Serie[0].Y.Select((y, i) => Math.Abs(y - Willage.Gen.Sum.Gd.Smoothstep(p0.MasivM0, p0.MasivM1, mas.Panely[0].Serie[0].X[i])) < 1e-12).All(b => b), "Masiv: křivka váhy masivu = skutečná smoothstep(M0, M1) ze třídy Masiv");
        var tv = mas.Panely[1].Serie[0]; int ix = 300; double w = tv.X[ix] / 1024.0;
        T.Je(Math.Abs(tv.Y[ix] - SvetFn.VyskaBezSopek(p0.SloupecM * 0.5, new Relief(p0, SchemataM1.Seed), masiv, tv.X[ix], 0, new[] { 1 - w, 0, 0, w, 0 }, false)) < 1e-12 && mas.Panely[1].Serie[1].Y.Zip(tv.Y).Any(q => Math.Abs(q.First - q.Second) > 1e-6), "Masiv: řez = skutečná SvetFn.VyskaBezSopek (tvar i povrch s detaily se liší)");
        var m2 = SchemataM1.Masiv(S(("ParametrySveta.MasivM0", 0.7), ("ParametrySveta.MasivM1", 0.95)));
        T.Je(m2.Panely[0].Serie[0].Y[(int)(0.5 * 200)] == 0 && m2.Panely[0].Serie[0].Y[^1] == 1 && m2.Panely[1].Cary.Any(c => c.Svisla && Math.Abs(c.Hodnota - 0.7 * 1024) < 1e-9), "Masiv: M0 a M1 posunou práh váhy masivu i svislou čáru v řezu");
        var velky = SchemataM1.Masiv(S(("ParametrySveta.P87AmpM", 400.0)));
        var pv = (ParametrySveta)S(("ParametrySveta.P87AmpM", 400.0)).Objekt("ParametrySveta"); var mv = new Masiv(pv, SchemataM1.Seed, new Sumy());
        T.Je(mv.Freq < pv.P87Freq && Math.Abs(mv.Amp - 400) < 1 && velky.Souhrn.Any(x => x.Contains("Délka velkých vln") && x.Contains("zadáno 125 m") && x.Contains($"platí {SchemaPomocnik.F(1 / mv.Freq, "0")} m")), $"Masiv: P87AmpM 400 m kód nezkrátí, ale natáhne vlny (z 125 m na {1 / mv.Freq:0} m); souhrn to řekne „zadáno 125 m, platí …“");
        var dt = SchemataM1.Masiv(S(("ParametrySveta.P87DetailM", 50.0)));
        T.Je(dt.Souhrn.Any(x => x.Contains("zadáno 50 m") && x.Contains($"platí {SchemaPomocnik.F(p0.DetailMaxM)} m")), "Masiv: P87DetailM nad DetailMaxM omezí DetailMaxM a souhrn to ukáže");
        T.Je(mas.Souhrn.Any(x => x.Contains("MasivPodilDetail") && x.Contains("nepoužívá")), "Masiv: souhrn uvádí, že MasivPodilDetail kód nepoužívá");
        // ---- Biomy
        var bio = SchemataM1.Biomy(z); Vypis("biomy", bio);
        var r = bio.Panely[0].Rastr!; var pl = Enumerable.Range(0, 5).Select(b => r.Tridy.Count(t => t == b)).ToArray();
        T.Je(r.Sirka == 64 && r.Vyska == 64 && r.Tridy.Length == 4096 && pl.Sum() == 4096 && pl.Count(x => x > 0) >= 3, $"Biomy: mapa 64×64 má víc biomů (buněk {string.Join("/", pl)})");
        var nizina = SchemataM1.Biomy(S(("ParametrySveta.Podil", new[] { 0.9, 0.0, 0.1, 0.0, 0.0 }))); var pn = Enumerable.Range(0, 5).Select(b => nizina.Panely[0].Rastr!.Tridy.Count(t => t == b)).ToArray();
        T.Je(pn[0] > pl[0] && pn[3] < pl[3] && pn[3] + pn[4] < 400, $"Biomy: Podil 90 % nížiny zvětší nížinu ({pl[0]} → {pn[0]} buněk) a hornatina skoro zmizí ({pl[3]} → {pn[3]})");
        var bm = (ParametrySveta)S().Objekt("ParametrySveta"); bm.BiomVelkeOblasti = true;
        T.Je(Throws<NotSupportedException>(() => new MapaBiomu(bm, new HashSveta(SchemataM1.Seed), 2048)), "Biomy: kód s BiomVelkeOblasti = zapnuto opravdu skončí NotSupportedException");
        var vo = SchemataM1.Biomy(S(("ParametrySveta.BiomVelkeOblasti", true)));
        T.Je(vo.Upozorneni.Any(x => x.Contains("NotSupportedException")) && vo.Panely.Count == 3, "Biomy: náhled s BiomVelkeOblasti upozorní na pád generátoru a kreslí dál");
        var hp = (ParametrySveta)z.Objekt("ParametrySveta"); var rel = new Relief(hp, SchemataM1.Seed);
        T.Je(bio.Panely[2].Sloupce.Count == 5 && Enumerable.Range(0, 5).All(b => Math.Abs(bio.Panely[2].Sloupce[b].Hodnota - rel.Amp[b]) < 1e-12), "Biomy: sloupce převýšení = Relief.Amp skutečné třídy");
        var tez = ((ParametrySveta)z.Objekt("ParametrySveta")).Biomy; var kopie = S(); var sb = (ParametrySveta)kopie.Objekt("ParametrySveta"); sb.Biomy[3].PrevyseniM = 300;
        var bh = SchemataM1.Biomy(kopie); Vypis("biomy300", bh);
        T.Je(bh.Souhrn.Any(x => x.StartsWith("Hornatina") && x.Contains("vlna: zadáno") && x.Contains("platí")) && new Relief((ParametrySveta)kopie.Objekt("ParametrySveta"), SchemataM1.Seed).Freq[3] < 1 / sb.Biomy[3].VlnaM, "Biomy: převýšení hornatiny 300 m kód nezkrátí, ale natáhne vlnu biomu (souhrn: „vlna: zadáno X, platí Y“)");
        // ---- Mapa hornin
        var hor = SchemataM1.Horniny(z, k); Vypis("horniny", hor);
        var hr = hor.Panely[0].Rastr!;
        T.Je(hr.Tridy.Length == 4096 && hr.Paleta.Length >= 2 && hr.Popisky.Length == hr.Paleta.Length && hr.Popisky.All(x => x.Contains('%')) && hor.Panely[1].Sloupce.Count > 3, $"Mapa hornin: mapa má {hr.Paleta.Length} hornin s názvy z katalogu a podíly, ve středu je {hor.Panely[1].Sloupce.Count} hornin");
        var z0 = SchemataM1.Horniny(S(("ParametrySveta.Zastupcu", 0)), k); var z1 = SchemataM1.Horniny(S(("ParametrySveta.Zastupcu", 1)), k);
        T.Je(z0.Panely[1].Nadpis.Contains("prvních 1 z") && z0.Souhrn[0].Contains("zadáno 0") && z0.Souhrn[0].Contains("platí 1") && z1.Panely[1].Sloupce.Count(c => !c.Text.Contains("vynecháno")) == 1 && hor.Panely[1].Sloupce.Count(c => !c.Text.Contains("vynecháno")) == 3, "Mapa hornin: Zastupcu 0 platí jako 1 (zadáno 0, platí 1), Zastupcu 1 nechá jednu horninu, výchozí tři");
        // ---- Mapa klimatu
        var kli = SchemataM1.Klima(z, k); Vypis("klima", kli); var k2 = SchemataM1.Klima(S(("ParametrySveta.KlimaKHorniny", 2.0)), k); var k05 = SchemataM1.Klima(S(("ParametrySveta.KlimaKHorniny", 0.5)), k);
        double Max(SchemaVysledek v) => v.Panely[0].Sloupce.Max(c => c.Hodnota);
        T.Je(Math.Abs(kli.Panely[0].Sloupce.Sum(c => c.Hodnota) - 1) < 1e-9 && Math.Abs(Max(kli) - kli.Panely[0].Sloupce.Max(c => c.Druha ?? 0)) < 1e-9 && Max(k2) > Max(kli) && Max(k05) < Max(kli) && Math.Abs(k2.Panely[0].Sloupce.Sum(c => c.Hodnota) - 1) < 1e-9, $"Mapa klimatu: KlimaKHorniny 2 zesílí hlavní horninu ({Max(kli):P0} → {Max(k2):P0}), 0,5 ji zploští ({Max(k05):P0}); součet zůstává 100 %");
        T.Je(kli.Souhrn.Any(x => x.Contains("nepoužívá")) && kli.Upozorneni.Any(x => x.Contains("preset")), "Mapa klimatu: souhrn uvádí nepoužívané parametry a upozornění, že KlimaKHorniny přepíše preset");
        // ---- společné: rejstřík a odolnost
        var rj = SchemaRejstrik.Spocti("masiv", k, new[] { new KeyValuePair<string, string>("ParametrySveta.P87AmpM", "18"), new KeyValuePair<string, string>("ParametrySveta.MasivM0", "\"abc\"") });
        T.Je(rj.Panely.Count == 3 && rj.Upozorneni.Any(x => x.StartsWith("Hodnota přeskočena")), "Rejstřík: špatně zadaná hodnota se přeskočí s upozorněním a schéma se spočítá");
        T.Je(new[] { "biomy", "horniny", "klima", "masiv" }.All(SchemaRejstrik.Schemata.ContainsKey), "Rejstřík schémat obsahuje 4 bloky M1");
        var jednou = SchemataM1.Biomy(z); T.Je(jednou.Panely[0].Rastr!.Tridy.SequenceEqual(bio.Panely[0].Rastr!.Tridy), "Schémata jsou deterministická (stejné hodnoty = stejná mapa)");
    }
}

public static class ProbaVoda
{
    public static void Spust()
    {
        if (Environment.GetEnvironmentVariable("PROBA_M6") == "1")
        {
            var d0 = Willage.Gen.Data.DataSveta.Najdi(AppContext.BaseDirectory); var k0 = Willage.Gen.Api.Ilustrace.KontextSchemat.ZDat(d0);
            foreach (var (n, f) in Willage.Gen.Api.Ilustrace.SchemaRejstrik.Schemata.Where(q => !new[] { "masiv", "biomy", "horniny", "klima" }.Contains(q.Key)))
            { var sw = System.Diagnostics.Stopwatch.StartNew(); var v = f(k0.Zaklad!, k0); Console.WriteLine($"## {n} {sw.ElapsedMilliseconds} ms panelu {v.Panely.Count}"); TestySchemataM1.Vypis(n, v); }
        }
        if (Environment.GetEnvironmentVariable("PROBA_VODA") != "1") return;
        var d = Willage.Gen.Data.DataSveta.Najdi(AppContext.BaseDirectory); var k = Willage.Gen.Api.Ilustrace.KontextSchemat.ZDat(d);
        var g = new Willage.Gen.Api.Ilustrace.ReferencniGeologie(60);
        var p = (Willage.Gen.Voda.ParametryVody)k.Zaklad!.Objekt("ParametryVody");
        var fn = new Willage.Gen.Voda.PodzemniVodaFn(g, k.Katalog, p, k.PrusakJson);
        for (double x = 0; x <= 820; x += 20)
        {
            var pr = fn.Profil(x, 0); double pov = g.Povrch(x, 0);
            string sev = string.Join(",", pr.Sevrene.Select(v => $"{v.Lo:0}-{v.Hi:0}(m{v.Material}) h={(fn.TlakovaVyska(x, 0, v) is double h ? h.ToString("0.0") : "null")}"));
            Console.WriteLine($"x={x,4} pov={pov,6:0.0} sur={fn.Hladina.Surova(x, 0),6:0.0} L={pr.Hladina,6:0.0} top={g.MaterialPovrchu(x, 0),2} nas={(pr.Nasyceno is { } n ? $"{n.Lo:0}-{n.Hi:0}" : "-")} zav={pr.Zavesena.Count} sev=[{sev}]");
        }
        var pram = fn.Prameny.VOblasti(430, 0, 820, 120);
        Console.WriteLine($"prameny {pram.Count}: " + string.Join(" ", pram.Select(q => $"{q.Druh}@{q.X:0}")));
    }
}
