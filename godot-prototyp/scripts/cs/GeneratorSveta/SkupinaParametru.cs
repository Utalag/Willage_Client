using Godot;
using Willage.Gen.Api.Konfigurator;
using WillagePrototyp.Ui;

namespace WillagePrototyp.OknoGeneratoru;

/// <summary>
/// Gen-UI 3 / 8: skupina parametrů v konfigurátoru = hlavní panel knihovny UI (PanelSbalitelny) naplněný ze schématu: ikona skupiny,
/// ilustrace (zástupná podle cesty), popis z metadat. Stav sbalení drží KonfiguratorModulu. Scéna ui/SkupinaParametru.tscn.
/// </summary>
[GlobalClass]
public partial class SkupinaParametru : PanelSbalitelny
{
    public string IlustraceCesta { get; private set; } = "";

    public void Nastav(string nazev, int pocet, bool rozbaleno, string modul = "", SkupinaKonfiguratoru? skupina = null)
    {
        var ikona = ObrazkySablony.Nacti(IlustraceSkupin.Ikona(modul, nazev), IlustraceSkupin.IkonaZastupna(nazev));
        if (skupina is null) { Nastav(nazev, pocet, rozbaleno, ikona, null, ""); return; }
        IlustraceCesta = IlustraceSkupin.Cesta(modul, nazev);
        Nastav(nazev, pocet, rozbaleno, ikona, ObrazkySablony.Nacti(IlustraceCesta), IlustraceSkupin.Popis(skupina));
    }
}
