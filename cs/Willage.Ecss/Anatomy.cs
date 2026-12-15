namespace Willage.Ecss;

/// <summary>
/// Slovník anatomie jako data modelu ECSS podle R2-15, R2-16, R2-23
/// a R2-24: typy částí těla, funkce částí, typy úchopu a kódy obrany.
/// Vše jsou řetězcové klíče bez diakritiky, nový typ části se přidá
/// úpravou dat modelu a novou verzí modelu bez změny kódu adaptéru.
/// Anatomický profil je strukturovaná data entity, ne skóre 0 až 1000,
/// nevstupuje do vlastností ani do pokrytí.
/// </summary>
public sealed record AnatomyDefinition(
    IReadOnlyList<string> PartTypes,
    IReadOnlyList<string> Functions,
    IReadOnlyList<string> GripTypes,
    IReadOnlyList<string> DefenseCodes);

/// <summary>
/// Jedna část těla anatomického profilu entity: typ, počet, funkce,
/// příznak vitality a kód obrany, s vlastní proveniencí. Vitalita je
/// samostatný příznak části, ne funkce (R2-24).
/// </summary>
public sealed record AnatomyPart(
    string Type,
    int Count,
    IReadOnlyList<string> Functions,
    bool IsVital,
    string DefenseCode,
    EvidenceStatus EvidenceStatus,
    string Source);

/// <summary>
/// Anatomický profil entity katalogu: typ úchopu, počet částí
/// schopných úchopu zadaný v datech (R2-25) a seznam částí těla,
/// s proveniencí. Volné části v profilu nejsou uložené, odvozují se
/// v jádru ECSS podle R2-17 a R2-27, viz
/// <see cref="EcssAnatomy.FreePartCount"/>.
/// </summary>
public sealed record AnatomyProfile(
    string GripType,
    int GripCapablePartCount,
    IReadOnlyList<AnatomyPart> Parts,
    EvidenceStatus EvidenceStatus,
    string Source);

/// <summary>
/// Odvozené hodnoty anatomického profilu. Jediné místo vzorce volných
/// částí je jádro ECSS, adaptér a přehled ho jen přebírají a Organismus
/// volné části v řezu 2 neukládá ani nepočítá (R2-17).
/// </summary>
public static class EcssAnatomy
{
    /// <summary>Klíč funkce úchopu v datech modelu.</summary>
    public const string GripFunction = "uchop";

    /// <summary>Klíč funkce pohybu v datech modelu.</summary>
    public const string MovementFunction = "pohyb";

    /// <summary>Klíč typu úchopu entity bez úchopu v datech modelu.</summary>
    public const string NoGripType = "zadny";

    /// <summary>
    /// Součet počtů částí s funkcí úchopu. Deklarovaný počet částí
    /// schopných úchopu smí být nejvýš tento součet (R2-27).
    /// </summary>
    public static int GripPartCount(AnatomyProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return SaturatingSum(profile.Parts
            .Where(p => p.Functions.Contains(GripFunction, StringComparer.Ordinal)));
    }

    /// <summary>
    /// Volné části odvozené z profilu podle R2-17 a R2-27: minimum
    /// z deklarovaného počtu částí schopných úchopu a součtu částí
    /// s funkcí úchopu bez funkce pohybu. Nikdy nepřesáhnou
    /// deklarovaný počet.
    /// </summary>
    public static int FreePartCount(AnatomyProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        int gripWithoutMovement = SaturatingSum(profile.Parts
            .Where(p => p.Functions.Contains(GripFunction, StringComparer.Ordinal) &&
                        !p.Functions.Contains(MovementFunction, StringComparer.Ordinal)));
        return Math.Max(0, Math.Min(profile.GripCapablePartCount, gripWithoutMovement));
    }

    // Součet počtů částí se sytí na int.MaxValue: extrémní počty
    // z dat nesmí přetečením obejít pravidlo nejvýš podle R2-27
    // ani dát záporné volné části.
    static int SaturatingSum(IEnumerable<AnatomyPart> parts)
    {
        long sum = parts.Sum(p => (long)p.Count);
        return sum > int.MaxValue ? int.MaxValue : sum < 0 ? 0 : (int)sum;
    }

    /// <summary>
    /// Tvar klíče anatomie podle R2-23, shodný s pravidlem
    /// ModuleGraph.IsValidId v Organismu: malá písmena a až z, číslice
    /// a podtržítko, začíná písmenem. ECSS Organismus nezná, pravidlo
    /// je proto zapsané i tady a hlídá ho test na datech modelu.
    /// </summary>
    public static bool IsValidKey(string? key) =>
        !string.IsNullOrEmpty(key) &&
        key[0] is >= 'a' and <= 'z' &&
        key.All(c => c is >= 'a' and <= 'z' or >= '0' and <= '9' or '_');
}
