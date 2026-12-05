using Willage.Sim.Entity;
using Willage.Sim.Entity.Komponenty;
using Willage.Sim.Jadro;
using Willage.Sim.Profily;
using Willage.Sim.Prostor;
using Willage.Sim.Rozhodovani;
using Willage.Sim.Udalosti;

namespace Willage.Sim.Cinnosti;

/// <summary>Kontext jednoho tiku vykonání činnosti u jedné entity (odkazy, bez alokací).</summary>
public ref struct KontextCinnosti
{
    public KontextCinnosti(
        SvetSimulace svet, Tick tick, EntitaId entita, ulong seed,
        ProfilDruhu profil, PravidloProvedeni pravidlo,
        ref ZamerKomponenta zamer, ref PolohaKomponenta poloha, ref CinnostKomponenta cinnost,
        ref PotrebyKomponenta potreby, bool maPotreby, List<EntitaId> keZruseni)
    {
        Svet = svet;
        Tick = tick;
        Entita = entita;
        Seed = seed;
        Profil = profil;
        Pravidlo = pravidlo;
        Zamer = ref zamer;
        Poloha = ref poloha;
        Cinnost = ref cinnost;
        Potreby = ref potreby;
        MaPotreby = maPotreby;
        KeZruseni = keZruseni;
    }

    public SvetSimulace Svet;
    public Tick Tick;
    public EntitaId Entita;
    public ulong Seed;
    public ProfilDruhu Profil;
    public PravidloProvedeni Pravidlo;
    public ref ZamerKomponenta Zamer;
    public ref PolohaKomponenta Poloha;
    public ref CinnostKomponenta Cinnost;
    public ref PotrebyKomponenta Potreby;
    public bool MaPotreby;
    public List<EntitaId> KeZruseni;

    public void VydejObnovu(DruhPotreby druh, float mnozstvi) =>
        Svet.Udalosti.Vydej(new UdalostPotrebaUspokojena(Tick, Entita, druh, mnozstvi));

    public void Dokonci(VysledekCinnosti vysledek)
    {
        Zamer.Hotovo = true;
        // Další běh téže činnosti (rozhodování ji může zvolit znovu) musí začít od nuly: nový bod procházky, žádná fáze lovu.
        Cinnost.MaBodProchazky = false;
        Cinnost.Faze = FazeLovu.Zadna;
        Svet.Udalosti.Vydej(new UdalostCinnostDokoncena(Tick, Entita, Zamer.Cinnost, Zamer.Cil, vysledek));
    }

    public void PridatObnovu(DruhPotreby potreba, double bodyZaTik)
    {
        Cinnost.NahromadenaObnova += bodyZaTik;
        double davka = Pravidlo.DavkaBodu;
        while (Cinnost.NahromadenaObnova >= davka)
        {
            Cinnost.NahromadenaObnova -= davka;
            VydejObnovu(potreba, (float)davka);
        }
    }

    public void VyprazdniZasobnikObnovy(DruhPotreby? potreba)
    {
        if (potreba is not { } p || Cinnost.NahromadenaObnova <= 0) return;
        VydejObnovu(p, (float)Cinnost.NahromadenaObnova);
        Cinnost.NahromadenaObnova = 0;
    }

    public float EfektivniPotreba(DruhPotreby druh) =>
        MaPotreby ? Potreby.Hodnota(druh) - (float)Cinnost.NahromadenaObnova : 0;

    public bool JeVPDosahu(double cilX, double cilZ, double dosah) =>
        KrokPoTerenu.Vzdalenost(Poloha.X, Poloha.Z, cilX, cilZ) <= dosah + 1e-9;
}