using WillagePrototyp.Ui;
using System.Globalization;
using Godot;
using WillagePrototyp.Jadro;

namespace WillagePrototyp.OknoGeneratoru;

/// <summary>
/// Gen-UI 2: seed planety v horní liště (SpinBox, 0…4294967295). Změna jde stejnou cestou jako editor parametru
/// <c>ParametrySveta.Seed</c> v modulu M0 (Nastav → zneplatní moduly). Hodnotu sleduje podle PlanetaInfo, takže ji změní i načtení WPLN
/// nebo editor v M0. Po potvrzení planety je zamčený.
/// </summary>
[GlobalClass]
public partial class SeedPlanety : SpinBox
{
    public const string IdParametru = "ParametrySveta.Seed";
    public long PosledniOdeslany { get; private set; } = -1;

    public override void _Ready()
    {
        Step = 1; Rounded = true; MinValue = 0; MaxValue = 4294967295; SelectAllOnFocus = true;
        TooltipText = "Seed planety (M0). Změna zneplatní všechny moduly; přepočet spustí „Přepočítat vše“.";
        var j = WillageJadro.Instance; if (j is null) return;
        ValueChanged += v => Odesli((long)v);
        j.PlanetaInfo += i => { SetValueNoSignal((long)i["Seed"]); Editable = !(bool)i["Potvrzena"]; };
    }

    /// <summary>Odešle seed do jádra (stejně jako zadání uživatelem); stejnou hodnotu dvakrát neposílá.</summary>
    public void Odesli(long seed)
    {
        var j = WillageJadro.Instance; if (j is null || !Editable || seed == PosledniOdeslany) return;
        PosledniOdeslany = seed;
        j.Nastav(IdParametru, seed.ToString(CultureInfo.InvariantCulture));
    }
}
