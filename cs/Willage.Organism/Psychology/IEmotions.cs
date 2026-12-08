namespace Willage.Organism.Psychology;

/// <summary>
/// Veřejné rozhraní modulu <c>emoce_nalada</c> (M10): emoce (události), nálada (faktory → cílová nálada → stav)
/// a stres. Emoce, náladu a stres vlastní jen tento modul (Jan, t1319u); potřeba <c>Bezpeci</c> z emoce jen roste v M03.
/// </summary>
public interface IEmotions : IOrganismModule
{
    /// <summary>Definice emocí a nálady druhu.</summary>
    SpeciesEmotions Species { get; }
    /// <summary>Aktuální emoce jedince (od nejstarší).</summary>
    IReadOnlyList<EmotionalState> Emotions { get; }
    /// <summary>Aktuální faktory nálady jedince.</summary>
    IReadOnlyList<MoodFactorInstance> MoodFactors { get; }
    /// <summary>Štěstí −100…+100 (aktuální stav nálady, blíží se k cílové náladě).</summary>
    double Happiness { get; }
    /// <summary>Stres 0–100 (u zvěře i strach).</summary>
    double Stress { get; }
    /// <summary>Dopočítaný štítek nálady.</summary>
    MoodType MoodType { get; }
    /// <summary>Poslední tik přepočtu.</summary>
    long LastUpdateTick { get; }

    /// <summary>Zaznamená emoci z události; stejná emoce vůči stejnému původci se sčítá a prodlužuje.</summary>
    /// <param name="tick">Tik události.</param>
    /// <param name="category">Kategorie emoce (musí ji simulovat druh).</param>
    /// <param name="intensity">Síla 0–100.</param>
    /// <param name="durationGameHours">Doba trvání v herních hodinách (&gt; 0).</param>
    /// <param name="trigger">Spouštěč (událost) ve formátu snake_case.</param>
    /// <param name="sourceEntityId">Id původce; null = bez původce.</param>
    /// <param name="emotionId">Id emoce z <see cref="EmotionCatalog"/>; null = jen kategorie.</param>
    EmotionalState AddEmotion(long tick, EmotionCategory category, double intensity, double durationGameHours, string trigger, string? sourceEntityId = null, string? emotionId = null);

    /// <summary>Nastaví vliv faktoru nálady (objektivní podmínku); váhu a citlivost dodá profil druhu.</summary>
    /// <param name="tick">Tik změny.</param>
    /// <param name="factorId">Id faktoru, který má druh v profilu.</param>
    /// <param name="value">Vliv −100…+100.</param>
    void SetMoodFactor(long tick, string factorId, double value);

    /// <summary>Odstraní faktor nálady (podmínka přestala platit).</summary>
    /// <param name="tick">Tik změny.</param>
    /// <param name="factorId">Id faktoru.</param>
    /// <returns><see langword="true"/>, pokud faktor byl přítomen.</returns>
    bool RemoveMoodFactor(long tick, string factorId);

    /// <summary>Cílová nálada −100…+100 z aktuálních faktorů: <c>Σ(F·W·S) / Σ(W·S)</c>.</summary>
    double GetMoodTarget();

    /// <summary>Přepočet: úbytek emocí a přiblížení nálady a stresu k cíli za uplynulý čas.</summary>
    /// <param name="tick">Aktuální tik.</param>
    void Update(long tick);
}
