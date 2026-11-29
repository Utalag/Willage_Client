using WillagePrototyp.Ui;
using System.Linq;
using Godot;
using Willage.Gen.Api.Dto;
using Willage.Gen.Api.Konfigurator;
using Willage.Gen.Api.Vizual;
using Willage.Gen.Api.Sluzby;
using WillagePrototyp.Jadro;
using WillagePrototyp.Jadro.Uzly;

namespace WillagePrototyp.OknoGeneratoru;

/// <summary>
/// G-6 / G-7: náhled vybraného modulu. M1–M6 mají vlastní vrstvy (fasáda INahledyModulu: M1–M3 oblast funkce světa 0…4096 m, M4/M5 celá
/// planeta, M6 start 3 × 3 bloky), izolaci (M1 reliéf, M2 rozdíl M2−M1, M4 posun eroze, M5 jen klima, M6 jen hladina / jen prameny), body
/// (BodyNahledu: vodníci, oázy, prameny), tabulku pásem M5 (TabulkaPasem) a výběr úsečky řezu dvěma kliky (signál UseckaVybrana v metrech).
/// M7 dál ukazuje vrstvy hotové planety (NahledVrstvy, G-5). Vrstva 7d (zvodnělá zóna) je zástupná – Jan odložil.
/// </summary>
[GlobalClass]
public partial class NahledModulu : VBoxContainer
{
    [Signal] public delegate void UseckaVybranaEventHandler(Vector2 odM, Vector2 doM);
    /// <summary>Gen-UI 5: uživatel zvolil v rozbalovátku vrstvu a tím změnil stav izolace (0 vypnuto, k = k-tá izolační vrstva). Programové NastavIzolaci signál nevysílá.</summary>
    [Signal] public delegate void IzolaceVybranaEventHandler(int stav);

    [Export(PropertyHint.Range, "16,1024,16")] public int Rozliseni { get; set; } = 256;
    /// <summary>Rozlišení pro pomalé vrstvy (materiál povrchu M3 ~1,7 s při 256²).</summary>
    [Export(PropertyHint.Range, "16,1024,16")] public int RozliseniPomale { get; set; } = 128;
    /// <summary>G-7: rozlišení M6 (hladina 7c je drahá: ~113 uzlů na vzorek).</summary>
    [Export(PropertyHint.Range, "16,1024,16")] public int RozliseniVody { get; set; } = 128;

    OptionButton _volba = null!;
    SegmentovyPrepinac _zalozky = null!; Label _velikost = null!;
    Nahled3DTorus _torus = null!;
    LegendaUi _legenda = null!; PanelStatistika? _souhrn;
    /// <summary>Gen-UI 9: legenda vrstvy z reálných hodnot mapy (podíly plochy, barvy z palety).</summary>
    public LegendaUi Legenda => _legenda;
    public PanelStatistika? Souhrn => _souhrn;
    /// <summary>Index záložky „Torus (3D)“ (M0, M7) – není vrstva rozbalovátka.</summary>
    public const int Zalozka3D = 1000;
    /// <summary>Gen-UI 8: je zvolen 3D náhled toru (mapa planety omotaná na torus v SubViewportu).</summary>
    public bool Je3D { get; private set; }
    public Nahled3DTorus Torus3D => _torus;
    public SegmentovyPrepinac Zalozky => _zalozky;
    /// <summary>Gen-UI 8: popisek velikosti náhledu (např. „4 096 × 4 096 m · 256 × 256 px“).</summary>
    public string VelikostText => _velikost.Text;
    TextureRect _mapa = null!;
    UseckaRezu _usecka = null!;
    Label _info = null!, _zastaraly = null!;
    ZastaralostNahledu? _zast; bool _ceka;
    public bool ZnackaViditelna => _zastaraly.Visible;
    public string ZnackaText => _zastaraly.Text;
    BodyNahledu _body = null!;
    public TabulkaPasem Pasma { get; private set; } = null!;
    public BodyNahledu BodyMapy => _body;
    /// <summary>G-7: oblast náhledu v metrech (null = výchozí oblast modulu: M1–M3 svět 4096 m, M4/M5 planeta, M6 start 3 × 3). Platí do změny modulu.</summary>
    public Rect2? Oblast { get; private set; }
    /// <summary>Stav izolace (0 vypnuto, k = k-tá izolační vrstva modulu).</summary>
    public int StavIzolace { get; private set; }
    public NahledVrstvy Nahled { get; private set; } = null!;
    public TextureRect MapaModulu => _mapa;
    public string Modul { get; private set; } = "";
    public bool Izolace { get; private set; }
    public VrstvaNahleduDto? VrstvaModulu { get; private set; }
    public int PrijatychNahledu { get; private set; }
    public Vector2 UseckaOdM { get; private set; }
    public Vector2 UseckaDoM { get; private set; }
    VrstvaNahleduDto[] _vrstvyM = System.Array.Empty<VrstvaNahleduDto>();
    VrstvaMapyDto[] _vrstvyP = { VrstvaMapyDto.Vyska };
    long _uloha = -1;
    Vector2? _prvniKlik;

    public bool VlastniNahled => _vrstvyM.Length > 0;

    public override void _Ready()
    {
        _volba = GetNode<OptionButton>("Volba"); _zalozky = GetNode<SegmentovyPrepinac>("Zalozky"); _velikost = GetNode<Label>("Velikost"); _torus = GetNode<Nahled3DTorus>("Torus3D"); _legenda = GetNode<LegendaUi>("Legenda"); _souhrn = GetNodeOrNull<PanelStatistika>("%SouhrnNahledu"); Nahled = GetNode<NahledVrstvy>("Nahled");
        _mapa = GetNode<TextureRect>("Mapa"); _usecka = GetNode<UseckaRezu>("Mapa/Usecka"); _info = GetNode<Label>("Info"); _zastaraly = GetNode<Label>("Zastaraly");
        _body = GetNode<BodyNahledu>("Mapa/Body"); Pasma = GetNode<TabulkaPasem>("Pasma");
        _mapa.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize; _mapa.StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered;
        _mapa.TextureFilter = TextureFilterEnum.Nearest;
        _volba.ItemSelected += i => { Ukaz((int)i); PrevezmiIzolaciZVolby((int)i); };
        _zalozky.Zvolena += i =>
        {
            if (i == Zalozka3D) { Zobraz3D(true); return; }
            Zobraz3D(false); _volba.Select(i); Ukaz(i); PrevezmiIzolaciZVolby(i);
        };
        _mapa.GuiInput += Klik;
        _mapa.Resized += PrekresliUsecku;
        var j = WillageJadro.Instance; if (j is null) return;
        j.NahledModuluHotov += (id, m, v, t) =>
        {
            if (id != _uloha) return;
            _mapa.Texture = t; PrijatychNahledu++; _ceka = false; ObnovZnacku();
            var n = j.PosledniNahled!;
            _velikost.Text = VelikostNahledu(n.Nx, n.Ny, n.KrokM);
            _legenda.Nastav("Legenda: " + PopisModulu.Vrstva(n.Vrstva), LegendaNahledu.Polozky(n, j.MaterialyDto));
            _souhrn?.Nastav($"Souhrn náhledu: {n.Modul} · {PopisModulu.Zalozka(n.Vrstva)}", SouhrnNahledu.Radky(n).Select(r => (r.Ikona, r.Popisek, r.Hodnota)));
            _info.Text = (n.Zastupny ? "[zástupné] " : "") + n.Popis + "\n" + string.Join(", ", n.Cisla.Where(c => !c.Key.StartsWith("ms_")).Select(c => $"{c.Key} {c.Value:0.###}"))
                + (n.Body is null ? "" : $" · bodů {n.Body.Count}") + $" · {n.Nx}×{n.Ny} po {n.KrokM:0.#} m · {n.Ms:F0} ms";
            PrekresliUsecku();
        };
        j.MapaHotova += (_, _, t) =>
        {
            if (VlastniNahled) return;
            _velikost.Text = $"mapa planety {t.GetWidth()} × {t.GetHeight()} px (zmenšení {Nahled.Zmenseni}×)";
            if (Je3D) _torus.Nastav(Nahled.Texture);
        };
        j.PlanetaHotova += _ => { if (VlastniNahled && Modul != "") Ukaz(_volba.Selected); };
    }

    /// <summary>Gen-UI 6: značka „zastaralý náhled“ – modul je neplatný (změna parametru) nebo se právě počítá nový náhled; mapa se ztmaví.</summary>
    public void PripojZastaralost(ZastaralostNahledu z) { _zast = z; z.Zmenena += ObnovZnacku; }

    void ObnovZnacku()
    {
        bool zast = _zast?.Zastaraly(Modul) ?? false;
        bool ukaz = (zast || _ceka) && Modul != "" && !(NahledyModuluApi.VrstvyModulu(Modul).Count == 0 && !zast);
        _zastaraly.Visible = ukaz;
        _zastaraly.Text = zast ? "⚠ Zastaralý náhled – parametr se změnil, přepočítej"
            : "obnovuji náhled …";
        var t = zast ? new Color(0.62f, 0.62f, 0.62f) : Colors.White;
        _mapa.Modulate = t; Nahled.Modulate = t;
    }

    public void NastavModul(string modul)
    {
        Modul = modul; Izolace = false; StavIzolace = 0; Oblast = null; _prvniKlik = null; _body.Body.Clear(); _body.QueueRedraw();
        _vrstvyM = NahledyModuluApi.VrstvyModulu(modul).ToArray();
        _volba.Clear();
        if (VlastniNahled) foreach (var v in _vrstvyM) _volba.AddItem(v.ToString());
        else { _vrstvyP = Willage.Gen.Api.Konfigurator.Konfigurator.VrstvyModulu(modul).ToArray(); foreach (var v in _vrstvyP) _volba.AddItem("planeta: " + v); }
        _legenda.Visible = false; if (!VlastniNahled && _souhrn is not null) _souhrn.Visible = false;
        _mapa.Visible = VlastniNahled; _info.Visible = false; Nahled.Visible = !VlastniNahled; _torus.Visible = false;
        Pasma.Visible = modul == "M5"; if (modul == "M5") Pasma.Obnov();
        var zal = Enumerable.Range(0, _volba.ItemCount).Select(i => (VlastniNahled ? PopisModulu.Zalozka(_vrstvyM[i]) : "Mapa: " + PopisModulu.VrstvaPlanety(_vrstvyP[i]), i));
        _zalozky.Nastav(VlastniNahled ? zal : zal.Prepend(("Torus (3D)", Zalozka3D)));
        Je3D = false; _torus.Visible = false;
        _velikost.Text = ""; if (KartaPanel.Nahoru(this) is { } karta) karta.NastavNadpis(PopisModulu.Pro(modul).NahledNadpis);
        _volba.Select(0); Ukaz(0); ObnovZnacku();
        if (!VlastniNahled) Zobraz3D(true);   // jako v návrhu M0: výchozí záložka je Torus (3D)
        if (VlastniNahled)
        {
            // výchozí úsečka: M1/M2 řádek startu přes svět 4096 m, M3/M6 řez nástrojů „rez“ / „eroze rez“ (x 2000…2096, y 1984), M4/M5 přes planetu
            var (od, @do) = VychoziUsecka(modul);
            NastavUsecku(od, @do);
        }
    }

    public static (Vector2 od, Vector2 @do) VychoziUsecka(string modul) => modul switch
    {
        "M3" or "M6" => (new Vector2(2000, 1984), new Vector2(2096, 1984)),
        "M4" or "M5" => (new Vector2(0, 1984), new Vector2(31360, 1984)),
        _ => (new Vector2(0, 1984), new Vector2(4096, 1984)),
    };

    /// <summary>Izolace modulu: 0 = zpět na první vrstvu, k = k-tá izolační vrstva (M1 reliéf, M2 rozdíl, M4 posun eroze, M5 jen klima, M6 jen hladina / jen prameny).</summary>
    public void NastavIzolaci(int stav)
    {
        var iz = NahledyModuluApi.IzolacniVrstvy(Modul); if (iz.Count == 0) return;
        StavIzolace = System.Math.Clamp(stav, 0, iz.Count); Izolace = StavIzolace > 0;
        int i = Izolace ? System.Array.IndexOf(_vrstvyM, iz[StavIzolace - 1]) : 0;
        _volba.Select(i); Ukaz(i);
    }

    void PrevezmiIzolaciZVolby(int i)
    {
        if (!VlastniNahled) return;
        int st = System.Array.IndexOf(NahledyModuluApi.IzolacniVrstvy(Modul).ToArray(), _vrstvyM[i]) + 1;   // 0 = vrstva není izolační
        if (st == StavIzolace) return;
        StavIzolace = st; Izolace = st > 0;
        EmitSignal(SignalName.IzolaceVybrana, st);
    }

    public OptionButton VolbaVrstvy => _volba;

    /// <summary>Přepne mezi 3D torusem a plochou mapou planety (jen M0, M7). 3D bere texturu mapy typů biomů.</summary>
    public void Zobraz3D(bool zap)
    {
        if (VlastniNahled) zap = false;
        Je3D = zap; _torus.Visible = zap; Nahled.Visible = !zap && !VlastniNahled;
        if (zap)
        {
            _zalozky.Vyber(Zalozka3D);
            if (Nahled.Vrstva != Willage.Gen.Api.Dto.VrstvaMapyDto.Biom) { Nahled.Vrstva = Willage.Gen.Api.Dto.VrstvaMapyDto.Biom; if (WillageJadro.Instance?.PosledniVysledek is not null) Nahled.Obnov(); }
            _torus.Nastav(Nahled.Texture);
        }
        else if (!VlastniNahled) Ukaz(_volba.Selected);
    }

    public void NastavIzolaci(bool zap) => NastavIzolaci(zap ? 1 : 0);

    /// <summary>G-7: náhled jiné oblasti (metry), např. M6 u pobřeží; přepočte aktuální vrstvu.</summary>
    public void NastavOblast(Rect2? oblastM) { Oblast = oblastM; Ukaz(_volba.Selected); }

    public void VyberVrstvu(VrstvaNahleduDto v) { int i = System.Array.IndexOf(_vrstvyM, v); if (i >= 0) { _volba.Select(i); Ukaz(i); } }

    /// <summary>Velikost náhledu v metrech a pixelech, např. „4 096 × 4 096 m · 256 × 256 px“.</summary>
    public static string VelikostNahledu(int nx, int ny, double krokM) => $"{FormatyUi.Cislo(nx * krokM)} × {FormatyUi.Cislo(ny * krokM)} m · {nx} × {ny} px";

    void Ukaz(int i)
    {
        if (i >= 0 && i < _volba.ItemCount) _zalozky.Vyber(i);
        var j = WillageJadro.Instance; if (j is null || i < 0) return;
        if (!VlastniNahled)
        {
            var v = _vrstvyP[System.Math.Min(i, _vrstvyP.Length - 1)];
            bool zmena = Nahled.Vrstva != v; Nahled.Vrstva = v;
            if ((zmena || Nahled.Texture is null) && j.PosledniVysledek is not null) Nahled.Obnov();
            return;
        }
        if (j.PosledniVysledek is null) { _info.Text = "planeta zatím nespočtená"; return; }
        VrstvaModulu = _vrstvyM[i];
        int roz = VrstvaModulu == VrstvaNahleduDto.MaterialPovrchu ? RozliseniPomale : Modul == "M6" ? RozliseniVody : Rozliseni;
        _uloha = j.NahledModulu(Modul, (int)VrstvaModulu, roz, Oblast); _ceka = true; ObnovZnacku();
        _info.Text = $"počítám {Modul}.{VrstvaModulu} {roz}×{roz} …";
    }

    // ---- úsečka řezu: pixel textury ↔ metry ↔ plocha prvku ----
    (Vector2 off, float meritko)? Prevod()
    {
        if (_mapa.Texture is not Texture2D t) return null;
        var ts = t.GetSize(); var s = _mapa.Size; float k = System.Math.Min(s.X / ts.X, s.Y / ts.Y);
        return ((s - ts * k) / 2, k);
    }

    Vector2 NaMetry(Vector2 plocha)
    {
        var n = WillageJadro.Instance?.PosledniNahled; var p = Prevod();
        if (n is null || p is null) return Vector2.Zero;
        var px = (plocha - p.Value.off) / p.Value.meritko;
        return new Vector2((float)(n.X0M + px.X * n.KrokM), (float)(n.Y0M + px.Y * n.KrokM));
    }

    Vector2? NaPlochu(Vector2 m)
    {
        var n = WillageJadro.Instance?.PosledniNahled; var p = Prevod();
        if (n is null || p is null) return null;
        return p.Value.off + new Vector2((float)((m.X - n.X0M) / n.KrokM), (float)((m.Y - n.Y0M) / n.KrokM)) * p.Value.meritko;
    }

    void Klik(InputEvent e)
    {
        if (e is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } mb || !VlastniNahled) return;
        var m = NaMetry(mb.Position);
        if (_prvniKlik is null) { _prvniKlik = m; _usecka.Od = NaPlochu(m); _usecka.Do = null; _usecka.QueueRedraw(); return; }
        var a = _prvniKlik.Value; _prvniKlik = null;
        NastavUsecku(a, m);
    }

    /// <summary>Nastaví úsečku řezu v metrech (jako dva kliky) a vyšle UseckaVybrana.</summary>
    public void NastavUsecku(Vector2 odM, Vector2 doM)
    {
        UseckaOdM = odM; UseckaDoM = doM; PrekresliUsecku();
        EmitSignal(SignalName.UseckaVybrana, odM, doM);
    }

    /// <summary>Simulace kliku v pixelech textury (testy): převod pixel → plocha → metry jako u myši.</summary>
    public void KlikniNaPixel(Vector2 pixel)
    {
        var p = Prevod(); if (p is null) return;
        var ev = new InputEventMouseButton { Pressed = true, ButtonIndex = MouseButton.Left, Position = p.Value.off + pixel * p.Value.meritko };
        Klik(ev);
    }

    void PrekresliUsecku()
    {
        if (_prvniKlik is null) { _usecka.Od = NaPlochu(UseckaOdM); _usecka.Do = NaPlochu(UseckaDoM); }
        _usecka.QueueRedraw();
        // G-7: body náhledu (null = izolace bez bodů)
        _body.Body.Clear();
        var n = WillageJadro.Instance?.PosledniNahled;
        if (n?.Body is { } b && n.Modul == Modul)
            foreach (var q in b) if (NaPlochu(new Vector2((float)q.X, (float)q.Y)) is Vector2 p) _body.Body.Add((p, q.Druh, q.QLs));
        _body.QueueRedraw();
    }
}
