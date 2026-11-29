using WillagePrototyp.Ui;
using System.Collections.Generic;
using Godot;
using WillagePrototyp.Jadro;

namespace WillagePrototyp.OknoGeneratoru;

/// <summary>
/// G-5 / Gen-UI 8: řetěz přepočtu M0 → … → M9 dole v okně. Každý modul je článek šablony KrokRetezu (✓ spočteno nebo z paměti, žlutě čeká,
/// zvolený modul zvýrazněný). Stav průběžně ze signálu ModulHotov (po modulech na pozadí).
/// </summary>
[GlobalClass]
public partial class RetezPrepoctu : HBoxContainer
{
    const string ScenaKroku = "res://nastroje/ui/KrokRetezu.tscn";
    readonly Dictionary<string, KrokRetezu> _kroky = new();
    readonly Dictionary<string, (string nazev, double ms)> _info = new();
    readonly Dictionary<string, string> _stav = new();
    PackedScene? _scena;
    public IReadOnlyDictionary<string, string> Stavy => _stav;
    public IReadOnlyDictionary<string, KrokRetezu> Kroky => _kroky;
    public double PosledniCelkemMs { get; private set; }
    public string Zvoleny { get; private set; } = "";
    double _beh;

    public override void _Ready()
    {
        AddThemeConstantOverride("separation", 6);
        var j = WillageJadro.Instance; if (j is null) return;
        j.ModulySeznam += _ => { foreach (var m in j.PosledniModuly) Nastav(m.Id, m.Nazev, m.Stav.ToString(), m.Ms); };
        j.ModulHotov += (id, n, st, ms) => { _beh += ms; Nastav(id, n, st, ms); };
        j.PlanetaHotova += _ => { PosledniCelkemMs = j.PosledniVysledek?.Ms ?? _beh; _beh = 0; };
    }

    /// <summary>Zvýrazní článek zvoleného modulu.</summary>
    public void ZvyrazniModul(string id)
    {
        Zvoleny = id;
        foreach (var (k, c) in _kroky) { var (n, ms) = _info.GetValueOrDefault(k); c.Nastav(k, n, _stav[k], ms, k == id); }
    }

    void Nastav(string id, string nazev, string stav, double ms)
    {
        _scena ??= GD.Load<PackedScene>(ScenaKroku);
        if (!_kroky.TryGetValue(id, out var k))
        {
            if (_kroky.Count > 0) AddChild(new Label { Text = "→", ThemeTypeVariation = "Tlumeny" });
            k = _scena.Instantiate<KrokRetezu>(); AddChild(k); _kroky[id] = k;
        }
        _stav[id] = stav; _info[id] = (nazev, ms);
        k.Nastav(id, nazev, stav, ms, id == Zvoleny);
    }
}
