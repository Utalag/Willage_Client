using Godot;
using Willage.Gen.Api.Ilustrace;

namespace WillagePrototyp.Ui;

/// <summary>
/// Knihovna UI (Gen-UI 9, NÁVRH): referenční ilustrace skupiny parametrů = dva malé schematické výřezy mapy vedle sebe,
/// vlevo „výchozí“ hodnoty, vpravo „aktuální“ (přepočítá se při změně parametru), pod nimi popisek. Výřezy generuje čistá logika
/// (Willage.Gen.Api/Ilustrace, recept z KatalogVyrezu); komponenta jen skládá obrázky. Scéna ui/ReferencniVyrez.tscn.
/// </summary>
[GlobalClass]
public partial class ReferencniVyrez : VBoxContainer
{
    public const int Velikost = 96;
    TextureRect _pred = null!, _po = null!; Label _popisek = null!, _stitekPo = null!;
    public ZaznamIlustrace? Zaznam { get; private set; }
    public Vyrez? Pred { get; private set; }
    public Vyrez? Po { get; private set; }
    public HodnotyVyrezu Vychozi { get; private set; } = new();
    /// <summary>Kolikrát se výřez „po“ přepočítal (testy).</summary>
    public int Prepoctu { get; private set; }
    public TextureRect ObrazekPred => _pred;
    public TextureRect ObrazekPo => _po;
    public string PopisekText => _popisek.Text;

    void Najdi()
    {
        _pred ??= GetNode<TextureRect>("Radek/Pred/Obrazek"); _po ??= GetNode<TextureRect>("Radek/Po/Obrazek");
        _popisek ??= GetNode<Label>("Popisek"); _stitekPo ??= GetNode<Label>("Radek/Po/Stitek");
    }

    /// <summary>Nastaví recept z katalogu a výchozí hodnoty; „aktuální“ hodnoty se zadají v <see cref="Obnov"/>.</summary>
    public void Nastav(ZaznamIlustrace zaznam, HodnotyVyrezu vychozi, HodnotyVyrezu aktualni)
    {
        Najdi(); Zaznam = zaznam; Vychozi = vychozi;
        Pred = KatalogVyrezu.Vytvor(zaznam.Recept, vychozi); _pred.Texture = Textura(Pred);
        Obnov(aktualni);
        _popisek.Text = $"{zaznam.Popisek} · pevný referenční kus {Pred.N}×{Pred.M} po {Willage.Gen.Api.Konfigurator.FormatyUi.Cislo(Pred.KrokM)} m";
        _pred.TooltipText = _po.TooltipText = "Pevný referenční kus (návrh) nezávislý na generované mapě: zjednodušený model účinku skupiny. Vlevo výchozí, vpravo aktuální hodnoty.";
    }

    /// <summary>Přepočítá pravý výřez z aktuálních hodnot parametrů skupiny.</summary>
    public void Obnov(HodnotyVyrezu aktualni)
    {
        Najdi(); if (Zaznam is null) return;
        Po = KatalogVyrezu.Vytvor(Zaznam.Recept, aktualni); _po.Texture = Textura(Po); Prepoctu++;
        bool shoda = Pred is not null && Pred.Shoduje(Po);
        _stitekPo.Text = shoda ? "aktuální (= výchozí)" : "aktuální";
    }

    ImageTexture Textura(Vyrez v)
    {
        if (Zaznam?.Pohled == "izo") { var (b, w, h) = VyrezRender.Izo(v); return ImageTexture.CreateFromImage(Image.CreateFromData(w, h, false, Image.Format.Rgba8, b)); }
        return ImageTexture.CreateFromImage(Image.CreateFromData(v.N, v.M, false, Image.Format.Rgba8, VyrezRender.Rgba(v)));
    }
}
