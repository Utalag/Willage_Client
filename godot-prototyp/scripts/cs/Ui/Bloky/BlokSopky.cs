using Godot;
using Willage.Gen.Api.Ilustrace;
using Willage.Gen.Api.Konfigurator;
using WillagePrototyp.OknoGeneratoru;

namespace WillagePrototyp.Ui.Bloky;

/// <summary>
/// Gen-UI 10: scéna bloku M1 Sopky (nastroje/ui/bloky/BlokSopky.tscn, odvozená od SkupinaParametru): místo obrázku funkční 2D řez kuželem sopky (SopkaRezView).
/// Řez se počítá skutečnou třídou Sopky z devíti tvarových parametrů bloku; rozmísťovací parametry (Sopek, rozteč, tolerance, okraj, odstup od startu) ho nemění.
/// </summary>
[GlobalClass]
public partial class BlokSopky : SkupinaParametru
{
    public SopkaRezView Rez => GetNode<SopkaRezView>("Karta/Obsah/Uvod/Rez");

    public override void Nastav(string nazev, int pocet, bool rozbaleno, string modul = "", SkupinaKonfiguratoru? skupina = null)
    {
        base.Nastav(nazev, pocet, rozbaleno, modul, skupina);
        Ilustrace.Visible = false; NastavZnacku("funkční řez (návrh)");
        Obnov();
    }

    public override void PripojEditor(EditorParametru e) { base.PripojEditor(e); e.Zmena += (_, _) => Obnov(); Obnov(); }

    /// <summary>Přepočítá řez z hodnot editorů bloku (chybějící = výchozí hodnoty z ParametrySveta).</summary>
    public void Obnov()
    {
        var v = new SopkaVstup();
        double C(string id, double vychozi) { foreach (var e in Editory) if (e.Id.EndsWith("." + id)) { try { return Konfigurator.Cislo(e.HodnotaJson()); } catch (System.FormatException) { return vychozi; } } return vychozi; }
        Rez.Nastav(v with
        {
            VyskaMinM = C("SopkaVyskaMinM", v.VyskaMinM), VyskaMaxM = C("SopkaVyskaMaxM", v.VyskaMaxM), SklonDeg = C("SopkaSklonDeg", v.SklonDeg), Gamma = C("SopkaGamma", v.Gamma), StropDeg = C("SopkaStropDeg", v.StropDeg),
            KraterRPodil = C("KraterRPodil", v.KraterRPodil), KraterHloubkaPodil = C("KraterHloubkaPodil", v.KraterHloubkaPodil), RezervaM = C("SopkaRezervaM", v.RezervaM), HladkostM = C("StropPovrchuHladkostM", v.HladkostM),
        });
    }
}
