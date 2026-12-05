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

    public static KatalogProfilu ZeJson(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var profily = new List<ProfilDruhu>();
        if (root.ValueKind == JsonValueKind.Array)
        {
            foreach (var el in root.EnumerateArray())
                profily.Add(NacitaniProfilu.CtiProfil(el));
        }
        else if (root.ValueKind == JsonValueKind.Object)
            profily.Add(NacitaniProfilu.CtiProfil(root));
        else
            throw new InvalidDataException("JSON profilu musí být objekt nebo pole objektů");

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
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(soubor));
            var root = doc.RootElement;
            if (root.ValueKind == JsonValueKind.Array)
            {
                foreach (var el in root.EnumerateArray())
                    profily.Add(NacitaniProfilu.CtiProfil(el));
            }
            else
                profily.Add(NacitaniProfilu.CtiProfil(root));
        }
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