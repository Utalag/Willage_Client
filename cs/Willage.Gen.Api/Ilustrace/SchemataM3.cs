using System.Text.Json;
using Willage.Gen.Data;
using Willage.Gen.Geologie;
using Willage.Gen.Jadro;
using Willage.Gen.Schema;
using Willage.Gen.Svet;
using static Willage.Gen.Api.Ilustrace.SchemaPomocnik;

namespace Willage.Gen.Api.Ilustrace;

/// <summary>
/// Gen-UI 10 (M3 Geologie): funkční schémata tří bloků (Vrstvy a mince E82, Útvary a šum hornin, Nitro sopky) nad SKUTEČNOU geologií světa: <see cref="GeologieCs"/> (stejná třída jako při generování) na pevném
/// referenčním místě světa seed 49. Svislé řezy jsou skutečné sloupce <see cref="GeologieCs.Sloupec"/> / <see cref="GeologieCs.SloupecRezim"/> (izolace vrstev a útvarů), mince je <see cref="MinceE82"/>,
/// vrstvy <see cref="GeoVrstvy.Hranice"/>, útvary <see cref="TvorbaUtvaru"/>, nitro sopky <see cref="NitroSopky"/>, šum hornin <see cref="SumHornin"/>. Referenční svět je bez moře a pánví (jinak by místo mohlo ležet pod mořem);
/// to jsou jen parametry náhledu, generátor se nemění.
/// </summary>
public static class SchemataM3
{
    public const long Seed = SopkaRez.ReferencniSeed;
    const double Cell = 0.25;
    const string PoznSvet = "Náhled je skutečná geologie (GeologieCs) světa seed 49 na pevném místě, bez moře a pánví; pomalý jako generování – každá změna znovu staví sloupce řezu.";

    static readonly object Zam = new();
    static string _klic = ""; static string _koren = ""; static GeologieCs? _g;
    static readonly JsonSerializerOptions JsonKlic = new() { IncludeFields = true };

    /// <summary>Referenční parametry: parametry z editorů, seed 49, bez moře a pánví (a s jednou sopkou, když ji světové parametry nechtějí a náhled ji potřebuje).</summary>
    static ParametrySveta Sv(SadaParametru s, bool sopka = false)
    {
        var p = ((ParametrySveta)s.Objekt("ParametrySveta")).Kopie(); p.Seed = Seed; p.More = false; p.Panve = false; p.VseKrok06 = false;
        if (sopka && p.Sopek < 1) p.Sopek = 1;
        return p;
    }

    /// <summary>Jedna skutečná geologie světa se drží pro stejné parametry (tři bloky M3 a opakované překreslení ji sdílejí); klíč je celý JSON parametrů.</summary>
    static GeologieCs Svet(ParametrySveta p, DataSveta d)
    {
        string k = JsonSerializer.Serialize(p, JsonKlic);
        if (_g is null || k != _klic || d.Koren != _koren) { _g = new GeologieCs(p.Kopie(), d); _klic = k; _koren = d.Koren; }
        return _g;
    }

    static string? Kontrola(ParametrySveta p, out List<string> upoz)
    {
        upoz = new List<string>();
        if (!(p.BlokM >= 8 && p.BlokM <= 1024)) return $"BlokM = {F(p.BlokM)} m je mimo rozumný rozsah 8–1024 m: mince E82 a šev bloků se z něj počítají, náhled se nesestaví.";
        if (!(p.SvetMaxM >= 4 * p.BlokM)) return "Svět je menší než 4 bloky: náhled nemá kde vybrat referenční místo.";
        return null;
    }

    sealed record Rezz(byte[] Tridy, int W, int H, double Zlo, double Zhi, double[] Povrch, SortedSet<int> Pouzite);

    /// <summary>Svislý řez y = konst. z <paramref name="n"/> skutečných sloupců; z od <paramref name="zlo"/> do <paramref name="zhi"/> (null = nad největší povrch).</summary>
    static Rezz Rez(GeologieCs g, double y, double xa, double xb, int n, RezimIzolace? rezim, double zlo = 0, double? zhi = null)
    {
        var sl = new byte[n][]; var pov = new double[n]; double zm = 2;
        for (int i = 0; i < n; i++)
        {
            double x = xa + (xb - xa) * (i + 0.5) / n;
            sl[i] = rezim is null ? g.Sloupec(x, y) : g.SloupecRezim(x, y, rezim.Value);
            pov[i] = g.Svet.Vyska(x, y); zm = Math.Max(zm, pov[i]);
        }
        zlo = Math.Clamp(Math.Floor(zlo / Cell) * Cell, 0, 127);
        double top = Math.Min(128, zhi ?? Math.Ceiling(zm + 1)); top = Math.Max(top, zlo + 4 * Cell);
        int h = (int)Math.Round((top - zlo) / Cell), k0 = (int)Math.Round(zlo / Cell);
        var t = new byte[n * h]; var pouz = new SortedSet<int>();
        for (int r = 0; r < h; r++)
        {
            int k = k0 + h - 1 - r;
            for (int i = 0; i < n; i++) { byte b = k < sl[i].Length ? sl[i][k] : (byte)0; t[r * n + i] = b; pouz.Add(b); }
        }
        return new Rezz(t, n, h, zlo, top, pov, pouz);
    }

    static SchemaRastr Rastr(Rezz r, KontextSchemat k)
    {
        var pal = new uint[256]; var pop = new string[256];
        for (int i = 0; i < 256; i++) { pal[i] = i == 0 ? 0x0B1713u : k.Barva(i); pop[i] = ""; }
        foreach (int id in r.Pouzite) pop[id] = id == 0 ? "vzduch" : $"{id} {k.Nazev(id)}";
        return new SchemaRastr(r.W, r.H, r.Tridy, pal, pop);
    }

    // ----- Vrstvy a mince E82 -----

    /// <summary>Referenční šev dvou sousedních bloků s různou mincí (při podílu 0,5 – stabilní místo, které se s parametry nehýbe) nejblíž středu světa a mimo sopky.</summary>
    static (int bx, int by) NajdiSev(GeologieCs g, ParametrySveta p)
    {
        var m05 = new MinceE82(new ParametrySveta { Seed = Seed, BlokM = p.BlokM, P82Vapenec = true, P82Podil = 0.5 });
        int pocet = (int)(p.SvetMaxM / p.BlokM), mid = pocet / 2;
        var kand = new List<(int bx, int by, int d)>();
        for (int by = 2; by < pocet - 2; by++) for (int bx = 2; bx < pocet - 3; bx++) kand.Add((bx, by, (bx - mid) * (bx - mid) + (by - mid) * (by - mid)));
        foreach (var (bx, by, _) in kand.OrderBy(c => c.d))
        {
            if (m05.Blok(bx, by) == m05.Blok(bx + 1, by)) continue;
            double sx = (bx + 1) * p.BlokM, sy = (by + 0.5) * p.BlokM;
            if (g.Svet.Sopky.Seznam.Any(s => Math.Abs(s.X - sx) < s.R + 1.0 * p.BlokM && Math.Abs(s.Y - sy) < s.R + 0.5 * p.BlokM)) continue;
            return (bx, by);
        }
        return (mid, mid);
    }

    static double VrchVapence(IEnumerable<Hranice> hr) { double t = double.NaN; foreach (var h in hr) if (VrstvySloupce.VapenecId.Contains(h.Id)) t = double.IsNaN(t) ? h.Z1 : Math.Max(t, h.Z1); return t; }

    static int Pasmo(KatalogHornin kat, int id)
    {
        var h = kat.Horniny.FirstOrDefault(r => r.Id == id && r.Active); if (h is null) return -1;
        var pa = VrstvySloupce.PasmaIdx;
        for (int i = 0; i < pa.Count; i++) if (h.Idx >= pa[i].Idx0 && h.Idx <= pa[i].Idx1) return i;
        return -1;
    }

    public static SchemaVysledek Vrstvy(SadaParametru s, KontextSchemat k)
    {
        if (k.Data is null) return SchemaVysledek.Prazdny("Bez dat generátoru se skutečná geologie nesestaví.");
        var p = Sv(s); var chyba = Kontrola(p, out var upoz); if (chyba is not null) return new SchemaVysledek(Array.Empty<SchemaPanel>(), new[] { chyba }, upoz);
        lock (Zam)
        {
            var g = Svet(p, k.Data); double b = p.BlokM;
            var (bx, by) = NajdiSev(g, p); double sx = (bx + 1) * b, y = (by + 0.5) * b, xa = sx - 0.75 * b, xb = sx + 0.75 * b;
            double xL = sx - 0.4 * b, xP = sx + 0.4 * b;
            var mince = g.Geo.Mince; double w = p.P82PrechodM;
            var rez = Rez(g, y, xa, xb, 128, RezimIzolace.JenVrstvy);
            var cary = new List<SchemaCara> { new(true, sx, "šev bloků", 0xFFFFFF) };
            if (w > 0 && w < 1.5 * b) { cary.Add(new(true, sx - w / 2, "−PrechodM/2", 0xFFB347)); cary.Add(new(true, sx + w / 2, "+PrechodM/2", 0xFFB347)); }
            var p1 = new SchemaPanel($"Svislý řez světem (y = {F(y, "0")} m) přes šev bloků {bx}|{bx + 1}: skutečné sloupce GeologieCs, jen vrstvy", "x (m)", "výška z (m)", xa, xb, rez.Zlo, rez.Zhi)
            { Rastr = Rastr(rez, k), Cary = cary, Vyska = 250, Pozn = PoznSvet };

            int n = 129; var xs = Osa(xa, xb, n); var sila = new double[n]; var skok = new double[n];
            for (int i = 0; i < n; i++) { sila[i] = mince.Sila(xs[i], y); skok[i] = mince.Puvodni(xs[i], y) ? 1 : 0; }
            var p2 = new SchemaPanel("Síla mince c podél řezu (MinceE82.Sila): 1 = vápenec zvednut a jíl vyklíněn naplno", "x (m)", "síla mince c", xa, xb, -0.05, 1.05)
            {
                Serie = new[] { new SchemaSerie("síla c (hladký přechod)", xs, sila, 0x4FC3F7, false, 2.5f), new SchemaSerie("původní skok (PrechodM = 0)", xs, skok, 0x9E9E9E, true, 1.5f) },
                Cary = cary, Vyska = 150,
            };

            double zl = g.Svet.VyskaTvar(xL, y), zp = g.Svet.VyskaTvar(xP, y);
            var hrL = g.Geo.Hranice(xL, y); var hrP = g.Geo.Hranice(xP, y); bool minceL = mince.Puvodni(xL, y), minceP = mince.Puvodni(xP, y);
            // pásma: zadaný podíl výšky tvaru × skutečná mocnost podle skutečných hranic v sloupci
            var pod = new[] { p.PasmoSpodek, p.PasmoKrystalinikum, p.PasmoSedimenty, p.PasmoSvrchni }; double ps = pod.Sum(); double psK = ps <= 0 ? 1 : ps;
            var hrBez = minceL ? hrP : hrL; double zBez = minceL ? zp : zl; var skut = new double[4];
            foreach (var h in hrBez) { int pa = Pasmo(g.Geo.Katalog, h.Id); if (pa >= 0) skut[pa] += h.Z1 - h.Z0; }
            var barvyPasem = new uint[] { 0x8D6E63, 0xB0BEC5, 0xFFCA28, 0x81C784 };
            var sloup = new List<SchemaSloupec>();
            for (int i = 0; i < 4; i++)
                sloup.Add(new SchemaSloupec($"{VrstvySloupce.PasmaIdx[i].Jmeno} (podíl {F(pod[i])})", skut[i], barvyPasem[i], Math.Max(0, Math.Max(zBez, Cell) * pod[i] / psK), $"{F(skut[i], "0.0")} m z {F(Math.Max(0, Math.Max(zBez, Cell) * pod[i] / psK), "0.0")} m"));
            var p3 = new SchemaPanel($"Pásma hornin ve sloupci bez mince (výška tvaru {F(zBez, "0.0")} m): skutečná mocnost (plná) × výška pásma z podílu (obrys)", "mocnost (m)", "")
            { Druh = DruhPanelu.Sloupce, Sloupce = sloup, MaxSloupce = Math.Max(zBez, 1) };

            List<SchemaSloupec> Vrs(List<Hranice> hr) => hr.Select(h => new SchemaSloupec($"{h.Id} {k.Nazev(h.Id)}", h.Z1 - h.Z0, k.Barva(h.Id), null, $"{F(h.Z1 - h.Z0, "0.0")} m")).Reverse().ToList();
            var p4 = new SchemaPanel($"Vrstvy ve sloupci s mincí a bez ní (shora dolů): vlevo od šve {(minceL ? "mince ano" : "mince ne")}, vpravo {(minceP ? "mince ano" : "mince ne")}", "mocnost (m)", "")
            { Druh = DruhPanelu.Sloupce, Sloupce = Vrs(hrL).Concat(new[] { new SchemaSloupec("────── šev ──────", 0, 0xFFFFFF) }).Concat(Vrs(hrP)).ToList(), MaxSloupce = Math.Max(Math.Max(zl, zp), 1) };

            // souhrn
            var souhrn = new List<string>();
            int pb = (int)(p.SvetMaxM / b), pocetL = 0; for (int j = 0; j < pb; j++) for (int i = 0; i < pb; i++) if (mince.Blok(i, j)) pocetL++;
            souhrn.Add($"Referenční místo: šev bloků ({bx}|{bx + 1}, {by}) v x = {F(sx, "0")}, y = {F(y, "0")} m, výška tvaru {F(zl, "0.0")} a {F(zp, "0.0")} m.");
            souhrn.Add(Zadano("P82Podil", p.P82Podil, p.P82Vapenec ? (double)pocetL / (pb * pb) : 0, "", $"podíl bloků s vápencem z {pb * pb} bloků světa je hash bloku, ne přesná hodnota", 0.02, "0.##"));
            double tl = VrchVapence(hrL), tp = VrchVapence(hrP);
            if (!double.IsNaN(tl) && !double.IsNaN(tp)) souhrn.Add($"Vápenec končí ve výšce {F(tl, "0.0")} m (vlevo) a {F(tp, "0.0")} m (vpravo); s mincí se zvedne nejvýš k výšce tvaru − P82PodM = {F((minceL ? zl : zp) - p.P82PodM, "0.0")} m a jíl nad ním se vyklíní.");
            else souhrn.Add("V obou sloupcích u šve není vápenec, zvednutí nemá co zvedat (vápenec je jen v pásmu sedimentů, podle výchozího katalogu).");
            souhrn.Add($"Síla mince uprostřed šve je {F(mince.Sila(sx, y), "0.00")}; v středu bloku vlevo {F(mince.Sila(xL, y), "0.00")}, vpravo {F(mince.Sila(xP, y), "0.00")}.");
            souhrn.Add(Zadano("Součet podílů pásem", ps, 1, "", "kód výšku pásma počítá jako podíl / součet, takže pásma se vždy normalizují na 1; při součtu ≤ 0 se dělí jedničkou a pásma jsou prázdná", 1e-6, "0.###"));
            souhrn.Add("Podíly pásem určují jen, kolik výšky tvaru dostane které pásmo; jednotlivé vrstvy se pak ořežou na 25 % výšky tvaru a slučují se tenčí než 0,25 m (SlucTenke).");

            if (!p.P82Vapenec) upoz.Add("P82Vapenec = ne: mince E82 je vypnutá (síla 0). Vápenec se nezvedá ani nevyklíňuje jíl; P82Podil, P82PrechodM a P82PodM nic nemění.");
            else
            {
                if (p.P82Podil <= 0) upoz.Add("P82Podil ≤ 0: žádný blok nemá vápenec (hash bloku je vždy ≥ 0), mince nic nedělá.");
                else if (p.P82Podil >= 1) upoz.Add("P82Podil ≥ 1: vápenec mají všechny bloky, šev nemá co míchat.");
                if (w > b) upoz.Add($"P82PrechodM ({F(w)} m) je větší než blok ({F(b)} m): smoothstep nikdy nedosáhne 0 ani 1, takže mince nedosáhne plné síly ani uprostřed bloku (zde {F(mince.Sila(xL, y), "0.00")} a {F(mince.Sila(xP, y), "0.00")}).");
                if (w < 0) upoz.Add("P82PrechodM < 0: kód bere jako 0 (podmínka w ≤ 0), tedy původní skok.");
                if (p.P82PodM >= Math.Max(zl, zp) - Cell) upoz.Add($"P82PodM ({F(p.P82PodM)} m) ≥ výška tvaru − 0,25 m: cílová výška vápence je pod 0,25 m, mince se vůbec neuplatní.");
                if (p.P82PodM < 0) upoz.Add("P82PodM < 0: cíl vápence je nad povrchem tvaru; vápenec se zvedne až k povrchu, jíl nad ním zmizí.");
            }
            if (ps <= 0) upoz.Add("Součet podílů pásem je ≤ 0: všechna pásma mají nulovou výšku, vrstvy se vyřadí a sloupec je jediná záložní vrstva (hornina 20).");
            else if (pod.Any(x => x < 0)) upoz.Add("Záporný podíl pásma: výška pásma je záporná, jeho horniny se vyřadí (podle kódu pod 0,125 m) a ostatní pásma dostanou víc.");
            return new SchemaVysledek(new[] { p1, p2, p3, p4 }, souhrn, upoz);
        }
    }

    // ----- Útvary a šum hornin -----

    sealed record Najit(DruhUtvaru Druh, Utvar U, double X, double Y);

    static List<Najit> UtvaryOkoli(TvorbaUtvaru tv, double x0, double y0, double x1, double y1)
    {
        var o = new List<Najit>();
        foreach (var m in TvorbaUtvaru.Mrizka)
        {
            long gi0 = (long)Math.Floor(x0 / m.G), gi1 = (long)Math.Floor(x1 / m.G), gj0 = (long)Math.Floor(y0 / m.G), gj1 = (long)Math.Floor(y1 / m.G);
            for (long gi = gi0; gi <= gi1; gi++) for (long gj = gj0; gj <= gj1; gj++)
            {
                var u = tv.UtvarBunky(m.Druh, gi, gj); if (u is null) continue;
                o.Add(new Najit(m.Druh, u, (u.Box[0] + u.Box[3]) / 2, (u.Box[1] + u.Box[4]) / 2));
            }
        }
        return o;
    }

    static readonly (DruhUtvaru d, string n, uint b)[] Druhy = { (DruhUtvaru.Zila, "žíla", 0xFFD54F), (DruhUtvaru.Cocka, "čočka", 0x4DD0E1), (DruhUtvaru.Kras, "kras", 0xA1887F), (DruhUtvaru.Dome, "dóm", 0xF06292), (DruhUtvaru.Pipe, "komín", 0xB39DDB) };

    static (double xa, double xb, double zlo, double zhi) Okno(Utvar u, double extra)
    {
        double cx = (u.Box[0] + u.Box[3]) / 2, cz = (u.Box[2] + u.Box[5]) / 2, e = Math.Max(u.Box[3] - u.Box[0], u.Box[5] - u.Box[2]) / 2 + extra;
        return (cx - e, cx + e, Math.Max(0, cz - e), Math.Min(128, cz + e));
    }

    public static SchemaVysledek Utvary(SadaParametru s, KontextSchemat k)
    {
        if (k.Data is null) return SchemaVysledek.Prazdny("Bez dat generátoru se skutečná geologie nesestaví.");
        var p = Sv(s); var chyba = Kontrola(p, out var upoz); if (chyba is not null) return new SchemaVysledek(Array.Empty<SchemaPanel>(), new[] { chyba }, upoz);
        lock (Zam)
        {
            var g = Svet(p, k.Data); var (bx, by) = NajdiSev(g, p); double b = p.BlokM, mx = (bx + 1) * b, my = (by + 0.5) * b, pol = 160;
            var tv = new TvorbaUtvaru(g.Svet);
            var vse = UtvaryOkoli(tv, mx - pol, my - pol, mx + pol, my + pol);
            var panely = new List<SchemaPanel>(); var souhrn = new List<string>();
            souhrn.Add($"Referenční okolí: střed ({F(mx, "0")}, {F(my, "0")}) m, {F(2 * pol)} × {F(2 * pol)} m; útvarů v okně {vse.Count} (podle druhu: {string.Join(", ", Druhy.Select(d => $"{d.n} {vse.Count(v => v.Druh == d.d)}"))}).");

            // 1) mapa útvarů
            const int mw = 160; var tr = new byte[mw * mw];
            foreach (var v in vse)
            {
                int ci = (int)((v.X - (mx - pol)) / (2 * pol) * mw), cj = (int)((v.Y - (my - pol)) / (2 * pol) * mw), cls = Array.FindIndex(Druhy, d => d.d == v.Druh) + 1;
                for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) { int i = ci + di, j = cj + dj; if (i >= 0 && i < mw && j >= 0 && j < mw) tr[(mw - 1 - j) * mw + i] = (byte)cls; }
            }
            var pal = new uint[] { 0x14261F }.Concat(Druhy.Select(d => d.b)).ToArray(); var pop = new[] { "" }.Concat(Druhy.Select(d => d.n)).ToArray();
            panely.Add(new SchemaPanel("Útvary E84 v okolí (středy útvarů z TvorbaUtvaru.UtvarBunky; mřížka a četnost jsou pevné v kódu)", "x (m)", "y (m)", mx - pol, mx + pol, my - pol, my + pol)
            { Rastr = new SchemaRastr(mw, mw, tr, pal, pop), StejneMeritko = true, Vyska = 230, Pozn = PoznSvet });
            if (p.UtvaryKlicGd) souhrn.Add($"UtvaryKlicGd = ano: výška tvaru středu se pamatuje pod klíčem round(4·c); kolizí klíče (jiný přesný střed, stejný klíč) je v okně {tv.KolizeZs}.");
            else souhrn.Add("UtvaryKlicGd = ne: výška tvaru středu se pamatuje podle přesného středu, výsledek nezávisí na pořadí dotazů.");

            // 2) řez žílou (minerály, hostitelé A1)
            var zila = vse.Where(v => v.Druh == DruhUtvaru.Zila).OrderBy(v => (v.X - mx) * (v.X - mx) + (v.Y - my) * (v.Y - my)).FirstOrDefault();
            if (zila is not null)
            {
                var (xa, xb, zlo, zhi) = Okno(zila.U, 3);
                var rez = Rez(g, zila.Y, xa, xb, 96, null, zlo, zhi);
                panely.Add(new SchemaPanel($"Řez nejbližší žílou (y = {F(zila.Y, "0")} m): skutečné sloupce GeologieCs, vrstvy + útvar", "x (m)", "výška z (m)", xa, xb, rez.Zlo, rez.Zhi)
                { Rastr = Rastr(rez, k), Vyska = 230, Body = new[] { new SchemaBod("střed žíly", zila.U.P[0], zila.U.P[2], 0xFFFFFF, 4f) } });
                int min8 = rez.Tridy.Count(t => t == 8), min9 = rez.Tridy.Count(t => t == 9), peg = rez.Tridy.Count(t => t == Geologie.Utvary.Peg);
                souhrn.Add($"Žíla: pegmatit (38) {peg}, minerály 8 / 9: {min8} / {min9} buněk v řezu. {(p.A1Hostitele ? "A1Hostitele = ano: minerál je jen v hostitelské vrstvě (poradi_hornin / mineraly_hostitele), jinak zůstane pegmatit." : "A1Hostitele = ne: minerál se dá do žíly v libovolné vrstvě.")}");
            }
            else souhrn.Add("V okně není žádná žíla, řez žílou se nekreslí.");
            {
                var host = new HostiteleUtvaru(p.A1Hostitele, k.Data); var vrstvy = g.Geo.Katalog.Horniny.Where(r => r.Active && r.Idx <= 40 && r.Kind is "layer" or "seam").Select(r => r.Id).Distinct().ToList();
                souhrn.Add($"Hostitelé minerálů (HostiteleUtvaru.MineralOk): minerál 8 smí do {vrstvy.Count(v => host.MineralOk(8, v))} z {vrstvy.Count} vrstev, minerál 9 do {vrstvy.Count(v => host.MineralOk(9, v))} ({(p.A1Hostitele ? "A1Hostitele = ano" : "A1Hostitele = ne, bez omezení")}).");
            }

            // 3) řez dómem (pásmo sedimentů)
            var dome = vse.Where(v => v.Druh == DruhUtvaru.Dome).OrderBy(v => (v.X - mx) * (v.X - mx) + (v.Y - my) * (v.Y - my)).FirstOrDefault();
            if (dome is not null)
            {
                var (xa, xb, zlo, zhi) = Okno(dome.U, 4);
                var rez = Rez(g, dome.Y, xa, xb, 96, null, zlo, zhi);
                double cz = dome.U.P[2], zt = g.Svet.VyskaTvar(dome.X, dome.Y);
                var hr = g.Geo.Hranice(dome.X, dome.Y); double sedLo = double.NaN, sedHi = double.NaN;
                foreach (var h in hr) if (Pasmo(g.Geo.Katalog, h.Id) == 2) { sedLo = double.IsNaN(sedLo) ? h.Z0 : Math.Min(sedLo, h.Z0); sedHi = double.IsNaN(sedHi) ? h.Z1 : Math.Max(sedHi, h.Z1); }
                var cary = new List<SchemaCara>();
                if (!double.IsNaN(sedLo)) { cary.Add(new(false, sedLo, "pásmo sedimentů dole", 0xFFCA28)); cary.Add(new(false, sedHi, "nahoře", 0xFFCA28)); }
                panely.Add(new SchemaPanel($"Řez nejbližším dómem (y = {F(dome.Y, "0")} m): střed v z = {F(cz, "0.0")} m, výška tvaru {F(zt, "0.0")} m", "x (m)", "výška z (m)", xa, xb, rez.Zlo, rez.Zhi)
                { Rastr = Rastr(rez, k), Cary = cary, Vyska = 230, Body = new[] { new SchemaBod("střed dómu", dome.U.P[0], cz, 0xFFFFFF, 4f) } });
                souhrn.Add(p.DomPasmoSedimenty
                    ? $"DomPasmoSedimenty = ano: střed dómu leží v pásmu sedimentů (podle podílů pásem), zde z = {F(cz, "0.0")} m, sedimenty v tomto sloupci {(double.IsNaN(sedLo) ? "nejsou" : $"{F(sedLo, "0.0")}–{F(sedHi, "0.0")} m")}."
                    : $"DomPasmoSedimenty = ne: střed dómu je na 55–75 % výšky tvaru (zde z = {F(cz, "0.0")} m z {F(zt, "0.0")} m).");
            }
            else souhrn.Add("V okně není žádný dóm, řez dómem se nekreslí.");

            // 4) šum mocnosti hornin
            var sum1 = new SumHornin(g.Svet.H, true, k.Data); var sum0 = new SumHornin(g.Svet.H, false, k.Data);
            var kat = g.Geo.Katalog.Horniny.Where(r => r.Active && r.Idx <= 40 && r.Kind is "layer" or "seam").ToList();
            var vlastni = kat.Where(r => sum1.Parametry(r.Id) != SumHornin.Legacy).ToList();
            var vyber = (vlastni.Count > 0 ? vlastni : kat).OrderByDescending(r => sum1.Parametry(r.Id).Oktavy).ThenBy(r => sum1.Parametry(r.Id).Amplituda).FirstOrDefault();
            if (vyber is not null)
            {
                int nn = 241; var xs = Osa(mx - 600, mx + 600, nn); var a = new double[nn]; var l = new double[nn]; var sm = p.A10SumHornin ? sum1 : sum0;
                for (int i = 0; i < nn; i++) { a[i] = sum1.MocnostN01(vyber.Id, vyber.Idx, xs[i], my); l[i] = sum0.MocnostN01(vyber.Id, vyber.Idx, xs[i], my); }
                var par = sum1.Parametry(vyber.Id);
                panely.Add(new SchemaPanel($"Šum mocnosti horniny {vyber.Id} {k.Nazev(vyber.Id)} (SumHornin.MocnostN01): 0 = nejtenčí, 1 = nejtlustší vrstva", "x (m)", "poloha mezi Thick0 a Thick1", mx - 600, mx + 600, -0.02, 1.02)
                {
                    Serie = new[] { new SchemaSerie($"A10SumHornin ano: {F(par.MeritkoM, "0")} m, amplituda {F(par.Amplituda)}, {par.Oktavy} okt., pers. {F(par.Persistence)}", xs, a, p.A10SumHornin ? 0x4FC3F7u : 0x546E7Au, !p.A10SumHornin, p.A10SumHornin ? 2.5f : 1.5f),
                                    new SchemaSerie("A10SumHornin ne: původní šum 180 m, 1 oktáva", xs, l, p.A10SumHornin ? 0x546E7Au : 0x4FC3F7u, p.A10SumHornin, p.A10SumHornin ? 1.5f : 2.5f) },
                    Vyska = 150,
                });
                souhrn.Add($"A10SumHornin = {(p.A10SumHornin ? "ano" : "ne")}: {(vlastni.Count == kat.Count ? $"všech {kat.Count}" : $"{vlastni.Count} z {kat.Count}")} aktivních vrstevních hornin má v sum_hornin_v1.csv vlastní měřítko, amplitudu, oktávy a persistenci; {(p.A10SumHornin ? "ostatní" : "vypnutý přepínač (a všechny horniny)")} mají původní šum (180 m, 1 oktáva, amplituda 1).");
            }
            if (p.UtvaryKlicGd) upoz.Add("UtvaryKlicGd = ano: výška útvaru závisí na pořadí dotazů (kvůli porovnání s GDScriptem); pro běžné generování nechat vypnuto.");
            return new SchemaVysledek(panely, souhrn, upoz);
        }
    }

    // ----- Nitro sopky -----

    public static SchemaVysledek Nitro(SadaParametru s, KontextSchemat k)
    {
        if (k.Data is null) return SchemaVysledek.Prazdny("Bez dat generátoru se skutečná geologie nesestaví.");
        var p0 = ((ParametrySveta)s.Objekt("ParametrySveta")); var p = Sv(s, true); var chyba = Kontrola(p, out var upoz); if (chyba is not null) return new SchemaVysledek(Array.Empty<SchemaPanel>(), new[] { chyba }, upoz);
        lock (Zam)
        {
            var g = Svet(p, k.Data); var sez = g.Svet.Sopky.Seznam;
            if (sez.Count == 0) return new SchemaVysledek(Array.Empty<SchemaPanel>(), new[] { "Při těchto parametrech sopek (Sopek, výška, sklon, strop) se ve světě nevešla žádná sopka, nitro není co kreslit." }, upoz);
            var sop = sez[0]; double top = Math.Min(128, Math.Ceiling(sop.VyskaOkoli + sop.H + 3)), e = 1.1 * sop.R;
            var rez = Rez(g, sop.Y, sop.X - e, sop.X + e, 128, null, Math.Max(0, sop.VyskaOkoli - 12), top);
            var panel = new SchemaPanel($"Řez první sopkou světa (y = {F(sop.Y, "0")} m): skutečné sloupce GeologieCs, nitro = NitroSopky.Mat", "x (m)", "výška z (m)", sop.X - e, sop.X + e, rez.Zlo, rez.Zhi)
            { Rastr = Rastr(rez, k), Vyska = 260, Cary = new[] { new SchemaCara(true, sop.X, "osa", 0xFFFFFF) }, Pozn = PoznSvet };
            double rVent = Math.Max(p.SopkaPruduchRM, sop.Rc * 0.35), sl = Math.Max(p.SopkaSlupkaM, 0.5);
            var souhrn = new List<string> { $"Sopka: střed ({F(sop.X, "0")}, {F(sop.Y, "0")}) m, výška kužele {F(sop.H, "0.0")} m nad okolím {F(sop.VyskaOkoli, "0.0")} m, poloměr úpatí {F(sop.R, "0")} m, kráter hluboký {F(sop.D, "0.0")} m." };
            souhrn.Add(Zadano("Poloměr průduchu", p.SopkaPruduchRM, rVent, "m", "kód bere větší z SopkaPruduchRM a 35 % poloměru kráteru", 1e-6, "0.##"));
            souhrn.Add(Zadano("Tloušťka pruhu", p.SopkaSlupkaM, sl, "m", "kód bere nejméně 0,5 m", 1e-6, "0.##"));
            souhrn.Add($"Pruhy se střídají od povrchu kužele dolů po {F(sl)} m: lávu ({p.SopkaLavaId} {k.Nazev(p.SopkaLavaId)}) a popel ({p.SopkaPopelId} {k.Nazev(p.SopkaPopelId)}); v kuželi vysokém {F(sop.H, "0.0")} m je jich {F(Math.Ceiling(sop.H / sl), "0")}. Průduch (materiál {NitroSopky.Pruduch} {k.Nazev(NitroSopky.Pruduch)}) vede od dna kráteru dolů.");
            if (p0.Sopek < 1) upoz.Add("Sopek = 0: ve světě sopka není; náhled si pro řez jednu sopku přidá (jen v náhledu).");
            if (p.SopkaLavaId == p.SopkaPopelId) upoz.Add("SopkaLavaId a SopkaPopelId jsou stejné: pruhy se nerozliší, kužel je z jednoho materiálu.");
            foreach (var (nm, id) in new[] { ("SopkaLavaId", p.SopkaLavaId), ("SopkaPopelId", p.SopkaPopelId) })
                if (!k.Zna(id)) upoz.Add($"{nm} = {id} není v katalogu hornin (materialy_v1.csv): kód ho použije, ale klient pro něj nemá název a barvu.");
            if (p.SopkaSlupkaM < 0.5) upoz.Add($"SopkaSlupkaM {F(p.SopkaSlupkaM)} < 0,5: kód bere 0,5 m.");
            return new SchemaVysledek(new[] { panel }, souhrn, upoz);
        }
    }
}
