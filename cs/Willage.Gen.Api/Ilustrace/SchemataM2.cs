using Willage.Gen.Schema;
using Willage.Gen.Svet;
using static Willage.Gen.Api.Ilustrace.SchemaPomocnik;

namespace Willage.Gen.Api.Ilustrace;

/// <summary>
/// Gen-UI 10 (M2 Moře a kontinenty): funkční schémata pěti bloků nad SKUTEČNÝMI třídami <see cref="MaskaPevniny"/>, <see cref="MoreSklon"/> a <see cref="Panve"/>.
/// Referenční „kus“ je celá planeta z parametrů (31 360 × 15 616 m, seed 49 jako u M1), ne generovaný svět; start je ve výchozím bloku 14, 14.
/// Výpočet masky je dražší než u M1 (kvantil na mřížce, Dijkstra), proto se těžké hodnoty parametrů odhadnou a při přehnané ceně se náhled nepočítá.
/// </summary>
public static class SchemataM2
{
    public const long Seed = SopkaRez.ReferencniSeed;
    const int MapaX = 128, MapaY = 64;
    const string PoznPlaneta = "Náhled je celá planeta (torus 31 360 × 15 616 m, seed 49), ne generovaný svět: kód masky a moře běží stejný jako při generování; šev planety je na okrajích mapy.";
    static readonly uint[] PaletaMapy = { 0x1F5E96, 0x7FB069, 0xC9B458 };

    static ParametrySveta Sv(SadaParametru s) { var p = ((ParametrySveta)s.Objekt("ParametrySveta")).Kopie(); p.Seed = Seed; return p; }

    /// <summary>Odhad ceny (násobky výchozího výpočtu): kvantil masky ≈ (X/MrizkaPrahuM)(Y/MrizkaPrahuM)·vln·14, vzdálenost k moři ≈ (X/MrizkaVzdalenostiM)(Y/MrizkaVzdalenostiM)·vln.</summary>
    static string? Kontrola(ParametrySveta p, bool more, out List<string> upoz)
    {
        upoz = new List<string>();
        if (p.KontinentuMin > p.KontinentuMax) return $"KontinentuMin ({p.KontinentuMin}) je větší než KontinentuMax ({p.KontinentuMax}): kód volá Math.Clamp(n, min, max), který v takovém případě skončí chybou; generování světa by spadlo. Náhled se nepočítá.";
        if (p.KontinentuMin < 1) upoz.Add($"KontinentuMin {p.KontinentuMin} < 1: kód počet kontinentů losuje i od {p.KontinentuMin}; bez kontinentů je maska jen vzdálenost od švu, takže planeta je jedna velká pevnina s mořem jen na švu (kód to nehlídá).");
        if (p.SumVln < 1 || p.WarpVln < 1) upoz.Add("SumVln nebo WarpVln je menší než 1: příslušný šum se vůbec nepoužije (nulový počet vln), hranice jsou hladké.");
        if (p.KontinentVelikost <= 0) upoz.Add("KontinentVelikost ≤ 0: vzdálenost se dělí nulou (nebo zápornou velikostí), tanh dává ±1 a tvar kontinentů je jen ze šumu a švu. Kód to nehlídá.");
        if (p.SumLambdaMinM <= 0 || p.WarpLambdaMinM <= 0 || p.SumLambdaMaxM <= 0 || p.SevZvlneniLambdaMinM <= 0 || p.SevZvlneniLambdaMaxM <= 0) upoz.Add("Některá vlnová délka šumu je ≤ 0: kód ji dává do mocniny a podílu, výsledný šum je nesmyslný (vlnová čísla přetečou). Kód to nehlídá.");
        if (p.MrizkaPrahuM < 8 || (more && p.MrizkaVzdalenostiM < 8)) return "Mřížka prahu nebo vzdáleností je menší než 8 m: planeta by měla miliony uzlů (a při 0 m kód spadne na indexu pole). Náhled se nepočítá.";
        if (p.SumLambdaMinM <= 0 || p.WarpLambdaMinM <= 0 || p.SumLambdaMaxM <= 0 || p.SevZvlneniLambdaMinM <= 0 || p.SevZvlneniLambdaMaxM <= 0) return "Některá vlnová délka šumu je ≤ 0: kód ji dává do logaritmu a podílu, vyjde NaN. Náhled se nepočítá.";
        double vln = p.SumVln + 2.0 * p.WarpVln + 24;
        double cena = (p.PlanetaXM / p.MrizkaPrahuM) * (p.PlanetaYM / p.MrizkaPrahuM) * vln / (245.0 * 122 * 120) + (more ? (p.PlanetaXM / p.MrizkaVzdalenostiM) * (p.PlanetaYM / p.MrizkaVzdalenostiM) * vln / (490.0 * 244 * 120) : 0);
        if (cena > 6.0) return "Při těchto hodnotách (jemná mřížka a mnoho vln šumu) by výpočet na planetě trval příliš dlouho pro živý náhled. V generátoru poběží, jen pomalu. Náhled se nepočítá.";
        if (p.OstrovuPocet < 0) upoz.Add("OstrovuPocet < 0: kód bere záporný počet jako žádné ostrovy (podmínka p.OstrovuPocet > 0).");
        if (p.SevPrechodM <= 0) upoz.Add("SevPrechodM ≤ 0: smoothstep s nulovou šířkou je skok; tvrdý pás švu bude mít ostrý okraj.");
        return null;
    }

    sealed record Pl(ParametrySveta P, MaskaPevniny Maska, MoreSklon? More, HashSveta H);

    static Pl Sestav(ParametrySveta p, bool more)
    {
        var h = new HashSveta(Seed);
        if (more) { var m = new MoreSklon(p, Seed, h); return new Pl(p, m.Maska, m, h); }
        return new Pl(p, new MaskaPevniny(p, h), null, h);
    }

    static (double[] M, byte[] K) Mapa(Pl r, double x0, double y0, double dx, double dy, int w, int h, bool jenK = false)
    {
        var m = new double[w * h]; var k = new byte[w * h];
        Parallel.For(0, h, j => { for (int i = 0; i < w; i++) { double x = x0 + (i + 0.5) * dx, y = y0 + (h - 1 - j + 0.5) * dy; if (!jenK) m[j * w + i] = r.Maska.M(x, y); k[j * w + i] = (byte)(r.Maska.K(x, y) >= 0.5 ? 1 : 0); } });
        return (m, k);
    }


    static SchemaPanel MapaPlanety(Pl r, SchemaRastr rastr, IEnumerable<SchemaBod> body, string nadpis, string pozn = "") =>
        new(nadpis, "x (m)", "y (m)", 0, r.P.PlanetaXM, 0, r.P.PlanetaYM) { Rastr = rastr, Body = body.ToList(), Vyska = 215, Pozn = pozn };

    static SchemaRastr RastrPlanety(byte[] k, int w, int h) => new(w, h, k, PaletaMapy, new[] { "moře", "pevnina" });

    // ---------------- Kontinenty ----------------
    public static SchemaVysledek Kontinenty(SadaParametru s, KontextSchemat k)
    {
        var p = Sv(s); var chyba = Kontrola(p, false, out var upoz); if (chyba is not null) return new SchemaVysledek(Array.Empty<SchemaPanel>(), new[] { chyba }, upoz);
        var sw = System.Diagnostics.Stopwatch.StartNew(); var r = Sestav(p, false); var mk = r.Maska; long ms = sw.ElapsedMilliseconds;
        var (m, kk) = Mapa(r, 0, 0, p.PlanetaXM / MapaX, p.PlanetaYM / MapaY, MapaX, MapaY);
        var body = mk.StredyKontinentu.Select((c, i) => new SchemaBod($"K{i + 1}", c.X, c.Y, 0xFFFFFF, 5f)).Concat(mk.Ostrovy.Select(o => new SchemaBod("", o.X, o.Y, 0xFFB347, 3f))).Append(new SchemaBod("start", mk.StartX, mk.StartY, 0xFF4D4D, 5f));
        var p1 = MapaPlanety(r, RastrPlanety(kk, MapaX, MapaY), body, "Mapa pevniny planety z MaskaPevniny.K (bílé body = středy kontinentů, oranžové = ostrovy, červený = start)", PoznPlaneta);
        // distribuční funkce masky: práh je kvantil
        var sorted = (double[])m.Clone(); Array.Sort(sorted); int n = sorted.Length; var q = Osa(0, 1, 101); var xm = q.Select(f => sorted[Math.Clamp((int)(f * n), 0, n - 1)]).ToArray();
        double lo = Math.Min(xm[2], mk.Prah) - 0.05, hi = xm[98] + 0.05;
        var p2 = new SchemaPanel("Rozdělení masky: podíl planety, kde je maska nejvýš x (práh = kvantil podílu moře)", "maska M (vyšší = víc pevnina)", "podíl plochy (0–1)", lo, hi, 0, 1)
        {
            Serie = new[] { new SchemaSerie("podíl plochy s maskou ≤ x", xm, q, 0x7FDBFF) },
            Cary = new[] { new SchemaCara(true, mk.Prah, $"práh {F(mk.Prah, "0.000")}", 0xFFB347), new SchemaCara(false, mk.Podil, $"podíl moře {F(100 * mk.Podil, "0.#")} %", 0xFFB347) }, Vyska = 150,
        };
        // řez maskou přes planetu ve výšce startu
        double yz = mk.StartY; var xs = Osa(0, p.PlanetaXM, 321); var ys = xs.Select(x => mk.M(x, yz)).ToArray();
        var p3 = new SchemaPanel($"Řez maskou přes celou planetu ve výšce startu (y = {F(yz, "0")} m)", "x (m)", "maska M", 0, p.PlanetaXM, lo, hi)
        {
            Serie = new[] { new SchemaSerie("maska M", xs, ys, 0xF0FFF4, false, 1.5f) },
            Cary = new[] { new SchemaCara(false, mk.Prah, "práh (moře pod čarou)", 0xFFB347), new SchemaCara(true, mk.StartX, "start", 0xFF4D4D) }, Vyska = 140,
        };
        int more = kk.Count(v => v == 0); double podMapa = (double)more / kk.Length;
        int nMin = p.KontinentuMin, nMax = p.KontinentuMax;
        var souhrn = new List<string>
        {
            $"Kontinentů: {mk.Kontinentu} (kód losuje počet ze seedu mezi KontinentuMin {nMin} a KontinentuMax {nMax}; při 4 je buněk 2 × 2, jinak vedle sebe v jedné řadě, hranice buněk = šev, takže moře je mezi kontinenty i na švu).",
            "Okraj kontinentu: m = tanh(e / (KontinentVelikost · 2500 m)) + ClenitostSila · F, kde e je vzdálenost k ose mezi dvěma nejbližšími středy (nebo ke švu) na zkřivených souřadnicích (WarpM) a F je periodický šum (členitost).",
            Zadano("Podíl moře (PodilMore + odchylka ze seedu)", p.PodilMore, mk.Podil, "", $"seed posune o ±{F(p.OdchylkaMoreProcBodu)} p. b., kód omezí na 1–90 %", 1e-9, "0.###") + $"; práh masky {F(mk.Prah, "0.000")} je kvantil té hodnoty na mřížce {F(p.MrizkaPrahuM)} m.",
            $"Na náhledové mřížce {MapaX} × {MapaY} je moře {F(100 * podMapa, "0.#")} % (po prahu a přechodu MorePrechod {F(p.MorePrechod)} se může o pár procent lišit od zadaného podílu).",
            mk.Zvednuti > 0 ? $"Start (blok {p.StartBlok[0]}, {p.StartBlok[1]}): kód zvedl masku kolem něj o {F(mk.Zvednuti, "0.###")}, aby celý start 3 × 3 ležel nad prahem; nejnižší maska ve startu je {F(mk.StartMin, "0.###")}." : $"Start (blok {p.StartBlok[0]}, {p.StartBlok[1]}) už leží nad prahem i bez zvednutí; nejnižší maska ve startu je {F(mk.StartMin, "0.###")}.",
            $"Šum: SumVln {p.SumVln} vln λ {F(p.SumLambdaMinM)}–{F(p.SumLambdaMaxM)} m (Clenitost {F(p.Clenitost)} = sklon amplitudy λ^β), warp {p.WarpVln} vln λ {F(p.WarpLambdaMinM)}–{F(p.SumLambdaMaxM)} m (horní mez warpu je SumLambdaMaxM, ne vlastní parametr).",
            $"Výpočet masky a prahu trval {ms} ms; v generátoru jde o celou planetu na mřížce {F(p.MrizkaPrahuM)} m.",
        };
        return new SchemaVysledek(new[] { p1, p2, p3 }, souhrn, upoz);
    }

    // ---------------- Moře ----------------
    public static SchemaVysledek More(SadaParametru s, KontextSchemat k)
    {
        var p = Sv(s); var chyba = Kontrola(p, true, out var upoz); if (chyba is not null) return new SchemaVysledek(Array.Empty<SchemaPanel>(), new[] { chyba }, upoz);
        var sw = System.Diagnostics.Stopwatch.StartNew(); var r = Sestav(p, true); var mo = r.More!; long ms = sw.ElapsedMilliseconds;
        double neutral = p.SloupecM * 0.5, h0 = neutral + 15.0, sy = r.Maska.StartY;
        // první břeh podél řezu y = výška startu: z moře na pevninu
        double xc = double.NaN; for (double x = 0; x < p.PlanetaXM - 64; x += 32) if (mo.Pevnina(x, sy) < 0.5 && mo.Pevnina(x + 32, sy) >= 0.5) { xc = x + 16; break; }
        if (double.IsNaN(xc)) { upoz.Add("Podél řezu nevychází žádný přechod moře → pevnina; řez začíná na x = 0."); xc = 2500; }
        double xa = Math.Max(0, xc - 2500), xb = Math.Min(p.PlanetaXM, xc + 14000);
        var xs = Osa(xa, xb, 561); var povrch = xs.Select(x => mo.Aplikuj(x, sy, h0, neutral)).ToArray(); var rovny = xs.Select(_ => h0).ToArray();
        double lo = Math.Min(povrch.Min(), p.HladinaMoreM) - 4, hi = Math.Max(povrch.Max(), h0) + 6;
        var p1 = new SchemaPanel($"Řez pobřežím (y = {F(sy, "0")} m) přes MoreSklon.Aplikuj: rovný terén 15 m nad neutrální výškou před a po moři a sklonu", "x (m)", "výška (m)", xa, xb, lo, hi)
        {
            Serie = new[] { new SchemaSerie($"terén před mořem (neutrální {F(neutral)} m + 15 m)", xs, rovny, 0xAAAAAA, true, 1.2f), new SchemaSerie("po Aplikuj (moře a sklon)", xs, povrch, 0xF0FFF4, false, 2.5f) },
            Cary = new[] { new SchemaCara(false, p.HladinaMoreM, $"hladina moře {F(p.HladinaMoreM)} m", 0x4DA3FF), new SchemaCara(true, xc, "břeh (maska = 0,5)", 0x7FDBFF), new SchemaCara(true, xc + mo.D0, $"D0 = {F(mo.D0, "0")} m: sklon začíná", 0xFFB347) }, Vyska = 210,
            Pozn = "Pod mořem kód sníží povrch o HloubkaMoreM + část terénu nad neutrální výškou (dno moře je pak ve výšce neutrální − HloubkaMoreM), na pevnině přidá sklon, který roste se vzdáleností od moře. Řez je rovný, takže jsou vidět jen tyto dva zásahy (ne reliéf); „vzdálenost k moři“ bere kód z mřížky (MrizkaVzdalenostiM), proto je sklon stupňovitý jen při velkých mřížkách.",
        };
        var d = Osa(0, 16000, 161); var sk = d.Select(v => p.SklonKontinentu * Math.Max(0, v - mo.D0)).ToArray();
        var p2 = new SchemaPanel("Sklon pevniny: přírůstek výšky S · max(0, D − D0) podle vzdálenosti D od moře", "vzdálenost od moře D (m)", "přírůstek výšky (m)", 0, 16000, 0, Math.Max(1, sk.Max() * 1.1))
        {
            Serie = new[] { new SchemaSerie("sklon kontinentu", d, sk, 0xFFB347) },
            Cary = new[] { new SchemaCara(true, mo.D0, $"D0 = {F(mo.D0, "0")} m", 0x7FDBFF), new SchemaCara(true, p.SklonOdPobreziM, "zadaný SklonOdPobreziM", 0xAAAAAA) }, Vyska = 140,
        };
        // podíl moře
        var (_, kk) = Mapa(r, 0, 0, p.PlanetaXM / MapaX, p.PlanetaYM / MapaY, MapaX, MapaY, true); double podMapa = (double)kk.Count(v => v == 0) / kk.Length;
        var sl = new[]
        {
            new SchemaSloupec("zadaný PodilMore", p.PodilMore * 100, 0xAAAAAA, null, F(100 * p.PodilMore, "0.#") + " %"),
            new SchemaSloupec("po odchylce ze seedu (cíl kvantilu)", mo.Podil * 100, 0x7FDBFF, null, F(100 * mo.Podil, "0.#") + " %"),
            new SchemaSloupec("skutečné moře (maska pod prahem, mřížka náhledu)", podMapa * 100, 0x1F5E96, null, F(100 * podMapa, "0.#") + " %"),
        };
        var p3 = new SchemaPanel("Podíl moře: zadaný, cílový po odchylce a skutečný na mapě") with { Druh = DruhPanelu.Sloupce, Sloupce = sl, MaxSloupce = 100 };
        var souhrn = new List<string>
        {
            "Moře: kde je podíl pevniny k < 0,5, kód sníží povrch o HloubkaMoreM + max(0, h − neutrální výška) (výška nad neutrální se tedy v moři vyruší), a od k = 0,5 dolů to dělá plynule (smoothstep); při k = 0 je dno vždy pod hladinou.",
            Zadano("Podíl moře", p.PodilMore, mo.Podil, "", $"seed ho posune o ±{F(p.OdchylkaMoreProcBodu)} p. b. (OdchylkaMoreProcBodu), kód omezí na 1–90 %", 1e-9, "0.###"),
            Zadano("Začátek sklonu D0 (SklonOdPobreziM)", p.SklonOdPobreziM, mo.D0, "m", "D0 je aspoň největší vzdálenost od moře uvnitř startu, aby start zůstal beze změny", 1e-6),
            $"SklonKontinentu {F(p.SklonKontinentu, "0.####")} m/m: na 16 km od moře přidá {F(p.SklonKontinentu * Math.Max(0, 16000 - mo.D0), "0.#")} m; vzdálenost k moři se bere z mřížky {F(p.MrizkaVzdalenostiM)} m (Dijkstra po 8 sousedech na torusu) a bilineárně se interpoluje.",
            $"HladinaMoreM ({F(p.HladinaMoreM)} m) se v tomto kroku nepoužívá k úpravě povrchu: určuje jen, co je „moře“ (JeMore: povrch pod hladinou a k < 0,5), a je zdrojem pro vodu (M5, M6). Dno je tak vždy jen o HloubkaMoreM pod neutrální výškou (zde {F(neutral - p.HloubkaMoreM)} m), tedy {(neutral - p.HloubkaMoreM < p.HladinaMoreM ? "pod" : "NAD")} hladinou moře.",
            neutral - p.HloubkaMoreM >= p.HladinaMoreM ? "POZOR: dno moře leží nad hladinou moře, takže v takovém světě moře nevznikne (JeMore je pravdivé jen pod hladinou)." : "MorePrechod určuje šířku přechodu pobřeží v jednotkách masky: " + F(p.MorePrechod, "0.###"),
            $"Výpočet masky a vzdálenosti trval {ms} ms.",
        };
        if (neutral - p.HloubkaMoreM >= p.HladinaMoreM) upoz.Add($"Neutrální výška {F(neutral)} m − HloubkaMoreM {F(p.HloubkaMoreM)} m = {F(neutral - p.HloubkaMoreM)} m je nad hladinou moře {F(p.HladinaMoreM)} m: dno moře nebude pod hladinou, v generovaném světě pak nebude žádné moře. Kód to nehlídá.");
        return new SchemaVysledek(new[] { p1, p2, p3 }, souhrn, upoz);
    }

    // ---------------- Šev torusu ----------------
    public static SchemaVysledek Sev(SadaParametru s, KontextSchemat k)
    {
        var p = Sv(s); var chyba = Kontrola(p, false, out var upoz); if (chyba is not null) return new SchemaVysledek(Array.Empty<SchemaPanel>(), new[] { chyba }, upoz);
        var sw = System.Diagnostics.Stopwatch.StartNew(); var r = Sestav(p, false); var mk = r.Maska; long ms = sw.ElapsedMilliseconds;
        double okno = 3000, y0 = p.PlanetaYM * 0.5 - 3000, yz = p.PlanetaYM * 0.5;
        var xs = Osa(-okno, okno, 401); var m = xs.Select(x => mk.M(x, yz)).ToArray(); var kv = xs.Select(x => mk.K(x, yz)).ToArray();
        double lo = Math.Min(m.Min(), mk.Prah - 0.5) - 0.1, hi = Math.Max(m.Max(), mk.Prah + 0.6) + 0.1;
        var p1 = new SchemaPanel($"Řez maskou přes šev planety (x = 0 je šev, y = {F(yz, "0")} m)", "x od švu (m)", "maska M", -okno, okno, Math.Max(lo, mk.Prah - 3), hi)
        {
            Serie = new[] { new SchemaSerie("maska M (včetně pásu švu)", xs, m, 0xF0FFF4, false, 2f) },
            Cary = new[] { new SchemaCara(false, mk.Prah, "práh (pod čarou moře)", 0xFFB347), new SchemaCara(true, 0, "šev", 0xFF4D4D), new SchemaCara(true, p.RezervaSevuM, $"konec tvrdého pásu {F(p.RezervaSevuM, "0")} m", 0x7FDBFF) }, Vyska = 170,
            Pozn = "Tvrdý pás švu je x mod PlanetaXM < RezervaSevuM: v něm je maska snížená o 10, takže tam moře je vždy. Za pásem se vrací plynule na SevPrechodM (smoothstep), okraj zvlňuje SevZvlneniM. Maska je na torusu periodická: pás vlevo od švu je konec mapy.",
        };
        var p2 = new SchemaPanel("Podíl pevniny K po prahu a přechodu MorePrechod", "x od švu (m)", "podíl pevniny K (0–1)", -okno, okno, 0, 1.05)
        { Serie = new[] { new SchemaSerie("K", xs, kv, 0x7FB069, false, 2f) }, Cary = new[] { new SchemaCara(false, 0.5, "0,5 = břeh", 0x7FDBFF), new SchemaCara(true, 0, "šev", 0xFF4D4D) }, Vyska = 120 };
        // mapa pásu: x ±okno, y okno × 2
        const int W = 120, H = 120; var (_, kk) = Mapa(r, -okno, y0, 2 * okno / W, 2 * okno / H, W, H, true);
        var p3 = new SchemaPanel($"Mapa okolí švu (6 × 6 km): okraj pásu a jeho zvlnění; šev je svislá čára x = 0", "x od švu (m)", "y (m)", -okno, okno, y0, y0 + 2 * okno)
        { Rastr = RastrPlanety(kk, W, H), Cary = new[] { new SchemaCara(true, 0, "šev", 0xFF4D4D, false) }, Vyska = 200, Pozn = "Moře u švu je šířka pásu RezervaSevuM a přechodu SevPrechodM; její hrana se vlní o SevZvlneniM (λ SevZvlneniLambdaMinM–MaxM)." };
        // šířka moře u švu podle y: nejbližší pevnina vlevo a vpravo od x = 0
        var sirky = new List<double>();
        for (int j = 0; j < H; j++) { double y = y0 + (j + 0.5) * 2 * okno / H; double a = double.NaN, b = double.NaN; for (double d = 0; d <= okno; d += 16) { if (double.IsNaN(b) && mk.K(d, y) >= 0.5) b = d; if (double.IsNaN(a) && mk.K(-d, y) >= 0.5) a = d; if (!double.IsNaN(a) && !double.IsNaN(b)) break; } if (!double.IsNaN(a) && !double.IsNaN(b)) sirky.Add(a + b); }
        var souhrn = new List<string>
        {
            sirky.Count > 0 ? $"Šířka moře kolem švu (x = 0) v tomto okně: {F(sirky.Min(), "0")}–{F(sirky.Max(), "0")} m, průměrně {F(sirky.Average(), "0")} m (z {sirky.Count} z {H} řádků; ostatní řádky přesahují okno)." : "V okně nevychází pevnina po obou stranách švu: moře u švu je širší než okno.",
            $"Tvrdý pás: do {F(p.RezervaSevuM)} m od švu (a totéž v y) je maska snížená o 10; potom plynulý přechod {F(p.SevPrechodM)} m (smoothstep); okraj pásu se zvlní o 0 až {F(p.SevZvlneniM)} m (jen širší, šev zůstává v moři).",
            p.SevMekkySpad > 0 ? $"SevMekkySpad {F(p.SevMekkySpad)}: navíc plynulý pokles masky o tolik u švu do vzdálenosti {F(p.SevMekkyPasM)} m." : "SevMekkySpad = 0: měkký pokles masky u švu se nepoužívá (a SevMekkyPasM tedy nic nemění).",
            p.SevZvlneniM > 0 ? $"Zvlnění okraje švu: šum λ {F(p.SevZvlneniLambdaMinM)}–{F(p.SevZvlneniLambdaMaxM)} m, 24 vln (počet vln není parametr)." : "SevZvlneniM = 0: okraj pásu je rovný a SevZvlneniLambdaMinM/MaxM nic nemění.",
            "Šev je stále jen v moři: kód vybírá středy kontinentů uvnitř buněk a hranice buněk jsou šev; ostrovy a pánve se k švu nepřibližují.",
            $"Výpočet masky trval {ms} ms.",
        };
        return new SchemaVysledek(new[] { p1, p2, p3 }, souhrn, upoz);
    }

    // ---------------- Ostrovy a start ----------------
    public static SchemaVysledek Ostrovy(SadaParametru s, KontextSchemat k)
    {
        var p = Sv(s); var chyba = Kontrola(p, false, out var upoz); if (chyba is not null) return new SchemaVysledek(Array.Empty<SchemaPanel>(), new[] { chyba }, upoz);
        var sw = System.Diagnostics.Stopwatch.StartNew(); var r = Sestav(p, false); var mk = r.Maska; long ms = sw.ElapsedMilliseconds;
        var (_, kk) = Mapa(r, 0, 0, p.PlanetaXM / MapaX, p.PlanetaYM / MapaY, MapaX, MapaY, true);
        var body = mk.Ostrovy.Select((o, i) => new SchemaBod($"O{i + 1}", o.X, o.Y, 0xFFB347, 4f)).Append(new SchemaBod("start", mk.StartX, mk.StartY, 0xFF4D4D, 5f));
        var p1 = MapaPlanety(r, RastrPlanety(kk, MapaX, MapaY), body, "Planeta: ostrovy (oranžově) a start (červeně)", PoznPlaneta);
        var panely = new List<SchemaPanel> { p1 };
        const int W = 100;
        if (mk.Ostrovu > 0)
        {
            var o = mk.Ostrovy[0]; double okno = Math.Max(1500, o.R * 3); var (_, ko) = Mapa(r, o.X - okno, o.Y - okno, 2 * okno / W, 2 * okno / W, W, W, true);
            panely.Add(new SchemaPanel($"Detail prvního ostrova (poloměr {F(o.R, "0")} m, okno {F(2 * okno, "0")} m)", "x (m)", "y (m)", o.X - okno, o.X + okno, o.Y - okno, o.Y + okno)
            { Rastr = RastrPlanety(ko, W, W), Cary = new[] { new SchemaCara(true, o.X - o.R, "", 0xFFB347), new SchemaCara(true, o.X + o.R, "poloměr ostrova", 0xFFB347) }, Vyska = 190, Pozn = "Ostrov = kupka max(m, práh + OstrovVyska · (1 − (d/R)²) + členitost); aby vznikl, musí celý ležet v moři i s pásem 250 m." });
        }
        double ok2 = 3000; var (_, ks) = Mapa(r, mk.StartX - ok2, mk.StartY - ok2, 2 * ok2 / W, 2 * ok2 / W, W, W, true);
        panely.Add(new SchemaPanel($"Detail startu (6 × 6 km, start 3 × 3 bloků = {F(3 * p.BlokM, "0")} m)", "x (m)", "y (m)", mk.StartX - ok2, mk.StartX + ok2, mk.StartY - ok2, mk.StartY + ok2)
        { Rastr = RastrPlanety(ks, W, W), Cary = new[] { new SchemaCara(true, mk.StartX - p.StartPolomerM, "", 0xFF4D4D), new SchemaCara(true, mk.StartX + p.StartPolomerM, $"StartPolomerM {F(p.StartPolomerM, "0")} m", 0xFF4D4D), new SchemaCara(true, mk.StartX + p.StartPolomerM + p.StartPrechodM, "konec přechodu", 0xAAAAAA) }, Vyska = 190, Pozn = "Kolem startu je maska zvednutá do poloměru StartPolomerM a zvednutí plynule mizí na StartPrechodM." });
        var xz = Osa(-4000, 4000, 321); var mz = xz.Select(x => mk.M(mk.StartX + x, mk.StartY)).ToArray();
        double prahStart = mk.Prah + p.MorePrechod + p.StartRezerva;
        panely.Add(new SchemaPanel("Řez maskou přes start: zvednutí, práh a rezerva", "x od středu startu (m)", "maska M", -4000, 4000, Math.Min(mz.Min(), mk.Prah) - 0.1, Math.Max(mz.Max(), prahStart) + 0.1)
        {
            Serie = new[] { new SchemaSerie("maska M", xz, mz, 0xF0FFF4) },
            Cary = new[] { new SchemaCara(false, mk.Prah, "práh", 0xFFB347), new SchemaCara(false, prahStart, "práh + přechod + StartRezerva", 0x7FDBFF), new SchemaCara(true, -192, "", 0xFF4D4D), new SchemaCara(true, 192, "start ±192 m", 0xFF4D4D) }, Vyska = 150,
        });
        var souhrn = new List<string>
        {
            Zadano("Ostrovů", p.OstrovuPocet, mk.Ostrovu, "", "kód zkouší nejvýš 512 kandidátů ze seedu a zahodí ty, které jsou blízko švu, startu, jiného ostrova nebo kontinentu, nebo kde okolí není celé v moři", 1e-9, "0"),
            $"Ostrov má poloměr OstrovPolomerM · (0,6 až 1,4) ze seedu (základ {F(p.OstrovPolomerM, "0")} m), výška nad prahem OstrovVyska {F(p.OstrovVyska)} v jednotkách masky; mezi ostrovy a startem je rezerva 2000 m, mezi ostrovy 1000 m.",
            $"Start: kód dopočítá zvednutí masky (nejvýš 12 iterací; teď {F(mk.Zvednuti, "0.###")}{(mk.Zvednuti == 0 ? ", nebylo potřeba" : "")}), aby celý start 3 × 3 ležel nad prahem + MorePrechod + StartRezerva = {F(prahStart, "0.###")}; nejnižší maska ve startu je {F(mk.StartMin, "0.###")}. {(mk.StartMin >= prahStart - 1e-9 ? "Start je na pevnině." : "POZOR: start po iteracích nedosáhl požadovaného prahu (je na pobřeží nebo v moři).")}",
            $"Poloměr zvednutí StartPolomerM {F(p.StartPolomerM, "0")} m a přechod StartPrechodM {F(p.StartPrechodM, "0")} m; po zvednutí může být kolem startu pevnina i tam, kde by jinak bylo moře.",
            $"Výpočet masky trval {ms} ms.",
        };
        if (mk.StartMin < prahStart - 1e-9) upoz.Add("Start po 12 iteracích nedosáhl prahu + přechodu + rezervy: nebude celý na pevnině. Kód to nehlídá.");
        if (p.OstrovuPocet > 0 && mk.Ostrovu < p.OstrovuPocet) upoz.Add($"Vzniklo jen {mk.Ostrovu} z {p.OstrovuPocet} ostrovů: kód nenašel dost míst v průlivech.");
        return new SchemaVysledek(panely, souhrn, upoz);
    }

    // ---------------- Pánve ----------------
    public static SchemaVysledek Panve(SadaParametru s, KontextSchemat k)
    {
        var p = Sv(s); var chyba = Kontrola(p, true, out var upoz); if (chyba is not null) return new SchemaVysledek(Array.Empty<SchemaPanel>(), new[] { chyba }, upoz);
        var sw = System.Diagnostics.Stopwatch.StartNew(); var r = Sestav(p, true); long ms = sw.ElapsedMilliseconds; var pv = new Svet.Panve(p, r.H, r.More);
        var (_, kk) = Mapa(r, 0, 0, p.PlanetaXM / MapaX, p.PlanetaYM / MapaY, MapaX, MapaY, true);
        var body = pv.Stredy.Select((c, i) => new SchemaBod($"P{i + 1}", c.X, c.Y, 0x4DA3FF, (float)Math.Clamp(p.PanevPolomerM / p.PlanetaXM * 430, 3, 14))).Append(new SchemaBod("start", r.Maska.StartX, r.Maska.StartY, 0xFF4D4D, 5f));
        var p1 = MapaPlanety(r, RastrPlanety(kk, MapaX, MapaY), body, "Planeta: středy velkých pánví (modře, velikost bodu odpovídá poloměru) a start", PoznPlaneta);
        var panely = new List<SchemaPanel> { p1 };
        if (pv.Stredy.Count > 0)
        {
            var c = pv.Stredy[0]; double R = Math.Max(1, p.PanevPolomerM); var xs = Osa(-1.4 * R, 1.4 * R, 281); var ys = xs.Select(x => pv.Posun(c.X + x, c.Y)).ToArray();
            double yMin = Math.Min(ys.Min(), -p.PanevHloubkaM) * 1.1;
            panely.Add(new SchemaPanel("Řez první pánví: posun povrchu Panve.Posun = −D · (1 − (r/R)²)²", "vzdálenost od středu (m)", "posun výšky (m)", -1.4 * R, 1.4 * R, Math.Min(-1, yMin), Math.Max(1, 0.5))
            {
                Serie = new[] { new SchemaSerie("posun povrchu", xs, ys, 0x7FDBFF, false, 2.5f) },
                Cary = new[] { new SchemaCara(true, -R, "−R", 0xAAAAAA), new SchemaCara(true, R, "+R", 0xAAAAAA), new SchemaCara(false, -p.PanevHloubkaM, $"hloubka D = {F(p.PanevHloubkaM)} m", 0xFFB347) }, Vyska = 160,
            });
        }
        var souhrn = new List<string>
        {
            Zadano("Pánví", p.PanviPocet, pv.Stredy.Count, "", "kód zkouší 256 kandidátů ze seedu a bere jen ty na pevnině (dál než R + 300 m od moře), dál než R + 300 m + 1,5 bloku od startu a od sebe aspoň 2R", 1e-9, "0"),
            $"Pánev: kruh poloměru PanevPolomerM {F(p.PanevPolomerM, "0")} m, hloubka PanevHloubkaM {F(p.PanevHloubkaM)} m ve středu, profil hladký (1 − (r/R)²)² (nulový sklon na okraji i ve středu).",
            p.Panve || p.VseKrok06 ? "Pánve jsou ve světě zapnuté (VseKrok06 = ano, od kroku 6d výchozí; samostatný přepínač Panve je ve výchozím stavu vypnutý a pánve zapíná právě VseKrok06)." : "Pánve jsou vypnuté (VseKrok06 = ne a Panve = ne): ve světě se nepoužijí.",
            $"Výpočet masky, vzdálenosti k moři a pánví trval {ms} ms.",
        };
        if (pv.Stredy.Count < p.PanviPocet) upoz.Add($"Našlo se jen {pv.Stredy.Count} z {p.PanviPocet} pánví: kód nenašel dost míst na pevnině mimo start.");
        return new SchemaVysledek(panely, souhrn, upoz);
    }
}
