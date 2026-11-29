using Godot;
using Willage.Gen.Api.Ilustrace;

namespace WillagePrototyp.Ui;

/// <summary>
/// Knihovna UI (Gen-UI 10, scéna ui/SopkaRezView.tscn): řez kuželem sopky + souhrn čísel a poznámka, že rozmísťovací parametry (počet, rozteč, tolerance, odstupy) řez nemění.
/// Jen vykresluje <see cref="SopkaVstup"/> přes <see cref="SopkaRez"/>; hodnoty mu dává blok (BlokSopky).
/// </summary>
[GlobalClass]
public partial class SopkaRezView : VBoxContainer
{
    SopkaRezKresba _kresba = null!; Label _souhrn = null!; bool _hotovo;
    public SopkaRezKresba Kresba { get { Najdi(); return _kresba; } }
    public string SouhrnText { get { Najdi(); return _souhrn.Text; } }
    public SopkaVstup Vstup { get; private set; } = new();

    void Najdi() { if (_hotovo) return; _hotovo = true; _kresba = GetNode<SopkaRezKresba>("Kresba"); _souhrn = GetNode<Label>("Souhrn"); }

    public void Nastav(SopkaVstup v) { Najdi(); Vstup = v; var r = SopkaRez.Spocti(v); _kresba.Nastav(r); _souhrn.Text = string.Join("\n", SopkaRez.Souhrn(r)); }

    public override void _Ready() { Najdi(); Nastav(Vstup); }
}
