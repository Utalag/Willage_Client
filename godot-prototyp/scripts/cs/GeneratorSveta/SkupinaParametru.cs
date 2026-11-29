using Godot;
using Willage.Gen.Api.Konfigurator;

namespace WillagePrototyp.OknoGeneratoru;

/// <summary>Gen-UI 3: sbalitelná skupina parametrů v konfigurátoru (hlavička-tlačítko + obsah). Stav sbalení drží KonfiguratorModulu.</summary>
public partial class SkupinaParametru : VBoxContainer
{
    [Signal] public delegate void PrepnutoEventHandler(string nazev, bool rozbaleno);

    public string Nazev { get; private set; } = "";
    public bool Rozbaleno { get; private set; } = true;
    public VBoxContainer Obsah { get; } = new() { Name = "Obsah" };
    /// <summary>Gen-UI 7: úvod skupiny = ilustrace (zástupná, dokud nejsou obrázky) + popis; při hledání se schová.</summary>
    public HBoxContainer Uvod { get; } = new() { Name = "Uvod" };
    public TextureRect Ilustrace { get; } = new() { Name = "Ilustrace", CustomMinimumSize = new Vector2(56, 56), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered };
    readonly Label _popis = new() { Name = "Popis", AutowrapMode = TextServer.AutowrapMode.WordSmart, SizeFlagsHorizontal = SizeFlags.ExpandFill, VerticalAlignment = VerticalAlignment.Center };
    public string IlustraceCesta { get; private set; } = "";
    public string PopisText => _popis.Text;
    readonly Button _hlavicka = new() { Name = "Hlavicka", Flat = true, Alignment = HorizontalAlignment.Left };
    int _pocet, _shod = -1;

    public void Nastav(string nazev, int pocet, bool rozbaleno, string modul = "", SkupinaKonfiguratoru? skupina = null)
    {
        Nazev = nazev; _pocet = pocet; Name = "S_" + nazev.Replace(' ', '_');
        _hlavicka.AddThemeFontSizeOverride("font_size", 17); _hlavicka.AddThemeColorOverride("font_color", new Color(0.65f, 0.85f, 1f));
        _hlavicka.Pressed += () => { Zobraz(!Rozbaleno); EmitSignal(SignalName.Prepnuto, Nazev, Rozbaleno); };
        AddChild(_hlavicka); AddChild(Obsah);
        if (skupina is not null)
        {
            _popis.Text = IlustraceSkupin.Popis(skupina); _popis.Modulate = new Color(0.75f, 0.9f, 0.8f);
            Ilustrace.Texture = Nacti(IlustraceCesta = IlustraceSkupin.Cesta(modul, nazev));
            Uvod.AddChild(Ilustrace); Uvod.AddChild(_popis); Obsah.AddChild(Uvod);
        }
        Zobraz(rozbaleno);
    }

    /// <summary>Při hledání: kolik z parametrů skupiny vyhovuje (-1 = bez filtru).</summary>
    public void NastavShodu(int shod) { _shod = shod; Uvod.Visible = shod < 0; Obnov(); }

    /// <summary>Ilustrace skupiny podle cesty (res://nastroje/ilustrace/…); chybí-li, zástupná. Obrázek bez importu se čte přímo ze souboru.</summary>
    public static Texture2D? Nacti(string cesta)
    {
        foreach (var c in new[] { cesta, IlustraceSkupin.Zastupna })
        {
            if (ResourceLoader.Exists(c)) return GD.Load<Texture2D>(c);
            string g = ProjectSettings.GlobalizePath(c);
            if (FileAccess.FileExists(c) || System.IO.File.Exists(g)) { var im = Image.LoadFromFile(g); if (im is not null) return ImageTexture.CreateFromImage(im); }
        }
        return null;
    }

    public void Zobraz(bool rozbaleno) { Rozbaleno = rozbaleno; Obsah.Visible = rozbaleno; Obnov(); }

    void Obnov() => _hlavicka.Text = (Rozbaleno ? "▾ " : "▸ ") + Nazev + (_shod >= 0 ? $"  ({_shod} z {_pocet})" : $"  ({_pocet})");

    public string HlavickaText => _hlavicka.Text;
    public void Klikni() => _hlavicka.EmitSignal(BaseButton.SignalName.Pressed);
}
