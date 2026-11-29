using WillagePrototyp.Ui;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WillagePrototyp.Jadro;

namespace WillagePrototyp.OknoGeneratoru;

/// <summary>
/// G-5 / Gen-UI 8: seznam modulů M0–M7 + zástupné M6d, M8, M9. Každý modul je položka šablony PolozkaModulu (scéna sablona/PolozkaModulu.tscn):
/// tečka stavu, ikona, název, stav a čas. Zvolený modul je zvýrazněný; výběr vyšle ModulVybran.
/// </summary>
[GlobalClass]
public partial class SeznamModulu : VBoxContainer
{
    const string ScenaPolozky = "res://nastroje/ui/PolozkaModulu.tscn";
    [Signal] public delegate void ModulVybranEventHandler(string id);

    public string Vybrany { get; private set; } = "";
    readonly Dictionary<string, PolozkaModulu> _polozky = new();
    PackedScene? _scena;
    public int ItemCount => _polozky.Count;
    public IEnumerable<PolozkaModulu> Polozky => _polozky.Values;
    public PolozkaModulu? Polozka(string id) => _polozky.GetValueOrDefault(id);

    public override void _Ready()
    {
        AddThemeConstantOverride("separation", 4);
        var j = WillageJadro.Instance; if (j is null) return;
        j.ModulySeznam += _ => Obnov(j);
    }

    void Obnov(WillageJadro j)
    {
        _scena ??= GD.Load<PackedScene>(ScenaPolozky);
        foreach (var m in j.PosledniModuly)
        {
            if (!_polozky.TryGetValue(m.Id, out var p))
            {
                p = _scena.Instantiate<PolozkaModulu>(); AddChild(p); _polozky[m.Id] = p;
                string id = m.Id; p.Pressed += () => Vyber(id);
            }
            p.Nastav(m);
            p.SetPressedNoSignal(m.Id == Vybrany);
        }
    }

    /// <summary>Vybere modul (jako klik uživatele) a vyšle ModulVybran.</summary>
    public void Vyber(string id)
    {
        if (!_polozky.ContainsKey(id)) return;
        Vybrany = id;
        foreach (var (k, p) in _polozky) p.SetPressedNoSignal(k == id);
        EmitSignal(SignalName.ModulVybran, id);
    }

    /// <summary>Text položky (název + stav + čas) – např. „M6  Voda a průsak čeká“.</summary>
    public string StavPolozky(string id) => _polozky.TryGetValue(id, out var p) ? p.NazevText + " " + p.StavText : "";
}
