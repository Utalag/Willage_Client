using System.Collections.Generic;
using Godot;

namespace WillagePrototyp.Ui;

/// <summary>
/// Knihovna UI: statistický panel / souhrn (nadpis s ikonou a tabulka „ikona | název | hodnota“). Hodnoty dodá volající (např. souhrn parametrů
/// modulu nebo čísla z reálných dat); panel je jen zobrazuje. Prázdný seznam řádků panel schová, ať v okně nezůstane prázdná karta.
/// </summary>
[GlobalClass]
public partial class PanelStatistika : PanelContainer
{
    [Export] public string Nadpis { get; set; } = "Souhrn";
    [Export] public string IkonaNadpisu { get; set; } = "vrstvy";
    readonly VBoxContainer _svisle = new() { Name = "Svisle" };
    readonly GridContainer _mrizka = new() { Name = "Radky", Columns = 3 };
    readonly Label _nadpis = new() { Name = "Nadpis", ThemeTypeVariation = "KartaHlavicka" };
    readonly TextureRect _ikona = new() { Name = "Ikona", CustomMinimumSize = new Vector2(24, 24), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered };
    bool _postaveno;
    public int PocetRadku { get; private set; }
    public IReadOnlyList<(string popisek, string hodnota)> Radky => _radky;
    readonly List<(string, string)> _radky = new();
    public string NadpisText => _nadpis.Text;

    public override void _Ready() => Postav();

    void Postav()
    {
        if (_postaveno) return; _postaveno = true;
        var h = new HBoxContainer { Name = "Hlavicka" }; h.AddThemeConstantOverride("separation", 8);
        h.AddChild(_ikona); h.AddChild(_nadpis);
        _mrizka.AddThemeConstantOverride("h_separation", 12); _mrizka.AddThemeConstantOverride("v_separation", 6);
        _svisle.AddChild(h); _svisle.AddChild(new HSeparator()); _svisle.AddChild(_mrizka); AddChild(_svisle);
        _nadpis.Text = Nadpis; _ikona.Texture = ObrazkySablony.Nacti($"res://nastroje/ilustrace/ikony/kategorie/{IkonaNadpisu}.png");
    }

    /// <summary>Nahradí řádky (ikona kategorie, popisek, hodnota); ikona prázdná = zástupná „vrstvy“.</summary>
    public void Nastav(string nadpis, IEnumerable<(string ikona, string popisek, string hodnota)> radky)
    {
        Postav();
        Nadpis = nadpis; _nadpis.Text = nadpis;
        foreach (var c in _mrizka.GetChildren()) { _mrizka.RemoveChild(c); c.QueueFree(); }
        _radky.Clear(); PocetRadku = 0;
        foreach (var (ik, pop, hod) in radky)
        {
            _mrizka.AddChild(new TextureRect { Texture = ObrazkySablony.Nacti($"res://nastroje/ilustrace/ikony/kategorie/{(ik == "" ? "vrstvy" : ik)}.png"), CustomMinimumSize = new Vector2(22, 22), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, SizeFlagsVertical = SizeFlags.ShrinkCenter });
            _mrizka.AddChild(new Label { Text = pop, SizeFlagsHorizontal = SizeFlags.ExpandFill, ClipText = true });
            _mrizka.AddChild(new Label { Text = hod, HorizontalAlignment = HorizontalAlignment.Right, CustomMinimumSize = new Vector2(110, 0) });
            _radky.Add((pop, hod)); PocetRadku++;
        }
        Visible = PocetRadku > 0;
    }
}
