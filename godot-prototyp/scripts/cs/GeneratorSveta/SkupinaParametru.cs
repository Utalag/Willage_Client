using Godot;

namespace WillagePrototyp.OknoGeneratoru;

/// <summary>Gen-UI 3: sbalitelná skupina parametrů v konfigurátoru (hlavička-tlačítko + obsah). Stav sbalení drží KonfiguratorModulu.</summary>
public partial class SkupinaParametru : VBoxContainer
{
    [Signal] public delegate void PrepnutoEventHandler(string nazev, bool rozbaleno);

    public string Nazev { get; private set; } = "";
    public bool Rozbaleno { get; private set; } = true;
    public VBoxContainer Obsah { get; } = new() { Name = "Obsah" };
    readonly Button _hlavicka = new() { Name = "Hlavicka", Flat = true, Alignment = HorizontalAlignment.Left };
    int _pocet, _shod = -1;

    public void Nastav(string nazev, int pocet, bool rozbaleno)
    {
        Nazev = nazev; _pocet = pocet; Name = "S_" + nazev.Replace(' ', '_');
        _hlavicka.AddThemeFontSizeOverride("font_size", 17); _hlavicka.AddThemeColorOverride("font_color", new Color(0.65f, 0.85f, 1f));
        _hlavicka.Pressed += () => { Zobraz(!Rozbaleno); EmitSignal(SignalName.Prepnuto, Nazev, Rozbaleno); };
        AddChild(_hlavicka); AddChild(Obsah);
        Zobraz(rozbaleno);
    }

    /// <summary>Při hledání: kolik z parametrů skupiny vyhovuje (-1 = bez filtru).</summary>
    public void NastavShodu(int shod) { _shod = shod; Obnov(); }

    public void Zobraz(bool rozbaleno) { Rozbaleno = rozbaleno; Obsah.Visible = rozbaleno; Obnov(); }

    void Obnov() => _hlavicka.Text = (Rozbaleno ? "▾ " : "▸ ") + Nazev + (_shod >= 0 ? $"  ({_shod} z {_pocet})" : $"  ({_pocet})");

    public string HlavickaText => _hlavicka.Text;
    public void Klikni() => _hlavicka.EmitSignal(BaseButton.SignalName.Pressed);
}
