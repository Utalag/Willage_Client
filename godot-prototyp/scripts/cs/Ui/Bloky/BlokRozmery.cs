using Godot;
using Willage.Gen.Api.Ilustrace;
using Willage.Gen.Api.Konfigurator;
using WillagePrototyp.OknoGeneratoru;

namespace WillagePrototyp.Ui.Bloky;

/// <summary>
/// Gen-UI 10: scéna bloku M0 Rozměry (nastroje/ui/bloky/BlokRozmery.tscn, odvozená od SkupinaParametru): místo statického obrázku interaktivní rozvinutá plocha planety
/// (obdélník v poměru X : Y, mapa se chová jako torus) s mřížkou bloků po BlokM, počtem bloků, výškou sloupce a značkami navazujících okrajů (PlochaRozmeryView). Kreslí se z hodnot řádků bloku, ne z generovaného světa.
/// </summary>
[GlobalClass]
public partial class BlokRozmery : SkupinaParametru
{
    public PlochaRozmeryView Plocha => GetNode<PlochaRozmeryView>("Karta/Obsah/Uvod/Plocha");

    public override void Nastav(string nazev, int pocet, bool rozbaleno, string modul = "", SkupinaKonfiguratoru? skupina = null)
    {
        base.Nastav(nazev, pocet, rozbaleno, modul, skupina);
        Ilustrace.Visible = false; NastavZnacku("interaktivní schéma (návrh)");
        Obnov();
    }

    public override void PripojEditor(EditorParametru e)
    {
        base.PripojEditor(e);
        e.Zmena += (_, _) => Obnov();
        Obnov();
    }

    /// <summary>Přepočítá plochu z hodnot editorů bloku (BlokM, SloupecM, SvetMaxM, StartBlok).</summary>
    public void Obnov()
    {
        double Cislo(string id, double vychozi) { foreach (var e in Editory) if (e.Id.EndsWith("." + id)) return Konfigurator.Cislo(e.HodnotaJson()); return vychozi; }
        double sx = 0, sy = 0;
        foreach (var e in Editory) if (e.Id.EndsWith(".StartBlok")) DvojiceParametru.JeDvojiceCisel(e.HodnotaJson(), out sx, out sy);
        Plocha.Nastav(Cislo("BlokM", 128), Cislo("SloupecM", 128), Cislo("SvetMaxM", 4096), sx, sy);
    }
}
