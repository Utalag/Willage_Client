using Godot;

namespace WillagePrototyp.Ui;

/// <summary>
/// Knihovna UI: ikona kategorie podle názvu (placeholder sada v res://nastroje/ilustrace/ikony/kategorie/&lt;nazev&gt;.png: hory, vrstvy, vlny, kapka, seznam,
/// ohen, uzly, vlocka, krumpac, strom, info, zamek, vlajka, mrizka, kolo, obnovit, varovani, chyba, uspech). Skutečné ikony se jen přepíší souborem.
/// </summary>
[GlobalClass]
public partial class IkonaUi : TextureRect
{
    public static readonly string[] Sada = { "hory", "vrstvy", "vlny", "kapka", "seznam", "ohen", "uzly", "vlocka", "krumpac", "strom", "info", "zamek", "vlajka", "mrizka", "kolo", "obnovit", "varovani", "chyba", "uspech" };
    string _nazev = "";
    [Export] public string Nazev { get => _nazev; set { _nazev = value; Obnov(); } }
    public static string Cesta(string nazev) => $"res://nastroje/ilustrace/ikony/kategorie/{nazev}.png";

    public override void _Ready() { if (CustomMinimumSize == Vector2.Zero) CustomMinimumSize = new Vector2(32, 32); ExpandMode = ExpandModeEnum.IgnoreSize; StretchMode = StretchModeEnum.KeepAspectCentered; Obnov(); }
    void Obnov() { if (_nazev != "") Texture = ObrazkySablony.Nacti(Cesta(_nazev)); }
}
