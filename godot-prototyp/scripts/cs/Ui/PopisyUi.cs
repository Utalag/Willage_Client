using Godot;
using Willage.Gen.Api.Konfigurator;

namespace WillagePrototyp.Ui;

/// <summary>Knihovna UI (Gen-UI 10): načtení tabulky popisů (res://nastroje/popisy/popisy.csv) – jednou, pro celé okno. Texty jsou v datech, ne v kódu.</summary>
public static class PopisyUi
{
    static TabulkaPopisu? _tabulka;
    public static TabulkaPopisu Tabulka => _tabulka ??= Nacti();

    static TabulkaPopisu Nacti()
    {
        using var f = FileAccess.Open(TabulkaPopisu.Cesta, FileAccess.ModeFlags.Read);
        if (f is null) { GD.PushWarning("popisy.csv chybí: " + FileAccess.GetOpenError()); return TabulkaPopisu.Prazdna; }
        return TabulkaPopisu.Parsuj(f.GetAsText());
    }

    public static InfoParametru? Info(string id) => Tabulka.Parametr(id);
    public static RadekPopisu? Skupina(string modul, string skupina) => Tabulka.Skupina(modul, skupina);
}
