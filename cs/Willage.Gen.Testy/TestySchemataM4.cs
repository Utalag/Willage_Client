using Willage.Gen.Api.Ilustrace;
using Willage.Gen.Data;
using Willage.Gen.Eroze;
using Willage.Gen.Schema;
using Willage.Gen.Svet;
using static Willage.Gen.Api.Ilustrace.SchemaPomocnik;

namespace Willage.Gen.Testy;

/// <summary>Gen-UI 10: funkční schémata M4 (Planeta a mřížka, Odtok a srážky, Stream power, Toky a vodníci, Koryto) nad skutečnou erozí planety. Volá se z TestyPopisy (--jen=GENUI).</summary>
public static class TestySchemataM4
{
    static bool Throws(Action a) { try { a(); return false; } catch (Exception) { return true; } }

    public static void Spust()
    {
        T.Sekce("Gen-UI 10: schémata M4 (planeta a mřížka, odtok a srážky, stream power, toky a vodníci, koryto) nad skutečnou erozí");
        var d = DataSveta.Najdi(AppContext.BaseDirectory); var k = KontextSchemat.ZDat(d); var z = k.Zaklad!;
        SadaParametru S(params (string id, object v)[] h) { var q = z.Kopie(); foreach (var (id, v) in h) q.Nastav("ParametryEroze." + id, v); return q; }
        string Souhrn(SchemaVysledek v) => string.Join("\n", v.Souhrn); string Upoz(SchemaVysledek v) => string.Join("\n", v.Upozorneni);
        // nezávislá stavba referenčního kusu (stejný postup jako pipeline M4Eroze, jen menší planeta)
        MapaEroze Real(Func<ParametryEroze, ParametryEroze>? f = null)
        {
            var pe = f?.Invoke((ParametryEroze)z.Objekt("ParametryEroze")) ?? (ParametryEroze)z.Objekt("ParametryEroze");
            double sx = SchemataM4.NX * pe.KrokM, sy = SchemataM4.NY * pe.KrokM, w = Math.Clamp(pe.PasProlnutiM, 0, 0.25 * Math.Min(sx, sy));
            var peM = pe with { PlanetaXM = sx, PlanetaYM = sy, PasProlnutiM = w };
            var pp = new ParametrySveta { Seed = 49, VseKrok06 = true, KontinentuMin = 1, KontinentuMax = 1, StartBlok = new[] { (int)(sx / 2 / 128), (int)(sy / 2 / 128) } };
            var sv = ErozePlanety.SvetPlanety(pp, d, peM);
            return VypocetEroze.Spocti(ErozePlanety.Podklad(sv, peM), peM, 1, out _);
        }
        int N(MapaEroze m, byte f) { int n = 0; for (int i = 0; i < m.T.N; i++) if ((m.Priznaky[i] & f) != 0) n++; return n; }
        int Trida(SchemaPanel p, int c) => p.Rastr!.Tridy.Count(x => x == c);
        var sw = System.Diagnostics.Stopwatch.StartNew();

        // ---- Planeta a mřížka
        var pl = SchemataM4.Planeta(z, k); TestySchemataM1.Vypis("eroze-planeta", pl);
        T.Je(pl.Panely.Count == 2 && pl.Panely[1].Rastr!.Sirka == 112 && pl.Panely[1].Rastr!.Vyska == 72 && Souhrn(pl).Contains("980 × 488 uzlů"), "Planeta: dva panely (šev, mapa 112 × 72) a skutečná mřížka planety 980 × 488 uzlů");
        T.Je(Souhrn(SchemataM4.Planeta(S(("PlanetaXM", 31370.0)), k)).Contains("zadáno 31370 m, platí 31360 m"), "Planeta: PlanetaXM 31370 se zaokrouhlí na celé uzly („zadáno 31370 m, platí 31360 m“)");
        // šev: skutečný PeriodickyPodklad
        var sev = pl.Panely[0]; var sp = sev.Serie.First(x => x.Nazev.StartsWith("Periodicky")); var sr = sev.Serie.First(x => x.Nazev.StartsWith("surová"));
        var sv0 = new SvetFn(new ParametrySveta { Seed = 49, VseKrok06 = false, SvetMaxM = 31360 + 512 + 4096 }, d); var pod0 = new PeriodickyPodklad(sv0, 31360, 15616, 512); double y0 = 0.37 * 15616;
        bool shodaSev = new[] { 0, 60, 120, 121, 180, 240 }.All(i => Math.Abs(sp.Y[i] - pod0.Vyska(sp.X[i], y0)) < 1e-9 && Math.Abs(sr.Y[i] - sv0.Vyska(PeriodickyPodklad.Zabal(sr.X[i], 31360), y0)) < 1e-9);
        T.Je(shodaSev, "Planeta: křivky šve jsou skutečný PeriodickyPodklad.Vyska a surová SvetFn.Vyska ve stejných bodech");
        int ic = sp.X.Length / 2; double skokSurovy = Math.Abs(sr.Y[ic + 1] - sr.Y[ic - 1]), skokHlad = Math.Abs(sp.Y[ic + 1] - sp.Y[ic - 1]);
        T.Je(skokSurovy > skokHlad + 0.2, $"Planeta: surová funkce světa má na švu skok ({F(skokSurovy)} m), PeriodickyPodklad ho vyhladí ({F(skokHlad)} m)");
        T.Je(Upoz(SchemataM4.Planeta(S(("PasProlnutiM", 0.0)), k)).Contains("žádné prolnutí") && Upoz(SchemataM4.Planeta(S(("PasProlnutiM", -50.0)), k)).Contains("záporný pás"), "Planeta: PasProlnutiM 0 i záporný → upozornění (šev zůstane nespojitý)");
        var w2 = SchemataM4.Planeta(S(("PasProlnutiM", 5000.0)), k);
        T.Je(Souhrn(w2).Contains("zadáno 5000 m, platí 576 m"), "Planeta: pás 5000 m se v náhledu mini planety omezí na čtvrtinu výřezu („zadáno 5000 m, platí 576 m“)");
        var k0 = SchemataM4.Planeta(S(("KrokM", 0.0)), k); var kn = SchemataM4.Odtok(S(("KrokM", -8.0)), k);
        T.Je(k0.Panely.Count == 0 && Souhrn(k0).Contains("KrokM") && kn.Panely.Count == 0 && Throws(() => Real(p => p with { KrokM = 0 })) && Throws(() => Real(p => p with { KrokM = -8 })), "Planeta: KrokM 0 a záporný schéma odmítne větou, skutečný VypocetEroze skončí výjimkou");
        T.Je(SchemataM4.Planeta(S(("PasProlnutiM", 1e6)), k).Panely.Count == 0 && SchemataM4.Odtok(S(("KrokuCasu", 1000.0)), k).Panely.Count == 0, "Planeta: obří pás a tisíc kroků času schéma odmítne (výpočet by trval sekundy až desítky sekund)");
        T.Je(SchemataM4.Planeta(S(("PlanetaXM", 10.0)), k).Panely.Count == 0, "Planeta: planeta menší než dva uzly se neposlouží");

        // ---- Odtok a srážky
        var rm = Real(); var od = SchemataM4.Odtok(z, k); TestySchemataM1.Vypis("eroze-odtok", od);
        T.Je(od.Panely.Count == 3 && Trida(od.Panely[0], 0) == N(rm, MapaEroze.Odtok) && Trida(od.Panely[0], 1) == N(rm, MapaEroze.Jezero), $"Odtok: moře ({N(rm, MapaEroze.Odtok)}) a jezera ({N(rm, MapaEroze.Jezero)}) na mapě jsou přesně příznaky skutečné MapaEroze");
        double aMax = 0; for (int i = 0; i < rm.T.N; i++) if ((rm.Priznaky[i] & MapaEroze.Odtok) == 0) aMax = Math.Max(aMax, rm.A[i]);
        T.Je(Souhrn(od).Contains(F(aMax / 1e6, "0.00") + " km²"), "Odtok: největší plocha povodí na pevnině odpovídá skutečné MapaEroze.A");
        var o0 = SchemataM4.Odtok(S(("OdtokPodil", 0.0)), k); var o1 = SchemataM4.Odtok(S(("OdtokPodil", 1.0)), k);
        var r0 = Real(p => p with { OdtokPodil = 0 }); var r1 = Real(p => p with { OdtokPodil = 1 });
        bool stejne = r0.A.SequenceEqual(rm.A) && r1.A.SequenceEqual(rm.A) && r0.H.SequenceEqual(rm.H) && r1.H.SequenceEqual(rm.H);
        T.Je(stejne && o0.Panely[0].Rastr!.Tridy.SequenceEqual(od.Panely[0].Rastr!.Tridy) && o1.Panely[0].Rastr!.Tridy.SequenceEqual(od.Panely[0].Rastr!.Tridy) && Upoz(od).Contains("OdtokPodil se nepoužije"), "Odtok: OdtokPodil 0 % i 100 % dá shodnou skutečnou mapu eroze (parametr se nepoužije, moře je odtok)");
        var sr5 = Real(p => p with { Srazky = 5 });
        T.Je(sr5.A.Where((_, i) => (sr5.Priznaky[i] & MapaEroze.Odtok) == 0).Max() > aMax * 4 && N(sr5, MapaEroze.Koryto) > N(rm, MapaEroze.Koryto) && Souhrn(SchemataM4.Odtok(S(("Srazky", 5.0)), k)).Contains("× 5"), "Odtok: Srazky 5 zvětší plochu povodí i počet koryt (skutečná mapa)");
        var rs0 = Real(p => p with { Srazky = 0 });
        T.Je(rs0.A.All(a => a == 0) && N(rs0, MapaEroze.Koryto) == 0 && Upoz(SchemataM4.Odtok(S(("Srazky", 0.0)), k)).Contains("Srazky ≤ 0"), "Odtok: Srazky 0 → plocha povodí všude 0, žádné koryto (skutečná mapa), upozornění");
        var re0 = Real(p => p with { EpsilonVyplneM = 0 });
        var e0 = SchemataM4.Toky(S(("EpsilonVyplneM", 0.0)), k);
        T.Je(N(re0, MapaEroze.Koryto) == 0 && N(rm, MapaEroze.Koryto) > 50 && Upoz(e0).Contains("EpsilonVyplneM") && Souhrn(e0).Contains("Koryto: 0 uzlů"), $"Odtok: EpsilonVyplneM 0 zruší koryta ({N(rm, MapaEroze.Koryto)} → 0) – plochá jezera nemají spád; schéma to hlásí");

        // ---- Stream power
        var sp3 = SchemataM4.StreamPowerSchema(z, k); TestySchemataM1.Vypis("eroze-stream", sp3);
        double emax = 0; int nCap = 0; for (int i = 0; i < rm.T.N; i++) if ((rm.Priznaky[i] & MapaEroze.Odtok) == 0) { emax = Math.Max(emax, rm.E(i)); if (rm.E(i) >= 20 - 0.005) nCap++; }
        T.Je(sp3.Panely.Count == 3 && Souhrn(sp3).Contains($"{F(emax, "0.00")} m") && Souhrn(sp3).Contains($"na stropu MaxEroseM (20 m) je {nCap} uzlů"), $"Stream power: největší eroze ({F(emax, "0.00")} m) a počet uzlů na stropu ({nCap}) odpovídají skutečné MapaEroze");
        var prof = sp3.Panely[1]; var hh0 = prof.Serie.First(x => x.Nazev.StartsWith("podklad")); var hhE = prof.Serie.First(x => x.Nazev.StartsWith("po erozi"));
        T.Je(hhE.Y.Zip(hh0.Y).All(t => t.First <= t.Second + 1e-9) && hhE.Y.Zip(hh0.Y).Any(t => t.Second - t.First > 0.01) && hh0.X.Zip(hh0.X.Skip(1)).All(t => t.Second > t.First), "Stream power: profil toku – po erozi nikde nad podkladem a někde pod ním, vzdálenost roste");
        var fs = sp3.Panely[2].Serie[0]; var pe0 = (ParametryEroze)z.Objekt("ParametryEroze"); int ii = 30;
        T.Je(Math.Abs(fs.Y[ii] - pe0.K * pe0.DtRoku * Math.Pow(fs.X[ii] * 1e6, pe0.M) / pe0.KrokM) < 1e-12 && Math.Abs(sp3.Panely[2].Serie[1].Y[ii] - fs.Y[ii] / (1 + fs.Y[ii])) < 1e-12, "Stream power: křivka F = K·dt·A^m / L a F/(1+F) podle vzorce StreamPower.Krok");
        var rk0 = Real(p => p with { K = 0 }); var sk0 = SchemataM4.StreamPowerSchema(S(("K", 0.0)), k);
        T.Je(Enumerable.Range(0, rk0.T.N).All(i => rk0.E(i) == 0) && Souhrn(sk0).Contains("Největší eroze v kuse 0,00 m") && Upoz(sk0).Contains("stream power nic neodebere"), "Stream power: K = 0 → skutečná eroze je všude 0, schéma ji tak hlásí a varuje");
        var rc = Real(p => p with { MaxEroseM = 5 }); int nc5 = 0; for (int i = 0; i < rc.T.N; i++) if ((rc.Priznaky[i] & MapaEroze.Odtok) == 0 && rc.E(i) >= 5 - 0.005) nc5++;
        T.Je(nc5 > nCap && Souhrn(SchemataM4.StreamPowerSchema(S(("MaxEroseM", 5.0)), k)).Contains($"na stropu MaxEroseM (5 m) je {nc5} uzlů") && Trida(SchemataM4.StreamPowerSchema(S(("MaxEroseM", 5.0)), k).Panely[0], 7) == nc5, $"Stream power: MaxEroseM 5 → strop mají {nc5} uzlů (skutečná mapa) a stejně je obarví mapa");
        var rkr = Real(p => p with { KrokuCasu = 0 }); T.Je(Enumerable.Range(0, rkr.T.N).All(i => rkr.E(i) == 0), "Stream power: KrokuCasu = 0 → skutečná eroze 0");
        var rmn = Real(p => p with { MaxEroseM = -5 }); T.Je(Enumerable.Range(0, rmn.T.N).All(i => rmn.E(i) <= 0) && Upoz(SchemataM4.StreamPowerSchema(S(("MaxEroseM", -5.0)), k)).Contains("MaxEroseM < 0"), "Stream power: záporný MaxEroseM terén po ořezu na podklad nesníží, schéma varuje");

        // ---- Toky a vodníci
        var tk = SchemataM4.Toky(z, k); TestySchemataM1.Vypis("eroze-toky", tk);
        var vodReal = Vodnici.Najdi(rm, new SvetFn(new ParametrySveta { Seed = 49, VseKrok06 = true, KontinentuMin = 1, KontinentuMax = 1, StartBlok = new[] { 14, 9 } }, d), pe0 with { PlanetaXM = 112 * 32, PlanetaYM = 72 * 32 });
        T.Je(Souhrn(tk).Contains($"Koryto: {N(rm, MapaEroze.Koryto)} uzlů") && Souhrn(tk).Contains($"pramenů toků {N(rm, MapaEroze.PramenToku)}") && Souhrn(tk).Contains($"toků od pramene po soutok nebo odtok {SitToku.Toky(rm).Count}"), "Toky: počty koryt, pramenů a toků jsou ze skutečné MapaEroze a SitToku.Toky");
        T.Je(Souhrn(tk).Contains($"vodníků {vodReal.Count}") && tk.Panely[0].Body.Count == vodReal.Count && tk.Panely[0].Body.All(b => b.Nazev.StartsWith("vodník")), "Toky: vodníci na mapě jsou skutečné Vodnici.Najdi");
        int NS(byte f) { int n = 0; for (int i = 0; i < rm.T.N; i++) if ((rm.Priznaky[i] & f) != 0 && (rm.Priznaky[i] & MapaEroze.Odtok) == 0) n++; return n; }
        T.Je(Trida(tk.Panely[0], 3) + Trida(tk.Panely[0], 4) == NS(MapaEroze.Koryto) && Trida(tk.Panely[0], 4) == NS(MapaEroze.PramenToku), "Toky: mapa rozlišuje koryto a prameny toků na pevnině přesně podle příznaků (v moři se koryto nekreslí)");
        var ak = SchemataM4.Toky(S(("AKritM2", 0.0)), k); var akv = SchemataM4.Toky(S(("AKritM2", 1e12)), k);
        T.Je(Souhrn(ak).Contains($"Koryto: {rm.T.N} uzlů") && Souhrn(akv).Contains("Koryto: 0 uzlů") && Upoz(ak).Contains("celá mřížka je koryto") && Upoz(akv).Contains("není žádný pramen"), "Toky: AKritM2 0 → celá mřížka je koryto, 10¹² → žádné koryto (a upozornění)");
        var vk = SchemataM4.Toky(S(("VodnikVahaKopcu", 2.0)), k);
        T.Je(Souhrn(vk).Contains("vodníků 0") && Upoz(vk).Contains("váhu kopce") && vk.Panely[2].Sloupce.Last().Hodnota == 2.0, "Toky: VodnikVahaKopcu 2 (váha nejvýš 1) → žádný vodník, upozornění, práh ve sloupcích");
        var sq = SchemataM4.Toky(S(("SpecifickyOdtokLsKm2", 100.0)), k);
        T.Je(Souhrn(sq).Contains("100 l/s/km²") && SchemataM4.Vypoctu >= 1, "Toky: SpecifickyOdtokLsKm2 mění jen průtok vodníků (souhrn ukazuje 100 l/s/km²)");

        // ---- Koryto
        int v0 = SchemataM4.Vypoctu; var ko = SchemataM4.Koryto(z, k); TestySchemataM1.Vypis("eroze-koryto", ko);
        var ko2 = SchemataM4.Koryto(S(("KorytoA", 6.0), ("KorytoC", 1.0)), k); int v1 = SchemataM4.Vypoctu;
        T.Je(ko.Panely.Count == 3 && v1 == v0 && ko2.Panely.Count == 3, "Koryto: změna KorytoA/KorytoC mapu eroze nepřepočítává (keš podle parametrů, které ji mění)");
        SchemataM4.StreamPowerSchema(S(("K", 2e-5)), k); T.Je(SchemataM4.Vypoctu == v1 + 1, "Koryto: změna K (mění mapu) ji přepočítá právě jednou");
        var pr = ko.Panely[1]; var ws = pr.Serie[0]; var ds = pr.Serie[1];
        bool rozmer = true; for (int i = 0; i < ws.X.Length; i += 7) { var (sir, hl) = ErozeSvetaFn.Rozmer(pe0, ws.X[i], 32); if (Math.Abs(sir - ws.Y[i]) > 1e-12 || Math.Abs(hl - ds.Y[i]) > 1e-12) rozmer = false; }
        T.Je(rozmer && ws.Y.Max() <= 32 + 1e-9 && ds.Y.Max() <= 3 + 1e-9 && ws.Y.Min() >= 1 - 1e-9, "Koryto: křivky w(Q) a d(Q) jsou ErozeSvetaFn.Rozmer; šířka je omezena krokem (32 m) i nejmenší šířkou, hloubka největší hloubkou");
        var (sw0, hw0) = ErozeSvetaFn.Rozmer(pe0, 0, 32); var (swV, hwV) = ErozeSvetaFn.Rozmer(pe0, 1e6, 32);
        T.Je(sw0 == 1 && hw0 == 0 && swV == 32 && hwV == 3, "Koryto: Rozmer pro Q = 0 dá nejmenší šířku a nulovou hloubku, pro obří Q krok a největší hloubku");
        var rez = ko.Panely[0]; var stred = rez.Serie[^1]; int mid = stred.X.Length / 2;
        T.Je(rez.Serie.Count >= 2 && Math.Abs(stred.X[mid]) < 1e-9 && stred.Y[mid] < -0.1 && stred.Y.All(v => v <= 0) && rez.Serie.Select(s => s.Y.Min()).Zip(rez.Serie.Skip(1).Select(s => s.Y.Min())).All(t => t.Second <= t.First + 1e-9), "Koryto: příčný řez má osu uprostřed, jen zahloubení a největší tok je nejhlubší (skutečné ErozeSvetaFn.Koryto)");
        var wide = SchemataM4.Koryto(S(("KorytoA", 12.0)), k); var sirOk = wide.Panely[1].Serie[0];
        T.Je(sirOk.Y.Max() <= 32 + 1e-9 && sirOk.Y.Max() > ws.Y.Max(), "Koryto: větší koeficient a zvětší šířku, ale ne přes krok mřížky");
        var inter = ko.Panely[2]; var cr = inter.Serie.First(s => s.Nazev == "catmullrom"); var bs = inter.Serie.First(s => s.Nazev == "bspline"); var bl = inter.Serie.First(s => s.Nazev == "bilinearni");
        int nodeIdx = inter.Body.Select((b, i) => (b, i)).First(t => t.b.Nazev == "uzel (max E)").i; double xn = inter.Body[nodeIdx].X, en = inter.Body[nodeIdx].Y; int ni = Array.FindIndex(cr.X, x => Math.Abs(x - xn) < 1e-9);
        T.Je(ni >= 0 && Math.Abs(cr.Y[ni] - en) < 1e-6 && Math.Abs(bl.Y[ni] - en) < 1e-6 && Math.Abs(bs.Y[ni] - en) > 1e-6, "Koryto: bilineární a Catmull-Rom procházejí uzlem (skutečné E), B-spline ho neprotíná");
        var ix = SchemataM4.Koryto(S(("InterpolaceE", "xx")), k);
        T.Je(Souhrn(ix).Contains("bilinearni (neznámá hodnota)") && Upoz(ix).Contains("kód nezná") && ErozeSvetaFn.Rozpoznej("xx") == ErozeSvetaFn.Interpolace.Bilinearni, "Koryto: neznámá InterpolaceE kód potichu bere jako bilinearni (schéma varuje)");
        var kb = SchemataM4.Koryto(S(("AKritM2", 1e12)), k);
        T.Je(kb.Panely.Count == 2 && Upoz(kb).Contains("není žádné koryto"), "Koryto: bez koryta v kuse zůstanou křivky w(Q), d(Q) a interpolace; řez se nekreslí a schéma to řekne");
        T.Je(Upoz(SchemataM4.Koryto(S(("KorytoMinSirkaM", 100.0)), k)).Contains("větší než krok mřížky"), "Koryto: nejmenší šířka přes krok mřížky → upozornění, že platí krok");

        // ---- registr a čas
        T.Je(new[] { "eroze-planeta", "eroze-odtok", "eroze-stream", "eroze-toky", "eroze-koryto" }.All(SchemaRejstrik.Schemata.ContainsKey), "Registr: pět schémat M4");
        var r1c = SchemaRejstrik.Spocti("eroze-odtok", k, new[] { new KeyValuePair<string, string>("ParametryEroze.KrokM", "0") });
        T.Je(r1c.Panely.Count == 0 && r1c.Souhrn[0].Contains("KrokM"), "Registr: KrokM = 0 přes SchemaRejstrik.Spocti dá větu, ne pád");
        Console.WriteLine($"  (schémata M4 celkem {sw.ElapsedMilliseconds} ms)");
    }
}
