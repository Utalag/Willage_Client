using System.Collections.Generic;
using System.Linq;
using Godot;
using Willage.Gen.Api.Ilustrace;
using Willage.Gen.Api.Konfigurator;
using Willage.Gen.Data;
using WillagePrototyp.OknoGeneratoru;

namespace WillagePrototyp.Ui.Bloky;

/// <summary>
/// Gen-UI 10: společný základ bloků s funkčním schématem (scény nastroje/ui/bloky/Blok*.tscn odvozené od SkupinaParametru). Klíč <see cref="Schema"/> vybere ve <see cref="SchemaRejstrik"/> třídu,
/// která z hodnot editorů bloku (a zbytku dnešních hodnot z dat) skutečným kódem generátoru spočítá panely. Přepočet je odložený a sloučený (jeden za ~120 ms), aby tažení posuvníku nezdržovalo.
/// </summary>
[GlobalClass]
public partial class BlokSchema : SkupinaParametru
{
    [Export] public string Schema { get; set; } = "";
    [Export] public string Poznamka { get; set; } = "";
    public SchemaView Pohled => GetNode<SchemaView>("Karta/Obsah/Uvod/Schema");
    public SchemaVysledek? Vysledek => Pohled.Vysledek;
    public int Prepoctu { get; private set; }
    static KontextSchemat? _kontext; static string _kontextCesta = "";
    bool _spinave; ulong _posledni;

    /// <summary>Kontext (katalog materiálů, barvy hornin, výchozí hodnoty z dat) se načte jednou; cesta k datům je res://data.</summary>
    public static KontextSchemat Kontext()
    {
        string cesta = ProjectSettings.GlobalizePath("res://data");
        if (_kontext is null || _kontextCesta != cesta) { _kontext = KontextSchemat.ZDat(new DataSveta(cesta)); _kontextCesta = cesta; }
        return _kontext;
    }

    public override void Nastav(string nazev, int pocet, bool rozbaleno, string modul = "", SkupinaKonfiguratoru? skupina = null)
    {
        base.Nastav(nazev, pocet, rozbaleno, modul, skupina);
        Ilustrace.Visible = false; NastavZnacku("funkční schéma (návrh)");
        Pohled.PoznamkaText = Poznamka; Obnov();
    }

    public override void PripojEditor(EditorParametru e) { base.PripojEditor(e); e.Zmena += (_, _) => _spinave = true; _spinave = true; }

    /// <summary>Konfigurátor celého modulu: schéma bere hodnoty ze VŠECH editorů modulu (maska pevniny, voda i klima sdílejí parametry mezi bloky), ne jen z vlastního bloku.</summary>
    KonfiguratorModulu? Konf() { Node? n = GetParent(); while (n is not null && n is not KonfiguratorModulu) n = n.GetParent(); return n as KonfiguratorModulu; }
    readonly HashSet<EditorParametru> _sledovane = new();
    void SledujVse() { var k = Konf(); if (k is null) return; foreach (var e in k.Editory) if (_sledovane.Add(e)) { e.Zmena += (_, _) => _spinave = true; _spinave = true; } }

    public override void _Process(double delta)
    {
        if (Engine.GetProcessFrames() % 15 == 0) SledujVse();
        if (!_spinave || Time.GetTicksMsec() - _posledni < 120) return;
        Obnov();
    }

    /// <summary>Přepočítá schéma z hodnot editorů bloku hned (testy volají přímo).</summary>
    public void Obnov()
    {
        _spinave = false; _posledni = Time.GetTicksMsec();
        if (Schema == "" || !IsInsideTree()) return;
        SledujVse(); var vse = Konf()?.Editory ?? Editory; var hodnoty = vse.Select(e => new KeyValuePair<string, string>(e.Id, e.HodnotaJson()));
        Pohled.Nastav(SchemaRejstrik.Spocti(Schema, Kontext(), hodnoty)); Prepoctu++;
    }
}
