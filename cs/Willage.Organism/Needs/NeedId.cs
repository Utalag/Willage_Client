namespace Willage.Organism.Needs;

/// <summary>Identifikátor potřeby (snake_case řetězec z katalogu).</summary>
public enum NeedId
{
    /// <summary>Hlad.</summary>
    Hunger,
    /// <summary>Žízeň.</summary>
    Thirst,
    /// <summary>Únava (body, ne škála).</summary>
    Fatigue,
    /// <summary>Pocit bezpečí.</summary>
    Safety,
    /// <summary>Sociální kontakt (jen u druhů se slotem).</summary>
    SocialContact,
}

/// <summary>Převod <see cref="NeedId"/> na pracovní id řetězec.</summary>
public static class NeedIdExtensions
{
    /// <summary>Vrátí snake_case id potřeby.</summary>
    public static string ToKey(this NeedId id) => id switch
    {
        NeedId.Hunger => "hunger",
        NeedId.Thirst => "thirst",
        NeedId.Fatigue => "fatigue",
        NeedId.Safety => "safety",
        NeedId.SocialContact => "social_contact",
        _ => throw new ArgumentOutOfRangeException(nameof(id), id, "Neznámá potřeba."),
    };

    /// <summary>Parsuje klíč; neznámý klíč hodí výjimku.</summary>
    public static NeedId Parse(string key) => key switch
    {
        "hunger" => NeedId.Hunger,
        "thirst" => NeedId.Thirst,
        "fatigue" => NeedId.Fatigue,
        "safety" => NeedId.Safety,
        "social_contact" => NeedId.SocialContact,
        _ => throw new ArgumentException($"Neznámé id potřeby „{key}“.", nameof(key)),
    };
}
