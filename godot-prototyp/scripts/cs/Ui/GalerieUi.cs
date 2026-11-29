using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Willage.Gen.Api.Dto;
using Willage.Gen.Api.Konfigurator;
using WillagePrototyp.OknoGeneratoru;

namespace WillagePrototyp.Ui;

/// <summary>
/// Knihovna UI – vývojářská galerie (scéna ui/GalerieUi.tscn): ukáže všechny sdílené komponenty pro moduly M0–M9 pohromadě, jako referenční obrázek
/// „Knihovna UI kontejnerů“. Karty (sloupce) jsou ve scéně, komponenty do nich skládá tento skript z knihovny (stejné třídy a scény, jaké používá okno
/// Generátor světa). Hodnoty v galerii jsou ilustrační. Spuštění: godot --path godot-prototyp res://nastroje/ui/GalerieUi.tscn
/// </summary>
[GlobalClass]
public partial class GalerieUi : Control
{
    const string ScenaPanelu = "res://nastroje/ui/PanelSbalitelny.tscn", ScenaKroku = "res://nastroje/ui/KrokRetezu.tscn";
    public readonly Dictionary<string, int> Pocty = new();

    KartaPanel Karta(string n) => GetNode<KartaPanel>("%" + n);
    T Pridej<T>(string karta, T uzel, string rubrika) where T : Node { Karta(karta).Obsah.AddChild(uzel); Pocty[rubrika] = Pocty.GetValueOrDefault(rubrika) + 1; return uzel; }

    public override void _Ready()
    {
        var mapa = VyrobMapu(560, 160);
        Panely(); Vstupy(); Volby(); Nahledy(mapa); Tabulka(); Stavy(); Ikony(); Akce(); Navigace();
    }

    static Texture2D Ik(string n) => IkonaUi.Cesta(n) is var c ? ObrazkySablony.Nacti(c)! : null!;

    // ---- 1) panely ----
    void Panely()
    {
        var scena = GD.Load<PackedScene>(ScenaPanelu);
        var p1 = scena.Instantiate<PanelSbalitelny>(); Pridej("Panely", p1, "panel-hlavni");
        p1.Nastav("Hlavní panel – rozbalený", -1, true, Ik("hory"), ObrazkySablony.Nacti(IlustraceSkupin.Zastupna), "Hlavní kontejner pro skupinu parametrů s ilustrací a popisem.");
        var p2 = scena.Instantiate<PanelSbalitelny>(); Pridej("Panely", p2, "panel-hlavni");
        p2.Nastav("Hlavní panel – sbalený", -1, false, Ik("vrstvy"), null, "");
        Pridej("Panely", new PanelHlaska().Nastav(PanelHlaska.DruhHlasky.Info, "Informační panel", "Doplňující informace, nápověda nebo vysvětlení parametru."), "panel-hlaska");
        Pridej("Panely", new PanelHlaska().Nastav(PanelHlaska.DruhHlasky.Varovani, "Varovný panel", "Upozornění na potenciální problém nebo nekonzistenci nastavení."), "panel-hlaska");
        Pridej("Panely", new PanelHlaska().Nastav(PanelHlaska.DruhHlasky.Chyba, "Chybový panel", "Chyba v nastavení nebo neplatná hodnota."), "panel-hlaska");
        Pridej("Panely", new PanelHlaska().Nastav(PanelHlaska.DruhHlasky.Uspech, "Úspěšný panel", "Operace proběhla úspěšně."), "panel-hlaska");
        var st = new PanelStatistika { Nadpis = "Statistický panel / souhrn" };
        Pridej("Panely", st, "panel-statistika");
        st.Nastav("Statistický panel / souhrn", new[] { ("rozmery", "Velikost světa", "4 096 m × 4 096 m"), ("", "Výška sloupce", "128 m"), ("mrizka", "Počet pánví", "4"), ("vlny", "Počet ostrovů", "18") });
    }

    // ---- 2) vstupy ----
    static EditorParametru Radek(string popisek, DruhEditoru druh, string hodnota, string jednotka = "", bool posuvnik = false, double min = 0, double max = 0, double krok = 0, bool zamceny = false, IReadOnlyList<string>? volby = null)
    {
        string typ = druh switch { DruhEditoru.Cele => "Cele", DruhEditoru.Desetinne => "Desetinne", DruhEditoru.Prepinac => "Logicky", DruhEditoru.Volba => "Volba", DruhEditoru.Text => "Text", _ => "Pole" };
        var dto = new ParametrDto("Galerie." + popisek.Replace(' ', '_'), "UI", "Galerie", typ, hodnota, hodnota, posuvnik ? min : null, posuvnik ? max : null, krok == 0 ? null : krok, jednotka, volby, zamceny, null, "");
        var e = new EditorParametru();
        e.Nastav(new PopisEditoru(dto, druh, popisek, posuvnik, min, max, krok, zamceny, zamceny ? "pevná hodnota" : "", "", false, null));
        return e;
    }

    void Vstupy()
    {
        Pridej("Vstupy", Radek("Číselná hodnota", DruhEditoru.Cele, "128", "m"), "vstup-cislo");
        Pridej("Vstupy", Radek("Číselná hodnota (zamčená)", DruhEditoru.Cele, "128", "m", zamceny: true), "vstup-zamcena");
        Pridej("Vstupy", Radek("Posuvník (slider)", DruhEditoru.Desetinne, "0.75", "", true, 0, 1, 0.01), "vstup-posuvnik");
        var rz = new RozsahParametru(); Pridej("Vstupy", rz, "vstup-rozsah");
        rz.Nastav("Rozsah (min / max)", Radek("Min", DruhEditoru.Desetinne, "0.2", "", true, 0, 1, 0.01), Radek("Max", DruhEditoru.Desetinne, "1", "", true, 0, 1, 0.01));
        Pridej("Vstupy", Radek("Souřadnice (X, Y)", DruhEditoru.Json, "[14,14]"), "vstup-souradnice");
        Pridej("Vstupy", Radek("Textové pole", DruhEditoru.Text, "\"Název světa\""), "vstup-text");
        Pridej("Vstupy", Radek("Rozbalovací seznam", DruhEditoru.Volba, "\"Perlin\"", volby: new[] { "Perlin", "Simplex", "Cellular", "Value", "Hodnotový kubický" }), "vstup-seznam");
    }

    // ---- 3) volby ----
    void Volby()
    {
        Pridej("Volby", Radek("Přepínač (on/off)", DruhEditoru.Prepinac, "true"), "volba-prepinac");
        Pridej("Volby", Radek("Výběr z možností (tlačítka)", DruhEditoru.Volba, "\"Plynule\"", volby: new[] { "Plynule", "Ostrovní", "Pánve" }), "volba-tlacitka");
        var r = new VolbaRadio(); Pridej("Volby", r, "volba-radio"); r.Nastav(new[] { "Toroid (prstencová planeta)", "Koule (klasická planeta)" });
        var c = new VolbaZaskrtavaci(); Pridej("Volby", c, "volba-checkbox"); c.Nastav(new[] { ("Eroze (krok 6)", true), ("Klimatický krok (07)", false) });
        var seg = new SegmentovyPrepinac(); Pridej("Volby", seg, "volba-segment");
        seg.Nastav(new[] { ("Výška", 0), ("Sklon", 1), ("Křivost", 2), ("Rozdíl", 3) }); seg.Vyber(0);
    }

    // ---- 4) náhledy ----
    Texture2D _mapa = null!;
    void Nahledy(Texture2D mapa)
    {
        _mapa = mapa;
        Pridej("Nahledy", new TextureRect { Texture = mapa, CustomMinimumSize = new Vector2(0, 120), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered, ClipContents = true }, "nahled-mapa");
        var t = new Nahled3DTorus { Rozliseni = new Vector2I(360, 170) }; Pridej("Nahledy", t, "nahled-3d"); t.Nastav(mapa);
        int n = 200; var pov = Enumerable.Range(0, n).Select(i => 20 + 70 * Math.Exp(-Math.Pow((i - 105) / 40.0, 2)) + 12 * Math.Sin(i / 9.0)).ToArray();
        var rez = new RezModuluDto("M1", SouradniceQ16.ZMetru(0, 1984), SouradniceQ16.ZMetru(4096, 1984), 20.48, n, 0, 0.25, pov, pov.Select(v => v * 0.85).ToArray(), 30, Array.Empty<byte>(), RezimRezuDto.Vse, 0);
        var pr = new ProfilRezu { Rez = rez, CustomMinimumSize = new Vector2(0, 130) }; Pridej("Nahledy", pr, "nahled-profil");
    }

    // ---- 5) tabulka, 6) štítky + průběh, 7) ikony, 8) akce + navigace ----
    void Tabulka()
    {
        var t = new TabulkaUi(); Pridej("Tabulka", t, "tabulka");
        t.Nastav(new[] { "Parametr", "Hodnota" }, new[] { new[] { "Výškový rozsah", "128 m" }, new[] { "Drsnost reliéfu", "0,72" }, new[] { "Počet masivů", "6" }, new[] { "Počet pánví", "4" }, new[] { "Počet ostrovů", "18" } });
    }

    void Stavy()
    {
        var m = new GridContainer { Columns = 2 }; m.AddThemeConstantOverride("h_separation", 12); m.AddThemeConstantOverride("v_separation", 10);
        foreach (var s in new[] { "Spocitano", "Bezi", "Chyba", "Zastupny" }) { var st = new StavovyStitek(); st.Nastav(s); m.AddChild(st); Pocty["stitek"] = Pocty.GetValueOrDefault("stitek") + 1; }
        Karta("Stavy").Obsah.AddChild(m);
        var p = new PrubehVypoctu(); Pridej("Stavy", p, "progress"); p.Nastav(0.72);
    }

    void Ikony()
    {
        var g = new GridContainer { Columns = 6 }; g.AddThemeConstantOverride("h_separation", 14); g.AddThemeConstantOverride("v_separation", 10);
        foreach (var n in IkonaUi.Sada) { g.AddChild(new IkonaUi { Nazev = n, CustomMinimumSize = new Vector2(36, 36), TooltipText = n }); Pocty["ikona"] = Pocty.GetValueOrDefault("ikona") + 1; }
        Karta("Ikony").Obsah.AddChild(g);
    }

    void Akce()
    {
        var a = new AkcniTlacitka(); Pridej("Akce", a, "akce");
        a.Pridej("Prepocitat", "Přepočítat modul", "prepocitat", true); a.Pridej("Vychozi", "Výchozí", "vychozi"); a.Pridej("Izolovat", "Izolovat", "izolovat"); a.Pridej("UlozitSadu", "Uložit sadu…", "ulozit", false, true);
    }

    void Navigace()
    {
        var h = new HBoxContainer(); h.AddThemeConstantOverride("separation", 6); Karta("Navigace").Obsah.AddChild(h);
        var scena = GD.Load<PackedScene>(ScenaKroku);
        for (int i = 0; i <= 9; i++)
        {
            if (i > 0) h.AddChild(new Label { Text = "→", ThemeTypeVariation = "Tlumeny" });
            var k = scena.Instantiate<KrokRetezu>(); h.AddChild(k);
            k.Nastav("M" + i, "", i < 2 ? "Spocitano" : "Zastupny", 0, i == 1);
            Pocty["pipeline"] = Pocty.GetValueOrDefault("pipeline") + 1;
        }
    }

    /// <summary>Ilustrační mapa světa (šum → moře / pláže / nížiny / hory) pro náhledy v galerii; žádná data generátoru.</summary>
    static Texture2D VyrobMapu(int w, int h)
    {
        var sum = new FastNoiseLite { Seed = 7, Frequency = 0.012f, FractalOctaves = 4 };
        var im = Image.CreateEmpty(w, h, false, Image.Format.Rgba8);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            float v = sum.GetNoise2D(x, y);
            im.SetPixel(x, y, v < -0.05f ? new Color(0.1f, 0.3f + 0.2f * (v + 0.4f), 0.65f) : v < 0.0f ? new Color(0.9f, 0.85f, 0.55f) : v < 0.25f ? new Color(0.35f + v, 0.65f, 0.25f) : v < 0.4f ? new Color(0.5f, 0.42f, 0.3f) : new Color(0.95f, 0.95f, 0.95f));
        }
        return ImageTexture.CreateFromImage(im);
    }
}
