using Willage.Organism.Attributes;

namespace Willage.Organism.Needs;

/// <summary>Veřejné rozhraní modulu <c>potreby</c> (M03): hlad, žízeň, únava, Safety a operace.</summary>
public interface IPotreby : IOrganismModule
{
    /// <summary>Definice potřeb druhu.</summary>
    SpeciesNeeds Species { get; }
    /// <summary>Atributy téhož jedince (pro vytrvalost a bonus obratnosti).</summary>
    IAttributes Attributes { get; }
    /// <summary>Hlad 0–100.</summary>
    double Hunger { get; }
    /// <summary>Žízeň 0–100.</summary>
    double Thirst { get; }
    /// <summary>Body únavy (≥ 0).</summary>
    double FatiguePoints { get; }
    /// <summary>Safety 0–100.</summary>
    double Safety { get; }
    /// <summary>Sociální kontakt 0–100; bez slotu výjimka.</summary>
    double SocialContact { get; }
    /// <summary>Úroveň aktivity A (0–1).</summary>
    double ActivityLevel { get; }
    /// <summary>Poslední tik přepočtu.</summary>
    long LastUpdateTick { get; }
    /// <summary>Štítek hladu.</summary>
    HungerLevel HungerLevel { get; }
    /// <summary>Štítek žízně.</summary>
    ThirstLevel ThirstLevel { get; }
    /// <summary>Stupeň únavy.</summary>
    FatigueStage FatigueStage { get; }
    /// <summary>Právě probíhá sprint (zásobník se čerpá).</summary>
    bool IsSprinting { get; }
    /// <summary>Zbývající sekundy sprintu v zásobníku.</summary>
    double SprintStamina { get; }
    /// <summary>Maximální zásobník sprintu (sekundy).</summary>
    double SprintStaminaMax { get; }
    /// <summary>Naléhavost potřeby 0–1.</summary>
    double GetUrgency(NeedId need);
    /// <summary>Je potřeba v profilu druhu aktivní? Rozliší chybějící potřebu od nulové naléhavosti (M06, řez 2).</summary>
    bool HasNeed(NeedId need);
    /// <summary>Důležitost potřeby z profilu druhu; 0, když potřeba v profilu není nebo není aktivní. Read-only, bez alokací.</summary>
    double GetImportance(NeedId need);
    /// <summary>Postih k bonusu atributu z únavy (kladné číslo).</summary>
    int GetFatiguePenalty(AttributeId id);
    /// <summary>Nejrychlejší dovolený pohyb.</summary>
    AllowedMovement FastestAllowedMovement { get; }
    /// <summary>Dopočte stav do tiků.</summary>
    void Update(long tick);
    /// <summary>Nahlásí činnost a noc.</summary>
    void ReportActivity(long tick, ActivityKind kind, double activityLevel, bool isNight = false);
    /// <summary>Sníží hlad, žízeň, safety nebo social_contact.</summary>
    void SatisfyNeed(long tick, NeedId need, double points);
    /// <summary>Přidá body únavy.</summary>
    void AddFatigue(long tick, double points);
    /// <summary>Zvýší Safety.</summary>
    void RaiseSafety(long tick, double points);
    /// <summary>Odpočinek bez spánku (hodiny herního času).</summary>
    void Rest(long tick, double hoursRested);
    /// <summary>Spánek (hodiny herního času).</summary>
    void Sleep(long tick, double hoursSlept);
    /// <summary>Začne sprint; vrátí false, pokud nelze.</summary>
    bool BeginSprint(long tick);
    /// <summary>Ukončí sprint.</summary>
    void EndSprint(long tick);
}
