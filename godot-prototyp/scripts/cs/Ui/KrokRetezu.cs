using Godot;
using WillagePrototyp.OknoGeneratoru;

namespace WillagePrototyp.Ui;

/// <summary>Gen-UI 8, šablona: jeden článek řetězu přepočtu (scéna sablona/KrokRetezu.tscn): „M2 ✓“ spočteno / z paměti, žlutě čeká, zvolený modul zeleně zvýrazněný.</summary>
[GlobalClass]
public partial class KrokRetezu : PanelContainer
{
    public string Id { get; private set; } = "";
    public string Stav { get; private set; } = "";
    public bool Zvoleny { get; private set; }
    public string StavText => GetNode<Label>("Text").Text;

    public void Nastav(string id, string nazev, string stav, double ms, bool zvoleny)
    {
        Id = id; Stav = stav; Zvoleny = zvoleny; Name = "K_" + id;
        string znacka = stav switch { "Spocitano" or "ZPameti" => " ✓", "Bezi" => " …", _ => "" };
        GetNode<Label>("Text").Text = id + znacka;
        TooltipText = $"{id} {nazev}: {StavyModulu.Text(stav)}{(ms > 0 ? $", {ms:F0} ms" : "")}";
        ThemeTypeVariation = zvoleny ? "KrokRetezuAktivni" : stav switch { "Spocitano" or "ZPameti" => "KrokRetezuHotovy", "Ceka" or "Bezi" => "KrokRetezuCeka", _ => "KrokRetezu" };
        GetNode<Label>("Text").Modulate = stav == "Zastupny" && !zvoleny ? new Color(1, 1, 1, 0.55f) : Colors.White;
    }
}
