using Godot;
using Willage.Gen.Api.Ilustrace;

namespace WillagePrototyp.Ui;

/// <summary>
/// Knihovna UI: hlavní panel – sbalitelný / rozbalený (scéna ui/PanelSbalitelny.tscn): hlavička-tlačítko s ikonou, názvem, počtem a šipkou ▾/▸;
/// po rozbalení vlevo ilustrace, vpravo popis a obsah (<c>Radky</c>, např. řádky parametrů). Nic nepočítá; sbalení si pamatuje volající (signál Prepnuto).
/// </summary>
[GlobalClass]
public partial class PanelSbalitelny : PanelContainer
{
    [Signal] public delegate void PrepnutoEventHandler(string nazev, bool rozbaleno);

    public string Nazev { get; protected set; } = "";
    public bool Rozbaleno { get; private set; } = true;
    Button _hlavicka = null!; Control _obsah = null!; Label _popis = null!;
    /// <summary>Obsah panelu (vnitřek pravého sloupce pod popisem) – sem se vkládají řádky.</summary>
    public VBoxContainer Radky { get; private set; } = null!;
    public TextureRect Ilustrace { get; private set; } = null!;
    /// <summary>Gen-UI 9: volitelný živý pohled (referenční výřez / řez / izo blok podle hodnot parametrů) pod statickým obrázkem; rozbalí se klikem na obrázek nebo tlačítko.</summary>
    public ReferencniVyrez Vyrez { get; private set; } = null!;
    /// <summary>Gen-UI 10: blok bez úvodního obrázku (např. M0 Přepínače) – úvod zůstane skrytý i po skončení hledání; popis bloku se ukazuje.</summary>
    public bool BezUvodu { get; protected set; }
    public bool MaVyrez { get; private set; }
    public bool ZiveRozbaleno { get; private set; }
    bool _pripojeno;
    public Button ZiveTlacitko => _zive;
    public Label Znacka => _znacka;
    Button _zive = null!; Label _znacka = null!; Control _uvod = null!;
    /// <summary>Úvod panelu = statický obrázek (+ živý pohled) + popis; při hledání se schová.</summary>
    public Control Uvod { get { Najdi(); return _uvod; } }
    public string PopisText => _popis.Text;
    public string HlavickaText => _hlavicka.Text;
    int _pocet, _shod = -1;

    protected void Najdi()
    {
        _hlavicka ??= GetNode<Button>("Karta/Hlavicka"); _obsah ??= GetNode<Control>("Karta/Obsah");
        _popis ??= GetNode<Label>("Karta/Obsah/Telo/Popis"); Radky ??= GetNode<VBoxContainer>("Karta/Obsah/Telo/Radky");
        _uvod ??= GetNode<Control>("Karta/Obsah/Uvod"); Ilustrace ??= GetNode<TextureRect>("Karta/Obsah/Uvod/Ilustrace"); Vyrez ??= GetNode<ReferencniVyrez>("Karta/Obsah/Uvod/Vyrez");
        _zive ??= GetNode<Button>("Karta/Obsah/Uvod/Zive"); _znacka ??= GetNode<Label>("Karta/Obsah/Uvod/Znacka");
    }

    /// <summary>Nastaví panel; ilustrace null = bez úvodu (jen obsah).</summary>
    public void Nastav(string nazev, int pocet, bool rozbaleno, Texture2D? ikona, Texture2D? ilustrace, string popis)
    {
        Najdi();
        Nazev = nazev; _pocet = pocet; Name = "S_" + nazev.Replace(' ', '_');
        _hlavicka.Pressed += () => { Zobraz(!Rozbaleno); EmitSignal(SignalName.Prepnuto, Nazev, Rozbaleno); };
        _hlavicka.Icon = ikona; _hlavicka.ExpandIcon = true; _hlavicka.AddThemeConstantOverride("icon_max_width", 24);
        if (ilustrace is not null || popis != "") { _popis.Text = popis; Ilustrace.Texture = ilustrace; }
        else { _uvod.Visible = false; _popis.Visible = false; }
        Zobraz(rozbaleno);
    }

    /// <summary>Při hledání: kolik z položek panelu vyhovuje (-1 = bez filtru).</summary>
    public void NastavShodu(int shod)
    {
        Najdi(); _shod = shod; bool uvod = shod < 0 && _popis.Text != "";
        _uvod.Visible = uvod && !BezUvodu; _popis.Visible = uvod; Obnov();
    }

    /// <summary>Gen-UI 9: zapne živý pohled skupiny (sbalený; obrázek zůstává) – recept z tabulky ilustrací, vlevo výchozí, vpravo aktuální hodnoty.</summary>
    public void UkazVyrez(ZaznamIlustrace zaznam, HodnotyVyrezu vychozi, HodnotyVyrezu aktualni)
    {
        Najdi(); Vyrez.Nastav(zaznam, vychozi, aktualni); MaVyrez = true;
        _zive.Visible = true; if (!_pripojeno) { _zive.Pressed += PrepniZive; Ilustrace.GuiInput += KlikNaObrazek; _pripojeno = true; }
        Ilustrace.MouseFilter = MouseFilterEnum.Stop; Ilustrace.MouseDefaultCursorShape = CursorShape.PointingHand;
        Ilustrace.TooltipText = "Kliknutím rozbalíš živý náhled: zjednodušený pevný referenční kus podle hodnot parametrů skupiny.";
        NastavZive(false);
    }

    void KlikNaObrazek(InputEvent e) { if (e is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left }) PrepniZive(); }
    public void PrepniZive() => NastavZive(!ZiveRozbaleno);
    public void NastavZive(bool rozbaleno)
    {
        Najdi(); if (!MaVyrez) return;
        ZiveRozbaleno = rozbaleno; Vyrez.Visible = rozbaleno; _zive.Text = (rozbaleno ? "▾ " : "▸ ") + "Živý náhled" + (Vyrez.Zaznam is { Pohled: "rez" } ? " (řez)" : Vyrez.Zaznam is { Pohled: "izo" } ? " (izo blok)" : " (mapa)");
        ZiveZmeneno(rozbaleno);
    }

    /// <summary>Háček pro odvozené panely: živý pohled se rozbalil / sbalil.</summary>
    protected virtual void ZiveZmeneno(bool rozbaleno) { }

    /// <summary>Malý štítek pod obrázkem (např. „dočasný obrázek (návrh)“), prázdný text = skrytý.</summary>
    public void NastavZnacku(string text) { Najdi(); _znacka.Text = text; _znacka.Visible = text != ""; }

    public void Zobraz(bool rozbaleno) { Najdi(); Rozbaleno = rozbaleno; _obsah.Visible = rozbaleno; Obnov(); }

    void Obnov() => _hlavicka.Text = (Rozbaleno ? "▾ " : "▸ ") + Nazev + (_pocet < 0 ? "" : _shod >= 0 ? $"  ({_shod} z {_pocet})" : $"  ({_pocet})");

    public void Klikni() => _hlavicka.EmitSignal(BaseButton.SignalName.Pressed);
}
