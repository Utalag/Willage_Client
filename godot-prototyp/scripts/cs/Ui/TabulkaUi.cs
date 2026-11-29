using System.Collections.Generic;
using Godot;

namespace WillagePrototyp.Ui;

/// <summary>Knihovna UI: tabulka / seznam – záhlaví a řádky textu v mřížce (počet sloupců podle záhlaví); sloupec hodnot zarovnaný doprava.</summary>
[GlobalClass]
public partial class TabulkaUi : VBoxContainer
{
    GridContainer _mrizka = null!;
    public int PocetRadku { get; private set; }

    public override void _Ready() => Zajisti();
    void Zajisti() { if (_mrizka is not null) return; _mrizka = new GridContainer { Name = "Mrizka", SizeFlagsHorizontal = SizeFlags.ExpandFill }; _mrizka.AddThemeConstantOverride("h_separation", 16); _mrizka.AddThemeConstantOverride("v_separation", 6); AddChild(_mrizka); }

    public void Nastav(IReadOnlyList<string> zahlavi, IEnumerable<IReadOnlyList<string>> radky)
    {
        Zajisti();
        foreach (var c in _mrizka.GetChildren()) { _mrizka.RemoveChild(c); c.QueueFree(); }
        _mrizka.Columns = zahlavi.Count; PocetRadku = 0;
        for (int i = 0; i < zahlavi.Count; i++) _mrizka.AddChild(Bunka(zahlavi[i], i, zahlavi.Count, true));
        foreach (var r in radky) { for (int i = 0; i < zahlavi.Count; i++) _mrizka.AddChild(Bunka(i < r.Count ? r[i] : "", i, zahlavi.Count, false)); PocetRadku++; }
    }

    static Label Bunka(string t, int i, int n, bool zahlavi)
    {
        var l = new Label { Text = t, ClipText = i == 0, SizeFlagsHorizontal = i == 0 ? SizeFlags.ExpandFill : SizeFlags.ShrinkEnd, HorizontalAlignment = i == n - 1 && n > 1 ? HorizontalAlignment.Right : HorizontalAlignment.Left };
        if (zahlavi) l.ThemeTypeVariation = "Tlumeny";
        return l;
    }
}
