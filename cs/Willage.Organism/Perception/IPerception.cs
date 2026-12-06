using Willage.Organism.Identity;

namespace Willage.Organism.Perception;

/// <summary>Veřejné rozhraní modulu <c>vnimani</c> (M04).</summary>
public interface IPerception : IOrganismModule
{
    /// <summary>Definice vnímání druhu.</summary>
    SpeciesPerception Species { get; }
    /// <summary>Identita téhož jedince.</summary>
    IIdentity Identity { get; }
    /// <summary>Klíč druhu jedince (<c>snake_case</c>) pro pravidla seznamů.</summary>
    string SpeciesId { get; }
    /// <summary>Podezření 0–100.</summary>
    double Suspicion { get; }
    /// <summary>Fáze pozornosti (dopočtená).</summary>
    AwarenessPhase AwarenessPhase { get; }
    /// <summary>Aktivní soustředěné vnímání.</summary>
    bool IsActiveSensing { get; }
    /// <summary>Poslední tik přepočtu.</summary>
    long LastUpdateTick { get; }
    /// <summary>Nejsilnější nedávný zdroj podnětu.</summary>
    SuspicionSource? SuspicionSource { get; }
    /// <summary>Efektivní vstupy pozorovatele.</summary>
    PerceptionInputs GetEffectiveInputs();
    /// <summary>Efektivní výstupy jedince podle činnosti (bez závislosti na M05).</summary>
    PerceptionOutputs GetEffectiveOutputs(PerceptionActivity activity);
    /// <summary>Vztah k cíli podle dvou vrstev seznamů.</summary>
    RelationKind GetRelation(PerceptionTargetInfo target);
    /// <summary>Aktuálně vnímané entity (dopočtený seznam z posledního přepočtu).</summary>
    IReadOnlyList<PerceivedEntity> GetPerceived();
    /// <summary>Seznam zájmu.</summary>
    IReadOnlyList<InterestEntry> InterestList { get; }
    /// <summary>Pokles a případné plnění z uloženého podnětu podle uplynulého času.</summary>
    void Update(long tick);
    /// <summary>Podnět nebo poplach od systému světa; síla 0–1, modul dopočte sazbu.</summary>
    void AddSuspicion(long tick, string sourceId, SenseKind sense, double stimulusStrength, PerceptionTargetInfo? targetForRelation = null);
    /// <summary>Nastaví trvající podnět pro následné <see cref="Update"/> (síla 0 zruší).</summary>
    void SetOngoingStimulus(long tick, string sourceId, SenseKind sense, double stimulusStrength, PerceptionTargetInfo? targetForRelation = null);
    /// <summary>Zapne nebo vypne aktivní vnímání.</summary>
    void SetActiveSensing(long tick, bool active);
    /// <summary>Přidá cíl na whitelist jedince.</summary>
    void AddToWhitelist(long tick, string targetId);
    /// <summary>Přidá cíl na blacklist jedince.</summary>
    void AddToBlacklist(long tick, string targetId);
    /// <summary>Odebere cíl z výjimek jedince.</summary>
    void RemoveFromLists(long tick, string targetId);
    /// <summary>Nastaví nebo aktualizuje položku seznamu zájmu.</summary>
    void SetInterest(long tick, InterestEntry entry);
    /// <summary>Nahradí vnímané entity (volá systém světa po vyhodnocení překrytí).</summary>
    void ReplacePerceived(IReadOnlyList<PerceivedEntity> perceived);
}