using Godot;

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
    /// <summary>Úvod panelu = ilustrace + popis; při hledání se schová.</summary>
    public Control Uvod => Ilustrace;
    public string PopisText => _popis.Text;
    public string HlavickaText => _hlavicka.Text;
    int _pocet, _shod = -1;

    protected void Najdi()
    {
        _hlavicka ??= GetNode<Button>("Karta/Hlavicka"); _obsah ??= GetNode<Control>("Karta/Obsah");
        _popis ??= GetNode<Label>("Karta/Obsah/Telo/Popis"); Radky ??= GetNode<VBoxContainer>("Karta/Obsah/Telo/Radky");
        Ilustrace ??= GetNode<TextureRect>("Karta/Obsah/Ilustrace");
    }

    /// <summary>Nastaví panel; ilustrace null = bez úvodu (jen obsah).</summary>
    public void Nastav(string nazev, int pocet, bool rozbaleno, Texture2D? ikona, Texture2D? ilustrace, string popis)
    {
        Najdi();
        Nazev = nazev; _pocet = pocet; Name = "S_" + nazev.Replace(' ', '_');
        _hlavicka.Pressed += () => { Zobraz(!Rozbaleno); EmitSignal(SignalName.Prepnuto, Nazev, Rozbaleno); };
        _hlavicka.Icon = ikona; _hlavicka.ExpandIcon = true; _hlavicka.AddThemeConstantOverride("icon_max_width", 24);
        if (ilustrace is not null || popis != "") { _popis.Text = popis; Ilustrace.Texture = ilustrace; }
        else { Ilustrace.Visible = false; _popis.Visible = false; }
        Zobraz(rozbaleno);
    }

    /// <summary>Při hledání: kolik z položek panelu vyhovuje (-1 = bez filtru).</summary>
    public void NastavShodu(int shod)
    {
        Najdi(); _shod = shod; bool uvod = shod < 0 && _popis.Text != "";
        Ilustrace.Visible = uvod; _popis.Visible = uvod; Obnov();
    }

    public void Zobraz(bool rozbaleno) { Najdi(); Rozbaleno = rozbaleno; _obsah.Visible = rozbaleno; Obnov(); }

    void Obnov() => _hlavicka.Text = (Rozbaleno ? "▾ " : "▸ ") + Nazev + (_pocet < 0 ? "" : _shod >= 0 ? $"  ({_shod} z {_pocet})" : $"  ({_pocet})");

    public void Klikni() => _hlavicka.EmitSignal(BaseButton.SignalName.Pressed);
}
