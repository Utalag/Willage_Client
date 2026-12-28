namespace Willage.Ecss;

/// <summary>
/// Slovník anatomie jako data modelu ECSS po migraci N1: skupiny
/// objektů těla s povolenými entitami a variantami, typy entit
/// s uzavřenými seznamy variant podle D4, funkce, typy úchopu
/// a kódy obrany. Klíče česky bez diakritiky, nová skupina, entita
/// nebo varianta se přidá úpravou dat modelu a novou verzí modelu
/// bez změny kódu adaptéru. Profil anatomie je strukturovaná data,
/// ne skóre 0 až 1000, nevstupuje do vlastností ani pokrytí.
/// </summary>
public sealed record AnatomyDefinition(
    IReadOnlyList<AnatomyObjectGroupDefinition> ObjectGroups,
    IReadOnlyList<AnatomyEntityDefinition> EntityTypes,
    IReadOnlyList<string> Functions,
    IReadOnlyList<string> GripTypes,
    IReadOnlyList<string> DefenseCodes);

/// <summary>
/// Skupina objektu těla ve slovníku, například hlava, trup nebo
/// končetina: povolené entity uvnitř a uzavřený seznam variant
/// objektu podle D4.
/// </summary>
public sealed record AnatomyObjectGroupDefinition(
    string Key,
    IReadOnlyList<string> AllowedEntities,
    IReadOnlyList<string> Variants);

/// <summary>
/// Typ entity uvnitř objektu těla ve slovníku, například oči, uši
/// nebo ústa, s uzavřeným seznamem variant podle D4. Prázdný
/// seznam znamená, že entita varianty nemá a žádná u ní neprojde.
/// </summary>
public sealed record AnatomyEntityDefinition(
    string Key,
    IReadOnlyList<string> Variants);

/// <summary>
/// Jedna entita uvnitř objektu těla, například oči v hlavě: typ,
/// počet na jeden objekt, funkce a kód obrany, s proveniencí.
/// Celkový počet v těle je počet objektů krát počet na objekt,
/// viz <see cref="EcssAnatomy.TotalEntityCount"/>. Varianta se
/// validuje proti uzavřenému seznamu variant entity podle D4.
/// Schopnosti a parametry jsou volitelná pole pro další kroky,
/// v N1 se hodnoty nezadávají a validace hlídá jen tvar klíčů.
/// </summary>
public sealed record AnatomyEntity(
    string Type,
    int CountPerObject,
    IReadOnlyList<string> Functions,
    string DefenseCode,
    EvidenceStatus EvidenceStatus,
    string Source,
    string? Variant = null,
    IReadOnlyList<string>? Abilities = null,
    IReadOnlyDictionary<string, double>? Parameters = null);

/// <summary>
/// Jeden objekt těla profilu, například hlava, trup nebo končetina
/// ve variantě ruka: skupina, varianta, počet instancí v celém
/// těle, funkce, vitalita, kód obrany a entity uvnitř,
/// s proveniencí. Vitalita je příznak objektu, ne funkce. Ztráta
/// objektu odebere i jeho entity. Volitelná postavení strana,
/// pár, pořadí a stabilní natočení vůči trupu se v N1 nezadávají.
/// </summary>
public sealed record AnatomyObject(
    string Group,
    string Variant,
    int Count,
    IReadOnlyList<string> Functions,
    bool IsVital,
    string DefenseCode,
    IReadOnlyList<AnatomyEntity> Entities,
    EvidenceStatus EvidenceStatus,
    string Source,
    string? Side = null,
    int? PairIndex = null,
    int? Order = null,
    double? OrientationDeg = null);

/// <summary>
/// Anatomický profil entity katalogu po migraci N1: typ úchopu,
/// deklarovaný počet částí schopných úchopu a vnořené objekty
/// těla s entitami uvnitř, s proveniencí. Profil bez trupu je
/// chyba validace podle D7, výjimkou je jen organismus bez trupu
/// označený příznakem <see cref="NoTrunk"/>. Volné části nejsou
/// uložené, odvozují se v jádru, viz
/// <see cref="EcssAnatomy.FreePartCount"/>.
/// </summary>
public sealed record AnatomyProfile(
    string GripType,
    int GripCapablePartCount,
    IReadOnlyList<AnatomyObject> Objects,
    EvidenceStatus EvidenceStatus,
    string Source,
    bool NoTrunk = false);

/// <summary>
/// Odvozené hodnoty profilu anatomie. Jediné místo vzorce volných
/// částí je jádro ECSS, adaptér a přehled ho jen přebírají.
/// Nositel funkce je objekt nebo entita s danou funkcí; počet
/// nositelů entity je celkový počet přes objekty, takže úchop
/// vlka přes ústa uvnitř hlavy se počítá stejně jako úchop
/// člověka přes končetinu ve variantě ruka.
/// </summary>
public static class EcssAnatomy
{
    /// <summary>Klíč funkce úchopu v datech modelu.</summary>
    public const string GripFunction = "uchop";

    /// <summary>Klíč funkce pohybu v datech modelu.</summary>
    public const string MovementFunction = "pohyb";

    /// <summary>Klíč typu úchopu entity bez úchopu v datech modelu.</summary>
    public const string NoGripType = "zadny";

    /// <summary>Klíč skupiny trupu v datech modelu.</summary>
    public const string TrunkGroup = "trup";

    /// <summary>
    /// Součet nositelů funkce úchopu přes objekty i entity.
    /// Deklarovaný počet smí být nejvýš tento součet (R2-27).
    /// </summary>
    public static int GripPartCount(AnatomyProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return CarrierCount(profile, GripFunction, excludeMovement: false);
    }

    /// <summary>
    /// Volné části podle R2-17 a R2-27: minimum z deklarovaného
    /// počtu a součtu nositelů úchopu bez funkce pohybu na témže
    /// nositeli. Nikdy nepřesáhnou deklarovaný počet.
    /// </summary>
    public static int FreePartCount(AnatomyProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        int gripWithoutMovement = CarrierCount(profile, GripFunction, excludeMovement: true);
        return Math.Max(0, Math.Min(profile.GripCapablePartCount, gripWithoutMovement));
    }

    /// <summary>
    /// Celkový počet entity daného typu v těle, s nasycením na
    /// int.MaxValue. Hydra se třemi hlavami a očima 2 na hlavu
    /// má 6 očí dopočtem.
    /// </summary>
    public static int TotalEntityCount(AnatomyProfile profile, string entityType)
    {
        ArgumentNullException.ThrowIfNull(profile);
        long total = 0;
        foreach (var obj in profile.Objects)
            foreach (var entity in obj.Entities)
                if (string.Equals(entity.Type, entityType, StringComparison.Ordinal))
                    total += (long)obj.Count * entity.CountPerObject;
        return Saturate(total);
    }

    /// <summary>Celkový počet objektů dané skupiny v těle, s nasycením.</summary>
    public static int ObjectCount(AnatomyProfile profile, string group)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return Saturate(profile.Objects
            .Where(o => string.Equals(o.Group, group, StringComparison.Ordinal))
            .Sum(o => (long)o.Count));
    }

    /// <summary>Celkový počet vitálních objektů v těle, s nasycením.</summary>
    public static int VitalObjectCount(AnatomyProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return Saturate(profile.Objects.Where(o => o.IsVital).Sum(o => (long)o.Count));
    }

    static int CarrierCount(AnatomyProfile profile, string function, bool excludeMovement)
    {
        long total = 0;
        foreach (var obj in profile.Objects)
        {
            if (Carries(obj.Functions, function, excludeMovement))
                total += obj.Count;
            foreach (var entity in obj.Entities)
                if (Carries(entity.Functions, function, excludeMovement))
                    total += (long)obj.Count * entity.CountPerObject;
        }
        return Saturate(total);
    }

    static bool Carries(IReadOnlyList<string> functions, string function, bool excludeMovement) =>
        functions.Contains(function, StringComparer.Ordinal) &&
        (!excludeMovement || !functions.Contains(MovementFunction, StringComparer.Ordinal));

    // Součty a součiny se sytí na int.MaxValue: extrémní počty
    // nesmí přetečením obejít pravidlo nejvýš podle R2-27 ani dát
    // záporné volné části.
    static int Saturate(long value) =>
        value > int.MaxValue ? int.MaxValue : value < 0 ? 0 : (int)value;

    /// <summary>
    /// Tvar klíče anatomie podle R2-23, shodný s pravidlem
    /// ModuleGraph.IsValidId v Organismu: malá písmena a až z,
    /// číslice a podtržítko, začíná písmenem.
    /// </summary>
    public static bool IsValidKey(string? key) =>
        !string.IsNullOrEmpty(key) &&
        key[0] is >= 'a' and <= 'z' &&
        key.All(c => c is >= 'a' and <= 'z' or >= '0' and <= '9' or '_');
}
