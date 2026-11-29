using WillagePrototyp.Ui;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WillagePrototyp.Jadro;

namespace WillagePrototyp.OknoGeneratoru;

/// <summary>
/// Gen-UI 6: které moduly mají zastaralý náhled. Přijatá změna parametru (signál ParametrZmenen) zneplatní moduly ze seznamu „neplatné“,
/// jejich náhled i řez ukazují starou planetu, dokud se nespočítá nová (PlanetaHotova). Načtení WPLN zneplatní všechny moduly.
/// Uzel „Zastaralost“ je ve scéně GeneratorSveta.tscn; značku podle něj kreslí NahledModulu a PohledRezu.
/// </summary>
[GlobalClass]
public partial class ZastaralostNahledu : Node
{
    [Signal] public delegate void ZmenenaEventHandler();

    readonly HashSet<string> _moduly = new();
    public IReadOnlyCollection<string> Moduly => _moduly;
    public bool Zastaraly(string modul) => _moduly.Contains(modul);
    public bool Nejake => _moduly.Count > 0;

    public override void _Ready()
    {
        var j = WillageJadro.Instance; if (j is null) return;
        j.ParametrZmenen += (id, prijato, _, neplatne) => { if (prijato || id.EndsWith("*")) Oznac(neplatne); };
        j.PlanetaHotova += _ => Zrus();
    }

    public void Oznac(IEnumerable<string> moduly)
    {
        int n = _moduly.Count; foreach (var m in moduly) _moduly.Add(m);
        if (_moduly.Count != n) EmitSignal(SignalName.Zmenena);
    }

    /// <summary>Načtení WPLN / jiná změna celé sady: zastaralé jsou všechny hotové moduly.</summary>
    public void OznacVse()
    {
        var j = WillageJadro.Instance; if (j is null) return;
        Oznac(j.PosledniModuly.Where(m => !m.Zastupny).Select(m => m.Id));
    }

    public void Zrus() { if (_moduly.Count == 0) return; _moduly.Clear(); EmitSignal(SignalName.Zmenena); }
}
