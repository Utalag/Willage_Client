using Willage.Organism.Needs;

namespace Willage.Organism.Schedule;

/// <summary>
/// Veřejné rozhraní modulu <c>rozvrh</c> (M07): denní rytmus, okna aktivity a pravidla spánku.
/// Potřeby jsou volitelná závislost (bez nich se pravidlo „dvakrát denně“ řídí jen počtem spánků).
/// </summary>
public interface IRozvrh : IOrganismModule
{
    /// <summary>Definice rozvrhu druhu.</summary>
    SpeciesSchedule Species { get; }
    /// <summary>Potřeby téhož jedince, pokud je v sadě; bez nich modul nezná stupeň únavy.</summary>
    IPotreby? Needs { get; }
    /// <summary>Aktuální herní hodina 0–24.</summary>
    double CurrentHour { get; }
    /// <summary>Aktuální část dne.</summary>
    DayPart DayPart { get; }
    /// <summary>Je jedinec vzhůru (podle oken bdělosti druhu)?</summary>
    bool IsAwake { get; }
    /// <summary>Je noc (pro hlášení modulu potřeb)?</summary>
    bool IsNight { get; }
    /// <summary>Úroveň bdělosti 0–1 v aktuální hodinu.</summary>
    double ActivityLevel { get; }
    /// <summary>Poslední tik aktualizace.</summary>
    long LastUpdateTick { get; }
    /// <summary>Kolik spánků měl jedinec v aktuální herní den.</summary>
    int SleepsToday { get; }
    /// <summary>Herní hodina (absolutní) posledního spánku; null, pokud ještě nespal.</summary>
    double? LastSleepGameHour { get; }
    /// <summary>Je jedinec vzhůru v danou herní hodinu?</summary>
    /// <param name="hour">Herní hodina 0–24.</param>
    bool IsAwakeAt(double hour);
    /// <summary>Herní hodiny od posledního spánku (od založení modulu, pokud ještě nespal).</summary>
    double HoursSinceLastSleep { get; }
    /// <summary>Aktualizuje čas dne; herní hodina nesmí běžet zpět.</summary>
    /// <param name="tick">Aktuální tik.</param>
    /// <param name="gameHour">Absolutní herní hodina (může přesáhnout 24).</param>
    void Update(long tick, double gameHour);
    /// <summary>Smí jedinec teď spát? (pravidlo: jednou denně, je-li aspoň unavená, dvakrát)</summary>
    /// <param name="tick">Aktuální tik.</param>
    bool CanSleep(long tick);
    /// <summary>Zaznamená spánek.</summary>
    /// <param name="tick">Aktuální tik.</param>
    /// <param name="hours">Délka spánku v herních hodinách (kladná).</param>
    void RegisterSleep(long tick, double hours);
    /// <summary>Druh činnosti pro „nicnedělání“: po 24 h bez spánku se počítá jako procházka.</summary>
    /// <param name="tick">Aktuální tik.</param>
    ActivityKind GetIdleActivityKind(long tick);
}
