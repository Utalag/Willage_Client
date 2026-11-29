using WillagePrototyp.Ui;
using System.Linq;
using Godot;
using WillagePrototyp.Jadro;

namespace WillagePrototyp.OknoGeneratoru;

/// <summary>
/// G-5: kořen okna 1 „Generátor světa“ (nastroje/GeneratorSveta.tscn, samostatná hlavní scéna / proces). Jen propojuje uzly:
/// výběr v SeznamModulu → KonfiguratorModulu + NahledModulu; změna parametru / hotová planeta → obnovit seznam modulů a info.
/// Všechna práce běží v jádře (autoload WillageJadro, fronta na pozadí).
/// Spuštění: godot --path godot-prototyp res://nastroje/GeneratorSveta.tscn
/// </summary>
[GlobalClass]
public partial class GeneratorSvetaOkno : Control
{
    /// <summary>Po otevření okna hned spočítat planetu (s keší eroze ~2 s).</summary>
    [Export] public bool AutoGenerovat { get; set; } = true;
    [Export] public string PrvniModul { get; set; } = "M0";

    public SeznamModulu Seznam { get; private set; } = null!;
    public KonfiguratorModulu Konfigurator { get; private set; } = null!;
    public NahledModulu Nahled { get; private set; } = null!;
    public RetezPrepoctu Retez { get; private set; } = null!;
    public HorniLista Lista { get; private set; } = null!;
    public Diagnostika Diagnostika { get; private set; } = null!;
    public PohledRezu Rez { get; private set; } = null!;
    public PrubehVypoctu Prubeh { get; private set; } = null!;
    public StavovyRadek Stavovy { get; private set; } = null!;
    public ZastaralostNahledu Zastaralost { get; private set; } = null!;

    public override void _Ready()
    {
        Seznam = GetNode<SeznamModulu>("%SeznamModulu"); Konfigurator = GetNode<KonfiguratorModulu>("%KonfiguratorModulu");
        Nahled = GetNode<NahledModulu>("%NahledModulu"); Retez = GetNode<RetezPrepoctu>("%RetezPrepoctu");
        Lista = GetNode<HorniLista>("%HorniLista"); Diagnostika = GetNode<Diagnostika>("%Diagnostika");
        var j = WillageJadro.Instance; if (j is null) { GD.PushError("GeneratorSveta: chybí autoload WillageJadro"); return; }

        Rez = GetNode<PohledRezu>("%PohledRezu");
        Zastaralost = GetNode<ZastaralostNahledu>("Zastaralost");
        Nahled.PripojZastaralost(Zastaralost); Rez.PripojZastaralost(Zastaralost);
        Stavovy = GetNode<StavovyRadek>("%StavovyRadek"); Prubeh = GetNode<PrubehVypoctu>("%Prubeh");
        // Gen-UI 8: průběh výpočtu = podíl hotových modulů řetězu (bez zástupných), po dokončení planety 100 %
        var hotove = new System.Collections.Generic.HashSet<string>();
        void Procenta()
        {
            var vse = j.PosledniModuly.Where(m => !m.Zastupny).ToList(); if (vse.Count == 0) return;
            int n = vse.Count(m => m.Stav is Willage.Gen.Api.Dto.StavModuluDto.Spocitano or Willage.Gen.Api.Dto.StavModuluDto.ZPameti || hotove.Contains(m.Id));
            Prubeh.Nastav((double)n / vse.Count);
        }
        // Gen-UI 9: souhrn parametrů modulu (počty, změněné, M0 rozměry světa) ze skutečné sady
        var souhrn = GetNode<PanelStatistika>("%SouhrnParametru");
        void SouhrnPar()
        {
            if (Konfigurator.Modul == "" || j.PosledniModuly.FirstOrDefault(m => m.Id == Konfigurator.Modul)?.Zastupny != false) { souhrn.Visible = false; return; }
            souhrn.Nastav("Souhrn parametrů " + Konfigurator.Modul, Willage.Gen.Api.Konfigurator.SouhrnParametru.Radky(Konfigurator.Modul, j.ParametryDto(Konfigurator.Modul)).Select(r => (r.Ikona, r.Popisek, r.Hodnota)));
        }
        Konfigurator.Postaven += (_, _) => SouhrnPar();
        j.ParametrZmenen += (_, _, _, _) => SouhrnPar();
        j.ModulySeznam += _ => Procenta();
        j.ModulHotov += (id, _, st, _) => { if (st is "Spocitano" or "ZPameti") hotove.Add(id); Procenta(); };
        j.PlanetaHotova += _ => { hotove.Clear(); Procenta(); };
        Seznam.ModulVybran += id => { Stavovy.Zobraz(id); Retez.ZvyrazniModul(id); Konfigurator.Zobraz(id); Rez.NastavModul(id); Nahled.NastavModul(id); };
        // G-6 / G-7: úsečka z náhledu → řez; izolace z konfigurátoru → náhled (M1, M2, M4, M5, M6) nebo režim řezu (M3)
        Nahled.UseckaVybrana += (od, @do) => Rez.NastavUsecku(od, @do);
        Konfigurator.IzolaceZmenena += (m, st) => { if (m == "M3") Rez.NastavRezim(st); else Nahled.NastavIzolaci(st); };
        // Gen-UI 5: jeden stav izolace – tlačítko v konfigurátoru, rozbalovátko vrstev a rozbalovátko režimu řezu M3 se vzájemně přepisují
        Nahled.IzolaceVybrana += st => Konfigurator.PrevezmiIzolaci(st);
        Rez.RezimVybran += st => { if (Konfigurator.Modul == "M3") Konfigurator.PrevezmiIzolaci(st); };
        j.ParametrZmenen += (_, prijato, _, _) => { if (prijato) { j.Moduly(); j.InfoPlanety(); } };
        j.PlanetaHotova += _ => { j.Moduly(); j.InfoPlanety(); };
        // načtení WPLN mění sadu parametrů: úlohy jdou do fronty za Nacti, takže přijdou už nové hodnoty
        Lista.NacitaniPlanety += () => { Zastaralost.OznacVse(); j.Moduly(); if (Konfigurator.Modul != "") Konfigurator.Zobraz(Konfigurator.Modul); };
        bool prvni = true;
        j.ModulySeznam += _ => { if (prvni) { prvni = false; Seznam.Vyber(PrvniModul); } };

        j.Moduly(); j.InfoPlanety();
        if (AutoGenerovat) j.Generuj();
    }
}
