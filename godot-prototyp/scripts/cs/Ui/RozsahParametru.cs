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
        AddChild(new Label { Text = popisek, CustomMinimumSize = new Vector2(190, 0), ClipText = true, TooltipText = min.Id + " · " + max.Id });
        AddChild(min); AddChild(max);
        min.NastavKompaktni(); max.NastavKompaktni();
        min.SizeFlagsHorizontal = SizeFlags.ShrinkBegin; max.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
    }
}
