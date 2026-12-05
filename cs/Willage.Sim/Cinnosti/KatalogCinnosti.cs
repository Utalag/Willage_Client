using Willage.Sim.Profily;

namespace Willage.Sim.Cinnosti;

/// <summary>Pevný katalog činností a kontrola profilů.</summary>
public sealed class KatalogCinnosti
{
    readonly List<ICinnost> _vse = new();
    readonly Dictionary<string, byte> _index = new(StringComparer.Ordinal);
    bool _uzavreny;

    public int Pocet => _vse.Count;

    public ICinnost VezmiIndex(byte index) => _vse[index];

    public static KatalogCinnosti Vychozi()
    {
        var k = new KatalogCinnosti();
        k.Pridej(PitCinnost.Instance);
        k.Pridej(JistCinnost.Instance);
        k.Pridej(SpatCinnost.Instance);
        k.Pridej(ProchazetCinnost.Instance);
        k.Pridej(ZastupnaPraceCinnost.Instance);
        k.Pridej(UtikatCinnost.Instance);
        k.Pridej(LovitCinnost.Instance);
        k._uzavreny = true;
        return k;
    }

    public ICinnost? Najdi(string id) =>
        _index.TryGetValue(id, out byte i) ? _vse[i] : null;

    public bool ZkusIndex(string id, out byte index) => _index.TryGetValue(id, out index);

    public void Pridej(ICinnost cinnost)
    {
        ArgumentNullException.ThrowIfNull(cinnost);
        if (_uzavreny) throw new InvalidOperationException("Výchozí katalog je uzavřený.");
        if (_index.ContainsKey(cinnost.Id))
            throw new ArgumentException($"Duplicitní činnost „{cinnost.Id}“", nameof(cinnost));
        if (_vse.Count >= byte.MaxValue) throw new InvalidOperationException("Příliš mnoho činností v katalogu.");
        _index[cinnost.Id] = (byte)_vse.Count;
        _vse.Add(cinnost);
    }

    /// <summary>Každá pojmenovaná činnost musí existovat a mít platné provedení.</summary>
    public void Over(KatalogProfilu profily)
    {
        var chyby = new List<string>();
        foreach (var druh in profily.VsechnyDruhy())
            OverProfil(profily.Vezmi(druh), chyby);
        if (chyby.Count > 0)
            throw new InvalidDataException(string.Join(Environment.NewLine, chyby));
    }

    void OverProfil(ProfilDruhu profil, List<string> chyby)
    {
        var pravidla = SlovnikProvedeni(profil);
        void Kontrola(string cinnost)
        {
            if (string.IsNullOrEmpty(cinnost)) return;
            if (Najdi(cinnost) is not { } ic)
            {
                chyby.Add($"{profil.Druh}: činnost „{cinnost}“ není v katalogu");
                return;
            }
            pravidla.TryGetValue(cinnost, out var pr);
            var chyba = ic.ChybiVProvedeni(pr, profil);
            if (chyba is not null)
                chyby.Add($"{profil.Druh}: {cinnost}: {chyba}");
        }

        Kontrola(profil.ReakceOhrozeni);
        for (int i = 0; i < profil.Cinnosti.Count; i++) Kontrola(profil.Cinnosti[i].Cinnost);
        for (int i = 0; i < profil.Zajmy.Count; i++) Kontrola(profil.Zajmy[i].Cinnost);
    }

    static Dictionary<string, PravidloProvedeni> SlovnikProvedeni(ProfilDruhu profil)
    {
        var d = new Dictionary<string, PravidloProvedeni>(profil.Provedeni.Count, StringComparer.Ordinal);
        foreach (var pr in profil.Provedeni)
            d[pr.Cinnost] = pr;
        return d;
    }
}