using Godot;

namespace WillagePrototyp.Ui;

/// <summary>
/// Knihovna UI: informační / varovný / chybový / úspěšný panel (ikona, nadpis, text). Druh určuje variantu motivu (InfoBox, VarovaniBox,
/// ChybaBox, UspechBox) a zástupnou ikonu. Děti vyrobí v _Ready (nebo při Nastav); text lze měnit za běhu přes Text.
/// </summary>
[GlobalClass]
public partial class PanelHlaska : PanelContainer
{
    public enum DruhHlasky { Info, Varovani, Chyba, Uspech }
    [Export] public DruhHlasky Druh { get; set; } = DruhHlasky.Info;
    [Export] public string Nadpis { get; set; } = "";
    [Export(PropertyHint.MultilineText)] public string Obsah { get; set; } = "";

    Label _nadpis = null!, _text = null!; TextureRect _ikona = null!;
    public string Text { get => _text?.Text ?? Obsah; set { Obsah = value; if (_text is not null) _text.Text = value; } }
    public string NadpisText => _nadpis?.Text ?? Nadpis;
    public string VariantaMotivu => ThemeTypeVariation;

    public static (string varianta, string ikona) Vzhled(DruhHlasky d) => d switch
    {
        DruhHlasky.Varovani => ("VarovaniBox", "varovani"), DruhHlasky.Chyba => ("ChybaBox", "chyba"), DruhHlasky.Uspech => ("UspechBox", "uspech"), _ => ("InfoBox", "info"),
    };

    public override void _Ready() { if (_text is null) Postav(); }

    public PanelHlaska Nastav(DruhHlasky druh, string nadpis, string text) { Druh = druh; Nadpis = nadpis; Obsah = text; if (_text is null) Postav(); else Obnov(); return this; }

    void Postav()
    {
        var h = new HBoxContainer { Name = "Radek" }; h.AddThemeConstantOverride("separation", 10);
        _ikona = new TextureRect { Name = "Ikona", CustomMinimumSize = new Vector2(28, 28), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, SizeFlagsVertical = SizeFlags.ShrinkBegin };
        var v = new VBoxContainer { Name = "Texty", SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _nadpis = new Label { Name = "Nadpis" }; _nadpis.AddThemeFontSizeOverride("font_size", 16);
        _text = new Label { Name = "Text", AutowrapMode = TextServer.AutowrapMode.WordSmart, CustomMinimumSize = new Vector2(120, 0) };
        v.AddChild(_nadpis); v.AddChild(_text); h.AddChild(_ikona); h.AddChild(v); AddChild(h);
        Obnov();
    }

    void Obnov()
    {
        var (varianta, ikona) = Vzhled(Druh);
        ThemeTypeVariation = varianta; _ikona.Texture = ObrazkySablony.Nacti($"res://nastroje/ilustrace/ikony/kategorie/{ikona}.png");
        _nadpis.Text = Nadpis; _nadpis.Visible = Nadpis != ""; _text.Text = Obsah;
    }
}
