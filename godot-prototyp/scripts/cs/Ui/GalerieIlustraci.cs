using System.Linq;
using Godot;
using Willage.Gen.Api.Ilustrace;

namespace WillagePrototyp.Ui;

/// <summary>
/// Knihovna UI (Gen-UI 9, NÁVRH): dev galerie ilustrací skupin parametrů (scéna ui/GalerieIlustraci.tscn): 1) panel skupiny se statickým obrázkem – sbalený a rozbalený
/// živý pohled, 2) všechny hotové recepty živých pohledů (výchozí → ukázková změna hodnot), 3) všech 35 statických obrázků podle tabulky ilustrací.
/// </summary>
[GlobalClass]
public partial class GalerieIlustraci : Control
{
    public int Panelu { get; private set; }
    public int Receptu { get; private set; }
    public int Obrazku { get; private set; }
    public PanelSbalitelny? PanelSbaleny { get; private set; }
    public PanelSbalitelny? PanelRozbaleny { get; private set; }

    static readonly PackedScene _panel = GD.Load<PackedScene>("res://nastroje/ui/PanelSbalitelny.tscn");

    public override void _Ready()
    {
        var sv = new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled }; sv.SetAnchorsPreset(LayoutPreset.FullRect); AddChild(sv);
        var kor = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill }; kor.AddThemeConstantOverride("separation", 8); sv.AddChild(kor);
        var tab = KatalogIlustraciUi.Tabulka;
        Nadpis(kor, "Ilustrace skupin parametrů – NÁVRH: statický obrázek vždy, volitelně rozbalitelný živý pohled (pevný referenční kus, nezávislý na generátoru)");

        Nadpis(kor, "1) Panel skupiny: sbalený (jen obrázek) a rozbalený (klik na obrázek) živý pohled");
        var r1 = new HBoxContainer(); r1.AddThemeConstantOverride("separation", 12); kor.AddChild(r1);
        PanelSbaleny = Vzorek(r1, tab.First(z => z.Modul == "M2" && z.Skupina == "Moře"), false);
        PanelRozbaleny = Vzorek(r1, tab.First(z => z.Modul == "M3" && z.Skupina == "Vrstvy a mince E82"), true);
        var koryto = Vzorek(r1, tab.First(z => z.Modul == "M4" && z.Skupina == "Koryto"), true);

        Nadpis(kor, $"2) Živé pohledy: {KatalogVyrezu.Recepty.Count} receptů – vlevo výchozí hodnoty, vpravo ukázková změna (zapnuto v tabulce: {tab.Count(z => z.JeZive)}, ostatní v rezervě)");
        var h = new HFlowContainer(); h.AddThemeConstantOverride("h_separation", 14); h.AddThemeConstantOverride("v_separation", 8); kor.AddChild(h);
        foreach (var recept in KatalogVyrezu.Recepty.Keys)
        {
            var z = tab.FirstOrDefault(t => t.Recept == recept || t.Rezerva == recept);
            var rz = new ZaznamIlustrace(z?.Modul ?? "", z?.Skupina ?? recept, "", "", "", recept, recept is "more" or "sev" ? "izo" : z?.Pohled ?? "mapa", z?.Popisek is { Length: > 0 } p ? p : recept, "");
            var kont = new VBoxContainer(); h.AddChild(kont);
            kont.AddChild(new Label { Text = $"{(z is null ? "?" : z.Modul + " " + z.Skupina)}  [{(z?.JeZive == true ? "zapnuto" : "rezerva")}]", ThemeTypeVariation = "Tlumeny" });
            var v = GD.Load<PackedScene>("res://nastroje/ui/ReferencniVyrez.tscn").Instantiate<ReferencniVyrez>(); kont.AddChild(v);
            v.Nastav(rz, new HodnotyVyrezu(), KatalogVyrezu.UkazkovaZmena(recept)); Receptu++;
        }

        Nadpis(kor, $"3) Statické obrázky: {tab.Count} skupin M0–M6 (dočasné ořezy z atlasů – placeholdery)");
        var o = new HFlowContainer(); o.AddThemeConstantOverride("h_separation", 8); o.AddThemeConstantOverride("v_separation", 6); kor.AddChild(o);
        foreach (var z in tab)
        {
            var k = new VBoxContainer(); o.AddChild(k);
            k.AddChild(new TextureRect { Texture = ObrazkySablony.Nacti(z.Obrazek), CustomMinimumSize = new Vector2(150, 84), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered });
            k.AddChild(new Label { Text = $"{z.Modul} {z.Skupina}" + (z.JeZive ? " ◉" : ""), ThemeTypeVariation = "Tlumeny", ClipText = true, CustomMinimumSize = new Vector2(150, 0) }); Obrazku++;
        }
    }

    static void Nadpis(Control kam, string text) => kam.AddChild(new Label { Text = text, ThemeTypeVariation = "Tlumeny" });

    PanelSbalitelny Vzorek(Control kam, ZaznamIlustrace z, bool rozbalit)
    {
        var p = _panel.Instantiate<PanelSbalitelny>(); p.CustomMinimumSize = new Vector2(540, 0); kam.AddChild(p);
        p.Nastav(z.Skupina, 3, true, null, ObrazkySablony.Nacti(z.Obrazek), z.Popisek != "" ? z.Popisek : "Popis skupiny z metadat.");
        p.NastavZnacku("dočasný obrázek (návrh)");
        p.UkazVyrez(z, new HodnotyVyrezu(), KatalogVyrezu.UkazkovaZmena(z.Recept));
        p.NastavZive(rozbalit);
        p.Radky.AddChild(new Label { Text = "… řádky parametrů skupiny …", ThemeTypeVariation = "Tlumeny" });
        Panelu++; return p;
    }
}
