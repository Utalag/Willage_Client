using System.Collections.Generic;
using Godot;
using Willage.Gen.Api.Konfigurator;
using Willage.Gen.Api.Vizual;

namespace WillagePrototyp.Ui;

/// <summary>
/// Knihovna UI: legenda náhledu (barevný čtvereček, text, podíl plochy) v rámečku motivu „LegendaBox“. Položky dodává LegendaNahledu z reálných hodnot mapy;
/// prázdný seznam legendu schová. Barvy tedy vždy odpovídají paletě, kterou se náhled opravdu kreslí.
/// </summary>
[GlobalClass]
public partial class LegendaUi : PanelContainer
{
    readonly VBoxContainer _svisle = new() { Name = "Svisle" };
    readonly Label _nadpis = new() { Name = "Nadpis", ThemeTypeVariation = "KartaHlavicka" };
    readonly GridContainer _mrizka = new() { Name = "Polozky", Columns = 3 };
    bool _postaveno;
    public int PocetPolozek { get; private set; }
    public string NadpisText => _nadpis.Text;
    readonly List<string> _texty = new();
    public IReadOnlyList<string> Texty => _texty;

    public override void _Ready() => Postav();
    void Postav()
    {
        if (_postaveno) return; _postaveno = true; ThemeTypeVariation = "LegendaBox";
        _mrizka.AddThemeConstantOverride("h_separation", 10); _mrizka.AddThemeConstantOverride("v_separation", 4);
        _svisle.AddChild(_nadpis); _svisle.AddChild(_mrizka); AddChild(_svisle); Visible = false;
    }

    public void Nastav(string nadpis, IReadOnlyList<PolozkaLegendy> polozky)
    {
        Postav();
        foreach (var c in _mrizka.GetChildren()) { _mrizka.RemoveChild(c); c.QueueFree(); }
        _texty.Clear(); PocetPolozek = polozky.Count; _nadpis.Text = nadpis;
        foreach (var p in polozky)
        {
            _mrizka.AddChild(new ColorRect { Color = Color.Color8(p.R, p.G, p.B), CustomMinimumSize = new Vector2(16, 16), SizeFlagsVertical = SizeFlags.ShrinkCenter });
            _mrizka.AddChild(new Label { Text = p.Text, SizeFlagsHorizontal = SizeFlags.ExpandFill, ClipText = true, CustomMinimumSize = new Vector2(80, 0) });
            _mrizka.AddChild(new Label { Text = p.Podil is double d ? FormatyUi.Procento(d) : "", HorizontalAlignment = HorizontalAlignment.Right });
            _texty.Add(p.Text);
        }
        Visible = PocetPolozek > 0;
    }
}
