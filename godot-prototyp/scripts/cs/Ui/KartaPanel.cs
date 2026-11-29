using System.Linq;
using Godot;

namespace WillagePrototyp.Ui;

/// <summary>
/// Gen-UI 8, šablona: karta s nadpisem (tmavě zelený panel se zaoblenými rohy). Ve scéně je to PanelContainer se skriptem a obsahem jako dětmi;
/// po spuštění si karta vytvoří hlavičku (nadpis vlevo, volitelný text vpravo) a děti přesune do vnitřního VBoxContaineru <c>Obsah</c>.
/// </summary>
[GlobalClass]
public partial class KartaPanel : PanelContainer
{
    [Export] public string Nadpis { get; set; } = "";
    public Label Hlavicka { get; } = new() { Name = "Nadpis", ThemeTypeVariation = "KartaHlavicka" };
    public Label Pravy { get; } = new() { Name = "Pravy", ThemeTypeVariation = "Tlumeny", HorizontalAlignment = HorizontalAlignment.Right, SizeFlagsHorizontal = SizeFlags.ExpandFill };
    public VBoxContainer Obsah { get; } = new() { Name = "Obsah", SizeFlagsVertical = SizeFlags.ExpandFill };

    public override void _Ready()
    {
        var deti = GetChildren().ToList();
        var svisle = new VBoxContainer { Name = "Karta" };
        var hlavicka = new HBoxContainer { Name = "Hlavicka" };
        Hlavicka.Text = Nadpis.ToUpperInvariant();
        hlavicka.AddChild(Hlavicka); hlavicka.AddChild(Pravy);
        svisle.AddChild(hlavicka); svisle.AddChild(Obsah);
        // přesun dětí do Obsah zruší vlastníka scény (a s ním i %jedinečná jména) → uložit a po přesunu vrátit
        var vlastnici = new System.Collections.Generic.List<(Node uzel, Node vlastnik)>();
        void Sber(Node n) { if (n.Owner is not null) vlastnici.Add((n, n.Owner)); foreach (var c in n.GetChildren()) Sber(c); }
        foreach (var d in deti) Sber(d);
        foreach (var d in deti) { RemoveChild(d); Obsah.AddChild(d); }
        AddChild(svisle);
        foreach (var (uzel, vlastnik) in vlastnici) uzel.Owner = vlastnik;
        hlavicka.Visible = Nadpis != "";
    }

    public void NastavNadpis(string text) { Nadpis = text; Hlavicka.Text = text.ToUpperInvariant(); (Hlavicka.GetParent() as Control)!.Visible = text != ""; }
    public string NadpisText => Hlavicka.Text;

    /// <summary>Nejbližší nadřazená karta uzlu (null, když není).</summary>
    public static KartaPanel? Nahoru(Node n) { for (var p = n.GetParent(); p is not null; p = p.GetParent()) if (p is KartaPanel k) return k; return null; }
}
