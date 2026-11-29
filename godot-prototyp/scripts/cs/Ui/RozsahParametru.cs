using System.Collections.Generic;
using Godot;

namespace WillagePrototyp.Ui;

/// <summary>
/// Gen-UI 8, šablona: řádek „Rozsah (min / max)“ – popisek, dvě číselná pole a jednotka pro dvojici parametrů …Min…/…Max….
/// Oba parametry zůstávají samostatné editory (EditorParametru v kompaktním režimu); řádek jen skládá jejich vzhled.
/// </summary>
[GlobalClass]
public partial class RozsahParametru : HBoxContainer
{
    public EditorParametru Min { get; private set; } = null!;
    public EditorParametru Max { get; private set; } = null!;
    public IEnumerable<EditorParametru> Editory { get { yield return Min; yield return Max; } }

    public void Nastav(string popisek, EditorParametru min, EditorParametru max)
    {
        Min = min; Max = max;
        AddThemeConstantOverride("separation", 8);
        if (min.Info is { } a && max.Info is { } b) AddChild(PostavPopisky(a, b));
        else AddChild(new Label { Text = popisek, CustomMinimumSize = new Vector2(190, 0), ClipText = true, TooltipText = min.Id + " · " + max.Id });
        AddChild(min); AddChild(max);
        min.NastavKompaktni(); max.NastavKompaktni();
        min.SizeFlagsHorizontal = SizeFlags.ShrinkBegin; max.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
        if (min.Info is not null && max.Info is not null) { min.SizeFlagsVertical = SizeFlags.ShrinkCenter; max.SizeFlagsVertical = SizeFlags.ShrinkCenter; }
    }

    /// <summary>Gen-UI 10: popisky dvojice – oba názvy, popis minima a maxima a oba interní názvy malým písmem.</summary>
    static VBoxContainer PostavPopisky(Willage.Gen.Api.Konfigurator.InfoParametru min, Willage.Gen.Api.Konfigurator.InfoParametru max)
    {
        var v = new VBoxContainer { Name = "Popisky", CustomMinimumSize = new Vector2(240, 0), TooltipText = min.Id + " · " + max.Id, MouseFilter = MouseFilterEnum.Pass };
        v.AddThemeConstantOverride("separation", 1);
        v.AddChild(new Label { Name = "Nazev", Text = min.Nazev + " / " + max.Nazev, AutowrapMode = TextServer.AutowrapMode.WordSmart });
        v.AddChild(new Label { Name = "PopisMin", Text = "min: " + min.Popis, ThemeTypeVariation = "Tlumeny", AutowrapMode = TextServer.AutowrapMode.WordSmart });
        v.AddChild(new Label { Name = "PopisMax", Text = "max: " + max.Popis, ThemeTypeVariation = "Tlumeny", AutowrapMode = TextServer.AutowrapMode.WordSmart });
        string stav = min.Stav == "schvaleno" && max.Stav == "schvaleno" ? "" : min.Stav == "k-overeni" || max.Stav == "k-overeni" ? " · k ověření" : " · návrh popisu";
        var id = new Label { Name = "Interni", Text = min.InterniNazev + " · " + max.InterniNazev + stav, ThemeTypeVariation = "Tlumeny" };
        id.AddThemeFontSizeOverride("font_size", 10); v.AddChild(id);
        return v;
    }
}
