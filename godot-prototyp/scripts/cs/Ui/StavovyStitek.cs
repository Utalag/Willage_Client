using Godot;
using Willage.Gen.Api.Konfigurator;

namespace WillagePrototyp.Ui;

/// <summary>
/// Gen-UI 8, šablona: stavový štítek modulu (SPOČÍTÁNO zelená / PROBÍHÁ žlutá / CHYBA červená / NEAKTIVNÍ šedá) podle katalogu komponent.
/// PanelContainer s dítětem Text; barvu určí varianta motivu (OdznakZeleny, OdznakZluty, OdznakCerveny, OdznakSedy). Stav dostane od okolí.
/// </summary>
[GlobalClass]
public partial class StavovyStitek : PanelContainer
{
    public string Stav { get; private set; } = "";
    public string TextStitku => GetNodeOrNull<Label>("Text")?.Text ?? "";

    public override void _Ready() { if (GetNodeOrNull<Label>("Text") is null) AddChild(new Label { Name = "Text" }); }

    /// <summary>Nastaví stav modulu (Spocitano, ZPameti, Ceka, Zastupny, Bezi, Chyba).</summary>
    public void Nastav(string stav)
    {
        if (GetNodeOrNull<Label>("Text") is null) AddChild(new Label { Name = "Text" });
        var (text, varianta) = PopisModulu.Stitek(stav);
        Stav = stav; GetNode<Label>("Text").Text = text; ThemeTypeVariation = varianta;
    }
}
