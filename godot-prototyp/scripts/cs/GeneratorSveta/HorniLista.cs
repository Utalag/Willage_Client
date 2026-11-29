using WillagePrototyp.Ui;
using Godot;
using WillagePrototyp.Jadro;

namespace WillagePrototyp.OknoGeneratoru;

/// <summary>
/// G-5 / Gen-UI 2: horní lišta okna 1 – planeta (gen_ver, otisk, potvrzení), seed (uzel SeedPlanety) a příkazy: Přepočítat vše, Zrušit,
/// Výchozí vše, Potvrdit planetu (zamkne parametry a uloží WPLN do aktuální cesty), Uložit jako… / Načíst… (FileDialog, uzly DialogUlozit
/// a DialogNacist ve scéně). Tlačítka a dialogy jsou ve scéně, tady jen napojení na jádro.
/// </summary>
[GlobalClass]
public partial class HorniLista : HFlowContainer
{
    /// <summary>Načtení WPLN zařazeno do fronty (okno pak obnoví seznam a konfigurátor).</summary>
    [Signal] public delegate void NacitaniPlanetyEventHandler();
    public const string PriponaWpln = ".wpln";
    public Label Info { get; private set; } = null!;
    /// <summary>Gen-UI 8: verze generátoru a odznak stavu planety (červený nepotvrzená / zelený potvrzená).</summary>
    public Label Verze { get; private set; } = null!;
    public PanelContainer Odznak { get; private set; } = null!;
    public Label OdznakText => Odznak.GetNode<Label>("Text");
    public LineEdit Cesta { get; private set; } = null!;
    public SeedPlanety Seed { get; private set; } = null!;
    public FileDialog DialogUlozit { get; private set; } = null!;
    public FileDialog DialogNacist { get; private set; } = null!;

    public override void _Ready()
    {
        Info = GetNode<Label>("Info"); Verze = GetNode<Label>("Verze"); Odznak = GetNode<PanelContainer>("Odznak"); Cesta = GetNode<LineEdit>("Cesta"); Seed = GetNode<SeedPlanety>("Seed");
        DialogUlozit = GetNode<FileDialog>("DialogUlozit"); DialogNacist = GetNode<FileDialog>("DialogNacist");
        var j = WillageJadro.Instance; if (j is null) { Info.Text = "jádro chybí"; return; }
        GetNode<Button>("PrepocitatVse").Pressed += () => j.Generuj();
        GetNode<Button>("Zrusit").Pressed += j.Zrus;
        GetNode<Button>("VychoziVse").Pressed += () => j.Vychozi();
        GetNode<Button>("Potvrdit").Pressed += () => { j.Potvrd(); j.Uloz(Cesta.Text); };
        GetNode<Button>("Ulozit").Pressed += () => Otevri(DialogUlozit);
        GetNode<Button>("Nacti").Pressed += () => Otevri(DialogNacist);
        DialogUlozit.FileSelected += UlozitDo;
        DialogNacist.FileSelected += NactiZ;
        j.PlanetaInfo += i =>
        {
            string otisk = (string)i["OtiskPlanety"];
            Info.Text = $"{i["GenVer"]} · otisk {(otisk.Length > 12 ? otisk[..12] : otisk)} · {((bool)i["Potvrzena"] ? "POTVRZENÁ" : "nepotvrzená")} · {i["Kompatibilita"]}";
            bool potv = (bool)i["Potvrzena"];
            Verze.Text = "Verze: " + i["GenVer"];
            Odznak.ThemeTypeVariation = potv ? "OdznakZeleny" : "OdznakCerveny";
            OdznakText.Text = potv ? "POTVRZENÁ PLANETA" : "NEPOTVRZENÁ PLANETA";
            GetNode<Button>("Potvrdit").Disabled = (bool)i["Potvrzena"];
            GetNode<Button>("VychoziVse").Disabled = (bool)i["Potvrzena"];
        };
    }

    void Otevri(FileDialog d)
    {
        string abs = ProjectSettings.GlobalizePath(Cesta.Text);
        d.CurrentDir = System.IO.Path.GetDirectoryName(abs) ?? ProjectSettings.GlobalizePath("user://");
        d.CurrentFile = System.IO.Path.GetFileName(abs);
        d.PopupCentered();
    }

    /// <summary>Uloží planetu do souboru (po výběru v dialogu); chybějící příponu .wpln doplní.</summary>
    public void UlozitDo(string cesta)
    {
        var j = WillageJadro.Instance; if (j is null) return;
        if (!cesta.EndsWith(PriponaWpln, System.StringComparison.OrdinalIgnoreCase)) cesta += PriponaWpln;
        Cesta.Text = cesta; j.Uloz(cesta);
    }

    /// <summary>Načte planetu ze souboru (po výběru v dialogu) a vyšle NacitaniPlanety.</summary>
    public void NactiZ(string cesta)
    {
        var j = WillageJadro.Instance; if (j is null) return;
        Cesta.Text = cesta; j.Nacti(cesta); EmitSignal(SignalName.NacitaniPlanety);
    }
}
