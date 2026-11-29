using Godot;
using Willage.Gen.Api.Konfigurator;
using WillagePrototyp.OknoGeneratoru;

namespace WillagePrototyp.Ui.Bloky;

/// <summary>
/// Gen-UI 10: scéna bloku M0 Planeta (nastroje/ui/bloky/BlokPlaneta.tscn, odvozená od SkupinaParametru): jen velký statický obrázek toru a popis,
/// bez živého pohledu (blok nemá interaktivní schéma). Řádky Seed a Klima (volba typu planety s popisy) dodá KonfiguratorModulu.
/// </summary>
[GlobalClass]
public partial class BlokPlaneta : SkupinaParametru
{
    public override void Nastav(string nazev, int pocet, bool rozbaleno, string modul = "", SkupinaKonfiguratoru? skupina = null)
    {
        base.Nastav(nazev, pocet, rozbaleno, modul, skupina);
        NastavZnacku("statický obrázek (dočasný, návrh)");
    }
}
