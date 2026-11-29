using WillagePrototyp.Ui;
using System.Linq;
using Godot;
using WillagePrototyp.Jadro;

namespace WillagePrototyp.OknoGeneratoru;

/// <summary>Gen-UI 8, šablona: stavový řádek zvoleného modulu dole – tečka a „M5 Klima a biomy · SPOČÍTÁNO · 1 240 ms“. Uzly Tecka a Text jsou ve scéně.</summary>
[GlobalClass]
public partial class StavovyRadek : HBoxContainer
{
    public string Modul { get; private set; } = "";
    public string TextStavu => GetNode<Label>("Text").Text;

    public override void _Ready()
    {
        var j = WillageJadro.Instance; if (j is null) return;
        j.ModulySeznam += _ => Obnov();
    }

    public void Zobraz(string modul) { Modul = modul; Obnov(); }

    void Obnov()
    {
        var j = WillageJadro.Instance; var m = j?.PosledniModuly.FirstOrDefault(x => x.Id == Modul);
        if (m is null) { GetNode<Label>("Text").Text = ""; return; }
        string st = m.Stav.ToString();
        GetNode<TeckaStavu>("Tecka").Barva = StavyModulu.BarvaTecky(st); GetNode<StavovyStitek>("Stitek").Nastav(st);
        GetNode<Label>("Text").Text = $"{m.Id} {m.Nazev}{(m.Ms > 0 ? $" · {m.Ms:F0} ms" : "")}";
    }
}
