using Godot;
using Willage.Gen.Api.Konfigurator;

namespace WillagePrototyp.Ui;

/// <summary>Gen-UI 8: načtení obrázků šablony (ilustrace skupin, ikony modulů) podle cesty res://nastroje/ilustrace/…; chybějící soubor nahradí zástupný.</summary>
public static class ObrazkySablony
{
    /// <summary>Obrázek podle cesty; když chybí, zástupný (výchozí res://nastroje/ilustrace/zastupna.png). Neimportovaný soubor se čte přímo z disku.</summary>
    public static Texture2D? Nacti(string cesta, string zastupna = IlustraceSkupin.Zastupna)
    {
        foreach (var c in new[] { cesta, zastupna })
        {
            if (ResourceLoader.Exists(c)) return GD.Load<Texture2D>(c);
            string g = ProjectSettings.GlobalizePath(c);
            if (System.IO.File.Exists(g)) { var im = Image.LoadFromFile(g); if (im is not null) return ImageTexture.CreateFromImage(im); }
        }
        return null;
    }

    public static Texture2D? IkonaModulu(string modul) => Nacti(PopisModulu.Ikona(modul));
}
