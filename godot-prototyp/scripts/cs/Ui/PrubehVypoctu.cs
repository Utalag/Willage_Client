using Godot;

namespace WillagePrototyp.Ui;

/// <summary>Knihovna UI: průběh výpočtu – popisek „Průběh výpočtu: 72 %“ a zelený ukazatel (ProgressBar). Hodnotu dodává okolí (0–1).</summary>
[GlobalClass]
public partial class PrubehVypoctu : VBoxContainer
{
    [Export] public string Popisek { get; set; } = "Průběh výpočtu";
    Label _text = null!; ProgressBar _lista = null!;
    public double Podil { get; private set; }
    public string TextPrubehu => _text.Text;

    public override void _Ready() => Zajisti();
    void Zajisti()
    {
        if (_text is not null) return;
        _text = new Label { Name = "Text", ThemeTypeVariation = "Tlumeny" };
        _lista = new ProgressBar { Name = "Lista", MinValue = 0, MaxValue = 100, ShowPercentage = false, CustomMinimumSize = new Vector2(120, 14) };
        AddChild(_text); AddChild(_lista); Nastav(0);
    }

    public void Nastav(double podil, string? text = null)
    {
        Zajisti(); Podil = Mathf.Clamp(podil, 0, 1);
        _lista.Value = Podil * 100; _text.Text = text ?? $"{Popisek}: {Podil * 100:0} %";
    }
}
