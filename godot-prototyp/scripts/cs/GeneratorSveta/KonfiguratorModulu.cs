using WillagePrototyp.Ui;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Willage.Gen.Api.Dto;
using Willage.Gen.Api.Konfigurator;
using WillagePrototyp.Jadro;

namespace WillagePrototyp.OknoGeneratoru;

/// <summary>
/// G-5: konfigurátor vybraného modulu = jedna funkční vrstva (jako GeoLab). Editory se generují ze schématu přes
/// Konfigurator.Sestav (skupiny → EditorParametru). Akce: Přepočítat modul + závislé, Výchozí hodnoty modulu,
/// Izolovat vrstvu (M1–M6). Nehotové moduly (M6d, M8, M9) ukážou jen krátký text bez editorů.
/// Dětské uzly (Nadpis, Akce/*, Stav, Svitek/Parametry, Nehotovy) jsou ve scéně GeneratorSveta.tscn.
/// </summary>
[GlobalClass]
public partial class KonfiguratorModulu : VBoxContainer
{
    [Signal] public delegate void PostavenEventHandler(string modul, int editoru);
    /// <summary>G-6: izolace vrstvy modulu – M1/M2 0 vyp / 1 zap (izolační vrstva náhledu), M3 režim řezu 0 vše / 1 jen vrstvy / 2 jen útvary.</summary>
    [Signal] public delegate void IzolaceZmenenaEventHandler(string modul, int stav);

    public int StavIzolace { get; private set; }

    public string Modul { get; private set; } = "";
    public PopisKonfiguratoru? Popis { get; private set; }
    public int Postaveni { get; private set; }
    bool _potvrzena;
    readonly Dictionary<string, EditorParametru> _editory = new();
    readonly List<SkupinaParametru> _skupiny = new();
    readonly List<RozsahParametru> _rozsahy = new();
    /// <summary>Gen-UI 3: sbalení skupin pamatované za běhu okna (klíč „M4/Koryto“); bez záznamu je rozbalená jen první skupina modulu.</summary>
    readonly Dictionary<string, bool> _rozbaleno = new();
    HledaniLista _hledani = null!;
    PanelContainer _napPanel = null!; Label _napText = null!; string _napId = "";
    /// <summary>Gen-UI 4: panel nápovědy pod parametry (po stisku „?“); NapovedaId = parametr, jehož nápověda je vidět ("" = panel skrytý).</summary>
    public string NapovedaId => _napPanel.Visible ? _napId : "";
    public string NapovedaPanelText => _napText.Text;
    public PanelContainer NapovedaPanel => _napPanel;
    public string NadpisTooltip => _nadpis.TooltipText;
    string _dotaz = "";
    public IReadOnlyList<SkupinaParametru> Skupiny => _skupiny;
    public string Dotaz => _dotaz;
    public HledaniLista Hledani => _hledani;
    public int ViditelnychEditoru => _editory.Values.Count(e => e.IsVisibleInTree());

    const string ObecnaScena = "res://nastroje/ui/SkupinaParametru.tscn";
    static readonly System.Collections.Generic.Dictionary<string, PackedScene> _sceny = new();
    /// <summary>Gen-UI 10: scéna bloku podle tabulky ilustrací (sloupec scena); bez záznamu obecná scéna skupiny.</summary>
    static PackedScene ScenaSkupiny(string modul, string skupina)
    {
        string cesta = KatalogIlustraciUi.Najdi(modul, skupina) is { Scena: { Length: > 0 } sc } ? sc : ObecnaScena;
        if (!_sceny.TryGetValue(cesta, out var ps)) _sceny[cesta] = ps = GD.Load<PackedScene>(cesta);
        return ps;
    }
    Label _nadpis = null!, _stav = null!, _popisModulu = null!;
    TextureRect _ikona = null!;
    StavovyStitek _stitek = null!;
    /// <summary>Gen-UI 8: štítek stavu modulu v hlavičce (SPOČÍTÁNO / PROBÍHÁ / CHYBA / NEAKTIVNÍ).</summary>
    public StavovyStitek Stitek => _stitek;
    void ObnovStitek()
    {
        var m = WillageJadro.Instance?.PosledniModuly.FirstOrDefault(x => x.Id == Modul);
        if (m is not null) _stitek.Nastav(m.Stav == Willage.Gen.Api.Dto.StavModuluDto.Ceka && WillageJadro.Instance?.Bezi is not null ? "Bezi" : m.Stav.ToString());
    }
    Button _ulozitSadu = null!;
    VBoxContainer _parametry = null!;
    Label _nehotovy = null!;
    Button _prepocitat = null!, _vychozi = null!, _izolovat = null!;

    public IEnumerable<EditorParametru> Editory => _editory.Values;
    public EditorParametru? Editor(string id) => _editory.TryGetValue(id, out var e) ? e : null;
    public string StavText => _stav.Text;

    public override void _Ready()
    {
        _nadpis = GetNode<Label>("%Nadpis"); _popisModulu = GetNode<Label>("%Popis"); _ikona = GetNode<TextureRect>("%Ikona"); _stitek = GetNode<StavovyStitek>("%Stitek");
        _stav = GetNode<Label>("Stav"); _ulozitSadu = GetNode<Button>("Akce/UlozitSadu");
        _parametry = GetNode<VBoxContainer>("Svitek/Parametry"); _nehotovy = GetNode<Label>("Nehotovy");
        _prepocitat = GetNode<Button>("Akce/Prepocitat"); _vychozi = GetNode<Button>("Akce/Vychozi");
        _izolovat = GetNode<Button>("Akce/Izolovat");
        _izolovat.Pressed += PrepniIzolaci;
        _hledani = GetNode<HledaniLista>("Hledani");
        _napPanel = GetNode<PanelContainer>("NapovedaPanel"); _napText = GetNode<Label>("NapovedaPanel/Text");
        _nadpis.MouseFilter = MouseFilterEnum.Pass;
        _hledani.DotazZmenen += Hledej;
        _hledani.SbalitVse += () => NastavVsechnySkupiny(false);
        _hledani.RozbalitVse += () => NastavVsechnySkupiny(true);
        _nehotovy.Visible = false;
        var j = WillageJadro.Instance; if (j is null) { _stav.Text = "jádro chybí (autoload WillageJadro)"; return; }
        j.ModulySeznam += _ => ObnovStitek();
        j.ModulHotov += (_, _, _, _) => ObnovStitek();
        j.PraceSelhala += (_, _, _) => { if (Modul != "") _stitek.Nastav("Chyba"); };
        _prepocitat.Pressed += () => { j.Generuj(); _stav.Text = $"přepočet {Modul} a závislých: {string.Join(", ", Konfigurator.Zavisle(j.PosledniModuly, Modul))} (neplatné moduly, ostatní z paměti)"; };
        _vychozi.Pressed += VychoziModulu;
        j.ParametryModulu += (m, _) => { if (m == Modul) Postav(j.ParametryDto(m)); };
        j.ParametrZmenen += (id, prijato, duvod, neplatne) =>
        {
            if (id.EndsWith(":*")) { if (id == Modul + ":*") _stav.Text = $"{Modul}: výchozí hodnoty, neplatné: {(neplatne.Length == 0 ? "nic" : string.Join(", ", neplatne))}"; return; }
            if (id == "*") { if (Modul != "") j.Parametry(Modul); _stav.Text = "výchozí hodnoty všech modulů, neplatné: " + string.Join(", ", neplatne); return; }
            if (!_editory.TryGetValue(id, out var e)) return;
            e.Oznac(prijato, duvod);
            if (prijato && j.ParametryDto(Modul).FirstOrDefault(p => p.Id == id) is { } dto) e.NastavHodnotu(dto.Hodnota);   // změna odjinud (seed v liště)
            _stav.Text = prijato ? $"{id}: neplatné {(neplatne.Length == 0 ? "nic" : string.Join(", ", neplatne))}" : $"{id} odmítnuto: {duvod}";
        };
        j.PlanetaInfo += i => { bool p = (bool)i["Potvrzena"]; if (p != _potvrzena) { _potvrzena = p; if (Modul != "") Postav(j.ParametryDto(Modul)); } };
    }

    /// <summary>Zobrazí modul: požádá jádro o parametry (konfigurátor se postaví po signálu ParametryModulu).</summary>
    public void Zobraz(string modul)
    {
        var j = WillageJadro.Instance; if (j is null) return;
        Modul = modul; _dotaz = ""; _hledani.Vymaz(); _napPanel.Visible = false;
        var m = j.PosledniModuly.FirstOrDefault(x => x.Id == modul);
        _nadpis.Text = m is null ? modul : $"{m.Id} · {m.Nazev}";
        _popisModulu.Text = PopisModulu.Pro(modul).Popis;
        _ikona.Texture = ObrazkySablony.IkonaModulu(modul); ObnovStitek();
        bool zast = m?.Zastupny ?? false;
        NastavTlacitkoIzolace(modul, 0);
        _nehotovy.Visible = zast; GetNode<Control>("Svitek").Visible = !zast; _hledani.Visible = !zast;
        _ulozitSadu.Disabled = true;
        _prepocitat.Disabled = zast; _vychozi.Disabled = zast;
        if (zast) { Vycisti(); _nadpis.TooltipText = NapovedaParametru.Modul(m!, new string[0], 0, 0); _nehotovy.Text = $"Modul {m!.Id} zatím není hotový (fáze 3 plánu 05), ve výpočtu jen propouští data."; _stav.Text = m.Popis ?? ""; Postaveni++; EmitSignal(SignalName.Postaven, modul, 0); return; }
        j.Parametry(modul);
    }

    /// <summary>G-6 / G-7: izolace pro M1–M6 (jako GeoLab): M1/M2/M4/M5 zap/vyp, M3 cyklus režimů řezu, M6 cyklus jen hladina / jen prameny.</summary>
    void NastavTlacitkoIzolace(string modul, int stav)
    {
        StavIzolace = stav;
        (string text, string tip) = modul switch
        {
            "M1" => (stav == 0 ? "Izolovat: jen reliéf" : "Izolace: jen reliéf ✓", "náhled jen reliéfu bez moře, masivu a sopek"),
            "M2" => (stav == 0 ? "Izolovat: rozdíl M2 − M1" : "Izolace: rozdíl M2 − M1 ✓", "náhled rozdílu výšky proti M1 (moře, sklon kontinentu, pánve)"),
            "M3" => (stav switch { 0 => "Izolovat řez: jen vrstvy", 1 => "Izolovat řez: jen útvary", _ => "Řez: vše" }, "řez M3: vše → jen vrstvy → jen útvary + nitro sopek"),
            "M4" => (stav == 0 ? "Izolovat: posun eroze" : "Izolace: posun eroze ✓", "mapa posunu eroze H0 − H (bez vodníků)"),
            "M5" => (stav == 0 ? "Izolovat: jen klima" : "Izolace: jen klima ✓", "biom z teploty a srážek bez oáz – bez vlivu na vodu"),
            "M6" => (stav switch { 0 => "Izolovat: jen hladina", 1 => "Izolovat: jen prameny", _ => "Izolace: vypnout" }, "M6: vše → jen hladina (bez pramenů) → jen prameny"),
            _ => ("Izolovat vrstvu", "modul nemá izolaci"),
        };
        _izolovat.Text = text; _izolovat.TooltipText = tip;
        _izolovat.Disabled = modul is not ("M1" or "M2" or "M3" or "M4" or "M5" or "M6");
    }

    /// <summary>Gen-UI 5: stav izolace změnil uživatel jinde (rozbalovátko vrstev, režim řezu) – jen přepíše tlačítko, signál nevysílá.</summary>
    public void PrevezmiIzolaci(int stav) { if (stav != StavIzolace) NastavTlacitkoIzolace(Modul, stav); }

    public string IzolovatText => _izolovat.Text;

    /// <summary>Přepne izolaci (M1/M2/M4/M5 zap/vyp, M3 a M6 cyklus 0 → 1 → 2) a vyšle IzolaceZmenena.</summary>
    public void PrepniIzolaci()
    {
        if (_izolovat.Disabled) return;
        int dalsi = Modul is "M3" or "M6" ? (StavIzolace + 1) % 3 : 1 - StavIzolace;
        NastavTlacitkoIzolace(Modul, dalsi);
        EmitSignal(SignalName.IzolaceZmenena, Modul, dalsi);
    }

    void Vycisti()
    {
        foreach (var c in _parametry.GetChildren()) { _parametry.RemoveChild(c); c.QueueFree(); }
        _editory.Clear(); _skupiny.Clear(); _rozsahy.Clear();
    }

    EditorParametru NovyEditor(PopisEditoru pe, WillageJadro j)
    {
        var e = new EditorParametru();
        e.Nastav(pe, PopisyUi.Info(pe.Parametr.Id));
        e.Zmena += (id, json) => j.Nastav(id, json);
        e.Napoveda += UkazNapovedu;
        _editory[pe.Parametr.Id] = e;
        return e;
    }

    void Postav(IReadOnlyList<ParametrDto> par)
    {
        var j = WillageJadro.Instance!;
        Vycisti();
        Popis = Konfigurator.Sestav(Modul, par, _potvrzena);
        for (int si = 0; si < Popis.Skupiny.Count; si++)
        {
            var s = Popis.Skupiny[si];
            string klic = Modul + "/" + s.Nazev;
            var sk = ScenaSkupiny(Modul, s.Nazev).Instantiate<SkupinaParametru>();
            _parametry.AddChild(sk); sk.Nastav(s.Nazev, s.Editory.Count, _rozbaleno.TryGetValue(klic, out var r) ? r : si == 0, Modul, s);
            sk.Prepnuto += (_, rozbaleno) => { if (_dotaz == "") _rozbaleno[klic] = rozbaleno; };
            _skupiny.Add(sk);
            var dvojice = DvojiceParametru.Najdi(s.Editory);
            var maxy = dvojice.Select(d => d.max).ToHashSet();
            for (int ei = 0; ei < s.Editory.Count; ei++)
            {
                if (maxy.Contains(ei)) continue;   // max je v řádku Rozsah u svého minima
                var pe = s.Editory[ei];
                var e = NovyEditor(pe, j); sk.PripojEditor(e);
                if (dvojice.Any(d => d.min == ei))
                {
                    var pm = s.Editory[dvojice.First(d => d.min == ei).max];
                    var em = NovyEditor(pm, j); sk.PripojEditor(em);
                    var rz = new RozsahParametru { Name = "R_" + pe.Parametr.Id.Replace('.', '_') };
                    sk.Radky.AddChild(rz); rz.Nastav(DvojiceParametru.PopisekRozsahu(pe), e, em);
                    _rozsahy.Add(rz);
                }
                else sk.PridejRadek(e);
            }
        }
        _vychozi.Disabled = _potvrzena;
        _stav.Text = $"{_editory.Count} parametrů ve {Popis.Skupiny.Count} skupinách · změna parametru zneplatní modul a závislé";
        if (_potvrzena) _stav.Text = "planeta je potvrzená – parametry zamčené";
        Hledej(_dotaz);
        if (j.PosledniModuly.FirstOrDefault(x => x.Id == Modul) is { } mod)
            _nadpis.TooltipText = NapovedaParametru.Modul(mod, Konfigurator.Zavisle(j.PosledniModuly, Modul), _editory.Count, Popis.Skupiny.Count);
        if (_napPanel.Visible && _editory.TryGetValue(_napId, out var ne)) _napText.Text = ne.NapovedaText(); else _napPanel.Visible = false;
        Postaveni++;
        EmitSignal(SignalName.Postaven, Modul, _editory.Count);
    }

    /// <summary>Gen-UI 4: „?“ u parametru ukáže panel s nápovědou, druhý stisk téhož parametru ho schová.</summary>
    void UkazNapovedu(string id, string text)
    {
        if (_napPanel.Visible && _napId == id) { _napPanel.Visible = false; return; }
        _napId = id; _napText.Text = text; _napPanel.Visible = true;
    }

    /// <summary>Gen-UI 3: filtr parametrů (HledaniParametru). Prázdný dotaz = vše podle uloženého sbalení; jinak jen vyhovující, skupiny s nálezem rozbalené.</summary>
    public void Hledej(string dotaz)
    {
        _dotaz = dotaz.Trim();
        if (Popis is null) return;
        var ids = HledaniParametru.Najdi(Popis, _dotaz);
        for (int i = 0; i < _skupiny.Count; i++)
        {
            var sk = _skupiny[i]; var s = Popis.Skupiny[i];
            int shod = ids is null ? -1 : s.Editory.Count(pe => ids.Contains(pe.Parametr.Id));
            foreach (var pe in s.Editory) if (_editory.TryGetValue(pe.Parametr.Id, out var e)) e.Visible = ids is null || ids.Contains(pe.Parametr.Id);
            sk.Visible = ids is null || shod > 0;
            sk.Zobraz(ids is null ? (_rozbaleno.TryGetValue(Modul + "/" + s.Nazev, out var r) ? r : i == 0) : shod > 0);
            sk.NastavShodu(shod);
        }
        foreach (var rz in _rozsahy) rz.Visible = rz.Editory.Any(x => x.Visible);
        _hledani.NastavAkce(ids is null);
        _hledani.NastavPocet(ids is null ? "" : ids.Count == 0 ? $"nic nenalezeno (0 z {_editory.Count})" : $"{ids.Count} z {_editory.Count}");
    }

    void NastavVsechnySkupiny(bool rozbaleno)
    {
        if (Popis is null || _dotaz != "") return;
        foreach (var s in Popis.Skupiny) _rozbaleno[Modul + "/" + s.Nazev] = rozbaleno;
        Hledej("");
    }

    /// <summary>Vrátí parametry tohoto modulu na výchozí hodnoty (data/v1) a znovu načte konfigurátor.</summary>
    public void VychoziModulu()
    {
        var j = WillageJadro.Instance; if (j is null || Modul == "") return;
        j.VychoziModulu(Modul);   // konfigurátor se postaví po ParametryModulu
    }
}
