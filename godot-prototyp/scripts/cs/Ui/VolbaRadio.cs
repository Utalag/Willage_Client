using System.Collections.Generic;
using Godot;

namespace WillagePrototyp.Ui;

/// <summary>Knihovna UI: výběr z možností jako rádio (jedna volba, delší popisy pod sebou). Vyšle Zvolena(index, text).</summary>
[GlobalClass]
public partial class VolbaRadio : VBoxContainer
{
    [Signal] public delegate void ZvolenaEventHandler(int index, string text);
    readonly List<CheckBox> _polozky = new();
    public int Pocet => _polozky.Count;
    public int Vybrana { get; private set; } = -1;

    public void Nastav(IEnumerable<string> moznosti, int vybrana = 0)
    {
        foreach (var c in _polozky) { RemoveChild(c); c.QueueFree(); }
        _polozky.Clear(); var sk = new ButtonGroup(); int i = 0;
        foreach (var m in moznosti)
        {
            int ii = i++;
            var b = new CheckBox { Text = m, ButtonGroup = sk, Name = "R_" + ii };
            b.Pressed += () => { Vybrana = ii; EmitSignal(SignalName.Zvolena, ii, m); };
            AddChild(b); _polozky.Add(b);
        }
        if (vybrana >= 0 && vybrana < _polozky.Count) { _polozky[vybrana].SetPressedNoSignal(true); Vybrana = vybrana; }
    }
}
