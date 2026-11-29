using System;
using System.Linq;
using Godot;
using Willage.Gen.Api.Konfigurator;

namespace WillagePrototyp.Ui;

/// <summary>
/// G-5: editor jednoho parametru (řádek konfigurátoru) postavený z PopisEditoru (Konfigurator, bez Godotu).
/// Celé/desetinné → SpinBox (+ HSlider, když schéma zná rozsah), logický → CheckButton, volba → OptionButton,
/// text → LineEdit, pole/tabulka → LineEdit s JSON (vlastní prvek tabulky zatím není). „?“ = nápověda (zástupná, texty nejsou ve v1).
/// Změnu od uživatele pošle signálem Zmena(id, json); sám nic nepočítá.
/// </summary>
[GlobalClass]
public partial class EditorParametru : HBoxContainer
{
    [Signal] public delegate void ZmenaEventHandler(string id, string json);
    [Signal] public delegate void NapovedaEventHandler(string id, string text);

    public PopisEditoru? Popis { get; private set; }
    public string Id => Popis?.Parametr.Id ?? "";
    /// <summary>Hlavní ovládací prvek (SpinBox, CheckButton, OptionButton, LineEdit).</summary>
    public Control? Prvek { get; private set; }
    public HSlider? Posuvnik { get; private set; }
    public string? PosledniOdeslany { get; private set; }
    bool _tahne;
    int _desetin = 6;

    /// <summary>Počet desetinných míst čísla (přes decimal: 315.36 → 2, 1e-5 → 5), nejvýš 10.</summary>
    static int Desetin(double x)
    {
        if (x == 0 || !double.IsFinite(x) || Math.Abs(x) > 7e27) return 0;
        return Math.Min(10, (decimal.GetBits((decimal)x)[3] >> 16) & 0xFF);
    }

    /// <summary>Hodnota prvku zaokrouhlená na desetiny kroku – Range ukládá min + n·krok, takže 315.36 by bylo 315.36000000000001.</summary>
    double Zaokrouhli(double v) => Math.Round(v, _desetin);

    /// <summary>Gen-UI 10: popis z tabulky popisů (název, popis, interní název); null = starý popisek ze schématu.</summary>
    public InfoParametru? Info { get; private set; }
    /// <summary>Popisky vlevo (název, popis, interní název) – VBox, když je znám popis z tabulky.</summary>
    public Control Popisky => GetChild<Control>(0);

    public void Nastav(PopisEditoru p, InfoParametru? info = null)
    {
        Info = info; Popis = p; Name = "E_" + p.Parametr.Id.Replace('.', '_');
        PosledniOdeslany = p.Parametr.Hodnota;
        _volby = null; _dvojice = null; Posuvnik = null; _vtl.Clear();
        foreach (var c in GetChildren()) { RemoveChild(c); c.QueueFree(); }
        string tip = p.Parametr.Id + (string.IsNullOrEmpty(p.Parametr.Poznamka) ? "" : "\n" + p.Parametr.Poznamka);
        if (info is null) AddChild(new Label { Text = p.Popisek, CustomMinimumSize = new Vector2(190, 0), TooltipText = tip, MouseFilter = MouseFilterEnum.Pass, ClipText = true });
        else AddChild(PostavPopisky(p, info, tip));
        string h = p.Parametr.Hodnota;
        switch (p.Druh)
        {
            case DruhEditoru.Cele:
            case DruhEditoru.Desetinne:
                // krok ze schématu; bez kroku (0) krok podle zápisu hodnoty a minima, aspoň 3 desetiny (SpinBox ukazuje tolik desetin, kolik má krok)
                double hv = Konfigurator.Cislo(h);
                double krok = p.Krok > 0 ? p.Krok : p.Druh == DruhEditoru.Cele ? 1 : Math.Pow(10, -Math.Max(3, Math.Max(Desetin(hv), p.Posuvnik ? Desetin(p.Min) : 0)));
                _desetin = Desetin(krok);
                var sb = new SpinBox { Step = krok, MinValue = p.Posuvnik ? p.Min : -1e12, MaxValue = p.Posuvnik ? p.Max : 1e12, AllowGreater = !p.Posuvnik, AllowLesser = !p.Posuvnik,
                    CustomMinimumSize = new Vector2(110, 0), SelectAllOnFocus = true };
                if (p.Druh == DruhEditoru.Cele) sb.Rounded = true;
                if (p.Posuvnik)
                {
                    Posuvnik = new HSlider { MinValue = p.Min, MaxValue = p.Max, Step = krok, CustomMinimumSize = new Vector2(90, 0), SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ShrinkCenter };
                    Posuvnik.SetValueNoSignal(hv);
                    Posuvnik.DragStarted += () => _tahne = true;
                    Posuvnik.DragEnded += zmena => { _tahne = false; if (zmena) Odesli(Zaokrouhli(Posuvnik.Value)); };
                    Posuvnik.ValueChanged += v => { sb.SetValueNoSignal(v); if (!_tahne) Odesli(Zaokrouhli(v)); };
                    AddChild(Posuvnik);
                }
                sb.SetValueNoSignal(hv);
                sb.ValueChanged += v => { Posuvnik?.SetValueNoSignal(v); Odesli(Zaokrouhli(v)); };
                Prvek = sb; break;
            case DruhEditoru.Prepinac:
                var cb = new CheckButton(); cb.SetPressedNoSignal(Konfigurator.Logicka(h)); cb.Toggled += v => Odesli(v); Prvek = cb; break;
            case DruhEditoru.Volba:
                var ob = new OptionButton(); string akt = Konfigurator.Retezec(h);
                for (int i = 0; i < (p.Parametr.Volby?.Count ?? 0); i++) { ob.AddItem(p.Parametr.Volby![i], i); if (p.Parametr.Volby[i] == akt) ob.Selected = i; }
                ob.ItemSelected += i => { Odesli(ob.GetItemText((int)i)); SynchronizujVolby(); }; Prvek = ob;
                if (info is { Volby.Count: > 0 } && Enumerable.Range(0, ob.ItemCount).All(i => info.Volby.Any(v => v.Hodnota == ob.GetItemText(i)))) PostavTlacitkaVolby(ob, p, info);
                else if (ob.ItemCount <= MaxTlacitekVolby) PostavTlacitkaVolby(ob, p, null);
                break;
            case DruhEditoru.Text:
                var te = new LineEdit { Text = Konfigurator.Retezec(h), CustomMinimumSize = new Vector2(200, 0) }; te.TextSubmitted += t => Odesli(t); Prvek = te; break;
            default:
                var je = new LineEdit { Text = h, CustomMinimumSize = new Vector2(260, 0), SizeFlagsHorizontal = SizeFlags.ExpandFill, TooltipText = p.PoznamkaEditoru ?? "" };
                je.TextSubmitted += t => { Odesli(t); SynchronizujDvojici(); }; Prvek = je;
                if (DvojiceParametru.JeDvojiceCisel(h, out double dx, out double dy)) PostavDvojici(je, dx, dy);
                break;
        }
        if (Prvek.SizeFlagsHorizontal == SizeFlags.Fill && Posuvnik is null) Prvek.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        AddChild(Prvek);
        if (_dvojice is not null) foreach (var sp in _dvojice) AddChild(sp);   // [X, Y] až za skrytým modelem
        if (Prvek is CheckButton) Prvek.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
        string jed = p.Parametr.Jednotka;
        if (p.Druh is DruhEditoru.Cele or DruhEditoru.Desetinne && jed is not ("" or "–" or "-"))
            AddChild(new Label { Name = "Jednotka", Text = jed, ThemeTypeVariation = "Tlumeny", CustomMinimumSize = new Vector2(34, 0) });
        if (p.Zamceny)
            AddChild(new TextureRect { Name = "Zamek", Texture = ObrazkySablony.Nacti($"{IlustraceSkupin.Zaklad}ikony/ui/zamek.png"), CustomMinimumSize = new Vector2(20, 20), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, TooltipText = p.DuvodZamceni, MouseFilter = MouseFilterEnum.Pass, SizeFlagsVertical = SizeFlags.ShrinkCenter });
        if (p.PoznamkaEditoru is not null && _dvojice is null) AddChild(new Label { Text = "JSON", TooltipText = p.PoznamkaEditoru, MouseFilter = MouseFilterEnum.Pass, Modulate = new Color(1, 0.75f, 0.75f) });
        var n = new Button { Name = "Napoveda", Text = "?", TooltipText = p.Napoveda };
        n.Pressed += () => EmitSignal(SignalName.Napoveda, Id, NapovedaText());
        AddChild(n);
        Zamkni(p.Zamceny, p.DuvodZamceni);
        if (info is not null) foreach (var c in GetChildren().Skip(1)) if (c is Control cc && cc.SizeFlagsVertical == SizeFlags.Fill && cc.Name != "Volby") cc.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        if (info is { Nepouziva: true }) { Modulate = new Color(1, 1, 1, 0.5f); TooltipText = "Kód tento parametr nepoužívá, hodnota nic neovlivní."; }
        else Modulate = Colors.White;
        if (Kompaktni) NastavKompaktni();
    }

    /// <summary>Gen-UI 10: název (hlavní řádek), jednovětný popis a malým písmem interní název (+ stav popisu).</summary>
    static VBoxContainer PostavPopisky(PopisEditoru p, InfoParametru info, string tip)
    {
        bool prep = p.Druh == DruhEditoru.Prepinac;
        var v = new VBoxContainer { Name = "Popisky", CustomMinimumSize = new Vector2(prep ? 330 : 240, 0), SizeFlagsHorizontal = prep ? SizeFlags.ExpandFill : SizeFlags.Fill, TooltipText = tip, MouseFilter = MouseFilterEnum.Pass };
        v.AddThemeConstantOverride("separation", 1);
        v.AddChild(new Label { Name = "Nazev", Text = info.Nazev, TooltipText = tip, MouseFilter = MouseFilterEnum.Pass, AutowrapMode = TextServer.AutowrapMode.WordSmart });
        v.AddChild(new Label { Name = "Popis", Text = info.Popis, ThemeTypeVariation = "Tlumeny", AutowrapMode = TextServer.AutowrapMode.WordSmart });
        var id = new Label { Name = "Interni", Text = info.Podpis, ThemeTypeVariation = "Tlumeny" };
        id.AddThemeFontSizeOverride("font_size", 10); v.AddChild(id);
        return v;
    }

    // ---- Gen-UI 8: řádky šablony ----
    /// <summary>Výběr z nejvýš tolika možností jsou přepínací tlačítka, delší výběr zůstane rozbalovací seznam.</summary>
    public const int MaxTlacitekVolby = 4;
    BoxContainer? _volby; SpinBox[]? _dvojice; readonly System.Collections.Generic.List<Button> _vtl = new();
    /// <summary>Tlačítka výběru (null = rozbalovací seznam).</summary>
    public BoxContainer? TlacitkaVolby => _volby;
    /// <summary>Tlačítka voleb (v obou režimech: v řadě i jako karty s popisem).</summary>
    public System.Collections.Generic.IReadOnlyList<Button> TlacitkaVoleb => _vtl;
    /// <summary>Dvě číselná pole [X, Y] (null = parametr není dvojice).</summary>
    public SpinBox[]? Dvojice => _dvojice;
    /// <summary>Rozsah: editor ve dvojici min/max v řádku Rozsah (bez popisku, jazdce a „?“; řádek je v RozsahParametru).</summary>
    public bool Kompaktni { get; private set; }

    void PostavTlacitkaVolby(OptionButton ob, PopisEditoru p, InfoParametru? info)
    {
        ob.Visible = false; bool karty = info is not null;
        _volby = karty ? new VBoxContainer { Name = "Volby", SizeFlagsHorizontal = SizeFlags.ExpandFill } : new HBoxContainer { Name = "Volby" };
        var sk = new ButtonGroup();
        for (int i = 0; i < ob.ItemCount; i++)
        {
            int ii = i; string hodnota = ob.GetItemText(i); var vp = info?.Volby.FirstOrDefault(v => v.Hodnota == hodnota);
            var b = new Button { Text = vp?.Nazev ?? hodnota, ToggleMode = true, ButtonGroup = sk, ThemeTypeVariation = "Zalozka", Name = "V_" + hodnota, ButtonPressed = ob.Selected == i, TooltipText = hodnota };
            string ik = $"{IlustraceSkupin.Zaklad}ikony/volby/{p.Parametr.Id.Replace('.', '_')}_{hodnota}.png";   // volitelná ikona volby (zatím žádné soubory)
            if (ResourceLoader.Exists(ik) || System.IO.File.Exists(ProjectSettings.GlobalizePath(ik))) { b.Icon = ObrazkySablony.Nacti(ik); b.ExpandIcon = true; }
            b.Pressed += () => { if (ob.Selected == ii) return; ob.Select(ii); Odesli(ob.GetItemText(ii)); };
            _vtl.Add(b);
            if (!karty) { _volby.AddChild(b); continue; }
            b.CustomMinimumSize = new Vector2(110, 0);
            var radek = new HBoxContainer { Name = "K_" + hodnota }; radek.AddThemeConstantOverride("separation", 8);
            radek.AddChild(b);
            radek.AddChild(new Label { Name = "Popis", Text = vp!.Popis, ThemeTypeVariation = "Tlumeny", SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ShrinkCenter, CustomMinimumSize = new Vector2(200, 0), AutowrapMode = TextServer.AutowrapMode.WordSmart });
            _volby.AddChild(radek);
        }
        AddChild(_volby);
    }

    void SynchronizujVolby()
    {
        if (_volby is null || Prvek is not OptionButton o) return;
        for (int i = 0; i < _vtl.Count; i++) _vtl[i].SetPressedNoSignal(o.Selected == i);
    }

    void PostavDvojici(LineEdit model, double x, double y)
    {
        model.Visible = false;
        _dvojice = new SpinBox[2];
        for (int k = 0; k < 2; k++)
        {
            var sp = new SpinBox { Name = k == 0 ? "X" : "Y", Prefix = k == 0 ? "X" : "Y", Rounded = false, MinValue = -1e12, MaxValue = 1e12, AllowGreater = true, AllowLesser = true,
                Step = 1, CustomMinimumSize = new Vector2(96, 0), SelectAllOnFocus = true, SizeFlagsHorizontal = SizeFlags.ShrinkBegin };
            sp.SetValueNoSignal(k == 0 ? x : y);
            sp.ValueChanged += _ => { model.Text = DvojiceParametru.DvojiceNaJson(_dvojice![0].Value, _dvojice[1].Value); Odesli(model.Text); };
            _dvojice[k] = sp;
        }
    }

    void SynchronizujDvojici()
    {
        if (_dvojice is null || Prvek is not LineEdit le || !DvojiceParametru.JeDvojiceCisel(le.Text, out double x, out double y)) return;
        _dvojice[0].SetValueNoSignal(x); _dvojice[1].SetValueNoSignal(y);
    }

    /// <summary>Řádek Rozsah: schová popisek, posuvník a „?“, zůstane číselné pole (a jednotka).</summary>
    public void NastavKompaktni()
    {
        Kompaktni = true;
        if (GetChildOrNull<Control>(0) is { } l) l.Visible = false;
        if (Posuvnik is not null) Posuvnik.Visible = false;
        if (GetNodeOrNull<Button>("Napoveda") is { } n) n.Visible = false;
        if (Prvek is not null) Prvek.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
    }

    T? GetChildOrNull<T>(int i) where T : Node => i < GetChildCount() ? GetChild(i) as T : null;

    /// <summary>Gen-UI 4: nápověda s aktuální hodnotou v editoru (i nepotvrzenou); při neplatném JSONu s hodnotou ze sady.</summary>
    public string NapovedaText()
    {
        if (Popis is null) return "";
        string h; try { h = HodnotaJson(); } catch (System.FormatException) { h = Popis.Parametr.Hodnota; }
        return NapovedaParametru.Text(Popis.Parametr with { Hodnota = h }, Popis.Zamceny && !Popis.Parametr.JenCteni);
    }

    /// <summary>Gen-UI 2: hodnota změněná jinde (seed v liště, načtení WPLN) – editor se přestaví s novou hodnotou, bez odeslání.</summary>
    public void NastavHodnotu(string json)
    {
        if (Popis is null || json == PosledniOdeslany) return;
        Nastav(Popis with { Parametr = Popis.Parametr with { Hodnota = json } }, Info);
    }

    void Zamkni(bool z, string duvod)
    {
        switch (Prvek)
        {
            case SpinBox s: s.Editable = !z; break;
            case LineEdit le: le.Editable = !z; break;
            case BaseButton b: b.Disabled = z; break;
        }
        if (Posuvnik is not null) Posuvnik.Editable = !z;
        foreach (var vb in _vtl) vb.Disabled = z;
        if (_dvojice is not null) foreach (var sp in _dvojice) sp.Editable = !z;
        if (z) { Prvek!.TooltipText = duvod; Modulate = new Color(0.8f, 0.8f, 0.8f); }
    }

    public bool Zamceny => Popis?.Zamceny ?? true;

    /// <summary>Aktuální hodnota editoru jako JSON (stejný převod jako při odeslání).</summary>
    public string HodnotaJson() => Popis is null || Prvek is null ? "null" : Konfigurator.NaJson(Popis.Druh, Prvek switch
    {
        SpinBox s => (object)Zaokrouhli(s.Value),
        CheckButton c => c.ButtonPressed,
        OptionButton o => o.GetItemText(o.Selected),
        LineEdit le => le.Text,
        _ => "null",
    });

    /// <summary>Simulace uživatele (testy): nastaví prvek, jako by hodnotu zadal uživatel (vyšle Zmena).</summary>
    public void ZadejJakoUzivatel(Variant v)
    {
        if (Zamceny) return;   // zamčený prvek uživatel nezmění (Editable = false / Disabled)
        switch (Prvek)
        {
            case SpinBox s: s.Value = v.AsDouble(); break;
            case CheckButton c: c.ButtonPressed = v.AsBool(); break;
            case OptionButton o: for (int i = 0; i < o.ItemCount; i++) if (o.GetItemText(i) == v.AsString()) { o.Select(i); Odesli(v.AsString()); SynchronizujVolby(); } break;
            case LineEdit le: le.Text = v.AsString(); Odesli(le.Text); SynchronizujDvojici(); break;
        }
    }

    void Odesli(object v)
    {
        if (Popis is null || Popis.Zamceny) return;
        string j;
        try { j = Konfigurator.NaJson(Popis.Druh, v); }
        catch (FormatException e) { Oznac(false, e.Message); return; }
        if (j == PosledniOdeslany) return;
        PosledniOdeslany = j;
        EmitSignal(SignalName.Zmena, Id, j);
    }

    /// <summary>Výsledek Nastav z jádra: odmítnuto → červeně s důvodem.</summary>
    public void Oznac(bool prijato, string duvod)
    {
        Modulate = prijato ? (Zamceny ? new Color(0.8f, 0.8f, 0.8f) : Colors.White) : new Color(1, 0.55f, 0.55f);
        if (Prvek is not null && !prijato) Prvek.TooltipText = duvod;
    }
}
