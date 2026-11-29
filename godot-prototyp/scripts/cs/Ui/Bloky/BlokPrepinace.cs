using Godot;
using WillagePrototyp.OknoGeneratoru;

namespace WillagePrototyp.Ui.Bloky;

/// <summary>
/// Gen-UI 10: scéna bloku M0 Přepínače (nastroje/ui/bloky/BlokPrepinace.tscn, odvozená od SkupinaParametru): bez obrázku; každý přepínač je karta
/// s názvem, popisem, přepínačem a interním názvem malým písmem (text z tabulky popisů). Schování řádku při hledání schová i jeho kartu.
/// </summary>
[GlobalClass]
public partial class BlokPrepinace : SkupinaParametru
{
    public override void Nastav(string nazev, int pocet, bool rozbaleno, string modul = "", Willage.Gen.Api.Konfigurator.SkupinaKonfiguratoru? skupina = null)
    {
        base.Nastav(nazev, pocet, rozbaleno, modul, skupina);
        BezUvodu = true; Uvod.Visible = false;
    }

    public override void PridejRadek(Control radek)
    {
        if (radek is not EditorParametru e) { base.PridejRadek(radek); return; }
        var karta = new PanelContainer { Name = "Karta_" + e.Name, ThemeTypeVariation = "InfoBox" };
        Radky.AddChild(karta); karta.AddChild(e);
        e.VisibilityChanged += () => karta.Visible = e.Visible;
    }
}
