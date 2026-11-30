using Willage.Gen.Data;
using Willage.Gen.Eroze;
using Willage.Gen.Schema;
using Willage.Gen.Svet;
using static Willage.Gen.Api.Ilustrace.SchemaPomocnik;

namespace Willage.Gen.Api.Ilustrace;

/// <summary>
/// Gen-UI 10 (M4 Eroze planety): funkční schémata pěti bloků nad SKUTEČNÝMI třídami eroze (<see cref="ErozePlanety"/>, <see cref="VypocetEroze"/>, <see cref="PriorityFlood"/>, <see cref="Smerovani"/>,
/// <see cref="StreamPower"/>, <see cref="SitToku"/>, <see cref="Vodnici"/>, <see cref="ErozeSvetaFn"/>, <see cref="PeriodickyPodklad"/>). Celá planeta (31 km, stovky tisíc uzlů) pro živý náhled nejde,
/// proto je referenční kus „mini planeta“ <see cref="NX"/> × <see cref="NY"/> uzlů v kroku KrokM (jeden kontinent, moře kolem, seed 49) sestavená stejným kódem jako pipeline (<c>M4Eroze</c>).
/// Výsledek se drží v keši podle parametrů, které mapu skutečně mění; úprava koryta ji nepřepočítává.
/// </summary>
public static class SchemataM4
{
    public const long Seed = SopkaRez.ReferencniSeed;
    public const int NX = 112, NY = 72;
    static readonly object Zam = new();
    const string PoznMini = "Náhled je zmenšená planeta (112 × 72 uzlů v kroku mřížky, seed 49, jeden kontinent, moře kolem), na které běží skutečný výpočet eroze (ErozePlanety + VypocetEroze). Celá planeta má stovky tisíc uzlů, takže má povodí větší a eroze se u ní liší velikostí, ne principem.";

    sealed record Ref(SvetFn Svet, ParametryEroze Pe, MapaEroze Mapa, long Ms, double WZadano, double WPlati);
    static string _kSvet = "", _kMapa = ""; static SvetFn? _svet; static Ref? _ref;
    /// <summary>Kolikrát se od spuštění spočetla mapa eroze (keš ji při změně parametrů koryta nepřepočítává).</summary>
    public static int Vypoctu { get; private set; }
    static string _kPlan = ""; static (SvetFn s, PeriodickyPodklad p)? _plan;

    static ParametryEroze Pe(SadaParametru s) => Param<ParametryEroze>(s, "ParametryEroze");

    /// <summary>Fatální věta (výpočet by spadl nebo trval příliš dlouho) nebo null; varování do <paramref name="upoz"/>.</summary>
    static string? Kontrola(ParametryEroze p, out List<string> upoz)
    {
        upoz = new List<string>();
        if (!(p.KrokM > 0) || double.IsInfinity(p.KrokM)) return $"KrokM {F(p.KrokM)} není kladné číslo: počet uzlů mřížky je planeta / krok, výpočet eroze by spadl na indexu mimo pole (v generátoru jako AggregateException). Nastavte krok od 8 m.";
        if (!(p.PlanetaXM > 0) || !(p.PlanetaYM > 0) || p.PlanetaXM / p.KrokM < 2 || p.PlanetaYM / p.KrokM < 2) return $"Planeta {F(p.PlanetaXM, "0")} × {F(p.PlanetaYM, "0")} m má při kroku {F(p.KrokM)} m méně než 2 uzly na straně: mřížka torusu se nedá postavit.";
        if (p.PasProlnutiM > 65536) return $"PasProlnutiM {F(p.PasProlnutiM, "0")} m: svět planety se staví s rozměrem planeta + pás, takže tak velký pás zdrží stavbu o řády (zkouška: pás 10⁶ m trval přes 28 s). Náhled se nepočítá.";
        if (p.KrokuCasu > 400) return $"KrokuCasu {p.KrokuCasu}: každý krok znovu vyplní, nasměruje a spočte povodí celé mřížky; 1000 kroků trvalo v náhledu přes 2 s (editor povolí nejvýš 200). Náhled se nepočítá.";
        if (p.EpsilonVyplneM <= 0) upoz.Add($"EpsilonVyplneM {F(p.EpsilonVyplneM)} ≤ 0: vyplněná jezera jsou dokonale rovná, takže z nich D8 nenajde spád k odtoku a voda dál neteče. V náhledu to zruší koryta (zkouška: 104 → 0 uzlů koryta). Editor povolí 0–0,1.");
        if (p.K <= 0 || p.KrokuCasu <= 0 || p.DtRoku <= 0 || p.MaxEroseM <= 0) upoz.Add("K, počet kroků, délka kroku nebo MaxEroseM je ≤ 0: stream power nic neodebere (záporné K by terén zvedalo, ale výsledek se ořízne na podklad), eroze je nulová.");
        if (p.MaxEroseM < 0) upoz.Add("MaxEroseM < 0: strop eroze by v kroku zvedl terén nad podklad; výsledná výška se ale ořízne na podklad, takže eroze je 0 (ovlivní jen vyplnění a směrování).");
        if (p.Srazky <= 0) upoz.Add("Srazky ≤ 0: plocha povodí je všude 0, takže nevznikne žádné koryto, žádný tok ani vodník a eroze je nulová.");
        if (p.AKritM2 <= 0) upoz.Add("AKritM2 ≤ 0: každý uzel (i moře) má plochu povodí ≥ prahu, takže celá mřížka je koryto.");
        if (!new[] { "bilinearni", "catmullrom", "bspline" }.Contains(p.InterpolaceE.ToLowerInvariant())) upoz.Add($"InterpolaceE „{p.InterpolaceE}“ kód nezná: ErozeSvetaFn.Rozpoznej ji potichu bere jako bilinearni (editor nabízí jen tři volby).");
        if (p.M >= 1) upoz.Add("M ≥ 1: eroze roste s plochou povodí tak rychle, že se v referenčním kuse jezera vyhloubí do odtoku; hodnoty kolem 0,5 jsou ve skutečné práci (editor 0,1–1).");
        return null;
    }

    static Ref Mini(ParametryEroze pe, DataSveta d)
    {
        double krok = pe.KrokM, sx = NX * krok, sy = NY * krok, wz = pe.PasProlnutiM, w = Math.Clamp(wz, 0, 0.25 * Math.Min(sx, sy));
        var peM = pe with { PlanetaXM = sx, PlanetaYM = sy, PasProlnutiM = w };
        lock (Zam)
        {
            string ks = $"{krok}|{w}";
            if (_svet is null || _kSvet != ks)
            {
                var pp = new ParametrySveta { Seed = Seed, VseKrok06 = true, KontinentuMin = 1, KontinentuMax = 1, StartBlok = new[] { (int)(sx / 2 / 128), (int)(sy / 2 / 128) } };
                _svet = ErozePlanety.SvetPlanety(pp, d, peM); _kSvet = ks; _kMapa = "";
            }
            string km = ks + "|" + peM.Kanonicky();
            if (_ref is null || _kMapa != km)
            {
                var sw = System.Diagnostics.Stopwatch.StartNew();
                var m = VypocetEroze.Spocti(ErozePlanety.Podklad(_svet, peM), peM, 1, out _);
                _ref = new Ref(_svet, peM, m, sw.ElapsedMilliseconds, wz, w); _kMapa = km; Vypoctu++;
            }
            return _ref with { Pe = peM };
        }
    }

    // ---------------------------------------------------------------- mapy z mapy eroze
    static byte[] Tridy(Ref r, Func<int, byte> trida)
    {
        var t = r.Mapa.T; var b = new byte[t.N];
        for (int j = 0; j < t.Ny; j++) for (int i = 0; i < t.Nx; i++) b[(t.Ny - 1 - j) * t.Nx + i] = trida(j * t.Nx + i);   // řádek 0 = nahoře = největší y
        return b;
    }
    static bool More(MapaEroze m, int k) => (m.Priznaky[k] & MapaEroze.Odtok) != 0;
    static (double lo, double hi) VyskaPevniny(MapaEroze m)
    {
        double lo = double.MaxValue, hi = double.MinValue;
        for (int k = 0; k < m.T.N; k++) if (!More(m, k)) { lo = Math.Min(lo, m.H0[k]); hi = Math.Max(hi, m.H0[k]); }
        return lo > hi ? (0, 1) : (lo, Math.Max(hi, lo + 1e-6));
    }
    static byte Stupen(double h, double lo, double hi, int n) => (byte)Math.Clamp((int)((h - lo) / (hi - lo) * n), 0, n - 1);
    static readonly uint[] Zeme = { 0x6F9B54, 0x8DB360, 0xB3C06B, 0xCDBE74, 0xB8976A, 0x9B7B5B };
    static SchemaPanel Mapa(Ref r, string nadpis, SchemaRastr rastr, IEnumerable<SchemaBod>? body = null, IEnumerable<SchemaCara>? cary = null)
    {
        var t = r.Mapa.T; double sx = t.Nx * t.Krok, sy = t.Ny * t.Krok;
        return new SchemaPanel(nadpis, "x (m)", "y (m)", 0, sx, 0, sy) { Rastr = rastr, StejneMeritko = true, Vyska = 215, Body = (body ?? Array.Empty<SchemaBod>()).ToList(), Cary = (cary ?? Array.Empty<SchemaCara>()).ToList(), Pozn = PoznMini };
    }
    static SchemaRastr RastrVysky(Ref r, bool jezera)
    {
        var m = r.Mapa; var (lo, hi) = VyskaPevniny(m);
        var b = Tridy(r, k => More(m, k) ? (byte)0 : jezera && (m.Priznaky[k] & MapaEroze.Jezero) != 0 ? (byte)1 : (byte)(2 + Stupen(m.H0[k], lo, hi, 6)));
        var pal = new uint[] { 0x1F5E96, 0x4FB3E8 }.Concat(Zeme).ToArray();
        var pop = new[] { "moře (odtok)", jezera ? "jezero (vyplněná prohlubeň)" : "", $"pevnina {F(lo, "0")}–{F(hi, "0")} m", "", "", "", "", "" };
        return new SchemaRastr(m.T.Nx, m.T.Ny, b, pal, pop);
    }
    static string Delka(double m) => m >= 1000 ? F(m / 1000, "0.0") + " km" : F(m, "0") + " m";
    static int Pocet(MapaEroze m, byte priznak) { int n = 0; for (int k = 0; k < m.T.N; k++) if ((m.Priznaky[k] & priznak) != 0) n++; return n; }

    static SchemaVysledek Chyba(string text, List<string> upoz) => new(Array.Empty<SchemaPanel>(), new[] { text }, upoz);

    // ---------------------------------------------------------------- 1. Planeta a mřížka
    public static SchemaVysledek Planeta(SadaParametru s, KontextSchemat k)
    {
        if (k.Data is null) return SchemaVysledek.Prazdny("Bez dat generátoru se svět planety nesestaví.");
        var p = Pe(s); var chyba = Kontrola(p, out var upoz); if (chyba is not null) return Chyba(chyba, upoz);
        int nx = p.Nx, ny = p.Ny; long n = (long)nx * ny;
        var r = Mini(p, k.Data);
        // šev: skutečný PeriodickyPodklad (svět bez moře, aby byl vidět terén; moře je věc M2)
        double w = Math.Max(0, p.PasProlnutiM), px = p.PlanetaXM, py = p.PlanetaYM;
        (SvetFn s, PeriodickyPodklad p) pl;
        lock (Zam)
        {
            string kp = $"{px}|{py}|{w}";
            if (_plan is null || _kPlan != kp)
            {
                var sv = new SvetFn(new ParametrySveta { Seed = Seed, VseKrok06 = false, SvetMaxM = Math.Max(4096, Math.Max(px, py) + w) }, k.Data);
                _plan = (sv, new PeriodickyPodklad(sv, px, py, w)); _kPlan = kp;
            }
            pl = _plan.Value;
        }
        double yy = 0.37 * py, rozsah = Math.Max(1.25 * w, 300); int body = 241;
        var xs = Osa(-rozsah, rozsah, body); var hp = new double[body]; var hs = new double[body];
        for (int i = 0; i < body; i++) { hp[i] = pl.p.Vyska(xs[i], yy); hs[i] = pl.s.Vyska(PeriodickyPodklad.Zabal(xs[i], px), yy); }
        double lo = Math.Min(hp.Min(), hs.Min()), hi = Math.Max(hp.Max(), hs.Max()), pad = Math.Max(1, 0.08 * (hi - lo));
        var seam = new SchemaPanel($"Šev planety (y = {F(yy, "0")} m): výška přes okraj mapy – PeriodickyPodklad vs. surová funkce světa", "x od švu (m; vlevo je konec mapy)", "výška (m)", -rozsah, rozsah, lo - pad, hi + pad)
        {
            Serie = new[] { new SchemaSerie("surová funkce světa (skok na švu)", xs, hs, 0xE07A5F, Tloustka: 1.5f), new SchemaSerie("PeriodickyPodklad (pás prolnutí)", xs, hp, 0x5FB3E8) },
            Cary = new[] { new SchemaCara(true, 0, "šev", 0xFFFFFF), new SchemaCara(true, w, "konec pásu", 0xE0C050) }, Vyska = 185,
            Pozn = "Funkce světa sama periodická není (na okraji mapy má skok). V pásu šířky PasProlnutiM za švem se míchá výška s protější stranou váhou 1 − smoothstep. Svět bez moře, planeta ze zadaných rozměrů."
        };
        var mapa = Mapa(r, $"Výřez podkladu mini planety: {NX} × {NY} uzlů po {F(p.KrokM)} m, moře = odtok", RastrVysky(r, false), null,
            r.WPlati > 0 ? new[] { new SchemaCara(true, r.WPlati, "pás", 0xE0C050), new SchemaCara(true, NX * p.KrokM - r.WPlati, "pás", 0xE0C050) } : null);
        var souhrn = new List<string>
        {
            $"Mřížka: {nx} × {ny} uzlů = {F(n, "#,##0")} (krok {F(p.KrokM)} m); paměť mapy ≈ {F(n * 18.0 / 1e6, "0.0")} MB (čtyři pole po 4 B + 2 B příznaky na uzel).",
            Zadano("Šířka planety", p.PlanetaXM, nx * p.KrokM, "m", "planeta se zaokrouhlí na celé uzly: Nx = round(PlanetaXM / KrokM)", 1e-9, "0"),
            Zadano("Výška planety", p.PlanetaYM, ny * p.KrokM, "m", "stejné zaokrouhlení: Ny = round(PlanetaYM / KrokM)", 1e-9, "0"),
            "Mřížka je torus: uzel (i, j) leží v (i·krok, j·krok) a sousedé se na okrajích zabalují; D8 používá osm sousedů.",
            Zadano("Pás prolnutí v náhledu mini planety", r.WZadano, r.WPlati, "m", "nejvýš čtvrtina menšího rozměru výřezu", 1e-9, "0"),
            $"Výpočet mini planety ({NX * NY} uzlů) trval {r.Ms} ms; podle počtu uzlů to vychází na celou planetu zhruba {F(r.Ms * n / (double)(NX * NY) / 1000.0, "0")} s (hrubý odhad, ne měření).",
        };
        if (n > 20_000_000) upoz.Add($"{F(n, "#,##0")} uzlů je přes 20 milionů (paměť stovky MB, sekvenční priority-flood a akumulace na celé mřížce): generování bude velmi dlouhé.");
        if (p.PasProlnutiM < 0) upoz.Add("PasProlnutiM < 0: kód bere záporný pás jako žádný (podmínka xs < W nikdy neplatí), šev zůstane nespojitý.");
        else if (p.PasProlnutiM == 0) upoz.Add("PasProlnutiM = 0: žádné prolnutí, funkce světa na švu skočí a eroze má na švu hranu.");
        else if (p.PasProlnutiM > 0.5 * Math.Min(px, py)) upoz.Add("PasProlnutiM je větší než polovina menšího rozměru planety: pás se překrývá s protější stranou.");
        return new SchemaVysledek(new[] { seam, mapa }, souhrn, upoz);
    }

    // ---------------------------------------------------------------- 2. Odtok a srážky
    public static SchemaVysledek Odtok(SadaParametru s, KontextSchemat k)
    {
        if (k.Data is null) return SchemaVysledek.Prazdny("Bez dat generátoru se svět planety nesestaví.");
        var p = Pe(s); var chyba = Kontrola(p, out var upoz); if (chyba is not null) return Chyba(chyba, upoz);
        var r = Mini(p, k.Data); var m = r.Mapa; var t = m.T; double cell = t.Krok * t.Krok;
        var h1 = Mapa(r, "Odtok (moře) a jezera po výplni prohlubní (PriorityFlood s ε)", RastrVysky(r, true));
        var bA = Tridy(r, q => More(m, q) ? (byte)0 : (byte)(1 + (m.A[q] / cell < 2 ? 0 : m.A[q] / cell < 5 ? 1 : m.A[q] / cell < 20 ? 2 : m.A[q] / cell < 100 ? 3 : m.A[q] / cell < 500 ? 4 : 5)));
        var pal = new uint[] { 0x1F5E96, 0xE3EEF8, 0xBBD7EE, 0x8FBFE6, 0x5E9FD8, 0x3478BE, 0x1B4F95 };
        var pop = new[] { "moře (odtok)", "povodí < 2 uzly", "2–5 uzlů", "5–20 uzlů", "20–100 uzlů", "100–500 uzlů", "≥ 500 uzlů" };
        var h2 = Mapa(r, $"Plocha povodí A po směrování D8 (uzly povodí = A / {F(cell, "0")} m², násobeno Srazky)", new SchemaRastr(t.Nx, t.Ny, bA, pal, pop));
        int nMore = Pocet(m, MapaEroze.Odtok), nJez = Pocet(m, MapaEroze.Jezero), nPev = t.N - nMore;
        double maxVyp = 0; for (int q = 0; q < t.N; q++) if ((m.Priznaky[q] & MapaEroze.Jezero) != 0) maxVyp = Math.Max(maxVyp, m.Vypln[q] - m.H[q]);
        double aMax = m.A.Max();
        var sl = new SchemaPanel("Odtok, jezera a voda v mini planetě", "", "", 0, 1, 0, 1)
        {
            Druh = DruhPanelu.Sloupce, MaxSloupce = Math.Max(1, Math.Max(nMore, nPev)),
            Sloupce = new[]
            {
                new SchemaSloupec("uzly odtoku (moře)", nMore, 0x1F5E96, null, $"{nMore} z {t.N} ({F(100.0 * nMore / t.N, "0.0")} %)"),
                new SchemaSloupec("pevnina", nPev, 0x7FB069, null, $"{nPev}"),
                new SchemaSloupec("z toho jezera (vyplněné prohlubně)", nJez, 0x4FB3E8, null, $"{nJez} uzlů, výplň do {F(maxVyp, "0.0")} m"),
            }, Vyska = 100
        };
        var souhrn = new List<string>
        {
            $"Odtok v náhledu je moře (OdtokMore): {nMore} z {t.N} uzlů ({F(100.0 * nMore / t.N, "0.0")} %). OdtokPodil = {F(p.OdtokPodil * 100, "0.##")} % se nepoužije, kód ho čte jen u světa bez moře, ke kterému se M4 nedostane (VseKrok06 moře vždy staví).",
            $"Srazky = {F(p.Srazky)}: každý uzel přispívá plochou {F(cell, "0")} m² × {F(p.Srazky)}; největší A na pevnině je {F(aMax / 1e6, "0.00")} km². Součet A v koncových uzlech toku je {F(m.A.Where((_, q) => m.Prijemce[q] < 0).Sum(x => (double)x) / 1e6, "0.00")} km² = všechny uzly × buňka × Srazky (voda se po cestě neztrácí, mizí až v odtoku).",
            $"Jezera (bezodtoká místa) vyplní PriorityFlood na hladinu přetoku s převýšením ε = {F(p.EpsilonVyplneM, "0.####")} m: {nJez} uzlů, nejhlubší výplň {F(maxVyp, "0.0")} m. Uvnitř jezera se neerodovalo ani neukládalo.",
        };
        upoz.Add("OdtokPodil se nepoužije: M4 běží jen s VseKrok06, ten vždy staví moře a odtokem je pak moře (OdtokMore), ne nejnižší podíl buněk (Odtoky). Zkouška: 0 % i 100 % dají stejnou mapu.");
        return new SchemaVysledek(new[] { h1, h2, sl }, souhrn, upoz);
    }

    // ---------------------------------------------------------------- 3. Stream power
    static List<int> HlavniTok(MapaEroze m)
    {
        var t = m.T; var toky = SitToku.Toky(m); int start;
        if (toky.Count > 0) start = toky.OrderByDescending(x => x.DelkaM).ThenBy(x => x.Pramen).First().Pramen;
        else { start = -1; double hh = double.MinValue; for (int q = 0; q < t.N; q++) if (!More(m, q) && m.H0[q] > hh) { hh = m.H0[q]; start = q; } }
        var cesta = new List<int>(); int u = start;
        while (u >= 0 && cesta.Count <= t.N) { cesta.Add(u); int d = m.Prijemce[u]; if (d < 0) break; u = t.Soused(u, d); }
        return cesta;
    }

    public static SchemaVysledek StreamPowerSchema(SadaParametru s, KontextSchemat k)
    {
        if (k.Data is null) return SchemaVysledek.Prazdny("Bez dat generátoru se svět planety nesestaví.");
        var p = Pe(s); var chyba = Kontrola(p, out var upoz); if (chyba is not null) return Chyba(chyba, upoz);
        var r = Mini(p, k.Data); var m = r.Mapa; var t = m.T; double cap = p.MaxEroseM;
        var bE = Tridy(r, q => More(m, q) ? (byte)0 : (byte)(1 + (cap > 0 && m.E(q) >= cap - 0.005 ? 6 : m.E(q) < 0.05 ? 0 : m.E(q) < 1 ? 1 : m.E(q) < 3 ? 2 : m.E(q) < 8 ? 3 : m.E(q) < 15 ? 4 : 5)));
        var pal = new uint[] { 0x1F5E96, 0xE9E4D4, 0xF3D9A4, 0xE9B26B, 0xD9803F, 0xB8501F, 0x8A2E10, 0x4A0F2E };
        var pop = new[] { "moře (odtok)", "eroze < 0,05 m", "do 1 m", "1–3 m", "3–8 m", "8–15 m", "15 m až strop", $"na stropu MaxEroseM ({F(cap)} m)" };
        var h1 = Mapa(r, "Hloubka eroze E = podklad − erodovaná výška (stream power po všech krocích)", new SchemaRastr(t.Nx, t.Ny, bE, pal, pop));
        var cesta = HlavniTok(m); double l = 0; var xs = new double[cesta.Count]; var h0 = new double[cesta.Count]; var hh = new double[cesta.Count]; var vv = new double[cesta.Count];
        for (int i = 0; i < cesta.Count; i++)
        {
            if (i > 0) { int d = m.Prijemce[cesta[i - 1]]; l += Torus.Delka[d] * t.Krok; }
            xs[i] = l; h0[i] = m.H0[cesta[i]]; hh[i] = m.H[cesta[i]]; vv[i] = m.Vypln[cesta[i]];
        }
        double ylo = hh.Min() - 2, yhi = h0.Max() + 2;
        var h2 = new SchemaPanel($"Podélný profil nejdelšího toku ({cesta.Count} uzlů, {Delka(l)}): podklad × po erozi", "vzdálenost po toku (m)", "výška (m)", 0, Math.Max(l, 1), ylo, yhi)
        {
            Serie = new[] { new SchemaSerie("podklad H0", xs, h0, 0xB8976A), new SchemaSerie("po erozi H", xs, hh, 0x5FB3E8), new SchemaSerie("vyplněný povrch (jezera)", xs, vv, 0xE0C050, true, 1.2f) }, Vyska = 160,
            Pozn = "Tok je skutečná cesta po příjemcích D8 z největšího toku SitToku.Toky (bez toků: z nejvyššího uzlu). Eroze řeže nejvíc dole, kde je největší plocha povodí."
        };
        double aMax = m.A.Where((_, q) => !More(m, q)).DefaultIfEmpty(0).Max(); int na = 60; var ak = Osa(0, Math.Max(aMax, 1e5), na); var f = new double[na]; var fk = new double[na];
        for (int i = 0; i < na; i++) { double ff = p.K * p.DtRoku * Math.Pow(ak[i], p.M) / t.Krok; f[i] = ff; fk[i] = ff / (1 + ff); }
        var akm = ak.Select(a => a / 1e6).ToArray();
        var h3 = new SchemaPanel("Jeden krok stream power: F = K · dt · A^m / L (L = krok mřížky) a podíl vyrovnání k příjemci F / (1 + F)", "plocha povodí A (km²)", "F, F/(1+F)", 0, akm[^1], 0, Math.Max(1, Math.Min(2, f.Max() * 1.05)))
        {
            Serie = new[] { new SchemaSerie("F", akm, f, 0xE0C050), new SchemaSerie("F / (1 + F): h ← (h + F·h_příjemce) / (1 + F)", akm, fk, 0x5FB3E8) },
            Cary = new[] { new SchemaCara(true, p.AKritM2 / 1e6, "AKritM2", 0xAAAAAA) }, Vyska = 150,
            Pozn = "Vzorec je z StreamPower.Krok (Braun & Willett 2013, n = 1, implicitně). Hodnoty F platí pro přímý sousední uzel; po úhlopříčce je L = √2 · krok."
        };
        double emax = 0, esum = 0; int nCap = 0;
        for (int q = 0; q < t.N; q++) if (!More(m, q)) { double e = m.E(q); emax = Math.Max(emax, e); esum += e; if (cap > 0 && e >= cap - 0.005) nCap++; }
        int nPev = t.N - Pocet(m, MapaEroze.Odtok); double roky = p.KrokuCasu * p.DtRoku;
        var souhrn = new List<string>
        {
            $"Čas eroze: {p.KrokuCasu} kroků × {F(p.DtRoku, "0")} let = {F(roky, "0")} let; K · čas = {F(p.K * roky, "0.####")}.",
            $"Největší eroze v kuse {F(emax, "0.00")} m, průměr na pevnině {F(nPev > 0 ? esum / nPev : 0, "0.000")} m, objem {F(esum * t.Krok * t.Krok, "0")} m³; na stropu MaxEroseM ({F(cap)} m) je {nCap} uzlů.",
            "Eroze jen odebírá: žádné zvedání ani ukládání; v jezeře (příjemce stejně vysoko) se neerodovalo. Součet po krocích nikdy nepřekročí MaxEroseM pod podklad.",
            $"Exponent m = {F(p.M)}: A^m roste pomaleji než A, takže velké řeky řežou jen o málo víc než malé; m ≥ 1 vede ke strmému zahloubení velkých toků.",
        };
        return new SchemaVysledek(new[] { h1, h2, h3 }, souhrn, upoz);
    }

    // ---------------------------------------------------------------- 4. Toky a vodníci
    public static SchemaVysledek Toky(SadaParametru s, KontextSchemat k)
    {
        if (k.Data is null) return SchemaVysledek.Prazdny("Bez dat generátoru se svět planety nesestaví.");
        var p = Pe(s); var chyba = Kontrola(p, out var upoz); if (chyba is not null) return Chyba(chyba, upoz);
        var r = Mini(p, k.Data); var m = r.Mapa; var t = m.T; double cell = t.Krok * t.Krok;
        var vod = Vodnici.Najdi(m, r.Svet, p); var toky = SitToku.Toky(m);
        var b = Tridy(r, q => More(m, q) ? (byte)0 : (m.Priznaky[q] & MapaEroze.PramenToku) != 0 ? (byte)4 : (m.Priznaky[q] & MapaEroze.Koryto) != 0 ? (byte)3 : (m.Priznaky[q] & MapaEroze.Jezero) != 0 ? (byte)2 : (byte)1);
        var rastr = new SchemaRastr(t.Nx, t.Ny, b, new uint[] { 0x1F5E96, 0xA8B890, 0x4FB3E8, 0x2E5FD0, 0xF0A030 }, new[] { "moře", "pevnina", "jezero", "koryto (A ≥ AKritM2)", "pramen toku (hlava koryta)" });
        var body = vod.Select(v => new SchemaBod($"vodník {F(v.QLs, "0.0")} l/s", v.X + t.Krok / 2, v.Y + t.Krok / 2, 0xFFFFFF, 5f));
        var h1 = Mapa(r, "Říční síť: koryta, prameny toků a vodníci (Vodnici.Najdi)", rastr, body);
        // rozdělení ploch povodí
        var pevn = Enumerable.Range(0, t.N).Where(q => !More(m, q)).Select(q => (double)m.A[q]).OrderBy(x => x).ToArray();
        int pts = 50; double amin = Math.Max(cell * 0.5, 1), amax = Math.Max(pevn.Length > 0 ? pevn[^1] : amin * 10, amin * 10);
        var lx = Osa(Math.Log10(amin), Math.Log10(amax), pts); var cy = new double[pts];
        for (int i = 0; i < pts; i++) { double lim = Math.Pow(10, lx[i]); int idx = Array.BinarySearch(pevn, lim); if (idx < 0) idx = ~idx; else while (idx > 0 && pevn[idx - 1] >= lim) idx--; cy[i] = pevn.Length - idx; }
        double ymax = Math.Max(1, cy.Max());
        var h2 = new SchemaPanel("Kolik uzlů pevniny má plochu povodí aspoň A (prahem je AKritM2)", "log₁₀ A (m²)", "počet uzlů", lx[0], lx[^1], 0, ymax * 1.05)
        {
            Serie = new[] { new SchemaSerie("uzly s A ≥ x", lx, cy, 0x5FB3E8) },
            Cary = new[] { new SchemaCara(true, Math.Log10(Math.Max(p.AKritM2, 1e-9)), $"AKritM2 {F(p.AKritM2, "0")}", 0xE0C050) }, Vyska = 150,
            Pozn = "Koryto je každý uzel s A ≥ AKritM2 (SitToku.Oznac); A je v m² a obsahuje násobek Srazky."
        };
        var hlavy = Enumerable.Range(0, t.N).Where(q => (m.Priznaky[q] & MapaEroze.PramenToku) != 0).OrderByDescending(q => m.A[q]).ThenBy(q => q).Take(10).ToList();
        var vybrane = vod.Select(v => v.Uzel).ToHashSet();
        var sl = new List<SchemaSloupec>();
        foreach (int q in hlavy)
        {
            var (x, y) = t.Poloha(q); double w = Vodnici.VahaKopcu(r.Svet, x, y), ql = m.A[q] / 1e6 * p.SpecifickyOdtokLsKm2; bool ano = vybrane.Contains(q);
            sl.Add(new SchemaSloupec($"pramen ({q % t.Nx}, {q / t.Nx})", w, ano ? 0x6BBE6Bu : 0x8A8A8Au, null, $"váha kopce {F(w)} · Q {F(ql, "0.0")} l/s · {(ano ? "vodník" : "bez vodníka")}"));
        }
        sl.Add(new SchemaSloupec("práh VodnikVahaKopcu", p.VodnikVahaKopcu, 0xE0C050, null, F(p.VodnikVahaKopcu)));
        var h3 = new SchemaPanel("Prameny toků: váha kopce (součet vah pahorkatiny, hornatiny a sopečné oblasti) a práh pro vodníka", "", "", 0, 1, 0, 1) { Druh = DruhPanelu.Sloupce, MaxSloupce = Math.Max(1, p.VodnikVahaKopcu), Sloupce = sl, Vyska = 40 + 22 * sl.Count };
        double delka = SitToku.DelkaKoryt(m); int nKor = Pocet(m, MapaEroze.Koryto), nPram = Pocet(m, MapaEroze.PramenToku);
        var souhrn = new List<string>
        {
            $"Koryto: {nKor} uzlů, celkem {Delka(delka)} (SitToku.DelkaKoryt); toků od pramene po soutok nebo odtok {toky.Count}, pramenů toků {nPram}, vodníků {vod.Count}.",
            $"AKritM2 = {F(p.AKritM2, "0")} m² odpovídá aspoň {F(Math.Ceiling(p.AKritM2 / (cell * Math.Max(p.Srazky, 1e-9))), "0")} uzlům povodí (jeden uzel {F(cell, "0")} m² × Srazky {F(p.Srazky)}).",
            $"Vodník = pramen toku v kopcích: Q = plocha povodí (km²) × SpecifickyOdtokLsKm2 ({F(p.SpecifickyOdtokLsKm2)} l/s/km²); největší Q v náhledu {F(vod.Select(v => v.QLs).DefaultIfEmpty(0).Max(), "0.0")} l/s.",
            "V generátoru s klimatem (výchozí) bere vodníky HydrologieKlimatu.Vodnici z hlav aktivní sítě podle klimatického odtoku (plocha A_k vážená odtokem w); parametry AKritM2, SpecifickyOdtokLsKm2 a VodnikVahaKopcu platí stejně, náhled ale ukazuje síť z mapy eroze (krok 6).",
        };
        if (vod.Count == 0) upoz.Add(nPram == 0 ? "V referenčním kuse není žádný pramen toku (koryto vůbec nevzniká): snižte AKritM2 nebo zvyšte Srazky." : "Žádný pramen toku v referenčním kuse nemá váhu kopce nad prahem VodnikVahaKopcu, takže nevznikl vodník.");
        return new SchemaVysledek(new[] { h1, h2, h3 }, souhrn, upoz);
    }

    // ---------------------------------------------------------------- 5. Koryto
    public static SchemaVysledek Koryto(SadaParametru s, KontextSchemat k)
    {
        if (k.Data is null) return SchemaVysledek.Prazdny("Bez dat generátoru se svět planety nesestaví.");
        var p = Pe(s); var chyba = Kontrola(p, out var upoz); if (chyba is not null) return Chyba(chyba, upoz);
        var r = Mini(p, k.Data); var m = r.Mapa; var t = m.T;
        var ef = new ErozeSvetaFn(m, p);
        var kor = Enumerable.Range(0, t.N).Where(q => (m.Priznaky[q] & MapaEroze.Koryto) != 0 && m.Prijemce[q] >= 0 && !More(m, q)).OrderBy(q => m.A[q]).ThenBy(q => q).ToList();
        var panely = new List<SchemaPanel>(); var souhrn = new List<string>();
        double qMax = 5;
        if (kor.Count > 0)
        {
            qMax = Math.Max(0.5, ef.Prutok(kor[^1]) / 1000.0);
            var vyber = new[] { kor[0], kor[kor.Count / 2], kor[^1] }.Distinct().ToList(); var serie = new List<SchemaSerie>(); uint[] bar = { 0x8FBFE6, 0x5E9FD8, 0x2E5FD0 };
            double rozsah = 1.2 * t.Krok; int pts = 121; var tt = Osa(-rozsah, rozsah, pts); double dmax = 0.5;
            for (int vi = 0; vi < vyber.Count; vi++)
            {
                int q = vyber[vi]; var (x, y) = t.Poloha(q); int dir = m.Prijemce[q]; double dx = Torus.Dx[dir], dy = Torus.Dy[dir], len = Math.Sqrt(dx * dx + dy * dy), nxv = -dy / len, nyv = dx / len;
                var yv = new double[pts]; for (int i = 0; i < pts; i++) { yv[i] = -ef.Koryto(x + nxv * tt[i], y + nyv * tt[i]); dmax = Math.Max(dmax, -yv[i]); }
                double qq = ef.Prutok(q) / 1000.0; var (sir, hl) = ErozeSvetaFn.Rozmer(p, qq, t.Krok);
                serie.Add(new SchemaSerie($"Q = {F(qq, "0.00")} m³/s (w {F(sir, "0.0")} m, d {F(hl, "0.00")} m)", tt, yv, bar[Math.Min(vi, 2)]));
            }
            panely.Add(new SchemaPanel($"Příčný řez korytem kolmo na tok v uzlech s nejmenším, středním a největším průtokem (ErozeSvetaFn.Koryto)", "vzdálenost od osy (m)", "zahloubení (m)", -rozsah, rozsah, -dmax * 1.15, 0.05) { Serie = serie, Vyska = 170, Pozn = "Profil d·(1 − t²)², t = vzdálenost / (w/2); mezi uzlem a příjemcem se šířka a hloubka plynule mění, přes úseky se bere maximum." });
        }
        else upoz.Add("V referenčním kuse není žádné koryto (A < AKritM2 všude): řez korytem nelze ukázat. Snižte AKritM2 nebo zvyšte Srazky v bloku Toky a vodníci.");
        int nq = 60; var qs = Osa(0.001, Math.Max(qMax * 1.5, 1), nq); var ws = new double[nq]; var ds = new double[nq];
        for (int i = 0; i < nq; i++) { var (sir, hl) = ErozeSvetaFn.Rozmer(p, qs[i], t.Krok); ws[i] = sir; ds[i] = hl; }
        panely.Add(new SchemaPanel("Šířka a hloubka koryta podle průtoku: w = a·Q^0,5 (nejméně min, nejvíc krok), d = c·Q^0,4 (nejvíc max)", "průtok Q (m³/s)", "m", qs[0], qs[^1], 0, Math.Max(1.0, Math.Max(ws.Max(), ds.Max()) * 1.1))
        {
            Serie = new[] { new SchemaSerie("šířka w", qs, ws, 0xE0C050), new SchemaSerie("hloubka d", qs, ds, 0x5FB3E8) },
            Cary = kor.Count > 0 ? new[] { new SchemaCara(true, qMax, "největší tok v náhledu", 0xAAAAAA) } : Array.Empty<SchemaCara>(), Vyska = 160,
            Pozn = $"Vzorec je ErozeSvetaFn.Rozmer (stejný jako v konstruktoru). Šířka je shora omezena krokem mřížky ({F(t.Krok)} m), protože polovina šířky nesmí přesáhnout dosah sousedních uzlů."
        });
        // interpolace E
        int ik = -1; double best = -1; for (int q = 0; q < t.N; q++) if (!More(m, q) && m.E(q) > best) { best = m.E(q); ik = q; }
        var interp = new[] { ("bilinearni", 0x8FBFE6u), ("catmullrom", 0xE0C050u), ("bspline", 0xE07A5Fu) };
        if (ik >= 0 && best > 0)
        {
            int i0 = ik % t.Nx, j0 = ik / t.Nx; int span = 4; int pts = 161; var xs = Osa((i0 - span) * t.Krok, (i0 + span) * t.Krok, pts); double y = j0 * t.Krok;
            var ser = new List<SchemaSerie>(); double emax = best;
            foreach (var (nm, bc) in interp)
            {
                var e2 = new ErozeSvetaFn(m, p with { InterpolaceE = nm }); var yv = xs.Select(x => e2.ErozeE(x, y)).ToArray(); emax = Math.Max(emax, yv.Max());
                ser.Add(new SchemaSerie(nm, xs, yv, bc, nm != p.InterpolaceE.ToLowerInvariant(), nm == p.InterpolaceE.ToLowerInvariant() ? 2.6f : 1.4f));
            }
            var bd = Enumerable.Range(-span, 2 * span + 1).Select(d => new SchemaBod(d == 0 ? "uzel (max E)" : "", (i0 + d) * t.Krok, m.E(t.K(i0 + d, j0)), 0xFFFFFF, 4f)).ToList();
            panely.Add(new SchemaPanel($"Hloubka eroze E mezi uzly v řadě y = {F(y, "0")} m (kolem uzlu s největší erozí): tři interpolace", "x (m)", "E (m)", xs[0], xs[^1], 0, emax * 1.15) { Serie = ser, Body = bd, Vyska = 160, Pozn = "Platná interpolace je tučná. Bilineární je lomená čára; Catmull-Rom prochází uzly (a může překmitnout pod nulu, kód ořízne); B-spline je hladší, ale uzly neprotíná." });
        }
        double q1 = qMax; var (s1, h1) = ErozeSvetaFn.Rozmer(p, q1, t.Krok);
        souhrn.Add($"Pro největší tok v náhledu (Q = {F(qMax, "0.00")} m³/s) je šířka {F(s1, "0.0")} m a hloubka {F(h1, "0.00")} m.");
        souhrn.Add(Zadano("Nejmenší šířka koryta", p.KorytoMinSirkaM, Math.Min(t.Krok, Math.Max(p.KorytoMinSirkaM, 0)), "m", "šířka nesmí přesáhnout krok mřížky", 1e-9));
        souhrn.Add($"Platná interpolace E: {(new[] { "bilinearni", "catmullrom", "bspline" }.Contains(p.InterpolaceE.ToLowerInvariant()) ? p.InterpolaceE.ToLowerInvariant() : "bilinearni (neznámá hodnota)")}.");
        souhrn.Add("Koryto zahlubuje povrch jen při generování jemného detailu (ErozeSvetaFn.Hloubka = E + koryto); mapu eroze ani síť toků nemění, proto parametry koryta nejsou v klíči keše mapy.");
        if (p.KorytoMinSirkaM > t.Krok) upoz.Add($"KorytoMinSirkaM {F(p.KorytoMinSirkaM)} m je větší než krok mřížky {F(t.Krok)} m: platí krok, šířka koryta se shora omezí.");
        if (p.KorytoA < 0 || p.KorytoC < 0) upoz.Add("KorytoA nebo KorytoC < 0: šířka se zvedne na nejmenší šířku a hloubka je záporná (Math.Min s maximem), koryto by terén zvyšovalo.");
        if (p.KorytoMaxHloubkaM <= 0) upoz.Add("KorytoMaxHloubkaM ≤ 0: nulová hloubka znamená, že koryto nic neodebere (koryta se z hloubky nevyhloubí).");
        return new SchemaVysledek(panely, souhrn, upoz);
    }
}
