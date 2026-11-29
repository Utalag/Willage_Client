using System.Collections.Generic;
using Godot;

namespace WillagePrototyp.Ui;

/// <summary>
/// Gen-UI 8, šablona: řada záložek nad náhledem (jako v návrhu: Výška | Hloubka | Pevnina/moře …). Záložka je přepínací tlačítko
/// s variantou motivu „Zalozka“; zvolená svítí zeleně. Sama nic nepočítá – vyšle Zvolena(index) a vnější kód přepne vrstvu.
/// </summary>
[GlobalClass]
public partial class SegmentovyPrepinac : HFlowContainer
{
    [Signal] public delegate void ZvolenaEventHandler(int index);
    readonly List<Button> _tlacitka = new();
    public int Pocet => _tlacitka.Count;
    public int Aktivni { get; private set; } = -1;
    public string Text(int i) => _tlacitka[i].Text;

    /// <summary>Nahradí záložky novými (text, index vrstvy).</summary>
    public void Nastav(IEnumerable<(string text, int index)> zalozky)
    {
        foreach (var t in _tlacitka) { RemoveChild(t); t.QueueFree(); }
        _tlacitka.Clear(); Aktivni = -1;
        foreach (var (text, index) in zalozky)
        {
            var b = new Button { Text = text, ToggleMode = true, ThemeTypeVariation = "Zalozka", Name = "Z_" + index };
            b.SetMeta("index", index);
            b.Pressed += () => { Vyber(index); EmitSignal(SignalName.Zvolena, index); };
            AddChild(b); _tlacitka.Add(b);
        }
    }

    /// <summary>Označí záložku podle indexu vrstvy (bez signálu).</summary>
    public void Vyber(int index)
    {
        Aktivni = index;
        foreach (var b in _tlacitka) b.SetPressedNoSignal((int)b.GetMeta("index") == index);
    }
}
