using System.Collections.Generic;
using System.Linq;
using Godot;

namespace WillagePrototyp.Ui;

/// <summary>Knihovna UI: zaškrtávací volby (checkbox, libovolný počet zaškrtnutých). Vyšle Zmena(index, zaskrtnuto).</summary>
[GlobalClass]
public partial class VolbaZaskrtavaci : VBoxContainer
{
    [Signal] public delegate void ZmenaEventHandler(int index, bool zaskrtnuto);
    readonly List<CheckBox> _polozky = new();
    public int Pocet => _polozky.Count;
    public IEnumerable<int> Zaskrtnute => _polozky.Select((b, i) => (b, i)).Where(x => x.b.ButtonPressed).Select(x => x.i);

    public void Nastav(IEnumerable<(string text, bool zaskrtnuto)> polozky)
    {
        foreach (var c in _polozky) { RemoveChild(c); c.QueueFree(); }
        _polozky.Clear(); int i = 0;
        foreach (var (t, z) in polozky)
        {
            int ii = i++;
            var b = new CheckBox { Text = t, Name = "C_" + ii }; b.SetPressedNoSignal(z);
            b.Toggled += v => EmitSignal(SignalName.Zmena, ii, v);
            AddChild(b); _polozky.Add(b);
        }
    }
}
