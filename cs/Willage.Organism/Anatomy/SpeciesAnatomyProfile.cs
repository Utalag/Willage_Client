namespace Willage.Organism.Anatomy;

/// <summary>
/// Jeden řádek plochého herního exportu anatomie druhu po migraci
/// N1 (rozhodnutí D1). Řádek objektu těla má prázdnou entitu, index
/// rodiče -1 a počet instancí objektu. Řádek entity nese skupinu
/// a variantu nadřazeného objektu, vlastní variantu entity, index
/// nadřazeného řádku a počet entity na jeden objekt; celkový počet
/// entity je dopočet, ne uložená hodnota. Struktura vnořené
/// anatomie katalogu jde z řádků zpětně složit. Klíče jsou
/// řetězce z dat bez diakritiky, věcnou platnost hlídá validace
/// ECSS, konstruktor kontroluje jen tvar klíčů a vazby řádků.
/// </summary>
public sealed class SpeciesAnatomyRow
{
    /// <summary>Klíč skupiny objektu, například hlava, trup, koncetina.</summary>
    public string Group { get; }
    /// <summary>Klíč varianty objektu, například standardni, ruka, noha.</summary>
    public string Variant { get; }
    /// <summary>Klíč entity uvnitř objektu, například oci, usta, parohy; u řádku objektu null.</summary>
    public string? Entity { get; }
    /// <summary>Klíč varianty entity, například predni u očí; bez varianty null.</summary>
    public string? EntityVariant { get; }
    /// <summary>Index nadřazeného řádku objektu; u řádku objektu -1.</summary>
    public int ParentRowIndex { get; }
    /// <summary>Počet instancí objektu; u řádku entity 0.</summary>
    public int Count { get; }
    /// <summary>Počet entity na jeden objekt; u řádku objektu 0.</summary>
    public int CountPerObject { get; }
    /// <summary>Klíče funkcí, například pohyb, uchop, utok, smysl, obrana.</summary>
    public IReadOnlyList<string> Functions { get; }
    /// <summary>Je objekt vitální; entita vitální není.</summary>
    public bool IsVital { get; }
    /// <summary>Klíč kódu obrany, například kuze, srst, krunyr, zadna.</summary>
    public string DefenseCode { get; }

    /// <summary>Vytvoří a syntakticky ověří řádek anatomie.</summary>
    public SpeciesAnatomyRow(
        string group, string variant, string? entity, string? entityVariant,
        int parentRowIndex, int count, int countPerObject,
        IEnumerable<string> functions, bool isVital, string defenseCode)
    {
        ArgumentNullException.ThrowIfNull(functions);
        Group = ValidateKey(group, nameof(group));
        Variant = ValidateKey(variant, nameof(variant));
        Entity = entity is null ? null : ValidateKey(entity, nameof(entity));
        EntityVariant = entityVariant is null ? null : ValidateKey(entityVariant, nameof(entityVariant));
        if (Entity is null)
        {
            if (parentRowIndex != -1 || count <= 0 || countPerObject != 0 || EntityVariant is not null)
                throw new ArgumentException(
                    "Řádek objektu anatomie musí mít index rodiče -1, kladný počet instancí, nulový počet na objekt a žádnou variantu entity.",
                    nameof(parentRowIndex));
        }
        else if (parentRowIndex < 0 || count != 0 || countPerObject <= 0 || isVital)
        {
            throw new ArgumentException(
                "Řádek entity anatomie musí mít index nadřazeného řádku, nulový počet instancí, kladný počet na objekt a nesmí být vitální.",
                nameof(parentRowIndex));
        }
        ParentRowIndex = parentRowIndex;
        Count = count;
        CountPerObject = countPerObject;
        var functionArray = functions.ToArray();
        foreach (var function in functionArray)
            ValidateKey(function, nameof(functions));
        if (functionArray.Distinct(StringComparer.Ordinal).Count() != functionArray.Length)
            throw new ArgumentException("Funkce řádku anatomie se nesmí opakovat.", nameof(functions));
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
/// rozhodnutí R2-14; ploché řádky s vazbou na nadřazený objekt
/// po migraci N1, rozhodnutí D1). Nese typ úchopu, deklarovaný
/// počet částí schopných úchopu, příznak organismu bez trupu
/// a řádky anatomie. Volné části v profilu nejsou uložená hodnota
/// ani výpočet, odvození přijde až s prvním modulem, který je
/// čte. Žádný modul profil zatím nečte.
/// </summary>
public sealed class SpeciesAnatomyProfile
{
    /// <summary>Klíč typu úchopu, například plny, castecny, zadny.</summary>
    public string GripType { get; }
    /// <summary>Deklarovaný počet částí schopných úchopu, nezáporný.</summary>
    public int GripCapablePartCount { get; }
    /// <summary>Je druh výslovně organismus bez trupu.</summary>
    public bool NoTrunk { get; }
    /// <summary>Řádky anatomie v pořadí objektů a jejich entit.</summary>
    public IReadOnlyList<SpeciesAnatomyRow> Rows { get; }

    /// <summary>Vytvoří a syntakticky ověří profil anatomie včetně vazeb řádků.</summary>
    public SpeciesAnatomyProfile(
        string gripType, int gripCapablePartCount, IEnumerable<SpeciesAnatomyRow> rows,
        bool noTrunk = false)
    {
        ArgumentNullException.ThrowIfNull(rows);
        GripType = SpeciesAnatomyRow.ValidateKey(gripType, nameof(gripType));
        if (gripCapablePartCount < 0)
            throw new ArgumentOutOfRangeException(nameof(gripCapablePartCount),
                gripCapablePartCount, "Počet částí schopných úchopu nesmí být záporný.");
        GripCapablePartCount = gripCapablePartCount;
        NoTrunk = noTrunk;
        var rowArray = rows.ToArray();
        for (int i = 0; i < rowArray.Length; i++)
        {
            var row = rowArray[i] ??
                throw new ArgumentException("Profil anatomie nesmí obsahovat prázdný řádek.", nameof(rows));
            if (row.Entity is null) continue;
            if (row.ParentRowIndex >= i)
                throw new ArgumentException(
                    "Index nadřazeného řádku entity musí ukazovat na dřívější řádek objektu.", nameof(rows));
            var parent = rowArray[row.ParentRowIndex];
            if (parent.Entity is not null || parent.Group != row.Group || parent.Variant != row.Variant)
                throw new ArgumentException(
                    "Řádek entity musí patřit k řádku objektu téže skupiny a varianty.", nameof(rows));
        }
        Rows = Array.AsReadOnly(rowArray);
    }
}
