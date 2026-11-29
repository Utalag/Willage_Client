using Willage.Gen.Geologie;
using Willage.Gen.Schema;
using Willage.Gen.Sum;
using Willage.Gen.Svet;
using static Willage.Gen.Api.Ilustrace.SchemaPomocnik;

namespace Willage.Gen.Api.Ilustrace;

/// <summary>
/// Gen-UI 10 (M1): funkční schémata bloků Masiv E87, Biomy, Mapa hornin a Mapa klimatu. Všude se volají skutečné třídy generátoru (<see cref="Masiv"/>, <see cref="Relief"/>, <see cref="MapaBiomu"/>, <see cref="MapaHornin"/>,
/// <see cref="SvetFn.VyskaBezSopek(double, Relief, Masiv, double, double, double[], bool)"/>, <see cref="VrstvySloupce.ZostriVahy"/>) na pevném referenčním místě (seed 49, bez presetu typu planety), nezávisle na generovaném světě.
/// Hodnoty bere <see cref="SadaParametru"/> sestavená z editorů bloku.
/// </summary>
public static class SchemataM1
{
    public const long Seed = SopkaRez.ReferencniSeed;
    const double SvetM = 2048, OknoM = 1024, OknoX0 = 512, OknoY0 = 512;
    const int Bunek = 64;
    static readonly uint[] PaletaBiomu = { 0x2F8F4A, 0x3A9AB8, 0xB5C95A, 0x8C7B6B, 0xC4504A };
    static readonly string[] JmenaBiomu = { "nížina", "mokřad", "pahorkatina", "hornatina", "sopečná oblast" };
    const string PoznPreset = "Při generování světa preset typu planety posune a vynásobí tabulku biomů, násobí masiv a podhůří a vždy nahradí podíly biomů (Podil) a koeficienty klimatu (v editoru jsou jen ke čtení); náhled používá hodnoty z editorů bez presetu (preset „mírné“ je identita).";

    static ParametrySveta Sv(SadaParametru s) => ((ParametrySveta)s.Objekt("ParametrySveta")).Kopie();

    // ---------------- Masiv E87 ----------------
    public static SchemaVysledek Masiv(SadaParametru s)
    {
        var p = Sv(s); var upoz = new List<string>();
        if (p.MasivM1 <= p.MasivM0) upoz.Add("MasivM1 je menší nebo rovno MasivM0: smoothstep mezi nimi je skok, masiv se zapne naráz.");
        var masiv = new Svet.Masiv(p, Seed, new Sumy()); var rel = new Relief(p, Seed);
        double neutral = p.SloupecM * 0.5;
        // 1) váha masivu podle podílu hornatiny
        var wx = Osa(0, 1, 201); var wy = wx.Select(masiv.Vaha).ToArray();
        var p1 = new SchemaPanel("Váha masivu podle síly biomu hornatina (Masiv.Vaha = smoothstep(M0, M1, w))", "síla biomu hornatina w (0–1)", "váha masivu (0–1)", 0, 1, 0, 1.05)
        {
            Serie = new[] { new SchemaSerie("váha masivu", wx, wy, 0xFFB347) },
            Cary = new[] { new SchemaCara(true, p.MasivM0, "M0 začátek", 0x7FDBFF), new SchemaCara(true, p.MasivM1, "M1 plný masiv", 0x7FDBFF) }, Vyska = 140,
        };
        // 2) řez přechodem nížina → hornatina po 1024 m (w roste od 0 do 1)
        const double L = 1024; int n = 513; var xs = Osa(0, L, n); var tvar = new double[n]; var det = new double[n];
        for (int i = 0; i < n; i++)
        {
            double w = xs[i] / L; var vah = new[] { 1 - w, 0, 0, w, 0 };
            tvar[i] = SvetFn.VyskaBezSopek(neutral, rel, masiv, xs[i], 0, vah, false);
            det[i] = SvetFn.VyskaBezSopek(neutral, rel, masiv, xs[i], 0, vah, true);
        }
        double maxSklon = 0; for (int i = 1; i < n; i++) maxSklon = Math.Max(maxSklon, Math.Abs(tvar[i] - tvar[i - 1]) / (xs[i] - xs[i - 1]));
        double y0 = Math.Min(tvar.Min(), det.Min()) - 4, y1 = Math.Max(tvar.Max(), det.Max()) + 4;
        var p2 = new SchemaPanel("Řez terénem: nížina (vlevo) plynule přechází v hornatinu s masivem (vpravo)", "vzdálenost podél řezu (m)", "výška sloupce (m)", 0, L, y0, y1)
        {
            Serie = new[] { new SchemaSerie("tvar (bez jemných nerovností)", xs, tvar, 0xFFB347, false, 2.5f), new SchemaSerie("povrch s detaily", xs, det, 0xF0FFF4, false, 1f) },
            Cary = new[] { new SchemaCara(true, p.MasivM0 * L, "masiv začíná", 0x7FDBFF), new SchemaCara(true, p.MasivM1 * L, "plný masiv", 0x7FDBFF), new SchemaCara(false, neutral, $"neutrální výška {F(neutral)} m", 0xAAAAAA) }, Vyska = 240,
            Pozn = "Podíl hornatiny roste podél řezu lineárně od 0 do 1; nížina a hornatina mají reliéf podle tabulky biomů.",
        };
        // 3) jemné nerovnosti
        var dx = Osa(0, 128, 257); var dy = dx.Select(x => masiv.H(x, 0, true) - masiv.H(x, 0, false)).ToArray();
        var p3 = new SchemaPanel("Jemné nerovnosti povrchu masivu (rozdíl povrchu s detaily a bez nich)", "vzdálenost (m)", "výška (m)", 0, 128, -Math.Max(1, masiv.Det) * 1.2, Math.Max(1, masiv.Det) * 1.2)
        { Serie = new[] { new SchemaSerie("detaily", dx, dy, 0x7FDBFF) }, Cary = new[] { new SchemaCara(false, 0, "", 0xAAAAAA), new SchemaCara(false, masiv.Det, $"platí +{F(masiv.Det)} m", 0xFF6666), new SchemaCara(false, -masiv.Det, "", 0xFF6666) }, Vyska = 130 };
        double stropDeg = p.Biomy[3].StropDeg, sklonDeg = Math.Atan(maxSklon) * 180 / Math.PI;
        var souhrn = new List<string>
        {
            Zadano("Výška kolísání masivu (P87AmpM)", p.P87AmpM, masiv.Amp, "m", "po třech pokusech o natažení vln ji omezil sklonový strop hor"),
            Zadano("Délka velkých vln masivu (1 / P87Freq)", 1 / p.P87Freq, 1 / masiv.Freq, "m", "kód vlny natáhl, aby svah nepřekročil sklonový strop hor", 1e-6, "0"),
            Zadano("Jemné nerovnosti (P87DetailM)", p.P87DetailM, masiv.Det, "m", "platí nižší z P87DetailM a DetailMaxM"),
            Zadano("Výška podhůří (PodhuriM)", p.PodhuriM, masiv.PodAmp, "m", "omezil to sklonový strop"),
            $"Základní zdvih masivu: {F(masiv.Zdvih)} m. Nejstrmější svah řezu {F(sklonDeg, "0.#")} °, strop sklonu hornatiny {F(stropDeg, "0.#")} °.",
            $"Využitelný sklon: RezervaSklonu {F(p.RezervaSklonu)} × MasivPodilStropu {F(p.MasivPodilStropu)} = {F(p.RezervaSklonu * p.MasivPodilStropu)} stropu (zbytek hornatiny má reliéf biomu).",
            "MasivPodilDetail se v kódu nepoužívá (je jen mezi výchozími hodnotami).",
        };
        upoz.Add(PoznPreset);
        return new SchemaVysledek(new[] { p1, p2, p3 }, souhrn, upoz);
    }

    // ---------------- Biomy ----------------
    static (MapaBiomu mb, HashSveta h) Biomy(ParametrySveta p) { var h = new HashSveta(Seed); return (new MapaBiomu(p, h, SvetM), h); }

    public static SchemaVysledek Biomy(SadaParametru s)
    {
        var p = Sv(s); var upoz = new List<string>();
        if (p.BiomVelkeOblasti) { upoz.Add("BiomVelkeOblasti = zapnuto: generátor by skončil chybou (NotSupportedException, „není přeneseno do C#“); náhled přepínač ignoruje."); p.BiomVelkeOblasti = false; }
        if (p.Podil.Length != 5) { p.Podil = new[] { 0.35, 0.1, 0.3, 0.2, 0.05 }; upoz.Add("Podíl musí mít 5 čísel; náhled použil výchozí."); }
        if (p.Podil.Sum() <= 0) p.Podil = new[] { 0.35, 0.1, 0.3, 0.2, 0.05 };
        var (mb, _) = Biomy(p);
        var t = new byte[Bunek * Bunek]; var plocha = new int[5];
        for (int j = 0; j < Bunek; j++)
            for (int i = 0; i < Bunek; i++)
            {
                double x = OknoX0 + (i + 0.5) * OknoM / Bunek, y = OknoY0 + (j + 0.5) * OknoM / Bunek; var w = mb.Vahy(x, y);
                int b = 0; for (int q = 1; q < 5; q++) if (w[q] > w[b]) b = q;
                t[j * Bunek + i] = (byte)b; plocha[b]++;
            }
        double suma = p.Podil.Sum();
        var popisky = Enumerable.Range(0, 5).Select(b => $"{JmenaBiomu[b]} {F(100.0 * plocha[b] / (Bunek * Bunek), "0")} % (zad. {F(100 * p.Podil[b] / suma, "0")})").ToArray();
        var p1 = new SchemaPanel($"Mapa biomů na referenčním výřezu {OknoM:0} × {OknoM:0} m (MapaBiomu, nejsilnější biom v bodě)", "x (m)", "y (m)", OknoX0, OknoX0 + OknoM, OknoY0, OknoY0 + OknoM)
        { Rastr = new SchemaRastr(Bunek, Bunek, t, PaletaBiomu, popisky), StejneMeritko = true, Vyska = 300 };
        // reliéf biomů podél 512 m
        var rel = new Relief(p, Seed); var xs = Osa(0, 512, 257);
        var serie = Enumerable.Range(0, 5).Select(b => new SchemaSerie(JmenaBiomu[b], xs, xs.Select(x => rel.Rel(b, x, 0)).ToArray(), PaletaBiomu[b], false, 2f)).ToArray();
        double lo = serie.Min(q => q.Y.Min()) - 2, hi = serie.Max(q => q.Y.Max()) + 2;
        var p2 = new SchemaPanel("Řez reliéfem každého biomu (Relief.Rel, Oktav a RezervaSklonu platí)", "vzdálenost (m)", "výška vůči neutrální (m)", 0, 512, lo, hi) { Serie = serie, Vyska = 220 };
        var sloupce = Enumerable.Range(0, 5).Select(b => new SchemaSloupec(JmenaBiomu[b], rel.Amp[b], PaletaBiomu[b], p.Biomy[b].PrevyseniM, $"platí {F(rel.Amp[b], "0.#")} m")).ToArray();
        var p3 = new SchemaPanel("Převýšení biomu: platí (plný sloupec) a zadáno (obrys)") with { Druh = DruhPanelu.Sloupce, Sloupce = sloupce, MaxSloupce = Math.Max(1, sloupce.Max(q => Math.Max(q.Hodnota, q.Druha ?? 0))) * 1.1 };
        var souhrn = new List<string>();
        for (int b = 0; b < 5; b++)
        {
            double sk = 0; for (int i = 1; i < xs.Length; i++) sk = Math.Max(sk, Math.Abs(rel.Rel(b, xs[i], 0) - rel.Rel(b, xs[i - 1], 0)) / (xs[i] - xs[i - 1]));
            string nm = $"{char.ToUpper(JmenaBiomu[b][0])}{JmenaBiomu[b][1..]}";
            souhrn.Add(Zadano($"{nm}: převýšení", p.Biomy[b].PrevyseniM, rel.Amp[b], "m", "po třech pokusech o natažení vln ho omezil sklonový strop") + "; " + Zadano("vlna", p.Biomy[b].VlnaM, 1 / rel.Freq[b], "m", "kód vlny natáhl, aby svah nepřekročil strop", 1e-6, "0")
                + $"; nejstrmější svah řezu {F(Math.Atan(sk) * 180 / Math.PI, "0.#")} ° (strop {F(p.Biomy[b].StropDeg, "0.#")} °)");
        }
        souhrn.Add($"Oktav {p.Oktav}, RezervaSklonu {F(p.RezervaSklonu)}; rozteč oblastí {F(p.BiomRoztecM)} m, přechod {F(p.BiomPrechodM)} m.");
        upoz.Add(PoznPreset);
        return new SchemaVysledek(new[] { p1, p2, p3 }, souhrn, upoz);
    }

    // ---------------- Mapa hornin ----------------
    public static SchemaVysledek Horniny(SadaParametru s, KontextSchemat k)
    {
        var p = Sv(s); var upoz = new List<string>();
        var (mb, h) = Biomy(p); var mh = new MapaHornin(p, h, SvetM);
        var ids = new List<int>(); var t = new byte[Bunek * Bunek]; var plocha = new Dictionary<int, int>();
        for (int j = 0; j < Bunek; j++)
            for (int i = 0; i < Bunek; i++)
            {
                double x = OknoX0 + (i + 0.5) * OknoM / Bunek, y = OknoY0 + (j + 0.5) * OknoM / Bunek; var w = mb.Vahy(x, y);
                int id = mh.Horniny(x, y, w)[0].id;
                int ix = ids.IndexOf(id); if (ix < 0) { ids.Add(id); ix = ids.Count - 1; }
                t[j * Bunek + i] = (byte)Math.Min(ix, 255); plocha[id] = plocha.GetValueOrDefault(id) + 1;
            }
        var paleta = ids.Select(k.Barva).ToArray(); var popisky = ids.Select(id => $"{k.Nazev(id)}: {F(100.0 * plocha[id] / (Bunek * Bunek), "0")} %").ToArray();
        var p1 = new SchemaPanel($"Převládající hornina na referenčním výřezu {OknoM:0} × {OknoM:0} m (MapaHornin + MapaBiomu)", "x (m)", "y (m)", OknoX0, OknoX0 + OknoM, OknoY0, OknoY0 + OknoM)
        { Rastr = new SchemaRastr(Bunek, Bunek, t, paleta, popisky), StejneMeritko = true, Vyska = 300 };
        // zastoupení hornin ve středu výřezu a řez na Zastupcu
        double cx = OknoX0 + OknoM / 2, cy = OknoY0 + OknoM / 2; var wc = mb.Vahy(cx, cy); var hr = mh.Horniny(cx, cy, wc);
        int plati = Math.Max(1, p.Zastupcu); int vz = Math.Min(hr.Count, plati);
        var sl = hr.Select((e, i) => new SchemaSloupec(k.Nazev(e.id), e.podil, i < vz ? k.Barva(e.id) : 0x666666u, null, i < vz ? $"{F(100 * e.podil, "0.#")} %" : $"{F(100 * e.podil, "0.#")} % (vynecháno)")).ToArray();
        var p2 = new SchemaPanel($"Zastoupení hornin ve středu výřezu: bere se prvních {vz} z {hr.Count}") with { Druh = DruhPanelu.Sloupce, Sloupce = sl, MaxSloupce = Math.Max(0.05, hr.Count > 0 ? hr[0].podil * 1.15 : 1) };
        var souhrn = new List<string>
        {
            Zadano("Nejvíc hornin v jednom místě (Zastupcu)", p.Zastupcu, plati, "", "nejméně 1"),
            $"Ve středu výřezu je {hr.Count} hornin, zbylé po výběru se přepočtou na 100 % (SvetFn.Sloupec). Geologie pak drží jen ty se zastoupením nad 6 %.",
            $"Rozteč oblastí hornin {F(p.HorninyRoztecM)} m, přechod {F(p.HorninyPrechodM)} m. Seznamy hornin biomů se čtou z editoru tabulky (id materiálu z katalogu).",
        };
        if (p.HorninyBiomu.Length != 5) upoz.Add("HorninyBiomu musí mít 5 seznamů.");
        return new SchemaVysledek(new[] { p1, p2 }, souhrn, upoz);
    }

    // ---------------- Mapa klimatu ----------------
    public static SchemaVysledek Klima(SadaParametru s, KontextSchemat k)
    {
        var p = Sv(s); var (mb, h) = Biomy(p); var mh = new MapaHornin(p, h, SvetM);
        double cx = OknoX0 + OknoM / 2, cy = OknoY0 + OknoM / 2; var hr = mh.Horniny(cx, cy, mb.Vahy(cx, cy));
        var v0 = hr.Select(e => e.podil * 2.0).ToArray(); var v1 = (double[])v0.Clone(); VrstvySloupce.ZostriVahy(v1, p.KlimaKHorniny);
        double s0 = v0.Sum(), s1 = v1.Sum();
        var sl = hr.Select((e, i) => new SchemaSloupec(k.Nazev(e.id), v1[i] / s1, k.Barva(e.id), v0[i] / s0, $"{F(100 * v1[i] / s1, "0.#")} % (před {F(100 * v0[i] / s0, "0.#")} %)")).ToArray();
        var p1 = new SchemaPanel($"Zastoupení hornin ve středu výřezu po zostření klimatem (KlimaKHorniny = {F(p.KlimaKHorniny)})") with { Druh = DruhPanelu.Sloupce, Sloupce = sl, MaxSloupce = Math.Max(0.05, Math.Max(sl.Max(q => q.Hodnota), sl.Max(q => q.Druha ?? 0)) * 1.15) };
        var souhrn = new List<string>
        {
            $"Váhy hornin se umocní na {F(p.KlimaKHorniny)} a znormalizují (VrstvySloupce.ZostriVahy): k > 1 zesílí hlavní horniny, k < 1 je vyrovná, k = 1 nic nemění.",
            "Schéma ukazuje jen podíly z mapy hornin; v geologii se k váhám přidávají i mocnosti a přítomnost vrstev v pásmu.",
            "Mapa klimatu (rozteč, přechod, síla) a KlimaKVoda: kód je nepoužívá.",
        };
        var upoz = new List<string> { "KlimaKHorniny a KlimaKVoda jsou v editoru jen ke čtení: při generování světa je vždy přepíše preset typu planety (hodnotu KlimaKHorniny v presetech čte z klima_presety.csv). Schéma ukazuje, co by dané k udělalo." };
        return new SchemaVysledek(new[] { p1 }, souhrn, upoz);
    }
}
