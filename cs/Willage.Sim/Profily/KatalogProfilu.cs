using System.Text.Json;

namespace Willage.Sim.Profily;

/// <summary>Slovník druh → profil; bez statického stavu kromě prázdné instance.</summary>
public sealed class KatalogProfilu
{
    public static readonly KatalogProfilu Prazdny = new(new Dictionary<string, ProfilDruhu>(0, StringComparer.OrdinalIgnoreCase));

    readonly Dictionary<string, ProfilDruhu> _profily;

    KatalogProfilu(Dictionary<string, ProfilDruhu> profily) => _profily = profily;

    public int Pocet => _profily.Count;

    public ProfilDruhu? Najdi(string druh) => _profily.GetValueOrDefault(druh);

    public ProfilDruhu Vezmi(string druh) =>
        _profily.TryGetValue(druh, out var p) ? p : throw new KeyNotFoundException(druh);

    /// <summary>Všechny druhy v katalogu (deterministické pořadí podle porovnávače řetězců).</summary>
    public IReadOnlyList<string> VsechnyDruhy()
    {
        var klice = _profily.Keys.ToList();
        klice.Sort(StringComparer.Ordinal);
        return klice;
    }

    /// <summary>Kopie katalogu s dalším profilem (pro testy).</summary>
    public KatalogProfilu Plus(ProfilDruhu profil)
    {
        ArgumentNullException.ThrowIfNull(profil);
        var list = new List<ProfilDruhu>(VsechnyDruhy().Count + 1);
        foreach (var d in VsechnyDruhy()) list.Add(Vezmi(d));
        list.Add(profil);
        return ZProfilu(list);
    }

    public static KatalogProfilu ZeJson(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        var profily = new List<ProfilDruhu>();
        NacitaniProfilu.CtiDokument(json, profily, null);
        return ZProfilu(profily);
    }

    public static KatalogProfilu ZeSlozky(string cesta)
    {
        ArgumentNullException.ThrowIfNull(cesta);
        if (!Directory.Exists(cesta)) throw new DirectoryNotFoundException(cesta);
        var soubory = Directory.GetFiles(cesta, "*.json", SearchOption.TopDirectoryOnly);
        Array.Sort(soubory, StringComparer.Ordinal);
        return ZProfiluZeSouboru(soubory);
    }

    static KatalogProfilu ZProfiluZeSouboru(string[] soubory)
    {
        var profily = new List<ProfilDruhu>(soubory.Length);
        foreach (var soubor in soubory)
            NacitaniProfilu.CtiDokument(File.ReadAllText(soubor), profily, Path.GetFileName(soubor));
        return ZProfilu(profily);
    }

    internal static KatalogProfilu ZProfilu(IEnumerable<ProfilDruhu> profily)
    {
        var slovnik = new Dictionary<string, ProfilDruhu>(StringComparer.OrdinalIgnoreCase);
        foreach (var p in profily)
        {
            if (slovnik.ContainsKey(p.Druh))
                throw new InvalidDataException($"{p.Druh}: duplicitní druh v katalogu");
            slovnik[p.Druh] = p;
        }
        return new KatalogProfilu(slovnik);
    }
}