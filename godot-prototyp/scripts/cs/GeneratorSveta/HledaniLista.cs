using WillagePrototyp.Ui;
using Godot;

namespace WillagePrototyp.OknoGeneratoru;

/// <summary>Gen-UI 3: lišta nad parametry modulu – hledání (LineEdit) + Sbalit vše / Rozbalit vše + počet nalezených. Uzly jsou ve scéně.</summary>
[GlobalClass]
public partial class HledaniLista : HBoxContainer
{
    [Signal] public delegate void DotazZmenenEventHandler(string dotaz);
    [Signal] public delegate void SbalitVseEventHandler();
    [Signal] public delegate void RozbalitVseEventHandler();

    public LineEdit Hledat { get; private set; } = null!;
    Button _sbalit = null!, _rozbalit = null!; Label _pocet = null!;
    public string PocetText => _pocet.Text;
    public bool AkceZapnute => !_sbalit.Disabled;

    public override void _Ready()
    {
        Hledat = GetNode<LineEdit>("Hledat"); _sbalit = GetNode<Button>("SbalitVse"); _rozbalit = GetNode<Button>("RozbalitVse"); _pocet = GetNode<Label>("Pocet");
        Hledat.TextChanged += t => EmitSignal(SignalName.DotazZmenen, t);
        _sbalit.Pressed += () => EmitSignal(SignalName.SbalitVse);
        _rozbalit.Pressed += () => EmitSignal(SignalName.RozbalitVse);
    }

    /// <summary>Vymaže dotaz bez vyslání signálu (změna modulu).</summary>
    public void Vymaz() { Hledat.Text = ""; _pocet.Text = ""; NastavAkce(true); }
    public void NastavPocet(string t) => _pocet.Text = t;
    /// <summary>Při hledání se Sbalit/Rozbalit vše vypínají (skupiny se řídí nálezy).</summary>
    public void NastavAkce(bool zapnute) { _sbalit.Disabled = !zapnute; _rozbalit.Disabled = !zapnute; }
    public void Sbalit() => _sbalit.EmitSignal(BaseButton.SignalName.Pressed);
    public void Rozbalit() => _rozbalit.EmitSignal(BaseButton.SignalName.Pressed);
}
