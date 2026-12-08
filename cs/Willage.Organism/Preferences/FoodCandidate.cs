namespace Willage.Organism.Preferences;

/// <summary>Druh jídla pro kontrolu biologie (strava druhu má přednost před chutí).</summary>
public enum FoodKind
{
    /// <summary>Rostlinná potrava.</summary>
    Plant,
    /// <summary>Maso.</summary>
    Meat,
    /// <summary>Ostatní (houby, minerály, zkažené zbytky) — PRACOVNÍ HODNOTA: žádný druh je zatím nepřijme.</summary>
    Other,
}

/// <summary>Co jedinec o jídle ví (docs M07: známá / neznámá / dříve odmítnutá).</summary>
public enum FoodKnowledge
{
    /// <summary>Známé jídlo.</summary>
    Known,
    /// <summary>Neznámé jídlo (jedinec ho ještě nezkusil).</summary>
    Unknown,
    /// <summary>Dříve odmítnuté jídlo.</summary>
    PreviouslyRejected,
}

/// <summary>
/// Kandidát na jídlo, jak ho modul preferencí vidí: id, druh, toxicita, co o něm jedinec ví a případná vlastnost.
/// Údaje o potravině (energie, voda) si drží M03 / Resources.
/// </summary>
public sealed class FoodCandidate
{
    /// <summary>Id jídla (snake_case).</summary>
    public string FoodId { get; }
    /// <summary>Druh jídla.</summary>
    public FoodKind Kind { get; }
    /// <summary>Toxicita 0–1.</summary>
    public double Toxicity { get; }
    /// <summary>Co o jídle jedinec ví.</summary>
    public FoodKnowledge Knowledge { get; }
    /// <summary>Vlastnost jídla (čerstvé, kvašené); null = bez vlastnosti.</summary>
    public string? FeatureId { get; }

    /// <summary>Vytvoří a ověří kandidáta na jídlo.</summary>
    public FoodCandidate(string foodId, FoodKind kind, double toxicity = 0, FoodKnowledge knowledge = FoodKnowledge.Known, string? featureId = null)
    {
        if (!PreferenceDomainCatalog.IsValidId(foodId)) throw new ArgumentException($"Neplatné id jídla „{foodId}“.", nameof(foodId));
        if (!Enum.IsDefined(kind)) throw new ArgumentOutOfRangeException(nameof(kind), kind, "Neznámý druh jídla.");
        if (!double.IsFinite(toxicity) || toxicity is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(toxicity), toxicity, "Toxicita musí být 0–1.");
        if (!Enum.IsDefined(knowledge)) throw new ArgumentOutOfRangeException(nameof(knowledge), knowledge, "Neznámý stav znalosti.");
        if (featureId is not null && !PreferenceDomainCatalog.IsValidId(featureId))
            throw new ArgumentException($"Neplatná vlastnost jídla „{featureId}“.", nameof(featureId));
        FoodId = foodId;
        Kind = kind;
        Toxicity = toxicity;
        Knowledge = knowledge;
        FeatureId = featureId;
    }
}

/// <summary>Výsledek posouzení jídla: zda se bere, s jakým skóre a proč ne.</summary>
/// <param name="Acceptable">Jídlo je přípustné.</param>
/// <param name="Score">Skóre preference (efektivní hodnota); 0 = neutrální.</param>
/// <param name="Reason">Důvod odmítnutí; null, pokud je jídlo přípustné.</param>
public readonly record struct FoodAcceptance(bool Acceptable, double Score, string? Reason);
