using Willage.Gen.Geologie;
using Willage.Gen.Klima;
using Willage.Gen.Materialy;
using Willage.Gen.Schema;
using Willage.Gen.Sum;
using Willage.Gen.Voda;
using Willage.Gen.Voda.Prusak;
using static Willage.Gen.Api.Ilustrace.SchemaPomocnik;

namespace Willage.Gen.Api.Ilustrace;

/// <summary>
/// Gen-UI 10 (M6 Voda a průsak): funkční schémata osmi bloků nad SKUTEČNÝMI třídami vody (<see cref="PodzemniVodaFn"/>, <see cref="RegionalniHladina"/>, <see cref="Doplnovani"/>, <see cref="Prameny"/>, <see cref="ProfilSloupce"/>,
/// <see cref="PobrezniPas"/>, <see cref="PrusakDutina"/>, <see cref="PrusakKoeficient"/>, <see cref="NapajeniVody.ZdrojDobiti"/>). Geologii jim dává <see cref="ReferencniGeologie"/> (pevná ručně popsaná krajina, ne generovaný svět).
/// </summary>
public static class SchemataM6
{
    const double X1 = 820, KrokX = 4, ZDolu = 40, ZNahoru = 112, KrokZ = 0.5, RezY = 0;
    static readonly uint[] Paleta = { 0x0F2A1E, 0x6B4F3A, 0xD9C27A, 0x2E86DE, 0x7FDBFF, 0x8F6BFF, 0xC4504A, 0x1B4F8A };
    static readonly string[] PopisTridy = { "vzduch", "těsnění (nepropustná hornina)", "propustná, nenasycená", "nasycená, volná hladina", "zavěšená voda (film nad těsněním)", "sevřená (tlaková) vrstva", "sopečná zátka (těsnění)", "moře" };
    static readonly uint[] BarvyDruhu = { 0x2E86DE, 0xC77DFF, 0xFFB347, 0xFFFFFF, 0x7FDBFF };   // vývěr, kras, kontakt, sníh, vodník
    static readonly string[] JmenaDruhu = { "vývěr", "kras", "kontakt", "sníh", "vodník" };

    sealed record Ref(ParametryVody P, ParametryKlimatu K, ReferencniGeologie G, PodzemniVodaFn Fn, string PrusakJson);

    static string PrusakText(SadaParametru s, KontextSchemat k) { var j = s.Sestav().nastaveni.PrusakJson; return string.IsNullOrWhiteSpace(j) ? k.PrusakJson : j; }

    static Ref Sestav(SadaParametru s, KontextSchemat k, Func<ParametryVody, ParametryVody>? uprav = null)
    {
        var p = (ParametryVody)s.Objekt("ParametryVody"); if (uprav is not null) p = uprav(p);
        var pk = (ParametryKlimatu)s.Objekt("ParametryKlimatu"); var g = new ReferencniGeologie(pk.HladinaMoreM); var pj = PrusakText(s, k);
        return new Ref(p, pk, g, new PodzemniVodaFn(g, k.Katalog, p, pj), pj);
    }

    /// <summary>Řez referenční krajinou v y = 0: povrch, hladiny a profily sloupců.</summary>
    sealed record Rez(double[] X, double[] Pov, double[] Sur, double[] L, ProfilSloupce[] Prof, double[] Hlava, double[] Pred);

    static Rez Rezat(Ref r, double x0 = 0, double x1 = X1, double krok = KrokX)
    {
        int n = (int)Math.Round((x1 - x0) / krok) + 1; var x = new double[n]; var pov = new double[n]; var sur = new double[n]; var l = new double[n]; var hl = new double[n]; var pred = new double[n]; var pr = new ProfilSloupce[n];
        for (int i = 0; i < n; i++)
        {
            x[i] = x0 + i * krok; pov[i] = r.G.Povrch(x[i], RezY); pred[i] = r.G.PovrchBezEroze(x[i], RezY); sur[i] = r.Fn.Hladina.Surova(x[i], RezY); l[i] = r.Fn.Hladina.Hladina(x[i], RezY);
            pr[i] = r.Fn.Profil(x[i], RezY); hl[i] = pr[i].Sevrene.Count > 0 ? (r.Fn.TlakovaVyska(x[i], RezY, pr[i].Sevrene[0]) ?? double.NaN) : double.NaN;
        }
        return new Rez(x, pov, sur, l, pr, hl, pred);
    }

    static SchemaRastr Raster(Ref r, Rez z, double zdolu = ZDolu, double znahoru = ZNahoru)
    {
        int w = z.X.Length, h = (int)Math.Round((znahoru - zdolu) / KrokZ); var t = new byte[w * h]; var nitroMasky = new bool[w][];
        for (int i = 0; i < w; i++)
        {
            var col = r.Fn.Geologie.Sloupec(z.X[i], RezY); var ni = r.Fn.Nitro(z.X[i], RezY); var pf = z.Prof[i];
            for (int row = 0; row < h; row++)
            {
                double zc = znahoru - (row + 0.5) * KrokZ; int k = Math.Clamp((int)Math.Floor(zc / 0.25), 0, col.Length - 1); byte c;
                if (zc > z.Pov[i]) c = (byte)(r.G.JeMoreVyska(z.X[i], RezY, zc) || (z.X[i] < ReferencniGeologie.BrehX && zc <= r.G.HladinaMore) ? 7 : 0);
                else if (ni is not null && ni[k]) c = 6;
                else if (r.Fn.Propustnost.Tesneni(col[k])) c = 1;
                else if (pf.Sevrene.Any(v => zc >= v.Lo && zc <= v.Hi)) c = 5;
                else if (pf.Nasyceno is { } nas && zc >= nas.Lo && zc <= nas.Hi) c = 3;
                else if (pf.Zavesena.Any(v => zc >= v.Lo && zc <= v.Hi)) c = 4;
                else c = 2;
                t[row * w + i] = c;
            }
        }
        return new SchemaRastr(w, h, t, Paleta, PopisTridy);
    }

    static double[] Neprazdne(double[] y, double mez) => y.Select(v => double.IsNaN(v) ? v : Math.Max(v, mez)).ToArray();

    static string Rozsah(IEnumerable<double> xs)
    {
        var l = xs.ToList(); if (l.Count == 0) return "nikde"; var casti = new List<string>(); double a = l[0], b = l[0];
        for (int i = 1; i < l.Count; i++) { if (l[i] - b <= KrokX * 1.01) b = l[i]; else { casti.Add($"{a:0}–{b:0}"); a = b = l[i]; } }
        casti.Add($"{a:0}–{b:0}"); return string.Join(", ", casti) + " m";
    }

    static SchemaPanel PanelRez(string nadpis, Ref r, Rez z, IEnumerable<SchemaSerie> serie, double x0 = 0, double x1 = X1, double y0 = 44, double y1 = 112, int vyska = 230, string pozn = "") => new(nadpis, "vzdálenost x (m)", "výška (m)", x0, x1, y0, y1)
    {
        Serie = serie.ToList(), Cary = new[] { new SchemaCara(false, r.G.HladinaMore, $"moře {F(r.G.HladinaMore)} m", 0x4DA3FF) }, Vyska = vyska, Pozn = pozn,
    };

    const string PoznRef = "Náhled je na pevné referenční krajině (viz „Referenční krajina“ v PROP), ne na generovaném světě: moře vlevo, hřbet (x = 450 m), údolí s roklí (x = 620 m), sopečná zátka (x = 530–560 m), pískovec s jílem nad ním sklánějící se z hřbetu do údolí.";

    // ---------------- Regionální hladina ----------------
    public static SchemaVysledek Hladina(SadaParametru s, KontextSchemat k)
    {
        var r = Sestav(s, k); var z = Rezat(r); var upoz = new List<string>(); var p = r.P;
        var beta0 = Sestav(s, k, q => q with { ZesileniUdoliBeta = 0 }); var hb0 = Enumerable.Range(0, z.X.Length).Select(i => beta0.Fn.Hladina.Hladina(z.X[i], RezY)).ToArray();
        int uzlu = (int)(Math.Floor(2 * p.PolomerHladinyM / p.MrizkaHladinyM) + 1);
        bool prazdna = z.Sur.Any(double.IsNaN) || p.MrizkaHladinyM <= 0 || p.PolomerHladinyM <= 0;
        if (prazdna) upoz.Add("Při těchto hodnotách mřížky a poloměru v okně hladiny nezbude žádný uzel (nebo je hodnota nekladná): hladina vyjde NaN a kód ji bere jako „bez hladiny“. Kód to nehlídá.");
        var hrub = new[]
        {
            new SchemaSerie("povrch", z.X, z.Pov, 0xF0FFF4, false, 2f), new SchemaSerie("povrch před erozí", z.X, z.Pred, 0xAAAAAA, true, 1f),
            new SchemaSerie("hladina L = min(surová, povrch)", z.X, z.L, 0x7FDBFF, false, 2.5f), new SchemaSerie("surová hladina (může být nad povrchem = vývěr)", z.X, z.Sur, 0x2E86DE, true, 1.5f),
            new SchemaSerie("bez zesílení údolí (β = 0)", z.X, hb0, 0xFFB347, true, 1.5f),
        };
        var p1 = PanelRez("Řez: povrch a regionální hladina podzemní vody (RegionalniHladina z parametrů bloku)", r, z, hrub, pozn: PoznRef);
        // přechod u moře
        var zx = Enumerable.Range(0, 91).Select(i => 90.0 + i).ToArray();
        double[] Krivka(Ref q) => zx.Select(x => q.Fn.Hladina.Hladina(x, RezY)).ToArray();
        var bez = Sestav(s, k, q => q with { HladinaPrechodM = 0 }); var bezUzlu = Sestav(s, k, q => q with { HladinaBezMorskychUzlu = !q.HladinaBezMorskychUzlu });
        var p2 = new SchemaPanel("Přechod u moře (zvětšený břeh x = 100 m)", "vzdálenost x (m)", "výška (m)", 90, 180, Math.Min(55, r.G.HladinaMore - 4), r.G.HladinaMore + 14)
        {
            Serie = new[]
            {
                new SchemaSerie($"podle nastavení (přechod {F(p.HladinaPrechodM)} m, mořské uzly {(p.HladinaBezMorskychUzlu ? "bez" : "s")} dna)", zx, Krivka(r), 0x7FDBFF, false, 2.5f),
                new SchemaSerie("bez přechodu (HladinaPrechodM = 0)", zx, Krivka(bez), 0xFFB347, true, 1.5f),
                new SchemaSerie($"opačně: HladinaBezMorskychUzlu = {(!p.HladinaBezMorskychUzlu ? "ano" : "ne")}", zx, Krivka(bezUzlu), 0xFF6666, true, 1.5f),
                new SchemaSerie("povrch", zx, zx.Select(x => r.G.Povrch(x, RezY)).ToArray(), 0xF0FFF4, false, 1.5f),
            },
            Cary = new[] { new SchemaCara(false, r.G.HladinaMore, "hladina moře", 0x4DA3FF), new SchemaCara(true, ReferencniGeologie.BrehX, "břeh", 0xAAAAAA) }, Vyska = 170,
        };
        var vyver = z.X.Where((x, i) => x >= ReferencniGeologie.BrehX && z.Sur[i] >= z.Pov[i]).ToList(); var hlb = z.X.Select((x, i) => (x, d: z.Pov[i] - z.L[i])).Where(q => q.x >= ReferencniGeologie.BrehX).Select(q => q.d).ToList(); double hl = hlb.Max(), hpr = hlb.Average();
        var souhrn = new List<string>
        {
            $"Hladina je vážený průměr povrchu v uzlech mřížky {F(p.MrizkaHladinyM)} m do poloměru {F(p.PolomerHladinyM)} m (v okně je asi {uzlu * uzlu} uzlů), snížený o {F(p.HloubkaD0M)} m a zesílený o β · (průměr − povrch), β = {F(p.ZesileniUdoliBeta)}.",
            $"Na pevnině řezu leží hladina průměrně {F(hpr)} m a nejhlouběji {F(hl)} m pod povrchem (nejmenší hloubka je {F(p.HloubkaD0M)} m): hladina téměř kopíruje terén, i na hřbetu je mělko. Vývěr (hladina nad povrchem) je na x = {Rozsah(vyver)}.",
            $"HladinaSledujeErozi = {(p.HladinaSledujeErozi ? "ano" : "ne")} (v bloku Obecné): " + (p.HladinaSledujeErozi ? "povrch pro hladinu je před erozí a hladina se o hrubou erozi sníží (rokle x ≈ 620 m hladinu odkryje)." : "hladina se počítá z povrchu po erozi."),
            "Nejde o proudění podzemní vody: hladina je jen tlumená kopie povrchu (není tam sklon, propustnost ani doplňování; to přidává až dobití 7c).",
        };
        return new SchemaVysledek(new[] { p1, p2 }, souhrn, upoz);
    }

    // ---------------- Obecné (Seed, SopkaNepropustna, HladinaSledujeErozi) ----------------
    public static SchemaVysledek Obecne(SadaParametru s, KontextSchemat k)
    {
        var r = Sestav(s, k); var z = Rezat(r);
        var p1 = new SchemaPanel("Řez referenční krajinou: voda ve sloupcích (ProfilSloupce) a hladina", "vzdálenost x (m)", "výška (m)", 0, X1, ZDolu, ZNahoru)
        { Rastr = Raster(r, z), Serie = new[] { new SchemaSerie("hladina L", z.X, z.L, 0xFFFFFF, false, 1.5f, false), new SchemaSerie("povrch", z.X, z.Pov, 0xF0FFF4, false, 1.5f, false) }, Vyska = 250, Pozn = PoznRef };
        var ero = Sestav(s, k, q => q with { HladinaSledujeErozi = true }); var bez = Sestav(s, k, q => q with { HladinaSledujeErozi = false });
        var xs = Enumerable.Range(0, 81).Select(i => 560.0 + i * 2).ToArray(); double[] L(Ref q) => xs.Select(x => q.Fn.Hladina.Hladina(x, RezY)).ToArray();
        var p2 = new SchemaPanel("Hladina v rokli x ≈ 620 m: HladinaSledujeErozi ano / ne", "vzdálenost x (m)", "výška (m)", 560, 720, 66, 92)
        {
            Serie = new[] { new SchemaSerie("povrch po erozi (rokle)", xs, xs.Select(x => r.G.Povrch(x, RezY)).ToArray(), 0xF0FFF4, false, 2f), new SchemaSerie("hladina, HladinaSledujeErozi = ano", xs, L(ero), 0x7FDBFF, false, 2.5f), new SchemaSerie("hladina, HladinaSledujeErozi = ne", xs, L(bez), 0xFFB347, true, 1.5f) }, Vyska = 160,
        };
        double rokle = ReferencniGeologie.RokleX; double hE = ero.Fn.Hladina.Hladina(rokle, RezY), hB = bez.Fn.Hladina.Hladina(rokle, RezY), pv = r.G.Povrch(rokle, RezY);
        var sop = z.X.Where((x, i) => x >= ReferencniGeologie.SopkaX0 && x < ReferencniGeologie.SopkaX1 && z.Prof[i].Sevrene.Count > 0).ToList();
        var pn = Sestav(s, k, q => q with { SopkaNepropustna = !q.SopkaNepropustna }); int sevOtocene = Enumerable.Range(0, z.X.Length).Count(i => z.X[i] >= 530 && z.X[i] < 560 && pn.Fn.Profil(z.X[i], RezY).Sevrene.Count > 0);
        int sevTed = Enumerable.Range(0, z.X.Length).Count(i => z.X[i] >= 530 && z.X[i] < 560 && z.Prof[i].Sevrene.Count > 0);
        var souhrn = new List<string>
        {
            $"SopkaNepropustna = {(r.P.SopkaNepropustna ? "ano" : "ne")}: sopečná zátka (x = 530–560 m) " + (r.P.SopkaNepropustna ? "je těsnění, pískovec pod ní je v zátce přerušený a výchoz v zátce není oblast doplňování" : "se bere jako obyčejná hornina") + $". Opačná volba by v zátce měla {sevOtocene} sevřených sloupců místo {sevTed} (po 4 m).",
            $"HladinaSledujeErozi = {(r.P.HladinaSledujeErozi ? "ano" : "ne")}: v ose rokle (povrch {F(pv)} m) je hladina {F(r.P.HladinaSledujeErozi ? hE : hB)} m; ve druhém případě {F(r.P.HladinaSledujeErozi ? hB : hE)} m.",
            $"Seed vody ({r.P.Seed}) kód používá jen k náhodnému výběru pramenů (existence buňky, priorita, náhoda při shodě); hladinu ani profil sloupce nemění. Změna seedu přeskupí prameny, viz blok Prameny.",
        };
        return new SchemaVysledek(new[] { p1, p2 }, souhrn, Array.Empty<string>());
    }

    // ---------------- Profil a artéská voda ----------------
    public static SchemaVysledek Profil(SadaParametru s, KontextSchemat k)
    {
        var r = Sestav(s, k); var z = Rezat(r);
        var hl = Neprazdne(z.Hlava, ZDolu);
        var p1 = new SchemaPanel("Řez: kde je voda ve sloupci (ProfilSloupce), hladina a tlaková výška sevřené vrstvy (Doplnovani)", "vzdálenost x (m)", "výška (m)", 0, X1, ZDolu, ZNahoru)
        { Rastr = Raster(r, z), Serie = new[] { new SchemaSerie("povrch", z.X, z.Pov, 0xF0FFF4, false, 1.5f), new SchemaSerie("hladina L", z.X, z.L, 0xFFFFFF, false, 1.5f), new SchemaSerie("tlaková výška sevřené vrstvy", z.X, hl, 0xFFE066, true, 2f) }, Vyska = 260, Pozn = PoznRef };
        // tlaková výška podle poloměru doplňování v jednom místě
        const double XM = 600; var col = r.Fn.Profil(XM, RezY); var rad = Enumerable.Range(0, 61).Select(i => i * 10.0).ToArray(); var hv = new double[rad.Length];
        for (int i = 0; i < rad.Length; i++)
        {
            var d = new Doplnovani(r.Fn.Geologie, r.P with { PolomerDoplnM = Math.Max(rad[i], 0.001) });
            hv[i] = col.Sevrene.Count > 0 ? (d.Vyska(XM, RezY, col.Sevrene[0].Material)?.vyska ?? double.NaN) : double.NaN;
        }
        double pvXM = r.G.Povrch(XM, RezY);
        var p2 = new SchemaPanel($"Tlaková výška pískovce v x = {XM:0} m podle poloměru doplňování (PolomerDoplnM)", "poloměr doplňování (m)", "výška (m)", 0, 600, Math.Min(pvXM, 60) - 5, 115)
        {
            Serie = new[] { new SchemaSerie("tlaková výška = nejvyšší výchoz stejné horniny v okruhu", rad, hv, 0xFFE066, false, 2.5f) },
            Cary = new[] { new SchemaCara(false, pvXM, $"povrch {F(pvXM)} m", 0xF0FFF4), new SchemaCara(true, r.P.PolomerDoplnM, $"platí {F(r.P.PolomerDoplnM)} m", 0xFF6666) }, Vyska = 150,
        };
        var art = z.X.Where((x, i) => !double.IsNaN(z.Hlava[i]) && z.Hlava[i] > z.Pov[i]).ToList(); var bezTlaku = z.X.Where((x, i) => z.Prof[i].Sevrene.Count > 0 && double.IsNaN(z.Hlava[i])).ToList();
        var zav = z.X.Where((x, i) => z.Prof[i].Zavesena.Count > 0).ToList(); var sev = z.X.Where((x, i) => z.Prof[i].Sevrene.Count > 0).ToList();
        var souhrn = new List<string>
        {
            $"Sevřená (tlaková) vrstva je na x = {Rozsah(sev)}. Přetéká nad povrch (artéská voda: tlaková výška nad povrchem) na x = {Rozsah(art)}.",
            $"Sevřená vrstva bez tlakové výšky (v okruhu {F(r.P.PolomerDoplnM)} m nevychází stejná hornina) je na x = {Rozsah(bezTlaku)}: tam kód tlak nezná a bere ji jako běžnou vrstvu bez přetoku.",
            $"Zavěšená voda (film {F(r.P.FilmM)} m nad těsněním, které leží nad hladinou) je na x = {Rozsah(zav)}. Film je konstanta, ne výpočet; mocnější zavěšená voda se nevytvoří.",
            $"Doplňování se hledá na mřížce {F(r.P.MrizkaDoplnM)} m v okruhu {F(r.P.PolomerDoplnM)} m: nejvyšší výchoz stejné horniny (podle id materiálu, ne podle vrstvy; stejná hornina v jiném pásmu se nerozliší).",
            "Propustné těleso je každý materiál s K ≥ 6,3·10⁻⁸ m/s (nebo rozpustný): je to ostrý práh, spraš a pískovec (K = 10⁻⁷) se proto chovají jako štěrk (10⁻⁴).",
        };
        return new SchemaVysledek(new[] { p1, p2 }, souhrn, Array.Empty<string>());
    }

    // ---------------- Prameny ----------------
    const double PX0 = 430, PX1 = 820, PY0 = 0, PY1 = 120;

    public static SchemaVysledek Prameny(SadaParametru s, KontextSchemat k)
    {
        var r = Sestav(s, k); var p = r.P; var upoz = new List<string>();
        double b = p.BunkaPramenuM; int n = b > 0 && p.KrokKandidatuM > 0 ? (int)Math.Round(b / p.KrokKandidatuM) : 0;
        int bunek = (int)(Math.Ceiling((PX1 - PX0) / Math.Max(b, 0.001)) + 1) * (int)(Math.Ceiling((PY1 - PY0) / Math.Max(b, 0.001)) + 1);
        if (n >= 1 && p.KrokKandidatuM > b) upoz.Add($"Krok kandidátů {F(p.KrokKandidatuM)} m je větší než buňka {F(b)} m: kandidát je jediný a leží mimo buňku (střed + polovina kroku); od dvojnásobku buňky už žádný nevznikne.");
        if (n <= 0) upoz.Add($"Krok kandidátů {F(p.KrokKandidatuM)} m je větší než buňka {F(b)} m: v buňce nezbude žádný kandidát, prameny nevzniknou (kód to nehlídá).");
        if ((double)bunek * n * n > 60000) { upoz.Add("Příliš mnoho kandidátů pro živý náhled (buňka × krok): náhled pramenů se nepočítá. Zvětši krok kandidátů nebo buňku."); return new SchemaVysledek(Array.Empty<SchemaPanel>(), new[] { "Prameny se pro tyto hodnoty v náhledu nepočítají." }, upoz); }
        var pr = n > 0 ? r.Fn.Prameny.VOblasti(PX0, PY0, PX1, PY1) : new List<Pramen>();
        // zóna vývěru
        int w = (int)((PX1 - PX0) / 8), h = (int)((PY1 - PY0) / 8); var t = new byte[w * h];
        for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) { double x = PX0 + (i + 0.5) * 8, y = PY1 - (j + 0.5) * 8; t[j * w + i] = (byte)(r.Fn.Hladina.Vyver(x, y) ? 1 : 0); }
        var body = pr.Select(q => new SchemaBod("", q.X, q.Y, BarvyDruhu[(int)q.Druh], 3f + (float)Math.Min(6, Math.Sqrt(q.Jmenovity) * 1.5))).ToList();
        var p1 = new SchemaPanel($"Mapa pramenů v referenčním výřezu (x {PX0:0}–{PX1:0} m, y {PY0:0}–{PY1:0} m); pozadí = zóna vývěru (hladina nad povrchem)", "x (m)", "y (m)", PX0, PX1, PY0, PY1)
        { Rastr = new SchemaRastr(w, h, t, new uint[] { 0x1C3A2C, 0x2E6F9A }, new[] { "mimo zónu vývěru", "zóna vývěru" }), Body = body, Vyska = 190, Pozn = "Barva bodu = druh pramene (modrý vývěr, fialový kras, oranžový kontakt, bílý sníh), velikost = jmenovitý výkon." };
        var druhy = Enumerable.Range(0, 5).Select(d => (d, c: pr.Where(q => (int)q.Druh == d).ToList())).ToList();
        var sl = druhy.Select(x => new SchemaSloupec(JmenaDruhu[x.d], x.c.Count, BarvyDruhu[x.d], null, x.c.Count == 0 ? "0" : $"{x.c.Count} ks, ⌀ {F(x.c.Average(q => q.Jmenovity))} l/s")).ToArray();
        var p2 = new SchemaPanel("Počet pramenů podle druhu a jejich průměrný jmenovitý výkon") with { Druh = DruhPanelu.Sloupce, Sloupce = sl, MaxSloupce = Math.Max(3, sl.Max(q => q.Hodnota) * 1.2) };
        var vykon = pr.Take(40).Select(q => (q, v: r.Fn.Vykon(q))).OrderByDescending(x => x.q.Jmenovity).Take(8).ToList();
        var sv = vykon.Select(x => new SchemaSloupec($"{JmenaDruhu[(int)x.q.Druh]} x = {x.q.X:0}, y = {x.q.Y:0}", x.v.Vykon is double v && !double.IsInfinity(v) ? v : x.q.Jmenovity, BarvyDruhu[(int)x.q.Druh], x.q.Jmenovity, x.v.Otevreny ? $"{F(x.q.Jmenovity)} l/s (otevřený)" : $"{F(x.v.Vykon)} z {F(x.q.Jmenovity)} l/s")).ToArray();
        var p3 = new SchemaPanel("Skutečný výkon pramenů podle okolních buněk (VykonPramene): plný sloupec = skutečný, obrys = jmenovitý") with { Druh = DruhPanelu.Sloupce, Sloupce = sv, MaxSloupce = Math.Max(1, sv.Select(q => Math.Max(q.Hodnota, q.Druha ?? 0)).DefaultIfEmpty(1).Max() * 1.1) };
        int bunkyX = (int)Math.Ceiling((PX1 - PX0) / b), bunkyY = (int)Math.Ceiling((PY1 - PY0) / b);
        var souhrn = new List<string>
        {
            $"Seed pramenů (ParametryVody.Seed = {p.Seed}) rozhoduje, kde buňka pramen má a který z blízkých vyhraje; jiný seed přeskupí prameny, ne zónu vývěru.",
            $"V referenčním výřezu je {pr.Count} pramenů: " + string.Join(", ", druhy.Where(x => x.c.Count > 0).Select(x => $"{JmenaDruhu[x.d]} {x.c.Count}")) + $". Buněk {bunkyX} × {bunkyY} po {F(b)} m, v každé existuje pramen s pravděpodobností {F(p.PravdepodobnostBunky)}; další se vyřadí rozestupem {F(p.RozestupM)} m.",
            "Pramen vznikne jen v zóně vývěru (regionální hladina nad povrchem) a druh určí povrch: sníh (věčný sníh) > kontakt (propustné nad těsnicím, sklon ≥ " + F(p.SklonKontakt) + ") > kras (rozpustná hornina) > vývěr. Parametry Q určují jen výkon, ne to, kde pramen je.",
            "V referenční krajině nejsou sníh ani vodníci (vodníky dodává eroze světa, ne tento blok), proto je schéma ukáže jen v popisu.",
            $"Tlakový model (Tlakovy = {(p.Tlakovy ? "ano" : "ne")}): " + (p.Tlakovy ? "nevydaný výkon zvedá tlakovou výšku pramene, výkon je pak vyšší než kapacita stěn." : "výkon je nejvýš kapacita sousedních buněk (spád 1), zbytek se ztratí."),
        };
        return new SchemaVysledek(new[] { p1, p2, p3 }, souhrn, upoz);
    }

    // ---------------- Dobití hladiny 7c ----------------
    static double VlhkostRef(double x) => 0.55 * (1.0 - Gd.Smoothstep(ReferencniGeologie.BrehX, X1, x));

    public static SchemaVysledek Dobiti(SadaParametru s, KontextSchemat k)
    {
        var r = Sestav(s, k); var pk = r.K; var upoz = new List<string>(); if (pk.HladinaWPlna < pk.HladinaWPrah) upoz.Add("Plné dobití je menší než práh odtoku: smoothstep se zvrhne na skok (kód to ošetřuje: nad plným dobitím 1, jinak 0).");
        var wx = Osa(0, 0.6, 121); var ey = wx.Select(w => NapajeniVody.Smooth(pk.HladinaWPrah, pk.HladinaWPlna, w)).ToArray();
        var p1 = new SchemaPanel("Dobití e podle odtoku w z klimatu: smoothstep(HladinaWPrah, HladinaWPlna, w)", "odtok klimatu w (0–1)", "dobití e (0–1)", 0, 0.6, 0, 1.05)
        { Serie = new[] { new SchemaSerie("e", wx, ey, 0x7FDBFF) }, Cary = new[] { new SchemaCara(true, pk.HladinaWPrah, "práh", 0xFFB347), new SchemaCara(true, pk.HladinaWPlna, "plné", 0xFFB347) }, Vyska = 140 };
        double dmax = new[] { pk.HladinaBrehDoM, pk.HladinaKorytoDoM, pk.HladinaZdrojDoM }.Max() * 1.1; var dx = Osa(0, dmax, 200);
        var p2 = new SchemaPanel("Dobití podle vzdálenosti od zdroje (pobřeží, koryto, vodník/oáza): 1 uvnitř plného poloměru, dál smoothstep k 0", "vzdálenost od zdroje (m)", "dobití e (0–1)", 0, dmax, 0, 1.05)
        {
            Serie = new[]
            {
                new SchemaSerie("pobřeží", dx, dx.Select(d => NapajeniVody.ZdrojDobiti(d, pk.HladinaBrehPlneM, pk.HladinaBrehDoM)).ToArray(), 0x4DA3FF), new SchemaSerie("koryto", dx, dx.Select(d => NapajeniVody.ZdrojDobiti(d, pk.HladinaKorytoPlneM, pk.HladinaKorytoDoM)).ToArray(), 0x3CCB7F),
                new SchemaSerie("vodník, oáza", dx, dx.Select(d => NapajeniVody.ZdrojDobiti(d, pk.HladinaZdrojPlneM, pk.HladinaZdrojDoM)).ToArray(), 0xFFB347),
            }, Vyska = 150,
        };
        // řez: dobití = max(w-smoothstep, pobřeží, koryto), hladina s dobitím a bez něj
        var xs = Osa(0, X1, 206); double Dob(double x)
        {
            double e = NapajeniVody.Smooth(pk.HladinaWPrah, pk.HladinaWPlna, VlhkostRef(x));
            if (x >= ReferencniGeologie.BrehX) e = Math.Max(e, NapajeniVody.ZdrojDobiti(x - ReferencniGeologie.BrehX, pk.HladinaBrehPlneM, pk.HladinaBrehDoM));
            e = Math.Max(e, NapajeniVody.ZdrojDobiti(Math.Abs(x - ReferencniGeologie.RokleX), pk.HladinaKorytoPlneM, pk.HladinaKorytoDoM));
            if (x < ReferencniGeologie.BrehX) e = 1;
            return e;
        }
        var s2 = s.Kopie(); var bez = Sestav(s2, k); var s3 = Sestav(s2, k);
        s3.Fn.Hladina.Napajeni = (x, y) => Dob(x); s3.Fn.Hladina.NapajeniSuchoM = pk.HladinaSuchoM;
        var lBez = xs.Select(x => bez.Fn.Hladina.Hladina(x, RezY)).ToArray(); var lS = pk.HladinaKlimaZapnuta ? xs.Select(x => s3.Fn.Hladina.Hladina(x, RezY)).ToArray() : lBez;
        var pov = xs.Select(x => r.G.Povrch(x, RezY)).ToArray(); var e0 = xs.Select(Dob).ToArray();
        var p3 = new SchemaPanel("Dobití v referenčním řezu (ukázková vlhkost klesá od 0,55 u moře k 0, koryto v rokli x = 620 m)", "vzdálenost x (m)", "dobití e (0–1)", 0, X1, 0, 1.05)
        { Serie = new[] { new SchemaSerie("e = max(vlhkost, pobřeží, koryto)", xs, e0, 0x7FDBFF) }, Cary = new[] { new SchemaCara(true, ReferencniGeologie.BrehX, "břeh", 0xAAAAAA), new SchemaCara(true, ReferencniGeologie.RokleX, "koryto", 0x3CCB7F) }, Vyska = 110 };
        var p4 = PanelRez("Hladina bez dobití a s dobitím (kde e = 0, hladina vůbec neexistuje – přerušená čára)", r, new Rez(xs, pov, lBez, lBez, Array.Empty<ProfilSloupce>(), lBez, pov),
            new[] { new SchemaSerie("povrch", xs, pov, 0xF0FFF4, false, 1.5f), new SchemaSerie("hladina bez dobití (7c vypnuto)", xs, lBez, 0xFFB347, true, 1.5f), new SchemaSerie(pk.HladinaKlimaZapnuta ? "hladina s dobitím (7c)" : "7c vypnuto: hladina beze změny", xs, lS, 0x7FDBFF, false, 2.5f) }, y0: 20, y1: 112);
        double bezHlad = xs.Count(x => Dob(x) <= 0 && x >= ReferencniGeologie.BrehX) * (X1 / 205.0);
        var souhrn = new List<string>
        {
            $"Hladina klimatem je {(pk.HladinaKlimaZapnuta ? "zapnutá" : "vypnutá")}. " + (pk.HladinaKlimaZapnuta ? $"Kde je dobití 0, hladina neexistuje; jinde se hladina sníží o HladinaSuchoM · (1 − e), nejvýš o {F(pk.HladinaSuchoM)} m." : "Hladina je všude jako bez 7c."),
            $"Dobití se bere jako maximum ze tří zdrojů: odtok klimatu (smoothstep {F(pk.HladinaWPrah)} → {F(pk.HladinaWPlna)}), vzdálenost od pobřeží ({F(pk.HladinaBrehPlneM)} → {F(pk.HladinaBrehDoM)} m), koryta ({F(pk.HladinaKorytoPlneM)} → {F(pk.HladinaKorytoDoM)} m), vodníci a oázy ({F(pk.HladinaZdrojPlneM)} → {F(pk.HladinaZdrojDoM)} m).",
            $"V ukázkovém řezu je bez hladiny asi {F(bezHlad, "0")} m vnitrozemí. Dobití se počítá jen při zapnutém klimatu (modul M5): bez klimatu se HladinaKlimaZapnuta neuplatní a hladina je jako bez 7c.",
            "Ukázková vlhkost w v řezu je jen pro náhled (skutečné w dává mapa odtoku klimatu); koryto a pobřeží jsou v referenční krajině pevné.",
        };
        return new SchemaVysledek(new[] { p1, p2, p3, p4 }, souhrn, upoz);
    }

    // ---------------- Průsak (plnění uzavřené dutiny) ----------------
    static readonly int[] StenyDutiny = { 3, 46, 52, 12 };
    const double DutinaHorizontS = 30 * 86400.0;

    public static SchemaVysledek Prusak(SadaParametru s, KontextSchemat k)
    {
        var r = Sestav(s, k); var p = r.P; var mat = k.Katalog; var upoz = new List<string>();
        var serie = new List<SchemaSerie>(); var sloupce = new List<SchemaSloupec>(); var souhrn = new List<string>();
        var casy = Enumerable.Range(0, 101).Select(i => Math.Pow(10, -2.0 + 4.5 * i / 100.0)).ToArray();   // 0,01 h … ~316 h (13 dní)
        double horizont = casy[^1] * 3600; uint[] bar = { 0xFFB347, 0x7FDBFF, 0x3CCB7F, 0xC77DFF };
        for (int m = 0; m < StenyDutiny.Length; m++)
        {
            int id = StenyDutiny[m]; var steny = StenaDutiny.Z(id, 4);
            var z = new ZadaniDutiny(8, 8, 8, 40.0, 44.0, steny, steny, steny);
            var d = r.Fn.Dutina(z); var y = new double[casy.Length]; double t50 = double.NaN, t90 = double.NaN;
            for (int i = 0; i < casy.Length; i++)
            {
                d.Beh((long)Math.Round(casy[i] * 3600)); y[i] = d.Plneni;
                if (double.IsNaN(t50) && y[i] >= 0.5) t50 = casy[i]; if (double.IsNaN(t90) && y[i] >= 0.9) t90 = casy[i];
                if (y[i] >= 0.9999) { for (int j = i + 1; j < casy.Length; j++) y[j] = y[i]; break; }
            }
            string nm = k.Nazev(id);
            serie.Add(new SchemaSerie($"{nm} (stěna 1 m)", casy.Select(Math.Log10).ToArray(), y, bar[m], false, 2f));
            double tl = double.IsNaN(t90) ? y[^1] : 1;
            sloupce.Add(new SchemaSloupec(nm, double.IsNaN(t90) ? Math.Log10(casy[^1]) + 2.5 : Math.Log10(t90) + 2.5, bar[m], null, double.IsNaN(t90) ? $"za {F(casy[^1] / 24, "0")} dní jen {F(100 * y[^1], "0.#")} %" : $"90 % za {FormatCasu(t90)}"));
            souhrn.Add($"{nm}: K = {F(mat.Najdi(id)?.KMs ?? 0, "0.0E+0")} m/s" + (r.Fn.Prusak is not null && p.PrusakKoeficient ? $", koeficient {r.Fn.Prusak.Koef(id)}/255, útlum 4 bloků stěny {F(PrusakUtlum.NaDouble(PrusakUtlum.Cesta(steny.Cesta, r.Fn.Prusak)), "0.####")}" : "") + (double.IsNaN(t50) ? ", 50 % dutiny se do 13 dní nenaplní." : $", 50 % za {FormatCasu(t50)}."));
        }
        var p1 = new SchemaPanel("Plnění uzavřené dutiny 2 × 2 × 2 m (hladina venku 4 m nad dnem) průsakem stěn tloušťky 1 m (PrusakDutina)", "log10 času v hodinách (0 = 1 h, 1 = 10 h, 2 = 100 h)", "naplnění (0–1)", -2, 2.5, 0, 1.05) { Serie = serie, Vyska = 190 };
        var p2 = new SchemaPanel("Čas do naplnění dutiny na 90 % (logaritmická délka sloupce)") with { Druh = DruhPanelu.Sloupce, Sloupce = sloupce, MaxSloupce = 5.2 };
        double spadTenka = 4.0 / 0.25;
        souhrn.Insert(0, $"Průsak ovlivňuje JEN plnění uzavřených dutin (hra, nástroj PrusakSimulace); regionální hladina, prameny ani vygenerovaný svět se jím nemění (jen pobřežní pás, viz další blok).");
        souhrn.Add($"PrusakKoeficient = {(p.PrusakKoeficient ? "ano" : "ne")}: " + (p.PrusakKoeficient ? "tok se násobí útlumem ∏ b/255 přes bloky stěny (tabulka koeficientů)." : "tok je jen propustnost materiálu (minimum rozhraní); koeficienty se nepoužijí."));
        souhrn.Add($"PrusakTlak = {(p.PrusakTlak ? "ano" : "ne")}: " + (p.PrusakTlak ? "spád = (H − hladina v dutině) / tloušťka stěny, nejvýš PrusakSpadMax. " + Zadano("Spád u stěny jen 1 blok (0,25 m) a 4 m rozdílu", spadTenka, Math.Min(spadTenka, p.PrusakSpadMax), "", "omezeno PrusakSpadMax") + "." : "spád je poměr výšek (H − hladina) / (H − dno)."));
        if (p.PrusakSpadMax <= 0) upoz.Add("PrusakSpadMax ≤ 0: kód ho zvedne na 0,001 (nejméně 1 promile), tok je nepatrný.");
        return new SchemaVysledek(new[] { p1, p2 }, souhrn, upoz);
    }

    static string FormatCasu(double h) => h < 1 ? $"{F(h * 60, "0")} min" : h < 48 ? $"{F(h, "0.#")} h" : $"{F(h / 24, "0.#")} dní";

    // ---------------- Pobřežní pás ----------------
    static readonly int[] PasMaterialy = { 3, 55, 54, 52, 46, 60, 56, 12 };

    public static SchemaVysledek Pobrezi(SadaParametru s, KontextSchemat k)
    {
        var p = (ParametryVody)s.Objekt("ParametryVody"); var pj = PrusakText(s, k); var upoz = new List<string>(); var mat = k.Katalog;
        var kzap = Sestav(s, k, q => q with { PrusakPobrezi = true }); var kvyp = Sestav(s, k, q => q with { PrusakPobrezi = false }); var rn = Sestav(s, k);
        double hm = kzap.G.HladinaMore; var surovy = Sestav(s, k, q => q with { PrusakPobrezi = false, HladinaPrechodM = 0 }); double lref = surovy.Fn.Hladina.Surova(ReferencniGeologie.BrehX + 40, RezY); long dh = (long)Math.Round((lref - hm) * 1000.0);
        var pas = kzap.Fn.Pas!; int spad = pas.SpadPm(dh);
        var sl = PasMaterialy.Select(id => { double w = pas.Material(id, spad); return new SchemaSloupec($"{k.Nazev(id)} ({id})", w, k.Barva(id), null, w <= 0 ? "těsný (0 m)" : $"{F(w, "0.##")} m" + (w >= p.PobrezMaxM - 1e-6 ? " (strop)" : "")); }).ToArray();
        var p1 = new SchemaPanel($"Šířka pobřežního pásu podle horniny u břehu za {F(p.PobrezHorizontDni, "0.#")} dní (PobrezniPas.Material, spád {F(spad / 1000.0, "0.###")})") with { Druh = DruhPanelu.Sloupce, Sloupce = sl, MaxSloupce = Math.Max(1, p.PobrezMaxM * 1.1) };
        var zx = Enumerable.Range(0, 101).Select(i => 90.0 + i).ToArray(); double[] Kr(Ref q) => zx.Select(x => q.Fn.Hladina.Hladina(x, RezY)).ToArray();
        var p2 = new SchemaPanel("Hladina u břehu (x = 100 m): konstantní přechod HladinaPrechodM × pás z koeficientu průsaku", "vzdálenost x (m)", "výška (m)", 90, 190, hm - 4, hm + 12)
        {
            Serie = new[]
            {
                new SchemaSerie($"konstantní přechod {F(p.HladinaPrechodM)} m (PrusakPobrezi = ne)", zx, Kr(kvyp), 0xFFB347, true, 1.5f), new SchemaSerie("pás z průsaku (PrusakPobrezi = ano)", zx, Kr(kzap), 0x7FDBFF, false, 2.5f),
                new SchemaSerie("povrch", zx, zx.Select(x => kzap.G.Povrch(x, RezY)).ToArray(), 0xF0FFF4, false, 1.5f),
            },
            Cary = new[] { new SchemaCara(false, hm, "hladina moře", 0x4DA3FF), new SchemaCara(true, ReferencniGeologie.BrehX, "břeh", 0xAAAAAA) }, Vyska = 170,
            Pozn = "V generátoru platí jen jedna z křivek, podle přepínače PrusakPobrezi: " + (p.PrusakPobrezi ? "zapnuto = plná modrá." : "vypnuto = přerušovaná oranžová."),
        };
        // šířka podle horizontu
        var dny = Osa(1, 365, 90); var vybrane = new[] { 3, 54, 52 }; uint[] bc = { 0x3CCB7F, 0xFFB347, 0xC77DFF };
        var serie = vybrane.Select((id, i) => new SchemaSerie(k.Nazev(id), dny, dny.Select(dn => new PobrezniPas(mat, new PrusakKoeficient(mat, pj), p with { PobrezHorizontDni = dn }).Material(id, spad)).ToArray(), bc[i], false, 2f)).ToArray();
        var p3 = new SchemaPanel("Šířka pásu podle časového horizontu (PobrezHorizontDni)", "horizont (dny)", "šířka pásu (m)", 0, 365, 0, Math.Max(2, p.PobrezMaxM * 1.1))
        { Serie = serie, Cary = new[] { new SchemaCara(true, p.PobrezHorizontDni, $"platí {F(p.PobrezHorizontDni, "0.#")} dní", 0xFF6666), new SchemaCara(false, p.PobrezMaxM, "strop PobrezMaxM", 0xAAAAAA) }, Vyska = 150 };
        int bezPor = Enumerable.Range(0, 256).Count(id => mat.Najdi(id) is { } m && m.Porovitost <= 0 && (m.KMs ?? 0) > 0);
        double sirkaRef = pas.Sirka(kzap.Fn.Geologie.Sloupec(ReferencniGeologie.BrehX, RezY), kzap.G.Povrch(ReferencniGeologie.BrehX, RezY), dh);
        var souhrn = new List<string>
        {
            $"PrusakPobrezi = {(p.PrusakPobrezi ? "ano" : "ne")}: " + (p.PrusakPobrezi ? "šířku pásu u břehu dává dosah mořské vody v nejpropustnější vrstvě v okně pod povrchem." : "pás má pevnou šířku HladinaPrechodM; ostatní parametry bloku se nepoužijí."),
            $"V referenčním břehu (štěrková pláž) je pás {F(sirkaRef, "0.##")} m (spád {F(spad / 1000.0, "0.###")}: " + (p.PrusakTlak ? $"rozdíl hladin 40 m od břehu {F(dh / 1000.0)} m / PobrezTlakDelkaM {F(p.PobrezTlakDelkaM)} m, v mezích {F(p.PobrezSpadMin)}–{F(p.PobrezSpadMax)}" : $"stálý PobrezSpad {F(p.PobrezSpad)}") + ").",
            Zadano("Spád nejvýš (PobrezSpadMax)", p.PobrezSpadMax, Math.Max(p.PobrezSpadMin, p.PobrezSpadMax), "", "nejméně PobrezSpadMin"),
            Zadano("Okno hloubky (PobrezOknoM)", p.PobrezOknoM, Math.Max(1, Math.Ceiling(p.PobrezOknoM / 0.25)) * 0.25, "m", "zaokrouhleno nahoru na celé buňky po 0,25 m"),
            $"PobrezPorovitost se použije jen pro materiál, který nemá porozitu v katalogu ani v tabulce; takových propustných materiálů je {bezPor}, takže parametr nic nemění.",
            $"PobrezMaxM ({F(p.PobrezMaxM)} m) je současně dosah hledání břehu: ve skutečném světě kód hledá nejbližší břeh jen do této vzdálenosti, proto se doporučuje nejvýš asi 30 m.",
        };
        return new SchemaVysledek(new[] { p1, p2, p3 }, souhrn, upoz);
    }

    // ---------------- Koeficient průsaku (tabulka) ----------------
    public static SchemaVysledek Koeficient(SadaParametru s, KontextSchemat k)
    {
        var pj = PrusakText(s, k); var mat = k.Katalog; var upoz = new List<string>();
        var kf = new PrusakKoeficient(mat, pj); var svet = (Svet.ParametrySveta)s.Objekt("ParametrySveta");
        var ids = svet.HorninyBiomu.SelectMany(x => x).Concat(new[] { 3, 4, 12, 52, 54, 55, 56, 57, 58, 60, 66 }).Distinct().OrderByDescending(kf.Koef).ThenBy(i => i).ToList();
        var sl = ids.Select(id => new SchemaSloupec($"{k.Nazev(id)} ({id})", kf.Koef(id), k.Barva(id), null, $"{kf.Koef(id)}/255" + (kf.KMs(id) is double kk ? $" · K {F(kk, "0.0E+0")}" : " · bez K"))).ToArray();
        var p1 = new SchemaPanel("Koeficient průsaku horniny (0 = těsná, 255 = plně propustná; PrusakKoeficient z tabulky)") with { Druh = DruhPanelu.Sloupce, Sloupce = sl, MaxSloupce = 255 };
        var zn = ids.Where(id => mat.Najdi(id) is null).ToList(); var tridy = ids.GroupBy(kf.Koef).OrderByDescending(g => g.Key).Select(g => $"koef. {g.Key}: {g.Count()}×").Take(8);
        if (zn.Count > 0) upoz.Add($"Materiály {string.Join(", ", zn)} nejsou v katalogu materiálů: kód je bere jako těsnění (v seznamech hornin biomů; podobně u propustnosti vody).");
        var souhrn = new List<string>
        {
            "Tabulka (prusak_v1.json) dává každé hornině celé číslo 0–255: přepis podle klíče materiálu (podleKlice), jinak třída podle K z katalogu (tridyPodleK), vzduch a materiál bez K mají vlastní hodnotu; pole pukliny přidá krasu propustnost.",
            "Koeficient se použije jen při zapnutém PrusakKoeficient (plnění dutin) nebo PrusakPobrezi (šířka pobřežního pásu). Propustnost pro hladinu a prameny (práh K ≥ 6,3·10⁻⁸ m/s) se tabulkou nemění.",
            "Hodnoty podle K: " + string.Join("; ", tridy),
        };
        return new SchemaVysledek(new[] { p1 }, souhrn, upoz);
    }
}
