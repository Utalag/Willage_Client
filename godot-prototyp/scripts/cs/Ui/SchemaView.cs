using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Willage.Gen.Api.Ilustrace;

namespace WillagePrototyp.Ui;

/// <summary>
/// Knihovna UI (Gen-UI 10, scéna ui/SchemaView.tscn): složí z <see cref="SchemaVysledek"/> nadpisy a grafy (<see cref="SchemaPanelKresba"/>), souhrn čísel (včetně „zadáno X, platí Y“) a upozornění
/// na hodnoty, které kód ignoruje nebo které přepíše preset. Samo nic nepočítá: výsledek mu dá blok (<see cref="Bloky.BlokSchema"/>).
/// </summary>
[GlobalClass]
public partial class SchemaView : VBoxContainer
{
    VBoxContainer? _panely; Label? _souhrn, _upozorneni, _pozn;
    public SchemaVysledek? Vysledek { get; private set; }
    public IReadOnlyList<SchemaPanelKresba> Kresby { get; private set; } = Array.Empty<SchemaPanelKresba>();
    public string SouhrnText { get { Najdi(); return _souhrn!.Text; } }
    public string UpozorneniText { get { Najdi(); return _upozorneni!.Text; } }
    public string PoznamkaText { get { Najdi(); return _pozn!.Text; } set { Najdi(); _pozn!.Text = value; _pozn.Visible = value != ""; } }
    void Najdi() { _panely ??= GetNode<VBoxContainer>("Panely"); _souhrn ??= GetNode<Label>("Souhrn"); _upozorneni ??= GetNode<Label>("Upozorneni"); _pozn ??= GetNode<Label>("Poznamka"); }

    public void Nastav(SchemaVysledek v)
    {
        Najdi(); Vysledek = v;
        foreach (var c in _panely!.GetChildren()) { _panely.RemoveChild(c); c.QueueFree(); }
        var k = new List<SchemaPanelKresba>();
        foreach (var p in v.Panely)
        {
            _panely.AddChild(new Label { Text = p.Nadpis, ThemeTypeVariation = "Tlumeny", AutowrapMode = TextServer.AutowrapMode.WordSmart, CustomMinimumSize = new Vector2(440, 0) });
            var kr = new SchemaPanelKresba(); kr.Nastav(p); _panely.AddChild(kr); k.Add(kr);
            if (p.Pozn != "") _panely.AddChild(new Label { Text = p.Pozn, ThemeTypeVariation = "Tlumeny", AutowrapMode = TextServer.AutowrapMode.WordSmart, CustomMinimumSize = new Vector2(440, 0), Modulate = new Color(1, 1, 1, 0.7f) });
        }
        Kresby = k;
        _souhrn!.Text = string.Join("\n", v.Souhrn);
        _upozorneni!.Text = string.Join("\n", v.Upozorneni.Select(u => "⚠ " + u)); _upozorneni.Visible = v.Upozorneni.Count > 0;
    }

    public override void _Ready() { Najdi(); }
}
