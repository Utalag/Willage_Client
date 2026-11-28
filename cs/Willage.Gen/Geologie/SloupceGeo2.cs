using System.Collections.Concurrent;
using Willage.Gen.Data;
using Willage.Gen.Geo2;
using Willage.Gen.Geo2.E84;
using Willage.Gen.Jadro;
using Willage.Gen.Svet;

namespace Willage.Gen.Geologie;

/// <summary>Izolace sloupce pro náhled M3 (G-6): vše, jen vrstvy (bez útvarů, skarnu a nitra sopek), jen útvary + skarn + nitro sopek (ostatní 0).</summary>
public enum RezimIzolace { Vse, JenVrstvy, JenUtvary }

/// <summary>
/// Sloupce geologie z GEO2 (K7): výchozí <see cref="KontextBloku.Sloupec"/> (běhy + raster) v bloku 128 m světa, převedené na dnešní bajtový
/// sloupec (<see cref="ProstorVody.DoSloupce"/>: vzduch i volný prostor = 0). Dva zdroje se stejným výsledkem (ověřeno <c>--jen=GEO2K7</c>):
/// líný kontext celého světa (<see cref="KontextBloku.Liny"/>, řídké dotazy – body, náhledy přes celý svět) a kontext bloku
/// (hustá práce: blok dostane vlastní připravený kontext až po <see cref="PrahSloupcu"/> sloupcích, drží se v omezené paměti LRU).
/// Vláknově bezpečné: kontexty se čtou souběžně (jako ve V8), sestavení bloku proběhne jednou. Sdílí ho všechny klony <see cref="GeologieCs"/>.
/// </summary>
public sealed class SloupceGeo2
{
    private const double C = GeologyGridConstants.CellM, Zmax = GeologyGridConstants.ColumnM;
    private static readonly int N = GeologyGridConstants.CellsPerColumnHeight;

    private readonly SvetFn _svet;
    // vlastní GeoVrstvy pro GEO2 (zásobník vrstev, tělesa; v kontextu se jen čte), katalog a sada událostí – líně při prvním bloku
    private readonly Lazy<(GeoVrstvy Geo, KatalogGeo2 Kat, string Json)> _zaklad;
    private readonly int _vlaken, _kapacita;
    private readonly object _zamek = new();
    private ConcurrentDictionary<(long, long), Lazy<Blok>> _bloky = new();
    private readonly LinkedList<(long, long)> _poradi = new();
    private ConcurrentDictionary<(long, long), int> _pocty = new();
    private Lazy<(KontextBloku K, int IdxSopka)> _liny;
    /// <summary>Kolik sloupců bloku se vezme z líného kontextu, než se bloku sestaví vlastní (příprava bloku ≈ 1–2 s, líný sloupec ≈ 1 ms).</summary>
    public const int PrahSloupcu = 512;
    private object? _eroze;                  // kontexty závisí na povrchu: změna eroze (M7) je zahodí

    private sealed record Blok(KontextBloku K, int IdxSopka);

    public double BlokM { get; }
    /// <summary>Počet sestavených kontextů bloků (diagnostika).</summary>
    public int Sestaveno => _sestaveno;
    private int _sestaveno;

    public SloupceGeo2(SvetFn svet, DataSveta d, int kapacitaBloku = 16, int vlaken = 0)
    {
        _svet = svet;
        _zaklad = new(() => (new GeoVrstvy(svet, d), KatalogGeo2.ZeSouboru(d.KatalogMaterialu), SadaE84.Json(d)), LazyThreadSafetyMode.ExecutionAndPublication);
        _vlaken = vlaken; _kapacita = Math.Max(2, kapacitaBloku);
        BlokM = svet.P.BlokM;
        _eroze = svet.Eroze;
        _liny = NovyLiny();
    }

    private Lazy<(KontextBloku, int)> NovyLiny() => new(() =>
    {
        var z = _zaklad.Value;
        var r = KompilatorChronologie.Kompiluj(UdalostiJson.Nacti(z.Json), z.Kat, new TovarnaE84(z.Geo, indexBloku: true), MoznostiKompilace.Vychozi);
        if (!r.Ok) throw new InvalidOperationException("GEO2: kompilace chronologie selhala: " + r.Zprava);
        return (KontextBloku.Liny(r.Chronologie!), r.Chronologie!.IndexUdalosti("sopka"));
    }, LazyThreadSafetyMode.ExecutionAndPublication);

    private void HlidejErozi()
    {
        if (!ReferenceEquals(_eroze, _svet.Eroze))
            lock (_zamek) { if (!ReferenceEquals(_eroze, _svet.Eroze)) { _bloky = new(); _poradi.Clear(); _pocty = new(); _liny = NovyLiny(); _eroze = _svet.Eroze; } }
    }

    private static (long, long) Klic(double x, double y, double s) => ((long)Math.Floor(x / s), (long)Math.Floor(y / s));

    /// <summary>Kontext pro bod: připravený blok, je-li v paměti, jinak líný (stejný výsledek).</summary>
    private (KontextBloku K, int IdxSopka) ProBod(double x, double y)
    {
        HlidejErozi();
        if (_bloky.TryGetValue(Klic(x, y, BlokM), out var lz) && lz.IsValueCreated) return (lz.Value.K, lz.Value.IdxSopka);
        return _liny.Value;
    }

    /// <summary>Kontext pro sloupec: blok po <see cref="PrahSloupcu"/> sloupcích (nebo už v paměti), dřív líný.</summary>
    private (KontextBloku K, int IdxSopka) ProSloupec(double x, double y)
    {
        HlidejErozi();
        var key = Klic(x, y, BlokM);
        if (!_bloky.ContainsKey(key) && _pocty.AddOrUpdate(key, 1, (_, n) => n + 1) <= PrahSloupcu) return _liny.Value;
        var b = Ziskej(x, y);
        return (b.K, b.IdxSopka);
    }

    private Blok Ziskej(double x, double y)
    {
        var key = Klic(x, y, BlokM);
        var mapa = _bloky;
        var lz = mapa.GetOrAdd(key, k => new Lazy<Blok>(() => Sestav(k), LazyThreadSafetyMode.ExecutionAndPublication));
        lock (_zamek)
        {
            var n = _poradi.Find(key);
            if (n is not null) _poradi.Remove(n);
            _poradi.AddFirst(key);
            while (_poradi.Count > _kapacita) { var old = _poradi.Last!.Value; _poradi.RemoveLast(); mapa.TryRemove(old, out _); }
        }
        return lz.Value;
    }

    private Blok Sestav((long, long) k)
    {
        var o = OblastBloku.Ctverec(k.Item1 * BlokM, k.Item2 * BlokM, BlokM);
        var z = _zaklad.Value;
        var (ctx, r) = KontextBlokuE84.Sestav(z.Geo, z.Kat, z.Json, o, null, _vlaken);
        if (!r.Ok) throw new InvalidOperationException("GEO2: kompilace chronologie selhala: " + r.Zprava);
        Interlocked.Increment(ref _sestaveno);
        return new Blok(ctx, ctx.Chronologie.IndexUdalosti("sopka"));
    }

    /// <summary>Vzorky sloupce (512 buněk po 0,25 m, středy buněk) z běhů GEO2.</summary>
    public void Vzorky(double x, double y, Span<Vzorek> cil) => ProSloupec(x, y).K.Sloupec(x, y, 0.0, C, cil);

    /// <summary>Bajtový sloupec jako <c>GeoVrstvy.VyplnSloupec</c> (nad povrchem a v dutině 0).</summary>
    public byte[] Sloupec(double x, double y)
    {
        var v = new Vzorek[N]; Vzorky(x, y, v);
        var m = new byte[N]; Span<TridaVody> t = stackalloc TridaVody[N];
        ProstorVody.DoSloupce(v, m, t);
        return m;
    }

    /// <summary>
    /// Sloupec s izolací pro náhled M3, filtr podle události GEO2: „jen vrstvy“ = stav po události <c>zasobnik</c> (<see cref="ChronologieGeo2.BodPred"/>),
    /// „jen útvary“ = buňky, jejichž geometrický původ není <c>zasobnik</c> nebo prošly transformací (skarn), jinak 0. Hra ani klíče to nečtou.
    /// </summary>
    public byte[] SloupecRezim(double x, double y, RezimIzolace rezim)
    {
        if (rezim == RezimIzolace.Vse) return Sloupec(x, y);
        var ctx = ProSloupec(x, y).K; var c = ctx.Chronologie;
        int iz = c.IndexUdalosti("zasobnik");
        var m = new byte[N];
        if (rezim == RezimIzolace.JenUtvary)
        {
            var v = new Vzorek[N]; ctx.Sloupec(x, y, 0.0, C, v);
            for (int k = 0; k < N; k++)
                if (ProstorVody.Trida(v[k]) == TridaVody.Hornina && (v[k].GeoUdalost != iz || v[k].PocetTransformaci > 0)) m[k] = (byte)v[k].Material;
            return m;
        }
        double zPov = ctx.Povrch(x, y);
        for (int k = 0; k < N; k++)
        {
            double z = (k + 0.5) * C;
            if (z > zPov) break;
            var s = Vzorek.Z(c.BodPred(iz + 1, x, y, z, zPov));
            if (ProstorVody.Trida(s) == TridaVody.Hornina) m[k] = (byte)s.Material;
        }
        return m;
    }

    /// <summary>Maska buněk nitra sopky (vzorek s geometrickým původem v události <c>sopka</c>), nebo null, když ve sloupci žádná není.</summary>
    public bool[]? NitroSopky(double x, double y)
    {
        var b = ProSloupec(x, y); if (b.IdxSopka < 0) return null;
        var v = new Vzorek[N]; b.K.Sloupec(x, y, 0.0, C, v);
        bool[]? m = null;
        for (int k = 0; k < N; k++) if (v[k].GeoUdalost == b.IdxSopka) (m ??= new bool[N])[k] = true;
        return m;
    }

    /// <summary>Materiál v bodě (vzorek GEO2; vzduch a volný prostor = 0), jako <c>GeoVrstvy.Bod</c>.</summary>
    public int Material(double x, double y, double z)
    {
        var v = ProBod(x, y).K.Vzorek(x, y, z);
        return ProstorVody.Trida(v) == TridaVody.Hornina ? v.Material : 0;
    }

    public bool VNitruSopky(double x, double y, double z)
    {
        var b = ProBod(x, y);
        return b.IdxSopka >= 0 && b.K.Vzorek(x, y, z).GeoUdalost == b.IdxSopka;
    }
}
