using Godot;
using Willage.Gen.Api.Ilustrace;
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
    readonly System.Collections.Generic.List<EditorParametru> _editory = new();
    bool _vyrezCeka;
    ZaznamIlustrace? _zaznam;

    public void Nastav(string nazev, int pocet, bool rozbaleno, string modul = "", SkupinaKonfiguratoru? skupina = null)
    {
        var ikona = ObrazkySablony.Nacti(IlustraceSkupin.Ikona(modul, nazev), IlustraceSkupin.IkonaZastupna(nazev));
        if (skupina is null) { Nastav(nazev, pocet, rozbaleno, ikona, null, ""); return; }
        IlustraceCesta = IlustraceSkupin.Cesta(modul, nazev);
        Nastav(nazev, pocet, rozbaleno, ikona, ObrazkySablony.Nacti(IlustraceCesta), IlustraceSkupin.Popis(skupina));
        // Gen-UI 9: statický obrázek je vždy (tabulka ilustrací); skupina se živým pohledem k němu dostane rozbalitelný referenční kus
        _zaznam = KatalogIlustraciUi.Najdi(modul, nazev);
        if (_zaznam is null) return;
        NastavZnacku(_zaznam.Stav == "placeholder-atlas" ? "dočasný obrázek (návrh)" : "");
        if (!_zaznam.JeZive) return;
        var vych = new HodnotyVyrezu(); var akt = new HodnotyVyrezu();
        foreach (var e in skupina.Editory) { vych.Pridej(e.Parametr.Id, e.Parametr.Vychozi); akt.Pridej(e.Parametr.Id, e.Parametr.Hodnota); }
        UkazVyrez(_zaznam, vych, akt);
    }

    protected override void ZiveZmeneno(bool rozbaleno) { if (rozbaleno) ObnovVyrez(); }

    /// <summary>Gen-UI 9: editor skupiny – změna jeho hodnoty přepočítá pravý referenční výřez (sloučeno na jedno obnovení za snímek).</summary>
    public void PripojEditor(EditorParametru e)
    {
        _editory.Add(e);
        e.Zmena += (_, _) => { if (!MaVyrez || !ZiveRozbaleno || _vyrezCeka) return; _vyrezCeka = true; CallDeferred(nameof(ObnovVyrez)); };
    }

    /// <summary>Přepočítá pravý výřez z aktuálních hodnot editorů skupiny.</summary>
    public void ObnovVyrez()
    {
        _vyrezCeka = false; if (!MaVyrez) return;
        var h = new HodnotyVyrezu(); foreach (var e in _editory) h.Pridej(e.Id, e.HodnotaJson());
        Vyrez.Obnov(h);
    }
}
