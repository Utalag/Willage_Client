namespace Willage.Organism.Anatomy;

/// <summary>
/// Jedna část těla v profilu anatomie druhu (řez 2B, F2.7). Typ,
/// funkce a kód obrany jsou řetězcové klíče z dat bez diakritiky,
/// nový typ části proto nemění API. Věcnou platnost klíčů hlídá
/// validace ECSS, konstruktor kontroluje jen tvar klíče.
/// </summary>
public sealed class SpeciesAnatomyPart
{
    /// <summary>Klíč typu části, například hlava, ruka, kridlo.</summary>
    public string Type { get; }
    /// <summary>Počet částí tohoto typu, nezáporný.</summary>
    public int Count { get; }
    /// <summary>Klíče funkcí části, například pohyb, uchop, utok, smysl, obrana.</summary>
    public IReadOnlyList<string> Functions { get; }
    /// <summary>Je část vitální.</summary>
    public bool IsVital { get; }
    /// <summary>Klíč kódu obrany, například kuze, srst, krunyr, zadna.</summary>
    public string DefenseCode { get; }

    /// <summary>Vytvoří a syntakticky ověří část těla.</summary>
    public SpeciesAnatomyPart(
        string type, int count, IEnumerable<string> functions, bool isVital, string defenseCode)
    {
        ArgumentNullException.ThrowIfNull(functions);
        Type = ValidateKey(type, nameof(type));
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count), count,
                "Počet částí těla nesmí být záporný.");
        Count = count;
        var functionArray = functions.ToArray();
        foreach (var function in functionArray)
            ValidateKey(function, nameof(functions));
        if (functionArray.Distinct(StringComparer.Ordinal).Count() != functionArray.Length)
            throw new ArgumentException("Funkce části těla se nesmí opakovat.", nameof(functions));
        Functions = Array.AsReadOnly(functionArray);
        IsVital = isVital;
        DefenseCode = ValidateKey(defenseCode, nameof(defenseCode));
    }

    internal static string ValidateKey(string key, string paramName)
    {
        if (!ModuleGraph.IsValidId(key))
            throw new ArgumentException(
                $"Neplatný klíč „{key}“ (povoleno: malá písmena a–z, číslice a „_“, začíná písmenem).",
                paramName);
        return key;
    }
}

/// <summary>
/// Volitelný strukturální profil anatomie druhu (řez 2B, F2.7,
/// rozhodnutí R2-14). Nese typ úchopu, deklarovaný počet částí
/// schopných úchopu a části těla. Volné části v profilu nejsou
/// uložená hodnota ani výpočet, odvození přijde až s prvním
/// modulem, který je čte. Žádný modul profil zatím nečte.
/// </summary>
public sealed class SpeciesAnatomyProfile
{
    /// <summary>Klíč typu úchopu, například plny, castecny, zadny.</summary>
    public string GripType { get; }
    /// <summary>Deklarovaný počet částí schopných úchopu, nezáporný.</summary>
    public int GripCapablePartCount { get; }
    /// <summary>Části těla profilu v pořadí zadání.</summary>
    public IReadOnlyList<SpeciesAnatomyPart> Parts { get; }

    /// <summary>Vytvoří a syntakticky ověří profil anatomie.</summary>
    public SpeciesAnatomyProfile(
        string gripType, int gripCapablePartCount, IEnumerable<SpeciesAnatomyPart> parts)
    {
        ArgumentNullException.ThrowIfNull(parts);
        GripType = SpeciesAnatomyPart.ValidateKey(gripType, nameof(gripType));
        if (gripCapablePartCount < 0)
            throw new ArgumentOutOfRangeException(nameof(gripCapablePartCount),
                gripCapablePartCount, "Počet částí schopných úchopu nesmí být záporný.");
        GripCapablePartCount = gripCapablePartCount;
        var partArray = parts.ToArray();
        if (partArray.Any(part => part is null))
            throw new ArgumentException("Profil anatomie nesmí obsahovat prázdnou část.", nameof(parts));
        Parts = Array.AsReadOnly(partArray);
    }
}
