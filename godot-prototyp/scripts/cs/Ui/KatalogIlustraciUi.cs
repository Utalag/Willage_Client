using Godot;
using Willage.Gen.Api.Ilustrace;

namespace WillagePrototyp.Ui;

/// <summary>Knihovna UI (Gen-UI 9): načtení tabulky ilustrací skupin (res://nastroje/ilustrace/ilustrace-skupin.csv) – jednou, pro celé okno.</summary>
public static class KatalogIlustraciUi
{
    static System.Collections.Generic.IReadOnlyList<ZaznamIlustrace>? _tabulka;
    public static System.Collections.Generic.IReadOnlyList<ZaznamIlustrace> Tabulka => _tabulka ??= Nacti();

    static System.Collections.Generic.IReadOnlyList<ZaznamIlustrace> Nacti()
    {
        using var f = FileAccess.Open(KatalogIlustraci.Cesta, FileAccess.ModeFlags.Read);
        if (f is null) { GD.PushWarning("ilustrace-skupin.csv chybí: " + FileAccess.GetOpenError()); return new System.Collections.Generic.List<ZaznamIlustrace>(); }
        return KatalogIlustraci.Parsuj(f.GetAsText());
    }

    public static ZaznamIlustrace? Najdi(string modul, string skupina) => KatalogIlustraci.Najdi(Tabulka, modul, skupina);
}
