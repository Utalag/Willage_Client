using WillagePrototyp.Ui;
using Godot;
using Willage.Gen.Api.Dto;
using Willage.Gen.Api.Konfigurator;

namespace WillagePrototyp.OknoGeneratoru;

/// <summary>
/// Gen-UI 8, šablona: položka seznamu modulů (scéna sablona/PolozkaModulu.tscn) – tečka stavu, ikona, „M0 Planeta“ a pod tím stav a čas.
/// Tlačítko s přepínáním: zvolená položka je zelená. Hodnoty dává SeznamModulu z ModulDto.
/// </summary>
[GlobalClass]
public partial class PolozkaModulu : Button
{
    public string Id { get; private set; } = "";
    public string Stav { get; private set; } = "";
    public string StavText { get; private set; } = "";
    public string NazevText { get; private set; } = "";
    public Color BarvaTecky => _tecka.Barva;
    TeckaStavu _tecka = null!; TextureRect _ikona = null!; Label _nazev = null!, _stav = null!;

    public override void _Ready() => Najdi();

    void Najdi()
    {
        _tecka ??= GetNode<TeckaStavu>("Radek/Tecka"); _ikona ??= GetNode<TextureRect>("Radek/Ikona");
        _nazev ??= GetNode<Label>("Radek/Text/Nazev"); _stav ??= GetNode<Label>("Radek/Text/Stav");
    }

    public void Nastav(ModulDto m)
    {
        Najdi();
        Id = m.Id; Stav = m.Stav.ToString(); Name = "P_" + m.Id;
        NazevText = $"{m.Id}  {m.Nazev}";
        StavText = StavyModulu.Text(Stav) + (m.Ms > 0 ? $" · {m.Ms:F0} ms" : "");
        _nazev.Text = NazevText; _stav.Text = StavText;
        _tecka.Barva = StavyModulu.BarvaTecky(Stav);
        _ikona.Texture ??= ObrazkySablony.IkonaModulu(m.Id);
        TooltipText = $"{m.Id} {m.Nazev}\nklíč {m.Klic}\nzávisí na {(m.Zavislosti.Count == 0 ? "–" : string.Join(", ", m.Zavislosti))}\nsoubory {string.Join(", ", m.Soubory)}{(m.Zastupny ? "\nzástupný: " + m.Popis : "")}";
    }
}
