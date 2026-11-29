using Godot;
using Willage.Gen.Api.Ilustrace;

namespace WillagePrototyp.Ui;

/// <summary>
/// Knihovna UI (Gen-UI 10, scéna ui/PlochaRozmeryView.tscn): interaktivní rozvinutá plocha planety (torus zobrazený jako obdélník) bloku Rozměry. Posuvníky a pole X / Y natáhnou obdélník
/// (rozměr planety, jen náhled – nic se nezapisuje do parametrů), kresba ukáže mřížku bloků a okraje, které na sebe navazují, a pod ní je počet bloků a výška sloupce. Nezávislé na generátoru.
/// </summary>
[GlobalClass]
public partial class PlochaRozmeryView : VBoxContainer
{
    [Signal] public delegate void ZmenenoEventHandler();
    public const double VychoziXM = 31360, VychoziYM = 15616;   // výchozí PlanetaXM / PlanetaYM (ParametrySveta)
    PlochaKresba _kresba = null!; Label _souhrn = null!; HSlider _px = null!, _py = null!; SpinBox _sx = null!, _sy = null!;
    double _blok = 128, _sloupec = 128, _svet = 4096, _stx, _sty;
    bool _hotovo, _hlasi = true;

    public PlochaKresba Kresba { get { Najdi(); return _kresba; } }
    public SpinBox PoleX { get { Najdi(); return _sx; } }
    public SpinBox PoleY { get { Najdi(); return _sy; } }
    public HSlider PosuvnikX { get { Najdi(); return _px; } }
    public string SouhrnText { get { Najdi(); return _souhrn.Text; } }
    public double XM => PoleX.Value;
    public double YM => PoleY.Value;

    void Najdi()
    {
        if (_hotovo) return; _hotovo = true;
        _kresba = GetNode<PlochaKresba>("Kresba"); _souhrn = GetNode<Label>("Souhrn");
        _px = GetNode<HSlider>("RadekX/Posuvnik"); _sx = GetNode<SpinBox>("RadekX/Pole"); _py = GetNode<HSlider>("RadekY/Posuvnik"); _sy = GetNode<SpinBox>("RadekY/Pole");
        Pripoj(_px, _sx, VychoziXM); Pripoj(_py, _sy, VychoziYM);
    }

    void Pripoj(HSlider p, SpinBox s, double vychozi)
    {
        p.SetValueNoSignal(vychozi); s.SetValueNoSignal(vychozi);
        p.ValueChanged += v => { s.SetValueNoSignal(v); Obnov(); };
        s.ValueChanged += v => { p.SetValueNoSignal(v); Obnov(); };
    }

    /// <summary>Rozměry modelu (z parametrů M0) – blok, sloupec, počítaný svět a začáteční blok.</summary>
    public void Nastav(double blokM, double sloupecM, double svetM, double startX, double startY)
    {
        Najdi(); _blok = blokM; _sloupec = sloupecM; _svet = svetM; _stx = startX; _sty = startY; Obnov();
    }

    /// <summary>Nastaví rozměr planety jako uživatel (testy, snímky).</summary>
    public void NastavPlanetu(double xM, double yM) { Najdi(); _sx.Value = xM; _sy.Value = yM; }

    void Obnov()
    {
        _kresba.Nastav(_sx.Value, _sy.Value, _blok, _sloupec, _svet, _stx, _sty);
        _souhrn.Text = string.Join("\n", PlochaSchema.Souhrn(_sx.Value, _sy.Value, _blok, _sloupec, _svet, _stx, _sty));
        if (_hlasi) EmitSignal(SignalName.Zmeneno);
    }

    public override void _Ready() { Najdi(); Obnov(); }
}
