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
    /// <summary>Editory připojené k bloku (pro scény bloků, které se podle nich kreslí).</summary>
    protected System.Collections.Generic.IReadOnlyList<EditorParametru> Editory => _editory;
    bool _vyrezCeka;
    ZaznamIlustrace? _zaznam;

    /// <summary>Gen-UI 10: modul skupiny (pro popis z tabulky); odvozené scény bloků ho používají.</summary>
    public string Modul { get; private set; } = "";
    protected ZaznamIlustrace? Zaznam => _zaznam;

    public virtual void Nastav(string nazev, int pocet, bool rozbaleno, string modul = "", SkupinaKonfiguratoru? skupina = null)
    {
        Modul = modul;
        var ikona = ObrazkySablony.Nacti(IlustraceSkupin.Ikona(modul, nazev), IlustraceSkupin.IkonaZastupna(nazev));
        if (skupina is null) { Nastav(nazev, pocet, rozbaleno, ikona, null, ""); return; }
        IlustraceCesta = IlustraceSkupin.Cesta(modul, nazev);
        Nastav(nazev, pocet, rozbaleno, ikona, ObrazkySablony.Nacti(IlustraceCesta), PopisSkupiny(modul, nazev, skupina));
        // Gen-UI 9: statický obrázek je vždy (tabulka ilustrací); skupina se živým pohledem k němu dostane rozbalitelný referenční kus
        _zaznam = KatalogIlustraciUi.Najdi(modul, nazev);
        if (_zaznam is null) return;
        NastavZnacku(_zaznam.Stav == "placeholder-atlas" ? "dočasný obrázek (návrh)" : "");
        if (!_zaznam.JeZive) return;
        var vych = new HodnotyVyrezu(); var akt = new HodnotyVyrezu();
        foreach (var e in skupina.Editory) { vych.Pridej(e.Parametr.Id, e.Parametr.Vychozi); akt.Pridej(e.Parametr.Id, e.Parametr.Hodnota); }
        UkazVyrez(_zaznam, vych, akt);
    }

    /// <summary>Gen-UI 10: krátký popis bloku z tabulky popisů (data); bez řádku v tabulce starý automatický text. Neschválený popis je označený.</summary>
    public static string PopisSkupiny(string modul, string nazev, SkupinaKonfiguratoru skupina) =>
        PopisyUi.Skupina(modul, nazev) is { } r ? r.Popis + r.Stav switch { "k-overeni" => "  (k ověření)", "navrh" => "  (návrh popisu)", _ => "" } : IlustraceSkupin.Popis(skupina);

    /// <summary>Kam KonfiguratorModulu vloží řádek parametru; odvozená scéna ho může zabalit (karta přepínače).</summary>
    public virtual void PridejRadek(Control radek) => Radky.AddChild(radek);

    protected override void ZiveZmeneno(bool rozbaleno) { if (rozbaleno) ObnovVyrez(); }

    /// <summary>Gen-UI 9: editor skupiny – změna jeho hodnoty přepočítá pravý referenční výřez (sloučeno na jedno obnovení za snímek).</summary>
    public virtual void PripojEditor(EditorParametru e)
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
