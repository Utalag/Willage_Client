namespace Willage.Koncepty;

/// <summary>
/// Jedna centrální tabulka barev a českých názvů pro materiály generátoru
/// (katalog materialy_v1.csv + voda 250). Vzduch (0) je průhledný a nevykresluje se.
/// Barvy jsou kurátorované: vycházejí z katalogu, ale kde by se tóny pletly
/// (nebo je v CSV neplatný zápis <c>~#</c>), je přepsaná jednoznačná přirozená barva.
/// </summary>
public static class BarvyVrstev
{
    public readonly record struct Zaznam(int Id, string Nazev, byte R, byte G, byte B, byte A, string Skupina);

    public const int Vzduch = 0;
    public const int Voda = 250;

    /// <summary>Všechny záznamy tabulky, seřazené podle id.</summary>
    public static IReadOnlyList<Zaznam> Vsechny { get; } = Sestav();

    static readonly Dictionary<int, Zaznam> _podleId = Vsechny.ToDictionary(z => z.Id);

    public static bool Ma(int id) => _podleId.ContainsKey(id);

    public static Zaznam ZaznamId(int id) =>
        _podleId.TryGetValue(id, out var z) ? z : new Zaznam(id, $"neznámý materiál {id}", Fallback(id).R, Fallback(id).G, Fallback(id).B, 255, "neznámý");

    public static string Nazev(int id) => ZaznamId(id).Nazev;

    public static (byte R, byte G, byte B, byte A) Barva(int id) =>
        _podleId.TryGetValue(id, out var z) ? (z.R, z.G, z.B, z.A) : Fallback(id);

    /// <summary>Neznámé id: stabilní, ale křiklavá barva z hashe, ať jde poznat, že chybí v tabulce.</summary>
    public static (byte R, byte G, byte B, byte A) Fallback(int id)
    {
        uint h = unchecked((uint)id * 2654435761u);
        return ((byte)(96 + (h & 127)), (byte)(40 + ((h >> 8) & 63)), (byte)(200 + ((h >> 16) & 55)), 255);
    }

    /// <summary>Neprůhledné barvy tabulky mají navzájem různá RGB (vzduch je průhledný).</summary>
    public static bool BarvyJsouJedinecne()
    {
        var vid = new HashSet<(byte, byte, byte)>();
        foreach (var z in Vsechny)
        {
            if (z.A == 0) continue;
            if (!vid.Add((z.R, z.G, z.B))) return false;
        }
        return true;
    }

    /// <summary>Id z CSV, která v tabulce chybí (voda 250 se očekává navíc).</summary>
    public static IReadOnlyList<int> ChybejiciVCsv(IEnumerable<int> idZKatalogu)
    {
        var ma = _podleId.Keys.ToHashSet();
        return idZKatalogu.Where(id => !ma.Contains(id)).OrderBy(x => x).ToList();
    }

    static List<Zaznam> Sestav()
    {
        var t = new List<Zaznam>
        {
            // běžné povrchy a rudy
            new(0, "vzduch", 0, 0, 0, 0, "air"),
            new(1, "tráva / drn", 86, 156, 64, 255, "soil"),
            new(2, "Ornice, humus", 130, 86, 52, 255, "soil"),
            new(3, "Štěrk, hlinitopísčité sedimenty", 226, 206, 150, 255, "soil"),
            new(4, "Zvětralá břidlice a jíly", 200, 124, 96, 255, "soil"),
            new(5, "Masivní jeskynní vápenec", 228, 214, 178, 255, "rock"),
            new(6, "žula", 196, 178, 188, 255, "rock"),
            new(7, "Diabaz (= čedič gen-v3)", 68, 84, 132, 255, "rock"),
            new(8, "měděná ruda", 32, 168, 148, 255, "ore"),
            new(9, "železná ruda", 200, 64, 48, 255, "ore"),
            new(10, "Věčný sníh a led", 244, 248, 255, 255, "other"),
            new(11, "mlha", 200, 214, 232, 255, "other"),
            new(12, "ložiskový jíl", 214, 104, 56, 255, "ore"),
            // hlubinné vyvřeliny a přechod
            new(20, "Peridotit / dunit", 70, 86, 42, 255, "rock"),
            new(21, "Kimberlit (komíny)", 12, 80, 72, 255, "rock"),
            new(22, "Lherzolit, olivín", 108, 132, 36, 255, "rock"),
            new(23, "Eklogit", 64, 176, 96, 255, "rock"),
            new(24, "Pyroxenit", 64, 100, 78, 255, "rock"),
            new(25, "Serpentinit (hadec)", 28, 92, 48, 255, "rock"),
            new(26, "Gabro", 40, 108, 58, 255, "rock"),
            new(27, "Norit / anortozit", 24, 76, 70, 255, "rock"),
            new(28, "Fe-Ti rudní zóna (magnetit)", 130, 40, 80, 255, "rock"),
            new(29, "Granulit", 20, 68, 88, 255, "rock"),
            new(30, "Amfibolit", 36, 128, 118, 255, "rock"),
            new(31, "Spodní přechodová břidlice / rula", 72, 96, 88, 255, "rock"),
            // ruly, žuly, svory
            new(32, "Migmatit", 104, 68, 140, 255, "rock"),
            new(33, "Ortorula", 168, 92, 148, 255, "rock"),
            new(34, "Biotitická rula", 120, 52, 108, 255, "rock"),
            new(35, "Dvojslídná rula", 188, 120, 168, 255, "rock"),
            new(36, "Granodiorit", 176, 196, 164, 255, "rock"),
            new(37, "Světlá granitoidní žula", 220, 208, 216, 255, "rock"),
            new(38, "Pegmatitové žíly", 236, 164, 196, 255, "rock"),
            new(39, "Krystalický kvarcit", 148, 164, 176, 255, "rock"),
            new(40, "Svor (granáty, slídy)", 176, 48, 64, 255, "rock"),
            new(41, "Fylit", 112, 48, 56, 255, "rock"),
            new(42, "Skarn (kontakt)", 88, 48, 128, 255, "rock"),
            new(43, "Přechodová zóna krystalinika", 216, 148, 124, 255, "rock"),
            // sedimenty, uhličitan, uhlí
            new(44, "Hlubinný vápenec / křída", 176, 156, 112, 255, "rock"),
            new(45, "Prachovec", 176, 108, 48, 255, "rock"),
            new(46, "Slepenec", 212, 140, 64, 255, "rock"),
            new(47, "Kamenná sůl (dómy)", 244, 240, 232, 255, "rock"),
            new(48, "Sádrovec, anhydrit", 232, 196, 176, 255, "rock"),
            new(49, "Dolomit", 140, 96, 40, 255, "rock"),
            new(50, "Černé uhlí (sloj)", 28, 24, 22, 255, "rock"),
            new(51, "Jílová břidlice", 132, 140, 88, 255, "rock"),
            new(52, "Křemenný pískovec", 212, 164, 36, 255, "rock"),
            new(53, "Hnědé uhlí / lignit", 96, 64, 32, 255, "rock"),
            new(54, "Spraš a zvětraliny", 200, 188, 72, 255, "soil"),
            new(55, "Písčité podloží pahorků", 168, 152, 88, 255, "soil"),
            new(56, "Vápencové výchozy", 208, 200, 168, 255, "rock"),
            new(57, "Zvětralé vyvřeliny", 108, 72, 60, 255, "rock"),
            new(58, "Lesní půdy, flyš", 92, 120, 72, 255, "rock"),
            new(59, "Pískovcové věže a stěny", 248, 224, 168, 255, "rock"),
            // výškové / horské typy a sopouch
            new(60, "Zvětralá žula vysočin", 204, 132, 148, 255, "rock"),
            new(61, "Horské hřebeny (Šumava/Krkonoše)", 76, 88, 100, 255, "rock"),
            new(62, "Krystalické břidlice svahů", 124, 108, 148, 255, "rock"),
            new(63, "Žulové masivy hřbetů", 168, 180, 204, 255, "rock"),
            new(64, "Strmé skalní stěny", 156, 76, 44, 255, "rock"),
            new(65, "Vysokohorské krystalinikum", 164, 176, 128, 255, "rock"),
            new(66, "Subalpínské pásmo (skály, sutě)", 220, 176, 200, 255, "soil"),
            new(67, "Alpínský stupeň", 88, 100, 120, 255, "rock"),
            new(68, "Vysokohorský granit", 156, 116, 64, 255, "rock"),
            new(69, "Vysokohorské kvarcity a břidlice", 128, 148, 164, 255, "rock"),
            new(70, "Extrémní hřebeny", 188, 192, 204, 255, "rock"),
            new(71, "Velehorský masiv", 188, 140, 72, 255, "rock"),
            new(72, "Skalní věže", 72, 64, 52, 255, "rock"),
            new(73, "Vrcholové pyramidy", 148, 156, 148, 255, "rock"),
            new(74, "Nejvyšší bod (skála, led)", 228, 236, 244, 255, "rock"),
            new(75, "Sopouch (vulkanický kanál)", 208, 40, 24, 255, "rock"),
            // minerály
            new(100, "diamanty", 48, 196, 176, 255, "ore"),
            new(101, "drahokamy", 72, 124, 228, 255, "ore"),
            new(102, "vzácné kovy (Li, Sn, Ta)", 148, 196, 48, 255, "ore"),
            new(103, "titanomagnetit (Fe-Ti)", 132, 36, 40, 255, "ore"),
            new(104, "černé uhlí (minerál)", 16, 16, 28, 255, "ore"),
            new(105, "hnědé uhlí (minerál)", 80, 52, 24, 255, "ore"),
            new(106, "granáty", 168, 24, 56, 255, "ore"),
            new(107, "zlato", 236, 188, 24, 255, "ore"),
            // voda (doplňuje se nad mořským dnem pod hladinou)
            new(250, "voda (moře / hladina)", 48, 116, 196, 255, "water"),
        };
        return t;
    }
}
