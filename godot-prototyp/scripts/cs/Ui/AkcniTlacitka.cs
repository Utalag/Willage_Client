using Godot;

namespace WillagePrototyp.Ui;

/// <summary>Knihovna UI: řada akčních tlačítek (primární zelené Přepočítat, Výchozí, Izolovat, Uložit sadu …). Tlačítka mohou být i dětmi ve scéně; Pridej je vyrobí.</summary>
[GlobalClass]
public partial class AkcniTlacitka : HFlowContainer
{
    public Button Pridej(string id, string text, string? ikona = null, bool primarni = false, bool zakazano = false)
    {
        var b = new Button { Name = id, Text = text, Disabled = zakazano };
        if (primarni) b.ThemeTypeVariation = "PrimarniTlacitko";
        if (ikona is not null) b.Icon = ObrazkySablony.Nacti($"res://nastroje/ilustrace/ikony/ui/{ikona}.png");
        AddChild(b); return b;
    }
}
